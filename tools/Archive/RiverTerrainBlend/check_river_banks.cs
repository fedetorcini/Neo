var config=UnityEditor.AssetDatabase.LoadAssetAtPath<NeoRiverEnvironment>(NeoRiverEnvironmentAuthoring.Config);
if(config==null||config.grass==null||config.sand==null||config.soil==null)throw new System.Exception("Faltan materiales de orilla.");
var results=new System.Collections.Generic.List<string>();
float previous=-1;
for(int level=0;level<4;level++){
var color=(UnityEngine.Color)config.Finish((long)level<<24,16,16,32,new UnityEngine.Color32(18,188,232,255),new NeoRiverEnvironment.ShorePixel{blend=1});
float luminance=.2126f*color.r+.7152f*color.g+.0722f*color.b;
if(luminance<=previous)throw new System.Exception("Los niveles bajos no se oscurecen.");previous=luminance;
results.Add($"N{level}: luminancia {luminance:F3}; velocidad {10*config.Speed(level):F2} FPS.");
}
var scene=UnityEditor.SceneManagement.EditorSceneManager.OpenPreviewScene(NeoRiverEnvironmentAuthoring.ScenePath);
try{
var maps=scene.GetRootGameObjects().SelectMany(r=>r.GetComponentsInChildren<UnityEngine.Tilemaps.Tilemap>()).ToArray();var river=maps.Single(m=>m.name=="Rio");NeoRiverTile.RefreshAll(maps);
int[] expected={0,2,1};
for(int group=0;group<3;group++){
var p=new UnityEngine.Vector3Int(2+group*10,18,0);long key=config.Encode(river,p,3);
if((key>>58&3)!=expected[group])throw new System.Exception("Superficie incorrecta: grupo "+group+" / "+(key>>58&3));
var shore=config.ShoreFor(key,32);
if(!(shore[16*32].blend<shore[16*32+15].blend&&shore[16*32+15].blend<shore[16*32+31].blend))throw new System.Exception("La orilla no transiciona hacia el cauce.");
var middleKey=config.Encode(river,p+UnityEngine.Vector3Int.right,3);var middle=config.ShoreFor(middleKey,32);
if(System.Math.Abs(shore[16*32+31].blend-middle[16*32].blend)>.05f)throw new System.Exception("Costura entre bandas de orilla.");
}
int cells=0;
foreach(var p in river.cellBounds.allPositionsWithin){if(!river.HasTile(p))continue;cells++;if(river.GetSprite(p)==null||river.GetColliderType(p)!=UnityEngine.Tilemaps.Tile.ColliderType.None)throw new System.Exception("Celda inválida "+p);}
var profile=river.GetTile<NeoRiverTile>(new UnityEngine.Vector3Int(14,18,0)).visualProfile;int count=profile.CachedPieces;long bytes=profile.TextureBytes;river.RefreshAllTiles();if(count!=profile.CachedPieces||bytes!=profile.TextureBytes)throw new System.Exception("Caché inestable.");
results.Add($"PASS: pasto, tierra y arena detectados; franjas graduales y continuas entre celdas. {cells} celdas sin sprites vacíos ni colisión visual; caché estable.");
var cam=scene.GetRootGameObjects().SelectMany(r=>r.GetComponentsInChildren<UnityEngine.Camera>()).Single();cam.scene=scene;
var rt=new UnityEngine.RenderTexture(960,704,24);rt.Create();var old=UnityEngine.RenderTexture.active;cam.targetTexture=rt;
try{for(int f=0;f<16;f++){
river.animationFrameRate=0;foreach(var p in river.cellBounds.allPositionsWithin)if(river.HasTile(p))river.SetAnimationFrame(p,f);
cam.Render();UnityEngine.RenderTexture.active=rt;var image=new UnityEngine.Texture2D(960,704,UnityEngine.TextureFormat.RGBA32,false);image.ReadPixels(new UnityEngine.Rect(0,0,960,704),0,0);image.Apply();System.IO.File.WriteAllBytes(NeoRiverEnvironmentAuthoring.Evidence+"/frame-"+f.ToString("00")+".png",image.EncodeToPNG());UnityEngine.Object.DestroyImmediate(image);
}}finally{cam.targetTexture=null;UnityEngine.RenderTexture.active=old;rt.Release();UnityEngine.Object.DestroyImmediate(rt);}
}finally{UnityEditor.SceneManagement.EditorSceneManager.ClosePreviewScene(scene);}
results.Add("PASS: los niveles bajos son progresivamente más oscuros; velocidad de cada tramo uniforme por nivel.");
string result=string.Join("\n",results);System.IO.File.WriteAllText(NeoRiverEnvironmentAuthoring.Evidence+"/validation.txt",result);return result;
