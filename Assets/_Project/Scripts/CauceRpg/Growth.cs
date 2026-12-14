using System;
using System.Collections.Generic;

namespace NeoCauce
{
    public static class Growth
    {
        public const int MaxLevel = 60;

        public static Unit Find(Roster roster, int id)
        {
            return Array.Find(roster.units, entry => entry.id == id);
        }

        public static int Required(int level)
        {
            return level >= MaxLevel ? 0 : 40 + 5 * Math.Max(1, level);
        }

        public static Member Create(int id, int level = 1, int bond = 0, int xp = 0)
        {
            level = Math.Max(1, Math.Min(MaxLevel, level));
            xp = Math.Max(0, xp);
            while (level < MaxLevel && xp >= Required(level))
            {
                xp -= Required(level);
                level++;
            }
            return new Member { id = id, level = level, bond = Math.Max(0, Math.Min(100, bond)),
                xp = level == MaxLevel ? 0 : xp };
        }

        public static Member Train(Member member, int xp, int bond = 0)
        {
            return Create(member.id, member.level, member.bond + Math.Max(0, Math.Min(100, bond)),
                (int)Math.Min(int.MaxValue, (long)member.xp + Math.Max(0, xp)));
        }

        public static bool CanEvolve(Unit unit, Member member, string item = "")
        {
            return unit != null && unit.id == member.id && unit.evolves > 0 &&
                member.level >= unit.evolutionLevel &&
                (string.IsNullOrEmpty(unit.evolutionItem) || unit.evolutionItem == item);
        }

        public static Member Evolve(Unit unit, Member member, string item = "")
        {
            return new Member { id = CanEvolve(unit, member, item) ? unit.evolves : member.id,
                level = member.level, bond = member.bond, xp = member.xp };
        }

        public static StatBlock Stats(Unit unit, Member member)
        {
            int level = Math.Max(1, Math.Min(MaxLevel, member.level));
            int factor = (100 + (level - 1) * 10 / 3) * (100 + Math.Max(0, Math.Min(100, member.bond)) / 10);
            return new StatBlock {
                hp = (unit.hp * factor + 5000) / 10000,
                attack = (unit.attack * factor + 5000) / 10000,
                defense = (unit.defense * factor + 5000) / 10000,
                speed = (unit.speed * factor + 5000) / 10000
            };
        }

        public static Skill[] Learned(Unit unit, Member member)
        {
            return Array.FindAll(unit.skills, skill => skill.level <= member.level);
        }

        private static readonly Dictionary<string, string> Advantages = new Dictionary<string, string>
        {
            {"Planta","Agua Roca Tierra"}, {"Agua","Fuego Tierra Roca"}, {"Fuego","Planta Hielo Bicho"},
            {"Roca","Fuego Volador Bicho"}, {"Bicho","Planta Psíquico Siniestro"}, {"Lucha","Acero Normal Roca"},
            {"Volador","Lucha Planta Bicho"}, {"Hielo","Volador Fantasma Tierra"}, {"Tierra","Eléctrico Acero Veneno"},
            {"Eléctrico","Agua Volador Acero"}, {"Acero","Hielo Hada Normal"}, {"Hada","Dragón Lucha Siniestro"},
            {"Dragón","Fuego Agua Eléctrico"}, {"Normal","Fantasma Hada Eléctrico"}, {"Fantasma","Psíquico Dragón Veneno"},
            {"Psíquico","Veneno Lucha Normal"}, {"Veneno","Hada Hielo Siniestro"}, {"Siniestro","Fantasma Psíquico Dragón"}
        };

        private static bool Strong(string a, string d)
        {
            string targets;
            return Advantages.TryGetValue(a, out targets) && Array.IndexOf(targets.Split(' '), d) >= 0;
        }

        public static int Matchup(string attackerType, string defenderType)
        {
            int score = 0;
            string[] defense = defenderType.Split('/');
            foreach (string attacker in attackerType.Split('/'))
            foreach (string defender in defense)
            {
                if (Strong(attacker.Trim(), defender.Trim())) score++;
                if (Strong(defender.Trim(), attacker.Trim())) score--;
            }
            return score > 0 ? 125 : score < 0 ? 80 : 100;
        }
    }
}
