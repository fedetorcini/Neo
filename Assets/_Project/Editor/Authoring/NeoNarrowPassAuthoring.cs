using System;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Tilemaps;

public static class NeoNarrowPassAuthoring
{
    [MenuItem("Neo/Historia/Adaptar rescate al estrecho")]
    public static void Install()
    {
        if (Application.isPlaying) throw new InvalidOperationException("Salir de Play.");
        var d = UnityEngine.Object.FindAnyObjectByType<NeoForestStoryDirector>();
        if (d == null || d.encounter == null) throw new InvalidOperationException("No está instalado el prototipo del bosque.");
        var e = d.encounter;
        if (e.boulders.Length > 0) throw new InvalidOperationException("El estrecho ya está configurado; editar sus destinos en el Inspector.");
        var board = d.human.GetComponent<NeoGridMotor>().board;
        var maps = UnityEngine.Object.FindObjectsByType<Tilemap>(FindObjectsSortMode.None);
        var floor = board.floor;
        var grass = AssetDatabase.LoadAssetAtPath<TileBase>("Assets/_Project/Tiles/Library/Pallete1_1.asset");
        if (grass == null) grass = floor.GetTile(new Vector3Int(38,0,0));
        Undo.IncrementCurrentGroup(); Undo.SetCurrentGroupName("Rescate en el estrecho");
        var retiredTreeCells = new System.Collections.Generic.HashSet<Vector3Int>();
        // Remove the author's earlier painted fallen trees and their matching collision cells.
        foreach (var map in maps)
        {
            var remove = new System.Collections.Generic.List<Vector3Int>();
            foreach (var cell in map.cellBounds.allPositionsWithin)
            {
                var tile = map.GetTile(cell);
                if (tile != null && AssetDatabase.GetAssetPath(tile).Contains("/Fallen Tree_")) remove.Add(cell);
            }
            if (remove.Count == 0) continue;
            Undo.RecordObject(map,"Retirar árboles caídos anteriores"); Undo.RecordObject(board.walls,"Retirar bloqueo anterior");
            foreach (var cell in remove) { retiredTreeCells.Add(cell); map.SetTile(cell,null); }
        }

        Transform Group(string name, Transform parent)
        {
            var go = new GameObject(name); Undo.RegisterCreatedObjectUndo(go,name); go.transform.SetParent(parent,false); return go.transform;
        }
        Transform Point(string name, int x, int y)
        {
            var t=Group(name,e.transform); t.position=NeoGridBoard.Center(new Vector2Int(x,y)); return t;
        }
        void Place(Transform t,int x,int y) { Undo.RecordObject(t,"Ubicar "+t.name); t.position=NeoGridBoard.Center(new Vector2Int(x,y)); }
        var secondTree = e.transform.GetComponentsInChildren<Transform>(true).FirstOrDefault(t=>t.name=="Árbol temporal — caída (1)");
        if (secondTree==null) { secondTree=UnityEngine.Object.Instantiate(e.fallingTree,e.transform); secondTree.name="Árbol temporal — caída (1)"; Undo.RegisterCreatedObjectUndo(secondTree.gameObject,"Segundo árbol"); }
        e.additionalFallingTrees = new[]{secondTree};
        Place(e.fallingTree,36,0); Place(secondTree,42,0);
        // The two existing tree footprints remain as visible stumps after the fall.
        var stumps=Group("Tocones tras la caída",e.transform); e.stumps=stumps.gameObject;
        foreach(int anchor in new[]{36,42})
        {
            for(int dx=0;dx<2;dx++)
            {
                var old=floor.GetTile(new Vector3Int(anchor+dx,0,0)) as Tile;
                if(old!=null)
                {
                    var t=Group("Tocón "+(anchor+dx),stumps);t.position=NeoGridBoard.Center(new Vector2Int(anchor+dx,0));
                    var r=t.gameObject.AddComponent<SpriteRenderer>();r.sprite=old.sprite;r.sortingLayerName="Terrain";t.gameObject.AddComponent<RenderYSort>();
                }
            }
            foreach(var map in maps)
            {
                Undo.RecordObject(map,"Sustituir árbol estático por árbol de la secuencia");
                for(int x=anchor;x<anchor+2;x++)for(int y=0;y<=3;y++)
                {
                    var cell=new Vector3Int(x,y,0);var tile=map.GetTile(cell);if(tile==null)continue;
                    bool canopyCover = map.name.StartsWith("Foreground") && tile.name=="TallGrass";
                    if(!canopyCover && tile.name.IndexOf("tree",StringComparison.OrdinalIgnoreCase)<0 && tile.name!="Pallete1_486" && tile.name!="Pallete1_487")continue;
                    if(map==board.walls)continue;
                    map.SetTile(cell,map==floor?grass:null);
                }
            }
        }
        stumps.gameObject.SetActive(false);
        // Retire the relocated test logs; practice remains beside the elder.
        foreach(var old in e.GetComponentsInChildren<NeoRescueLog>(true)) Undo.DestroyObjectImmediate(old.gameObject);
        e.log=null;
        var barrierRoot=Point("Árboles caídos — barrera norte",36,2);
        var barrier=barrierRoot.gameObject.AddComponent<NeoEncounterBarrier>();
        barrier.board=board;barrier.initialCell=new Vector2Int(36,2);barrier.solutionCell=barrier.initialCell;barrier.footprint=new Vector2Int(8,1);
        for(int tree=0;tree<2;tree++)for(int i=0;i<8;i++)
        {
            var tile=AssetDatabase.LoadAssetAtPath<Tile>("Assets/_Project/Tiles/Vegetation/Fallen Tree_"+i+".asset");
            var t=Group("Árbol caído "+tree+" pieza "+i,barrierRoot);
            t.localPosition=new Vector3(tree*4+(tree==0?i%4:3-i%4),1-i/4,0);
            var r=t.gameObject.AddComponent<SpriteRenderer>();r.sprite=tile.sprite;r.flipX=tree==1;r.sortingLayerName="Terrain";
            t.gameObject.AddComponent<RenderYSort>().feet=barrierRoot;
        }
        e.treeBarrier=barrier;barrierRoot.gameObject.SetActive(false);
        var rockPrefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/ForestChapter/ForestChapter/RescueRock.prefab");
        var rockSource=rockPrefab.GetComponentInChildren<SpriteRenderer>();
        e.boulders=new NeoRescueBoulder[2];e.rockOrigins=new Transform[2];e.fallingRockVisuals=new Transform[2];
        for(int i=0;i<2;i++)
        {
            int x=39+i;
            var t=Point("Piedra del desprendimiento "+(i+1)+" — empujar al norte",x,-2);
            t.gameObject.layer=LayerMask.NameToLayer("Movable");
            var rock=t.gameObject.AddComponent<NeoRescueBoulder>();rock.board=board;rock.encounter=e;
            rock.initialCell=new Vector2Int(x,-2);rock.solutionCell=new Vector2Int(x,1);
            var visual=Group("Render",t);var sr=visual.gameObject.AddComponent<SpriteRenderer>();sr.sprite=rockSource.sprite;sr.sharedMaterial=rockSource.sharedMaterial;sr.sortingLayerName="Terrain";
            visual.gameObject.AddComponent<RenderYSort>().feet=t;
            var col=t.gameObject.AddComponent<BoxCollider2D>();col.isTrigger=true;col.size=new Vector2(.85f,.85f);
            e.boulders[i]=rock;t.gameObject.SetActive(false);
            e.rockOrigins[i]=Point("Origen de piedra "+(i+1)+" — ladera",42+i,0);
            var debris=Group("Piedra "+(i+1)+" — visual durante caída",e.transform);debris.position=e.rockOrigins[i].position;
            var vr=debris.gameObject.AddComponent<SpriteRenderer>();vr.sprite=rockSource.sprite;vr.sharedMaterial=rockSource.sharedMaterial;vr.sortingLayerName="Foreground";vr.sortingOrder=100;
            e.fallingRockVisuals[i]=debris;debris.gameObject.SetActive(false);
        }
        Place(e.draconiaStart,39,-9);Place(e.draconiaEnd,38,1);
        Place(e.creatureStart,40,-10);Place(e.creatureEnd,41,1);
        Place(e.pursuerStart,39,-11);Place(e.pursuerEnd,39,-5);
        Place(e.cameraPoint,39,-1);
        e.draconiaRoute=new[]{Point("Draconia — cruza el estrecho",39,1)};
        e.creatureRoute=new[]{Point("Criatura rival — cruza el estrecho",40,1)};
        e.pursuerRoute=Array.Empty<Transform>();
        e.draconia.transform.position=e.draconiaStart.position;e.rivalCreature.transform.position=e.creatureStart.position;e.pursuer.transform.position=e.pursuerStart.position;
        e.draconia.speed=8;e.rivalCreature.speed=8;e.pursuer.speed=8;
        e.shakeDuration=.9f;e.fallDuration=.8f;
        e.trappedLines=new[]{"¡Esa criatura ha golpeado el suelo! ¡La ladera se viene abajo!","Los árboles cerraron el camino y esas piedras bloquean el estrecho. Mi criatura no puede moverlas... ¿Puedes ayudarnos?"};
        e.rescuedLines=new[]{"¡El paso está libre! Ya podemos salir. Gracias por ayudarnos.","Soy Draconia. También voy hacia la academia. Parece que volveremos a encontrarnos."};
        var trigger=UnityEngine.Object.FindObjectsByType<NeoStoryTrigger>(FindObjectsSortMode.None).First(t=>t.storyEvent==NeoStoryTrigger.StoryEvent.Encounter);
        Place(trigger.transform,38,-13);trigger.size=new Vector2Int(4,2);
        d.loan.creature.GetComponent<NeoCreatureAbilities>().canPushBoulders=true;
        d.loan.loanLines=new[]{"¿Cruzas el bosque sin una criatura? Te prestaré a mi compañera para que llegues a salvo.","Puede desplazar troncos y piedras. Pulsa ESPACIO para controlarla y E junto a un obstáculo para empujarlo. Tu cuerpo esperará donde lo dejes."};
        Undo.RecordObject(board,"Actualizar obstáculos de la secuencia");
        board.sceneRocks=UnityEngine.Object.FindObjectsByType<NeoPushRock>(FindObjectsInactive.Include,FindObjectsSortMode.None);
        foreach(var cell in retiredTreeCells) board.walls.SetTile(cell,null);
        foreach(var rock in e.boulders)
        {
            for(int y=-2;y<=1;y++)if(board.StaticBlocked(new Vector2Int(rock.initialCell.x,y)))throw new InvalidOperationException("Paso bloqueado para piedra: "+rock.initialCell.x+","+y);
        }
        PrefabUtility.SaveAsPrefabAsset(e.boulders[0].gameObject,"Assets/_Project/Prefabs/Story/PiedraDesprendimiento.prefab");
        PrefabUtility.SaveAsPrefabAsset(d.loan.creature.gameObject,"Assets/_Project/Prefabs/Story/CriaturaPrestada.prefab");
        EditorUtility.SetDirty(e);EditorUtility.SetDirty(board);EditorUtility.SetDirty(d.loan);EditorUtility.SetDirty(trigger);
        EditorSceneManager.MarkSceneDirty(d.gameObject.scene);
        Selection.activeGameObject=e.gameObject;
        Debug.Log("Rescate del estrecho configurado: árboles al norte, piedras (39,-2)/(40,-2), aparcamiento (39,1)/(40,1).");
    }
}
