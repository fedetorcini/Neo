if (UnityEditor.EditorApplication.isPlaying) throw new System.Exception("Create prefabs in Edit Mode.");
UnityEditor.AssetDatabase.Refresh();
string medallionPath = "Assets/_Project/Art/Items/Medallion/Medallion.png";
var medallionImporter = (UnityEditor.TextureImporter)UnityEditor.AssetImporter.GetAtPath(medallionPath);
medallionImporter.textureType = UnityEditor.TextureImporterType.Sprite;
medallionImporter.spriteImportMode = UnityEditor.SpriteImportMode.Single;
medallionImporter.filterMode = UnityEngine.FilterMode.Point;
medallionImporter.mipmapEnabled = false;
medallionImporter.alphaIsTransparency = true;
medallionImporter.textureCompression = UnityEditor.TextureImporterCompression.Uncompressed;
medallionImporter.maxTextureSize = 64;
medallionImporter.spritePixelsPerUnit = 1280;
medallionImporter.SaveAndReimport();

string elderPath = "Assets/_Project/Art/Characters/MedallionElder/Elder.png";
var elderImporter = (UnityEditor.TextureImporter)UnityEditor.AssetImporter.GetAtPath(elderPath);
elderImporter.textureType = UnityEditor.TextureImporterType.Sprite;
elderImporter.spriteImportMode = UnityEditor.SpriteImportMode.Multiple;
elderImporter.spritePixelsPerUnit = 320;
elderImporter.maxTextureSize = 2048;
elderImporter.isReadable = true;
elderImporter.filterMode = UnityEngine.FilterMode.Point;
elderImporter.mipmapEnabled = false;
elderImporter.alphaIsTransparency = true;
elderImporter.textureCompression = UnityEditor.TextureImporterCompression.Uncompressed;
elderImporter.SaveAndReimport();
var factories = new UnityEditor.U2D.Sprites.SpriteDataProviderFactories();
factories.Init();
var data = factories.GetSpriteEditorDataProviderFromObject(elderImporter);
data.InitSpriteEditorDataProvider();
var capability = data.GetDataProvider<UnityEditor.U2D.Sprites.ISpriteFrameEditCapability>();
if (capability == null || new[] {
    UnityEditor.U2D.Sprites.EEditCapability.EditSpriteRect,
    UnityEditor.U2D.Sprites.EEditCapability.EditSpriteName,
    UnityEditor.U2D.Sprites.EEditCapability.EditPivot,
    UnityEditor.U2D.Sprites.EEditCapability.CreateAndDeleteSprite
}.Any(c => !capability.GetEditCapability().HasCapability(c)))
    throw new System.Exception("Sprite provider does not support creating frames.");
var existing = data.GetSpriteRects();
var rects = new UnityEditor.SpriteRect[12];
var source = UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.Texture2D>(elderPath);
var pixels = source.GetPixels32();
for (int i = 0; i < 12; i++)
{
    string name = "Elder_" + i;
    var old = existing.FirstOrDefault(r => r.name == name);
    int left = i % 3 * source.width / 3;
    int right = (i % 3 + 1) * source.width / 3;
    int bottom = source.height - (i / 3 + 1) * source.height / 4;
    int top = source.height - (i / 3) * source.height / 4;
    int minX = right, maxX = left, minY = top, maxY = bottom;
    for (int y = bottom; y < top; y++)
        for (int x = left; x < right; x++)
            if (pixels[y * source.width + x].a > 128)
            {
                minX = System.Math.Min(minX, x); maxX = System.Math.Max(maxX, x);
                minY = System.Math.Min(minY, y); maxY = System.Math.Max(maxY, y);
            }
    rects[i] = new UnityEditor.SpriteRect {
        name = name,
        rect = new UnityEngine.Rect(minX, minY, maxX - minX + 1, maxY - minY + 1),
        alignment = UnityEngine.SpriteAlignment.Custom,
        pivot = new UnityEngine.Vector2(.5f, .04f),
        spriteID = old != null ? old.spriteID : UnityEngine.GUID.Generate()
    };
}
data.SetSpriteRects(rects);
data.GetDataProvider<UnityEditor.U2D.Sprites.ISpriteNameFileIdDataProvider>().SetNameFileIdPairs(
    rects.Select(r => new UnityEditor.SpriteNameFileIdPair(r.name, r.spriteID)));
data.Apply();
elderImporter.isReadable = false;
elderImporter.maxTextureSize = 256;
elderImporter.SaveAndReimport();

var itemSprite = UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.Sprite>(medallionPath);
var elderSprites = UnityEditor.AssetDatabase.LoadAllAssetsAtPath(elderPath).OfType<UnityEngine.Sprite>().ToArray();
var preview = UnityEditor.SceneManagement.EditorSceneManager.NewPreviewScene();
try
{
    var item = new UnityEngine.GameObject("Medallon perdido");
    UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(item, preview);
    item.layer = UnityEngine.LayerMask.NameToLayer("Movable");
    item.AddComponent<NeoMedallionPickup>();
    var itemCollider = item.AddComponent<UnityEngine.BoxCollider2D>();
    itemCollider.isTrigger = true;
    itemCollider.size = new UnityEngine.Vector2(.5f, .5f);
    var itemVisual = new UnityEngine.GameObject("Render");
    itemVisual.transform.SetParent(item.transform, false);
    var itemRender = itemVisual.AddComponent<UnityEngine.SpriteRenderer>();
    itemRender.sortingLayerName = "Terrain";
    itemRender.sprite = itemSprite;
    // Normalize imported dimensions, independent of source resolution or import downsampling.
    itemVisual.transform.localScale = UnityEngine.Vector3.one * (.85f / itemSprite.bounds.size.y);
    itemVisual.AddComponent<NeoYSort>().feet = item.transform;
    UnityEditor.PrefabUtility.SaveAsPrefabAsset(item, "Assets/_Project/Prefabs/Story/MedallonPerdido.prefab");

    var elder = new UnityEngine.GameObject("Anciano del colgante");
    UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(elder, preview);
    elder.layer = UnityEngine.LayerMask.NameToLayer("Movable");
    var npc = elder.AddComponent<NeoMedallionElder>();
    var collider = elder.AddComponent<UnityEngine.BoxCollider2D>();
    collider.isTrigger = true;
    collider.size = new UnityEngine.Vector2(.65f, .5f);
    collider.offset = new UnityEngine.Vector2(0, .2f);
    var render = new UnityEngine.GameObject("Render");
    render.transform.SetParent(elder.transform, false);
    npc.visual = render.AddComponent<UnityEngine.SpriteRenderer>();
    npc.visual.sortingLayerName = "Terrain";
    npc.idleFront = elderSprites.Single(s => s.name == "Elder_11");
    npc.idleBack = elderSprites.Single(s => s.name == "Elder_10");
    npc.idleSide = elderSprites.Single(s => s.name == "Elder_6");
    npc.visual.sprite = npc.idleFront;
    render.AddComponent<NeoYSort>().feet = elder.transform;
    UnityEditor.PrefabUtility.SaveAsPrefabAsset(elder, "Assets/_Project/Prefabs/Story/AncianoDelColgante.prefab");
    UnityEditor.AssetDatabase.SaveAssets();
    return new { prefabs = new[] { "MedallonPerdido", "AncianoDelColgante" }, elderFrames = elderSprites.Length, itemSize = itemSprite.bounds.size };
}
finally { UnityEditor.SceneManagement.EditorSceneManager.ClosePreviewScene(preview); }
