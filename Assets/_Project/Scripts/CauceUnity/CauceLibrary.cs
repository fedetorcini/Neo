using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace NeoCauce
{
    [Serializable] public class FrameSequence { public string name; public int[] frames; }
    [Serializable] public class SheetInfo
    {
        public int id, w, h, foot;
        public string name, sheet, portrait, bio, role, look, habitat, food, trait, ability, type;
        public FrameSequence[] clips;
    }
    [Serializable] public class VisualBook
    {
        public SheetInfo[] cast, creatures;
        public string[] backgrounds;
    }

    // Una instancia por escena. Las hojas se cargan bajo demanda.
    public sealed class CauceLibrary : IDisposable
    {
        public readonly CampaignBook campaign = Read<CampaignBook>("story/campaign");
        public readonly Roster roster = Read<Roster>("abilities/units");
        public readonly BossBook foes = Read<BossBook>("battle/bosses");
        public readonly WorldData world = Read<WorldData>("world/world");
        public readonly VisualBook art = Read<VisualBook>("visuals");
        readonly Dictionary<string, Sprite> cache = new Dictionary<string, Sprite>();

        public Journey LoadJourney(string json)
        {
            var save = JsonUtility.FromJson<JourneySave>(json);
            if (save == null || save.version != 1 || save.story == null ||
                save.story.bonds == null || save.story.bonds.Length != 37 ||
                save.story.votes == null || save.story.votes.Length != 4)
                throw new InvalidDataException("Partida de Cauce inválida.");
            if (save.adventure && (save.party == null || save.party.team == null ||
                save.party.team.Length != 3 || Array.Exists(save.party.team,
                    m => m == null || Growth.Find(roster, m.id) == null)))
                throw new InvalidDataException("Equipo inválido.");
            return new Journey(campaign, roster, save);
        }
        public Combat StartOrResume(JourneySave save)
        {
            if (!save.adventure) throw new InvalidOperationException("Partida de historia");
            var combat = new Combat(roster, foes);
            if (string.IsNullOrEmpty(save.party.battle)) combat.Start(save.chapter, save.party.team);
            else
            {
                var snapshot = JsonUtility.FromJson<BattleState>(save.party.battle);
                if (snapshot.chapter != save.chapter) throw new InvalidDataException("Región incorrecta.");
                combat.Resume(snapshot);
            }
            return combat;
        }

        static T Read<T>(string key)
        {
            var file = Resources.Load<TextAsset>("NeoCauce/" + key);
            if (!file) throw new FileNotFoundException("Ejecutá Neo/Cauce/Importar contenido. Falta " + key);
            return JsonUtility.FromJson<T>(file.text);
        }
        public static Texture2D Texture(string png)
        {
            var tex = Resources.Load<Texture2D>("NeoCauce/" + png.Substring(0, png.Length - 4));
            if (!tex) throw new FileNotFoundException(png);
            return tex;
        }
        public Sprite Frame(SheetInfo info, string motion, int direction, int tick)
        {
            var row = Math.Min(direction, 2);
            var clip = Array.Find(info.clips, c => c.name == motion);
            if (clip == null || tick < 0 || direction < 0 || direction > 3)
                throw new ArgumentException("Movimiento, dirección o cuadro inválido");
            int col = clip.frames[tick % clip.frames.Length];
            string key = info.sheet + "/" + row + "/" + col;
            if (!cache.TryGetValue(key, out var sprite))
            {
                var tex = Texture(info.sheet);
                var rect = new Rect(info.w * col, tex.height - (row + 1) * info.h, info.w, info.h);
                sprite = Sprite.Create(tex, rect, new Vector2(.5f, 1f - info.foot / (float)info.h), 32);
                cache.Add(key, sprite);
            }
            return sprite;
        }
        public void Draw(SpriteRenderer target, SheetInfo info, string motion, int direction, int tick)
        {
            target.sprite = Frame(info, motion, direction, tick);
            target.flipX = direction == 3;
        }
        public Sprite Portrait(SheetInfo info, int expression)
        {
            if (expression < 0 || expression > 3 || string.IsNullOrEmpty(info.portrait))
                throw new ArgumentException("Retrato inválido");
            var key = info.portrait + "/" + expression;
            if (!cache.TryGetValue(key, out var sprite))
            {
                var tex = Texture(info.portrait);
                var rect = new Rect(tex.width / 4 * expression, 0, tex.width / 4, tex.height);
                sprite = Sprite.Create(tex, rect, new Vector2(.5f, .5f), 32);
                cache.Add(key, sprite);
            }
            return sprite;
        }
        public void Dispose()
        {
            foreach (var sprite in cache.Values) UnityEngine.Object.Destroy(sprite);
            cache.Clear();
        }
    }
}
