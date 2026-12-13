// Read-only Unity baseline; run before replacing sheets.
const string folder = "Assets/_Project/Art/Characters/Creatures/";
var paths = System.IO.Directory.GetFiles(folder,"*.png").OrderBy(p=>p).Select(p=>p.Replace('\\','/')).ToArray();
var sprites = new System.Collections.Generic.List<object>();
var renders = new System.Collections.Generic.List<object>();
foreach(var path in paths) {
    var texture = new UnityEngine.Texture2D(2,2);
    UnityEngine.ImageConversion.LoadImage(texture,System.IO.File.ReadAllBytes(path));
    foreach(var s in UnityEditor.AssetDatabase.LoadAllAssetsAtPath(path).OfType<UnityEngine.Sprite>()) {
        UnityEditor.AssetDatabase.TryGetGUIDAndLocalFileIdentifier(s,out string guid,out long id);
        int minY=(int)s.rect.yMax;
        for(int y=(int)s.rect.yMin;y<(int)s.rect.yMax;y++) for(int x=(int)s.rect.xMin;x<(int)s.rect.xMax;x++)
            if(texture.GetPixel(x,y).a>.5f) minY=System.Math.Min(minY,y);
        sprites.Add(new {path,name=s.name,guid,id,width=s.rect.width,height=s.rect.height,ppu=s.pixelsPerUnit,
            bottom=(minY-s.rect.y-s.pivot.y)/s.pixelsPerUnit});
    }
    UnityEngine.Object.DestroyImmediate(texture);
}
var allSprites = Newtonsoft.Json.Linq.JArray.FromObject(sprites);
var lookup=allSprites.ToDictionary(s=>(string)s["path"]+":"+(string)s["name"]);
foreach(var guid in UnityEditor.AssetDatabase.FindAssets("t:Prefab",new[]{"Assets/_Project/Prefabs"})) {
    string path=UnityEditor.AssetDatabase.GUIDToAssetPath(guid);
    var root=UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.GameObject>(path);
    foreach(var r in root.GetComponentsInChildren<UnityEngine.SpriteRenderer>(true)) {
        if(!r.sprite) continue;
        string sp=UnityEditor.AssetDatabase.GetAssetPath(r.sprite);
        if(!sp.StartsWith(folder)) continue;
        var t=r.transform; string relative=UnityEditor.AnimationUtility.CalculateTransformPath(t,root.transform);
        var p=t.localPosition; var s=t.localScale;
        renders.Add(new {path,relative,texture=sp,sprite=r.sprite.name,x=p.x,y=p.y,z=p.z,sx=s.x,sy=s.y,sz=s.z,
            bottom=(float)lookup[sp+":"+r.sprite.name]["bottom"]});
    }
}
var clips=new System.Collections.Generic.List<object>();
foreach(var guid in UnityEditor.AssetDatabase.FindAssets("t:AnimationClip",new[]{"Assets/_Project/Animations"})) {
    string path=UnityEditor.AssetDatabase.GUIDToAssetPath(guid);var c=UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.AnimationClip>(path);
    foreach(var b in UnityEditor.AnimationUtility.GetObjectReferenceCurveBindings(c)) {
        var keys=UnityEditor.AnimationUtility.GetObjectReferenceCurve(c,b);
        if(!keys.Any(k=>k.value && UnityEditor.AssetDatabase.GetAssetPath(k.value).StartsWith(folder)))continue;
        clips.Add(new {path,binding=b.path,property=b.propertyName,type=b.type.FullName,fps=c.frameRate,
            keys=keys.Select(k=>new{time=k.time,texture=k.value?UnityEditor.AssetDatabase.GetAssetPath(k.value):null,name=k.value?k.value.name:null}).ToArray()});
    }
}
System.IO.Directory.CreateDirectory("Temp/CreatureRebuild");
System.IO.File.WriteAllText("Temp/CreatureRebuild/unity-before.json",Newtonsoft.Json.JsonConvert.SerializeObject(new{sprites,renders,clips},Newtonsoft.Json.Formatting.Indented));
return new {sheets=paths.Length,sprites=sprites.Count,renders=renders.Count,clips=clips.Count};
