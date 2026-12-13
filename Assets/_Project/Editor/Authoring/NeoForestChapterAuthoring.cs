using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Tilemaps;
using Pathfinding;

/// <summary>Adds mission objects only. Never calls the environment/Visual32 rebuild tools.</summary>
public static class NeoForestChapterAuthoring
{
    public const string ScenePath = "Assets/Scenes/Visual32BosqueDelCauce.unity";
    const string PrefabFolder = "Assets/Demo/ForestChapter";

    public static string EnvironmentFingerprint()
    {
        var text = new StringBuilder();
        foreach (var t in UnityEngine.Object.FindObjectsByType<Tilemap>(FindObjectsSortMode.None).OrderBy(t => t.name))
        {
            text.Append(t.name).Append(t.transform.localToWorldMatrix).Append(t.color).Append(t.gameObject.activeSelf);
            foreach (var p in t.cellBounds.allPositionsWithin)
            {
                var tile = t.GetTile(p);
                if (tile == null) continue;
                NeoOrganizedAssets.TryGetGUIDAndLocalFileIdentifier(tile, out string guid, out long id);
                text.Append(p).Append(guid).Append(id).Append(t.GetTransformMatrix(p)).Append(t.GetColor(p)).Append(t.GetColliderType(p));
            }
            var renderer = t.GetComponent<TilemapRenderer>();
            if (renderer != null) text.Append(renderer.sortingLayerID).Append(renderer.sortingOrder).Append(renderer.enabled);
            var collider = t.GetComponent<TilemapCollider2D>();
            if (collider != null) text.Append(collider.enabled).Append(collider.isTrigger);
        }
        using (var sha = SHA256.Create()) return BitConverter.ToString(sha.ComputeHash(Encoding.UTF8.GetBytes(text.ToString()))).Replace("-", "");
    }

    static Sprite[] Frames(string path) => NeoOrganizedAssets.LoadAllAssetsAtPath(path).OfType<Sprite>()
        .OrderBy(s => { var suffix = s.name.Substring(s.name.LastIndexOf('_') + 1); return int.TryParse(suffix, out int n) ? n : 0; }).ToArray();

    static SpriteRenderer Visual(GameObject obj, Sprite sprite, SpriteRenderer reference)
    {
        var render = obj.AddComponent<SpriteRenderer>();
        render.sprite = sprite;
        render.sharedMaterial = reference.sharedMaterial;
        render.sortingLayerID = reference.sortingLayerID;
        render.sortingOrder = reference.sortingOrder;
        return render;
    }

    static PartnerAI Partner(string name, string art, DemoSpecies species, SpriteRenderer reference)
    {
        var obj = new GameObject(name);
        obj.AddComponent<Seeker>(); obj.AddComponent<Interactable>();
        var motor = obj.AddComponent<NeoGridMotor>();
        var movement = obj.AddComponent<PartnerMovement>();
        var partner = obj.AddComponent<PartnerAI>();
        obj.AddComponent<BasicCombatScript>();
        obj.AddComponent<DemoPartnerCombat>().SetSpecies(species);
        var renderObject = new GameObject("Render"); renderObject.transform.SetParent(obj.transform, false);
        var sprite = Frames(NeoVisual32Reference.ArtPath(art))[0];
        var renderer = Visual(renderObject, sprite, reference);
        renderObject.transform.localPosition = new Vector3(0, (sprite.rect.height / sprite.pixelsPerUnit - 1) * .5f, 0);
        //NeoCreatureVisualSizing.Apply(renderer);
        renderObject.AddComponent<Animator>().runtimeAnimatorController = NeoOrganizedAssets.LoadAssetAtPath<RuntimeAnimatorController>("Assets/Visual32/Animations/" + art + "/" + art + ".controller");
        motor.visual = renderObject.transform; movement.render = renderObject.transform;
        obj.AddComponent<NeoDirectionalSpriteAction>();
        NeoOrganizedPrefabs.SaveAsPrefabAsset(obj, PrefabFolder + "/" + name + ".prefab");
        UnityEngine.Object.DestroyImmediate(obj);
        return ((GameObject)PrefabUtility.InstantiatePrefab(NeoOrganizedAssets.LoadAssetAtPath<GameObject>(PrefabFolder + "/" + name + ".prefab"))).GetComponent<PartnerAI>();
    }

    static NeoForestInteractable Prop(string name, NeoForestInteraction interaction, Sprite sprite, SpriteRenderer reference, Transform parent, Vector2Int cell)
    {
        var obj = new GameObject(name); Visual(obj, sprite, reference);
        obj.layer = LayerMask.NameToLayer("Movable");
        var collider = obj.AddComponent<BoxCollider2D>(); collider.isTrigger = true; collider.size = new Vector2(.65f,.65f);
        var prop = obj.AddComponent<NeoForestInteractable>(); prop.interaction = interaction;
        NeoOrganizedPrefabs.SaveAsPrefabAsset(obj, PrefabFolder + "/" + name + ".prefab");
        UnityEngine.Object.DestroyImmediate(obj);
        obj = (GameObject)PrefabUtility.InstantiatePrefab(NeoOrganizedAssets.LoadAssetAtPath<GameObject>(PrefabFolder + "/" + name + ".prefab"),parent);
        obj.transform.position = NeoGridBoard.Center(cell);
        return obj.GetComponent<NeoForestInteractable>();
    }

    static Sprite RelaySprite()
    {
        string path = PrefabFolder + "/Relay.asset";
        var existing = NeoOrganizedAssets.LoadAllAssetsAtPath(path).OfType<Sprite>().FirstOrDefault();
        if (existing != null) return existing;
        var texture = new Texture2D(32,32,TextureFormat.RGBA32,false) { name="Terminal del refugio",filterMode=FilterMode.Point };
        var pixels = new Color[1024];
        for (int y=0;y<32;y++) for(int x=0;x<32;x++)
        {
            Color c=Color.clear;
            if (x>=10 && x<=21 && y>=1 && y<=10) c=new Color(.25f,.25f,.3f);
            if (x>=4 && x<=27 && y>=10 && y<=28) c=new Color(.18f,.22f,.25f);
            if (x>=7 && x<=24 && y>=15 && y<=25) c=new Color(.25f,.65f,.72f);
            if (y==12 && x>=8 && x<=11) c=new Color(1,.75f,.2f);
            pixels[y*32+x]=c;
        }
        texture.SetPixels(pixels); texture.Apply(); NeoOrganizedAssets.CreateAsset(texture,path);
        var sprite=Sprite.Create(texture,new Rect(0,0,32,32),new Vector2(.5f,.5f),32);
        sprite.name="Relé del refugio"; NeoOrganizedAssets.AddObjectToAsset(sprite,texture); NeoOrganizedAssets.SaveAssets();
        return sprite;
    }

    [MenuItem("Neo/Historia/Integrar capítulo en Visual32 sin modificar ambiente")]
    public static string Build()
    {
        if (EditorApplication.isPlaying) throw new InvalidOperationException("Detener Play antes de integrar.");
        var scene = EditorSceneManager.GetActiveScene();
        if (scene.path != NeoAssetCatalog.Resolve(ScenePath) || scene.isDirty) throw new InvalidOperationException("Abrir Visual32BosqueDelCauce guardada antes de integrar.");
        var existing = UnityEngine.Object.FindAnyObjectByType<NeoForestChapter>();
        if (existing != null) return "El capítulo ya está integrado; no se duplicaron objetos.";
        string before = EnvironmentFingerprint();
        var exploration = UnityEngine.Object.FindAnyObjectByType<NeoExplorationScene>();
        var board = exploration.board;
        // All anchors are validated against the current map before creating any mission objects.
        var cells = new[] { new Vector2Int(39,4),new Vector2Int(39,9),new Vector2Int(40,9),new Vector2Int(38,9),
            new Vector2Int(40,10),new Vector2Int(12,34),new Vector2Int(28,43),new Vector2Int(48,42),
            new Vector2Int(50,43),new Vector2Int(51,43),new Vector2Int(39,8),new Vector2Int(12,32),new Vector2Int(39,42) };
        foreach(var cell in cells) if(board.StaticBlocked(cell)) throw new InvalidOperationException("Ancla bloqueada: "+cell+". Reubicar la misión; no cambiar el terreno.");
        if (!NeoOrganizedAssets.IsValidFolder(PrefabFolder)) NeoOrganizedAssets.CreateFolder("Assets/Demo","ForestChapter");
        var reference = exploration.controller.Active != null ? exploration.controller.Active.GetComponentInChildren<SpriteRenderer>() :
            UnityEngine.Object.FindAnyObjectByType<PlayerAI>().GetComponentInChildren<SpriteRenderer>();
        var root = new GameObject("Historia — El día que Machop me eligió");
        var chapter = exploration.gameObject.AddComponent<NeoForestChapter>();
        chapter.board=board; chapter.controller=exploration.controller; chapter.human=UnityEngine.Object.FindAnyObjectByType<PlayerAI>();
        chapter.entryCell=cells[0]; chapter.rescueCheckpoint=cells[10]; chapter.captureCheckpoint=cells[11];
        chapter.bossCheckpoint=cells[12]; chapter.campCheckpoint=new Vector2Int(50,42); chapter.machopStart=cells[3];
        chapter.machop=Partner("MachopVisual32","Pedrugo",DemoSpecies.Machop,reference);
        chapter.pikachu=Partner("PikachuVisual32","Lumin",DemoSpecies.Pikachu,reference);
        foreach(var partner in new[]{chapter.machop,chapter.pikachu})
        { partner.transform.SetParent(root.transform); partner.master=chapter.human.transform; partner.GetComponent<NeoGridMotor>().board=board; }
        chapter.machop.transform.position=NeoGridBoard.Center(cells[3]);
        chapter.pikachu.transform.position=NeoGridBoard.Center(cells[11]+Vector2Int.right);
        chapter.pikachu.gameObject.SetActive(false);
        var machopTalk=chapter.machop.gameObject.AddComponent<NeoForestInteractable>(); machopTalk.chapter=chapter; machopTalk.interaction=NeoForestInteraction.Machop;
        var talkCollider=chapter.machop.gameObject.AddComponent<BoxCollider2D>(); talkCollider.isTrigger=true; talkCollider.size=Vector2.one*.6f;
        chapter.machop.gameObject.layer=LayerMask.NameToLayer("Movable");
        chapter.ranger=Prop("Guardabosques",NeoForestInteraction.Ranger,Frames("Assets/Resources/Demo/Art/Ranger.png")[0],reference,root.transform,cells[4]);
        var rockObj=new GameObject("Roca del rescate"); Visual(rockObj,Frames("Assets/Visual32/Art/PushRock.png")[0],reference);
        rockObj.layer=LayerMask.NameToLayer("Movable"); rockObj.AddComponent<BoxCollider2D>().size=Vector2.one*.85f;
        var rock=rockObj.AddComponent<NeoPushRock>(); rock.initialCell=cells[1];rock.solutionCell=cells[2];
        NeoOrganizedPrefabs.SaveAsPrefabAsset(rockObj,PrefabFolder+"/RescueRock.prefab"); UnityEngine.Object.DestroyImmediate(rockObj);
        chapter.rescueRock=((GameObject)PrefabUtility.InstantiatePrefab(NeoOrganizedAssets.LoadAssetAtPath<GameObject>(PrefabFolder+"/RescueRock.prefab"),root.transform)).GetComponent<NeoPushRock>();
        chapter.rescueRock.board=board; chapter.rescueRock.transform.position=NeoGridBoard.Center(cells[1]);
        chapter.relay=Prop("Relé del refugio",NeoForestInteraction.Relay,RelaySprite(),reference,root.transform,cells[6]);
        chapter.relayLight=chapter.relay.GetComponent<SpriteRenderer>();
        chapter.camp=Prop("Punto de descanso",NeoForestInteraction.Camp,Frames("Assets/Sprites/Pokeball.png")[0],reference,root.transform,cells[9]);
        chapter.rangerCamp=new GameObject("Guardabosques — destino final").transform;chapter.rangerCamp.SetParent(root.transform);chapter.rangerCamp.position=NeoGridBoard.Center(cells[8]);
        foreach(var prop in new[]{chapter.ranger,chapter.relay,chapter.camp}) { prop.chapter=chapter;PrefabUtility.RecordPrefabInstancePropertyModifications(prop); }
        // Reuse the existing Lumin art for the encounter; keep all other ambient actors intact.
        var wild=UnityEngine.Object.FindObjectsByType<NeoWildPokemon>(FindObjectsSortMode.None).First(w=>w.GetComponentInChildren<SpriteRenderer>().sprite.name.StartsWith("Lumin_",StringComparison.Ordinal));
        wild.enabled=false;wild.GetComponent<NeoGridMotor>().enabled=false;wild.transform.position=NeoGridBoard.Center(cells[5]);
        wild.gameObject.layer=LayerMask.NameToLayer("Enemy");
        wild.gameObject.AddComponent<BoxCollider2D>().isTrigger=true;
        chapter.wildPikachu=wild.gameObject.AddComponent<DemoBattleEnemy>();
        PrefabUtility.RecordPrefabInstancePropertyModifications(wild);PrefabUtility.RecordPrefabInstancePropertyModifications(wild.GetComponent<NeoGridMotor>());PrefabUtility.RecordPrefabInstancePropertyModifications(wild.transform);PrefabUtility.RecordPrefabInstancePropertyModifications(wild.gameObject);
        chapter.pikachuFrames=Frames("Assets/Visual32/Art/Lumin.png").Take(2).ToArray();
        var boss=new GameObject("Electrode — encuentro final");Visual(boss,Frames("Assets/Resources/Demo/Art/Electrode.png")[0],reference);
        boss.layer=LayerMask.NameToLayer("Enemy");boss.AddComponent<CircleCollider2D>().isTrigger=true;
        boss.AddComponent<DemoBattleEnemy>(); NeoOrganizedPrefabs.SaveAsPrefabAsset(boss,PrefabFolder+"/Electrode.prefab");UnityEngine.Object.DestroyImmediate(boss);
        boss=(GameObject)PrefabUtility.InstantiatePrefab(NeoOrganizedAssets.LoadAssetAtPath<GameObject>(PrefabFolder+"/Electrode.prefab"),root.transform);
        boss.transform.position=NeoGridBoard.Center(cells[7]);chapter.electrode=boss.GetComponent<DemoBattleEnemy>();
        chapter.electrodeFrames=Frames("Assets/Resources/Demo/Art/Electrode.png");
        board.sceneRocks=board.sceneRocks.Concat(new[]{chapter.rescueRock}).ToArray();
        board.actors=UnityEngine.Object.FindObjectsByType<NeoGridMotor>(FindObjectsInactive.Include,FindObjectsSortMode.None);
        exploration.controller.interactables |= 1<<LayerMask.NameToLayer("Movable");
        foreach(var partner in new[]{chapter.machop,chapter.pikachu})
            foreach(var target in new UnityEngine.Object[]{partner.transform,partner,partner.GetComponent<NeoGridMotor>(),partner.gameObject}) PrefabUtility.RecordPrefabInstancePropertyModifications(target);
        PrefabUtility.RecordPrefabInstancePropertyModifications(chapter.rescueRock);PrefabUtility.RecordPrefabInstancePropertyModifications(chapter.rescueRock.transform);
        PrefabUtility.RecordPrefabInstancePropertyModifications(boss.transform);
        var scenes=EditorBuildSettings.scenes.ToList();
        if(!scenes.Any(s=>s.path==NeoAssetCatalog.Resolve(ScenePath))) scenes.Add(new EditorBuildSettingsScene(NeoAssetCatalog.Resolve(ScenePath),true));
        EditorBuildSettings.scenes=scenes.ToArray();
        string after=EnvironmentFingerprint();
        if(before!=after) throw new InvalidOperationException("El ambiente cambió inesperadamente; no guardar.");
        EditorSceneManager.MarkSceneDirty(scene);NeoOrganizedScenes.SaveScene(scene);NeoOrganizedAssets.SaveAssets();
        NeoOrganizedDirectories.CreateDirectory("docs/validation");
        NeoOrganizedFiles.WriteAllText("docs/validation/forest-environment.json","{\"scene\":\""+ScenePath+"\",\"before\":\""+before+"\",\"after\":\""+after+"\",\"preserved\":true}");
        return "Capítulo integrado. Tilemaps y ambiente conservados: "+after;
    }
}
