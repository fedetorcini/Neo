using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Tilemaps;

/// <summary>Checks that a sprite upgrade does not change the existing neighbor decisions.</summary>
public static class NeoTerrainRule32Validation
{
    static readonly string[] Paths={"Assets/Sprites/AniamtedTiles/PathTile.asset","Assets/Sprites/AniamtedTiles/Mountain.asset","Assets/Sprites/AniamtedTiles/EscaleraMontana.asset"};
    [Serializable] public class State { public string tile,sprite,matrix;public int mask,collider,pixels;public float ppu; }
    [Serializable] public class Report { public string layout; public List<State> states=new List<State>();public bool layoutPreserved,decisionsPreserved,all32; }
    static Report Capture()
    {
        var result=new Report {layout=NeoEnvironment32Audit.Layout()};
        var preview=EditorSceneManager.NewPreviewScene();
        var grid=new GameObject("Rule sprite validation",typeof(Grid));grid.hideFlags=HideFlags.HideAndDontSave;
        UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(grid,preview);
        var obj=new GameObject("Cases",typeof(Tilemap));obj.hideFlags=HideFlags.HideAndDontSave;obj.transform.SetParent(grid.transform,false);
        var map=obj.GetComponent<Tilemap>();
        var positions=new[]{new Vector3Int(-1,1),new Vector3Int(0,1),new Vector3Int(1,1),new Vector3Int(-1,0),new Vector3Int(1,0),new Vector3Int(-1,-1),new Vector3Int(0,-1),new Vector3Int(1,-1)};
        try
        {
            foreach(var path in Paths)
            {
                var tile=NeoOrganizedAssets.LoadAssetAtPath<RuleTile>(path);
                if(tile==null)throw new InvalidOperationException("RuleTile ausente: "+path);
                foreach(var sprite in tile.m_TilingRules.SelectMany(r=>r.m_Sprites).Concat(new[]{tile.m_DefaultSprite}))
                    if(sprite==null)throw new InvalidOperationException("Sprite vacío en "+path);
                for(int mask=0;mask<256;mask++)
                {
                    map.ClearAllTiles();map.SetTile(Vector3Int.zero,tile);
                    for(int bit=0;bit<8;bit++)if((mask&(1<<bit))!=0)map.SetTile(positions[bit],tile);
                    map.RefreshAllTiles();var sprite=map.GetSprite(Vector3Int.zero);
                    if(sprite==null)throw new InvalidOperationException(path+": caso sin sprite "+mask);
                    NeoOrganizedAssets.TryGetGUIDAndLocalFileIdentifier(sprite,out string guid,out long id);
                    result.states.Add(new State {tile=path,mask=mask,sprite=guid+":"+id,matrix=map.GetTransformMatrix(Vector3Int.zero).ToString("R"),collider=(int)map.GetColliderType(Vector3Int.zero),pixels=(int)sprite.rect.width,ppu=sprite.pixelsPerUnit});
                }
            }
        }
        finally{EditorSceneManager.ClosePreviewScene(preview);}
        return result;
    }
    public static string Before()
    {
        var path="docs/validation/ruletile32-before.json";
        if(NeoOrganizedFiles.Exists(path))throw new InvalidOperationException("Ya existe referencia; no sobrescribir.");
        var r=Capture();NeoOrganizedFiles.WriteAllText(path,JsonUtility.ToJson(r,true));return r.states.Count+" combinaciones registradas";
    }
    public static string After()
    {
        var before=JsonUtility.FromJson<Report>(NeoOrganizedFiles.ReadAllText("docs/validation/ruletile32-before.json"));var after=Capture();
        after.layoutPreserved=before.layout==after.layout;
        after.decisionsPreserved=before.states.Count==after.states.Count&&before.states.Zip(after.states,(a,b)=>a.tile==b.tile&&a.mask==b.mask&&a.sprite==b.sprite&&a.matrix==b.matrix&&a.collider==b.collider).All(v=>v);
        after.all32=after.states.All(s=>s.pixels==32&&Mathf.Approximately(s.ppu,32));
        NeoOrganizedFiles.WriteAllText("docs/validation/ruletile32-after.json",JsonUtility.ToJson(after,true));
        if(!after.layoutPreserved||!after.decisionsPreserved||!after.all32)throw new InvalidOperationException("Falló validación de RuleTiles; revisar informe.");
        return after.states.Count+" combinaciones: sprites de 32 px, mismas decisiones, transformaciones y colisiones; mapa conservado.";
    }
}
