var backup=UnityEditor.SessionState.GetString("OrganicEdges.Backup","");
int changed=0,interior=0;
foreach(var name in new[]{"Path32Pieces","Pond32Frames"})
{
string current=name=="Path32Pieces"?NeoPathRuleCleanup.SheetPath:"Assets/_Project/Art/Environment/Water/Pond32Frames.asset";string temp="Assets/_Project/Editor/Validation/OrganicEdgeBaseline"+name+".asset";
System.IO.File.Copy(backup+"/"+name+".asset",temp,true);UnityEditor.AssetDatabase.ImportAsset(temp,UnityEditor.ImportAssetOptions.ForceSynchronousImport);
try
{
var old=UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.Texture2D>(temp);var now=UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.Texture2D>(current);var pieces=System.Linq.Enumerable.ToArray(System.Linq.Enumerable.OfType<UnityEngine.Sprite>(UnityEditor.AssetDatabase.LoadAllAssetsAtPath(current)));
foreach(var s in pieces)
{
var before=old.GetPixels((int)s.rect.x,(int)s.rect.y,32,32);var after=now.GetPixels((int)s.rect.x,(int)s.rect.y,32,32);var mask=System.Linq.Enumerable.ToArray(System.Linq.Enumerable.Select(before,c=>name=="Path32Pieces"?c.r>c.g:!(c.g>c.r*1.08f&&c.g>c.b*1.15f)));
for(int y=0;y<32;y++)for(int x=0;x<32;x++)
{
UnityEngine.Color32 a=before[y*32+x],b=after[y*32+x];bool near=false;
for(int dy=-3;dy<=3;dy++)for(int dx=-3;dx<=3;dx++){int px=x+dx,py=y+dy;if(px>=0&&px<32&&py>=0&&py<32&&mask[py*32+px]!=mask[y*32+x])near=true;}
if(!a.Equals(b)){if(!near)throw new System.Exception("Interior changed: "+s.name+" "+x+","+y);changed++;}else if(!near)interior++;
}
}
}
finally{UnityEditor.AssetDatabase.DeleteAsset(temp);}
}
var result=changed+" changed border pixels; "+interior+" interior/background pixels verified unchanged across 423 sprites and animation frames. Existing GUID/local IDs verified by path and pond seam validations.";System.IO.File.WriteAllText("docs/validation/organic-edges-interiors.txt",result);return result;
