using System;
using UnityEngine;

public enum NeoForestStage { Arrival, Helping, Rescued, Captured, RelayActive, BossDefeated, Complete }

[Serializable]
public sealed class NeoForestProgress
{
    public NeoForestStage stage;
    public string checkpoint = "forest_entry";
    public bool bossCheckpoint;

    public bool IsValid() => Enum.IsDefined(typeof(NeoForestStage), stage) &&
        (checkpoint == "forest_entry" || checkpoint == "forest_rescue" || checkpoint == "forest_capture" ||
         checkpoint == "forest_boss" || checkpoint == "forest_camp") &&
        checkpoint == ExpectedCheckpoint();

    public string ExpectedCheckpoint()
    {
        if (stage >= NeoForestStage.BossDefeated) return "forest_camp";
        if (bossCheckpoint && stage >= NeoForestStage.RelayActive) return "forest_boss";
        if (stage >= NeoForestStage.Captured) return "forest_capture";
        return stage >= NeoForestStage.Rescued ? "forest_rescue" : "forest_entry";
    }
}

/// <summary>Owns only this chapter's progression. Existing board, actors and UI own their behavior.</summary>
public sealed class NeoForestChapter : MonoBehaviour, IDemoEncounterContext
{
    public const string SceneName = "Visual32BosqueDelCauce";
    public NeoGridBoard board;
    public Controller controller;
    public PlayerAI human;
    public PartnerAI machop, pikachu;
    public NeoPushRock rescueRock;
    public DemoBattleEnemy wildPikachu, electrode;
    public Sprite[] pikachuFrames, electrodeFrames;
    public NeoForestInteractable ranger, relay, camp;
    public Vector2Int entryCell, rescueCheckpoint, captureCheckpoint, bossCheckpoint, campCheckpoint;
    public Vector2Int machopStart, pikachuStart;
    public Transform rangerCamp;
    public SpriteRenderer relayLight;
    public NeoForestProgress Progress { get; private set; }
    public bool Initialized { get; private set; }
    public bool CanResetPuzzle => Initialized && Progress.stage < NeoForestStage.Rescued;
    public int TutorialBalls => Progress != null && Progress.stage == NeoForestStage.Rescued ? 1 : 0;
    DemoBootstrap flow;
    Vector3 rangerStart;
    bool dialogue;

    public void Initialize(DemoBootstrap owner, NeoForestProgress saved)
    {
        if (Initialized) return;
        flow = owner;
        Progress = saved ?? new NeoForestProgress();
        if (!Progress.IsValid()) throw new InvalidOperationException("Progreso del bosque incompatible.");
        rangerStart = ranger.transform.position;
        board.navigationTarget = human.transform;
        board.InitializeNavigation();
        wildPikachu.Configure(this, false, "Pikachu", 100, pikachuFrames);
        electrode.Configure(this, true, "Electrode", 180, electrodeFrames);
        rescueRock.Settled += OnRockSettled;
        Initialized = true;
        RestoreCheckpoint();
    }

    void OnDestroy() { if (rescueRock != null) rescueRock.Settled -= OnRockSettled; }

    void Update()
    {
        if (!Initialized || DemoBootstrap.IsPaused || dialogue) return;
        if (Progress.stage == NeoForestStage.RelayActive && !Progress.bossCheckpoint &&
            Vector2.Distance(human.transform.position, NeoGridBoard.Center(bossCheckpoint)) < 3)
        {
            Progress.bossCheckpoint = true;
            Commit();
            flow.ShowToast("Punto seguro guardado. Electrode anuncia sus ataques: ¡mantente en movimiento!");
        }
    }

    public void Interact(NeoForestInteraction interaction, Interactable actor)
    {
        if (!Initialized || dialogue || DemoBootstrap.IsPaused) return;
        if (interaction == NeoForestInteraction.Relay)
        {
            if (Progress.stage < NeoForestStage.Captured) { ShowHint("Primero ayuda al guardabosques y encuentra a Pikachu."); return; }
            if (Progress.stage >= NeoForestStage.RelayActive) { ShowHint("El servicio del refugio ya funciona. Sigue hacia Electrode."); return; }
            var combat = actor.GetComponent<DemoPartnerCombat>();
            var partner = actor.GetComponent<PartnerAI>();
            if (partner == null || !partner.IsDirectlyControlled || combat == null || !combat.CanActivateRelays)
            { ShowHint("Elige a Pikachu con 2 y pulsa E junto al relé."); return; }
            Progress.stage = NeoForestStage.RelayActive;
            UpdatePresentation(); Commit(); RefreshObjective();
            ShowHint("¡Energía restablecida! El refugio podrá recibirnos cuando calmemos a Electrode.");
            return;
        }
        if (actor.GetComponent<PlayerAI>() == null) { ShowHint("ESPACIO: vuelve al humano para hablar."); return; }
        if (interaction == NeoForestInteraction.Camp) { RestAtCamp(); return; }
        if (Progress.stage == NeoForestStage.Arrival)
        {
            Say(new[] { "¡Por aquí! La roca cayó sobre mi equipo. Machop lleva un rato intentando moverla... hacia mí.",
                "Machop te mira y señala el hueco lateral. Quizás, juntos...", "ESPACIO cambia a Machop. Acércate por la izquierda de la roca y pulsa E para empujarla al hueco de la derecha. Tu humano queda a salvo." }, () => {
                    Progress.stage = NeoForestStage.Helping; ActivatePartner(machop, machopStart); Commit(); RefreshObjective();
                });
        }
        else if (Progress.stage == NeoForestStage.Helping)
            Say(new[] { "La fuerza ya la tenemos. ¡Falta la dirección! Empuja la roca al hueco lateral. Si te atascas, Pausa permite reiniciar el rescate." });
        else if (Progress.stage >= NeoForestStage.BossDefeated) RestAtCamp();
        else Say(new[] { Progress.stage < NeoForestStage.Captured ?
            "Vi a un Pikachu alterado en el claro al oeste del río. Cruza el puente. Debilítalo con Machop, vuelve al humano y pulsa E a su lado cuando tenga 25 % de vida o menos." :
            "El puesto eléctrico está junto al mirador del norte. Pikachu puede restablecer su energía; después nos queda Electrode, en el claro del este." });
    }

    void OnRockSettled()
    {
        if (Progress.stage != NeoForestStage.Helping || rescueRock.IsMoving ||
            NeoGridBoard.Cell(rescueRock.transform.position) != rescueRock.solutionCell || board.Blocked(rescueRock.initialCell)) return;
        Progress.stage = NeoForestStage.Rescued;
        Commit(); RefreshObjective();
        Say(new[] { "¡Eso es! Ya puedo recuperar mi equipo. Yo estaba pensando en la fuerza... y vos encontraste el hueco.",
            "Machop se pone a tu lado. Parece que ya decidió con quién quiere viajar.",
            "Llévate esta Poké Ball. Hay un Pikachu asustado en el claro al oeste del río. Clic ataca con tu compañero; esquiva los avisos rojos. La energía se recupera al volver al humano." });
    }

    public PartnerAI GetEnemyTarget()
    {
        if (!Initialized) return null;
        if (controller.Active is PartnerAI active) return active;
        return machop.gameObject.activeInHierarchy ? machop : null;
    }
    public bool CanRunEncounter(DemoBattleEnemy enemy) => Initialized && !dialogue &&
        (enemy == wildPikachu ? Progress.stage == NeoForestStage.Rescued :
         enemy == electrode && Progress.stage == NeoForestStage.RelayActive);
    public void ShowHint(string message) => flow.ShowToast(message);

    public void CapturePikachu(DemoBattleEnemy enemy)
    {
        if (!Initialized || dialogue || DemoBootstrap.IsPaused || enemy != wildPikachu || Progress.stage != NeoForestStage.Rescued) return;
        var motor = human.GetComponent<NeoGridMotor>();
        if (controller.Active != human || motor.IsMoving || Vector2.Distance(human.transform.position, enemy.transform.position) > 1.3f)
        { ShowHint("Vuelve al humano y acércate a Pikachu para lanzar la Poké Ball con E."); return; }
        if (enemy.CurrentHealth > enemy.MaximumHealth * .25f) { ShowHint("Debilita a Pikachu hasta el 25 %."); return; }
        Progress.stage = NeoForestStage.Captured; // Single commit prevents repeated input from granting twice.
        board.Release(wildPikachu);
        wildPikachu.gameObject.SetActive(false);
        ActivatePartner(pikachu, FindSafeCell(motor.Cell, 2));
        Commit(); RefreshObjective();
        dialogue = true; // The capture sequence blocks input until its dialogue takes over.
        flow.ShowCapture("Pikachu", "Puede activar relés eléctricos con E.", pikachuFrames, () => Say(new[] {
            "Pikachu sale de la Poké Ball, te mira... y sacude una chispa de la nariz de Machop.",
            "Ahora sois un equipo de tres. 1 elige a Machop; 2 elige a Pikachu. Con Pikachu, pulsa E junto al relé del mirador norte para restablecer el refugio." }));
    }

    public void BossDefeated(DemoBattleEnemy enemy)
    {
        if (enemy != electrode || Progress.stage != NeoForestStage.RelayActive) return;
        board.Release(electrode);
        Progress.stage = NeoForestStage.BossDefeated;
        UpdatePresentation(); Commit(); RefreshObjective();
        ShowHint("¡Electrode se ha calmado! Reúnete con el guardabosques en el punto de descanso.");
    }

    void RestAtCamp()
    {
        if (Progress.stage < NeoForestStage.BossDefeated) { ShowHint("El refugio espera: ayuda a Machop, encuentra a Pikachu y calma a Electrode."); return; }
        RestoreParty();
        if (Progress.stage == NeoForestStage.Complete) { ShowHint("Equipo recuperado. El bosque está a salvo; tu avance ya está guardado."); return; }
        Progress.stage = NeoForestStage.Complete; Commit(); RefreshObjective();
        Say(new[] { "Cuando llegaste, ninguno de los dos sabía por dónde empezar. Ahora mira lo que hicisteis juntos.",
            "Machop intenta posar como un héroe. Pikachu lo imita... hasta que los dos pierden el equilibrio.",
            "Habrá tiempo para entrenar. Esas descargas no empezaron solas. Mañana iremos a averiguar de dónde vinieron.",
            "Capítulo completado · Equipo recuperado · Progreso guardado" });
    }

    void Say(string[] lines, Action completed = null)
    {
        dialogue = true;
        flow.ShowRoomDialogue(lines, () => { dialogue = false; completed?.Invoke(); RefreshObjective(); });
    }
    void Commit()
    {
        Progress.checkpoint = Progress.ExpectedCheckpoint();
        flow.SaveForest(Progress);
    }
    public void RefreshObjective()
    {
        if (flow == null || Progress == null) return;
        string[] objectives = {
            "WASD: acércate al guardabosques y pulsa E. Busca la roca junto al sendero sur.",
            "ESPACIO: controla a Machop. Empuja la roca desde la izquierda al hueco derecho con E.",
            "Cruza el puente hacia el claro oeste. Debilita a Pikachu al 25 %; humano + E para capturarlo.",
            "Sube por las escaleras del oeste al mirador norte. Pikachu + E activa el relé.",
            "Cruza hacia el claro del este y calma a Electrode. Esquiva los avisos rojos.",
            "Habla con el guardabosques en el punto de descanso del claro este.",
            "¡Primera aventura completada! Puedes explorar o descansar con el guardabosques."
        };
        flow.SetObjective(objectives[(int)Progress.stage]);
    }
    public void ResetPuzzle()
    {
        if (!CanResetPuzzle) return;
        RestoreCheckpoint();
    }
    public void RestoreCheckpoint()
    {
        board.Release(wildPikachu); board.Release(electrode);
        controller.CancelPendingControl();
        Vector2Int cell = Progress.checkpoint == "forest_camp" ? campCheckpoint :
            Progress.checkpoint == "forest_boss" ? bossCheckpoint :
            Progress.checkpoint == "forest_capture" ? captureCheckpoint :
            Progress.checkpoint == "forest_rescue" ? rescueCheckpoint : entryCell;
        human.GetComponent<NeoGridMotor>().Teleport(NeoGridBoard.Center(cell));
        rescueRock.ResetRock(Progress.stage >= NeoForestStage.Rescued);
        if (Progress.stage >= NeoForestStage.Helping) ActivatePartner(machop, Progress.stage < NeoForestStage.Rescued ? machopStart : FindSafeCell(cell, 1));
        else
        {
            // Visible collaborator before joining; no follow AI or player control yet.
            machop.gameObject.SetActive(true); machop.enabled = false;
            var motor = machop.GetComponent<NeoGridMotor>();
            motor.StopFollowing(); motor.Teleport(NeoGridBoard.Center(machopStart));
        }
        if (Progress.stage >= NeoForestStage.Captured) ActivatePartner(pikachu, FindSafeCell(cell, 2));
        else pikachu.gameObject.SetActive(false);
        wildPikachu.gameObject.SetActive(Progress.stage < NeoForestStage.Captured);
        wildPikachu.ResetEncounter();
        electrode.gameObject.SetActive(Progress.stage < NeoForestStage.BossDefeated);
        electrode.ResetEncounter();
        if (wildPikachu.gameObject.activeSelf) board.Reserve(NeoGridBoard.Cell(wildPikachu.transform.position), wildPikachu);
        if (electrode.gameObject.activeSelf) board.Reserve(NeoGridBoard.Cell(electrode.transform.position), electrode);
        foreach (var projectile in FindObjectsByType<DemoProjectile>(FindObjectsSortMode.None)) Destroy(projectile.gameObject);
        RestoreParty(); UpdatePresentation(); RefreshObjective();
    }
    void ActivatePartner(PartnerAI partner, Vector2Int cell)
    {
        partner.gameObject.SetActive(true);
        partner.enabled = true;
        partner.master = human.transform;
        partner.GetComponent<NeoGridMotor>().Teleport(NeoGridBoard.Center(cell));
        partner.Release(); controller.RegisterPartner(partner);
    }
    void RestoreParty()
    {
        foreach (var partner in new[] { machop, pikachu })
        { partner.RestoreEnergy(); partner.GetComponent<BasicCombatScript>().RestoreHealth(); }
    }
    Vector2Int FindSafeCell(Vector2Int center, int preference)
    {
        for (int r = 1; r <= 8; r++) for (int i = 0; i < 4 * r; i++)
        {
            int n = (i + preference) % (4 * r);
            Vector2Int p = n < r ? new Vector2Int(n, r - n) : n < 2 * r ? new Vector2Int(2*r-n, r-n) :
                n < 3*r ? new Vector2Int(2*r-n,n-3*r) : new Vector2Int(n-4*r,n-3*r);
            var c = center + p;
            if (!board.CanEnter(c, this) || c == human.GetComponent<NeoGridMotor>().Cell) continue;
            bool occupied = false;
            foreach (var actor in board.actors) if (actor != null && actor.gameObject.activeInHierarchy)
                foreach (var held in actor.CellsAt(actor.Cell)) occupied |= held == c;
            if (!occupied) return c;
        }
        throw new InvalidOperationException("No hay posición segura para el compañero.");
    }
    void UpdatePresentation()
    {
        if (relayLight != null) relayLight.color = Progress.stage >= NeoForestStage.RelayActive ? new Color(.3f, 1, .6f) : new Color(.55f,.6f,.65f);
        ranger.transform.position = Progress.stage >= NeoForestStage.BossDefeated ? rangerCamp.position : rangerStart;
    }
}
