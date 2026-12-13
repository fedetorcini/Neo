using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public static class NeoForestStoryValidation
{
    [MenuItem("Neo/Historia/Validar prototipo del bosque")]
    public static void Run() => Debug.Log(Validate());

    public static string Validate()
    {
        var passed = new List<string>();
        void Check(bool condition, string name)
        {
            if (!condition) throw new InvalidOperationException("Historia: " + name);
            passed.Add(name);
        }
        var p = new NeoForestStoryProgress();
        Check(p.IsValid && p.rescueDecision == NeoStoryDecision.Pending, "Progreso nuevo pendiente");
        Check(!p.Rescue(), "No rescatar sin conocer el encuentro");
        p.encounterSeen = true;
        Check(p.Rescue(), "Rescate positivo");
        Check(!p.Rescue(), "Rescate único");
        p.ReturnedMedallion();
        Check(p.medallionDecision == NeoStoryDecision.Positive, "Devolución positiva");
        p.CloseForest(new NeoMedallionProgress());
        Check(p.rescueDecision == NeoStoryDecision.Positive && p.medallionDecision == NeoStoryDecision.Positive, "Conservar decisiones positivas al salir");
        p = new NeoForestStoryProgress(); p.CloseForest(new NeoMedallionProgress());
        Check(p.rescueDecision == NeoStoryDecision.Pending && p.medallionDecision == NeoStoryDecision.Pending, "Desconocimiento no penaliza");
        var medallion = new NeoMedallionProgress(); medallion.TryCollect();
        p = new NeoForestStoryProgress(); p.CloseForest(medallion);
        Check(p.medallionDecision == NeoStoryDecision.Pending, "Dueño desconocido no penaliza");
        medallion.Accept();
        p = new NeoForestStoryProgress { encounterSeen = true }; p.CloseForest(medallion);
        Check(p.rescueDecision == NeoStoryDecision.Negative && p.medallionDecision == NeoStoryDecision.Negative, "Abandono y conservación conocidos negativos");
        Check(!p.Rescue(), "Decisiones cerradas no se reescriben");
        p.ReturnedMedallion();
        Check(p.medallionDecision == NeoStoryDecision.Negative, "Devolución tardía no reescribe cierre");
        var restored = JsonUtility.FromJson<NeoForestStoryProgress>(JsonUtility.ToJson(p));
        Check(restored.IsValid && restored.forestClosed && restored.rescueDecision == p.rescueDecision, "Persistencia de decisiones");
        Check(JsonUtility.FromJson<NeoForestStoryProgress>("{}").IsValid, "Campos ausentes compatibles");
        var d = UnityEngine.Object.FindAnyObjectByType<NeoForestStoryDirector>();
        Check(d != null && d.controller != null && d.human != null && d.intro != null, "Referencias del director");
        Check(d.loan != null && d.loan.creature != null && d.loan.spawnPoint != null, "Referencias del préstamo");
        Check(d.loan.creature.GetComponent<NeoCreatureAbilities>().canPushLogs, "Capacidad explícita de empuje");
        Check(d.encounter.draconia.GetComponent<PartnerAI>() == null && d.encounter.rivalCreature.GetComponent<PartnerAI>() == null, "Rival y criatura no controlables");
        var obstacles = new List<NeoPushRock> { d.practice };
        if (d.encounter.log != null) obstacles.Add(d.encounter.log);
        foreach (var rock in d.encounter.boulders) obstacles.Add(rock);
        foreach (var log in obstacles)
        {
            Check(log != null && log.board != null && log.GetComponent<Collider2D>() != null, "Obstáculo conectado: " + log.name);
            foreach (var c in log.CellsAt(log.initialCell)) Check(!log.board.StaticBlocked(c), "Origen transitable " + c);
            foreach (var c in log.CellsAt(log.solutionCell)) Check(!log.board.StaticBlocked(c), "Destino transitable " + c);
        }
        if (d.encounter.boulders.Length > 0)
        {
            Check(d.loan.creature.GetComponent<NeoCreatureAbilities>().canPushBoulders, "Capacidad explícita para piedras");
            Check(d.encounter.treeBarrier != null && d.encounter.additionalFallingTrees.Length == 1, "Dos árboles y barrera norte conectados");
            foreach (var rock in d.encounter.boulders)
            {
                Check(rock.encounter == d.encounter, "Piedra conectada al rescate");
                for(int y=rock.initialCell.y;y<=rock.solutionCell.y;y++)
                    Check(!rock.board.StaticBlocked(new Vector2Int(rock.initialCell.x,y)), "Línea de empuje transitable " + rock.initialCell.x + "," + y);
            }
        }
        var chapter = UnityEngine.Object.FindAnyObjectByType<NeoForestChapter>();
        Check(chapter == null || !chapter.enabled, "Capítulo anterior inactivo");
        return JsonUtility.ToJson(new Report { count = passed.Count, passed = passed.ToArray() }, true);
    }
    [Serializable] class Report { public int count; public string[] passed; }
}
