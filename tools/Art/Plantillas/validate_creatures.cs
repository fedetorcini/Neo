const string folder="Assets/_Project/Art/Characters/Creatures/";
var before=Newtonsoft.Json.Linq.JObject.Parse(System.IO.File.ReadAllText("Temp/CreatureRebuild/unity-before.json"));
var errors=new System.Collections.Generic.List<string>();int spriteCount=0,clipCount=0,keyCount=0,samples=0,prefabs=0;
var active=UnityEngine.SceneManagement.SceneManager.GetActiveScene();bool dirty=active.isDirty;bool play=UnityEditor.EditorApplication.isPlaying;
foreach(string path in before["sprites"].Select(s=>(string)s["path"]).Distinct())
    UnityEditor.AssetDatabase.ImportAsset(path,UnityEditor.ImportAssetOptions.ForceSynchronousImport|UnityEditor.ImportAssetOptions.ForceUpdate);
foreach(var old in before["sprites"]) {
    string path=(string)old["path"],name=(string)old["name"];
    var s=UnityEditor.AssetDatabase.LoadAllAssetsAtPath(path).OfType<UnityEngine.Sprite>().SingleOrDefault(v=>v.name==name);
    if(!s){errors.Add("Missing sprite "+name);continue;}
    UnityEditor.AssetDatabase.TryGetGUIDAndLocalFileIdentifier(s,out string guid,out long id);
    if(guid!=(string)old["guid"]||id!=(long)old["id"])errors.Add("Changed identity "+name);
    bool restored=path.EndsWith("/Farolin.png");
    var expected=restored?new UnityEngine.Vector2((float)old["width"],(float)old["height"]):new UnityEngine.Vector2(32,32);
    if(s.rect.size!=expected||s.pixelsPerUnit!=(restored?(float)old["ppu"]:32))errors.Add("Invalid native frame "+name);
    var ti=(UnityEditor.TextureImporter)UnityEditor.AssetImporter.GetAtPath(path);
    if(ti.filterMode!=UnityEngine.FilterMode.Point||ti.mipmapEnabled||ti.textureCompression!=UnityEditor.TextureImporterCompression.Uncompressed)errors.Add("Pixel import settings "+name);
    spriteCount++;
}
var preview=UnityEditor.SceneManagement.EditorSceneManager.NewPreviewScene();
try {
foreach(var old in before["clips"]) {
    string path=(string)old["path"];var clip=UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.AnimationClip>(path);clipCount++;
    if(!clip){errors.Add("Missing clip "+path);continue;}
    var binding=UnityEditor.AnimationUtility.GetObjectReferenceCurveBindings(clip).Single(b=>b.path==(string)old["binding"]&&b.propertyName==(string)old["property"]);
    var keys=UnityEditor.AnimationUtility.GetObjectReferenceCurve(clip,binding);
    if(keys.Length!=old["keys"].Count()||clip.frameRate!=(float)old["fps"])errors.Add("Changed timing "+path);
    var root=new UnityEngine.GameObject("TraceValidation",typeof(UnityEngine.Animator));UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(root,preview);
    var target=root.transform;
    foreach(string segment in binding.path.Split(new[]{'/'},System.StringSplitOptions.RemoveEmptyEntries)){
        var child=new UnityEngine.GameObject(segment);child.transform.SetParent(target,false);target=child.transform;
    }
    var render=target.gameObject.AddComponent<UnityEngine.SpriteRenderer>();
    for(int i=0;i<keys.Length;i++) {
        var k=keys[i];var prev=old["keys"][i];keyCount++;
        if(!k.value||k.value.name!=(string)prev["name"]||UnityEditor.AssetDatabase.GetAssetPath(k.value)!=(string)prev["texture"]||k.time!=(float)prev["time"])errors.Add("Changed key "+path+":"+i);
        clip.SampleAnimation(root,k.time);
        if(render.sprite!=k.value)errors.Add("Sampled pose mismatch "+path+":"+i);else samples++;
    }
    UnityEngine.Object.DestroyImmediate(root);
}
} finally {UnityEditor.SceneManagement.EditorSceneManager.ClosePreviewScene(preview);}
foreach(var group in before["renders"].GroupBy(r=>(string)r["path"])) {
    var root=UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.GameObject>(group.Key);
    foreach(var old in group) {
        string relative=(string)old["relative"];var t=string.IsNullOrEmpty(relative)?root.transform:root.transform.Find(relative);
        var r=t?t.GetComponent<UnityEngine.SpriteRenderer>():null;
        if(!r||!r.sprite){errors.Add("Missing prefab visual "+group.Key);continue;}
        var a=t.GetComponent<UnityEngine.Animator>();if(a&&!a.runtimeAnimatorController)errors.Add("Missing controller "+group.Key);
        float expectedScale=((string)old["texture"]).EndsWith("/Farolin.png")?(float)old["sy"]:3;
        if(UnityEngine.Mathf.Abs(t.localScale.y-expectedScale)>.0001)errors.Add("Invalid scale "+group.Key);
        var texture=new UnityEngine.Texture2D(2,2);UnityEngine.ImageConversion.LoadImage(texture,System.IO.File.ReadAllBytes(UnityEditor.AssetDatabase.GetAssetPath(r.sprite)));
        int minY=(int)r.sprite.rect.yMax;
        for(int y=(int)r.sprite.rect.yMin;y<(int)r.sprite.rect.yMax;y++)for(int x=(int)r.sprite.rect.xMin;x<(int)r.sprite.rect.xMax;x++)if(texture.GetPixel(x,y).a>.5)minY=System.Math.Min(minY,y);
        float bottom=(minY-r.sprite.rect.y-r.sprite.pivot.y)/r.sprite.pixelsPerUnit;
        float ground=t.localPosition.y+t.localScale.y*bottom;
        float oldGround=(float)old["y"]+(float)old["sy"]*(float)old["bottom"];
        if(UnityEngine.Mathf.Abs(ground-oldGround)>.0001)errors.Add("Ground alignment "+group.Key);
        UnityEngine.Object.DestroyImmediate(texture);prefabs++;
    }
}
if(active.isDirty!=dirty||UnityEditor.EditorApplication.isPlaying!=play)errors.Add("User scene/play state changed");
var report=new{sheets=21,sprites=spriteCount,clips=clipCount,keys=keyCount,sampledKeys=samples,prefabVisuals=prefabs,sceneUntouched=active.isDirty==dirty,errors};
System.IO.File.WriteAllText("docs/validation/creature-tracing/unity.json",Newtonsoft.Json.JsonConvert.SerializeObject(report,Newtonsoft.Json.Formatting.Indented));
if(errors.Count>0)throw new System.Exception(errors.Count+" failures; first: "+errors[0]+". Full report: docs/validation/creature-tracing/unity.json");
return report;
