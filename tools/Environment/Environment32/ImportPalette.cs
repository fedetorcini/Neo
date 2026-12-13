// Standalone Unity eval snippet. No sprite IDs are created, deleted or renamed.
if(UnityEditor.EditorApplication.isPlaying) throw new System.InvalidOperationException("Detener Play antes de importar.");
var inventory=UnityEngine.JsonUtility.FromJson<NeoEnvironment32Audit.Inventory>(NeoOrganizedFiles.ReadAllText(NeoEnvironment32Audit.ReportPath));
var expectedLayout=UnityEditor.SessionState.GetString("NeoEnvironment32.ExpectedLayout","");
if(string.IsNullOrEmpty(expectedLayout))expectedLayout=NeoEnvironment32Audit.Layout();
var paths=new System.Collections.Generic.HashSet<string>();
var terrainRules=new[]{"Assets/Sprites/AniamtedTiles/PathTile.asset","Assets/Sprites/AniamtedTiles/Mountain.asset","Assets/Sprites/AniamtedTiles/EscaleraMontana.asset"};
bool includePond=UnityEditor.SessionState.GetBool("NeoEnvironment32.IncludePond",false);
bool includeRules=UnityEditor.SessionState.GetBool("NeoEnvironment32.IncludeTerrainRules",false);
foreach(var tile in inventory.tiles) if(tile.path.StartsWith("Assets/Pallete/",System.StringComparison.Ordinal)||(includeRules&&System.Array.IndexOf(terrainRules,tile.path)>=0)||(includePond&&tile.path=="Assets/Sprites/AniamtedTiles/Pond.asset"))
    foreach(var sprite in tile.sprites) paths.Add(sprite.path);
bool restore=UnityEditor.SessionState.GetBool("NeoEnvironment32.Restore",false);
float factor=restore?.5f:2f;
bool pilot=UnityEditor.SessionState.GetBool("NeoEnvironment32.Pilot",true);
var factories=new UnityEditor.U2D.Sprites.SpriteDataProviderFactories();factories.Init();
// Preflight every importer before modifying any of them.
foreach(var item in inventory.textures)
{
    if(!paths.Contains(item.path))continue;
    var sourcePath=restore?System.IO.Path.Combine(inventory.backup,item.path):NeoEnvironment32Art.Folder+"/staged/"+item.path;
    if(!NeoOrganizedFiles.Exists(sourcePath))throw new System.InvalidOperationException("Falta la imagen preparada: "+sourcePath);
    var image=new UnityEngine.Texture2D(2,2);image.LoadImage(NeoOrganizedFiles.ReadAllBytes(sourcePath));
    bool dimensions=image.width==item.width*(restore?1:2)&&image.height==item.height*(restore?1:2);
    UnityEngine.Object.DestroyImmediate(image);
    if(!dimensions)throw new System.InvalidOperationException("Dimensiones inesperadas: "+sourcePath);
    var importer=(UnityEditor.TextureImporter)NeoAssetCatalog.ImporterAtPath(item.path);
    if(importer.spritePixelsPerUnit==(restore?item.ppu:item.ppu*2))continue;
    if(importer.spriteImportMode!=UnityEditor.SpriteImportMode.Multiple)continue;
    var provider=factories.GetSpriteEditorDataProviderFromObject(importer);provider.InitSpriteEditorDataProvider();
    var edit=provider.GetDataProvider<UnityEditor.U2D.Sprites.ISpriteFrameEditCapability>();
    if(edit==null||!edit.GetEditCapability().HasCapability(UnityEditor.U2D.Sprites.EEditCapability.EditSpriteRect)||
        !edit.GetEditCapability().HasCapability(UnityEditor.U2D.Sprites.EEditCapability.EditBorder))
        throw new System.InvalidOperationException("Capacidad de edición no disponible: "+item.path);
}
int count=0;
foreach(var item in inventory.textures)
{
    if(!paths.Contains(item.path))continue;
    if(pilot && !item.path.EndsWith("/Pallete1.png") && !item.path.EndsWith("/treeForeground.png"))continue;
    var importer=(UnityEditor.TextureImporter)NeoAssetCatalog.ImporterAtPath(item.path);
    if(importer.spritePixelsPerUnit==(restore?item.ppu:item.ppu*2))
    {
        var replacement=restore?System.IO.Path.Combine(inventory.backup,item.path):NeoEnvironment32Art.Folder+"/staged/"+item.path;
        if(!System.Linq.Enumerable.SequenceEqual(NeoOrganizedFiles.ReadAllBytes(replacement),NeoOrganizedFiles.ReadAllBytes(item.path)))
        {NeoOrganizedFiles.Copy(replacement,item.path,true);NeoOrganizedAssets.ImportAsset(item.path,UnityEditor.ImportAssetOptions.ForceSynchronousImport|UnityEditor.ImportAssetOptions.ForceUpdate);count++;}
        continue;
    }
    if(importer.spritePixelsPerUnit!=(restore?item.ppu*2:item.ppu))throw new System.InvalidOperationException("El importador cambió desde el respaldo: "+item.path);
    if(importer.spriteImportMode==UnityEditor.SpriteImportMode.Multiple)
    {
        var provider=factories.GetSpriteEditorDataProviderFromObject(importer);provider.InitSpriteEditorDataProvider();
        var rects=provider.GetSpriteRects();
        var outline=provider.GetDataProvider<UnityEditor.U2D.Sprites.ISpriteOutlineDataProvider>();
        var physics=provider.GetDataProvider<UnityEditor.U2D.Sprites.ISpritePhysicsOutlineDataProvider>();
        foreach(var rect in rects)
        {
            rect.rect=new UnityEngine.Rect(rect.rect.position*factor,rect.rect.size*factor);rect.border*=factor;
            if(outline!=null)
            {
                var shapes=outline.GetOutlines(rect.spriteID);
                if(shapes!=null) {foreach(var points in shapes)for(int i=0;i<points.Length;i++)points[i]*=factor;outline.SetOutlines(rect.spriteID,shapes);}
            }
            if(physics!=null)
            {
                var shapes=physics.GetOutlines(rect.spriteID);
                if(shapes!=null){foreach(var points in shapes)for(int i=0;i<points.Length;i++)points[i]*=factor;physics.SetOutlines(rect.spriteID,shapes);}
            }
        }
        provider.SetSpriteRects(rects);provider.Apply();
    }
    else importer.spriteBorder*=factor;
    importer.spritePixelsPerUnit=restore?item.ppu:item.ppu*2;
    importer.filterMode=UnityEngine.FilterMode.Point;
    importer.mipmapEnabled=false;
    importer.textureCompression=UnityEditor.TextureImporterCompression.Uncompressed;
    importer.maxTextureSize=UnityEngine.Mathf.Max(importer.maxTextureSize,UnityEngine.Mathf.NextPowerOfTwo(UnityEngine.Mathf.Max(item.width,item.height)*2));
    NeoOrganizedFiles.Copy(restore?System.IO.Path.Combine(inventory.backup,item.path):NeoEnvironment32Art.Folder+"/staged/"+item.path,item.path,true);
    importer.SaveAndReimport();count++;
}
foreach(var map in UnityEngine.Object.FindObjectsByType<UnityEngine.Tilemaps.Tilemap>())map.RefreshAllTiles();
return "Importadas "+count+" texturas. "+NeoEnvironment32Audit.Validate(expectedLayout);
