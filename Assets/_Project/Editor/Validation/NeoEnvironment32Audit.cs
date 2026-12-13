using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Tilemaps;

/// <summary>Read-only inventory and validation for the in-place environment art migration.</summary>
public static class NeoEnvironment32Audit
{
    public const string ReportPath="docs/validation/environment32-inventory.json";
    [Serializable] public class SpriteEntry { public string name,guid,path; public long fileId; public Rect rect; public Vector2 pivot; public Vector4 border; public float ppu; }
    [Serializable] public class TextureEntry { public string path; public int width,height; public float ppu; public List<SpriteEntry> sprites=new List<SpriteEntry>(); }
    [Serializable] public class TileEntry { public string path,guid,type; public int cells; public List<SpriteEntry> sprites=new List<SpriteEntry>(); }
    [Serializable] public class Inventory { public string scene,backup,layoutHash; public List<TileEntry> tiles=new List<TileEntry>(); public List<TextureEntry> textures=new List<TextureEntry>(); }

    static string Hash(string text) { using(var sha=SHA256.Create())return BitConverter.ToString(sha.ComputeHash(Encoding.UTF8.GetBytes(text))).Replace("-",""); }
    public static string Layout()
    {
        var b=new StringBuilder();
        foreach(var map in UnityEngine.Object.FindObjectsByType<Tilemap>().OrderBy(m=>m.name))
        {
            b.Append(map.name).Append(map.transform.localToWorldMatrix).Append(map.color).Append(map.gameObject.layer);
            var r=map.GetComponent<TilemapRenderer>();if(r!=null)b.Append(r.sortingLayerID).Append(r.sortingOrder).Append(r.enabled);
            var collider=map.GetComponent<TilemapCollider2D>();if(collider!=null)b.Append(collider.enabled).Append(collider.isTrigger);
            foreach(var p in map.cellBounds.allPositionsWithin)
            {
                var tile=map.GetTile(p);if(tile==null)continue;
                NeoOrganizedAssets.TryGetGUIDAndLocalFileIdentifier(tile,out string guid,out long id);
                b.Append(p).Append(guid).Append(id).Append(map.GetTransformMatrix(p)).Append(map.GetColor(p));
            }
        }
        return Hash(b.ToString());
    }
    static SpriteEntry Entry(Sprite sprite)
    {
        NeoOrganizedAssets.TryGetGUIDAndLocalFileIdentifier(sprite,out string guid,out long id);
        return new SpriteEntry {name=sprite.name,guid=guid,fileId=id,path=NeoOrganizedAssets.GetAssetPath(sprite),rect=sprite.rect,pivot=sprite.pivot,border=sprite.border,ppu=sprite.pixelsPerUnit};
    }
    public static string InventoryAndBackup()
    {
        var scene=EditorSceneManager.GetActiveScene();
        if(EditorApplication.isPlaying||scene.path!=NeoAssetCatalog.Resolve("Assets/Scenes/Visual32BosqueDelCauce.unity")||scene.isDirty)throw new InvalidOperationException("Se requiere la escena objetivo guardada en Edit.");
        if(NeoOrganizedFiles.Exists(ReportPath))throw new InvalidOperationException("Ya existe inventario: no sobrescribir la referencia inicial.");
        var result=new Inventory {scene=scene.path,backup="Backups/Environment32-"+DateTime.Now.ToString("yyyyMMdd-HHmmss"),layoutHash=Layout()};
        var counts=new Dictionary<TileBase,int>();
        foreach(var map in UnityEngine.Object.FindObjectsByType<Tilemap>())foreach(var tile in map.GetTilesBlock(map.cellBounds))
            if(tile!=null)counts[tile]=counts.TryGetValue(tile,out int n)?n+1:1;
        var textures=new HashSet<string>();var files=new HashSet<string>{scene.path};
        foreach(var pair in counts.OrderBy(p=>NeoOrganizedAssets.GetAssetPath(p.Key)))
        {
            var tile=pair.Key;string path=NeoOrganizedAssets.GetAssetPath(tile);files.Add(path);
            var entry=new TileEntry {path=path,guid=NeoOrganizedAssets.AssetPathToGUID(path),type=tile.GetType().Name,cells=pair.Value};
            var so=new SerializedObject(tile);var iterator=so.GetIterator();
            while(iterator.Next(true))if(iterator.propertyType==SerializedPropertyType.ObjectReference&&iterator.objectReferenceValue is Sprite sprite)entry.sprites.Add(Entry(sprite));
            foreach(var dep in NeoOrganizedAssets.GetDependencies(path,true))
                if(dep.EndsWith(".png",StringComparison.OrdinalIgnoreCase)){textures.Add(dep);files.Add(dep);}
            result.tiles.Add(entry);
        }
        // Localized mission props are part of the environment, characters are not.
        foreach(var rock in UnityEngine.Object.FindObjectsByType<NeoPushRock>())
        {
            var sprite=rock.GetComponentInChildren<SpriteRenderer>()?.sprite;
            if(sprite!=null){string path=NeoOrganizedAssets.GetAssetPath(sprite);if(path.EndsWith(".png")){textures.Add(path);files.Add(path);}}
        }
        foreach(var path in textures.OrderBy(p=>p))
        {
            var texture=NeoOrganizedAssets.LoadAssetAtPath<Texture2D>(path);var importer=(TextureImporter)NeoAssetCatalog.ImporterAtPath(path);
            var item=new TextureEntry {path=path,width=texture.width,height=texture.height,ppu=importer.spritePixelsPerUnit};
            foreach(var sprite in NeoOrganizedAssets.LoadAllAssetsAtPath(path).OfType<Sprite>())item.sprites.Add(Entry(sprite));
            result.textures.Add(item);
        }
        foreach(var path in new[]{"Assets/Scripts/Tiles/NeoRiverTile.cs","Assets/Scripts/Tiles/NeoShoreTile.cs","Assets/Editor/NeoShoreTileBaker.cs"})files.Add(path);
        foreach(var path in files.ToArray())if(NeoOrganizedFiles.Exists(path+".meta"))files.Add(path+".meta");
        foreach(var path in files){string dest=Path.Combine(result.backup,path);NeoOrganizedDirectories.CreateDirectory(Path.GetDirectoryName(dest));NeoOrganizedFiles.Copy(path,dest);}
        NeoOrganizedDirectories.CreateDirectory(Path.GetDirectoryName(ReportPath));NeoOrganizedFiles.WriteAllText(ReportPath,JsonUtility.ToJson(result,true));
        NeoOrganizedFiles.WriteAllText(Path.Combine(result.backup,"inventory.json"),JsonUtility.ToJson(result,true));
        return result.tiles.Count+" tiles; "+result.textures.Count+" texturas; respaldo "+result.backup;
    }
    public static string Validate(string expectedLayout=null)
    {
        var original=JsonUtility.FromJson<Inventory>(NeoOrganizedFiles.ReadAllText(ReportPath));
        if(string.IsNullOrEmpty(expectedLayout))expectedLayout=original.layoutHash;
        if(Layout()!=expectedLayout)throw new InvalidOperationException("La distribución lógica o las colisiones cambiaron.");
        int sprites=0;
        foreach(var source in original.textures)
        {
            var current=NeoOrganizedAssets.LoadAllAssetsAtPath(source.path).OfType<Sprite>().Select(Entry).ToDictionary(s=>s.fileId);
            foreach(var sprite in source.sprites)
            {
                if(!current.TryGetValue(sprite.fileId,out var actual)||actual.guid!=sprite.guid||actual.name!=sprite.name)throw new InvalidOperationException("Identidad perdida: "+source.path+" / "+sprite.name);
                if(Vector2.Distance(actual.rect.size/actual.ppu,sprite.rect.size/sprite.ppu)>.001f)throw new InvalidOperationException("Tamaño físico cambiado: "+sprite.name);
                sprites++;
            }
        }
        return "Layout conservado; "+sprites+" sprites conservan GUID, fileID, nombre y tamaño físico.";
    }
}
