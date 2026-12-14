using System;
using System.Collections.Generic;
using System.Linq;

namespace NeoCauce
{
    [Serializable] public class ChapterInfo { public string place, title, intro; public string[] departures; }
    [Serializable] public class MemoryNote { public int chapter; public string title, text; }
    [Serializable] public class StoryEnding { public int id; public string title, text; }
    [Serializable] public class StoryLine { public int who, face; public string text; }
    [Serializable] public class StoryEcho { public string id, a, b; public int who; }
    [Serializable] public class StoryChoice
    {
        public string label, result;
        public int vote, bond, reward;
        public bool defer;
    }
    [Serializable] public class QuestInfo
    {
        public string id, kind, title, goal, requires, resume;
        public int chapter, who, creature, chain, step, weight;
        public StoryLine[] lines;
        public StoryChoice[] choices;
        public StoryEcho[] echoes;
    }
    [Serializable] public class EpilogueRule { public string id; public string[] texts; }
    [Serializable] public class CampaignBook
    {
        public ChapterInfo[] chapters;
        public QuestInfo[] quests;
        public StoryEnding[] endings;
        public EpilogueRule[] epilogues;
        public StoryLine[] trusted;
        public MemoryNote[] lore;
        public string[] rescue, medal, wheelNames;
        public string nilo, last, resistance, wheel;
    }

    [Serializable] public class Decision { public string id; public int choice; }
    [Serializable] public class Contact { public string id; public bool later; }
    [Serializable] public class ChapterExit { public int chapter; public string[] text; }
    [Serializable] public class StoryProgress
    {
        public List<Decision> done = new List<Decision>();
        public List<Contact> pending = new List<Contact>();
        public List<ChapterExit> closed = new List<ChapterExit>();
        public int[] bonds = new int[37];
        public int[] votes = new int[4];
    }

    // Las escenas se identifican por su clave estable, nunca por el orden del archivo.
    public sealed class Campaign
    {
        readonly CampaignBook book;
        readonly Dictionary<string, QuestInfo> quests;
        public StoryProgress State { get; private set; }

        public Campaign(CampaignBook data, StoryProgress progress = null)
        {
            book = data;
            quests = data.quests.ToDictionary(q => q.id);
            State = progress ?? new StoryProgress();
        }

        int Pick(string id, int fallback = -1)
        {
            var result = State.done.Find(x => x.id == id);
            return result == null ? fallback : result.choice;
        }

        public QuestInfo[] Available(int chapter)
        {
            if (State.closed.Any(x => x.chapter == chapter)) return Array.Empty<QuestInfo>();
            var remaining = book.quests.Where(q => q.chapter == chapter && Pick(q.id) < 0);
            var main = remaining.FirstOrDefault(q => q.kind == "main");
            return remaining.Where(q => (q.kind != "main" || q == main) &&
                (string.IsNullOrEmpty(q.requires) || Pick(q.requires) >= 0)).ToArray();
        }

        public bool Ready(int chapter)
        {
            return chapter >= 0 && chapter < book.chapters.Length &&
                book.quests.Where(q => q.chapter == chapter && q.kind == "main").All(q => Pick(q.id) >= 0);
        }

        public void See(string id)
        {
            if ((id == "s11" || id == "s12") && Pick(id) < 0 &&
                !State.closed.Any(x => x.chapter == 0) && !State.pending.Any(x => x.id == id))
                State.pending.Add(new Contact { id = id });
        }

        public int Winner()
        {
            int preferred = Pick("m93");
            int highest = State.votes.Max();
            return preferred >= 0 && State.votes[preferred] == highest
                ? preferred : Array.IndexOf(State.votes, highest);
        }

        public StoryLine[] Lines(string id)
        {
            var q = quests[id];
            if (State.pending.Any(p => p.id == id && p.later))
                return new[] { new StoryLine { who = q.who, text = q.resume, face = id == "s11" ? 3 : 2 } };
            var lines = new List<StoryLine>();
            foreach (var echo in q.echoes)
            {
                int choice = Pick(echo.id);
                var text = choice == 0 ? echo.a : choice == 1 ? echo.b : null;
                if (!string.IsNullOrEmpty(text)) lines.Add(new StoryLine { who = echo.who, text = text });
            }
            if (State.bonds[q.who] >= 4)
            {
                var trust = book.trusted.FirstOrDefault(t => t.who == q.who);
                if (trust != null) lines.Add(new StoryLine { who = q.who, text = trust.text, face = 1 });
            }
            if (id == "m93")
            {
                var first = Winner();
                var paths = book.wheelNames.Where((name, i) => State.votes[i] + q.weight >= State.votes[first]);
                lines.Add(new StoryLine {
                    who = 36, text = string.Format(book.wheel, book.wheelNames[first], string.Join(" / ", paths))
                });
            }
            lines.AddRange(q.lines);
            return lines.ToArray();
        }

        public string Choose(string id, int index)
        {
            QuestInfo q;
            if (!quests.TryGetValue(id, out q) || index < 0 || index >= q.choices.Length ||
                !Available(q.chapter).Contains(q)) return null;
            var choice = q.choices[index];
            if (choice.defer)
            {
                See(id);
                State.pending.Find(x => x.id == id).later = true;
                return choice.result;
            }
            State.pending.RemoveAll(x => x.id == id);
            State.done.Add(new Decision { id = id, choice = index });
            State.bonds[q.who] += choice.bond;
            if (choice.vote >= 0) State.votes[choice.vote] += q.weight;
            return id == "m93" && Winner() != index ? book.resistance : choice.result;
        }

        public string[] Close(int chapter)
        {
            var exit = State.closed.Find(x => x.chapter == chapter);
            if (exit != null) return exit.text;
            if (!Ready(chapter)) return Array.Empty<string>();
            string[] text;
            if (chapter == 0)
            {
                foreach (var contact in State.pending)
                {
                    State.done.Add(new Decision { id = contact.id, choice = 1 });
                    State.bonds[quests[contact.id].who] -= 2;
                }
                State.pending.Clear();
                text = new[] { book.rescue[Pick("s11", 2)], book.medal[Pick("s12", 2)] };
            }
            else text = new[] { book.chapters[chapter].departures[Pick("m" + (chapter + 1) + "3")] };
            State.closed.Add(new ChapterExit { chapter = chapter, text = text });
            return text;
        }

        public string[] Epilogue()
        {
            var lines = new List<string>();
            foreach (var rule in book.epilogues)
            {
                int index = Pick(rule.id, 2);
                if (index < rule.texts.Length) lines.Add(rule.texts[index]);
            }
            foreach (var q in book.quests.Where(q => q.step == 2).OrderBy(q => q.chain))
                if (Pick(q.id) >= 0) lines.Add(q.choices[Pick(q.id)].result);
            if (State.bonds[6] >= 4) lines.Add(book.nilo);
            lines.Add(book.last);
            return lines.ToArray();
        }
    }
}
