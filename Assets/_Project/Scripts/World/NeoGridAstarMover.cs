using System.Collections.Generic;
using Pathfinding;
using UnityEngine;

/// <summary>AILerp displacement for one board-approved segment, ticked only by NeoGridMotor.</summary>
[DisallowMultipleComponent]
[AddComponentMenu("Neo/Grid Astar Mover")]
public sealed class NeoGridAstarMover : AILerp
{
    readonly List<Vector3> segment = new List<Vector3>(2);

    public void ConfigureForGrid()
    {
        canMove = false;
        autoRepath.mode = AutoRepathPolicy.Mode.Never;
        orientation = OrientationMode.YAxisForward;
        enableRotation = false;
        interpolatePathSwitches = false;
        updatePosition = true;
        updateRotation = false;
    }

    protected override void Awake()
    {
        base.Awake();
        ConfigureForGrid();
    }

    protected override void OnEnable()
    {
        ConfigureForGrid();
        base.OnEnable();
        // Seeker also plans full follow/wander routes. Only the motor may approve movement.
        seeker.pathCallback -= OnPathComplete;
    }

    protected override void Update() { } // NeoGridMotor owns pause and the single movement tick.
    public override void SearchPath() { } // Planning remains with the motor/wander behaviour.

    public void BeginSegment(Vector3 end)
    {
        base.Teleport(transform.position, false);
        destination = end;
        isStopped = false;
        segment.Clear();
        segment.Add(transform.position);
        segment.Add(end);
        SetPath(ABPath.FakePath(segment));
    }

    public bool Advance(float deltaTime, float unitsPerSecond)
    {
        speed = Mathf.Max(0, unitsPerSecond);
        MovementUpdate(deltaTime, out var nextPosition, out var nextRotation);
        FinalizeMovement(nextPosition, nextRotation);
        return reachedEndOfPath;
    }

    public void HaltAt(Vector3 point)
    {
        SetPath(null);
        destination = point;
        isStopped = true;
        base.Teleport(point, false);
    }

#if UNITY_EDITOR
    void Reset() => ConfigureForGrid();
#endif
}
