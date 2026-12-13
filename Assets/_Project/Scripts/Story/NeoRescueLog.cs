using UnityEngine;

public sealed class NeoRescueLog : NeoPushRock
{
    public NeoForestStoryDirector director;
    public bool practiceOnly;
    protected override bool CanPush(Interactable actor)
    {
        var partner = actor.GetComponent<PartnerAI>();
        var motor = actor.GetComponent<NeoGridMotor>();
        Vector2Int origin = NeoGridBoard.Cell(transform.position);
        if (origin == solutionCell || motor == null) return false;
        Vector2Int direction = solutionCell - initialCell;
        bool correctSide = direction.x > 0 ? motor.Cell.x == origin.x - 1 :
            direction.x < 0 ? motor.Cell.x == origin.x + Mathf.Max(1, footprint.x) :
            direction.y > 0 ? motor.Cell.y == origin.y - 1 : motor.Cell.y == origin.y + Mathf.Max(1, footprint.y);
        if (!correctSide) return false;
        return director != null && director.Ready && !director.Progress.forestClosed &&
            partner != null && partner == director.loan.creature && partner.IsDirectlyControlled &&
            actor.GetComponent<NeoCreatureAbilities>()?.canPushLogs == true;
    }
    protected override void OnSettled()
    {
        if (NeoGridBoard.Cell(transform.position) != solutionCell) return;
        if (practiceOnly)
        {
            if (director.Progress.practiceSolved) return;
            NeoForestAudio.Push();
            director.Progress.practiceSolved = true;
            director.Commit();
            director.Flow.ShowToast("¡Eso es! ESPACIO para volver al humano.");
        }
        else director.OnRescue();
    }
}
