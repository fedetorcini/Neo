using System.Collections;
using UnityEngine;
using UnityEngine.Events;

/// <summary>Scene-authored arrival, started by the gameplay flow after map initialization.</summary>
public sealed class NeoArrivalIntro : MonoBehaviour
{
    [System.Serializable]
    public sealed class WalkingStep
    {
        public Transform playerPoint;
        public Transform rangerPoint;
    }

    [Header("Personajes")]
    [SerializeField] private Controller controller;
    [SerializeField] private NeoGridMotor player;
    [SerializeField] private NeoGridMotor ranger;

    [Header("Despertar del ensueno")]
    [Min(0)] [SerializeField] private float flashHoldDuration = .08f;
    [Min(0)] [SerializeField] private float flashFadeDuration = .35f;

    [Header("Conversacion antes de caminar")]
    [TextArea(2, 5)]
    [SerializeField] private string[] openingDialogue = {
        "Oye… ¡chico! ¿Me estás prestando atención?",
        "Tienes que concentrarte más en lo que estás haciendo.",
        "Como te decía, tenía que acompañarte hasta la academia, pero no voy a poder. Me necesitan en el puesto de vigilancia."
    };

    [Header("Ida: un destino para cada personaje en cada paso")]
    [SerializeField] private WalkingStep[] walkingSteps = new WalkingStep[0];
    [Header("Regreso del guardabosques (opcional)")]
    [SerializeField] private Transform[] returnPoints = new Transform[0];

    [Header("Despedida")]
    [TextArea(2, 5)]
    [SerializeField] private string[] farewell = {
        "Continúa por este sendero. Sigue el camino amarillo y llegarás a la academia.",
        "Ah, y mantente alerta. Están pasando cosas raras en este bosque y hay muchas criaturas sueltas.",
        "Todavía no tienes una criatura que te acompañe. Estás por tu cuenta, así que no intentes combatir.",
        "Si te cruzas con problemas, agacha la cabeza y sigue adelante. Lo importante es que llegues a la academia.",
        "Cuídate, chico."
    };

    [Header("Prueba: reproducir también al abrir directamente el mapa")]
    [SerializeField] private bool previewOnGameplayReady;
    [SerializeField] private UnityEvent onCompleted = new UnityEvent();

    public bool PreviewOnGameplayReady => previewOnGameplayReady;
    public bool IsPlaying { get; private set; }
    public bool HasCompleted { get; private set; }
    private bool previousInputLock;
    private bool failed;
    private GameObject flashOverlay;
    private UnityEngine.UI.Image flashImage;

    public void BeginIntro(DemoBootstrap flow)
    {
        if (!isActiveAndEnabled || IsPlaying || HasCompleted) return;
        if (!ValidateSetup(flow)) return;
        previousInputLock = controller.GameplayInputLocked;
        controller.CancelPendingControl();
        controller.GameplayInputLocked = true;
        IsPlaying = true;
        failed = false;
        CreateWakeUpFlash();
        StartCoroutine(PlayIntro(flow));
    }

    private IEnumerator PlayIntro(DemoBootstrap flow)
    {
        // The caller finishes preparing the HUD and unpauses before we move.
        yield return null;
        player.StopFollowing();
        ranger.StopFollowing();
        while (player.IsMoving || ranger.IsMoving) yield return null;

        FaceEachOther();
        yield return FadeWakeUpFlash();
        yield return Speak(flow, openingDialogue);

        foreach (WalkingStep step in walkingSteps)
        {
            yield return WalkPair(step.playerPoint.position, step.rangerPoint.position);
            if (failed) { Finish(false); yield break; }
        }

        FaceEachOther();
        yield return Speak(flow, farewell);

        foreach (Transform point in returnPoints)
        {
            yield return WalkPair(player.transform.position, point.position);
            if (failed) { Finish(false); yield break; }
        }

        yield return null;
        Finish(true);
    }

    private void FaceEachOther()
    {
        player.FaceTowards(ranger.transform.position);
        ranger.FaceTowards(player.transform.position);
    }

    private IEnumerator Speak(DemoBootstrap flow, string[] lines)
    {
        bool finished = false;
        flow.ShowRoomDialogue(lines, () => finished = true);
        while (!finished) yield return null;
    }

    private void CreateWakeUpFlash()
    {
        // Create immediately so the first gameplay frame is covered, before any yield.
        flashOverlay = new GameObject("Flash de despertar", typeof(RectTransform), typeof(Canvas));
        flashOverlay.transform.SetParent(transform, false);
        Canvas canvas = flashOverlay.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 32760;
        var imageObject = new GameObject("Blanco", typeof(RectTransform), typeof(UnityEngine.UI.Image));
        imageObject.transform.SetParent(flashOverlay.transform, false);
        var rect = imageObject.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
        flashImage = imageObject.GetComponent<UnityEngine.UI.Image>();
        flashImage.color = Color.white;
    }

    private IEnumerator FadeWakeUpFlash()
    {
        if (flashHoldDuration > 0) yield return new WaitForSecondsRealtime(flashHoldDuration);
        float elapsed = 0;
        while (elapsed < flashFadeDuration)
        {
            flashImage.color = new Color(1, 1, 1, 1 - elapsed / flashFadeDuration);
            elapsed += Time.unscaledDeltaTime;
            yield return null;
        }
        ClearFlash();
    }

    private void ClearFlash()
    {
        if (flashOverlay != null) Destroy(flashOverlay);
        flashOverlay = null;
        flashImage = null;
    }

    private IEnumerator WalkPair(Vector3 playerPoint, Vector3 rangerPoint)
    {
        Vector2Int playerCell = NeoGridBoard.Cell(playerPoint);
        Vector2Int rangerCell = NeoGridBoard.Cell(rangerPoint);
        float blockedTime = 0;
        while (player.Cell != playerCell || ranger.Cell != rangerCell || player.IsMoving || ranger.IsMoving)
        {
            if (!player.isActiveAndEnabled || !ranger.isActiveAndEnabled)
            {
                Fail("Un personaje fue desactivado durante la caminata.");
                yield break;
            }
            if (!DemoBootstrap.IsPaused)
            {
                bool advanced = StepToward(player, playerCell) | StepToward(ranger, rangerCell);
                // Existing motors retain collision and reservation rules. Do not force through obstacles.
                blockedTime = advanced || player.IsMoving || ranger.IsMoving ? 0 : blockedTime + Time.deltaTime;
                if (blockedTime > 5f)
                {
                    Fail("El recorrido está bloqueado. Revisá los puntos, el suelo y las colisiones.");
                    yield break;
                }
            }
            yield return null;
        }
    }

    private static bool StepToward(NeoGridMotor actor, Vector2Int destination)
    {
        if (actor.IsMoving || actor.Cell == destination) return false;
        Vector2Int delta = destination - actor.Cell;
        return actor.Step(delta.x != 0 ? new Vector2(Mathf.Sign(delta.x), 0) : new Vector2(0, Mathf.Sign(delta.y)));
    }

    private bool ValidateSetup(DemoBootstrap flow)
    {
        if (flow == null || controller == null || player == null || ranger == null || player == ranger)
            return Fail("Asigná Controller y los motores de dos personajes distintos.");
        if (!player.isActiveAndEnabled || !ranger.isActiveAndEnabled ||
            player.speed <= 0 || ranger.speed <= 0 || player.board == null || player.board != ranger.board)
            return Fail("Los motores deben estar activos, tener velocidad positiva y compartir tablero.");
        if (walkingSteps == null || walkingSteps.Length == 0 || farewell == null || farewell.Length == 0 ||
            openingDialogue == null || openingDialogue.Length == 0)
            return Fail("Agregá al menos un paso de ida y frases para ambas conversaciones.");
        foreach (WalkingStep step in walkingSteps)
            if (step == null || step.playerPoint == null || step.rangerPoint == null)
                return Fail("Cada paso necesita un punto para cada personaje.");
        if (returnPoints == null) return Fail("El regreso debe ser una lista, aunque esté vacía.");
        foreach (Transform point in returnPoints)
            if (point == null) return Fail("Hay un punto de regreso sin asignar.");
        return true;
    }

    private bool Fail(string message)
    {
        failed = true;
        Debug.LogError("NeoArrivalIntro: " + message, this);
        return false;
    }

    private void Finish(bool completed)
    {
        ClearFlash();
        if (player != null) player.StopFollowing();
        if (ranger != null) ranger.StopFollowing();

        if (controller != null)
            controller.GameplayInputLocked = previousInputLock;

        IsPlaying = false;
        HasCompleted = completed;

        if (completed)
        {
            // Ocultar al guardabosques al completar la secuencia.
            if (ranger != null)
                ranger.gameObject.SetActive(false);

            onCompleted.Invoke();
        }
    }

    void OnDisable()
    {
        if (!IsPlaying) return;
        StopAllCoroutines();
        Finish(false);
    }
}
