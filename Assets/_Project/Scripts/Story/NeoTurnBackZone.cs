using System.Collections;
using UnityEngine;

/// <summary>Returns the human to the previous tile and displays a thought.</summary>
[DefaultExecutionOrder(200)] // Observe arrivals after NeoGridMotor finishes its step.
[DisallowMultipleComponent]
[AddComponentMenu("Neo/Historia/Zona de retroceso")]
public sealed class NeoTurnBackZone : MonoBehaviour
{
    [Header("Referencias (se buscan al iniciar si estan vacias)")]
    public PlayerAI player;
    public Controller controller;

    [Header("Zona en casillas, desde la posicion de este objeto")]
    public Vector2Int size = Vector2Int.one;

    [Header("Pensamiento al retroceder")]
    public string heading = "PENSAMIENTO";
    [TextArea(2, 5)] public string[] lines = {
        "No debería ir por aquí. Tengo que llegar a la academia."
    };
    public bool triggerOnce;
    [Min(0)] public float repeatDelay = .6f;

    public bool IsReacting { get; private set; }
    public bool HasTriggered { get; private set; }

    private NeoGridMotor motor;
    private Vector2Int previousSafeCell;
    private bool hasSafeCell;
    private bool previousInputLock;
    private float nextAllowedTime;
    private bool invalidEntryReported;

    void Start()
    {
        if (player == null) player = FindAnyObjectByType<PlayerAI>();
        if (controller == null) controller = FindAnyObjectByType<Controller>();
        if (player != null) motor = player.GetComponent<NeoGridMotor>();
        if (motor == null || controller == null || motor.board == null)
        {
            Debug.LogError("NeoTurnBackZone: asigna el jugador con NeoGridMotor y el Controller del mapa.", this);
            enabled = false;
        }
    }

    void Update()
    {
        if (motor == null || controller == null || IsReacting || motor.IsMoving) return;
        Vector2Int cell = motor.Cell;
        if (!Contains(cell))
        {
            previousSafeCell = cell;
            hasSafeCell = true;
            invalidEntryReported = false;
            return;
        }

        if (!hasSafeCell || (triggerOnce && HasTriggered) ||
            controller.Active != player || controller.GameplayInputLocked ||
            DemoBootstrap.IsPaused || Time.unscaledTime < nextAllowedTime) return;

        Vector2Int back = previousSafeCell - cell;
        if (Mathf.Abs(back.x) + Mathf.Abs(back.y) != 1)
        {
            // A teleport into the middle of a zone must not launch a multi-tile push.
            if (!invalidEntryReported)
                Debug.LogWarning("NeoTurnBackZone: entra caminando desde una casilla adyacente para activar el retroceso.", this);
            invalidEntryReported = true;
            return;
        }

        var flow = FindAnyObjectByType<DemoBootstrap>();
        if (flow == null || lines == null || lines.Length == 0)
        {
            if (!invalidEntryReported)
                Debug.LogWarning("NeoTurnBackZone: se necesitan el flujo de dialogos y al menos una frase.", this);
            invalidEntryReported = true;
            return;
        }

        previousInputLock = controller.GameplayInputLocked;
        controller.CancelPendingControl();
        controller.GameplayInputLocked = true;
        IsReacting = true;
        StartCoroutine(ReturnAndThink(flow, back, cell));
    }

    private IEnumerator ReturnAndThink(DemoBootstrap flow, Vector2Int direction, Vector2Int enteredCell)
    {
        motor.StopFollowing();
        // Step keeps collisions and reservations active; never teleport through an obstacle.
        if (motor.Step(direction))
            while (motor != null && motor.IsMoving) yield return null;
        else
            Debug.LogWarning("NeoTurnBackZone: la casilla de regreso esta bloqueada; se muestra el aviso sin forzar el movimiento.", this);

        if (motor == null || flow == null)
        {
            ReleaseControl();
            yield break;
        }
        motor.FaceTowards(NeoGridBoard.Center(enteredCell));
        flow.ShowRoomDialogue(lines, () => {
            if (this == null) return;
            HasTriggered = true;
            nextAllowedTime = Time.unscaledTime + repeatDelay;
            ReleaseControl();
        }, heading);
    }

    public bool Contains(Vector2Int cell)
    {
        Vector2Int origin = NeoGridBoard.Cell(transform.position);
        return cell.x >= origin.x && cell.x < origin.x + Mathf.Max(1, size.x) &&
            cell.y >= origin.y && cell.y < origin.y + Mathf.Max(1, size.y);
    }

    private void ReleaseControl()
    {
        if (!IsReacting) return;
        if (controller != null) controller.GameplayInputLocked = previousInputLock;
        IsReacting = false;
    }

    void OnDisable()
    {
        StopAllCoroutines();
        ReleaseControl();
        hasSafeCell = false;
    }

    void OnValidate()
    {
        size = new Vector2Int(Mathf.Max(1, size.x), Mathf.Max(1, size.y));
        repeatDelay = Mathf.Max(0, repeatDelay);
    }

    void OnDrawGizmos()
    {
        Vector2Int origin = NeoGridBoard.Cell(transform.position);
        var extent = new Vector3(Mathf.Max(1, size.x), Mathf.Max(1, size.y), .05f);
        var center = new Vector3(origin.x, origin.y, transform.position.z) + extent * .5f;
        Gizmos.color = new Color(1f, .65f, .15f, .15f);
        Gizmos.DrawCube(center, extent);
        Gizmos.color = new Color(1f, .65f, .15f, 1f);
        Gizmos.DrawWireCube(center, extent);
    }
}
