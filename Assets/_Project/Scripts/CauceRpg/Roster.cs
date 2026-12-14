using System;

namespace NeoCauce
{
    // Campos públicos para JsonUtility. Los identificadores de especie van del 1 al 150.
    [Serializable]
    public class Roster
    {
        public Unit[] units;
    }

    [Serializable]
    public class Unit
    {
        public int id, hp, attack, defense, speed, evolves, evolutionLevel;
        public string name, type, role, evolutionItem;
        public Skill[] skills;
        public Passive passive;
        public FieldSkill field;
    }

    [Serializable]
    public class Skill
    {
        public string name, effect, description;
        public int power, cost, range, cooldown, level;
    }

    [Serializable]
    public class Passive
    {
        public string name, effect, description;
        public int power;
    }

    [Serializable]
    public class FieldSkill
    {
        public string name, effect, description;
    }

    [Serializable]
    public class Member
    {
        public int id, level, bond, xp;
    }

    [Serializable]
    public class StatBlock
    {
        public int hp, attack, defense, speed;
    }
}
