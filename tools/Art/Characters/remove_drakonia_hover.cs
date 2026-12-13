var actor=UnityEngine.Resources.FindObjectsOfTypeAll<NeoWildPokemon>().Single(w=>w.name=="Drakonia"&&w.gameObject.scene.path=="Assets/_Project/Scenes/Playable/Visual32BosqueDelCauce.unity");
var scene=actor.gameObject.scene;
if(UnityEditor.EditorApplication.isPlaying)throw new System.Exception("Requires Edit mode.");
string backup="Backups/DrakoniaNoHover-"+System.DateTime.UtcNow.ToString("yyyyMMdd-HHmmss");
System.IO.Directory.CreateDirectory(backup);
System.IO.File.Copy(scene.path,backup+"/saved-scene.unity");
if(!UnityEditor.SceneManagement.EditorSceneManager.SaveScene(scene,backup+"/unsaved-scene.unity",true))throw new System.Exception("Could not back up current scene.");
float previous=actor.hoverAmplitude;
UnityEditor.Undo.RecordObject(actor,"Quitar flotación de Drakonia");
var serialized=new UnityEditor.SerializedObject(actor);serialized.FindProperty("hoverAmplitude").floatValue=0;serialized.ApplyModifiedProperties();
UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(scene);
if(!UnityEditor.SceneManagement.EditorSceneManager.SaveScene(scene))throw new System.Exception("Could not save scene.");
var preview=UnityEditor.SceneManagement.EditorSceneManager.NewPreviewScene();
float beforeRange=0,afterRange=0;
try{
    var clone=UnityEngine.Object.Instantiate(actor.gameObject);
    UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(clone,preview);
    var wild=clone.GetComponent<NeoWildPokemon>();var motor=clone.GetComponent<NeoGridMotor>();
    var flags=System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic;
    typeof(NeoWildPokemon).GetMethod("Awake",flags).Invoke(wild,null);
    var phase=typeof(NeoWildPokemon).GetField("phase",flags);var animate=typeof(NeoWildPokemon).GetMethod("Animate",flags);
    var rest=motor.visual.localPosition;
    for(int trial=0;trial<2;trial++){
        wild.hoverAmplitude=trial==0?previous:0;motor.visual.localPosition=rest;
        float min=float.MaxValue,max=float.MinValue;
        for(int i=0;i<32;i++){
            phase.SetValue(wild,i*.2f);animate.Invoke(wild,null);
            min=UnityEngine.Mathf.Min(min,motor.visual.localPosition.y);max=UnityEngine.Mathf.Max(max,motor.visual.localPosition.y);
        }
        if(trial==0)beforeRange=max-min;else afterRange=max-min;
    }
    if(beforeRange<.1f||afterRange>.00001f)throw new System.Exception("Unexpected hover behavior: "+beforeRange+" / "+afterRange);
}finally{UnityEditor.SceneManagement.EditorSceneManager.ClosePreviewScene(preview);}
var text=System.IO.File.ReadAllText(scene.path);
var document=System.Text.RegularExpressions.Regex.Match(text,@"(?ms)^--- !u!114 &40775909\r?\n.*?(?=^---|\z)").Value;
if(!document.Contains("hoverAmplitude: 0\n")&&!document.Contains("hoverAmplitude: 0\r\n"))throw new System.Exception("Saved setting mismatch.");
var report=new{actor="Drakonia",previousHover=previous,hover=actor.hoverAmplitude,previousVerticalRange=beforeRange,verticalRange=afterRange,scene=scene.path,backup};
System.IO.Directory.CreateDirectory("docs/validation/drakonia");
System.IO.File.WriteAllText("docs/validation/drakonia/no-hover.json",Newtonsoft.Json.JsonConvert.SerializeObject(report,Newtonsoft.Json.Formatting.Indented));
return report;
