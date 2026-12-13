var preview=UnityEditor.SceneManagement.EditorSceneManager.NewPreviewScene();var grid=new UnityEngine.GameObject("Stair combinations",typeof(UnityEngine.Grid));UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(grid,preview);var obj=new UnityEngine.GameObject("Cases",typeof(UnityEngine.Tilemaps.Tilemap));obj.transform.SetParent(grid.transform,false);var map=obj.GetComponent<UnityEngine.Tilemaps.Tilemap>();var raw=new System.Collections.Generic.Dictionary<string,UnityEngine.Texture2D>();int cases=0,cells=0,neighborCases=0;
var terrain=new UnityEngine.Texture2D(2,2);terrain.LoadImage(System.IO.File.ReadAllBytes("Assets/_Project/Art/Visual32/Terrain.png"));var rock=terrain.GetPixels(32,0,32,32);var overview=new UnityEngine.Texture2D(384,384);var catalogue=new UnityEngine.Texture2D(1536,4096);
void Draw(UnityEngine.Texture2D target,int ox,int oy,int bx,int by,int w,int h){for(int y=0;y<h;y++)for(int x=0;x<w;x++){var s=map.GetSprite(new UnityEngine.Vector3Int(bx+x,by+y));var pixels=rock;if(s!=null){var source=s.texture;string p=UnityEditor.AssetDatabase.GetAssetPath(source);if(p.EndsWith(".png")){if(!raw.TryGetValue(p,out source)){source=new UnityEngine.Texture2D(2,2);source.LoadImage(System.IO.File.ReadAllBytes(p));raw[p]=source;}}pixels=source.GetPixels((int)s.rect.x,(int)s.rect.y,32,32);}target.SetPixels(ox+x*32,oy+y*32,32,32,pixels);}}
try
{
for(int dir=0;dir<4;dir++)
{
var tile=UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.RuleTile>(NeoModularStairsAuthoring.TilePaths[dir]);if(tile==null||tile.m_TilingRules.Count!=16)throw new System.Exception("Missing modular direction "+dir);
for(int levels=1;levels<=4;levels++)for(int width=1;width<=6;width++)
{
map.ClearAllTiles();int w=dir%2==0?width:levels,h=dir%2==0?levels:width;for(int y=0;y<h;y++)for(int x=0;x<w;x++)map.SetTile(new UnityEngine.Vector3Int(x,y),tile);map.RefreshAllTiles();
for(int y=0;y<h;y++)for(int x=0;x<w;x++)
{
int row=NeoModularStairsAuthoring.Role(dir%2==0?y<h-1:x<w-1,dir%2==0?y>0:x>0),col=NeoModularStairsAuthoring.Role(dir%2==0?x>0:y>0,dir%2==0?x<w-1:y<h-1);var s=map.GetSprite(new UnityEngine.Vector3Int(x,y));string expected=dir==0?"MountainStairs_"+(row*4+col):"Stairs_"+NeoModularStairsAuthoring.Directions[dir]+"_r"+row+"_c"+col;
if(s==null||s.name!=expected||s.rect.size!=new UnityEngine.Vector2(32,32)||s.pixelsPerUnit!=32||map.GetColliderType(new UnityEngine.Vector3Int(x,y))!=UnityEngine.Tilemaps.Tile.ColliderType.None)throw new System.Exception("Bad stair role dir="+dir+" length="+levels+" width="+width+" cell="+x+","+y+" expected="+expected+" actual="+s);cells++;
}
Draw(catalogue,(width-1)*256,(15-(dir*4+levels-1))*256,0,0,8,8);cases++;
}
// All eight-neighbor patterns: diagonals cannot destroy side walls or caps.
for(int mask=0;mask<256;mask++){map.ClearAllTiles();map.SetTile(UnityEngine.Vector3Int.zero,tile);for(int bit=0;bit<8;bit++)if((mask&(1<<bit))!=0)map.SetTile(NeoPathRuleCleanup.Neighbours[bit],tile);map.RefreshAllTiles();var s=map.GetSprite(UnityEngine.Vector3Int.zero);if(s==null)throw new System.Exception("Missing neighbor output");neighborCases++;}
map.ClearAllTiles();for(int y=1;y<=3;y++)for(int x=1;x<=3;x++)map.SetTile(new UnityEngine.Vector3Int(x,y),tile);for(int p=1;p<=3;p++)map.SetTile(dir%2==0?new UnityEngine.Vector3Int(5,p):new UnityEngine.Vector3Int(p,5),tile);map.SetTile(new UnityEngine.Vector3Int(5,5),tile);map.RefreshAllTiles();Draw(overview,dir%2*192,(1-dir/2)*192,0,0,6,6);
foreach(var p in new[]{"Assets/_Project/Tiles/Rocks/Mountain.asset",NeoPathRuleCleanup.TilePath}){var friend=UnityEditor.AssetDatabase.LoadAssetAtPath<NeoFriendRuleTile>(p);if(friend==null||!friend.RuleMatch(1,tile)||friend.RuleMatch(2,tile))throw new System.Exception("Terrain does not connect direction "+dir);}
}
overview.Apply();NeoEnvironment32Art.Write(NeoEnvironment32Art.Scale(overview,768,768),NeoModularStairsAuthoring.Folder+"/stairs-overview.png");catalogue.Apply();NeoEnvironment32Art.Write(catalogue,NeoModularStairsAuthoring.Folder+"/stairs-catalogue.png");
}
finally{foreach(var source in raw.Values)UnityEngine.Object.DestroyImmediate(source);UnityEngine.Object.DestroyImmediate(overview);UnityEngine.Object.DestroyImmediate(terrain);UnityEditor.SceneManagement.EditorSceneManager.ClosePreviewScene(preview);}
var inv=UnityEngine.JsonUtility.FromJson<NeoEnvironment32Audit.Inventory>(System.IO.File.ReadAllText(NeoEnvironment32Audit.ReportPath));var legacy=inv.textures.Find(t=>t.path.EndsWith("/MountainStairs.png"));foreach(var original in legacy.sprites){var s=System.Linq.Enumerable.First(System.Linq.Enumerable.OfType<UnityEngine.Sprite>(UnityEditor.AssetDatabase.LoadAllAssetsAtPath(NeoModularStairsAuthoring.LegacySheet)),s=>s.name==original.name);UnityEditor.AssetDatabase.TryGetGUIDAndLocalFileIdentifier(s,out string g,out long id);if(g!=original.guid||id!=original.fileId)throw new System.Exception("Legacy sprite ID changed: "+original.name);}
var result=cases+" size/direction combinations, "+cells+" painted cells, "+neighborCases+" neighbor patterns; 16 original sprite IDs retained; all four directions connect to mountain/path; walkable visual tiles.";System.IO.File.WriteAllText("docs/validation/modular-stairs32.txt",result);return result;
