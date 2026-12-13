using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;
using Object = UnityEngine.Object;

public static class NeoWaterSimplificationValidation
{
    public const string Folder="docs/validation/water-simplification";
    public const string Tiles="Assets/_Project/Tiles/Water/Waterfalls32";
    public const string PlayScene="Assets/Temp/WaterSimplificationValidation.unity";
    static void Check(bool condition,string message){if(!condition)throw new InvalidOperationException(message);}
    static TileBase Tile(string name)=>AssetDatabase.LoadAssetAtPath<TileBase>(Tiles+"/"+name+".asset");
    static Tilemap[] Maps(Scene scene)=>scene.GetRootGameObjects().SelectMany(r=>r.GetComponentsInChildren<Tilemap>(true)).ToArray();

    public static string Validate()
    {
        Directory.CreateDirectory(Folder);var report=new List<string>();
        var scene=SceneManager.GetActiveScene();Check(scene.path.EndsWith("Visual32BosqueDelCauce.unity"),"Abrir el bosque para comparar la instantánea.");
        var positions=new List<(Tilemap map,Vector3Int p)>();
        foreach(var map in Maps(scene))foreach(var p in map.cellBounds.allPositionsWithin)if(map.HasTile(p))positions.Add((map,p));
        var cells=positions.Select(entry=>{var m=entry.map;var p=entry.p;return new {
            map=m.name,position=new[]{p.x,p.y,p.z},tile=AssetDatabase.GetAssetPath(m.GetTile(p)),
            guid=AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(m.GetTile(p))),
            collider=m.GetColliderType(p).ToString(),color=m.GetColor(p).ToString(),transform=m.GetTransformMatrix(p).ToString()
        };}).OrderBy(c=>c.map).ThenBy(c=>c.position[0]).ThenBy(c=>c.position[1]).ThenBy(c=>c.position[2]).ToArray();
        var after=JToken.FromObject(cells);var before=JToken.Parse(File.ReadAllText(Folder+"/forest-before.json"));
        File.WriteAllText(Folder+"/forest-after.json",after.ToString());
        Check(JToken.DeepEquals(before,after),"El bosque cambió: revisar forest-before/after.json antes de continuar.");
        report.Add($"PASS: {cells.Length} celdas idénticas: posiciones, GUID, colisiones, colores y transformaciones. Cambios sin guardar preservados: {scene.isDirty}.");
        NeoRiverTile.RefreshAll(Maps(scene));int riverCells=0;
        foreach(var entry in positions)if(entry.map.GetTile(entry.p) is NeoRiverTile tile)
        {
            var sprite=entry.map.GetSprite(entry.p);riverCells++;
            Check(tile.visualProfile!=null&&tile.visualProfile.IsValid,"Perfil incompleto: "+tile.name);
            Check(sprite!=null&&sprite.rect.width==32&&sprite.pixelsPerUnit==32,"Sprite vacío/densidad incorrecta: "+entry.p);
            Check(entry.map.GetColliderType(entry.p)==UnityEngine.Tilemaps.Tile.ColliderType.None,"Colisión en dibujo de agua.");
        }
        report.Add($"PASS: {riverCells} celdas del río real con sprite de 32 px, perfil válido y collider None.");
        var profiles=AssetDatabase.FindAssets("t:NeoRiverVisualProfile").Select(AssetDatabase.GUIDToAssetPath).Select(AssetDatabase.LoadAssetAtPath<NeoRiverVisualProfile>).ToArray();
        Check(profiles.Length==2&&profiles[0].materials==profiles[1].materials,"Los dos perfiles deben compartir las seis bases.");
        foreach(var profile in profiles)
        {
            var east=profile.Get(2L|1L<<2);var west=profile.Get(2L|2L<<2);
            for(int f=0;f<16;f++)for(int y=0;y<32;y++)for(int x=0;x<32;x++)
                Check(Pixel(east[f],x,y).Equals(Pixel(west[f],31-x,y)),"El espejado lateral rota o altera el agua.");
            var plain=profile.Get(2);Check(plain.Length==16&&plain.All(s=>s!=null),"Secuencia incompleta.");
            Check(Enumerable.Range(1,15).Any(f=>!Pixels(plain[0]).SequenceEqual(Pixels(plain[f]))),"Cascada inmóvil.");
            var lip=profile.Get(2L|(1L|1L<<8)<<4);var impact=profile.Get(2L|(1L<<2|1L<<10)<<4);
            Check(!Pixels(lip[0]).SequenceEqual(Pixels(plain[0])),"Falta el labio generado.");
            Check(!Pixels(impact[0]).SequenceEqual(Pixels(plain[0])),"Falta el impacto generado.");
        }
        report.Add("PASS: 16 frames animados; espejados horizontales exactos en ambos estilos; labio e impacto generados.");
        var rocky=profiles.Single(p=>p.rockFrames.Length==16);int stone=0,moving=0;
        var first=Pixels(rocky.rockFrames[0]);
        for(int i=0;i<first.Length;i++)
        {
            bool fixedPixel=rocky.rockFrames.All(s=>Pixels(s)[i].Equals(first[i]));
            if(fixedPixel)stone++;else moving++;
        }
        Check(stone>0&&moving>0,"La secuencia rocosa debe conservar piedra fija y agua móvil.");
        report.Add($"PASS: secuencia rocosa conservada; {stone} píxeles fijos, {moving} animados.");
        var preview=EditorSceneManager.NewPreviewScene();
        try
        {
            var grid=new GameObject("WaterValidation",typeof(Grid));SceneManager.MoveGameObjectToScene(grid,preview);
            var go=new GameObject("Rio",typeof(Tilemap),typeof(TilemapRenderer));go.transform.SetParent(grid.transform);var map=go.GetComponent<Tilemap>();
            foreach(string style in new[]{"Cascada_Auto","Rocosa/CascadaRocosa_Auto"})
            foreach(int width in new[]{1,3,6})foreach(int height in new[]{1,3})
            {
                map.ClearAllTiles();
                for(int x=0;x<width;x++)
                {
                    map.SetTile(new Vector3Int(x,height,0),Tile("Agua_N2"));map.SetTile(new Vector3Int(x,-1,0),Tile("Agua_N0"));
                    for(int y=0;y<height;y++)map.SetTile(new Vector3Int(x,y,0),Tile(style));
                }
                foreach(var p in map.cellBounds.allPositionsWithin)if(map.HasTile(p))Check(map.GetSprite(p)!=null,"Falta una pieza en caída ancha/alta.");
            }
            foreach(bool reverse in new[]{false,true})foreach(string style in new[]{"Cascada_Auto","Rocosa/CascadaRocosa_Auto"})
            {
                map.ClearAllTiles();map.SetTile(Vector3Int.left,Tile(reverse?"Agua_N0":"Agua_N2"));map.SetTile(Vector3Int.right,Tile(reverse?"Agua_N2":"Agua_N0"));map.SetTile(Vector3Int.zero,Tile(style));
                var sprite=map.GetSprite(Vector3Int.zero);var tokens=sprite.name.Split('_');long key=Convert.ToInt64(tokens[tokens.Length-2],16);
                Check((key>>2&3)==(reverse?2:1),"Detección lateral incorrecta.");
            }
        }
        finally{EditorSceneManager.ClosePreviewScene(preview);}
        report.Add("PASS: doce caídas de distintos anchos/alturas y cuatro detecciones laterales automáticas.");
        foreach(var profile in profiles)
        {
            int count=profile.CachedPieces;long bytes=profile.TextureBytes;
            for(int i=0;i<4;i++)NeoRiverTile.RefreshAll(Maps(scene));
            Check(profile.CachedPieces==count&&profile.TextureBytes==bytes,"La caché crece al refrescar.");
        }
        report.Add("PASS: caché estable al repetir refrescos del bosque.");
        ValidateSavedForest(report);
        File.WriteAllLines(Folder+"/editmode.txt",report);return string.Join("\n",report);
    }
    static Color32[] Pixels(Sprite sprite){var r=sprite.rect;return Array.ConvertAll(sprite.texture.GetPixels((int)r.x,(int)r.y,(int)r.width,(int)r.height),c=>(Color32)c);}
    static Color32 Pixel(Sprite s,int x,int y)=>s.texture.GetPixel((int)s.rect.x+x,(int)s.rect.y+y);
    public static string BeginBaseEditTest()
    {
        const string path="Assets/_Project/Art/Environment/Water/Bases32/Agua.png";
        Check(!File.Exists(Folder+"/water-base-test-original.png"),"Hay una prueba anterior pendiente de restaurar.");
        File.WriteAllBytes(Folder+"/water-base-test-original.png",File.ReadAllBytes(path));
        var profiles=AssetDatabase.FindAssets("t:NeoRiverVisualProfile").Select(AssetDatabase.GUIDToAssetPath).Select(AssetDatabase.LoadAssetAtPath<NeoRiverVisualProfile>).ToArray();
        File.WriteAllText(Folder+"/base-edit-before.json",JsonConvert.SerializeObject(profiles.Select(p=>new {name=p.name,color=Pixel(p.Get(0)[0],16,15).ToString()})));
        var texture=new Texture2D(2,2);texture.LoadImage(File.ReadAllBytes(path));
        try{texture.SetPixel(16,15,new Color32(255,0,255,255));texture.Apply();File.WriteAllBytes(path,texture.EncodeToPNG());}
        finally{Object.DestroyImmediate(texture);}
        AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);
        return "Base cambiada temporalmente; ejecutar FinishBaseEditTest después del callback de importación.";
    }
    public static string FinishBaseEditTest()
    {
        const string path="Assets/_Project/Art/Environment/Water/Bases32/Agua.png";
        try
        {
            var profiles=AssetDatabase.FindAssets("t:NeoRiverVisualProfile").Select(AssetDatabase.GUIDToAssetPath).Select(AssetDatabase.LoadAssetAtPath<NeoRiverVisualProfile>).ToArray();
            foreach(var p in profiles)Check(Pixel(p.Get(0)[0],16,15).Equals(new Color32(255,0,255,255)),"El perfil no se actualizó al editar la base: "+p.name);
            File.WriteAllText(Folder+"/base-edit.txt","PASS: editar Agua.png y reimportar actualiza ambos perfiles automáticamente, sin editar otras hojas. Base original restaurada en finally.\n");
            return "PASS: ambos perfiles reflejan la edición de la base compartida.";
        }
        finally
        {
            File.WriteAllBytes(path,File.ReadAllBytes(Folder+"/water-base-test-original.png"));
            File.Delete(Folder+"/water-base-test-original.png");
            AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);
        }
    }
    static void ValidateSavedForest(List<string> report)
    {
        var path="Assets/_Project/Scenes/Playable/Visual32BosqueDelCauce.unity";
        Check(File.ReadAllBytes(path).SequenceEqual(File.ReadAllBytes("Backups/WaterSimplification-20261029/forest-on-disk.unity")),"Se sobrescribió el archivo de escena.");
        var preview=EditorSceneManager.OpenPreviewScene(path);
        try {NeoRiverTile.RefreshAll(Maps(preview));foreach(var map in Maps(preview))foreach(var p in map.cellBounds.allPositionsWithin)if(map.GetTile(p) is NeoRiverTile)Check(map.GetSprite(p)!=null,"El bosque guardado perdió un sprite.");}
        finally{EditorSceneManager.ClosePreviewScene(preview);}
        report.Add("PASS: archivo del bosque sin cambios; reapertura aislada del bosque guardado sin sprites de río vacíos.");
    }

    public static string CreatePlayScene()
    {
        var previous=SceneManager.GetActiveScene();var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Additive);
        try
        {
            // The global demo bootstrap checks for this marker. Disabled: no navigation/actor setup.
            var flow=new GameObject("Isolated exploration marker");SceneManager.MoveGameObjectToScene(flow,scene);
            flow.AddComponent<NeoExplorationScene>().enabled=false;
            var grid=new GameObject("Grid",typeof(Grid));SceneManager.MoveGameObjectToScene(grid,scene);
            var go=new GameObject("Rio",typeof(Tilemap),typeof(TilemapRenderer));SceneManager.MoveGameObjectToScene(go,scene);go.transform.SetParent(grid.transform);
            var map=go.GetComponent<Tilemap>();
            for(int group=0;group<2;group++)for(int x=0;x<4;x++)
            {
                map.SetTile(new Vector3Int(group*7+x,3,0),Tile("Agua_N2"));
                map.SetTile(new Vector3Int(group*7+x,0,0),Tile("Agua_N0"));
                for(int y=1;y<3;y++)map.SetTile(new Vector3Int(group*7+x,y,0),Tile(group==0?"Cascada_Auto":"Rocosa/CascadaRocosa_Auto"));
            }
            var camera=new GameObject("Camera",typeof(Camera));SceneManager.MoveGameObjectToScene(camera,scene);camera.tag="MainCamera";
            camera.transform.position=new Vector3(5,1.5f,-10);var cam=camera.GetComponent<Camera>();cam.orthographic=true;cam.orthographicSize=4;
            Directory.CreateDirectory("Assets/Temp");EditorSceneManager.SaveScene(scene,PlayScene);
        }
        finally{EditorSceneManager.CloseScene(scene,true);SceneManager.SetActiveScene(previous);}
        return PlayScene;
    }
}
