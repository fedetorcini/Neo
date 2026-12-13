using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>32-pixel characters on the 16-pixel Bosque del Cauce, in a copy of the scene.</summary>
public static class NeoVisual32CharacterTest
{
    public const string SourcePath = "Assets/Scenes/BosqueDelCauce.unity";
    public const string ScenePath = "Assets/Scenes/Visual32BosqueDelCauce.unity";

    // Legacy prefab -> 32px design. Farolin, Junquin and Caucel have no 32px sheet yet and stay as they are.
    static readonly Dictionary<string, string> Designs = new Dictionary<string, string>
    {
        { "Assets/Prefabs/PlayerWithCamera.prefab", "Explorer" },
        { "Assets/Prefabs/Pokemon/Pikachu.prefab", "Lumin" },
        { "Assets/Prefabs/Pokemon/Beedrill.prefab", "Brispa" },
        { "Assets/Prefabs/Pokemon/Machoke.prefab", "Granugo" },
        { "Assets/Demo/MachopCompanion.prefab", "Pedrugo" },
    };

    static Sprite FirstFrame(string name) =>
        NeoOrganizedAssets.LoadAllAssetsAtPath(NeoVisual32Reference.ArtPath(name)).OfType<Sprite>()
            .FirstOrDefault(s => s.name == name + "_0") ?? throw new InvalidOperationException("Missing 32px sheet: " + name);

    static RuntimeAnimatorController Controller(string name) =>
        NeoOrganizedAssets.LoadAssetAtPath<RuntimeAnimatorController>(NeoVisual32Reference.Root + "/Animations/" + name + "/" + name + ".controller")
            ?? throw new InvalidOperationException("Missing 32px controller: " + name + ". Run Neo → Visual 32 → Crear referencia jugable once.");

    static void SetArt(GameObject actor, string name)
    {
        var render = actor.GetComponentsInChildren<SpriteRenderer>(true).First(r => r.transform.name == "Render");
        var frame = FirstFrame(name);
        // Swapping the controller rebinds the Animator, which restores the old sprite: assign it first.
        render.GetComponent<Animator>().runtimeAnimatorController = Controller(name);
        render.sprite = frame; render.transform.localScale = Vector3.one;
        var motor = actor.GetComponent<NeoGridMotor>();
        if (name == "Granugo" && motor != null) motor.footprint = new Vector2Int(2, 1);
        var footprint = motor != null ? motor.footprint : Vector2Int.one;
        // Canvases taller than one cell keep their feet on the lower row, as in the reference scene.
        float canvasHeight = frame.rect.height / frame.pixelsPerUnit;
        render.transform.localPosition = new Vector3((footprint.x - 1) * .5f, (canvasHeight - 1) * .5f, 0);
        //NeoCreatureVisualSizing.Apply(render);
        var wild = actor.GetComponent<NeoWildPokemon>(); if (wild != null) wild.breathAmount = 0;
        if (actor.GetComponent<DemoPartnerCombat>() != null && actor.GetComponent<NeoDirectionalSpriteAction>() == null)
            actor.AddComponent<NeoDirectionalSpriteAction>();
        Record(render, render.transform, render.GetComponent<Animator>(), motor, wild);
    }

    // Scene actors are prefab instances: unrecorded edits are dropped when the scene is saved.
    static void Record(params UnityEngine.Object[] targets)
    {
        foreach (var target in targets)
            if (target != null) PrefabUtility.RecordPrefabInstancePropertyModifications(target);
    }

    static void ConfigureCamera(UnityEngine.Rendering.Universal.PixelPerfectCamera pixels)
    {
        // Preserve the field of view while rendering every world cell at the active pixel density.
        int width = pixels.refResolutionX * NeoVisualStandard.PixelsPerUnit / pixels.assetsPPU;
        int height = pixels.refResolutionY * NeoVisualStandard.PixelsPerUnit / pixels.assetsPPU;
        pixels.assetsPPU = NeoVisualStandard.PixelsPerUnit;
        pixels.refResolutionX = width; pixels.refResolutionY = height;
        pixels.gridSnapping = UnityEngine.Rendering.Universal.PixelPerfectCamera.GridSnapping.UpscaleRenderTexture;
        var camera = pixels.GetComponent<Camera>(); camera.orthographicSize = height / (2f * NeoVisualStandard.PixelsPerUnit);
        Record(pixels, camera);
    }

    [MenuItem("Neo/Visual 32/Prueba de personajes en Bosque del Cauce")]
    public static void Build()
    {
        if (EditorApplication.isPlaying) throw new InvalidOperationException("Stop Play mode before building the test scene.");
        var source = NeoOrganizedScenes.GetSceneByPath(SourcePath);
        bool opened = !source.isLoaded;
        if (opened) source = NeoOrganizedScenes.OpenScene(SourcePath, OpenSceneMode.Additive);
        // Copy the in-memory state (including unsaved edits) without saving or touching the original.
        if (!NeoOrganizedScenes.SaveScene(source, ScenePath, true)) throw new InvalidOperationException("Could not copy " + SourcePath);
        if (opened) EditorSceneManager.CloseScene(source, true);

        var scene = NeoOrganizedScenes.OpenScene(ScenePath, OpenSceneMode.Additive);
        var changed = new List<string>();
        foreach (var root in scene.GetRootGameObjects())
        foreach (var render in root.GetComponentsInChildren<SpriteRenderer>(true).Where(r => r.transform.name == "Render" && r.GetComponent<Animator>() != null))
        {
            var actor = render.transform.parent.gameObject;
            string prefab = PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(actor);
            if (prefab == null || !Designs.TryGetValue(prefab, out string design)) continue;
            SetArt(actor, design); changed.Add(actor.name + " → " + design);
        }
        foreach (var root in scene.GetRootGameObjects())
        foreach (var pixels in root.GetComponentsInChildren<UnityEngine.Rendering.Universal.PixelPerfectCamera>(true))
            ConfigureCamera(pixels);
        EditorSceneManager.MarkSceneDirty(scene);
        if (!NeoOrganizedScenes.SaveScene(scene)) throw new InvalidOperationException("Could not save " + ScenePath);
        EditorSceneManager.CloseScene(scene, true);
        Debug.Log("Visual 32 character test: " + string.Join(", ", changed));
    }
}
