using System;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Tilemaps;

/// <summary>One-time provisional setup. Never repaints the existing forest.</summary>
public static class NeoForestStoryAuthoring
{
    const string Prefabs = "Assets/_Project/Prefabs/Story/";
    [MenuItem("Neo/Historia/Instalar prototipo del bosque")]
    public static void Install()
    {
        if (Application.isPlaying) throw new InvalidOperationException("Instalar fuera de Play.");
        if (UnityEngine.Object.FindAnyObjectByType<NeoForestStoryDirector>() != null)
            throw new InvalidOperationException("La historia ya está instalada. Edita sus referencias en el Inspector.");
        var scene = EditorSceneManager.GetActiveScene();
        if (!scene.path.EndsWith("Visual32BosqueDelCauce.unity")) throw new InvalidOperationException("Abre el mapa del bosque.");
        var board = UnityEngine.Object.FindAnyObjectByType<NeoGridBoard>();
        var controller = UnityEngine.Object.FindAnyObjectByType<Controller>();
        var human = UnityEngine.Object.FindAnyObjectByType<PlayerAI>();
        var elder = UnityEngine.Object.FindAnyObjectByType<NeoMedallionElder>();
        var motors = UnityEngine.Object.FindObjectsByType<NeoGridMotor>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        var draconia = motors.First(m => m.name == "Drakonia");
        var granugo = motors.First(m => m.name.StartsWith("Machoke"));
        var junquin = motors.First(m => m.name.StartsWith("Psyduck"));
        var overlay = UnityEngine.Object.FindObjectsByType<Tilemap>(FindObjectsSortMode.None).First(t => t.name == "Terrain LV1");
        var perimeter = Enumerable.Range(66, 6).Select(x => new Vector3Int(x, -16, 0))
            .Concat(Enumerable.Range(-15, 3).SelectMany(y => new[] { new Vector3Int(66, y, 0), new Vector3Int(71, y, 0) })).ToArray();
        foreach (var c in perimeter)
            if (board.StaticBlocked((Vector2Int)c) || overlay.HasTile(c)) throw new InvalidOperationException("Sitio ocupado: " + c);
        for (int x = 66; x <= 72; x++)
            for (int y = -15; y <= -11; y++)
                if (board.StaticBlocked(new Vector2Int(x,y))) throw new InvalidOperationException("El recinto requiere espacio libre: " + x + "," + y);

        Undo.IncrementCurrentGroup();
        Undo.SetCurrentGroupName("Prototipo de historia del bosque");
        Transform Group(string name, Transform parent)
        {
            var go = new GameObject(name);
            Undo.RegisterCreatedObjectUndo(go, "Crear " + name);
            go.transform.SetParent(parent, false);
            return go.transform;
        }
        Transform Point(string name, Transform parent, int x, int y)
        {
            var t = Group(name, parent); t.position = NeoGridBoard.Center(new Vector2Int(x,y)); return t;
        }
        var events = scene.GetRootGameObjects().First(g => g.name == "Eventos").transform;
        var people = scene.GetRootGameObjects().First(g => g.name == "Personajes").transform;
        var npc = people.Find("NPC");
        var storyRoot = Group("Historia del bosque", events);
        var director = Undo.AddComponent<NeoForestStoryDirector>(storyRoot.gameObject);
        director.controller = controller; director.human = human;
        director.intro = UnityEngine.Object.FindAnyObjectByType<NeoArrivalIntro>();
        var destinations = Group("Destinos editables", storyRoot);

        NeoGridMotor CloneActor(NeoGridMotor source, string name)
        {
            var go = UnityEngine.Object.Instantiate(source.gameObject, npc);
            go.name = name; Undo.RegisterCreatedObjectUndo(go, name);
            var wild = go.GetComponent<NeoWildPokemon>();
            if (wild != null) UnityEngine.Object.DestroyImmediate(wild);
            var motor = go.GetComponent<NeoGridMotor>(); motor.board = board; motor.footprint = Vector2Int.one;
            return motor;
        }
        var loanMotor = CloneActor(granugo, "Criatura prestada — empujar troncos");
        loanMotor.transform.position = NeoGridBoard.Center(new Vector2Int(65,-19));
        var movement = loanMotor.gameObject.AddComponent<PartnerMovement>(); movement.render = loanMotor.visual;
        var partner = loanMotor.gameObject.AddComponent<PartnerAI>(); partner.movementScript = movement;
        loanMotor.gameObject.AddComponent<BasicCombatScript>();
        loanMotor.gameObject.AddComponent<DemoPartnerCombat>().displayNameOverride = "Compañera";
        loanMotor.gameObject.AddComponent<NeoCreatureAbilities>().canPushLogs = true;
        loanMotor.gameObject.AddComponent<Interactable>();
        PrefabUtility.SaveAsPrefabAsset(loanMotor.gameObject, Prefabs + "CriaturaPrestada.prefab");
        loanMotor.gameObject.SetActive(false);
        var loan = Undo.AddComponent<NeoCreatureLoan>(elder.gameObject);
        loan.director = director; loan.creature = partner;
        loan.spawnPoint = Point("Prestamo — aparición", destinations,65,-19);
        director.loan = loan; elder.creatureLoan = loan;
        EditorUtility.SetDirty(elder);

        NeoRescueLog Log(string name, int x, int y, int width, bool practice)
        {
            var root = Point(name, storyRoot, x,y).gameObject;
            root.layer = LayerMask.NameToLayer("Movable");
            var log = root.AddComponent<NeoRescueLog>();
            log.board = board; log.director = director; log.initialCell = new Vector2Int(x,y);
            log.solutionCell = new Vector2Int(x+1,y); log.footprint = new Vector2Int(width,1); log.practiceOnly = practice;
            var collider = root.AddComponent<BoxCollider2D>(); collider.isTrigger = true;
            collider.size = new Vector2(width,.8f); collider.offset = new Vector2((width-1)*.5f,0);
            for (int i = 0; i < 8; i++)
            {
                var tile = AssetDatabase.LoadAssetAtPath<Tile>("Assets/_Project/Tiles/Vegetation/Fallen Tree_"+i+".asset");
                var piece = Group("Pieza " + i, root.transform);
                piece.localPosition = new Vector3(i % 4, 1 - i / 4, 0);
                piece.localScale = new Vector3(width/4f, width/4f,1);
                piece.localPosition *= width/4f;
                var renderer = piece.gameObject.AddComponent<SpriteRenderer>(); renderer.sprite = tile.sprite;
                renderer.sortingLayerName = "Terrain"; renderer.sortingOrder = 4800;
                piece.gameObject.AddComponent<RenderYSort>().feet = root.transform;
            }
            PrefabUtility.SaveAsPrefabAsset(root, Prefabs + (practice ? "TroncoPractica.prefab" : "TroncoRescate.prefab"));
            return log;
        }
        director.practice = Log("Tronco de práctica — empujar a la derecha", 62,-19,2,true);
        var encounterRoot = Group("Rescate de Draconia", storyRoot);
        var encounter = encounterRoot.gameObject.AddComponent<NeoDraconiaEncounter>();
        director.encounter = encounter; encounter.director = director;
        Undo.RecordObject(draconia.transform, "Ubicar rival");
        var draconiaWild = draconia.GetComponent<NeoWildPokemon>();
        Undo.RecordObject(draconiaWild, "Detener paseo de rival"); draconiaWild.enabled = false;
        draconia.name = "Draconia — rival"; draconia.footprint = Vector2Int.one;
        Undo.SetTransformParent(draconia.transform, npc, "Agrupar rival");
        encounter.draconia = draconia;
        encounter.rivalCreature = CloneActor(junquin, "Criatura de Draconia — no controlable");
        encounter.rivalCreature.visual.localScale = Vector3.one;
        encounter.rivalCreature.visual.localPosition = new Vector3(0,.25f,0);
        encounter.pursuer = CloneActor(granugo, "Perseguidora — secuencia provisional");
        encounter.draconiaStart = Point("Draconia — inicio", destinations,68,-10);
        encounter.draconiaEnd = Point("Draconia — atrapada", destinations,68,-14);
        encounter.creatureStart = Point("Criatura rival — inicio", destinations,69,-10);
        encounter.creatureEnd = Point("Criatura rival — atrapada", destinations,69,-14);
        encounter.pursuerStart = Point("Perseguidora — inicio", destinations,68,-9);
        encounter.pursuerEnd = Point("Perseguidora — impacto", destinations,68,-11);
        encounter.cameraPoint = Point("Encuadre del derrumbe", destinations,68,-13);
        encounter.log = Log("Tronco de rescate — empujar a la derecha",67,-12,4,false);
        encounter.log.transform.SetParent(encounterRoot, true);
        encounter.fallingTree = Point("Árbol temporal — caída", encounterRoot,67,-12);
        for (int i = 0; i < 6; i++)
        {
            var tile = AssetDatabase.LoadAssetAtPath<Tile>("Assets/_Project/Tiles/Vegetation/Visual32/Tree_"+i+".asset");
            var piece = Group("Árbol " + i, encounter.fallingTree);
            piece.localPosition = new Vector3(i%2,2-i/2,0);
            var sr = piece.gameObject.AddComponent<SpriteRenderer>(); sr.sprite = tile.sprite; sr.sortingLayerName="Foreground";
        }
        draconia.transform.position = encounter.draconiaStart.position;
        encounter.rivalCreature.transform.position = encounter.creatureStart.position;
        encounter.pursuer.transform.position = encounter.pursuerStart.position;
        encounter.log.gameObject.SetActive(false);

        NeoStoryTrigger Trigger(string name, int x, int y, int width, NeoStoryTrigger.StoryEvent kind)
        {
            var t = Point(name,storyRoot,x,y).gameObject.AddComponent<NeoStoryTrigger>();
            t.director=director; t.size=new Vector2Int(width,2); t.storyEvent=kind;
            t.identifier=kind == NeoStoryTrigger.StoryEvent.Exit ? "forest_exit" : "draconia_chase";
            t.once=kind != NeoStoryTrigger.StoryEvent.Exit;
            PrefabUtility.SaveAsPrefabAsset(t.gameObject,Prefabs + (kind == NeoStoryTrigger.StoryEvent.Exit ? "SalidaBosque.prefab" : "DisparadorPersecucion.prefab"));
            return t;
        }
        Trigger("Zona — persecución",64,-18,8,NeoStoryTrigger.StoryEvent.Encounter);
        Trigger("Zona — salida hacia academia",38,20,5,NeoStoryTrigger.StoryEvent.Exit);

        // Only new, empty cells receive this small provisional enclosure.
        var rockPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/ForestChapter/ForestChapter/RescueRock.prefab");
        var rockTile = ScriptableObject.CreateInstance<Tile>(); rockTile.sprite=rockPrefab.GetComponentInChildren<SpriteRenderer>().sprite;
        rockTile.colliderType=Tile.ColliderType.None;
        AssetDatabase.CreateAsset(rockTile,"Assets/_Project/Tiles/Rocks/StoryBoundaryRock.asset");
        TileBase collisionTile = board.walls.GetTilesBlock(board.walls.cellBounds).First(t=>t!=null);
        Undo.RecordObject(overlay,"Rocas del recinto provisional"); Undo.RecordObject(board.walls,"Colisión del recinto provisional");
        foreach(var c in perimeter) { overlay.SetTile(c,rockTile); board.walls.SetTile(c,collisionTile); }
        Undo.RecordObject(board,"Registrar actores y obstáculos");
        board.actors = motors.Concat(new[]{loanMotor,encounter.rivalCreature,encounter.pursuer}).Distinct().ToArray();
        board.sceneRocks = UnityEngine.Object.FindObjectsByType<NeoPushRock>(FindObjectsInactive.Include,FindObjectsSortMode.None);
        var old = UnityEngine.Object.FindAnyObjectByType<NeoForestChapter>();
        if(old!=null) { Undo.RecordObject(old,"Desactivar capítulo anterior"); old.enabled=false; }
        EditorUtility.SetDirty(director); EditorUtility.SetDirty(board); EditorUtility.SetDirty(loan); EditorUtility.SetDirty(encounter);
        EditorSceneManager.MarkSceneDirty(scene);
        Selection.activeGameObject=storyRoot.gameObject;
        Debug.Log("Historia del bosque instalada. Anciano (66,-19), práctica (62,-19), rescate (67,-12), salida (38,20).");
    }
}
