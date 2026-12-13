using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Tilemaps;
using UnityEngine;
using UnityEngine.Tilemaps;

public static class NeoOrganizedPalettes
{
    public static readonly string[] Names={"01 Terreno","02 Rocas y escaleras","03 Vegetacion","04 Agua y orillas","05 Objetos","06 Colisiones"};
    const string Folder="Assets/_Project/Palettes";
    static int Family(string original,TileBase tile)
    {
        string n=tile.name.ToLowerInvariant();
        if(n.Contains("boundary")||n.Contains("blocked")||n=="collision")return 5;
        if(n.Contains("bridge")||n.Contains("marker"))return 4;
        if(n=="grass"||n=="coldgrass")return 0;
        string path=AssetDatabase.GetAssetPath(tile);
        if(path.Contains("/Tiles/Terrain/"))return 0;
        if(path.Contains("/Tiles/Rocks/"))return 1;
        if(path.Contains("/Tiles/Vegetation/"))return 2;
        if(path.Contains("/Tiles/Water/"))return 3;
        return -1;
    }
    public static string Create()
    {
        if(EditorApplication.isPlaying)throw new InvalidOperationException("Palettes must be created in Edit.");
        NeoOrganizedAssets.EnsureFolder(Folder);
        var tiles=NeoAssetCatalog.Data.moves.Select(e=>new{e.original,tile=AssetDatabase.LoadAssetAtPath<TileBase>(e.destination)}).Where(e=>e.tile!=null).ToArray();
        var active=SceneManagerActive();var temporary=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Additive);UnityEngine.SceneManagement.SceneManager.SetActiveScene(temporary);
        var report=new List<string>();
        try
        {
            for(int family=0;family<Names.Length;family++)
            {
                string path=Folder+"/"+Names[family]+".prefab";
                if(AssetDatabase.LoadMainAssetAtPath(path)!=null)throw new InvalidOperationException("Existing palette must not be overwritten: "+path);
                GridPaletteUtility.CreateNewPalette(Folder,Names[family],GridLayout.CellLayout.Rectangle,GridPalette.CellSizing.Automatic,new Vector3(1,1,0),GridLayout.CellSwizzle.XYZ);
                var root=PrefabUtility.LoadPrefabContents(path);int placed=0;
                try
                {
                    var map=root.GetComponentInChildren<Tilemap>();map.ClearAllTiles();var used=new HashSet<TileBase>();
                    void Put(TileBase tile,int x,int y){if(tile==null||!used.Add(tile))return;map.SetTile(new Vector3Int(x,y,0),tile);placed++;}
                    TileBase At(string old)=>tiles.FirstOrDefault(e=>e.original==old)?.tile;
                    void Pal(int n,int x,int y)=>Put(At("Assets/Pallete/Pallete1_"+n+".asset"),x,y);
                    int ruleX=0;
                    foreach(var item in tiles.Where(e=>Family(e.original,e.tile)==family&&(e.tile is RuleTile||e.tile is NeoRiverTile||e.tile is NeoShoreTile||e.tile.GetType().Name.Contains("Animated"))).OrderBy(e=>e.tile.name))
                    {Put(item.tile,(ruleX%8)*2,4+(ruleX/8)*3);ruleX++;}
                    if(family==0)
                    {Pal(1,0,0);Pal(2,2,0);Pal(224,4,0);for(int i=280;i<=301;i++)Pal(i,(i-280)%8,-3-(i-280)/8);for(int i=0;i<4;i++)Put(At("Assets/Pallete/PathExtras_"+i+".asset"),10+i%2,-3-i/2);}
                    if(family==1)
                    {
                        for(int group=0;group<3;group++)for(int row=0;row<3;row++)for(int col=0;col<3;col++)Pal((group==0?104:group==1?107:128)+row*8+col,group*4+col,-row);
                        // Extra slopes retain the source sheet's relative coordinates.
                        for(int n=104;n<=175;n++)Pal(n,(n-104)%8,-5-(n-104)/8);
                        foreach(int n in new[]{190,191,207})Pal(n,10+(n%3),-5);
                    }
                    if(family==2)
                    {
                        for(int row=0;row<3;row++)for(int col=0;col<2;col++)Pal(470+row*8+col,col,-row);
                        for(int i=0;i<4;i++)Put(At("Assets/Pallete/treeForeground_"+i+".asset"),4+i%2,-i/2);
                        for(int i=0;i<6;i++)Put(At("Assets/Visual32/Tiles/Tree_"+i+".asset"),8+i%2,-i/2);
                    }
                    if(family==4)
                    {
                        var bridge=tiles.Select(e=>e.tile).OfType<Tile>().Where(t=>t.sprite!=null&&t.sprite.name.StartsWith("Hanging bridge_")).GroupBy(t=>t.sprite).Select(g=>g.OrderBy(t=>t.name.EndsWith(" 1")?1:0).First());
                        foreach(var tile in bridge)
                        {
                            var sprite=tile.sprite;
                            if(new[]{"Hanging bridge_24","Hanging bridge_25","Hanging bridge_26"}.Contains(sprite.name))Put(tile,0,24-int.Parse(sprite.name.Substring(sprite.name.LastIndexOf('_')+1)));
                            else Put(tile,4+(int)(sprite.rect.x/sprite.pixelsPerUnit),(int)(sprite.rect.y/sprite.pixelsPerUnit)-2);
                        }
                    }
                    int cursor=0;
                    foreach(var item in tiles.Where(e=>Family(e.original,e.tile)==family).OrderBy(e=>e.original))
                    {if(used.Contains(item.tile))continue;if(family==4&&item.tile is Tile candidate&&used.OfType<Tile>().Any(t=>t.sprite==candidate.sprite))continue;Put(item.tile,cursor%16,-18-cursor/16);cursor++;}
                    map.CompressBounds();PrefabUtility.SaveAsPrefabAsset(root,path);
                }
                finally{PrefabUtility.UnloadPrefabContents(root);}
                if(!AssetDatabase.LoadAllAssetsAtPath(path).OfType<GridPalette>().Any())throw new InvalidOperationException("GridPalette missing: "+path);
                report.Add(Names[family]+": "+placed+" existing tiles; "+path);
            }
        }
        finally{UnityEngine.SceneManagement.SceneManager.SetActiveScene(active);EditorSceneManager.CloseScene(temporary,true);}
        AssetDatabase.SaveAssets();File.WriteAllLines("docs/organization/palettes.txt",report);return string.Join("\n",report);
    }
    static UnityEngine.SceneManagement.Scene SceneManagerActive()=>UnityEngine.SceneManagement.SceneManager.GetActiveScene();
    [MenuItem("Neo/Proyecto/Paletas de trabajo")]
    public static void ShowPalettes(){Selection.activeObject=AssetDatabase.LoadAssetAtPath<DefaultAsset>(Folder);EditorGUIUtility.PingObject(Selection.activeObject);}
    [MenuItem("Neo/Proyecto/Guia de organizacion")]
    public static void Guide()=>EditorUtility.OpenWithDefaultApp(Path.GetFullPath("docs/organization/README.md"));
}
