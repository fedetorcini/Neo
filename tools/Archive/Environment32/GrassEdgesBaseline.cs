if(UnityEditor.EditorApplication.isPlaying)throw new System.Exception("Play activo");
var hash=NeoEnvironment32Audit.Layout();
UnityEditor.SessionState.SetString("NeoEnvironment32.ExpectedLayout",hash);
UnityEditor.SessionState.SetBool("NeoEnvironment32.IncludeTerrainRules",true);
UnityEditor.SessionState.SetBool("NeoEnvironment32.Pilot",false);
UnityEditor.SessionState.SetBool("NeoEnvironment32.Restore",false);
var backup="Backups/GrassEdges-"+System.DateTime.Now.ToString("yyyyMMdd-HHmmss");
var inv=UnityEngine.JsonUtility.FromJson<NeoEnvironment32Audit.Inventory>(NeoOrganizedFiles.ReadAllText(NeoEnvironment32Audit.ReportPath));
foreach(var entry in inv.textures){foreach(var path in new[]{entry.path,entry.path+".meta"})if(NeoOrganizedFiles.Exists(path)){var dest=System.IO.Path.Combine(backup,path);NeoOrganizedDirectories.CreateDirectory(System.IO.Path.GetDirectoryName(dest));NeoOrganizedFiles.Copy(path,dest);}}
NeoOrganizedFiles.WriteAllText("docs/validation/grass-edges-baseline.txt","Backup: "+backup+"\nLayout: "+hash+"\nDirty: "+UnityEngine.SceneManagement.SceneManager.GetActiveScene().isDirty);
var plan=UnityEngine.JsonUtility.FromJson<NeoEnvironment32Art.Plan>(NeoOrganizedFiles.ReadAllText(NeoEnvironment32Art.Folder+"/layout.json"));
var raw=new UnityEngine.Texture2D(2,2);raw.LoadImage(NeoOrganizedFiles.ReadAllBytes(NeoEnvironment32Art.Folder+"/generated-terrain.png"));
var atlas=NeoEnvironment32Art.Scale(raw,512,256);var contact=new UnityEngine.Texture2D(32*8,32);
var names=new[]{"Pallete1_1","Pallete1_2","Pallete1_104","Pallete1_105","Pallete1_211","Pallete1_212","Pallete1_190","Pallete1_191"};
for(int i=0;i<names.Length;i++){var slot=plan.groups[0].slots.Find(s=>s.sprite.name==names[i]);contact.SetPixels(i*32,0,32,32,atlas.GetPixels(slot.column*32,(7-slot.row)*32,32,32));}
contact.Apply();NeoEnvironment32Art.Write(NeoEnvironment32Art.Scale(contact,1024,128),NeoEnvironment32Art.Folder+"/grass-generated-candidates.png");
UnityEngine.Object.DestroyImmediate(contact);UnityEngine.Object.DestroyImmediate(atlas);UnityEngine.Object.DestroyImmediate(raw);
return NeoOrganizedFiles.ReadAllText("docs/validation/grass-edges-baseline.txt");
