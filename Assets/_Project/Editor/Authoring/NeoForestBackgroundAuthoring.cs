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

/// <summary>Decorative forest in empty cells; never adds walkable ground or collision.</summary>
public static class NeoForestBackgroundAuthoring
{
    const string Folder = "Assets/_Project/Tiles/Vegetation";
    const string TilePath = Folder + "/ArboledaFondo.asset";
    const int Margin = 32;
    static readonly HashSet<TileBase> Background = new HashSet<TileBase>();

    static Tile BackgroundTile()
    {
        var tile = AssetDatabase.LoadAssetAtPath<Tile>(TilePath);
        if (tile != null) return tile;
        var source = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/_Project/Art/Environment/Sheets/treeForeground.png");
        if (source == null || source.width != 64 || source.height != 64)
            throw new InvalidOperationException("Expected the existing 64x64 tree canopy sheet.");
        // The opaque leafy centre of the existing canopy, not the trunk or transparent corners.
        // This is a sprite rectangle; the source PNG and existing sprite subdivisions are untouched.
        var sprite = Sprite.Create(source, new Rect(16, 16, 32, 32), new Vector2(.5f, .5f), 32, 0, SpriteMeshType.FullRect);
        sprite.name = "Arboleda — follaje de fondo";
        tile = ScriptableObject.CreateInstance<Tile>();
        tile.name = "ArboledaFondo";
        tile.sprite = sprite;
        tile.colliderType = Tile.ColliderType.None;
        tile.flags = TileFlags.LockColor;
        tile.color = new Color(.76f, .82f, .76f, 1);
        AssetDatabase.CreateAsset(tile, TilePath);
        AssetDatabase.AddObjectToAsset(sprite, tile);
        EditorUtility.SetDirty(tile); AssetDatabase.SaveAssetIfDirty(tile);
        return tile;
    }

    static string Fingerprint(Tilemap map, TileBase background)
    {
        var text = new StringBuilder();
        foreach (var p in map.cellBounds.allPositionsWithin)
        {
            var tile = map.GetTile(p);
            if (tile == null || Background.Contains(tile)) continue;
            AssetDatabase.TryGetGUIDAndLocalFileIdentifier(tile, out string guid, out long id);
            text.Append(p).Append(guid).Append(id).Append(map.GetTransformMatrix(p)).Append(map.GetColor(p));
        }
        using (var sha = SHA256.Create()) return BitConverter.ToString(sha.ComputeHash(Encoding.UTF8.GetBytes(text.ToString())));
    }

    [MenuItem("Neo/Mapa/Rellenar vacíos con arboleda de fondo")]
    public static string Apply()
    {
        if (EditorApplication.isPlaying) throw new InvalidOperationException("Detener Play para pintar el fondo.");
        var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        var maps = scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<Tilemap>(true)).ToArray();
        var floor = maps.Single(m => m.name == "Terrain");
        var foreground = maps.Single(m => m.name == "Foreground");
        var crowns = maps.Single(m => m.name == "Foreground LV1");
        if (foreground.GetComponent<Collider2D>() != null || crowns.GetComponent<Collider2D>() != null)
            throw new InvalidOperationException("Foreground must remain a decorative layer without a collider.");
        if (maps.Any(m => m.transform.localToWorldMatrix != floor.transform.localToWorldMatrix))
            throw new InvalidOperationException("Tilemap grids must share their cell coordinates.");
        string backup = "Backups/ForestBackground/" + scene.name + "-" + DateTime.UtcNow.ToString("yyyyMMdd-HHmmss-fff") + ".unity";
        Directory.CreateDirectory(Path.GetDirectoryName(backup));
        if (!EditorSceneManager.SaveScene(scene, backup, true)) throw new IOException("Could not preserve the current scene.");
        var background = BackgroundTile();
        Background.Clear(); Background.Add(background);
        background.color = new Color(.58f, .68f, .58f, 1);
        EditorUtility.SetDirty(background); AssetDatabase.SaveAssetIfDirty(background);
        var canopy = new Tile[4];
        for (int i = 0; i < canopy.Length; i++)
        {
            string path = Folder + "/ArboledaCopa_" + i + ".asset";
            canopy[i] = AssetDatabase.LoadAssetAtPath<Tile>(path);
            if (canopy[i] == null)
            {
                var source = AssetDatabase.LoadAssetAtPath<Tile>(Folder + "/treeForeground_" + i + ".asset");
                canopy[i] = ScriptableObject.CreateInstance<Tile>();
                canopy[i].name = "ArboledaCopa_" + i;
                canopy[i].sprite = source.sprite;
                canopy[i].colliderType = Tile.ColliderType.None;
                canopy[i].color = new Color(.82f, .9f, .82f, 1);
                AssetDatabase.CreateAsset(canopy[i], path);
            }
            Background.Add(canopy[i]);
        }
        var before = maps.ToDictionary(m => m, m => Fingerprint(m, background));
        var occupied = new HashSet<Vector3Int>();
        // Invisible collision blocks do not leave holes in the visual background.
        foreach (var map in maps.Where(m => m.name != "Colliders" && m.GetComponent<TilemapRenderer>() != null))
        foreach (var p in map.cellBounds.allPositionsWithin)
            if (map.GetTile(p) != null && !Background.Contains(map.GetTile(p))) occupied.Add(p);
        if (occupied.Count == 0) throw new InvalidOperationException("No painted map found.");
        int x0 = occupied.Min(p => p.x) - Margin, x1 = occupied.Max(p => p.x) + Margin;
        int y0 = occupied.Min(p => p.y) - Margin, y1 = occupied.Max(p => p.y) + Margin;
        if ((long)(x1 - x0 + 1) * (y1 - y0 + 1) > 100000)
            throw new InvalidOperationException("Unexpectedly large map; inspect the scene bounds first.");
        Undo.RegisterCompleteObjectUndo(foreground, "Rellenar fondo de arboleda");
        Undo.RegisterCompleteObjectUndo(crowns, "Componer copas de arboleda de fondo");
        foreach (var map in new[] { foreground, crowns })
        {
            var old = map.cellBounds;
            foreach (var p in old.allPositionsWithin)
                if (Background.Contains(map.GetTile(p))) map.SetTile(p, null);
        }
        var changes = new List<TileChangeData>();
        for (int y = y0; y <= y1; y++)
        for (int x = x0; x <= x1; x++)
        {
            var p = new Vector3Int(x, y, 0);
            if (occupied.Contains(p)) continue;
            // Mirrored neighbours share their edge pixels, avoiding seams in the foliage.
            var matrix = Matrix4x4.Scale(new Vector3((x & 1) == 0 ? 1 : -1, (y & 1) == 0 ? 1 : -1, 1));
            changes.Add(new TileChangeData(p, background, Color.white, matrix));
        }
        foreground.SetTiles(changes.ToArray(), false);
        var tops = new List<TileChangeData>();
        // Whole existing 2x2 crowns in staggered rows, over the darker opaque foliage.
        for (int y = y0; y < y1; y += 2)
        for (int x = x0 + ((y / 2) & 1); x < x1; x += 2)
        {
            var cells = new[] { new Vector3Int(x, y + 1, 0), new Vector3Int(x + 1, y + 1, 0),
                new Vector3Int(x, y, 0), new Vector3Int(x + 1, y, 0) };
            if (cells.Any(occupied.Contains)) continue;
            for (int i = 0; i < cells.Length; i++) tops.Add(new TileChangeData(cells[i], canopy[i], Color.white, Matrix4x4.identity));
        }
        crowns.SetTiles(tops.ToArray(), false);
        foreground.CompressBounds();
        crowns.CompressBounds();
        foreach (var map in maps)
            if (before[map] != Fingerprint(map, background))
                throw new InvalidOperationException("An existing tile changed on " + map.name + "; undo the background operation.");
        EditorSceneManager.MarkSceneDirty(scene);
        if (!EditorSceneManager.SaveScene(scene)) throw new IOException("Could not save the background.");
        Directory.CreateDirectory("docs/validation");
        string report = JsonUtility.ToJson(new Report { scene = scene.path, backup = backup,
            paintedCells = changes.Count, crownCells = tops.Count, protectedCells = occupied.Count, margin = Margin,
            existingTilesUnchanged = true, noNewWalkableCells = true, noNewColliders = true }, true);
        File.WriteAllText("docs/validation/forest-background.json", report);
        return report;
    }

    [Serializable] sealed class Report
    {
        public string scene, backup;
        public int paintedCells, crownCells, protectedCells, margin;
        public bool existingTilesUnchanged, noNewWalkableCells, noNewColliders;
    }
}
