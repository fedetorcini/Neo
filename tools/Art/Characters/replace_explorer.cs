if(UnityEditor.EditorApplication.isPlaying)throw new System.Exception("Stop Play before replacing Explorer.");
const string path="Assets/_Project/Art/Visual32/Explorer.png";
const string source="Assets/_Project/Art/Characters/Characters/Explorer_Red_idle.png";
var backup="Backups/ExplorerRed-"+System.DateTime.UtcNow.ToString("yyyyMMdd-HHmmss");
System.IO.Directory.CreateDirectory(backup);
System.IO.File.Copy(path,backup+"/Explorer.png");
System.IO.File.Copy(path+".meta",backup+"/Explorer.png.meta");
var factories=new UnityEditor.U2D.Sprites.SpriteDataProviderFactories();factories.Init();
var importer=(UnityEditor.TextureImporter)UnityEditor.AssetImporter.GetAtPath(path);
var provider=factories.GetSpriteEditorDataProviderFromObject(importer);provider.InitSpriteEditorDataProvider();
var rects=provider.GetSpriteRects().OrderBy(r=>int.Parse(r.name.Substring(r.name.LastIndexOf('_')+1))).ToArray();
if(rects.Length!=30)throw new System.Exception("Expected thirty existing Explorer IDs.");
var identities=UnityEditor.AssetDatabase.LoadAllAssetsAtPath(path).OfType<UnityEngine.Sprite>().ToDictionary(s=>s.name,s=>{UnityEditor.AssetDatabase.TryGetGUIDAndLocalFileIdentifier(s,out string guid,out long id);return guid+":"+id;});
var map=new[]{0,0,0,3,0,4,17,18,19,0, 1,1,1,9,1,10,11,12,13,1, 2,2,2,5,2,6,14,15,16,2};
for(int i=0;i<rects.Length;i++){
 int frame=map[i];rects[i].rect=new UnityEngine.Rect(frame%11*32,(1-frame/11)*32,32,32);
 rects[i].alignment=UnityEngine.SpriteAlignment.Custom;
 // Original grounded foot: (2-24)/32 = -0.6875; traced foot: (3-14)/16.
 rects[i].pivot=new UnityEngine.Vector2(.5f,14f/32f);
}
System.IO.File.Copy(source,path,true);
importer.spritePixelsPerUnit=16;importer.filterMode=UnityEngine.FilterMode.Point;
importer.textureCompression=UnityEditor.TextureImporterCompression.Uncompressed;
importer.mipmapEnabled=false;importer.alphaIsTransparency=true;
provider.SetSpriteRects(rects);
provider.GetDataProvider<UnityEditor.U2D.Sprites.ISpriteNameFileIdDataProvider>().SetNameFileIdPairs(rects.Select(r=>new UnityEditor.SpriteNameFileIdPair(r.name,r.spriteID)));
provider.Apply();importer.SaveAndReimport();
var sprites=UnityEditor.AssetDatabase.LoadAllAssetsAtPath(path).OfType<UnityEngine.Sprite>().ToArray();
foreach(var s in sprites){UnityEditor.AssetDatabase.TryGetGUIDAndLocalFileIdentifier(s,out string guid,out long id);if(identities[s.name]!=guid+":"+id)throw new System.Exception("Sprite ID changed: "+s.name);}
int keys=0;
foreach(string guid in UnityEditor.AssetDatabase.FindAssets("t:AnimationClip",new[]{"Assets/_Project/Animations/Visual32/Explorer"})){
var clip=UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.AnimationClip>(UnityEditor.AssetDatabase.GUIDToAssetPath(guid));
foreach(var binding in UnityEditor.AnimationUtility.GetObjectReferenceCurveBindings(clip))foreach(var key in UnityEditor.AnimationUtility.GetObjectReferenceCurve(clip,binding)){
if(key.value==null||UnityEditor.AssetDatabase.GetAssetPath(key.value)!=path)throw new System.Exception("Missing/wrong animation sprite: "+clip.name);keys++;}}
var result=$"PASS: copied exact 352x64 traced sheet. Preserved {sprites.Length} sprite GUID/fileID pairs and validated {keys} animation keys. Backup: {backup}.";
System.IO.File.WriteAllText("docs/validation/explorer-red/replacement.txt",result);
return result;
