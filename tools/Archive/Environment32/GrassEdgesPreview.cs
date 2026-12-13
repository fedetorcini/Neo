var inv=UnityEngine.JsonUtility.FromJson<NeoEnvironment32Audit.Inventory>(NeoOrganizedFiles.ReadAllText(NeoEnvironment32Audit.ReportPath));
var names=new[]{"Pallete1_1","Pallete1_2","Pallete1_104","Pallete1_105","Pallete1_211","Pallete1_212"};
var src=new UnityEngine.Texture2D(2,2);src.LoadImage(NeoOrganizedFiles.ReadAllBytes(NeoEnvironment32Art.Folder+"/staged/Assets/Sprites/AniamtedTiles/Pallete1.png"));
var dest=new UnityEngine.Texture2D(192,32);
for(int i=0;i<names.Length;i++){var s=inv.textures.Find(t=>t.path.EndsWith("/Pallete1.png")).sprites.Find(s=>s.name==names[i]);dest.SetPixels(i*32,0,32,32,src.GetPixels((int)s.rect.x*2,(int)s.rect.y*2,32,32));}
dest.Apply();NeoEnvironment32Art.Write(NeoEnvironment32Art.Scale(dest,768,128),NeoEnvironment32Art.Folder+"/grass-edges-after.png");
UnityEngine.Object.DestroyImmediate(src);UnityEngine.Object.DestroyImmediate(dest);
return "Prepared";
