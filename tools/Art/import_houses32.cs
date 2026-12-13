if (UnityEditor.EditorApplication.isPlaying) throw new System.Exception("Exit Play Mode before editing house tiles.");
string palettePath = "Assets/_Project/Palettes/05 Objetos.prefab";
string backupFolder = "Backups/Houses32-20261029";
System.Func<string> liveMapState = () => string.Join("\n", UnityEngine.Object.FindObjectsByType<UnityEngine.Tilemaps.Tilemap>(UnityEngine.FindObjectsInactive.Include, UnityEngine.FindObjectsSortMode.None)
    .OrderBy(m => m.gameObject.scene.path + "/" + m.name)
    .Select(m => {
        var cells = new System.Text.StringBuilder();
        int count = 0;
        foreach (var p in m.cellBounds.allPositionsWithin)
        {
            var t = m.GetTile(p);
            if (t == null) continue;
            count++;
            cells.Append(p).Append(UnityEditor.AssetDatabase.GetAssetPath(t)).Append(m.GetTransformMatrix(p)).Append(m.GetColor(p));
        }
        var sha = System.Security.Cryptography.SHA256.Create();
        return m.gameObject.scene.path + "/" + m.name + " " + count + " " + System.Convert.ToBase64String(sha.ComputeHash(System.Text.Encoding.UTF8.GetBytes(cells.ToString())));
    }));
string before = liveMapState();
System.IO.File.WriteAllText(backupFolder + "/live-map-before.txt", before);
UnityEditor.AssetDatabase.Refresh();
var specs = new[] {
    (name: "CasaTejas", columns: 3, rows: 4, x: 0, y: 4),
    (name: "CabanaAnciano", columns: 5, rows: 5, x: 6, y: 4)
};
var houses = new System.Collections.Generic.List<UnityEngine.Tilemaps.Tile[]>();
foreach (var spec in specs)
{
    string imagePath = "Assets/_Project/Art/Environment/Buildings32/" + spec.name + ".png";
    var importer = (UnityEditor.TextureImporter)UnityEditor.AssetImporter.GetAtPath(imagePath);
    importer.textureType = UnityEditor.TextureImporterType.Sprite;
    importer.spriteImportMode = UnityEditor.SpriteImportMode.Multiple;
    importer.spritePixelsPerUnit = 32;
    importer.mipmapEnabled = false;
    importer.filterMode = UnityEngine.FilterMode.Point;
    importer.textureCompression = UnityEditor.TextureImporterCompression.Uncompressed;
    importer.alphaIsTransparency = true;
    importer.maxTextureSize = 2048;
    var textureSettings = new UnityEditor.TextureImporterSettings();
    importer.ReadTextureSettings(textureSettings);
    textureSettings.spriteMeshType = UnityEngine.SpriteMeshType.FullRect;
    importer.SetTextureSettings(textureSettings);
    importer.SaveAndReimport();
    var texture = UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.Texture2D>(imagePath);
    if (texture.width != spec.columns * 32 || texture.height != spec.rows * 32)
        throw new System.Exception("Unexpected native texture size: " + imagePath);
    var factories = new UnityEditor.U2D.Sprites.SpriteDataProviderFactories();
    factories.Init();
    var data = factories.GetSpriteEditorDataProviderFromObject(importer);
    data.InitSpriteEditorDataProvider();
    var edit = data.GetDataProvider<UnityEditor.U2D.Sprites.ISpriteFrameEditCapability>();
    var required = new[] {
        UnityEditor.U2D.Sprites.EEditCapability.EditSpriteRect,
        UnityEditor.U2D.Sprites.EEditCapability.EditSpriteName,
        UnityEditor.U2D.Sprites.EEditCapability.EditPivot,
        UnityEditor.U2D.Sprites.EEditCapability.CreateAndDeleteSprite
    };
    if (edit == null || required.Any(c => !edit.GetEditCapability().HasCapability(c)))
        throw new System.Exception("Sprite provider cannot safely slice " + imagePath);
    var existing = data.GetSpriteRects();
    var rects = new UnityEditor.SpriteRect[spec.columns * spec.rows];
    for (int r = 0; r < spec.rows; r++)
        for (int c = 0; c < spec.columns; c++)
        {
            string name = spec.name + "_" + r + "_" + c;
            var old = existing.FirstOrDefault(s => s.name == name);
            rects[r * spec.columns + c] = new UnityEditor.SpriteRect {
                name = name, rect = new UnityEngine.Rect(c * 32, (spec.rows - r - 1) * 32, 32, 32),
                pivot = new UnityEngine.Vector2(.5f, .5f), alignment = UnityEngine.SpriteAlignment.Center,
                spriteID = old != null ? old.spriteID : UnityEngine.GUID.Generate()
            };
        }
    data.SetSpriteRects(rects);
    data.GetDataProvider<UnityEditor.U2D.Sprites.ISpriteNameFileIdDataProvider>().SetNameFileIdPairs(
        rects.Select(s => new UnityEditor.SpriteNameFileIdPair(s.name, s.spriteID)));
    data.Apply();
    importer.SaveAndReimport();
    var sprites = UnityEditor.AssetDatabase.LoadAllAssetsAtPath(imagePath).OfType<UnityEngine.Sprite>().ToArray();
    var tiles = new UnityEngine.Tilemaps.Tile[rects.Length];
    System.IO.Directory.CreateDirectory("Assets/_Project/Tiles/Objects/Houses32");
    UnityEditor.AssetDatabase.Refresh();
    for (int r = 0; r < spec.rows; r++)
        for (int c = 0; c < spec.columns; c++)
        {
            string name = spec.name + "_" + r + "_" + c;
            // Preserve the original dwelling tile GUIDs; existing painted houses update in place.
            string path = spec.name == "CasaTejas"
                ? "Assets/_Project/Tiles/Library/Pallete1_" + ((r + 1) * 8 + c) + ".asset"
                : "Assets/_Project/Tiles/Objects/Houses32/" + name + ".asset";
            var tile = UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.Tilemaps.Tile>(path);
            if (tile == null)
            {
                tile = UnityEngine.ScriptableObject.CreateInstance<UnityEngine.Tilemaps.Tile>();
                tile.name = name;
                UnityEditor.AssetDatabase.CreateAsset(tile, path);
            }
            tile.sprite = sprites.Single(s => s.name == name);
            tile.colliderType = UnityEngine.Tilemaps.Tile.ColliderType.None;
            UnityEditor.EditorUtility.SetDirty(tile);
            UnityEditor.AssetDatabase.SaveAssetIfDirty(tile);
            tiles[r * spec.columns + c] = tile;
        }
    houses.Add(tiles);
}

var root = UnityEditor.PrefabUtility.LoadPrefabContents(palettePath);
try
{
    var grid = root.GetComponent<UnityEngine.Grid>();
    if (grid == null || grid.cellSize != new UnityEngine.Vector3(1, 1, 0))
        throw new System.Exception("Unexpected palette cell size; no palette change applied.");
    var map = root.GetComponentInChildren<UnityEngine.Tilemaps.Tilemap>();
    var original = new System.Collections.Generic.Dictionary<UnityEngine.Vector3Int, UnityEngine.Tilemaps.TileBase>();
    foreach (var p in map.cellBounds.allPositionsWithin)
        if (map.GetTile(p) != null) original[p] = map.GetTile(p);
    for (int i = 0; i < specs.Length; i++)
    {
        var s = specs[i];
        for (int r = 0; r < s.rows; r++)
            for (int c = 0; c < s.columns; c++)
            {
                var p = new UnityEngine.Vector3Int(s.x + c, s.y + s.rows - r - 1, 0);
                if (map.GetTile(p) != null && map.GetTile(p) != houses[i][r * s.columns + c])
                    throw new System.Exception("Palette target is occupied: " + p);
                map.SetTile(p, houses[i][r * s.columns + c]);
                map.SetTransformMatrix(p, UnityEngine.Matrix4x4.identity);
            }
    }
    foreach (var pair in original)
        if (map.GetTile(pair.Key) != pair.Value) throw new System.Exception("Existing palette entry changed.");
    map.CompressBounds();
    UnityEditor.PrefabUtility.SaveAsPrefabAsset(root, palettePath);
}
finally { UnityEditor.PrefabUtility.UnloadPrefabContents(root); }
string after = liveMapState();
System.IO.File.WriteAllText(backupFolder + "/live-map-after.txt", after);
if (before != after) throw new System.Exception("Live map cells changed during import; inspect concurrent editing.");
var palette = UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.GameObject>(palettePath);
UnityEditor.Tilemaps.GridPaintingState.palette = palette;
UnityEditor.Selection.activeObject = palette;
UnityEditor.EditorGUIUtility.PingObject(palette);
return "Updated 12 original dwelling tiles, added 25 cabin tiles. Palette cell size preserved. Existing palette entries and live map cells preserved.";
