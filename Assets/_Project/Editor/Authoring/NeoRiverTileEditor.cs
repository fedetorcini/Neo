using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Tilemaps;

[InitializeOnLoad]
static class NeoRiverTileEditor
{
    static NeoRiverTileEditor()
    {
        EditorApplication.delayCall += Refresh;
        EditorSceneManager.sceneOpened += (scene, mode) => Refresh();
        EditorApplication.playModeStateChanged += state =>
        { if (state == PlayModeStateChange.EnteredEditMode) Refresh(); };
    }
    [MenuItem("Neo/Agua/Refrescar agua y cascadas")]
    public static void Refresh()
    {
        NeoRiverVisualProfile.ClearAllCaches();
        NeoRiverTile.RefreshAll(Resources.FindObjectsOfTypeAll<Tilemap>().Where(m => !EditorUtility.IsPersistent(m)));
        SceneView.RepaintAll();
    }
}

// PNG edits invalidate both sampled pixels and composed pieces, including the palette.
sealed class NeoRiverArtImporter : AssetPostprocessor
{
    static bool queued;
    static void OnPostprocessAllAssets(string[] imported, string[] deleted, string[] moved, string[] previous)
    {
        if (queued || !imported.Concat(deleted).Concat(moved).Any(p =>
            p.StartsWith("Assets/_Project/Art/Environment/Water/") ||
            p.StartsWith("Assets/_Project/Tiles/Water/"))) return;
        queued = true;
        EditorApplication.delayCall += () => { queued = false; NeoRiverTileEditor.Refresh(); };
    }
}

[CustomEditor(typeof(NeoRiverTile))]
sealed class NeoRiverTileInspector : Editor
{
    public override void OnInspectorGUI()
    {
        serializedObject.Update();
        EditorGUILayout.PropertyField(serializedObject.FindProperty("kind"));
        var tile = (NeoRiverTile)target;
        if (tile.kind != NeoRiverTile.Kind.Cascada) EditorGUILayout.PropertyField(serializedObject.FindProperty("level"));
        EditorGUILayout.PropertyField(serializedObject.FindProperty("defaultFlow"));
        EditorGUILayout.PropertyField(serializedObject.FindProperty("framesPerSecond"));
        EditorGUILayout.PropertyField(serializedObject.FindProperty("visualProfile"));
        if (tile.kind == NeoRiverTile.Kind.Cascada)
        {
            var direction = serializedObject.FindProperty("fallDirection");
            direction.intValue = EditorGUILayout.IntPopup("Dirección", direction.intValue,
                new[] {"Automática", "Frontal", "Este", "Oeste"}, new[] {0, 1, 2, 3});
        }
        serializedObject.ApplyModifiedProperties();
        if (tile.visualProfile == null || !tile.visualProfile.IsValid)
            EditorGUILayout.HelpBox("Asigná un perfil con seis bases de 32×32, 32 PPU y Read/Write. La variante rocosa admite 16 fotogramas.", MessageType.Error);
        if (tile.visualProfile != null && tile.visualProfile.materials != null && GUILayout.Button("Editar las seis bases compartidas"))
            Selection.activeObject = tile.visualProfile.materials;
        EditorGUILayout.HelpBox(tile.kind == NeoRiverTile.Kind.Cascada
            ? "Automatic resuelve frente y laterales por vecinos. Frontal, East y West sirven para uniones ambiguas. No gires la corriente."
            : "La altura controla corriente y velocidad; la profundidad visual depende de la distancia a la orilla.", MessageType.Info);
        if (GUILayout.Button("Refrescar agua")) NeoRiverTileEditor.Refresh();
    }
}

[CustomEditor(typeof(NeoRiverMaterials))]
sealed class NeoRiverMaterialsInspector : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();
        EditorGUILayout.HelpBox("Seis bases compartidas por el río y las dos cascadas. Labio, impacto y espejados se componen automáticamente. Cada imagen: 32×32, 32 PPU, Point, Read/Write.", MessageType.Info);
        if (!((NeoRiverMaterials)target).IsValid) EditorGUILayout.HelpBox("Hay bases faltantes o con dimensiones/importación incorrectas.", MessageType.Error);
        if (GUILayout.Button("Refrescar agua")) NeoRiverTileEditor.Refresh();
    }
}
