using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

/// <summary>Pack image-generated grass into existing ground masks without changing tile identities.</summary>
public static class NeoGrassDetailAuthoring
{
    const string Source = "ArtSources/GrassDetail/grass-detailed-source.png";
    const string Baseline = "Backups/GrassDetail/baseline.json";
    static readonly string[] Families = { "Pallete1", "safari zzone part 1", "Terrain", "PathNarrow", "PathExtras",
        "MountainNarrow", "MountainStairs", "PondExtras", "Pond32Frames", "Path32Pieces", "ModularMountainStairs32" };
    [Serializable] public sealed class Report
    {
        public string backup, layout;
        public int pixelsChanged, cellsChanged;
        public List<string> files = new List<string>();
        public bool layoutUnchanged, sourceBordersPreserved;
    }

    static Texture2D Read(string path)
    {
        var t = new Texture2D(2, 2, TextureFormat.RGBA32, false);
        t.LoadImage(File.ReadAllBytes(path)); return t;
    }
    static Color32[] Swatch(Texture2D image, Rect rect)
    {
        var pixels = image.GetPixels32(); var result = new Color32[1024];
        for (int y = 0; y < 32; y++) for (int x = 0; x < 32; x++)
            result[y * 32 + x] = pixels[((int)rect.y + y) * image.width + (int)rect.x + x];
        return result;
    }
    static bool SameGround(Color32 a, Color32 b) => a.a == 255 && b.a == 255 &&
        Math.Abs(a.r - b.r) <= 2 && Math.Abs(a.g - b.g) <= 2 && Math.Abs(a.b - b.b) <= 2;

    [MenuItem("Neo/Arte/Aplicar detalle de pasto")]
    public static string Apply()
    {
        if (EditorApplication.isPlaying) throw new InvalidOperationException("Apply grass art outside Play mode.");
        if (File.Exists(Baseline)) throw new InvalidOperationException("Grass detail already applied; preserve the original baseline before a new revision.");
        var report = new Report { backup = "Backups/GrassDetail/" + DateTime.UtcNow.ToString("yyyyMMdd-HHmmss"),
            layout = NeoEnvironment32Audit.Layout(), sourceBordersPreserved = true };
        var palette = Read("Assets/_Project/Art/Environment/Shared/Pallete1.png");
        var originalSprite = AssetDatabase.LoadAssetAtPath<UnityEngine.Tilemaps.Tile>("Assets/_Project/Tiles/Terrain/Pallete1_1.asset").sprite;
        var old = Swatch(palette, originalSprite.rect);
        UnityEngine.Object.DestroyImmediate(palette);
        var generated = Read(Source);
        var native = NeoEnvironment32Art.Scale(generated, 32, 32);
        UnityEngine.Object.DestroyImmediate(generated);
        var next = native.GetPixels32();
        // Match the existing mean green, keeping the new image's relative light/dark clusters.
        float dr = old.Average(c => (float)c.r) - next.Average(c => (float)c.r);
        float dg = old.Average(c => (float)c.g) - next.Average(c => (float)c.g);
        float db = old.Average(c => (float)c.b) - next.Average(c => (float)c.b);
        for (int y = 0; y < 32; y++) for (int x = 0; x < 32; x++)
        {
            int i = y * 32 + x;
            next[i] = x < 2 || y < 2 || x >= 30 || y >= 30 ? old[i] :
                new Color32((byte)Mathf.Clamp(Mathf.RoundToInt(next[i].r + dr), 0, 255),
                    (byte)Mathf.Clamp(Mathf.RoundToInt(next[i].g + dg), 0, 255),
                    (byte)Mathf.Clamp(Mathf.RoundToInt(next[i].b + db), 0, 255), 255);
        }
        native.SetPixels32(next); native.Apply();
        File.WriteAllBytes("ArtSources/GrassDetail/grass-detailed-native.png", native.EncodeToPNG());
        UnityEngine.Object.DestroyImmediate(native);
        var paths = AssetDatabase.FindAssets("t:Texture2D", new[] { "Assets/_Project/Art/Environment", "Assets/_Project/Art/Visual32" })
            .Select(AssetDatabase.GUIDToAssetPath).Distinct().Where(p => Families.Contains(Path.GetFileNameWithoutExtension(p))).ToArray();
        foreach (string path in paths)
        {
            bool png = path.EndsWith(".png", StringComparison.OrdinalIgnoreCase);
            var textures = png ? new[] { Read(path) } : AssetDatabase.LoadAllAssetsAtPath(path).OfType<Texture2D>().ToArray();
            bool backedUp = false;
            foreach (var texture in textures)
            {
                var pixels = texture.GetPixels32(); int edited = 0;
                for (int cy = 0; cy + 32 <= texture.height; cy += 32)
                for (int cx = 0; cx + 32 <= texture.width; cx += 32)
                {
                    // Tree and canopy sprites are not ground, even where they contain similar greens.
                    if (Path.GetFileNameWithoutExtension(path) == "Pallete1" && cy / 32 < 6 && cx / 32 >= 4) continue;
                    int matches = 0;
                    for (int y = 2; y < 30; y++) for (int x = 2; x < 30; x++)
                        if (SameGround(pixels[(cy + y) * texture.width + cx + x], old[y * 32 + x])) matches++;
                    if (matches < 64) continue;
                    int cellEdits = 0;
                    for (int y = 2; y < 30; y++) for (int x = 2; x < 30; x++)
                    {
                        int at = (cy + y) * texture.width + cx + x, sample = y * 32 + x;
                        if (!SameGround(pixels[at], old[sample]) || pixels[at].Equals(next[sample])) continue;
                        pixels[at] = next[sample]; edited++; cellEdits++;
                    }
                    if (cellEdits > 0) report.cellsChanged++;
                }
                if (edited > 0)
                {
                    if (!backedUp)
                    {
                        string dest = report.backup + "/" + path;
                        Directory.CreateDirectory(Path.GetDirectoryName(dest));
                        File.Copy(path, dest); File.Copy(path + ".meta", dest + ".meta");
                        backedUp = true; report.files.Add(path);
                    }
                    texture.SetPixels32(pixels); texture.Apply(); report.pixelsChanged += edited;
                    if (png)
                    {
                        File.WriteAllBytes(path, texture.EncodeToPNG());
                        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport | ImportAssetOptions.ForceUpdate);
                    }
                    else { EditorUtility.SetDirty(texture); AssetDatabase.SaveAssetIfDirty(texture); }
                }
                if (png) UnityEngine.Object.DestroyImmediate(texture);
            }
        }
        foreach (var map in UnityEngine.Object.FindObjectsByType<UnityEngine.Tilemaps.Tilemap>()) map.RefreshAllTiles();
        report.layoutUnchanged = report.layout == NeoEnvironment32Audit.Layout();
        if (!report.layoutUnchanged) throw new InvalidOperationException("Tile layout changed unexpectedly.");
        Directory.CreateDirectory(Path.GetDirectoryName(Baseline));
        string json = JsonUtility.ToJson(report, true);
        File.WriteAllText(Baseline, json);
        File.WriteAllText("docs/validation/grass-detail.json", json);
        return json;
    }
}

