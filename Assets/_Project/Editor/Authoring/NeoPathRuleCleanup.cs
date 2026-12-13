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

// Bake connection masks using the existing sand and grass; no scene repainting.
public static class NeoPathRuleCleanup
{
    public const string TilePath="Assets/_Project/Tiles/Terrain/PathTile.asset";
    public const string SheetPath="Assets/_Project/Art/Environment/Sheets/Path32Pieces.asset";
    public const string Folder="docs/design/environment32";
    public static readonly Vector3Int[] Neighbours={new Vector3Int(0,1),new Vector3Int(1,1),new Vector3Int(1,0),new Vector3Int(1,-1),new Vector3Int(0,-1),new Vector3Int(-1,-1),new Vector3Int(-1,0),new Vector3Int(-1,1)};
    static Texture2D Read(string p){var t=new Texture2D(2,2,TextureFormat.RGBA32,false);t.LoadImage(File.ReadAllBytes(p));return t;}
    public static int Key(int mask)=>NeoShoreTile.KeyFromNeighbours((mask&1)!=0,(mask&2)!=0,(mask&4)!=0,(mask&8)!=0,(mask&16)!=0,(mask&32)!=0,(mask&64)!=0,(mask&128)!=0);
    public static string LogicalLayout()
    {
        var path=AssetDatabase.LoadAssetAtPath<TileBase>(TilePath);var text=new StringBuilder();
        foreach(var map in UnityEngine.Object.FindObjectsByType<Tilemap>().OrderBy(m=>m.name))
        {
            text.Append(map.name).Append(map.transform.localToWorldMatrix).Append(map.color).Append(map.gameObject.layer);
            var renderer=map.GetComponent<TilemapRenderer>();if(renderer!=null)text.Append(renderer.sortingLayerID).Append(renderer.sortingOrder).Append(renderer.enabled);
            var collider=map.GetComponent<TilemapCollider2D>();if(collider!=null)text.Append(collider.enabled).Append(collider.isTrigger);
            foreach(var p in map.cellBounds.allPositionsWithin)
            {
                var tile=map.GetTile(p);if(tile==null)continue;AssetDatabase.TryGetGUIDAndLocalFileIdentifier(tile,out string guid,out long id);
                text.Append(p).Append(guid).Append(id).Append(map.GetColor(p));
                // Rule-selected orientation is presentation; authored non-path matrices stay fixed.
                if(tile!=path)text.Append(map.GetTransformMatrix(p));
            }
        }
        using(var hash=SHA256.Create())return Convert.ToBase64String(hash.ComputeHash(Encoding.UTF8.GetBytes(text.ToString())));
    }
    static bool Filled(NeoShoreTile.Quarter kind,float u,float v)
    {
        const float inset=2,centre=8,radius=6;
        switch(kind)
        {
            case NeoShoreTile.Quarter.OpenVertical:return v>=inset;
            case NeoShoreTile.Quarter.OpenHorizontal:return u>=inset;
            case NeoShoreTile.Quarter.OuterCorner:return u>=inset&&v>=inset&&(u>=centre||v>=centre||(u-centre)*(u-centre)+(v-centre)*(v-centre)<=radius*radius);
            case NeoShoreTile.Quarter.InnerCorner:return u*u+v*v>=inset*inset;
            default:return true;
        }
    }
    public static void Example(string name)
    {
        var tile=AssetDatabase.LoadAssetAtPath<TileBase>(TilePath);var preview=EditorSceneManager.NewPreviewScene();
        var grid=new GameObject("Path preview",typeof(Grid));UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(grid,preview);
        var go=new GameObject("Examples",typeof(Tilemap));go.transform.SetParent(grid.transform,false);var map=go.GetComponent<Tilemap>();
        var raw=new Dictionary<string,Texture2D>();
        try
        {
            var pattern=new[]{"111101","111101","111101","111101","000000","111111"};
            for(int row=0;row<6;row++)for(int col=0;col<6;col++)if(pattern[row][col]=='1')map.SetTile(new Vector3Int(col,5-row),tile);
            map.RefreshAllTiles();var terrain=Read("Assets/_Project/Art/Visual32/Terrain.png");var grass=terrain.GetPixels(0,terrain.height-32,32,32);var image=new Texture2D(192,192);
            for(int cy=0;cy<6;cy++)for(int cx=0;cx<6;cx++)
            {
                var p=new Vector3Int(cx,cy);var sprite=map.GetSprite(p);var pixels=(Color[])grass.Clone();
                if(sprite!=null)
                {
                    var source=sprite.texture;string sourcePath=AssetDatabase.GetAssetPath(source);
                    if(sourcePath.EndsWith(".png")){if(!raw.TryGetValue(sourcePath,out source)){source=Read(sourcePath);raw[sourcePath]=source;}}
                    var inverse=map.GetTransformMatrix(p).inverse;
                    for(int y=0;y<32;y++)for(int x=0;x<32;x++)
                    {
                        var q=inverse.MultiplyPoint3x4(new Vector3((x+.5f)/32-.5f,(y+.5f)/32-.5f));
                        int sx=Mathf.Clamp((int)((q.x+.5f)*sprite.rect.width),0,(int)sprite.rect.width-1),sy=Mathf.Clamp((int)((q.y+.5f)*sprite.rect.height),0,(int)sprite.rect.height-1);
                        pixels[y*32+x]=source.GetPixel((int)sprite.rect.x+sx,(int)sprite.rect.y+sy);
                    }
                }
                image.SetPixels(cx*32,cy*32,32,32,pixels);
            }
            image.Apply();NeoEnvironment32Art.Write(NeoEnvironment32Art.Scale(image,576,576),Folder+"/path-"+name+".png");UnityEngine.Object.DestroyImmediate(image);UnityEngine.Object.DestroyImmediate(terrain);
        }
        finally{foreach(var source in raw.Values)UnityEngine.Object.DestroyImmediate(source);EditorSceneManager.ClosePreviewScene(preview);}
    }
    public static string Bake()
    {
        var tile=AssetDatabase.LoadAssetAtPath<NeoFriendRuleTile>(TilePath);if(tile==null)throw new InvalidOperationException("Path friend RuleTile not found.");
        string before=LogicalLayout();SessionState.SetString("PathCleanup.Layout",before);
        string backup="Backups/PathCleanup-"+DateTime.Now.ToString("yyyyMMdd-HHmmss");Directory.CreateDirectory(backup);
        File.Copy(TilePath,backup+"/PathTile.asset");File.Copy(TilePath+".meta",backup+"/PathTile.asset.meta");
        if(File.Exists(SheetPath))File.Copy(SheetPath,backup+"/Path32Pieces.asset");
        File.WriteAllText("docs/validation/path-cleanup-backup.txt",backup+"\n"+before);
        if(!File.Exists(Folder+"/path-before-cleanup.png"))Example("before-cleanup");
        var terrain=Read("Assets/_Project/Art/Visual32/Terrain.png");var grass=terrain.GetPixels(0,terrain.height-32,32,32);
        // The standalone swatch has no baked edge shadows or atlas neighbours.
        var sand=new Texture2D(32,32,TextureFormat.RGBA32,false);sand.SetPixels(terrain.GetPixels(32,terrain.height-32,32,32));sand.Apply();
        var keys=new List<int>();var representatives=new List<int>();for(int m=0;m<256;m++)if(!keys.Contains(Key(m))){keys.Add(Key(m));representatives.Add(m);}
        var existing=AssetDatabase.LoadAssetAtPath<Texture2D>(SheetPath);var prior=AssetDatabase.LoadAllAssetsAtPath(SheetPath).OfType<Sprite>().ToDictionary(s=>s.name);
        var sheet=existing??new Texture2D(256,192,TextureFormat.RGBA32,false){name="Path32Pieces",filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp};
        sheet.SetPixels32(new Color32[sheet.width*sheet.height]);var sprites=new Sprite[keys.Count];
        for(int i=0;i<keys.Count;i++)
        {
            int ox=i%8*32,oy=sheet.height-(i/8+1)*32;
            var clean=new bool[1024];
            for(int y=0;y<32;y++)for(int x=0;x<32;x++)
            {
                int q=x/16+y/16*2;var kind=(NeoShoreTile.Quarter)(keys[i]/(int)Mathf.Pow(5,q)%5);
                float u=x<16?x+.5f:31.5f-x,v=y<16?y+.5f:31.5f-y;
                clean[y*32+x]=Filled(kind,u,v);
            }
            var rough=NeoOrganicTileEdges.Roughen(clean);
            for(int y=0;y<32;y++)for(int x=0;x<32;x++)sheet.SetPixel(ox+x,oy+31-y,rough[y*32+x]?sand.GetPixel(x,31-y):grass[(31-y)*32+x]);
            string name="Path32_k"+keys[i];sprites[i]=prior.TryGetValue(name,out var s)?s:Sprite.Create(sheet,new Rect(ox,oy,32,32),new Vector2(.5f,.5f),32,0,SpriteMeshType.FullRect);sprites[i].name=name;
        }
        sheet.Apply();if(existing==null)AssetDatabase.CreateAsset(sheet,SheetPath);foreach(var s in sprites)if(!AssetDatabase.Contains(s))AssetDatabase.AddObjectToAsset(s,sheet);
        Undo.RecordObject(tile,"Clean path connections");tile.m_TilingRules.Clear();
        for(int i=0;i<keys.Count;i++)
        {
            int mask=representatives[i];bool B(int bit)=>(mask&(1<<bit))!=0;
            var rule=new RuleTile.TilingRule{m_Id=i,m_Sprites=new[]{sprites[i]},m_Output=RuleTile.TilingRuleOutput.OutputSprite.Single,m_ColliderType=tile.m_DefaultColliderType,m_RuleTransform=RuleTile.TilingRuleOutput.Transform.Fixed};rule.m_Neighbors.Clear();rule.m_NeighborPositions.Clear();
            for(int bit=0;bit<8;bit++){if(bit%2==1&&(!B((bit+7)%8)||!B((bit+1)%8)))continue;rule.m_NeighborPositions.Add(Neighbours[bit]);rule.m_Neighbors.Add(B(bit)?1:2);}tile.m_TilingRules.Add(rule);
        }
        tile.m_DefaultSprite=sprites[keys.IndexOf(Key(255))];tile.UpdateNeighborPositions();EditorUtility.SetDirty(sheet);EditorUtility.SetDirty(tile);AssetDatabase.SaveAssetIfDirty(sheet);AssetDatabase.SaveAssetIfDirty(tile);
        foreach(var map in UnityEngine.Object.FindObjectsByType<Tilemap>())map.RefreshAllTiles();
        foreach(var source in new[]{terrain,sand})UnityEngine.Object.DestroyImmediate(source);
        if(LogicalLayout()!=before)throw new InvalidOperationException("Logical scene changed.");Example("after-cleanup");return keys.Count+" consistent path states; existing terrain material and stair friends preserved.";
    }
}
