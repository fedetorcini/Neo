using System;
using System.Collections.Generic;
using UnityEngine;

public static class NeoForestEndingValidation
{
    public static string Validate()
    {
        var passed = new List<string>();
        void Check(bool condition, string name)
        {
            if (!condition) throw new InvalidOperationException("Final del bosque: " + name);
            passed.Add(name);
        }

        // Nine combinations cover unseen/failed/rescued encounters against unknown,
        // known but kept, and returned medallions.
        for (int rescueCase = 0; rescueCase < 3; rescueCase++)
        for (int medallionCase = 0; medallionCase < 3; medallionCase++)
        {
            var story = new NeoForestStoryProgress();
            var medallion = new NeoMedallionProgress();
            if (rescueCase > 0) story.encounterSeen = true;
            if (rescueCase == 2) Check(story.Rescue(), "Rescate positivo antes del cierre");
            if (medallionCase > 0) medallion.TryCollect();
            if (medallionCase > 0) medallion.Accept();
            if (medallionCase == 2) medallion.TryReturn();
            story.CloseForest(medallion);
            Check(story.forestClosed, $"Cierre {rescueCase}/{medallionCase}");
            Check(story.rescueDecision == (rescueCase == 0 ? NeoStoryDecision.Pending : rescueCase == 1 ? NeoStoryDecision.Negative : NeoStoryDecision.Positive), $"Decisión rescate {rescueCase}/{medallionCase}");
            Check(story.medallionDecision == (medallionCase == 2 ? NeoStoryDecision.Positive : medallionCase == 1 ? NeoStoryDecision.Negative : NeoStoryDecision.Pending), $"Decisión medallón {rescueCase}/{medallionCase}");
            Check(!string.IsNullOrWhiteSpace(NeoForestScript.Rescue(story.rescueDecision)) && !string.IsNullOrWhiteSpace(NeoForestScript.Medallion(story.medallionDecision)), "Epílogo completo");
            Check(story.IsValid, $"Validez {rescueCase}/{medallionCase}");

            string storyJson = JsonUtility.ToJson(story);
            string medalJson = JsonUtility.ToJson(medallion);
            var restoredStory = JsonUtility.FromJson<NeoForestStoryProgress>(storyJson);
            var restoredMedallion = JsonUtility.FromJson<NeoMedallionProgress>(medalJson);
            Check(restoredStory.IsValid && restoredMedallion.IsValid && restoredStory.forestClosed, $"Continuar tras guardar {rescueCase}/{medallionCase}");
            var rescueDecision = restoredStory.rescueDecision;
            var medalDecision = restoredStory.medallionDecision;
            restoredStory.CloseForest(restoredMedallion);
            restoredStory.ReturnedMedallion();
            Check(!restoredStory.Rescue() && restoredStory.rescueDecision == rescueDecision && restoredStory.medallionDecision == medalDecision, $"Cierre inmutable restaurado {rescueCase}/{medallionCase}");
        }

        // Collecting before asking and asking before collecting must both permit one return.
        var collectFirst = new NeoMedallionProgress();
        collectFirst.TryCollect(); collectFirst.Accept();
        var askFirst = new NeoMedallionProgress();
        askFirst.Accept(); askFirst.TryCollect();
        Check(collectFirst.HasMedallion && askFirst.HasMedallion, "Orden recoger/pedir equivalente");
        Check(collectFirst.TryReturn() && askFirst.TryReturn(), "Devolución recompensa habilitada");
        Check(!collectFirst.TryReturn() && !askFirst.TryReturn(), "Devolución y recompensa únicas");
        Check(collectFirst.IsValid && askFirst.IsValid && collectFirst.Returned && askFirst.Returned, "Devolución persistente válida");

        // A return made before leaving remains positive; a post-close return cannot rewrite it.
        var returned = new NeoMedallionProgress();
        returned.Accept(); returned.TryCollect(); returned.TryReturn();
        var returnedStory = new NeoForestStoryProgress();
        returnedStory.ReturnedMedallion();
        returnedStory.CloseForest(returned);
        Check(returnedStory.medallionDecision == NeoStoryDecision.Positive, "Devolución previa queda positiva");
        var closedJson = JsonUtility.ToJson(returnedStory);
        var continued = JsonUtility.FromJson<NeoForestStoryProgress>(closedJson);
        continued.ReturnedMedallion();
        continued.CloseForest(new NeoMedallionProgress());
        Check(continued.medallionDecision == NeoStoryDecision.Positive && continued.IsValid, "Continuar no altera decisión positiva");

        return JsonUtility.ToJson(new Report { count = passed.Count, passed = passed.ToArray() }, true);
    }

    [Serializable]
    private sealed class Report { public int count; public string[] passed; }
}
