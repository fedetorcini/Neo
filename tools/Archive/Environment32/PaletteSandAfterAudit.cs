var maps=NeoOrganizedAssets.LoadAssetAtPath<UnityEngine.GameObject>("Assets/Pallete/Pallete.prefab").GetComponentsInChildren<UnityEngine.Tilemaps.Tilemap>(true);
var sprites=new System.Collections.Generic.Dictionary<string,UnityEngine.Sprite>();
foreach(var map in maps)foreach(var cell in map.cellBounds.allPositionsWithin){var s=map.GetSprite(cell);if(s!=null){var p=NeoOrganizedAssets.GetAssetPath(s);sprites[p+":"+s.name]=s;}}
var textures=new System.Collections.Generic.Dictionary<string,UnityEngine.Texture2D>();
var selected=new System.Collections.Generic.List<UnityEngine.Sprite>();
foreach(var s in System.Linq.Enumerable.OrderBy(sprites.Values,s=>s.name)){
var p=NeoOrganizedAssets.GetAssetPath(s);if(!p.EndsWith(".png"))continue;
if(!textures.ContainsKey(p)){var t=new UnityEngine.Texture2D(2,2);t.LoadImage(NeoOrganizedFiles.ReadAllBytes(p));textures[p]=t;}
var tex=textures[p];int sand=0;var r=s.rect;
for(int y=0;y<r.height;y++)for(int x=0;x<r.width;x++){var c=tex.GetPixel((int)r.x+x,(int)r.y+y);if(c.a>.5f&&c.r>.45f&&c.g>.3f&&c.b<c.g*.85f&&c.r>c.g*1.02f)sand++;}
if(sand>r.width*r.height*.12f)selected.Add(s);
}
int cols=12,rows=(selected.Count+cols-1)/cols;
var output=new UnityEngine.Texture2D(cols*32,rows*32);output.SetPixels32(new UnityEngine.Color32[output.width*output.height]);
var report="";
for(int i=0;i<selected.Count;i++){var s=selected[i];var path=NeoOrganizedAssets.GetAssetPath(s);var r=s.rect;var part=new UnityEngine.Texture2D((int)r.width,(int)r.height);part.SetPixels(textures[path].GetPixels((int)r.x,(int)r.y,(int)r.width,(int)r.height));part.Apply();var scaled=NeoEnvironment32Art.Scale(part,32,32);output.SetPixels(i%cols*32,(rows-1-i/cols)*32,32,32,scaled.GetPixels());report+=i+" "+path+" "+s.name+"\n";UnityEngine.Object.DestroyImmediate(part);UnityEngine.Object.DestroyImmediate(scaled);}
output.Apply();NeoEnvironment32Art.Write(NeoEnvironment32Art.Scale(output,cols*96,rows*96),NeoEnvironment32Art.Folder+"/palette-sand-after.png");UnityEngine.Object.DestroyImmediate(output);
foreach(var t in textures.Values)UnityEngine.Object.DestroyImmediate(t);
NeoOrganizedFiles.WriteAllText(NeoEnvironment32Art.Folder+"/palette-sand-after.txt",report);
return report;


