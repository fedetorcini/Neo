using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>Explicit, resumable migration. Does not construct or repaint any gameplay scene.</summary>
public static class NeoProjectOrganization
{
    const string Folder="docs/organization";
    [Serializable] public class SpriteState {public long id;public string name;public Rect rect;public Vector2 pivot;public Vector4 border;public float ppu;}
    [Serializable] public class AssetState {public string guid,path,hash,metaHash;public List<string> dependencies;public List<SpriteState> sprites=new List<SpriteState>();}
    [Serializable] public class Snapshot {public string sceneGuid,layout;public List<string> buildGuids=new List<string>();public List<bool> buildEnabled=new List<bool>();public List<AssetState> assets=new List<AssetState>();}
    static string Hash(string p){using(var h=SHA256.Create())return Convert.ToBase64String(h.ComputeHash(File.ReadAllBytes(p)));}
    public static string Before()
    {
        if(EditorApplication.isPlaying)throw new InvalidOperationException("Stop Play before organization.");
        if(File.Exists(Folder+"/before.json"))throw new InvalidOperationException("Baseline exists; do not overwrite.");
        var result=new Snapshot{sceneGuid=AssetDatabase.AssetPathToGUID(EditorSceneManager.GetActiveScene().path),layout=NeoEnvironment32Audit.Layout()};
        foreach(var scene in EditorBuildSettings.scenes){result.buildGuids.Add(AssetDatabase.AssetPathToGUID(scene.path));result.buildEnabled.Add(scene.enabled);}
        foreach(var move in NeoAssetCatalog.Data.moves)
        {
            string path=AssetDatabase.GUIDToAssetPath(move.guid);
            if(path!=move.original)throw new InvalidOperationException("Unexpected original location: "+move.original);
            var item=new AssetState{guid=move.guid,path=path,hash=Hash(path),metaHash=Hash(path+".meta"),dependencies=AssetDatabase.GetDependencies(path,true).Select(AssetDatabase.AssetPathToGUID).Where(g=>!string.IsNullOrEmpty(g)).OrderBy(g=>g).ToList()};
            if(AssetImporter.GetAtPath(path) is TextureImporter)
                foreach(var sprite in AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>())
                {AssetDatabase.TryGetGUIDAndLocalFileIdentifier(sprite,out string guid,out long id);item.sprites.Add(new SpriteState{id=id,name=sprite.name,rect=sprite.rect,pivot=sprite.pivot,border=sprite.border,ppu=sprite.pixelsPerUnit});}
            result.assets.Add(item);
        }
        File.WriteAllText(Folder+"/before.json",JsonUtility.ToJson(result,true));return result.assets.Count+" assets and "+result.assets.Sum(a=>a.sprites.Count)+" sprites recorded.";
    }
    public static string Migrate()
    {
        if(EditorApplication.isPlaying||!File.Exists(Folder+"/before.json"))throw new InvalidOperationException("Edit and baseline required.");
        foreach(var e in NeoAssetCatalog.Data.moves)
        {string source=AssetDatabase.GUIDToAssetPath(e.guid);if(source!=e.original&&source!=e.destination)throw new InvalidOperationException("Unexpected source "+e.original);if(source!=e.destination&&AssetDatabase.LoadMainAssetAtPath(e.destination)!=null)throw new InvalidOperationException("Destination occupied "+e.destination);}
        // Folder imports must finish before entering the bulk move transaction.
        foreach(var parent in NeoAssetCatalog.Data.moves.Select(e=>Path.GetDirectoryName(e.destination).Replace('\\','/')).Distinct().OrderBy(p=>p.Length))NeoOrganizedAssets.EnsureFolder(parent);
        int moved=0;
        EditorApplication.LockReloadAssemblies();AssetDatabase.DisallowAutoRefresh();AssetDatabase.StartAssetEditing();
        try
        {
            foreach(var e in NeoAssetCatalog.Data.moves.OrderBy(e=>e.destination.Split('/')[2]).ThenBy(e=>e.destination))
            {
                string source=AssetDatabase.GUIDToAssetPath(e.guid);if(source==e.destination)continue;
                NeoOrganizedAssets.EnsureFolder(Path.GetDirectoryName(e.destination).Replace('\\','/'));
                string error=AssetDatabase.MoveAsset(source,e.destination);if(!string.IsNullOrEmpty(error))throw new InvalidOperationException(error);
                File.AppendAllText(Folder+"/moves.tsv",e.guid+"\t"+e.original+"\t"+e.destination+"\n");moved++;
            }
        }
        finally{AssetDatabase.StopAssetEditing();AssetDatabase.AllowAutoRefresh();EditorApplication.UnlockReloadAssemblies();}
        var baseline=JsonUtility.FromJson<Snapshot>(File.ReadAllText(Folder+"/before.json"));
        EditorBuildSettings.scenes=baseline.buildGuids.Select((g,i)=>new EditorBuildSettingsScene(AssetDatabase.GUIDToAssetPath(g),baseline.buildEnabled[i])).ToArray();
        // Keep original folder GUIDs recoverable; only empty legacy trees are archived.
        foreach(string old in new[]{"animations","Creatures","Demo","Editor","ForestMock","GraphCaches","Pallete","Prefabs","Resources","Scenes","Scripts","Sprites","Temp","URPDefaultResources","Visual32","_Recovery"})
        {
            string path="Assets/"+old;if(!AssetDatabase.IsValidFolder(path))continue;
            if(Directory.GetFiles(path,"*",SearchOption.AllDirectories).Any(p=>!p.EndsWith(".meta")))throw new InvalidOperationException("Legacy folder still contains files: "+path);
            NeoOrganizedAssets.EnsureFolder("Assets/_Archive/OriginalFolders");string error=AssetDatabase.MoveAsset(path,"Assets/_Archive/OriginalFolders/"+old);if(!string.IsNullOrEmpty(error))throw new InvalidOperationException(error);
        }
        AssetDatabase.Refresh();return moved+" assets moved; build order preserved.";
    }
    public static string Validate()
    {
        var before=JsonUtility.FromJson<Snapshot>(File.ReadAllText(Folder+"/before.json"));var failures=new List<string>();int spriteCount=0;
        var userEdits=File.Exists(Folder+"/user-edits.json")?JsonUtility.FromJson<Snapshot>(File.ReadAllText(Folder+"/user-edits.json")):new Snapshot();
        foreach(var old in before.assets)
        {
            var expected=userEdits.assets.FirstOrDefault(e=>e.guid==old.guid)??old;
            string path=AssetDatabase.GUIDToAssetPath(old.guid);var move=NeoAssetCatalog.Data.moves.First(e=>e.guid==old.guid);
            if(path!=move.destination){failures.Add("Wrong destination: "+old.path);continue;}
            if(!path.EndsWith(".cs")&&Hash(path)!=expected.hash)failures.Add("Content changed: "+path);
            if(Hash(path+".meta")!=old.metaHash)failures.Add("Importer/meta changed: "+path);
            var deps=AssetDatabase.GetDependencies(path,true).Select(AssetDatabase.AssetPathToGUID).Where(g=>!string.IsNullOrEmpty(g)).OrderBy(g=>g);
            if(!deps.SequenceEqual(expected.dependencies))failures.Add("Dependencies changed: "+path);
            if(old.sprites.Count>0)
            {
                var current=AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>().ToDictionary(s=>{AssetDatabase.TryGetGUIDAndLocalFileIdentifier(s,out string g,out long id);return id;});
                foreach(var sprite in old.sprites)
                {if(!current.TryGetValue(sprite.id,out var s)||s.name!=sprite.name||s.rect!=sprite.rect||s.pivot!=sprite.pivot||s.border!=sprite.border||s.pixelsPerUnit!=sprite.ppu)failures.Add("Sprite changed: "+path+" / "+sprite.name);spriteCount++;}
            }
        }
        // The old audit includes open Tile Palette preview scenes. Validate the actual
        // forest against its byte-identical saved scene, independent of palette caches.
        string scenePath=AssetDatabase.GUIDToAssetPath(before.sceneGuid);
        var preview=EditorSceneManager.OpenPreviewScene(scenePath);
        try{if(SceneLayout(EditorSceneManager.GetActiveScene())!=SceneLayout(preview))failures.Add("Active forest differs from saved forest");}
        finally{EditorSceneManager.ClosePreviewScene(preview);}
        var build=EditorBuildSettings.scenes;
        if(!build.Select(s=>AssetDatabase.AssetPathToGUID(s.path)).SequenceEqual(before.buildGuids)||!build.Select(s=>s.enabled).SequenceEqual(before.buildEnabled))failures.Add("Build order changed");
        string report=before.assets.Count+" asset GUIDs, "+spriteCount+" sprites, build order and forest layout checked. "+userEdits.assets.Count+" explicitly approved user-edited files checked separately.\n"+string.Join("\n",failures);
        File.WriteAllText(Folder+"/validation.txt",report);if(failures.Count>0)throw new InvalidOperationException(report);return report;
    }
    static string SceneLayout(UnityEngine.SceneManagement.Scene scene)
    {
        var b=new System.Text.StringBuilder();
        foreach(var map in scene.GetRootGameObjects().SelectMany(o=>o.GetComponentsInChildren<UnityEngine.Tilemaps.Tilemap>(true)).OrderBy(m=>m.name))
        {
            b.Append(map.name).Append(map.transform.localToWorldMatrix).Append(map.color).Append(map.gameObject.layer);
            var r=map.GetComponent<UnityEngine.Tilemaps.TilemapRenderer>();if(r!=null)b.Append(r.sortingLayerID).Append(r.sortingOrder).Append(r.enabled);
            var c=map.GetComponent<UnityEngine.Tilemaps.TilemapCollider2D>();if(c!=null)b.Append(c.enabled).Append(c.isTrigger);
            foreach(var p in map.cellBounds.allPositionsWithin){var tile=map.GetTile(p);if(tile==null)continue;AssetDatabase.TryGetGUIDAndLocalFileIdentifier(tile,out string guid,out long id);b.Append(p).Append(guid).Append(id).Append(map.GetTransformMatrix(p)).Append(map.GetColor(p));}
        }
        using(var hash=SHA256.Create())return Convert.ToBase64String(hash.ComputeHash(System.Text.Encoding.UTF8.GetBytes(b.ToString())));
    }
    public static string RollbackMoves()
    {
        foreach(var e in NeoAssetCatalog.Data.moves.AsEnumerable().Reverse())
        {string p=AssetDatabase.GUIDToAssetPath(e.guid);if(p==e.destination){NeoOrganizedAssets.EnsureFolder(Path.GetDirectoryName(e.original).Replace('\\','/'));string error=AssetDatabase.MoveAsset(p,e.original);if(!string.IsNullOrEmpty(error))throw new InvalidOperationException(error);}}
        return "Moves rolled back. Restore modified source files from the recorded backup if needed.";
    }
}
