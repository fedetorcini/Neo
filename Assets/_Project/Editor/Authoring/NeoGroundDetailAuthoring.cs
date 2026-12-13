using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

/// <summary>Pack generated material detail into existing terrain without replacing silhouettes or masks.</summary>
public static class NeoGroundDetailAuthoring
{
    static readonly string[] Families = { "Pallete1", "safari zzone part 1", "Terrain", "PathNarrow", "PathExtras",
        "MountainNarrow", "MountainStairs", "PondExtras", "Pond32Frames", "Path32Pieces", "ModularMountainStairs32" };
    static Texture2D Read(string path) { var t = new Texture2D(2, 2, TextureFormat.RGBA32, false); t.LoadImage(File.ReadAllBytes(path)); return t; }
    static Color32[] Crop(Texture2D t, int x, int y)
    {
        var src = t.GetPixels32(); var dst = new Color32[1024];
        for (int py = 0; py < 32; py++) for (int px = 0; px < 32; px++) dst[py * 32 + px] = src[(y + py) * t.width + x + px];
        return dst;
    }
    static bool Matches(Color32 a, Color32 b) => a.a == 255 && b.a == 255 &&
        Math.Abs(a.r - b.r) <= 2 && Math.Abs(a.g - b.g) <= 2 && Math.Abs(a.b - b.b) <= 2;
    static byte Byte(float x) => (byte)Mathf.Clamp(Mathf.RoundToInt(x), 0, 255);
    static Color32[] Material(string name, Color32[] reference)
    {
        var source = Read("ArtSources/GroundDetail/" + name + "-source.png");
        var native = NeoEnvironment32Art.Scale(source, 32, 32); UnityEngine.Object.DestroyImmediate(source);
        var pixels = native.GetPixels32();
        float dr = reference.Average(c => (float)c.r) - pixels.Average(c => (float)c.r);
        float dg = reference.Average(c => (float)c.g) - pixels.Average(c => (float)c.g);
        float db = reference.Average(c => (float)c.b) - pixels.Average(c => (float)c.b);
        for (int i = 0; i < pixels.Length; i++) pixels[i] = new Color32(Byte(pixels[i].r + dr), Byte(pixels[i].g + dg), Byte(pixels[i].b + db), 255);
        native.SetPixels32(pixels); native.Apply(); File.WriteAllBytes("ArtSources/GroundDetail/" + name + "-native.png", native.EncodeToPNG());
        UnityEngine.Object.DestroyImmediate(native); return pixels;
    }
    [Serializable] public sealed class Report
    {
        public string backup, layout;
        public int pathPixels, sandPixels, rockPixels;
        public List<string> files = new List<string>();
        public bool layoutUnchanged, alphaAndCellBordersPreserved;
    }

    [MenuItem("Neo/Arte/Aplicar detalle de camino arena y roca")]
    public static string Apply()
    {
        if (EditorApplication.isPlaying) throw new InvalidOperationException("Apply material art outside Play mode.");
        const string baseline = "Backups/GroundDetail/baseline.json";
        if (File.Exists(baseline)) throw new InvalidOperationException("Material detail already applied. Preserve the baseline before another revision.");
        var report = new Report { backup = "Backups/GroundDetail/" + DateTime.UtcNow.ToString("yyyyMMdd-HHmmss"),
            layout = NeoEnvironment32Audit.Layout(), alphaAndCellBordersPreserved = true };
        var terrain = Read("Assets/_Project/Art/Visual32/Terrain.png");
        var palette = Read("Assets/_Project/Art/Environment/Shared/Pallete1.png");
        var sandSprite = AssetDatabase.LoadAssetAtPath<UnityEngine.Tilemaps.Tile>("Assets/_Project/Tiles/Terrain/Pallete1_289.asset").sprite;
        var oldPath = Crop(terrain, 32, terrain.height - 32); var oldSand = Crop(palette, (int)sandSprite.rect.x, (int)sandSprite.rect.y);
        var rockReference = Crop(palette, 32, 1568);
        UnityEngine.Object.DestroyImmediate(terrain); UnityEngine.Object.DestroyImmediate(palette);
        var pathArt = Material("path", oldPath); var sandArt = Material("sand", oldSand); var rockArt = Material("rock", rockReference);
        float meanRock = rockArt.Average(c => (c.r + c.g + c.b) / 3f);
        var paths = AssetDatabase.FindAssets("t:Texture2D", new[] { "Assets/_Project/Art/Environment", "Assets/_Project/Art/Visual32" })
            .Select(AssetDatabase.GUIDToAssetPath).Distinct().Where(p => Families.Contains(Path.GetFileNameWithoutExtension(p))).ToArray();
        foreach (string path in paths)
        {
            string family = Path.GetFileNameWithoutExtension(path); bool png = path.EndsWith(".png", StringComparison.OrdinalIgnoreCase);
            var textures = png ? new[] { Read(path) } : AssetDatabase.LoadAllAssetsAtPath(path).OfType<Texture2D>().ToArray();
            bool backedUp = false;
            foreach (var texture in textures)
            {
                var pixels = texture.GetPixels32(); int edited = 0;
                for (int cy = 0; cy + 32 <= texture.height; cy += 32)
                for (int cx = 0; cx + 32 <= texture.width; cx += 32)
                {
                    int pMatches = 0, sMatches = 0;
                    for (int y = 2; y < 30; y++) for (int x = 2; x < 30; x++)
                    {
                        var c = pixels[(cy + y) * texture.width + cx + x]; int i = y * 32 + x;
                        if (Matches(c, oldPath[i])) pMatches++;
                        if (Matches(c, oldSand[i])) sMatches++;
                    }
                    int index = (texture.height / 32 - 1 - cy / 32) * (texture.width / 32) + cx / 32;
                    bool rock = family == "Pallete1" ? index >= 72 && index <= 175 : family == "MountainNarrow" || family == "MountainStairs";
                    for (int y = 2; y < 30; y++) for (int x = 2; x < 30; x++)
                    {
                        int at = (cy + y) * texture.width + cx + x, i = y * 32 + x; var c = pixels[at]; var next = c;
                        if (pMatches >= 64 && Matches(c, oldPath[i])) { next = pathArt[i]; report.pathPixels++; }
                        else if (sMatches >= 64 && Matches(c, oldSand[i])) { next = sandArt[i]; report.sandPixels++; }
                        else if (rock && c.a == 255 && c.r > c.g * 1.12f && c.g > c.b * 1.10f)
                        {
                            // A restrained grain modulation preserves the original large planes, hue and shadows.
                            float d = Mathf.Clamp(((rockArt[i].r + rockArt[i].g + rockArt[i].b) / 3f - meanRock) * .22f, -6, 6);
                            next = new Color32(Byte(c.r + d), Byte(c.g + d), Byte(c.b + d), c.a); report.rockPixels++;
                        }
                        if (next.Equals(c)) continue;
                        pixels[at] = next; edited++;
                    }
                }
                if (edited > 0)
                {
                    if (!backedUp)
                    {
                        string dest = report.backup + "/" + path; Directory.CreateDirectory(Path.GetDirectoryName(dest));
                        File.Copy(path, dest); File.Copy(path + ".meta", dest + ".meta"); backedUp = true; report.files.Add(path);
                    }
                    texture.SetPixels32(pixels); texture.Apply();
                    if (png) { File.WriteAllBytes(path, texture.EncodeToPNG()); AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport | ImportAssetOptions.ForceUpdate); }
                    else { EditorUtility.SetDirty(texture); AssetDatabase.SaveAssetIfDirty(texture); }
                }
                if (png) UnityEngine.Object.DestroyImmediate(texture);
            }
        }
        foreach (var map in UnityEngine.Object.FindObjectsByType<UnityEngine.Tilemaps.Tilemap>()) map.RefreshAllTiles();
        report.layoutUnchanged = report.layout == NeoEnvironment32Audit.Layout();
        if (!report.layoutUnchanged) throw new InvalidOperationException("Tile layout changed unexpectedly.");
        Directory.CreateDirectory(Path.GetDirectoryName(baseline)); string json = JsonUtility.ToJson(report, true);
        File.WriteAllText(baseline, json); File.WriteAllText("docs/validation/ground-detail.json", json); return json;
    }
}
