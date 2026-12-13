using UnityEngine;

/// <summary>Collect by stepping onto its cell, or by interacting nearby.</summary>
[DefaultExecutionOrder(200)]
[DisallowMultipleComponent]
[AddComponentMenu("Neo/Historia/Medallon perdido")]
public sealed class NeoMedallionPickup : Interactable
{
    public bool collectOnStep = true;
    public string heading = "PENSAMIENTO";
    [TextArea(2, 5)] public string[] discoveryLines = {
        "Oh, un medallón. Qué bonito... Parece que tiene bastante valor.",
        "Alguien debe haberlo perdido. Lo guardaré por si encuentro a su dueño."
    };
    [TextArea(2, 5)] public string[] knownOwnerLines = {
        "Un medallón... ¿Será el colgante que perdió el anciano?",
        "Será mejor que se lo lleve. Debe estar buscándolo."
    };

    private PlayerAI player;
    private NeoGridMotor playerMotor;
    private Interactable playerActor;
    private Controller controller;
    private DemoBootstrap flow;

    private void Start()
    {
        player = FindAnyObjectByType<PlayerAI>();
        if (player != null)
        {
            playerMotor = player.GetComponent<NeoGridMotor>();
            playerActor = player.GetComponent<Interactable>();
        }
        controller = FindAnyObjectByType<Controller>();
    }

    private void Update()
    {
        if (flow == null) flow = FindAnyObjectByType<DemoBootstrap>();
        if (flow == null) return;
        if (flow.MedallionProgress.Collected)
        {
            gameObject.SetActive(false);
            return;
        }
        if (!collectOnStep || player == null) return;
        if (playerMotor != null && !playerMotor.IsMoving && playerMotor.Cell == NeoGridBoard.Cell(transform.position))
        {
            if (playerActor == null) playerActor = player.GetComponent<Interactable>();
            Interact(playerActor);
        }
    }

    public override void Interact(Interactable actor)
    {
        if (actor == null || actor.GetComponent<PlayerAI>() == null ||
            DemoBootstrap.IsPaused || Time.unscaledTime < DemoBootstrap.InputBlockedUntil) return;
        if (controller == null) controller = FindAnyObjectByType<Controller>();
        if (controller == null || controller.Active == null ||
            controller.Active.gameObject != actor.gameObject || controller.GameplayInputLocked) return;
        var motor = actor.GetComponent<NeoGridMotor>();
        if (motor == null || motor.IsMoving ||
            Vector2.Distance(actor.transform.position, transform.position) > 1.3f) return;
        if (flow == null) flow = FindAnyObjectByType<DemoBootstrap>();
        if (flow == null) return;
        var lines = flow.MedallionProgress.Accepted ? knownOwnerLines : discoveryLines;
        if (lines == null || lines.Length == 0 || !flow.TryCollectMedallion()) return;
        // The persistent UI owns the dialogue, so hiding this pickup cannot cancel it.
        gameObject.SetActive(false);
        flow.ShowRoomDialogue(lines, null, heading);
    }
}
