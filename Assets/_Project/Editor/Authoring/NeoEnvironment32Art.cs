using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

/// <summary>Mechanical atlas packing only. Artwork comes from the approved references and imagegen.</summary>
public static class NeoEnvironment32Art
{
    public const string Folder="docs/design/environment32";
    [Serializable] public class Slot { public NeoEnvironment32Audit.SpriteEntry sprite; public int column,row; }
    [Serializable] public class Group { public string name,source,generated;public int columns,rows;public List<Slot> slots=new List<Slot>(); }
    [Serializable] public class Plan { public List<Group> groups=new List<Group>(); }
    static Texture2D Read(string path) { var t=new Texture2D(2,2,TextureFormat.RGBA32,false);t.LoadImage(NeoOrganizedFiles.ReadAllBytes(path));return t; }
    public static void Write(Texture2D t,string path){NeoOrganizedDirectories.CreateDirectory(Path.GetDirectoryName(path));NeoOrganizedFiles.WriteAllBytes(path,t.EncodeToPNG());UnityEngine.Object.DestroyImmediate(t);}
    public static Texture2D Scale(Texture2D source,int width,int height)
    {
        var t=new Texture2D(width,height,TextureFormat.RGBA32,false);var colors=source.GetPixels32();var target=new Color32[width*height];
        for(int y=0;y<height;y++)for(int x=0;x<width;x++)target[y*width+x]=colors[Mathf.Min(source.height-1,y*source.height/height)*source.width+Mathf.Min(source.width-1,x*source.width/width)];
        t.SetPixels32(target);t.Apply();return t;
    }
    public static string Prepare()
    {
        var inventory=JsonUtility.FromJson<NeoEnvironment32Audit.Inventory>(NeoOrganizedFiles.ReadAllText(NeoEnvironment32Audit.ReportPath));
        var plan=new Plan();
        var used=inventory.tiles.SelectMany(t=>t.sprites).Where(s=>s.path.EndsWith(".png")).GroupBy(s=>s.guid+":"+s.fileId).Select(g=>g.First()).ToArray();
        string[] animated={"BlueWildflowers.png","PurpleBellflowers.png","YellowDaisies.png","flores.png","RiverReeds.png","RiverRock.png"};
        foreach(string name in new[]{"terrain"})
        {
            var group=new Group {name=name,columns=name=="terrain"?16:5,rows=name=="terrain"?8:6,generated=Folder+"/generated-"+name+".png"};
            var selected=used.Where(s=>s.path.IndexOf("RiverTileAnimated",StringComparison.Ordinal)<0 && s.path.IndexOf("treeForeground",StringComparison.Ordinal)<0 &&
                !(s.path.EndsWith("Pallete1.png")&&new[]{"Pallete1_470","Pallete1_471","Pallete1_478","Pallete1_479","Pallete1_486","Pallete1_487"}.Contains(s.name)) &&
                (name=="vegetation" ? animated.Any(a=>s.path.EndsWith(a)) : !animated.Any(a=>s.path.EndsWith(a))))
                .OrderBy(s=>s.path).ThenByDescending(s=>s.rect.y).ThenBy(s=>s.rect.x).ToArray();
            var atlas=new Texture2D(group.columns*16,group.rows*16,TextureFormat.RGBA32,false);atlas.SetPixels32(new Color32[atlas.width*atlas.height]);
            int i=0;
            foreach(var sprite in selected)
            {
                int col=i%group.columns,row=i/group.columns;if(row>=group.rows)throw new InvalidOperationException("Atlas insuficiente");
                var source=Read(Path.Combine(inventory.backup,sprite.path));var r=sprite.rect;
                for(int y=0;y<16;y++)for(int x=0;x<16;x++)atlas.SetPixel(col*16+x,(group.rows-1-row)*16+y,source.GetPixel((int)r.x+x,(int)r.y+y));
                UnityEngine.Object.DestroyImmediate(source);group.slots.Add(new Slot{sprite=sprite,column=col,row=row});i++;
            }
            atlas.Apply();Write(Scale(atlas,atlas.width*4,atlas.height*4),Folder+"/source-"+name+".png");UnityEngine.Object.DestroyImmediate(atlas);plan.groups.Add(group);
        }
        NeoOrganizedFiles.WriteAllText(Folder+"/layout.json",JsonUtility.ToJson(plan,true));
        return string.Join("; ",plan.groups.Select(g=>g.name+": "+g.slots.Count+" piezas"));
    }
    public static string Stage()
    {
        var inventory=JsonUtility.FromJson<NeoEnvironment32Audit.Inventory>(NeoOrganizedFiles.ReadAllText(NeoEnvironment32Audit.ReportPath));
        var plan=JsonUtility.FromJson<Plan>(NeoOrganizedFiles.ReadAllText(Folder+"/layout.json"));
        bool includeRules=UnityEditor.SessionState.GetBool("NeoEnvironment32.IncludeTerrainRules",false);
        var terrainRules=new[]{"Assets/Sprites/AniamtedTiles/PathTile.asset","Assets/Sprites/AniamtedTiles/Mountain.asset","Assets/Sprites/AniamtedTiles/EscaleraMontana.asset"};
        bool includePond=UnityEditor.SessionState.GetBool("NeoEnvironment32.IncludePond",false);
        var pondPath="Assets/Sprites/AniamtedTiles/Pond.asset";
        var paletteIds=new HashSet<string>(inventory.tiles.Where(t=>t.path.StartsWith("Assets/Pallete/",StringComparison.Ordinal)).SelectMany(t=>t.sprites).Select(s=>s.path+":"+s.fileId));
        var allowed=inventory.tiles.Where(t=>t.path.StartsWith("Assets/Pallete/",StringComparison.Ordinal)||(includeRules&&terrainRules.Contains(t.path))||(includePond&&t.path==pondPath)).SelectMany(t=>t.sprites).GroupBy(s=>s.path+":"+s.fileId).Select(g=>g.First()).ToArray();
        var allowedPaths=new HashSet<string>(allowed.Select(s=>s.path));
        var allowedIds=new HashSet<string>(allowed.Select(s=>s.path+":"+s.fileId));
        plan.groups=plan.groups.Where(g=>g.name=="terrain").ToList();
        // Modular stair artwork is owned by NeoModularStairsAuthoring; do not restore
        // the old metal steps from the historical contact sheet during terrain packing.
        foreach(var group in plan.groups) group.slots=group.slots.Where(s=>allowedIds.Contains(s.sprite.path+":"+s.sprite.fileId)&&
            !s.sprite.path.EndsWith("/MountainStairs.png")&&!s.sprite.path.EndsWith("/EscaleraHorizontalPerspectiva.png")).ToList();
        NeoOrganizedFiles.WriteAllText(Folder+"/palette-layout.json",JsonUtility.ToJson(plan,true));
        var grassReference=Read("Assets/Visual32/Art/Terrain.png");
        var groundPixels=grassReference.GetPixels(0,grassReference.height-32,32,32);
        // Use the detailed sand material, rather than the earlier reference swatch.
        var materialSource=Read(Folder+"/generated-terrain.png");
        var materialAtlas=Scale(materialSource,512,256);
        var sandInterior=new Texture2D(24,24,TextureFormat.RGBA32,false);
        sandInterior.SetPixels(materialAtlas.GetPixels(9*32+4,3*32+4,24,24));sandInterior.Apply();
        var sandMaterial=Scale(sandInterior,32,32);var pathPixels=sandMaterial.GetPixels();
        UnityEngine.Object.DestroyImmediate(sandInterior);UnityEngine.Object.DestroyImmediate(sandMaterial);
        // The approved water swatch tiles cleanly; atlas borders contain neighbouring art.
        var pondWater=grassReference.GetPixels(64,grassReference.height-32,32,32);
        UnityEngine.Object.DestroyImmediate(materialSource);UnityEngine.Object.DestroyImmediate(materialAtlas);
        var pathIds=new HashSet<string>(inventory.tiles.Where(t=>t.path==terrainRules[0]).SelectMany(t=>t.sprites).Select(s=>s.path+":"+s.fileId));
        foreach(var sprite in allowed.Where(s=>s.path.EndsWith("Pallete1.png")&&new[]{"Pallete1_224","Pallete1_280","Pallete1_288","Pallete1_289","Pallete1_292"}.Contains(s.name)))pathIds.Add(sprite.path+":"+sprite.fileId);
        UnityEngine.Object.DestroyImmediate(grassReference);
        var staged=new Dictionary<string,Texture2D>();
        foreach(var item in inventory.textures)
        {
            if(item.ppu==32 || !allowedPaths.Contains(item.path))continue;
            var importer=NeoAssetCatalog.ImporterAtPath(item.path) as UnityEditor.TextureImporter;
            bool alreadyNative=importer!=null&&Mathf.Approximately(importer.spritePixelsPerUnit,item.ppu*2);
            var source=Read(alreadyNative?item.path:Path.Combine(inventory.backup,item.path));
            staged[item.path]=Scale(source,item.width*2,item.height*2);UnityEngine.Object.DestroyImmediate(source);
        }
        foreach(var group in plan.groups)
        {
            var generated=Read(group.generated);
            if(group.slots.Count>0)
            {
                var atlas=Scale(generated,group.columns*32,group.rows*32);
                foreach(var slot in group.slots)
                {
                    var dest=staged[slot.sprite.path];var rect=slot.sprite.rect;
                    var pixels=atlas.GetPixels(slot.column*32,(group.rows-1-slot.row)*32,32,32);
                    var original=Read(Path.Combine(inventory.backup,slot.sprite.path));
                    bool ruleOnly=!paletteIds.Contains(slot.sprite.path+":"+slot.sprite.fileId);
                    // Normalize embedded ground on cliff pieces, but retain foliage materials.
                    bool grassSurface=ruleOnly||(slot.sprite.path.EndsWith("Pallete1.png")&&int.TryParse(slot.sprite.name.Substring(9),out int terrainIndex)&&terrainIndex<224);
                    bool pathMaterial=pathIds.Contains(slot.sprite.path+":"+slot.sprite.fileId);
                    for(int y=0;y<32;y++)for(int x=0;x<32;x++)
                    {
                        var old=original.GetPixel((int)rect.x+x/2,(int)rect.y+y/2);
                        bool green=old.g>old.r*1.15f&&old.g>old.b*1.1f;
                        if(pathMaterial)pixels[y*32+x]=green?groundPixels[y*32+x]:pathPixels[y*32+x];
                        else if(grassSurface&&green)pixels[y*32+x]=groundPixels[y*32+x];
                        pixels[y*32+x].a=old.a;
                    }
                    UnityEngine.Object.DestroyImmediate(original);
                    dest.SetPixels((int)rect.x*2,(int)rect.y*2,32,32,pixels);
                }
                UnityEngine.Object.DestroyImmediate(atlas);
            }
            UnityEngine.Object.DestroyImmediate(generated);
        }
        // Pond auxiliary pieces retain their exact silhouettes and sprite identities.
        // Reuse the detailed water/grass materials within the original terrain masks.
        if(includePond)
        {
            var pondSprites=inventory.tiles.Where(t=>t.path==pondPath).SelectMany(t=>t.sprites).Where(s=>s.path.EndsWith("Pallete1.png"))
                .Concat(inventory.textures.Where(t=>t.path.EndsWith("PondExtras.png")).SelectMany(t=>t.sprites)).GroupBy(s=>s.path+":"+s.fileId).Select(g=>g.First());
            foreach(var sprite in pondSprites)
            {
                var original=Read(Path.Combine(inventory.backup,sprite.path));var rect=sprite.rect;
                var colors=staged[sprite.path].GetPixels((int)rect.x*2,(int)rect.y*2,32,32);
                for(int y=0;y<32;y++)for(int x=0;x<32;x++)
                {
                    var old=original.GetPixel((int)rect.x+x/2,(int)rect.y+y/2);
                    if(old.b>old.r*1.2f)colors[y*32+x]=pondWater[y*32+x];
                    else if(old.g>old.r*1.15f&&old.g>old.b*1.1f)colors[y*32+x]=groundPixels[y*32+x];
                    else if(sprite.path.EndsWith("PondExtras.png"))
                    { // Thin earth rim uses the existing native cliff palette.
                        colors[y*32+x]=new Color(.34f,.22f,.18f,1f);
                    }
                    colors[y*32+x].a=old.a;
                }
                staged[sprite.path].SetPixels((int)rect.x*2,(int)rect.y*2,32,32,colors);UnityEngine.Object.DestroyImmediate(original);
            }
        }
        // Approved full tree is already 64x96 at native 32px density. Split it without resampling.
        var tree=Read("Assets/Visual32/Art/Tree.png");
        if(tree.width!=64||tree.height!=96)throw new InvalidOperationException("Referencia de árbol cambió de tamaño.");
        foreach(var texture in inventory.textures)
        foreach(var sprite in texture.sprites)
        {
            if(!staged.ContainsKey(sprite.path))continue;
            int row=-1,col=-1;
            if(sprite.path.EndsWith("Pallete1.png"))
            {
                if(int.TryParse(sprite.name.Substring(sprite.name.LastIndexOf('_')+1),out int index)&&new[]{470,471,478,479,486,487}.Contains(index))
                {row=(index-470)/8;col=index%8-6;}
            }
            else if(sprite.path.EndsWith("treeForeground.png")) {int n=int.Parse(sprite.name.Substring(sprite.name.LastIndexOf('_')+1));row=n/2;col=n%2;}
            if(row>=0&&col>=0)staged[sprite.path].SetPixels((int)sprite.rect.x*2,(int)sprite.rect.y*2,32,32,tree.GetPixels(col*32,(2-row)*32,32,32));
        }
        UnityEngine.Object.DestroyImmediate(tree);
        // Flat ground must not inherit a neighbouring cliff from a contact-sheet redraw.
        // Reuse the approved native 32px grass swatch for all interchangeable base ground.
        var terrain=Read("Assets/Visual32/Art/Terrain.png");
        var grass=terrain.GetPixels(0,terrain.height-32,32,32);
        foreach(var sprite in allowed)
            if(sprite.name=="Pallete1_1"||sprite.name=="safari zzone part 1_178")
                staged[sprite.path].SetPixels((int)sprite.rect.x*2,(int)sprite.rect.y*2,32,32,grass);
        UnityEngine.Object.DestroyImmediate(terrain);
        // A connected three-cell redraw avoids contact-sheet contamination and removes
        // the legacy navy water baked into the bridge art, revealing the existing river.
        var bridgeSource=Read(Folder+"/generated-bridge.png");
        var bridge=Scale(bridgeSource,32,96);
        foreach(var sprite in allowed.Where(s=>s.path.EndsWith("Hanging bridge.png")))
            staged[sprite.path].SetPixels((int)sprite.rect.x*2,(int)sprite.rect.y*2,32,32,bridge.GetPixels(0,(int)sprite.rect.y*2,32,32));
        UnityEngine.Object.DestroyImmediate(bridge);UnityEngine.Object.DestroyImmediate(bridgeSource);
        if(staged.TryGetValue("Assets/Sprites/AniamtedTiles/Pallete1.png",out var paletteImage))NeoPalettePondRepair.PaletteMaterials(paletteImage,inventory);
        foreach(var pair in staged){pair.Value.Apply();Write(pair.Value,Folder+"/staged/"+pair.Key);}
        return staged.Count+" texturas listas para importar conservando identificadores.";
    }
}
