/// <summary>Fallen trees form a fixed barrier; only the landslide's rocks can be pushed.</summary>
public sealed class NeoEncounterBarrier : NeoPushRock
{
    protected override bool CanPush(Interactable actor) => false;
}
