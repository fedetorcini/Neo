using UnityEditor;
using UnityEngine;

// Compatibility entry point; the old 16px importer must never reslice the new art.
public static class NeoMountainStairsAuthoring
{
    [MenuItem("Neo/Tiles/Crear escalera de montaña")]
    public static void CreateMenu()=>Debug.Log(Create());
    public static string Create()=>NeoModularStairsAuthoring.Build();
}
