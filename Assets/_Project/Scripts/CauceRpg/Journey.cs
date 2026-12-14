using System;
using System.Collections.Generic;
using System.Linq;

namespace NeoCauce
{
    [Serializable] public class Party
    {
        public Member[] team = { Growth.Create(5,5), Growth.Create(39,5), Growth.Create(43,5) };
        public List<Member> reserve = new List<Member>();
        public List<string> solved = new List<string>();
        public List<int> wins = new List<int>();
        public List<WorldState> maps = new List<WorldState>();
        public string battle = "";
    }
    [Serializable] public class JournalEntry { public string title, label, text; public int reward; }
    [Serializable] public class JourneySave
    {
        public int version = 1, chapter, step, drops;
        public string stage = "intro", quest = "";
        public bool adventure = true;
        public Party party = new Party();
        public StoryProgress story = new StoryProgress();
        public List<JournalEntry> log = new List<JournalEntry>();
    }

    // Los controladores de escena entregan el resultado del mapa o del combate.
    public sealed class Journey
    {
        public readonly JourneySave save;
        public readonly Campaign story;
        readonly Roster roster;
        Party Group => save.party;
        public Journey(CampaignBook book, Roster units, JourneySave progress = null)
        {
            save = progress ?? new JourneySave();
            if (save.version != 1 || save.chapter < 0 || save.chapter >= book.chapters.Length)
                throw new ArgumentException("Partida incompatible");
            story = new Campaign(book, save.story);
            roster = units;
        }
        void Reward(int xp, int bond)
        {
            Group.team = Group.team.Select(m => Growth.Train(m, xp, bond)).ToArray();
        }
        public bool Swap(int slot, int id)
        {
            if (!save.adventure || !string.IsNullOrEmpty(Group.battle) ||
                Group.team.Any(m => m.id == id) || Growth.Find(roster,id) == null) return false;
            var reserve = Group.reserve.Find(m => m.id == id);
            if (reserve == null && id > (150 * (save.chapter + 1) + 8) / 9) return false;
            Group.reserve.Remove(reserve);
            Group.reserve.Add(Group.team[slot]);
            Group.team[slot] = reserve ?? Growth.Create(id,5 + 4 * save.chapter);
            return true;
        }
        public bool Train(int slot)
        {
            if (!save.adventure || !string.IsNullOrEmpty(Group.battle) || save.drops < 2) return false;
            var m = Group.team[slot];
            int amount = Growth.Required(m.level);
            if (amount == 0) return false;
            save.drops -= 2;
            Group.team[slot] = Growth.Train(m, amount, 5);
            return true;
        }
        public bool Evolve(int slot)
        {
            if (!save.adventure || !string.IsNullOrEmpty(Group.battle)) return false;
            var m = Group.team[slot];
            var u = Growth.Find(roster, m.id);
            int cost = string.IsNullOrEmpty(u.evolutionItem) ? 0 : 3;
            if (save.drops < cost || Group.team.Concat(Group.reserve).Any(a => a.id == u.evolves) ||
                !Growth.CanEvolve(u,m,u.evolutionItem)) return false;
            save.drops -= cost;
            Group.team[slot] = Growth.Evolve(u,m,u.evolutionItem);
            return true;
        }
        public bool Solve(string id)
        {
            if (!save.adventure || Group.solved.Contains(id) ||
                !story.Available(save.chapter).Any(q => q.kind == "main" && q.id == id)) return false;
            Group.solved.Add(id);
            Group.maps.RemoveAll(m => m.quest == id);
            Reward(35,2);
            return true;
        }
        public bool Open(string id)
        {
            var q = story.Available(save.chapter).FirstOrDefault(x => x.id == id);
            if (q == null || (save.adventure && q.kind == "main" && !Group.solved.Contains(id))) return false;
            story.See(id);
            save.quest = id;
            save.step = 0;
            save.stage = "scene";
            return true;
        }
        public bool Choose(int index)
        {
            if (save.stage != "scene") return false;
            var q = story.Available(save.chapter).FirstOrDefault(x => x.id == save.quest);
            if (q == null || index < 0 || index >= q.choices.Length) return false;
            var c = q.choices[index];
            var text = story.Choose(q.id,index);
            if (text == null) return false;
            save.drops += c.reward;
            if (save.adventure && !c.defer) Reward(40,3);
            save.log.Add(new JournalEntry { title=q.title, label=c.label, text=text, reward=c.reward });
            save.stage = "result";
            return true;
        }
        public bool Win()
        {
            if (!save.adventure || !story.Ready(save.chapter) || Group.wins.Contains(save.chapter)) return false;
            Group.battle = "";
            Group.wins.Add(save.chapter);
            save.drops += 4;
            Reward(100,10);
            return true;
        }
        public bool Close()
        {
            if (!story.Ready(save.chapter) || (save.adventure && !Group.wins.Contains(save.chapter))) return false;
            story.Close(save.chapter);
            save.stage = "outro";
            return true;
        }
        public void Continue()
        {
            if (save.stage != "outro") return;
            if (save.chapter == 8) { save.stage = "end"; return; }
            save.chapter++;
            if (save.adventure)
            {
                foreach (var m in Group.team.Concat(Group.reserve))
                    m.level = Math.Max(m.level, 5 + 4 * save.chapter);
                Group.maps.RemoveAll(m => !string.IsNullOrEmpty(m.quest));
                Group.battle = "";
            }
            save.stage = "intro";
        }
    }
}
