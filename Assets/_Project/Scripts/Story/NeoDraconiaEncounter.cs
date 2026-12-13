using System;
using System.Collections;
using UnityEngine;

public sealed class NeoDraconiaEncounter : MonoBehaviour
{
    public NeoForestStoryDirector director;
    public NeoGridMotor draconia;
    public NeoGridMotor rivalCreature;
    public NeoGridMotor pursuer;
    public Transform draconiaStart, draconiaEnd, creatureStart, creatureEnd, pursuerStart, pursuerEnd;
    public Transform[] draconiaRoute = Array.Empty<Transform>();
    public Transform[] creatureRoute = Array.Empty<Transform>();
    public Transform[] pursuerRoute = Array.Empty<Transform>();
    public Transform cameraPoint;
    [Header("Árboles: de pie, caída y barrera final")]
    public Transform fallingTree;
    public Transform[] additionalFallingTrees = Array.Empty<Transform>();
    public NeoEncounterBarrier treeBarrier;
    public GameObject stumps;
    [Header("Desprendimiento")]
    public NeoRescueBoulder[] boulders = Array.Empty<NeoRescueBoulder>();
    public Transform[] rockOrigins = Array.Empty<Transform>();
    public Transform[] fallingRockVisuals = Array.Empty<Transform>();
    [Tooltip("Compatibilidad con el montaje anterior. No se usa cuando hay piedras configuradas.")]
    public NeoRescueLog log;
    [Header("Ataque de la criatura perseguidora: causa del terremoto")]
    [Min(.1f)] public float attackWindup = .45f;
    [Min(.1f)] public float shakeDuration = .9f;
    [Min(0)] public float shakeStrength = .08f;
    [Min(.1f)] public float fallDuration = .8f;
    [TextArea(2, 5)] public string[] trappedLines = {
        "¡Esa criatura ha golpeado el suelo! ¡La ladera se viene abajo!",
        "Los árboles cerraron el camino y esas piedras bloquean el estrecho. Mi criatura no puede moverlas... ¿Puedes ayudarnos?"
    };
    [TextArea(2, 5)] public string[] rescuedLines = {
        "¡El paso está libre! Ya podemos salir. Gracias por ayudarnos.",
        "Soy Draconia. También voy hacia la academia. Parece que volveremos a encontrarnos."
    };
    public bool Playing { get; private set; }
    private bool previousLock;
    private CameraScript cameraDriver;
    private Transform previousTarget;
    private Vector3 cameraPosition;
    private bool cameraWasEnabled;
    private Transform[] trees;
    private Quaternion[] treeRotations;
    private bool walkFailed;
    private SpriteRenderer attackRenderer;
    private Color previousAttackColor;
    private Vector3 previousAttackScale;
    private bool attackPresentationActive;
    private bool attackScaleModified;

    void CaptureTrees()
    {
        if (trees != null) return;
        var list = new System.Collections.Generic.List<Transform>();
        if (fallingTree != null) list.Add(fallingTree);
        foreach (var tree in additionalFallingTrees) if (tree != null) list.Add(tree);
        trees = list.ToArray(); treeRotations = new Quaternion[trees.Length];
        for (int i = 0; i < trees.Length; i++) treeRotations[i] = trees[i].localRotation;
    }

    public void Restore()
    {
        CaptureTrees();
        bool seen = director.Progress.encounterSeen;
        draconia.Teleport((seen ? draconiaEnd : draconiaStart).position);
        rivalCreature.Teleport((seen ? creatureEnd : creatureStart).position);
        pursuer.Teleport(pursuerStart.position);
        pursuer.gameObject.SetActive(!seen && !director.Progress.forestClosed);
        for (int i = 0; i < trees.Length; i++)
        {
            trees[i].localRotation = treeRotations[i]; trees[i].gameObject.SetActive(!seen);
        }
        if (treeBarrier != null) treeBarrier.gameObject.SetActive(seen);
        if (stumps != null) stumps.SetActive(seen);
        for (int i = 0; i < fallingRockVisuals.Length; i++)
        {
            if (fallingRockVisuals[i] == null) continue;
            fallingRockVisuals[i].gameObject.SetActive(false);
            if (i < rockOrigins.Length && rockOrigins[i] != null) fallingRockVisuals[i].position = rockOrigins[i].position;
        }
        var cells = director.Progress.rescueBoulderCells;
        for (int i = 0; i < boulders.Length; i++)
        {
            var rock = boulders[i]; rock.gameObject.SetActive(seen);
            if (!seen) continue;
            rock.ResetRock(director.Progress.draconiaRescued);
            // Restore only cells on this rock's authored push line, after map edits or old saves.
            if (!director.Progress.draconiaRescued && cells != null && cells.Length == boulders.Length && ValidSavedCell(rock, cells[i]))
            {
                Vector2Int from = NeoGridBoard.Cell(rock.transform.position);
                rock.transform.position = NeoGridBoard.Center(cells[i]);
                rock.board.RelocateRock(rock, from, cells[i]);
            }
        }
        if (log != null)
        {
            log.gameObject.SetActive(seen && boulders.Length == 0);
            if (seen && boulders.Length == 0) log.ResetRock(director.Progress.draconiaRescued);
        }
    }

    bool ValidSavedCell(NeoRescueBoulder rock, Vector2Int cell)
    {
        var a = rock.initialCell; var b = rock.solutionCell;
        return !rock.board.StaticBlocked(cell) && cell.x >= Mathf.Min(a.x,b.x) && cell.x <= Mathf.Max(a.x,b.x) &&
            cell.y >= Mathf.Min(a.y,b.y) && cell.y <= Mathf.Max(a.y,b.y) && (a.x == b.x ? cell.x == a.x : cell.y == a.y);
    }

    public void BeginEncounter()
    {
        if (Playing || director.Busy || director.Progress.encounterSeen || director.Progress.forestClosed) return;
        CaptureTrees();
        previousLock = director.controller.GameplayInputLocked;
        director.controller.CancelPendingControl();
        director.controller.GameplayInputLocked = true;
        Playing = true; walkFailed = false;
        director.Progress.encounterSeen = true;
        StoreBoulders(false);
        director.Commit();
        StartCoroutine(PlayEncounter());
    }

    IEnumerator PlayEncounter()
    {
        cameraDriver = director.controller.mainCamera;
        if (cameraDriver != null)
        {
            previousTarget = cameraDriver.target;
            cameraPosition = cameraDriver.transform.position;
            cameraWasEnabled = cameraDriver.enabled;
            cameraDriver.enabled = false;
            cameraDriver.transform.position = new Vector3(cameraPoint.position.x, cameraPoint.position.y, cameraPosition.z);
        }
        bool[] done = new bool[3];
        StartCoroutine(WalkRoute(draconia, draconiaRoute, draconiaEnd, () => done[0] = true));
        StartCoroutine(WalkRoute(rivalCreature, creatureRoute, creatureEnd, () => done[1] = true));
        StartCoroutine(WalkRoute(pursuer, pursuerRoute, pursuerEnd, () => done[2] = true));
        // Tint only the sprite during the chase: the motor owns its directional pose and scale.
        attackRenderer = pursuer.visual != null ? pursuer.visual.GetComponent<SpriteRenderer>() : null;
        if (attackRenderer != null)
        {
            previousAttackColor = attackRenderer.color;
            attackPresentationActive = true;
        }
        float chaseTime = 0;
        while (!done[0] || !done[1] || !done[2])
        {
            if (!DemoBootstrap.IsPaused && attackRenderer != null)
            {
                chaseTime += Time.deltaTime;
                float pulse = .08f + .12f * (.5f + .5f * Mathf.Sin(chaseTime * 12f));
                attackRenderer.color = Color.Lerp(previousAttackColor, new Color(1, .55f, .35f, previousAttackColor.a), pulse);
            }
            yield return null;
        }
        // Directional movement may have mirrored the visual since capture; restore only color here.
        if (attackRenderer != null) attackRenderer.color = previousAttackColor;
        attackPresentationActive = false;
        if (walkFailed) { Restore(); Finish(); yield break; }
        // The pursuer deliberately strikes the ground; the landslide is the result of its attack.
        pursuer.FaceTowards(draconia.transform.position);
        attackRenderer = pursuer.visual != null ? pursuer.visual.GetComponent<SpriteRenderer>() : null;
        if (attackRenderer != null)
        {
            previousAttackColor = attackRenderer.color;
            previousAttackScale = pursuer.visual.localScale;
            attackPresentationActive = true;
            attackScaleModified = true;
        }
        float windup = 0;
        while (windup < Mathf.Max(.1f,attackWindup))
        {
            if (!DemoBootstrap.IsPaused)
            {
                windup += Time.deltaTime;
                float t = Mathf.Clamp01(windup / Mathf.Max(.1f,attackWindup));
                if (attackRenderer != null)
                {
                    float tension = Mathf.Sin(t * Mathf.PI * .5f);
                    attackRenderer.color = Color.Lerp(previousAttackColor,new Color(1,.4f,.16f,previousAttackColor.a),tension * .8f);
                    pursuer.visual.localScale = Vector3.Scale(previousAttackScale,new Vector3(1+.16f*tension,1-.2f*tension,1));
                }
            }
            yield return null;
        }
        RestoreAttackPresentation();
        NeoForestAudio.Impact();
        foreach (var visual in fallingRockVisuals) if (visual != null) visual.gameObject.SetActive(true);
        float elapsed = 0;
        Vector3 stable = cameraDriver != null ? cameraDriver.transform.position : Vector3.zero;
        while (elapsed < Mathf.Max(shakeDuration, fallDuration))
        {
            if (!DemoBootstrap.IsPaused)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / Mathf.Max(.1f,fallDuration));
                for (int i = 0; i < trees.Length; i++)
                {
                    float treeT = Mathf.Clamp01((t - (i % 2) * .12f) / .88f);
                    treeT = treeT * treeT * (3f - 2f * treeT);
                    trees[i].localRotation = treeRotations[i] * Quaternion.Euler(0, 0, (i % 2 == 0 ? -90 : 90) * treeT);
                }
                for (int i = 0; i < boulders.Length && i < fallingRockVisuals.Length && i < rockOrigins.Length; i++)
                    if (fallingRockVisuals[i] != null && rockOrigins[i] != null)
                    {
                        float rockT = Mathf.Clamp01((t - (i % 2) * .1f) / .9f);
                        float travel = rockT * rockT * (3f - 2f * rockT);
                        fallingRockVisuals[i].position = Vector3.Lerp(rockOrigins[i].position, NeoGridBoard.Center(boulders[i].initialCell),travel) + Vector3.up * Mathf.Sin(rockT*Mathf.PI)*.6f;
                    }
                if (cameraDriver != null)
                {
                    float fade = 1f - Mathf.Clamp01(elapsed / Mathf.Max(.1f, shakeDuration));
                    cameraDriver.transform.position = stable + new Vector3(Mathf.Sin(elapsed * 93), Mathf.Cos(elapsed * 79), 0) * (shakeStrength * fade);
                }
            }
            yield return null;
        }
        if (cameraDriver != null) cameraDriver.transform.position = stable;
        foreach (var tree in trees) tree.gameObject.SetActive(false);
        if (treeBarrier != null) treeBarrier.gameObject.SetActive(true);
        if (stumps != null) stumps.SetActive(true);
        foreach (var visual in fallingRockVisuals) if (visual != null) visual.gameObject.SetActive(false);
        foreach (var rock in boulders) { rock.gameObject.SetActive(true); rock.ResetRock(false); }
        if (log != null && boulders.Length == 0) { log.gameObject.SetActive(true); log.ResetRock(false); }
        pursuer.gameObject.SetActive(false);
        draconia.FaceTowards(director.human.transform.position);
        bool finished = false;
        director.Flow.ShowRoomDialogue(trappedLines, () => finished = true, "DRACONIA");
        while (!finished) yield return null;
        Finish();
    }

    IEnumerator WalkRoute(NeoGridMotor motor, Transform[] route, Transform end, Action completed)
    {
        foreach (var point in route) if (point != null) { yield return Walk(motor,point.position); if (walkFailed) break; }
        if (!walkFailed) yield return Walk(motor,end.position);
        completed();
    }

    IEnumerator Walk(NeoGridMotor motor, Vector3 destination)
    {
        motor.StopFollowing();
        Vector2Int end = NeoGridBoard.Cell(destination);
        float blocked = 0;
        while (motor.Cell != end || motor.IsMoving)
        {
            if (!DemoBootstrap.IsPaused && !motor.IsMoving)
            {
                Vector2Int delta = end - motor.Cell;
                if (!motor.Step(Mathf.Abs(delta.x) > 0 ? new Vector2(Mathf.Sign(delta.x), 0) : new Vector2(0, Mathf.Sign(delta.y)))) blocked += Time.deltaTime;
                else blocked = 0;
                if (blocked > 2) { walkFailed = true; Debug.LogWarning("Recorrido de persecución bloqueado: " + motor.name, this); break; }
            }
            yield return null;
        }
    }

    void StoreBoulders(bool current)
    {
        var cells = new Vector2Int[boulders.Length];
        for (int i = 0; i < cells.Length; i++) cells[i] = current ? NeoGridBoard.Cell(boulders[i].transform.position) : boulders[i].initialCell;
        director.Progress.rescueBoulderCells = cells;
    }

    public void BoulderSettled()
    {
        if (!director.Ready || Playing) return;
        StoreBoulders(true);
        bool solved = boulders.Length > 0;
        foreach (var rock in boulders) solved &= !rock.IsMoving && NeoGridBoard.Cell(rock.transform.position) == rock.solutionCell;
        if (solved) director.OnRescue();
        else director.Commit();
    }

    public void RescueCompleted()
    {
        director.controller.CancelPendingControl();
        draconia.FaceTowards(director.human.transform.position);
        rivalCreature.FaceTowards(director.human.transform.position);
        director.Flow.ShowRoomDialogue(rescuedLines, director.RefreshObjective, "DRACONIA");
    }

    void Finish()
    {
        RestoreAttackPresentation();
        if (cameraDriver != null)
        {
            cameraDriver.transform.position = cameraPosition;
            cameraDriver.target = previousTarget;
            cameraDriver.enabled = cameraWasEnabled;
        }
        cameraDriver = null;
        director.controller.GameplayInputLocked = previousLock;
        Playing = false;
        director.RefreshObjective();
    }

    void RestoreAttackPresentation()
    {
        if (!attackPresentationActive) return;
        if (attackRenderer != null) attackRenderer.color = previousAttackColor;
        if (attackScaleModified && pursuer != null && pursuer.visual != null) pursuer.visual.localScale = previousAttackScale;
        attackPresentationActive = false;
        attackScaleModified = false;
    }

    void OnDisable()
    {
        if (!Playing) return;
        StopAllCoroutines();
        if (director != null && director.Ready)
        {
            director.Flow.CancelStoryPresentation();
            Restore(); Finish();
        }
    }
}
