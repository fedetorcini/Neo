using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Tilemaps;

// Packs existing materials and shore masks; does not repaint the scene.
public static class NeoPalettePondRepair
{
    const string Palette="Assets/Sprites/AniamtedTiles/Pallete1.png";
    const string Frames="Assets/Sprites/AniamtedTiles/Pond32Frames.asset";
    static Texture2D Read(string p){var t=new Texture2D(2,2,TextureFormat.RGBA32,false);t.LoadImage(NeoOrganizedFiles.ReadAllBytes(p));return t;}
    public static int PaletteMaterials(Texture2D image,NeoEnvironment32Audit.Inventory inv)
    {
        var entry=inv.textures.First(t=>t.path==Palette);
        var old=Read(Path.Combine(inv.backup,Palette));
        var art=Read(NeoEnvironment32Art.Folder+"/generated-terrain.png");
        var atlas=NeoEnvironment32Art.Scale(art,512,256);
        var interior=new Texture2D(24,24);interior.SetPixels(atlas.GetPixels(292,100,24,24));interior.Apply();
        var material=NeoEnvironment32Art.Scale(interior,32,32);
        var sandColors=new HashSet<string>{"D8C880FF","D0B068FF","E8E0A0FF"};
        int changed=0;
        foreach(var s in entry.sprites)
        {
            int n=int.Parse(s.name.Substring(9));
            bool surface=(n>=72&&n<=83)||(n>=104&&n<=175)||(n>=224&&n<=231)||(n>=280&&n<=301)||
                new[]{317,318,325,326,338,339,340,341,348,349,389,390,397,398}.Contains(n);
            if(!surface)continue;
            bool touched=false;
            for(int y=0;y<32;y++)for(int x=0;x<32;x++)
            {
                var original=old.GetPixel((int)s.rect.x+x/2,(int)s.rect.y+y/2);
                // Only the technical enlargement still has these exact old colors.
                var current=image.GetPixel((int)s.rect.x*2+x,(int)s.rect.y*2+y);
                if(!sandColors.Contains(ColorUtility.ToHtmlStringRGBA(original))||
                    ColorUtility.ToHtmlStringRGBA(current)!=ColorUtility.ToHtmlStringRGBA(original))continue;
                image.SetPixel((int)s.rect.x*2+x,(int)s.rect.y*2+y,material.GetPixel(x,y));touched=true;
            }
            if(touched)changed++;
        }
        // Each original boulder is THREE columns by THREE rows. Never overwrite
        // the right wall of the first boulder as though it belonged to the second.
        var complete=Read(NeoEnvironment32Art.Folder+"/rock-complete-reference.png");
        var terrain=Read("Assets/Visual32/Art/Terrain.png");
        var stoneGround=terrain.GetPixels(32,0,32,32);
        var layout=JsonUtility.FromJson<NeoEnvironment32Art.Plan>(NeoOrganizedFiles.ReadAllText(NeoEnvironment32Art.Folder+"/layout.json"));
        var insideCorner=layout.groups[0].slots.First(s=>s.sprite.name=="Pallete1_116");
        if(complete.width!=96||complete.height!=96)throw new InvalidOperationException("Complete rock reference must be 3x3 cells.");
        for(int row=0;row<3;row++)for(int col=0;col<3;col++)
        {
            var a=entry.sprites.First(s=>s.name=="Pallete1_"+(104+row*8+col));
            var b=entry.sprites.First(s=>s.name=="Pallete1_"+(107+row*8+col));
            var pixels=complete.GetPixels(col*32,(2-row)*32,32,32);
            image.SetPixels((int)a.rect.x*2,(int)a.rect.y*2,32,32,pixels);
            // The second scheme's centre is concave, not the first boulder's top face.
            if(row==1&&col==1)pixels=atlas.GetPixels(insideCorner.column*32,(7-insideCorner.row)*32,32,32);
            for(int y=0;y<32;y++)for(int x=0;x<32;x++)
            {
                var c=old.GetPixel((int)a.rect.x+x/2,(int)a.rect.y+y/2);
                var painted=pixels[y*32+x];
                if((c.g>c.r*1.15f&&c.g>c.b*1.1f)||(painted.g>painted.r*1.08f&&painted.g>painted.b*1.15f))pixels[y*32+x]=stoneGround[y*32+x];
            }
            image.SetPixels((int)b.rect.x*2,(int)b.rect.y*2,32,32,pixels);
        }
        // Complete the sand-backed scheme without replacing its distinct inner corner.
        var missingSandRock=new HashSet<int>{128,129,130,138,146};
        for(int row=0;row<3;row++)for(int col=0;col<3;col++)
        {
            int index=128+row*8+col;
            var sprite=entry.sprites.First(s=>s.name=="Pallete1_"+index);
            var pixels=missingSandRock.Contains(index)?complete.GetPixels(col*32,(2-row)*32,32,32):
                image.GetPixels((int)sprite.rect.x*2,(int)sprite.rect.y*2,32,32);
            for(int y=0;y<32;y++)for(int x=0;x<32;x++)
            {
                var original=old.GetPixel((int)sprite.rect.x+x/2,(int)sprite.rect.y+y/2);
                var painted=pixels[y*32+x];
                if(sandColors.Contains(ColorUtility.ToHtmlStringRGBA(original))||
                    (painted.g>painted.r*1.08f&&painted.g>painted.b*1.15f))pixels[y*32+x]=material.GetPixel(x,y);
            }
            image.SetPixels((int)sprite.rect.x*2,(int)sprite.rect.y*2,32,32,pixels);
        }
        UnityEngine.Object.DestroyImmediate(complete);
        UnityEngine.Object.DestroyImmediate(terrain);
        foreach(var t in new[]{old,art,atlas,interior,material})UnityEngine.Object.DestroyImmediate(t);
        return changed;
    }
    public static string ApplyPalette()
    {
        var inv=JsonUtility.FromJson<NeoEnvironment32Audit.Inventory>(NeoOrganizedFiles.ReadAllText(NeoEnvironment32Audit.ReportPath));
        var image=Read(Palette);int n=PaletteMaterials(image,inv);image.Apply();NeoEnvironment32Art.Write(image,Palette);
        NeoOrganizedAssets.ImportAsset(Palette,ImportAssetOptions.ForceSynchronousImport|ImportAssetOptions.ForceUpdate);
        return n+" sand sprites updated; second complete boulder has stone ground.";
    }
    public static string CompletePathSheets()
    {
        var inv=JsonUtility.FromJson<NeoEnvironment32Audit.Inventory>(NeoOrganizedFiles.ReadAllText(NeoEnvironment32Audit.ReportPath));
        var source=Read(NeoEnvironment32Art.Folder+"/generated-terrain.png");var atlas=NeoEnvironment32Art.Scale(source,512,256);
        var part=new Texture2D(24,24);part.SetPixels(atlas.GetPixels(292,100,24,24));part.Apply();var sand=NeoEnvironment32Art.Scale(part,32,32);
        var terrain=Read("Assets/Visual32/Art/Terrain.png");var grass=terrain.GetPixels(0,terrain.height-32,32,32);
        int count=0;
        foreach(var entry in inv.textures.Where(t=>t.path.EndsWith("/PathExtras.png")||t.path.EndsWith("/PathNarrow.png")))
        {
            var image=Read(entry.path);var old=Read(Path.Combine(inv.backup,entry.path));
            foreach(var s in entry.sprites)
            {
                for(int y=0;y<32;y++)for(int x=0;x<32;x++)
                {
                    var c=old.GetPixel((int)s.rect.x+x/2,(int)s.rect.y+y/2);
                    var pixel=c.g>c.r*1.15f&&c.g>c.b*1.1f?grass[y*32+x]:sand.GetPixel(x,y);pixel.a=c.a;
                    image.SetPixel((int)s.rect.x*2+x,(int)s.rect.y*2+y,pixel);
                }
                count++;
            }
            image.Apply();NeoEnvironment32Art.Write(image,entry.path);UnityEngine.Object.DestroyImmediate(old);
            NeoOrganizedAssets.ImportAsset(entry.path,ImportAssetOptions.ForceSynchronousImport|ImportAssetOptions.ForceUpdate);
        }
        foreach(var t in new[]{source,atlas,part,sand,terrain})UnityEngine.Object.DestroyImmediate(t);
        return count+" path variants normalized.";
    }
    static Vector2Int Origin(NeoShoreTile.Quarter kind,int qx,int qy)
    {
        int X(bool edge)=>edge?(qx==0?0:3):(qx==0?2:1);
        int Y(bool edge)=>edge?(qy==0?0:3):(qy==0?2:1);
        switch(kind)
        {
            case NeoShoreTile.Quarter.InnerCorner:return new Vector2Int(16+qx*8,qy*8);
            case NeoShoreTile.Quarter.OuterCorner:return new Vector2Int(X(true)*8,16+Y(true)*8);
            case NeoShoreTile.Quarter.OpenVertical:return new Vector2Int(X(false)*8,16+Y(true)*8);
            case NeoShoreTile.Quarter.OpenHorizontal:return new Vector2Int(X(true)*8,16+Y(false)*8);
            default:return new Vector2Int(X(false)*8,16+Y(false)*8);
        }
    }
    static int Key(int mask)=>NeoShoreTile.KeyFromNeighbours((mask&1)!=0,(mask&2)!=0,(mask&4)!=0,(mask&8)!=0,(mask&16)!=0,(mask&32)!=0,(mask&64)!=0,(mask&128)!=0);
    public static string BakePond()
    {
        var existingSheet=NeoOrganizedAssets.LoadAssetAtPath<Texture2D>(Frames);
        var existingSprites=NeoOrganizedAssets.LoadAllAssetsAtPath(Frames).OfType<Sprite>().ToDictionary(s=>s.name);
        var tile=NeoOrganizedAssets.LoadAssetAtPath<RuleTile>("Assets/Sprites/AniamtedTiles/Pond.asset");
        var template=Read("Assets/Sprites/AniamtedTiles/Shore/lago_pasto.png");
        var materials=Read("Assets/Visual32/Art/Terrain.png");
        var grass=materials.GetPixels(0,materials.height-32,32,32);
        var water=materials.GetPixels(64,materials.height-32,32,32);
        var keys=new List<int>();var masks=new List<int>();
        for(int m=0;m<256;m++){int key=Key(m);if(!keys.Contains(key)){keys.Add(key);masks.Add(m);}}
        const int frames=8,cols=16;
        int count=keys.Count*frames,rows=(count+cols-1)/cols;
        var sheet=existingSheet??new Texture2D(cols*32,rows*32,TextureFormat.RGBA32,false){name="Pond32Frames",filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp};
        if(sheet.width!=cols*32||sheet.height!=rows*32)throw new InvalidOperationException("Existing frame layout changed.");
        sheet.SetPixels32(new Color32[sheet.width*sheet.height]);
        var all=new Sprite[count];
        for(int piece=0;piece<keys.Count;piece++)
        {
            var wet=new bool[1024];
            for(int y=0;y<32;y++)for(int x=0;x<32;x++)
            {
                int q=x/16+(y/16)*2;var kind=(NeoShoreTile.Quarter)(keys[piece]/(int)Mathf.Pow(5,q)%5);
                var origin=Origin(kind,x/16,y/16);
                wet[y*32+x]=template.GetPixel(origin.x+x%16/2,template.height-1-origin.y-y%16/2).a>.5f;
                // All five quarter shapes share this template's shoreline inset.
                // Mixing an outer corner with a different inset creates protrusions.
            }
            wet=NeoOrganicTileEdges.Roughen(wet);
            for(int f=0;f<frames;f++)
            {
                int index=piece*frames+f,ox=index%cols*32,oy=sheet.height-index/cols*32-32;
                for(int y=0;y<32;y++)for(int x=0;x<32;x++)
                {
                    bool rim=false;
                    if(wet[y*32+x])for(int dy=-1;dy<=1;dy++)for(int dx=-1;dx<=1;dx++)
                    {int px=x+dx,py=y+dy;if(px>=0&&px<32&&py>=0&&py<32&&!wet[py*32+px])rim=true;}
                    var c=!wet[y*32+x]?grass[(31-y)*32+x]:rim?NeoOrganicTileEdges.Earth(x,y):water[(31-y)*32+(x+f*4)%32];
                    sheet.SetPixel(ox+x,oy+31-y,c);
                }
                string name="Pond32_k"+keys[piece]+"_f"+f;
                all[index]=existingSprites.TryGetValue(name,out var prior)?prior:Sprite.Create(sheet,new Rect(ox,oy,32,32),new Vector2(.5f,.5f),32,0,SpriteMeshType.FullRect);
                all[index].name=name;
            }
        }
        sheet.Apply();if(existingSheet==null)NeoOrganizedAssets.CreateAsset(sheet,Frames);foreach(var sprite in all)if(!NeoOrganizedAssets.Contains(sprite))NeoOrganizedAssets.AddObjectToAsset(sprite,sheet);
        EditorUtility.SetDirty(sheet);
        Undo.RecordObject(tile,"Restore animated pond shores");
        var positions=new[]{new Vector3Int(0,1),new Vector3Int(1,1),new Vector3Int(1,0),new Vector3Int(1,-1),new Vector3Int(0,-1),new Vector3Int(-1,-1),new Vector3Int(-1,0),new Vector3Int(-1,1)};
        tile.m_TilingRules.Clear();
        for(int i=0;i<keys.Count;i++)
        {
            int mask=masks[i];bool Has(int bit)=>(mask&(1<<bit))!=0;
            var rule=new RuleTile.TilingRule{m_Id=i,m_Sprites=all.Skip(i*frames).Take(frames).ToArray(),m_Output=RuleTile.TilingRuleOutput.OutputSprite.Animation,m_MinAnimationSpeed=4,m_MaxAnimationSpeed=4,m_ColliderType=tile.m_DefaultColliderType,m_RuleTransform=RuleTile.TilingRuleOutput.Transform.Fixed};
            rule.m_Neighbors.Clear();rule.m_NeighborPositions.Clear();
            for(int bit=0;bit<8;bit++)
            {
                if(bit%2==1&&(!Has((bit+7)%8)||!Has((bit+1)%8)))continue;
                rule.m_NeighborPositions.Add(positions[bit]);rule.m_Neighbors.Add(Has(bit)?1:2);
            }
            tile.m_TilingRules.Add(rule);
        }
        tile.m_DefaultSprite=all[keys.IndexOf(Key(255))*frames];tile.UpdateNeighborPositions();
        EditorUtility.SetDirty(tile);NeoOrganizedAssets.SaveAssetIfDirty(sheet);NeoOrganizedAssets.SaveAssetIfDirty(tile);
        foreach(var map in UnityEngine.Object.FindObjectsByType<Tilemap>())map.RefreshAllTiles();
        UnityEngine.Object.DestroyImmediate(template);UnityEngine.Object.DestroyImmediate(materials);
        return keys.Count+" shore states, "+frames+" synchronized frames per state.";
    }
}
