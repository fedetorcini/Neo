using UnityEngine;

public sealed class NeoForestStoryDirector : MonoBehaviour
{
    public Controller controller;
    public PlayerAI human;
    public NeoCreatureLoan loan;
    public NeoDraconiaEncounter encounter;
    public NeoRescueLog practice;
    public NeoArrivalIntro intro;
    public NeoForestStoryProgress Progress { get; private set; }
    public DemoBootstrap Flow { get; private set; }
    public bool Ready => Flow != null && Progress != null;
    public bool Busy => !Ready || controller.GameplayInputLocked || DemoBootstrap.IsPaused ||
        Time.unscaledTime < DemoBootstrap.InputBlockedUntil || (intro != null && intro.IsPlaying);

    private void Awake()
    {
        // Pickups cache the actor in Start, before the menu finishes loading the chapter.
        if (human != null && !human.TryGetComponent<Interactable>(out _))
            human.gameObject.AddComponent<Interactable>();
    }

    public void Initialize(DemoBootstrap flow, NeoForestStoryProgress progress)
    {
        if (Ready) return;
        Flow = flow;
        Progress = progress ?? new NeoForestStoryProgress();
        var motor = human.GetComponent<NeoGridMotor>();
        if (Progress.hasCheckpoint && !motor.board.StaticBlocked(Progress.humanCell))
            motor.Teleport(NeoGridBoard.Center(Progress.humanCell));
        var camera = controller.mainCamera;
        if (camera != null)
        {
            var bounds = motor.board.TerrainBounds;
            camera.levelMin = new Vector2(bounds.xMin, bounds.yMin);
            camera.levelMax = new Vector2(bounds.xMax, bounds.yMax);
            camera.clampToLevel = true;
        }
        NeoForestAudio.Begin(this);
        NeoForestCast.Apply(this);
        loan.Restore();
        encounter.Restore();
        if (practice != null) practice.ResetRock(Progress.practiceSolved);
        RefreshObjective();
    }

    public void Commit()
    {
        if (!Ready) return;
        Progress.humanCell = human.GetComponent<NeoGridMotor>().Cell;
        Progress.hasCheckpoint = true;
        Flow.SaveForestStory(Progress);
        RefreshObjective();
    }

    public void OnRescue()
    {
        if (!Progress.Rescue()) return;
        Commit();
        NeoForestAudio.Rescue();
        encounter.RescueCompleted();
    }

    public void CloseForest()
    {
        if (Busy || Progress.forestClosed) return;
        Flow.ShowStoryChoice("SALIR DEL BOSQUE", "¿Continuar hacia la academia? Las decisiones pendientes de este bosque quedarán cerradas.",
            "Continuar", () => {
                Progress.CloseForest(Flow.MedallionProgress);
                Commit();
                Flow.ShowForestEnding();
            }, "Seguir explorando", null);
    }

    public void RefreshObjective()
    {
        if (!Ready) return;
        Flow.SetObjective(Progress.forestClosed ? "El camino a la academia está abierto." :
            !Progress.creatureLoaned ? "Busca al anciano al noreste. E: hablar." :
            Progress.encounterSeen && !Progress.draconiaRescued ? "Empuja las rocas al norte o vuelve al cruce y toma el puente al oeste." :
            Progress.draconiaRescued ? "Draconia está a salvo. Vuelve al cruce y busca el puente al oeste." :
            !Progress.practiceSolved ? "ESPACIO: controla a Granugo. E: empuja la roca desde la izquierda." :
            "Vuelve al cruce. Al norte está el paso y al oeste, el puente.");
    }
}
