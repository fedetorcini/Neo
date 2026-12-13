var checks = new System.Collections.Generic.List<string>();
System.Action<bool, string> check = (condition, name) => {
    if (!condition) throw new System.Exception(name);
    checks.Add(name);
};
string palettePath = "Assets/_Project/Palettes/05 Objetos.prefab";
var palette = UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.GameObject>(palettePath);
check(palette.GetComponent<UnityEngine.Grid>().cellSize == new UnityEngine.Vector3(1, 1, 0), "Palette grid remains 1 x 1");
check(UnityEditor.AssetDatabase.LoadAllAssetsAtPath(palettePath).Any(a => a.GetType().Name == "GridPalette"), "GridPalette subasset preserved");
var map = palette.GetComponentInChildren<UnityEngine.Tilemaps.Tilemap>();
int count = 0;
foreach (var p in map.cellBounds.allPositionsWithin) if (map.GetTile(p) != null) count++;
check(count == 82, "Palette contains 45 original entries + 37 house pieces");
foreach (var spec in new[] {
    (name: "CasaTejas", columns: 3, rows: 4, x: 0, y: 4),
    (name: "CabanaAnciano", columns: 5, rows: 5, x: 6, y: 4)
})
{
    string imagePath = "Assets/_Project/Art/Environment/Buildings32/" + spec.name + ".png";
    var texture = UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.Texture2D>(imagePath);
    var importer = (UnityEditor.TextureImporter)UnityEditor.AssetImporter.GetAtPath(imagePath);
    check(texture.width == spec.columns * 32 && texture.height == spec.rows * 32, spec.name + " native size exact");
    check(importer.filterMode == UnityEngine.FilterMode.Point && !importer.mipmapEnabled && importer.textureCompression == UnityEditor.TextureImporterCompression.Uncompressed, spec.name + " pixel art import settings");
    for (int r = 0; r < spec.rows; r++)
        for (int c = 0; c < spec.columns; c++)
        {
            var p = new UnityEngine.Vector3Int(spec.x + c, spec.y + spec.rows - r - 1, 0);
            var tile = map.GetTile<UnityEngine.Tilemaps.Tile>(p);
            check(tile != null && tile.sprite != null && tile.sprite.name == spec.name + "_" + r + "_" + c &&
                tile.sprite.rect == new UnityEngine.Rect(c * 32, (spec.rows - r - 1) * 32, 32, 32) &&
                tile.sprite.pixelsPerUnit == 32 && tile.sprite.bounds.size.x == 1 && tile.sprite.bounds.size.y == 1 &&
                tile.colliderType == UnityEngine.Tilemaps.Tile.ColliderType.None && map.GetTransformMatrix(p) == UnityEngine.Matrix4x4.identity,
                spec.name + " tile row=" + r + " col=" + c + " correct sprite, scale, transform, no physics");
        }
}
check(System.IO.File.ReadAllText("Backups/Houses32-20261029/live-map-before.txt") == System.IO.File.ReadAllText("Backups/Houses32-20261029/live-map-after.txt"), "Live map cells preserved");
System.IO.Directory.CreateDirectory("docs/validation/houses32");
System.IO.File.WriteAllLines("docs/validation/houses32/checks.txt", checks);

var root = UnityEditor.PrefabUtility.LoadPrefabContents(palettePath);
UnityEngine.RenderTexture rt = null;
UnityEngine.Texture2D image = null;
UnityEngine.Camera camera = null;
var previous = UnityEngine.RenderTexture.active;
try
{
    var cameraObject = new UnityEngine.GameObject("HousePalettePreviewCamera");
    UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(cameraObject, root.scene);
    camera = cameraObject.AddComponent<UnityEngine.Camera>();
    camera.scene = root.scene;
    camera.transform.position = new UnityEngine.Vector3(5.5f, 6.5f, -10);
    camera.orthographic = true;
    camera.orthographicSize = 3.5f;
    camera.clearFlags = UnityEngine.CameraClearFlags.SolidColor;
    camera.backgroundColor = new UnityEngine.Color(.14f, .18f, .15f);
    rt = new UnityEngine.RenderTexture(896, 448, 24);
    camera.targetTexture = rt;
    camera.Render();
    UnityEngine.RenderTexture.active = rt;
    image = new UnityEngine.Texture2D(896, 448, UnityEngine.TextureFormat.RGBA32, false);
    image.ReadPixels(new UnityEngine.Rect(0, 0, 896, 448), 0, 0);
    image.Apply();
    System.IO.File.WriteAllBytes("docs/validation/houses32/palette-houses.png", image.EncodeToPNG());
}
finally
{
    UnityEngine.RenderTexture.active = previous;
    if (camera != null) camera.targetTexture = null;
    if (rt != null) UnityEngine.Object.DestroyImmediate(rt);
    if (image != null) UnityEngine.Object.DestroyImmediate(image);
    UnityEditor.PrefabUtility.UnloadPrefabContents(root);
}
return checks.Count + " checks passed. Rendered actual tile palette to docs/validation/houses32/palette-houses.png";
