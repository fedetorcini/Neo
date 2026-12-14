using System;
using System.IO;
using System.Web.Script.Serialization;
using NeoCauce;

// Prueba externa de consola. No copiar tests/ a Unity.
#pragma warning disable 0649
public class FixtureSet
{
    public GrowthCase[] growth;
    public TypeCase[] types;
}
public class GrowthCase
{
    public Member member, result;
    public int xp, bond, learned, required;
    public string item;
    public StatBlock stats;
}
public class TypeCase
{
    public string a, d;
    public int value;
}
#pragma warning restore 0649
public static class Parity
{
    public static void Main()
    {
        JavaScriptSerializer json = new JavaScriptSerializer();
        Roster roster = json.Deserialize<Roster>(File.ReadAllText("units.json"));
        FixtureSet expected = json.Deserialize<FixtureSet>(File.ReadAllText("tests/parity.json"));
        foreach (GrowthCase c in expected.growth)
        {
            Member trained = Growth.Train(c.member, c.xp, c.bond);
            Unit before = Growth.Find(roster, trained.id);
            Member m = Growth.Evolve(before, trained, c.item);
            Unit after = Growth.Find(roster, m.id);
            StatBlock s = Growth.Stats(after, m);
            if (m.id != c.result.id || m.xp != c.result.xp || m.bond != c.result.bond ||
                m.level != c.result.level || s.hp != c.stats.hp || s.attack != c.stats.attack ||
                s.defense != c.stats.defense || s.speed != c.stats.speed ||
                Growth.Learned(after, m).Length != c.learned || Growth.Required(m.level) != c.required)
                throw new Exception("Diferencia de crecimiento en " + before.name);
        }
        foreach (TypeCase c in expected.types)
            if (Growth.Matchup(c.a,c.d) != c.value)
                throw new Exception("Diferencia de tipos en " + c.a + " y " + c.d);
        Console.WriteLine("Paridad comprobada en {0} casos de crecimiento y {1} cruces de tipo.",
            expected.growth.Length, expected.types.Length);
    }
}
