using UnityEngine;

/// <summary>A rock from the landslide; each push advances one cell towards its parking place.</summary>
public sealed class NeoRescueBoulder : NeoPushRock
{
    public NeoDraconiaEncounter encounter;
    protected override bool CanPush(Interactable actor)
    {
        if (encounter == null || encounter.director == null || !encounter.director.Ready ||
            encounter.Playing || encounter.director.Progress.forestClosed || encounter.director.Progress.draconiaRescued) return false;
        var partner = actor.GetComponent<PartnerAI>();
        var motor = actor.GetComponent<NeoGridMotor>();
        var abilities = actor.GetComponent<NeoCreatureAbilities>();
        if (partner == null || partner != encounter.director.loan.creature || !partner.IsDirectlyControlled ||
            motor == null || motor.IsMoving || abilities == null || !abilities.canPushBoulders) return false;
        Vector2Int current = NeoGridBoard.Cell(transform.position);
        Vector2Int remaining = solutionCell - current;
        if (remaining == Vector2Int.zero) return false;
        Vector2Int direction = remaining.x != 0 ? new Vector2Int(remaining.x > 0 ? 1 : -1, 0) : new Vector2Int(0, remaining.y > 0 ? 1 : -1);
        return motor.Cell == current - direction;
    }

    protected override void OnSettled()
    {
        NeoForestAudio.Push();
        encounter.BoulderSettled();
    }
}
