using System;
using UnityEngine;

public enum NeoStoryDecision { Pending, Positive, Negative }

[Serializable]
public sealed class NeoForestStoryProgress
{
    public bool creatureLoaned;
    public bool encounterSeen;
    public bool draconiaRescued;
    public bool practiceSolved;
    public bool forestClosed;
    public NeoStoryDecision rescueDecision;
    public NeoStoryDecision medallionDecision;
    public bool hasCheckpoint;
    public Vector2Int humanCell;
    public Vector2Int[] rescueBoulderCells = Array.Empty<Vector2Int>();

    public bool IsValid => Enum.IsDefined(typeof(NeoStoryDecision), rescueDecision) &&
        Enum.IsDefined(typeof(NeoStoryDecision), medallionDecision) &&
        (!draconiaRescued || (encounterSeen && rescueDecision == NeoStoryDecision.Positive)) &&
        (rescueDecision != NeoStoryDecision.Positive || draconiaRescued) &&
        (forestClosed || (rescueDecision != NeoStoryDecision.Negative && medallionDecision != NeoStoryDecision.Negative));

    public bool Rescue()
    {
        if (forestClosed || draconiaRescued || !encounterSeen) return false;
        draconiaRescued = true;
        rescueDecision = NeoStoryDecision.Positive;
        return true;
    }

    public void ReturnedMedallion()
    {
        if (!forestClosed) medallionDecision = NeoStoryDecision.Positive;
    }

    public void CloseForest(NeoMedallionProgress medallion)
    {
        if (forestClosed) return;
        if (encounterSeen && !draconiaRescued) rescueDecision = NeoStoryDecision.Negative;
        if (medallion.Returned) medallionDecision = NeoStoryDecision.Positive;
        else if (medallion.Accepted && medallion.HasMedallion) medallionDecision = NeoStoryDecision.Negative;
        forestClosed = true;
    }
}
