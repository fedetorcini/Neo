using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Tilemaps;
using UnityEngine;
using UnityEngine.Tilemaps;

public static class NeoModularStairsAuthoring
{
    public const string Folder="docs/design/stairs32";
    public const string AtlasPath="Assets/_Project/Art/Environment/Sheets/ModularMountainStairs32.asset";
    public const string LegacySheet="Assets/_Project/Art/Environment/Sheets/MountainStairs.png";
    public static readonly string[] Directions={"Norte","Este","Sur","Oeste"};
    public static readonly string[] TilePaths={"Assets/_Project/Tiles/Rocks/EscaleraMontana.asset","Assets/_Project/Tiles/Rocks/EscaleraMontanaEste.asset","Assets/_Project/Tiles/Rocks/EscaleraMontanaSur.asset","Assets/_Project/Tiles/Rocks/EscaleraMontanaOeste.asset"};
    public const string PalettePath="Assets/_Project/Palettes/07 Escaleras modulares.prefab";
    static Texture2D Read(string path){var t=new Texture2D(2,2,TextureFormat.RGBA32,false);t.LoadImage(File.ReadAllBytes(path));return t;}
    public static int Role(bool positive,bool negative)=>!positive?(negative?0:3):(negative?1:2);
    static int Across(int role,int p)=>role==3?(p<6?p:p>=26?90+p-26:32+p):role*32+p;
    static int Along(int role,int p)=>role==3?(p<4?p:p>=28?92+p-28:32+p):role*32+p;
    static Color Sample(Texture2D master,int direction,int run,int cross)
    {
        // Compress the retaining cheeks, retaining a usable 20px tread at width one.
        int c=cross<6?cross*3:cross>=90?78+(cross-90)*3:18+(cross-6)*60/84;
        // Keep the stone slabs' native proportions; squeezing them makes them look wooden.
        int t=run<4?run*2:run>=92?88+(run-92)*2:32+((run-4)%32);
        if(direction>=2)t=95-t;
        int x=direction%2==0?c:95-t,y=direction%2==0?95-t:c;
        return master.GetPixel((direction%2)*96+x,(direction<2?96:0)+y);
    }
    static Sprite[] BakeSprites()
    {
        var source=Read(Folder+"/generated-masters.png");var master=NeoEnvironment32Art.Scale(source,192,192);UnityEngine.Object.DestroyImmediate(source);
        var previous=AssetDatabase.LoadAssetAtPath<Texture2D>(AtlasPath);var old=AssetDatabase.LoadAllAssetsAtPath(AtlasPath).OfType<Sprite>().ToDictionary(s=>s.name);
        var sheet=previous??new Texture2D(256,256,TextureFormat.RGBA32,false){name="ModularMountainStairs32",filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp};
        var sprites=new Sprite[64];
        for(int dir=0;dir<4;dir++)for(int row=0;row<4;row++)for(int col=0;col<4;col++)
        {
            int index=dir*16+row*4+col,ox=dir%2*128+col*32,oy=sheet.height-(dir/2*128+(row+1)*32);
            for(int y=0;y<32;y++)for(int x=0;x<32;x++)
            {
                int p=dir%2==0?31-y:31-x,c=dir%2==0?x:y;
                sheet.SetPixel(ox+x,oy+y,Sample(master,dir,Along(row,p),Across(col,c)));
            }
            string name="Stairs_"+Directions[dir]+"_r"+row+"_c"+col;
            sprites[index]=old.TryGetValue(name,out var s)?s:Sprite.Create(sheet,new Rect(ox,oy,32,32),new Vector2(.5f,.5f),32,0,SpriteMeshType.FullRect);sprites[index].name=name;
        }
        sheet.Apply();if(previous==null)AssetDatabase.CreateAsset(sheet,AtlasPath);foreach(var s in sprites)if(!AssetDatabase.Contains(s))AssetDatabase.AddObjectToAsset(s,sheet);EditorUtility.SetDirty(sheet);AssetDatabase.SaveAssetIfDirty(sheet);
        // Preserve every existing sprite ID and rect of the north-facing sheet.
        var importer=AssetImporter.GetAtPath(LegacySheet) as TextureImporter;
        if(importer==null||importer.spritePixelsPerUnit!=32)throw new InvalidOperationException("Existing stairs must already use 32 PPU.");
        var north=new Texture2D(128,128,TextureFormat.RGBA32,false);north.SetPixels(sheet.GetPixels(0,128,128,128));north.Apply();NeoEnvironment32Art.Write(north,LegacySheet);AssetDatabase.ImportAsset(LegacySheet,ImportAssetOptions.ForceSynchronousImport|ImportAssetOptions.ForceUpdate);
        var legacy=AssetDatabase.LoadAllAssetsAtPath(LegacySheet).OfType<Sprite>().ToDictionary(s=>s.name);for(int i=0;i<16;i++)sprites[i]=legacy["MountainStairs_"+i];
        const string horizontal="Assets/_Project/Art/Environment/Sheets/EscaleraHorizontalPerspectiva.png";
        var oldHorizontal=Read(horizontal);if(oldHorizontal.width!=32||oldHorizontal.height!=32)throw new InvalidOperationException("Horizontal stairs must retain their 32px size.");UnityEngine.Object.DestroyImmediate(oldHorizontal);
        var single=sprites[16+15];var h=new Texture2D(32,32,TextureFormat.RGBA32,false);h.SetPixels(sheet.GetPixels((int)single.rect.x,(int)single.rect.y,32,32));h.Apply();NeoEnvironment32Art.Write(h,horizontal);AssetDatabase.ImportAsset(horizontal,ImportAssetOptions.ForceSynchronousImport|ImportAssetOptions.ForceUpdate);
        UnityEngine.Object.DestroyImmediate(master);return sprites;
    }
    static RuleTile BuildTile(int direction,Sprite[] sprites)
    {
        var tile=AssetDatabase.LoadAssetAtPath<RuleTile>(TilePaths[direction]);if(tile==null){tile=ScriptableObject.CreateInstance<RuleTile>();AssetDatabase.CreateAsset(tile,TilePaths[direction]);}
        Undo.RecordObject(tile,"Update modular stairs");tile.name="EscaleraMontana_"+Directions[direction];tile.m_DefaultSprite=sprites[direction*16+15];tile.m_DefaultColliderType=Tile.ColliderType.None;tile.m_TilingRules.Clear();
        var positive=direction%2==0?Vector3Int.up:Vector3Int.right;var cross=direction%2==0?Vector3Int.right:Vector3Int.up;
        for(int row=0;row<4;row++)for(int col=0;col<4;col++)
        {
            bool rp=row==1||row==2,rn=row==0||row==1,cp=col==0||col==1,cn=col==1||col==2;
            var rule=new RuleTile.TilingRule{m_Id=row*4+col,m_Sprites=new[]{sprites[direction*16+row*4+col]},m_ColliderType=Tile.ColliderType.None,m_RuleTransform=RuleTile.TilingRuleOutput.Transform.Fixed};
            rule.ApplyNeighbors(new Dictionary<Vector3Int,int>{{positive,rp?1:2},{-positive,rn?1:2},{cross,cp?1:2},{-cross,cn?1:2}});tile.m_TilingRules.Add(rule);
        }
        tile.UpdateNeighborPositions();EditorUtility.SetDirty(tile);AssetDatabase.SaveAssetIfDirty(tile);return tile;
    }
    static void Friends(IEnumerable<RuleTile> stairs)
    {
        foreach(var p in new[]{"Assets/_Project/Tiles/Rocks/Mountain.asset",NeoPathRuleCleanup.TilePath})
        {
            var current=AssetDatabase.LoadAssetAtPath<RuleTile>(p);if(current==null)throw new InvalidOperationException("Missing terrain "+p);
            if(!(current is NeoFriendRuleTile))
            {
                // Same asset and base rule fields; add the project's existing friend support.
                var data=new SerializedObject(current);data.FindProperty("m_Script").objectReferenceValue=AssetDatabase.LoadAssetAtPath<MonoScript>("Assets/_Project/Scripts/Tiles/NeoFriendRuleTile.cs");
                data.ApplyModifiedPropertiesWithoutUndo();AssetDatabase.SaveAssetIfDirty(current);AssetDatabase.ImportAsset(p,ImportAssetOptions.ForceUpdate);
            }
            var tile=AssetDatabase.LoadAssetAtPath<NeoFriendRuleTile>(p);if(tile==null)throw new InvalidOperationException("Could not enable stair connections on "+p);
            Undo.RecordObject(tile,"Connect modular stairs");tile.friends=tile.friends.Concat(stairs).Where(t=>t!=null).Distinct().ToArray();tile.UpdateNeighborPositions();EditorUtility.SetDirty(tile);AssetDatabase.SaveAssetIfDirty(tile);
        }
    }
    static void Palette(RuleTile[] stairs)
    {
        if(AssetDatabase.LoadMainAssetAtPath(PalettePath)!=null)return;
        var active=UnityEngine.SceneManagement.SceneManager.GetActiveScene();var temporary=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Additive);
        UnityEngine.SceneManagement.SceneManager.SetActiveScene(temporary);
        try
        {
            GridPaletteUtility.CreateNewPalette("Assets/_Project/Palettes","07 Escaleras modulares",GridLayout.CellLayout.Rectangle,GridPalette.CellSizing.Automatic,Vector3.one,GridLayout.CellSwizzle.XYZ);
            var root=PrefabUtility.LoadPrefabContents(PalettePath);
            try
            {
                var map=root.GetComponentInChildren<Tilemap>();
                for(int dir=0;dir<4;dir++)
                {
                    map.SetTile(new Vector3Int(dir*5,3),stairs[dir]);
                    for(int y=0;y<3;y++)for(int x=0;x<3;x++)map.SetTile(new Vector3Int(dir*5+x,-y),stairs[dir]);
                    int cursor=0;for(int width=1;width<=6;width++)
                    {for(int length=0;length<3;length++)for(int c=0;c<width;c++)map.SetTile(dir%2==0?new Vector3Int(cursor+c,-6-dir*9-length):new Vector3Int(cursor+length,-6-dir*9-c),stairs[dir]);cursor+=(dir%2==0?width:3)+2;}
                }
                map.CompressBounds();PrefabUtility.SaveAsPrefabAsset(root,PalettePath);
            }
            finally{PrefabUtility.UnloadPrefabContents(root);}
        }
        finally{UnityEngine.SceneManagement.SceneManager.SetActiveScene(active);EditorSceneManager.CloseScene(temporary,true);}
    }
    public static string Build()
    {
        if(EditorApplication.isPlaying)throw new InvalidOperationException("Exit Play before authoring stairs.");
        var backup="Backups/ModularStairs-"+DateTime.Now.ToString("yyyyMMdd-HHmmss");Directory.CreateDirectory(backup);
        var paths=TilePaths.Concat(new[]{LegacySheet,"Assets/_Project/Art/Environment/Sheets/EscaleraHorizontalPerspectiva.png","Assets/_Project/Tiles/Rocks/Mountain.asset",NeoPathRuleCleanup.TilePath,AtlasPath});
        foreach(var p in paths)foreach(var f in new[]{p,p+".meta"})if(File.Exists(f)){string target=Path.Combine(backup,f);Directory.CreateDirectory(Path.GetDirectoryName(target));File.Copy(f,target);}
        string layout=NeoPathRuleCleanup.LogicalLayout();File.WriteAllText(Folder+"/backup.txt",backup+"\n"+layout);SessionState.SetString("ModularStairs.Layout",layout);
        var sprites=BakeSprites();var stairs=Enumerable.Range(0,4).Select(d=>BuildTile(d,sprites)).ToArray();Friends(stairs);Palette(stairs);
        foreach(var map in UnityEngine.Object.FindObjectsByType<Tilemap>())map.RefreshAllTiles();
        return "Four directions, 64 modular pieces, original stairs sprite IDs retained. Palette: "+PalettePath;
    }
}
