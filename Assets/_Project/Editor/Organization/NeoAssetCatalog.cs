using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

/// <summary>GUID-backed catalog. Historical inventories keep their original paths.</summary>
public static class NeoAssetCatalog
{
    public const string ManifestPath="docs/organization/asset-map.json";
    [Serializable] public class Entry { public string original,destination,guid,sha256; }
    [Serializable] public class Manifest { public string backup;public List<Entry> moves,folders,external,aliases; }
    static Manifest manifest;
    public static Manifest Data=>manifest??(manifest=JsonUtility.FromJson<Manifest>(System.IO.File.ReadAllText(ManifestPath)));
    public static string Resolve(string path)
    {
        if(string.IsNullOrEmpty(path))return path;
        path=path.Replace('\\','/');
        if(path.EndsWith(".meta",StringComparison.Ordinal))return Resolve(path.Substring(0,path.Length-5))+".meta";
        var entry=Data.moves.FirstOrDefault(e=>e.original==path);
        if(entry==null)entry=Data.aliases?.FirstOrDefault(e=>e.original==path);
        if(entry!=null){string current=AssetDatabase.GUIDToAssetPath(entry.guid);return string.IsNullOrEmpty(current)?entry.destination:current;}
        foreach(var e in Data.external.OrderByDescending(e=>e.original.Length))
            if(path==e.original||path.StartsWith(e.original+"/",StringComparison.Ordinal))return e.destination+path.Substring(e.original.Length);
        foreach(var e in Data.folders.OrderByDescending(e=>e.original.Length))
            if(path==e.original||path.StartsWith(e.original+"/",StringComparison.Ordinal))return e.destination+path.Substring(e.original.Length);
        return path;
    }
    public static string Original(string path)
    {
        if(string.IsNullOrEmpty(path))return path;
        var entry=Data.moves.FirstOrDefault(e=>e.destination==path);
        return entry?.original??path;
    }
    public static AssetImporter ImporterAtPath(string path)=>AssetImporter.GetAtPath(Resolve(path));
    public static void Reload()=>manifest=null;
}

// Transitional facade for existing authoring tools. New code can use Resolve/real AssetDatabase.
public static class NeoOrganizedAssets
{
    public static T LoadAssetAtPath<T>(string p) where T:UnityEngine.Object=>AssetDatabase.LoadAssetAtPath<T>(NeoAssetCatalog.Resolve(p));
    public static UnityEngine.Object LoadAssetAtPath(string p,Type t)=>AssetDatabase.LoadAssetAtPath(NeoAssetCatalog.Resolve(p),t);
    public static UnityEngine.Object[] LoadAllAssetsAtPath(string p)=>AssetDatabase.LoadAllAssetsAtPath(NeoAssetCatalog.Resolve(p));
    public static UnityEngine.Object LoadMainAssetAtPath(string p)=>AssetDatabase.LoadMainAssetAtPath(NeoAssetCatalog.Resolve(p));
    public static string GetAssetPath(UnityEngine.Object o)=>NeoAssetCatalog.Original(AssetDatabase.GetAssetPath(o));
    public static string GUIDToAssetPath(string g)=>NeoAssetCatalog.Original(AssetDatabase.GUIDToAssetPath(g));
    public static string AssetPathToGUID(string p)=>AssetDatabase.AssetPathToGUID(NeoAssetCatalog.Resolve(p));
    public static string[] GetDependencies(string p,bool recursive)=>AssetDatabase.GetDependencies(NeoAssetCatalog.Resolve(p),recursive).Select(NeoAssetCatalog.Original).ToArray();
    public static string[] FindAssets(string filter)=>AssetDatabase.FindAssets(filter);
    public static string[] FindAssets(string filter,string[] paths)=>AssetDatabase.FindAssets(filter,paths.Select(NeoAssetCatalog.Resolve).Distinct().ToArray());
    public static bool IsValidFolder(string p)=>AssetDatabase.IsValidFolder(NeoAssetCatalog.Resolve(p));
    public static void EnsureFolder(string p)
    {
        if(AssetDatabase.IsValidFolder(p))return;
        var parent=Path.GetDirectoryName(p).Replace('\\','/');EnsureFolder(parent);AssetDatabase.CreateFolder(parent,Path.GetFileName(p));
    }
    public static string CreateFolder(string parent,string name){var p=NeoAssetCatalog.Resolve(parent+"/"+name);EnsureFolder(p);return AssetDatabase.AssetPathToGUID(p);}
    public static void CreateAsset(UnityEngine.Object o,string p){p=NeoAssetCatalog.Resolve(p);EnsureFolder(Path.GetDirectoryName(p).Replace('\\','/'));AssetDatabase.CreateAsset(o,p);}
    public static bool DeleteAsset(string p)=>AssetDatabase.DeleteAsset(NeoAssetCatalog.Resolve(p));
    public static bool CopyAsset(string a,string b){b=NeoAssetCatalog.Resolve(b);EnsureFolder(Path.GetDirectoryName(b).Replace('\\','/'));return AssetDatabase.CopyAsset(NeoAssetCatalog.Resolve(a),b);}
    public static string GenerateUniqueAssetPath(string p)=>AssetDatabase.GenerateUniqueAssetPath(NeoAssetCatalog.Resolve(p));
    public static void ImportAsset(string p)=>AssetDatabase.ImportAsset(NeoAssetCatalog.Resolve(p));
    public static void ImportAsset(string p,ImportAssetOptions options)=>AssetDatabase.ImportAsset(NeoAssetCatalog.Resolve(p),options);
    public static void AddObjectToAsset(UnityEngine.Object o,UnityEngine.Object owner)=>AssetDatabase.AddObjectToAsset(o,owner);
    public static void AddObjectToAsset(UnityEngine.Object o,string p)=>AssetDatabase.AddObjectToAsset(o,NeoAssetCatalog.Resolve(p));
    public static void RemoveObjectFromAsset(UnityEngine.Object o)=>AssetDatabase.RemoveObjectFromAsset(o);
    public static bool Contains(UnityEngine.Object o)=>AssetDatabase.Contains(o);
    public static bool TryGetGUIDAndLocalFileIdentifier(UnityEngine.Object o,out string guid,out long id)=>AssetDatabase.TryGetGUIDAndLocalFileIdentifier(o,out guid,out id);
    public static void SaveAssets()=>AssetDatabase.SaveAssets();
    public static void SaveAssetIfDirty(UnityEngine.Object o)=>AssetDatabase.SaveAssetIfDirty(o);
    public static void Refresh()=>AssetDatabase.Refresh();
}

public static class NeoOrganizedScenes
{
    public static UnityEngine.SceneManagement.Scene OpenScene(string p,UnityEditor.SceneManagement.OpenSceneMode mode=UnityEditor.SceneManagement.OpenSceneMode.Single)=>UnityEditor.SceneManagement.EditorSceneManager.OpenScene(NeoAssetCatalog.Resolve(p),mode);
    public static bool SaveScene(UnityEngine.SceneManagement.Scene scene,string path="",bool saveAsCopy=false)=>UnityEditor.SceneManagement.EditorSceneManager.SaveScene(scene,string.IsNullOrEmpty(path)?path:NeoAssetCatalog.Resolve(path),saveAsCopy);
    public static UnityEngine.SceneManagement.Scene GetSceneByPath(string p)=>UnityEditor.SceneManagement.EditorSceneManager.GetSceneByPath(NeoAssetCatalog.Resolve(p));
}
public static class NeoOrganizedPrefabs
{
    public static GameObject LoadPrefabContents(string p)=>PrefabUtility.LoadPrefabContents(NeoAssetCatalog.Resolve(p));
    public static GameObject SaveAsPrefabAsset(GameObject o,string p){p=NeoAssetCatalog.Resolve(p);NeoOrganizedAssets.EnsureFolder(Path.GetDirectoryName(p).Replace('\\','/'));return PrefabUtility.SaveAsPrefabAsset(o,p);}
}

public static class NeoOrganizedFiles
{
    public static bool Exists(string p)=>System.IO.File.Exists(NeoAssetCatalog.Resolve(p));
    public static byte[] ReadAllBytes(string p)=>System.IO.File.ReadAllBytes(NeoAssetCatalog.Resolve(p));
    public static string ReadAllText(string p)=>System.IO.File.ReadAllText(NeoAssetCatalog.Resolve(p));
    public static string[] ReadAllLines(string p)=>System.IO.File.ReadAllLines(NeoAssetCatalog.Resolve(p));
    public static void WriteAllBytes(string p,byte[] b)=>System.IO.File.WriteAllBytes(NeoAssetCatalog.Resolve(p),b);
    public static void WriteAllText(string p,string s)=>System.IO.File.WriteAllText(NeoAssetCatalog.Resolve(p),s);
    public static void WriteAllLines(string p,IEnumerable<string> s)=>System.IO.File.WriteAllLines(NeoAssetCatalog.Resolve(p),s);
    public static void Copy(string a,string b)=>System.IO.File.Copy(NeoAssetCatalog.Resolve(a),NeoAssetCatalog.Resolve(b));
    public static void Copy(string a,string b,bool overwrite)=>System.IO.File.Copy(NeoAssetCatalog.Resolve(a),NeoAssetCatalog.Resolve(b),overwrite);
}
public static class NeoOrganizedDirectories
{
    public static DirectoryInfo CreateDirectory(string p)=>System.IO.Directory.CreateDirectory(NeoAssetCatalog.Resolve(p));
    public static string[] GetFiles(string p)=>System.IO.Directory.GetFiles(NeoAssetCatalog.Resolve(p));
    public static string[] GetFiles(string p,string pattern)=>System.IO.Directory.GetFiles(NeoAssetCatalog.Resolve(p),pattern);
    public static string[] GetFiles(string p,string pattern,SearchOption option)=>System.IO.Directory.GetFiles(NeoAssetCatalog.Resolve(p),pattern,option);
}
