using UnityEngine;
using UnityEngine.Events;

[DefaultExecutionOrder(210)]
public sealed class NeoStoryTrigger : MonoBehaviour
{
    public enum StoryEvent { Encounter, Exit, Custom }
    public string identifier = "forest_encounter";
    public Vector2Int size = new Vector2Int(2, 1);
    public bool once = true;
    public StoryEvent storyEvent;
    public NeoForestStoryDirector director;
    public UnityEvent onEntered = new UnityEvent();
    private bool entered, fired;
    private NeoGridMotor humanMotor;

    void Update()
    {
        if (director == null || !director.Ready) return;
        if (humanMotor == null) humanMotor = director.human.GetComponent<NeoGridMotor>();
        var motor = humanMotor;
        Vector2Int origin = NeoGridBoard.Cell(transform.position), cell = motor.Cell;
        bool inside = cell.x >= origin.x && cell.x < origin.x + Mathf.Max(1, size.x) &&
            cell.y >= origin.y && cell.y < origin.y + Mathf.Max(1, size.y);
        if (!inside) { entered = false; return; }
        if (entered || (once && fired) || motor.IsMoving || director.Busy || director.controller.Active != director.human) return;
        entered = true;
        if (storyEvent == StoryEvent.Encounter)
        {
            if (director.Progress.encounterSeen || director.Progress.forestClosed) return;
            director.encounter.BeginEncounter();
        }
        else if (storyEvent == StoryEvent.Exit) director.CloseForest();
        fired = true;
        onEntered.Invoke();
    }

    void OnDrawGizmos()
    {
        Gizmos.color = storyEvent == StoryEvent.Exit ? Color.cyan : new Color(1, .6f, .1f, .65f);
        Vector3 dimensions = new Vector3(Mathf.Max(1, size.x), Mathf.Max(1, size.y), .1f);
        Vector2Int cell = NeoGridBoard.Cell(transform.position);
        Gizmos.DrawWireCube(new Vector3(cell.x, cell.y, 0) + dimensions / 2, dimensions);
    }
}
