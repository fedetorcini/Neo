using UnityEngine;

/// <summary>Six editable 32 px bases shared by water and both waterfall styles.</summary>
[CreateAssetMenu(menuName = "Neo/Tiles/Materiales de agua")]
public sealed class NeoRiverMaterials : ScriptableObject
{
    public Sprite water, shallow, curtain, foam, bank, wall;
    public bool IsValid => Valid(water) && Valid(shallow) && Valid(curtain) &&
        Valid(foam) && Valid(bank) && Valid(wall);

    static bool Valid(Sprite s) => s != null && s.rect.width == 32 && s.rect.height == 32 &&
        s.pixelsPerUnit == 32 && s.texture.isReadable;

    void OnDisable() => NeoRiverVisualProfile.ClearAllCaches();
#if UNITY_EDITOR
    void OnValidate() => UnityEditor.EditorApplication.delayCall += () =>
    {
        if (this == null) return;
        NeoRiverVisualProfile.ClearAllCaches();
        NeoRiverTile.RefreshAll(Object.FindObjectsByType<UnityEngine.Tilemaps.Tilemap>());
    };
#endif
}
