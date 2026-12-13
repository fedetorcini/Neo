// Standalone QA fixture, excluded from normal player builds. See docs/validation/forest-finale/README.md.
using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
public class NeoForestPlayerTest : MonoBehaviour {
 const BindingFlags flags=BindingFlags.Instance|BindingFlags.NonPublic;
 static string Folder=>Path.GetDirectoryName(Environment.GetEnvironmentVariable("NEO_DEMO_SAVE_PATH"));
 static string report=>Path.Combine(Folder,"runtime.txt");
 static void Log(string s){ File.AppendAllText(report,s+"\n"); }
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
 static void StartTests(){
 if(Environment.GetEnvironmentVariable("NEO_TEST_FOREST")!="YES"||string.IsNullOrEmpty(Folder)||!Folder.EndsWith("forest-finale"))return;
 File.WriteAllText(report,"");var g=new GameObject("forest test");DontDestroyOnLoad(g);g.AddComponent<NeoForestPlayerTest>();
 }
 DemoBootstrap f;
 string Page=>(string)typeof(DemoBootstrap).GetField("currentScreen",flags).GetValue(f);
 void Call(string n)=>typeof(DemoBootstrap).GetMethod(n,flags).Invoke(f,null);
 void Click(int i){ var btn=GameObject.Find(Page+" Screen").GetComponentsInChildren<Button>()[i];btn.onClick.Invoke(); }
 void Check(bool ok,string label){Log((ok?"PASS ":"FAIL ")+label);if(!ok){Debug.LogError(label);Application.Quit(1);throw new Exception(label);}}
 IEnumerator Shot(string name){yield return new WaitForEndOfFrame();var t=ScreenCapture.CaptureScreenshotAsTexture();File.WriteAllBytes(Path.Combine(Folder,name+".png"),t.EncodeToPNG());Destroy(t);}
 IEnumerator Start(){
 Application.runInBackground=true;Application.targetFrameRate=60;
 yield return null;
 Screen.SetResolution(1280,720,false);
 f=FindAnyObjectByType<DemoBootstrap>();
 while(Page!="menu")yield return null;
 yield return Shot("menu");
 Call("StartNewGame");
 while(Page!="dialogue")yield return null;
 yield return new WaitForSecondsRealtime(.29f);yield return Shot("arrival");
 NeoForestStoryDirector d=FindAnyObjectByType<NeoForestStoryDirector>();
 while(d.Busy)yield return null;
 Check(d.intro.HasCompleted,"Intro and walk");
 var human=d.human.GetComponent<NeoGridMotor>();
 var elder=FindAnyObjectByType<NeoMedallionElder>();var actor=d.human.GetComponent<Interactable>();
 IEnumerator Walk(int x,int y,bool exit=false){
 var b=human.board;var from=human.Cell;var dest=new Vector2Int(x,y);
 var q=new System.Collections.Generic.Queue<Vector2Int>();var prev=new System.Collections.Generic.Dictionary<Vector2Int,Vector2Int>();q.Enqueue(from);prev[from]=from;
 while(q.Count>0&&!prev.ContainsKey(dest)){
 var c=q.Dequeue();foreach(var v in new[]{Vector2Int.up,Vector2Int.right,Vector2Int.down,Vector2Int.left}){
 var n=c+v;if(prev.ContainsKey(n)||b.Blocked(n)||(!d.Progress.encounterSeen&&n.y>=-13&&dest.y<-13))continue;
 prev[n]=c;q.Enqueue(n);
 }}
 Check(prev.ContainsKey(dest),"Route "+from+" to "+dest);
 var steps=new System.Collections.Generic.Stack<Vector2Int>();for(var c=dest;c!=from;c=prev[c])steps.Push(c);
 while(steps.Count>0){
 var target=steps.Pop();var deadline=Time.realtimeSinceStartup+8;
 while(d.Busy||!human.Step(target-human.Cell)){if(exit&&Page=="storyChoice")yield break;if(Time.realtimeSinceStartup>deadline){Check(false,"Step to "+target);yield break;}yield return null;}
 while(human.IsMoving){if(Time.realtimeSinceStartup>deadline){Check(false,"Motion "+target);yield break;}yield return null;}
 yield return null;
 }
 Check(human.Cell==dest,"Walked to "+dest);
 }
 yield return Walk(66,-20);yield return new WaitForSecondsRealtime(.3f);
 Log($"Player {human.Cell} active {d.controller.Active} actor {actor} elder {elder.transform.position} loan {elder.creatureLoan} busy {d.Busy}");
 typeof(Controller).GetMethod("InteractNearby",flags).Invoke(d.controller,null);
 yield return new WaitForSecondsRealtime(.1f);while(d.Busy)yield return null;
 Check(d.Progress.creatureLoaned,"Granugo loan");yield return Shot("elder");
 elder.Interact(actor);yield return new WaitForSecondsRealtime(.1f);while(d.Busy)yield return null;
 Check(f.MedallionProgress.Accepted,"Request accepted");
 yield return Walk(61,-20);d.controller.SelectPartnerByIndex(0);var ally=d.loan.creature;
 ally.RestoreEnergy();ally.GetComponent<NeoGridMotor>().Teleport(NeoGridBoard.Center(new Vector2Int(61,-19)));
 yield return new WaitForSecondsRealtime(.25f);
 typeof(Controller).GetMethod("InteractNearby",flags).Invoke(d.controller,null);
 yield return new WaitForSecondsRealtime(.8f);
 Check(d.Progress.practiceSolved,"Practice boulder");d.controller.ReturnControlToHuman();yield return new WaitForSecondsRealtime(.4f);
 yield return Walk(33,-20);Log($"pickup {FindAnyObjectByType<NeoMedallionPickup>()?.transform.position} active {d.controller.Active} actor {actor}");yield return new WaitForSecondsRealtime(.4f);while(d.Busy)yield return null;
 if(!f.MedallionProgress.HasMedallion) {Log("FAIL Auto pickup");FindAnyObjectByType<NeoMedallionPickup>().Interact(actor);while(d.Busy)yield return null;}
 Check(f.MedallionProgress.HasMedallion,"Pick up pendant");
 yield return Walk(66,-20);yield return null;elder.Interact(actor);yield return null;
 Check(Page=="storyChoice","Offer return");Click(1);yield return new WaitForSecondsRealtime(.4f);
 Check(f.MedallionProgress.HasMedallion,"Keep for now");elder.Interact(actor);yield return null;Click(0);
 yield return new WaitForSecondsRealtime(.3f);while(d.Busy)yield return null;
 Check(f.MedallionProgress.Returned,"Return and river clue");
 yield return Walk(40,-14);yield return Smoke(d,false);
 Call("ShowMainMenu");yield return null;Call("ContinueGame");
 while(Page!="game"||FindAnyObjectByType<NeoForestStoryDirector>()==d)yield return null;
 d=FindAnyObjectByType<NeoForestStoryDirector>();human=d.human.GetComponent<NeoGridMotor>();
 while(d.Busy)yield return null;
 yield return Smoke(d,true);
 yield return new WaitForSecondsRealtime(.6f);yield return Shot("rescue");
 yield return Walk(28,-9,true);yield return new WaitForSecondsRealtime(.4f);
 Check(Page=="storyChoice","Exit confirmation");yield return Shot("exit");Click(1);
 yield return new WaitForSecondsRealtime(.4f);
 Check(!d.Progress.forestClosed,"Cancel exit");yield return Walk(31,-9);yield return new WaitForSecondsRealtime(.4f);yield return Walk(28,-9,true);yield return new WaitForSecondsRealtime(.4f);Click(0);
 yield return null;Check(Page=="forestEnding","Ending");yield return Shot("ending");Click(0);yield return null;
 Check(Page=="forestCredits","Credits");yield return Shot("credits");Click(0);yield return null;
 Check(Page=="menu","Main menu");Call("ContinueGame");yield return null;
 Check(Page=="forestEnding","Continue closed save");Log("FINALE_COMPLETE");Application.Quit();
 }
 IEnumerator Smoke(NeoForestStoryDirector d,bool resume){
 var path=Environment.GetEnvironmentVariable("NEO_DEMO_SAVE_PATH");
 var e=d.encounter;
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
        e.rescuedLines=System.Array.Empty<string>();
        d.Progress.creatureLoaned=true;d.loan.Restore();
        Check(!e.treeBarrier.gameObject.activeSelf&&e.boulders.All(r=>!r.gameObject.activeSelf),"Pass is open before attack");
        yield return new UnityEngine.WaitForSecondsRealtime(.3f);
        Check(human.Step(Vector2.up),"Enter encounter by walking");
        bool captured=false;bool sawAttack=false,sawTreeFall=false,sawRockFall=false;
        var color=e.pursuer.visual.GetComponent<UnityEngine.SpriteRenderer>().color;
        float deadline=UnityEngine.Time.unscaledTime+15;
        while((!d.Progress.encounterSeen||e.Playing)&&UnityEngine.Time.unscaledTime<deadline)
        {
            if(!captured && e.treeBarrier.gameObject.activeSelf){captured=true;yield return Shot("trapped");}
            sawAttack|=e.pursuer.visual.GetComponent<UnityEngine.SpriteRenderer>().color!=color;
            sawTreeFall|=e.fallingTree.localRotation!=UnityEngine.Quaternion.identity;
            sawRockFall|=e.fallingRockVisuals.Any(t=>t.gameObject.activeSelf);
            yield return null;
        }
        yield return Shot("crossroads");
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

 yield return Run();
 }
}