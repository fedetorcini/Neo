if(UnityEditor.EditorApplication.isPlaying)throw new System.Exception("Stop Play before updating assets");
var hash=NeoEnvironment32Audit.Layout();UnityEditor.SessionState.SetString("NeoEnvironment32.ExpectedLayout",hash);
UnityEditor.SessionState.SetBool("NeoEnvironment32.IncludeTerrainRules",true);UnityEditor.SessionState.SetBool("NeoEnvironment32.IncludePond",true);UnityEditor.SessionState.SetBool("NeoEnvironment32.Pilot",false);UnityEditor.SessionState.SetBool("NeoEnvironment32.Restore",false);
var backup="Backups/SandPond-"+System.DateTime.Now.ToString("yyyyMMdd-HHmmss");
var inv=UnityEngine.JsonUtility.FromJson<NeoEnvironment32Audit.Inventory>(NeoOrganizedFiles.ReadAllText(NeoEnvironment32Audit.ReportPath));
var paths=new System.Collections.Generic.List<string>();foreach(var t in inv.textures){paths.Add(t.path);paths.Add(t.path+".meta");}paths.Add("Assets/Sprites/AniamtedTiles/Pond.asset");paths.Add("Assets/Sprites/AniamtedTiles/Pond.asset.meta");
foreach(var path in paths)if(NeoOrganizedFiles.Exists(path)){var dest=System.IO.Path.Combine(backup,path);NeoOrganizedDirectories.CreateDirectory(System.IO.Path.GetDirectoryName(dest));NeoOrganizedFiles.Copy(path,dest);}
NeoOrganizedFiles.WriteAllText("docs/validation/sand-pond-baseline.txt","Backup: "+backup+"\nLayout: "+hash+"\nDirty: "+UnityEngine.SceneManagement.SceneManager.GetActiveScene().isDirty);
return backup;
