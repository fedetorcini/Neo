using System;
using UnityEngine;

public class NeoPushRock : Interactable
{
    public NeoGridBoard board;
    public Vector2Int initialCell;
    public Vector2Int solutionCell;
    public Vector2Int footprint = Vector2Int.one;
    public bool IsMoving { get; private set; }
    public bool Solved => !IsMoving && NeoGridBoard.Cell(transform.position) != initialCell;
    public event Action Settled;
    Vector2Int origin, destination;
    protected virtual void OnEnable() { if (board == null) board = FindAnyObjectByType<NeoGridBoard>(); origin = NeoGridBoard.Cell(transform.position); if (board != null) board.RegisterRock(this, origin); }
    protected virtual void OnDisable() { if (board != null) board.UnregisterRock(this); IsMoving = false; }
    public System.Collections.Generic.IEnumerable<Vector2Int> CellsAt(Vector2Int anchor)
    {
        for (int x = 0; x < Mathf.Max(1, footprint.x); x++)
            for (int y = 0; y < Mathf.Max(1, footprint.y); y++) yield return anchor + new Vector2Int(x, y);
    }
    protected virtual bool CanPush(Interactable actor)
    {
        var partner = actor.GetComponent<PartnerAI>();
        return partner != null && partner.IsDirectlyControlled && actor.GetComponent<DemoPartnerCombat>()?.CanPushRocks == true;
    }
    public override void Interact(Interactable actor)
    {
        if (DemoBootstrap.IsPaused || IsMoving || actor == null) return;
        if (!CanPush(actor)) return;
        var motor = actor.GetComponent<NeoGridMotor>();
        if (motor == null || motor.IsMoving) return;
        origin = NeoGridBoard.Cell(transform.position);
        Vector2Int delta = Vector2Int.zero;
        if (motor.Cell.y >= origin.y && motor.Cell.y < origin.y + Mathf.Max(1, footprint.y))
        {
            if (motor.Cell.x == origin.x - 1) delta = Vector2Int.right;
            else if (motor.Cell.x == origin.x + Mathf.Max(1, footprint.x)) delta = Vector2Int.left;
        }
        if (motor.Cell.x >= origin.x && motor.Cell.x < origin.x + Mathf.Max(1, footprint.x))
        {
            if (motor.Cell.y == origin.y - 1) delta = Vector2Int.up;
            else if (motor.Cell.y == origin.y + Mathf.Max(1, footprint.y)) delta = Vector2Int.down;
        }
        if (delta == Vector2Int.zero) return;
        destination = origin + delta;
        if (!board.ReserveRock(this, origin, destination)) return;
        IsMoving = true;
    }
    protected virtual void Update()
    {
        if (!IsMoving || DemoBootstrap.IsPaused) return;
        transform.position = Vector3.MoveTowards(transform.position, NeoGridBoard.Center(destination), 4 * Time.deltaTime);
        if (transform.position != NeoGridBoard.Center(destination)) return;
        IsMoving = false;
        board.RelocateRock(this, origin, destination);
        Settled?.Invoke();
        OnSettled();
    }
    protected virtual void OnSettled() { }
    public void ResetRock(bool solved = false)
    {
        var previous = IsMoving ? origin : NeoGridBoard.Cell(transform.position);
        IsMoving = false;
        var cell = solved ? solutionCell : initialCell;
        transform.position = NeoGridBoard.Center(cell);
        board.RelocateRock(this, previous, cell);
    }
}
