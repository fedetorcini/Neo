const string source="Backups/CreatureTracing-20261028-214505";
const string art="Assets/_Project/Art/Characters/Creatures/Farolin.png";
var baseline=Newtonsoft.Json.Linq.JObject.Parse(System.IO.File.ReadAllText(source+"/unity-before.json"));
string undo="Backups/FarolinRestore-"+System.DateTime.UtcNow.ToString("yyyyMMdd-HHmmss");
System.Action<string> backup=p=>{string dest=undo+"/"+p;System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(dest));System.IO.File.Copy(p,dest);};
backup(art);backup(art+".meta");
var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();bool dirty=scene.isDirty;bool play=UnityEditor.EditorApplication.isPlaying;
System.IO.File.Copy(source+"/"+art,art,true);System.IO.File.Copy(source+"/"+art+".meta",art+".meta",true);
UnityEditor.AssetDatabase.ImportAsset(art,UnityEditor.ImportAssetOptions.ForceSynchronousImport|UnityEditor.ImportAssetOptions.ForceUpdate);
var sprites=UnityEditor.AssetDatabase.LoadAllAssetsAtPath(art).OfType<UnityEngine.Sprite>().ToArray();
foreach(var old in baseline["sprites"].Where(v=>(string)v["path"]==art)){
    var s=sprites.Single(v=>v.name==(string)old["name"]);
    UnityEditor.AssetDatabase.TryGetGUIDAndLocalFileIdentifier(s,out string guid,out long id);
    if(guid!=(string)old["guid"]||id!=(long)old["id"]||s.rect.width!=(float)old["width"]||s.pixelsPerUnit!=(float)old["ppu"])throw new System.Exception("Farolin reference mismatch");
}
int visuals=0;
foreach(var old in baseline["renders"].Where(v=>(string)v["texture"]==art)){
    string path=(string)old["path"];backup(path);
    var root=UnityEditor.PrefabUtility.LoadPrefabContents(path);
    try{
        var t=root.transform.Find((string)old["relative"]);
        var r=t.GetComponent<UnityEngine.SpriteRenderer>();
        if(!r.sprite||UnityEditor.AssetDatabase.GetAssetPath(r.sprite)!=art)continue;
        t.localPosition=new UnityEngine.Vector3((float)old["x"],(float)old["y"],(float)old["z"]);
        t.localScale=new UnityEngine.Vector3((float)old["sx"],(float)old["sy"],(float)old["sz"]);
        UnityEditor.PrefabUtility.SaveAsPrefabAsset(root,path);visuals++;
    }finally{UnityEditor.PrefabUtility.UnloadPrefabContents(root);}
}
int clips=0,keys=0;
var preview=UnityEditor.SceneManagement.EditorSceneManager.NewPreviewScene();
try{
foreach(var old in baseline["clips"].Where(v=>v["keys"].Any(k=>(string)k["texture"]==art))){
    var clip=UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.AnimationClip>((string)old["path"]);
    var binding=UnityEditor.AnimationUtility.GetObjectReferenceCurveBindings(clip).Single(b=>b.path==(string)old["binding"]&&b.propertyName==(string)old["property"]);
    var curve=UnityEditor.AnimationUtility.GetObjectReferenceCurve(clip,binding);
    var root=new UnityEngine.GameObject("FarolinValidation",typeof(UnityEngine.Animator));UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(root,preview);
    var t=root.transform;
    foreach(string segment in binding.path.Split(new[]{'/'},System.StringSplitOptions.RemoveEmptyEntries)){var child=new UnityEngine.GameObject(segment);child.transform.SetParent(t,false);t=child.transform;}
    var render=t.gameObject.AddComponent<UnityEngine.SpriteRenderer>();
    for(int i=0;i<curve.Length;i++){
        clip.SampleAnimation(root,curve[i].time);
        if(!render.sprite||render.sprite!=curve[i].value||render.sprite.name!=(string)old["keys"][i]["name"])throw new System.Exception("Farolin animation mismatch");keys++;
    }
    UnityEngine.Object.DestroyImmediate(root);clips++;
}
}finally{UnityEditor.SceneManagement.EditorSceneManager.ClosePreviewScene(preview);}
if(scene.isDirty!=dirty||UnityEditor.EditorApplication.isPlaying!=play)throw new System.Exception("User scene state changed");
var report=new{restored="Farolin",sprites=sprites.Length,visuals,clips,keys,undo,sceneUntouched=true};
System.IO.File.WriteAllText("docs/validation/creature-tracing/farolin-restored.json",Newtonsoft.Json.JsonConvert.SerializeObject(report,Newtonsoft.Json.Formatting.Indented));
return report;
