var inv=UnityEngine.JsonUtility.FromJson<NeoEnvironment32Audit.Inventory>(NeoOrganizedFiles.ReadAllText(NeoEnvironment32Audit.ReportPath));var entry=inv.textures.Find(t=>t.path.EndsWith("/Pallete1.png"));var image=new UnityEngine.Texture2D(2,2);image.LoadImage(NeoOrganizedFiles.ReadAllBytes(entry.path));var reference=new UnityEngine.Texture2D(2,2);reference.LoadImage(NeoOrganizedFiles.ReadAllBytes(NeoEnvironment32Art.Folder+"/rock-complete-reference.png"));
var old=new UnityEngine.Texture2D(2,2);old.LoadImage(NeoOrganizedFiles.ReadAllBytes(System.IO.Path.Combine(inv.backup,entry.path)));var terrain=new UnityEngine.Texture2D(2,2);terrain.LoadImage(NeoOrganizedFiles.ReadAllBytes("Assets/Visual32/Art/Terrain.png"));
var layout=UnityEngine.JsonUtility.FromJson<NeoEnvironment32Art.Plan>(NeoOrganizedFiles.ReadAllText(NeoEnvironment32Art.Folder+"/layout.json"));var inside=layout.groups[0].slots.Find(s=>s.sprite.name=="Pallete1_116");var generated=new UnityEngine.Texture2D(2,2);generated.LoadImage(NeoOrganizedFiles.ReadAllBytes(NeoEnvironment32Art.Folder+"/generated-terrain.png"));var atlas=NeoEnvironment32Art.Scale(generated,512,256);
var root=NeoOrganizedAssets.LoadAssetAtPath<UnityEngine.GameObject>("Assets/Pallete/Pallete.prefab");var map=root.GetComponentInChildren<UnityEngine.Tilemaps.Tilemap>();var output=new UnityEngine.Texture2D(192,96);
for(int side=0;side<2;side++)for(int row=0;row<3;row++)for(int col=0;col<3;col++)
{
var cell=new UnityEngine.Vector3Int(-1+side*3+col,-12-row,0);var sprite=map.GetSprite(cell);int expected=104+side*3+row*8+col;if(sprite==null||sprite.name!="Pallete1_"+expected)throw new System.Exception("Unexpected palette cell "+cell);
var a=entry.sprites.Find(s=>s.name=="Pallete1_"+(104+row*8+col));
for(int y=0;y<32;y++)for(int x=0;x<32;x++)
{
var color=image.GetPixel((int)sprite.rect.x+x,(int)sprite.rect.y+y);var correct=reference.GetPixel(col*32+x,(2-row)*32+y);if(side==1&&row==1&&col==1)correct=atlas.GetPixel(inside.column*32+x,(7-inside.row)*32+y);var original=old.GetPixel((int)a.rect.x+x/2,(int)a.rect.y+y/2);bool outside=(original.g>original.r*1.15f&&original.g>original.b*1.1f)||(correct.g>correct.r*1.08f&&correct.g>correct.b*1.15f);
if(side==1&&outside){if(UnityEngine.ColorUtility.ToHtmlStringRGBA(color)!=UnityEngine.ColorUtility.ToHtmlStringRGBA(terrain.GetPixel(32+x,y)))throw new System.Exception("Stone background mismatch");}else if(UnityEngine.ColorUtility.ToHtmlStringRGBA(color)!=UnityEngine.ColorUtility.ToHtmlStringRGBA(correct))throw new System.Exception("Rock shape changed: "+expected);
var under=terrain.GetPixel(side==0?x:32+x,side==0?32+y:y);output.SetPixel(side*96+col*32+x,(2-row)*32+y,UnityEngine.Color.Lerp(under,color,color.a));
}
}
output.Apply();NeoEnvironment32Art.Write(NeoEnvironment32Art.Scale(output,768,384),NeoEnvironment32Art.Folder+"/rocks-complete-palette.png");foreach(var t in new[]{image,reference,old,terrain,output,generated,atlas})UnityEngine.Object.DestroyImmediate(t);
var report=NeoEnvironment32Audit.Validate(UnityEditor.SessionState.GetString("CompleteRocks.Layout",""));NeoOrganizedFiles.WriteAllText("docs/validation/complete-rocks-result.txt","18 actual palette cells match the two complete 3x3 rocks.\n"+report);return report;
