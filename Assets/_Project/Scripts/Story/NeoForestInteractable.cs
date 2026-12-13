using UnityEngine;

public enum NeoForestInteraction { Ranger, Machop, Relay, Camp }

/// <summary>Scene-authored mission props; they do not rebuild or repaint the environment.</summary>
public sealed class NeoForestInteractable : Interactable
{
    public NeoForestChapter chapter;
    public NeoForestInteraction interaction;

    public override void Interact(Interactable actor)
    {
        if (chapter == null || actor == null || DemoBootstrap.IsPaused ||
            Time.unscaledTime < DemoBootstrap.InputBlockedUntil) return;
        var motor = actor.GetComponent<NeoGridMotor>();
        if (motor == null || motor.IsMoving || Vector2.Distance(actor.transform.position, transform.position) > 1.3f) return;
        chapter.Interact(interaction, actor);
    }
}
