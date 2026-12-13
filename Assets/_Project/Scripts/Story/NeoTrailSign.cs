using UnityEngine;

/// <summary>A readable trail sign, independent of the chapter's mission state.</summary>
public sealed class NeoTrailSign : Interactable
{
    public string heading = "CARTEL";
    [TextArea(2, 5)] public string[] lines;
    private bool reading;

    public override void Interact(Interactable actor)
    {
        if (actor == null || actor.GetComponent<PlayerAI>() == null || reading ||
            DemoBootstrap.IsPaused || Time.unscaledTime < DemoBootstrap.InputBlockedUntil) return;
        var motor = actor.GetComponent<NeoGridMotor>();
        if (motor == null || motor.IsMoving ||
            Vector2.Distance(actor.transform.position, transform.position) > 1.3f ||
            lines == null || lines.Length == 0) return;
        var flow = FindAnyObjectByType<DemoBootstrap>();
        if (flow == null)
        {
            Debug.LogWarning("El cartel necesita la interfaz de dialogos del gameplay.", this);
            return;
        }
        reading = true;
        flow.ShowRoomDialogue(lines, () => { if (this != null) reading = false; }, heading);
    }
}
