using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using Newtonsoft.Json;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;
using Object = UnityEngine.Object;

public static class NeoAstarGridMigration
{
    public const string Backup="Backups/AstarGridMovement-20261029";
    public const string Evidence="docs/validation/astar-grid-movement";

    public static string Snapshot(Scene scene)
    {
        string At(Transform t) => t==null?"":At(t.parent)+"/"+t.name+"["+t.GetSiblingIndex()+"]";
        var roots=scene.GetRootGameObjects();var text=new StringBuilder();
        foreach(var motor in roots.SelectMany(r=>r.GetComponentsInChildren<NeoGridMotor>(true)).OrderBy(m=>At(m.transform)))
            text.AppendLine($"actor:{At(motor.transform)}|{motor.transform.position:F6}|{motor.transform.localScale:F6}|{motor.speed:R}|{motor.footprint}|{At(motor.visual)}|{At(motor.board!=null?motor.board.transform:null)}");
        foreach(var map in roots.SelectMany(r=>r.GetComponentsInChildren<Tilemap>(true)).OrderBy(m=>At(m.transform)))
        {
            text.AppendLine($"map:{At(map.transform)}|{map.transform.position:F6}");
            foreach(var p in map.cellBounds.allPositionsWithin)if(map.HasTile(p))
                text.AppendLine($"{p}|{AssetDatabase.GetAssetPath(map.GetTile(p))}|{map.GetColliderType(p)}|{map.GetColor(p)}|{map.GetTransformMatrix(p)}");
        }
        using(var sha=SHA256.Create())return BitConverter.ToString(sha.ComputeHash(Encoding.UTF8.GetBytes(text.ToString()))).Replace("-","");
    }

    static int Add(GameObject root)
    {
        int count=0;
        foreach(var motor in root.GetComponentsInChildren<NeoGridMotor>(true))
        {
            var mover=motor.GetComponent<NeoGridAstarMover>();
            if(mover==null){mover=motor.gameObject.AddComponent<NeoGridAstarMover>();count++;}
            mover.ConfigureForGrid();
            EditorUtility.SetDirty(mover);
        }
        return count;
    }

    public static string Apply()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode)throw new InvalidOperationException("Salir de Play antes de migrar.");
        if(!File.Exists(Backup+"/forest-unsaved-copy.unity"))throw new InvalidOperationException("Falta el respaldo del bosque abierto.");
        Directory.CreateDirectory(Evidence);
        var open=Enumerable.Range(0,SceneManager.sceneCount).Select(SceneManager.GetSceneAt).ToArray();
        var before=open.Select(s=>new {path=s.path,signature=Snapshot(s),dirty=s.isDirty}).ToArray();
        File.WriteAllText(Evidence+"/open-scenes-before.json",JsonConvert.SerializeObject(before,Formatting.Indented));
        var paths=JsonConvert.DeserializeObject<string[]>(File.ReadAllText(Backup+"/assets.json")).Where(p=>p.StartsWith("Assets/_Project/")).ToArray();
        var report=new List<object>();
        foreach(var path in paths.Where(p=>p.EndsWith(".prefab")))
        {
            var root=PrefabUtility.LoadPrefabContents(path);
            try
            {
                int added=Add(root);
                // Unity may materialize a newly required component during deserialization.
                // Save it even when Add() did not need to create it explicitly.
                PrefabUtility.SaveAsPrefabAsset(root,path);
                report.Add(new{path,added,actors=root.GetComponentsInChildren<NeoGridMotor>(true).Length});
            }
            finally{PrefabUtility.UnloadPrefabContents(root);}
        }
        foreach(var path in paths.Where(p=>p.EndsWith(".unity")))
        {
            // Open scenes receive components below, keeping their unsaved edits in the Editor.
            // Required components also materialize when an older saved scene is loaded.
            if(open.Any(s=>s.path==path))continue;
            var previous=SceneManager.GetActiveScene();
            var scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Additive);
            try
            {
                string signature=Snapshot(scene);int added=scene.GetRootGameObjects().Sum(Add);
                if(Snapshot(scene)!=signature)throw new InvalidOperationException("La migración cambió terreno o configuración de actores: "+path);
                if(!EditorSceneManager.SaveScene(scene))throw new IOException("No se pudo guardar "+path);
                report.Add(new{path,added,signature});
            }
            finally
            {
                SceneManager.SetActiveScene(previous);EditorSceneManager.CloseScene(scene,true);
            }
        }
        foreach(var scene in open)
        {
            int added=scene.GetRootGameObjects().Sum(Add);
            EditorSceneManager.MarkSceneDirty(scene);
            if(Snapshot(scene)!=before.Single(s=>s.path==scene.path).signature)throw new InvalidOperationException("Cambió el bosque abierto.");
            report.Add(new{path=scene.path+" (abierta, sin guardar)",added,signature=Snapshot(scene)});
        }
        File.WriteAllText(Evidence+"/migration.json",JsonConvert.SerializeObject(report,Formatting.Indented));
        return File.ReadAllText(Evidence+"/migration.json");
    }
}
