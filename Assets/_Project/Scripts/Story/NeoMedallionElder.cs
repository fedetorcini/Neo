using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

[DisallowMultipleComponent]
[AddComponentMenu("Neo/Historia/Anciano del colgante")]
public sealed class NeoMedallionElder : Interactable
{
    public string heading = "ANCIANO";
    [TextArea(2, 5)] public string[] greeting = {
        "¡Ah, hola, joven! ¿Vas hacia la academia? ¡Fantástico!",
        "Hace un rato pasó una jovencita por aquí. También se dirigía a la academia."
    };
    [TextArea(2, 5)] public string[] request = {
        "Oye, ya que estás recorriendo el bosque... He perdido un colgante que es muy importante para mí.",
        "Si lo encuentras, ¿podrías traérmelo? Te daré una recompensa."
    };
    [TextArea(2, 5)] public string[] waiting = {
        "¿Has visto mi colgante por el bosque? Es un medallón dorado con una piedra verde."
    };
    [TextArea(2, 5)] public string[] returning = {
        "¡Mi colgante! ¡Lo has encontrado! Pensé que no volvería a verlo.",
        "Significa mucho para mí, joven. Muchas gracias por devolvérmelo."
    };
    [TextArea(2, 5)] public string[] completed = {
        "Gracias de nuevo por el colgante. ¡Buen viaje a la academia, joven!"
    };

    [Header("Recompensa configurable")]
    [Tooltip("Se ejecuta una sola vez, al terminar el diálogo de devolución. Asigna aquí tu futura recompensa.")]
    public UnityEvent onReward = new UnityEvent();

    [Header("Mirar al jugador")]
    public SpriteRenderer visual;
    public Sprite idleFront;
    public Sprite idleBack;
    public Sprite idleSide;

    private bool speaking;
    private Controller controller;
    public NeoCreatureLoan creatureLoan;
    [TextArea(2, 5)] public string[] riverHint = {
        "¿Vas hacia la academia? Sigue el río corriente arriba. El sendero da muchas vueltas, pero el agua te llevará hasta allí."
    };

    public override void Interact(Interactable actor)
    {
        if (speaking || actor == null || actor.GetComponent<PlayerAI>() == null ||
            DemoBootstrap.IsPaused || Time.unscaledTime < DemoBootstrap.InputBlockedUntil) return;
        if (controller == null) controller = FindAnyObjectByType<Controller>();
        if (controller == null || controller.Active == null ||
            controller.Active.gameObject != actor.gameObject || controller.GameplayInputLocked) return;
        var motor = actor.GetComponent<NeoGridMotor>();
        if (motor == null || motor.IsMoving ||
            Vector2.Distance(actor.transform.position, transform.position) > 1.3f) return;
        var flow = FindAnyObjectByType<DemoBootstrap>();
        if (flow == null) return;

        if (creatureLoan != null && creatureLoan.director.Ready && !creatureLoan.director.Progress.creatureLoaned)
        {
            creatureLoan.Offer();
            return;
        }
        var story = creatureLoan != null ? creatureLoan.director : null;
        if (flow.MedallionProgress.HasMedallion && (story == null || !story.Progress.forestClosed))
        {
            speaking = true;
            flow.AcceptMedallionQuest(); // Recognition establishes that the owner is known.
            flow.ShowStoryChoice(heading, "Ese es mi colgante... ¿Lo has encontrado?", "Devolver el colgante", () => {
                // Commit the explicit choice before revealing the exclusive information.
                if (flow.TryReturnMedallion()) { onReward?.Invoke(); if (story != null) story.Commit(); }
                var thanks = new List<string>();
                AddLines(thanks, returning);
                AddLines(thanks, riverHint);
                flow.ShowRoomDialogue(thanks.ToArray(), () => {
                    speaking = false;
                }, heading);
            }, "Conservar por ahora", () => speaking = false);
            return;
        }

        NeoMedallionProgress progress = flow.MedallionProgress;
        var lines = new List<string>();
        if (progress.Returned) { AddLines(lines, completed); AddLines(lines, riverHint); }
        else
        {
            if (!progress.Accepted) AddLines(lines, greeting);
            AddLines(lines, progress.Accepted ? waiting : request);
        }
        if (lines.Count == 0) return;
        speaking = true;
        motor.FaceTowards(transform.position);
        FaceTowards(actor.transform.position);
        flow.ShowRoomDialogue(lines.ToArray(), () => {
            if (!progress.Returned) flow.AcceptMedallionQuest();
            if (this != null) speaking = false;
        }, heading);
    }

    private static void AddLines(List<string> target, string[] source)
    {
        if (source == null) return;
        foreach (string line in source)
            if (!string.IsNullOrWhiteSpace(line)) target.Add(line);
    }

    private void FaceTowards(Vector3 target)
    {
        if (visual == null) return;
        Vector3 direction = target - transform.position;
        Sprite pose;
        if (Mathf.Abs(direction.x) > Mathf.Abs(direction.y))
        {
            pose = idleSide;
            visual.flipX = direction.x > 0;
        }
        else
        {
            pose = direction.y > 0 ? idleBack : idleFront;
            visual.flipX = false;
        }
        if (pose != null) visual.sprite = pose;
    }
}
