if(UnityEditor.EditorApplication.isPlaying)throw new System.Exception("Stop Play before authoring character assets.");
const string path="Assets/_Project/Art/Characters/Drakonia/Drakonia.png";
const string prefabPath="Assets/_Project/Prefabs/Characters/Drakonia.prefab";
UnityEditor.AssetDatabase.Refresh(UnityEditor.ImportAssetOptions.ForceSynchronousImport);
var importer=(UnityEditor.TextureImporter)UnityEditor.AssetImporter.GetAtPath(path);
importer.textureType=UnityEditor.TextureImporterType.Sprite;
importer.spriteImportMode=UnityEditor.SpriteImportMode.Multiple;
importer.spritePixelsPerUnit=16;importer.filterMode=UnityEngine.FilterMode.Point;
importer.textureCompression=UnityEditor.TextureImporterCompression.Uncompressed;
importer.mipmapEnabled=false;importer.alphaIsTransparency=true;importer.wrapMode=UnityEngine.TextureWrapMode.Clamp;
importer.SaveAndReimport();
var factories=new UnityEditor.U2D.Sprites.SpriteDataProviderFactories();factories.Init();
var provider=factories.GetSpriteEditorDataProviderFromObject(importer);provider.InitSpriteEditorDataProvider();
var old=provider.GetSpriteRects().ToDictionary(r=>r.name);
var rects=System.Linq.Enumerable.Range(0,13).Select(i=>{
string name="Drakonia_"+i;
return new UnityEditor.SpriteRect{name=name,rect=new UnityEngine.Rect(i*32,0,32,32),pivot=new UnityEngine.Vector2(.5f,.5f),alignment=UnityEngine.SpriteAlignment.Center,spriteID=old.TryGetValue(name,out var r)?r.spriteID:UnityEngine.GUID.Generate()};}).ToArray();
provider.SetSpriteRects(rects);
provider.GetDataProvider<UnityEditor.U2D.Sprites.ISpriteNameFileIdDataProvider>().SetNameFileIdPairs(rects.Select(r=>new UnityEditor.SpriteNameFileIdPair(r.name,r.spriteID)));
provider.Apply();importer.SaveAndReimport();
var sprites=UnityEditor.AssetDatabase.LoadAllAssetsAtPath(path).OfType<UnityEngine.Sprite>().OrderBy(s=>int.Parse(s.name.Substring(s.name.LastIndexOf('_')+1))).ToArray();
if(sprites.Length!=13)throw new System.Exception("Expected thirteen poses.");
// Four facing directions remain in the source; gameplay's horizontal mirroring uses the left-facing set.
// The HGSS source has no separate actions; each action holds its facing idle.
var mapping=new[]{1,1,1,0,1,2,12,12,12,1, 4,4,4,3,4,5,4,4,4,4, 7,7,7,6,7,8,7,7,7,7};
var frames=mapping.Select(i=>sprites[i]).ToArray();
var factory=typeof(NeoVisual32Reference).GetMethod("Controller",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Static);
var controller=(UnityEditor.Animations.AnimatorController)factory.Invoke(null,new object[]{"Drakonia",frames,"Assets/_Project/Animations/Visual32"});
// Walk timing matches the player: standing, step, standing, other step at 6 FPS.
foreach(string direction in new[]{"Front","Back","Side"}){
var clip=UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.AnimationClip>("Assets/_Project/Animations/Visual32/Drakonia/Walk"+direction+".anim");
var binding=UnityEditor.AnimationUtility.GetObjectReferenceCurveBindings(clip).Single();
var keys=UnityEditor.AnimationUtility.GetObjectReferenceCurve(clip,binding).Take(4).ToArray();
for(int i=0;i<keys.Length;i++)keys[i].time=i/6f;
UnityEditor.AnimationUtility.SetObjectReferenceCurve(clip,binding,keys);clip.frameRate=6;
var settings=UnityEditor.AnimationUtility.GetAnimationClipSettings(clip);settings.stopTime=4f/6f;settings.loopTime=true;
UnityEditor.AnimationUtility.SetAnimationClipSettings(clip,settings);UnityEditor.EditorUtility.SetDirty(clip);UnityEditor.AssetDatabase.SaveAssetIfDirty(clip);
}
System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(prefabPath));UnityEditor.AssetDatabase.Refresh();
if(System.IO.File.Exists(prefabPath))throw new System.Exception("Prefab already exists; refusing to overwrite custom NPC wiring.");
var go=new UnityEngine.GameObject("Drakonia");
try{
var render=new UnityEngine.GameObject("Render",typeof(UnityEngine.SpriteRenderer),typeof(UnityEngine.Animator));
render.transform.SetParent(go.transform,false);render.transform.localPosition=new UnityEngine.Vector3(0,.25f,0);
var sprite=render.GetComponent<UnityEngine.SpriteRenderer>();sprite.sprite=sprites[1];sprite.sortingLayerName="Terrain";
render.GetComponent<UnityEngine.Animator>().runtimeAnimatorController=controller;
UnityEditor.PrefabUtility.SaveAsPrefabAsset(go,prefabPath);
}finally{UnityEngine.Object.DestroyImmediate(go);}
int samples=0;
var probe=new UnityEngine.GameObject("DrakoniaValidation",typeof(UnityEngine.SpriteRenderer),typeof(UnityEngine.Animator));probe.hideFlags=UnityEngine.HideFlags.HideAndDontSave;
try{
foreach(string guid in UnityEditor.AssetDatabase.FindAssets("t:AnimationClip",new[]{"Assets/_Project/Animations/Visual32/Drakonia"})){
var clip=UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.AnimationClip>(UnityEditor.AssetDatabase.GUIDToAssetPath(guid));
foreach(var b in UnityEditor.AnimationUtility.GetObjectReferenceCurveBindings(clip))foreach(var key in UnityEditor.AnimationUtility.GetObjectReferenceCurve(clip,b)){
clip.SampleAnimation(probe,UnityEngine.Mathf.Min(key.time,clip.length-.0001f));
var s=probe.GetComponent<UnityEngine.SpriteRenderer>().sprite;
if(s==null||UnityEditor.AssetDatabase.GetAssetPath(s)!=path)throw new System.Exception("Invalid animation: "+clip.name);samples++;}
}
}finally{UnityEngine.Object.DestroyImmediate(probe);}
var result=$"PASS: 13 sprites, nine animation clips, {samples} sampled keys, visual prefab. Current scene not saved or modified.";
System.IO.File.WriteAllText("docs/validation/drakonia/unity-validation.txt",result);
return result;
