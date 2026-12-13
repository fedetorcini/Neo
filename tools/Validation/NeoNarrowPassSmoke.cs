// Unity CLI eval_file; run only in a fresh Play preview with an isolated Temp save.
if (!UnityEngine.Application.isPlaying) throw new System.Exception("Run in Play only");
var d = UnityEngine.Object.FindAnyObjectByType<NeoForestStoryDirector>();
if (!d.Ready) throw new System.Exception("Wait for story initialization");
var path = System.Environment.GetEnvironmentVariable("NEO_DEMO_SAVE_PATH");
if (string.IsNullOrEmpty(path) || !System.IO.Path.GetFullPath(path).StartsWith(System.IO.Path.GetFullPath("Temp")+System.IO.Path.DirectorySeparatorChar)) throw new System.Exception("Use an isolated Temp save");
string report = "docs/validation/narrow-pass/runtime.txt";
var e=d.encounter;
bool resume=d.Progress.encounterSeen && d.Progress.rescueBoulderCells!=null && d.Progress.rescueBoulderCells.Length==2;
if(!resume)System.IO.File.WriteAllText(report,"");
void Check(bool ok,string text){System.IO.File.AppendAllText(report,(ok?"PASS ":"FAIL ")+text+"\n");if(!ok)throw new System.Exception(text);}
System.Collections.IEnumerator PushRock(NeoRescueBoulder rock)
{
    var partner=d.loan.creature;var motor=partner.GetComponent<NeoGridMotor>();var actor=partner.GetComponent<Interactable>();
    d.controller.SelectPartnerByIndex(0);partner.RestoreEnergy();
    motor.Teleport(NeoGridBoard.Center(NeoGridBoard.Cell(rock.transform.position)+UnityEngine.Vector2Int.down));
    while(NeoGridBoard.Cell(rock.transform.position)!=rock.solutionCell)
    {
        var before=NeoGridBoard.Cell(rock.transform.position);rock.Interact(actor);
        Check(rock.IsMoving,"Creature starts cardinal push "+before);
        float deadline=UnityEngine.Time.unscaledTime+3;
        while(rock.IsMoving&&UnityEngine.Time.unscaledTime<deadline)yield return null;
        Check(NeoGridBoard.Cell(rock.transform.position)==before+UnityEngine.Vector2Int.up,"Rock settles one cell north");
        if(NeoGridBoard.Cell(rock.transform.position)!=rock.solutionCell)
        {
            Check(motor.Step(UnityEngine.Vector2.up),"Creature steps into vacated rock cell");
            while(motor.IsMoving)yield return null;
        }
        partner.RestoreEnergy();
    }
}
System.Collections.IEnumerator Run()
{
    var partner=d.loan.creature;var motor=partner.GetComponent<NeoGridMotor>();var actor=partner.GetComponent<Interactable>();
    var human=d.human.GetComponent<NeoGridMotor>();
    if(!resume)
    {
        d.intro.enabled=false;d.Flow.CancelStoryPresentation();d.controller.GameplayInputLocked=false;
        e.trappedLines=System.Array.Empty<string>();e.rescuedLines=System.Array.Empty<string>();
        d.Progress.creatureLoaned=true;d.loan.Restore();
        Check(!e.treeBarrier.gameObject.activeSelf&&e.boulders.All(r=>!r.gameObject.activeSelf),"Pass is open before attack");
        yield return new UnityEngine.WaitForSecondsRealtime(.3f);
        human.Teleport(NeoGridBoard.Center(new UnityEngine.Vector2Int(40,-13)));
        bool sawAttack=false,sawTreeFall=false,sawRockFall=false;
        var color=e.pursuer.visual.GetComponent<UnityEngine.SpriteRenderer>().color;
        float deadline=UnityEngine.Time.unscaledTime+15;
        while((!d.Progress.encounterSeen||e.Playing)&&UnityEngine.Time.unscaledTime<deadline)
        {
            sawAttack|=e.pursuer.visual.GetComponent<UnityEngine.SpriteRenderer>().color!=color;
            sawTreeFall|=e.fallingTree.localRotation!=UnityEngine.Quaternion.identity;
            sawRockFall|=e.fallingRockVisuals.Any(t=>t.gameObject.activeSelf);
            yield return null;
        }
        Check(sawAttack,"Pursuing creature visibly attacks before earthquake");
        Check(sawTreeFall&&sawRockFall,"Both tree fall and rock fall animate");
        Check(!e.Playing&&d.Progress.encounterSeen,"Chase and earthquake finish");
        Check(e.draconia.Cell==NeoGridBoard.Cell(e.draconiaEnd.position)&&e.rivalCreature.Cell==NeoGridBoard.Cell(e.creatureEnd.position),"Rival party reaches narrow pass");
        Check(e.treeBarrier.gameObject.activeSelf&&e.boulders.All(r=>r.gameObject.activeSelf),"Trees and rocks become physical blockers");
        Check(!d.controller.GameplayInputLocked&&!DemoBootstrap.IsPaused&&d.controller.mainCamera.enabled,"Sequence restores camera and input");
        human.Teleport(NeoGridBoard.Center(new UnityEngine.Vector2Int(40,-4)));
        e.boulders[0].Interact(d.human.GetComponent<Interactable>());
        Check(!e.boulders[0].IsMoving,"Human cannot move landslide rocks");
        d.controller.SelectPartnerByIndex(0);partner.RestoreEnergy();motor.Teleport(NeoGridBoard.Center(new UnityEngine.Vector2Int(39,-3)));
        partner.GetComponent<NeoCreatureAbilities>().canPushBoulders=false;e.boulders[0].Interact(actor);
        Check(!e.boulders[0].IsMoving,"Pushing requires explicit boulder ability");
        partner.GetComponent<NeoCreatureAbilities>().canPushBoulders=true;
        human.Teleport(NeoGridBoard.Center(new UnityEngine.Vector2Int(39,-1)));e.boulders[0].Interact(actor);
        Check(!e.boulders[0].IsMoving,"Occupied target prevents push");
        human.Teleport(NeoGridBoard.Center(new UnityEngine.Vector2Int(40,-4)));
        e.treeBarrier.Interact(actor);Check(!e.treeBarrier.IsMoving,"Fallen trees cannot be pushed");
        yield return PushRock(e.boulders[0]);
        Check(!d.Progress.draconiaRescued,"One cleared rock does not finish both-rock objective");
        Check(d.Progress.rescueBoulderCells[0]==e.boulders[0].solutionCell&&d.Progress.rescueBoulderCells[1]==e.boulders[1].initialCell,"Partial rock progress recorded independently");
        typeof(DemoBootstrap).GetField("explorationPresentation",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic).SetValue(d.Flow,false);
        d.Commit();Check(System.IO.File.Exists(path),"Partial progress written to isolated save");
        System.IO.File.AppendAllText(report,"PARTIAL_READY\n");
    }
    else
    {
        Check(!e.Playing&&!d.intro.IsPlaying&&d.controller.PartnerCount==1,"Continue does not replay chase or duplicate partner");
        Check(NeoGridBoard.Cell(e.boulders[0].transform.position)==e.boulders[0].solutionCell&&NeoGridBoard.Cell(e.boulders[1].transform.position)==d.Progress.rescueBoulderCells[1],"Continue restores partial stone positions");
        e.rescuedLines=System.Array.Empty<string>();human.Teleport(NeoGridBoard.Center(new UnityEngine.Vector2Int(40,-4)));
        yield return PushRock(e.boulders[1]);
        Check(d.Progress.draconiaRescued&&d.Progress.rescueDecision==NeoStoryDecision.Positive,"Both stones cleared rescue rival and record light decision");
        Check(e.treeBarrier.gameObject.activeSelf,"Trees remain fallen after rescue");
        Check(!e.boulders[0].board.Blocked(new UnityEngine.Vector2Int(39,-2))&&!e.boulders[0].board.Blocked(new UnityEngine.Vector2Int(40,-2)),"Narrow pass opens after clearing stones");
        d.controller.ReturnControlToHuman();human.Teleport(NeoGridBoard.Center(new UnityEngine.Vector2Int(38,1)));
        partner.HOVER_DISTANCE=0;partner.RestoreEnergy();
        float deadline=UnityEngine.Time.unscaledTime+10;
        while(motor.Cell!=human.Cell&&UnityEngine.Time.unscaledTime<deadline)yield return null;
        Check(motor.Cell==human.Cell,"Companion navigates through cleared pass");partner.HOVER_DISTANCE=2;
        System.IO.File.AppendAllText(report,"COMPLETE\n");
    }
}
d.StartCoroutine(Run());
return resume?"resume checks started":"chase and partial rescue checks started";
