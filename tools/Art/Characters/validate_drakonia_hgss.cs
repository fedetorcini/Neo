const string p="Assets/_Project/Art/Characters/Drakonia/Drakonia.png";
const string folder="Assets/_Project/Animations/Visual32/Drakonia";
var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();bool dirty=scene.isDirty;
var ids=UnityEditor.AssetDatabase.LoadAllAssetsAtPath(p).OfType<UnityEngine.Sprite>().ToDictionary(s=>s.name,s=>{UnityEditor.AssetDatabase.TryGetGUIDAndLocalFileIdentifier(s,out string g,out long id);return g+":"+id;});
UnityEditor.AssetDatabase.ImportAsset(p,UnityEditor.ImportAssetOptions.ForceSynchronousImport|UnityEditor.ImportAssetOptions.ForceUpdate);
var sprites=UnityEditor.AssetDatabase.LoadAllAssetsAtPath(p).OfType<UnityEngine.Sprite>().ToArray();
foreach(var s in sprites){UnityEditor.AssetDatabase.TryGetGUIDAndLocalFileIdentifier(s,out string g,out long id);if(ids[s.name]!=g+":"+id||s.rect.width!=32||s.rect.height!=32||s.pixelsPerUnit!=16)throw new System.Exception("Changed mapping: "+s.name);}
// Sample in a preview scene even if the user is playing the forest. The game
// and its mission state are not entered, stopped, advanced or saved by this check.
var preview=UnityEditor.SceneManagement.EditorSceneManager.NewPreviewScene();
var go=new UnityEngine.GameObject("DrakoniaHGSSValidation",typeof(UnityEngine.SpriteRenderer),typeof(UnityEngine.Animator));
UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(go,preview);
var report=new System.Collections.Generic.List<string>();int keys=0,clips=0;
try{
foreach(var guid in UnityEditor.AssetDatabase.FindAssets("t:AnimationClip",new[]{folder})){
var clip=UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.AnimationClip>(UnityEditor.AssetDatabase.GUIDToAssetPath(guid));clips++;
foreach(var b in UnityEditor.AnimationUtility.GetObjectReferenceCurveBindings(clip))foreach(var k in UnityEditor.AnimationUtility.GetObjectReferenceCurve(clip,b)){
clip.SampleAnimation(go,UnityEngine.Mathf.Min(k.time,clip.length-.0001f));
var s=go.GetComponent<UnityEngine.SpriteRenderer>().sprite;
if(s==null||UnityEditor.AssetDatabase.GetAssetPath(s)!=p)throw new System.Exception("Wrong/missing frame: "+clip.name);keys++;
}
if(clip.name.StartsWith("Walk")&&clip.frameRate!=6)throw new System.Exception("Walk tempo changed.");
}
var prefab=UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.GameObject>("Assets/_Project/Prefabs/Characters/Drakonia.prefab");
if(prefab==null||prefab.GetComponentInChildren<UnityEngine.Animator>().runtimeAnimatorController==null||prefab.GetComponentInChildren<UnityEngine.SpriteRenderer>().sprite==null)throw new System.Exception("Invalid visual prefab.");
}finally{UnityEditor.SceneManagement.EditorSceneManager.ClosePreviewScene(preview);}
if(scene.isDirty!=dirty)throw new System.Exception("Scene dirty flag changed.");
report.Add($"PASS: {sprites.Length} sprite IDs preserved; {clips} clips and {keys} sampled keys; 6 FPS walking; existing visual prefab connected.");
report.Add("PASS: preview validation did not save/change the active scene or stop the user's Play session.");
report.Add("Source has twelve native poses; thirteenth compatibility slot holds front idle, including front action fallback.");
System.IO.File.WriteAllLines("docs/validation/drakonia/hgss-unity-validation.txt",report);
return string.Join("\n",report);
