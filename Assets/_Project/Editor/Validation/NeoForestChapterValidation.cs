using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Engine integration checks. Requires an isolated save; does not replace a keyboard playthrough.</summary>
public sealed class NeoForestChapterValidation
{
    [Serializable] public sealed class Report { public List<string> passed=new List<string>(); public string error; public bool finished; }
    public static Report Last;
    NeoForestChapter chapter;
    DemoBootstrap flow;
    void Check(bool value,string message) { if(!value) throw new InvalidOperationException(message); Last.passed.Add(message); }
    static void Invoke(object owner,string method) => owner.GetType().GetMethod(method,BindingFlags.Instance|BindingFlags.NonPublic).Invoke(owner,null);
    public static string Run()
    {
        if(!Application.isPlaying || string.IsNullOrEmpty(Environment.GetEnvironmentVariable("NEO_DEMO_SAVE_PATH")))
            throw new InvalidOperationException("Play y NEO_DEMO_SAVE_PATH aislado son obligatorios.");
        if(Last!=null && !Last.finished) throw new InvalidOperationException("Validación ya iniciada.");
        Last=new Report(); var run=new NeoForestChapterValidation();
        run.chapter=UnityEngine.Object.FindAnyObjectByType<NeoForestChapter>();
        run.flow=UnityEngine.Object.FindAnyObjectByType<DemoBootstrap>();
        run.chapter.StartCoroutine(run.Guarded()); return "Validación del bosque iniciada";
    }
    IEnumerator Guarded()
    {
        var stack=new Stack<IEnumerator>(); stack.Push(Scenarios());
        while(stack.Count>0)
        {
            object next;
            try
            {
                if(!stack.Peek().MoveNext()) { stack.Pop(); continue; }
                next=stack.Peek().Current;
                if(next is IEnumerator nested) { stack.Push(nested); continue; }
            }
            catch(Exception error) { Last.error=error.ToString(); break; }
            yield return next;
        }
        Last.finished=true;NeoOrganizedDirectories.CreateDirectory("docs/validation");
        NeoOrganizedFiles.WriteAllText("docs/validation/forest-runtime.json",JsonUtility.ToJson(Last,true));
    }

    public static string ValidateRoutes()
    {
        if(Application.isPlaying) throw new InvalidOperationException("Validar rutas fuera de Play.");
        var c=UnityEngine.Object.FindAnyObjectByType<NeoForestChapter>();
        var board=c.board;
        var reached=new Dictionary<Vector2Int,int>();var queue=new Queue<Vector2Int>();
        reached[c.entryCell]=0;queue.Enqueue(c.entryCell);
        while(queue.Count>0)
        {
            var p=queue.Dequeue();
            foreach(var d in new[]{Vector2Int.up,Vector2Int.down,Vector2Int.left,Vector2Int.right})
            {
                var n=p+d;if(reached.ContainsKey(n)||board.StaticBlocked(n))continue;
                reached[n]=reached[p]+1;queue.Enqueue(n);
            }
        }
        var goals=new[]{c.rescueCheckpoint,c.captureCheckpoint,c.bossCheckpoint,c.campCheckpoint,
            NeoGridBoard.Cell(c.relay.transform.position),c.machopStart};
        foreach(var goal in goals) if(!reached.ContainsKey(goal)) throw new InvalidOperationException("Misión inaccesible sin alterar ambiente: "+goal);
        string summary=string.Join("; ",goals.Select(g=>g+": "+reached[g]+" pasos"));
        NeoOrganizedFiles.WriteAllText("docs/validation/forest-routes.json","{\"allAnchorsReachable\":true,\"method\":\"static cardinal flood fill; runtime uses existing A*\",\"distances\":\""+summary+"\"}");
        return summary;
    }

    public static string BuildWindows()
    {
        if(EditorApplication.isPlaying) throw new InvalidOperationException("Salir de Play antes de compilar.");
        NeoOrganizedDirectories.CreateDirectory("Builds/ForestChapter");
        var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions {
            scenes=EditorBuildSettings.scenes.Where(s=>s.enabled).Select(s=>s.path).ToArray(),
            locationPathName="Builds/ForestChapter/Neo.exe",target=BuildTarget.StandaloneWindows64,options=BuildOptions.Development
        });
        var summary=report.summary;
        string json="{\"result\":\""+summary.result+"\",\"errors\":"+summary.totalErrors+",\"warnings\":"+summary.totalWarnings+",\"bytes\":"+summary.totalSize+"}";
        NeoOrganizedFiles.WriteAllText("docs/validation/forest-build.json",json);
        if(summary.result!=UnityEditor.Build.Reporting.BuildResult.Succeeded)throw new InvalidOperationException(json);
        return json;
    }
    IEnumerator Dialogue()
    {
        float end=Time.realtimeSinceStartup+15;
        while(DemoBootstrap.IsPaused && Time.realtimeSinceStartup<end)
        {
            var button=UnityEngine.Object.FindObjectsByType<Button>(FindObjectsSortMode.None).FirstOrDefault(b=>b.name=="CONTINUAR Button");
            if(button!=null) button.onClick.Invoke();
            yield return new WaitForSecondsRealtime(.08f);
        }
        if(DemoBootstrap.IsPaused) throw new InvalidOperationException("Diálogo no termina");
        yield return new WaitForSecondsRealtime(.25f);
    }
    IEnumerator Scenarios()
    {
        Check(chapter.Initialized && chapter.Progress.stage==NeoForestStage.Arrival,"Escena persistida inicia capítulo, navegación y HUD");
        string environment=NeoForestChapterAuthoring.EnvironmentFingerprint();
        var human=chapter.human.GetComponent<NeoGridMotor>();var machop=chapter.machop.GetComponent<NeoGridMotor>();
        Check(chapter.controller.PartnerCount==0 && human.Cell==chapter.entryCell,"Entrada sin compañeros y en celda segura");
        Check(human.Step(Vector2.up),"Motor acepta paso humano");yield return new WaitForSeconds(.4f);
        Check(human.Cell==chapter.entryCell+Vector2Int.up,"Paso llega exactamente a una celda");
        human.Teleport(chapter.ranger.transform.position+Vector3.down);
        Invoke(chapter.controller,"InteractNearby");
        Check(DemoBootstrap.IsPaused,"Interacción del controlador abre diálogo y pausa");
        yield return Dialogue();
        Check(chapter.Progress.stage==NeoForestStage.Helping && chapter.controller.PartnerCount==1,"Machop se incorpora desde el diálogo, una sola vez");
        Check(chapter.machop.GetComponentInChildren<Animator>().runtimeAnimatorController.name=="Pedrugo" &&
            chapter.pikachu.GetComponentInChildren<Animator>(true).runtimeAnimatorController.name=="Lumin","Compañeros tienen arte y controladores Visual32 propios");
        chapter.rescueRock.Interact(chapter.human.GetComponent<Interactable>());
        Check(!chapter.rescueRock.IsMoving,"Humano no puede empujar");
        human.Teleport(NeoGridBoard.Center(chapter.entryCell));
        machop.Teleport(NeoGridBoard.Center(chapter.rescueRock.initialCell+Vector2Int.down));
        chapter.controller.SelectPartnerByIndex(0);
        chapter.rescueRock.Interact(chapter.machop.GetComponent<Interactable>());
        yield return new WaitForSeconds(.4f);
        Check(chapter.Progress.stage==NeoForestStage.Helping,"Mover roca a otra celda no completa rescate");
        chapter.ResetPuzzle();
        machop.Teleport(NeoGridBoard.Center(chapter.machopStart));
        chapter.controller.SelectPartnerByIndex(0);
        chapter.rescueRock.Interact(chapter.machop.GetComponent<Interactable>());
        Check(chapter.rescueRock.IsMoving,"Empuje válido reserva la roca");
        yield return new WaitForSecondsRealtime(.5f);
        Check(chapter.Progress.stage==NeoForestStage.Rescued && DemoBootstrap.IsPaused,"Rescate exige destino correcto y abre reconocimiento");
        float energy=chapter.machop.Energy;var position=machop.transform.position;
        yield return new WaitForSecondsRealtime(.3f);
        Check(Mathf.Approximately(chapter.machop.Energy,energy) && machop.transform.position==position,"Diálogo congela energía y movimiento");
        yield return Dialogue();
        Check(chapter.TutorialBalls==1 && !chapter.board.Blocked(chapter.rescueRock.initialCell) && chapter.board.Blocked(chapter.rescueRock.solutionCell),"Rescate guarda, entrega una bola y actualiza ocupación");
        chapter.controller.CancelPendingControl();
        human.Teleport(chapter.wildPikachu.transform.position+Vector3.down);
        chapter.CapturePikachu(chapter.wildPikachu);
        Check(chapter.TutorialBalls==1 && chapter.controller.PartnerCount==1,"Captura prematura no consume ni incorpora");
        machop.Teleport(chapter.wildPikachu.transform.position+Vector3.left);
        chapter.controller.SelectPartnerByIndex(0);
        var melee=chapter.machop.GetComponent<DemoPartnerCombat>();
        Check(melee.Attack(Vector2.right) && chapter.wildPikachu.CurrentHealth==75,"Ataque real de Machop aplica daño al encuentro");
        Check(!melee.Attack(Vector2.right) && chapter.wildPikachu.CurrentHealth==75,"Cooldown impide repetir daño inmediatamente");
        chapter.controller.CancelPendingControl();
        chapter.wildPikachu.TakeDamage(500);
        Check(chapter.wildPikachu.CurrentHealth==1,"Pikachu permanece en 1 HP");
        Invoke(chapter.controller,"InteractNearby");yield return Dialogue();
        Check(chapter.Progress.stage==NeoForestStage.Captured && chapter.controller.PartnerCount==2 && chapter.TutorialBalls==0 && !chapter.wildPikachu.gameObject.activeSelf,"Captura garantizada retira enemigo y añade segundo compañero");
        chapter.CapturePikachu(chapter.wildPikachu);
        Check(chapter.controller.PartnerCount==2,"Captura repetida no duplica compañero");
        human.Teleport(chapter.relay.transform.position+Vector3.down);
        chapter.relay.Interact(chapter.human.GetComponent<Interactable>());
        Check(chapter.Progress.stage==NeoForestStage.Captured,"Humano no activa relé eléctrico");
        var pikachu=chapter.pikachu.GetComponent<NeoGridMotor>();
        pikachu.Teleport(chapter.relay.transform.position+Vector3.right);
        chapter.controller.SelectPartnerByIndex(1);
        chapter.relay.Interact(chapter.pikachu.GetComponent<Interactable>());
        Check(chapter.Progress.stage==NeoForestStage.RelayActive,"Pikachu controlado restablece refugio sin modificar mapa");
        chapter.controller.CancelPendingControl();
        human.Teleport(NeoGridBoard.Center(chapter.bossCheckpoint));
        yield return null;
        Check(chapter.Progress.bossCheckpoint && chapter.Progress.checkpoint=="forest_boss","Llegada guarda checkpoint anterior al jefe");
        pikachu.Teleport(chapter.electrode.transform.position+Vector3.left*2);
        chapter.controller.SelectPartnerByIndex(1);
        Check(chapter.pikachu.GetComponent<DemoPartnerCombat>().Attack(Vector2.right),"Pikachu lanza descarga real");
        yield return new WaitForSeconds(.3f);
        Check(chapter.electrode.CurrentHealth<chapter.electrode.MaximumHealth,"Proyectil eléctrico alcanza y daña al jefe");
        chapter.machop.GetComponent<BasicCombatScript>().ApplyDamage(100);
        yield return null;yield return null;
        Check(DemoBootstrap.IsPaused,"Derrota abre reintento");
        Invoke(flow,"RestartAtCheckpoint");
        Check(chapter.controller.PartnerCount==2 && chapter.Progress.stage==NeoForestStage.RelayActive &&
            chapter.machop.GetComponent<BasicCombatScript>().CurrentHealth==100 && chapter.machop.Energy==100,"Reintento conserva equipo y relé, cura y recupera energía");
        Check(chapter.electrode.CurrentHealth==chapter.electrode.MaximumHealth,"Reintento reinicia encuentro pendiente");
        chapter.electrode.TakeDamage(1000);
        Check(chapter.Progress.stage==NeoForestStage.BossDefeated,"Derrota del jefe habilita descanso");
        human.Teleport(chapter.camp.transform.position+Vector3.down);
        chapter.camp.Interact(chapter.human.GetComponent<Interactable>());yield return Dialogue();
        Check(chapter.Progress.stage==NeoForestStage.Complete && chapter.Progress.IsValid(),"Campamento completa capítulo y guarda progreso válido");
        chapter.camp.Interact(chapter.human.GetComponent<Interactable>());
        Check(!DemoBootstrap.IsPaused && chapter.controller.PartnerCount==2,"Descanso repetido no repite cierre ni recompensas");
        var savePath=Environment.GetEnvironmentVariable("NEO_DEMO_SAVE_PATH");
        string save=NeoOrganizedFiles.ReadAllText(savePath);
        Check(save.Contains("\"version\": 4") && save.Contains(NeoForestChapter.SceneName),"Guardado central contiene versión 4 y escena Visual32");
        Check(environment==NeoForestChapterAuthoring.EnvironmentFingerprint(),"Ambiente permanece idéntico después del core loop");
        yield return null;
    }
}
