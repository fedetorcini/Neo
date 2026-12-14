using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using NeoCauce;

internal static class CauceImport
{
    const string Destination = "Assets/_Project/Resources/NeoCauce/";
    static readonly string Source = Path.GetFullPath(Path.Combine(Application.dataPath, "../NeoWeb"));

    [MenuItem("Neo/Cauce/Verificar partida web")]
    public static void VerifySave()
    {
        string file = EditorUtility.OpenFilePanel("Partida exportada desde el diario", "", "json");
        if (string.IsNullOrEmpty(file)) return;
        using (var lib = new CauceLibrary())
        {
            var game = lib.LoadJourney(File.ReadAllText(file));
            var state = game.save;
            if (state.adventure && !string.IsNullOrEmpty(state.party.battle)) lib.StartOrResume(state);
            Debug.Log(lib.campaign.chapters[state.chapter].place + " · " + state.stage +
                " · " + state.log.Count + " decisiones · " + state.drops + " gotas");
        }
    }

    [MenuItem("Neo/Cauce/Importar contenido")]
    public static void Import()
    {
        var book = JsonUtility.FromJson<VisualBook>(File.ReadAllText(Path.Combine(Source, "visuals.json")));
        if (book.cast.Length != 36 || book.creatures.Length != 150) throw new InvalidDataException("Catálogo incompleto");
        var pngs = book.cast.Concat(book.creatures).Select(a => a.sheet)
            .Concat(book.cast.Select(a => a.portrait)).Concat(book.backgrounds)
            .Concat(new[] { "world/objects.png" })
            .Concat(Enumerable.Range(0, 9).Select(i => "world/maps/f" + i + ".png"))
            .Concat(Enumerable.Range(0, 27).Select(i => "world/maps/m" + (i/3+1) + (i%3+1) + ".png"))
            .ToArray();
        var files = pngs.Concat(new[] { "visuals.json", "story/campaign.json",
            "abilities/units.json", "world/world.json", "battle/bosses.json" }).ToArray();
        foreach (string file in files)
            if (Path.IsPathRooted(file) || file.Contains("..") || !File.Exists(Path.Combine(Source, file)))
                throw new InvalidDataException(file);

        foreach (string file in files)
        {
            string to = Destination + file;
            Directory.CreateDirectory(Path.GetDirectoryName(to));
            var contents = File.ReadAllBytes(Path.Combine(Source, file));
            if (!File.Exists(to) || !File.ReadAllBytes(to).SequenceEqual(contents))
                File.WriteAllBytes(to, contents);
        }
        AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
        AssetDatabase.StartAssetEditing();
        try
        {
            foreach (var file in pngs)
            {
                var importer = (TextureImporter)AssetImporter.GetAtPath(Destination + file);
                if (importer.textureType == TextureImporterType.Default && !importer.mipmapEnabled &&
                    importer.filterMode == FilterMode.Point && importer.maxTextureSize == 8192 &&
                    importer.npotScale == TextureImporterNPOTScale.None &&
                    importer.textureCompression == TextureImporterCompression.Uncompressed) continue;
                importer.textureType = TextureImporterType.Default;
                importer.mipmapEnabled = false;
                importer.filterMode = FilterMode.Point;
                importer.npotScale = TextureImporterNPOTScale.None;
                importer.maxTextureSize = 8192;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                importer.SaveAndReimport();
            }
        }
        finally { AssetDatabase.StopAssetEditing(); }

        using (var lib = new CauceLibrary())
        {
            if (lib.roster.units.Length != 150 || lib.campaign.quests.Length != 96 ||
                lib.foes.bosses.Length != 9 || lib.world.regions.Length != 9)
                throw new InvalidDataException("Revisá las tablas de campaña.");
        }
        Debug.Log("Cauce importado. " + pngs.Length + " imágenes y 5 tablas.");
    }
}
