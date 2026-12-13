using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using Newtonsoft.Json;
using Pathfinding;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;
using Object=UnityEngine.Object;

/// <summary>Real Play integration checks in a disposable scene, with an isolated save path.</summary>
[InitializeOnLoad]
public static class NeoAstarGridValidation
{
    const string Key="Neo.AstarGrid.Validation";
    public const string ScenePath="Assets/Temp/AstarGridValidation.unity";
    const string FloorPath="Assets/Temp/AstarGridValidationFloor.asset";
    static bool running;
    static double started;
    static readonly List<string> results=new List<string>();
    static NeoAstarGridValidation()
    {
        EditorApplication.update+=Tick;
        EditorApplication.playModeStateChanged+=state=>
        {if(state==PlayModeStateChange.EnteredEditMode&&SessionState.GetBool(Key,false))Cleanup();};
    }
    static void Check(bool passed,string label){if(!passed)throw new InvalidOperationException(label);results.Add("PASS: "+label);}
    static void Paused(bool value)
    {
        typeof(DemoBootstrap).GetProperty("IsPaused",BindingFlags.Static|BindingFlags.Public).SetValue(null,value);
        Time.timeScale=value?0:1;
    }
    public static string Start()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode)throw new InvalidOperationException("Salir de Play primero.");
        CreateScene();return BeginPreview(ScenePath,NeoAstarGridMigration.Evidence+"/isolated-save.json");
    }
    public static string StartExisting(string scenePath,string isolatedSave)
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode)throw new InvalidOperationException("Salir de Play primero.");
        if(!System.IO.Path.GetFullPath(isolatedSave).StartsWith(System.IO.Path.GetFullPath("Temp")+System.IO.Path.DirectorySeparatorChar))throw new ArgumentException("El guardado debe quedar dentro de Temp.");
        return BeginPreview(scenePath,isolatedSave);
    }
    static string BeginPreview(string scenePath,string isolatedSave)
    {
        if(AssetDatabase.LoadAssetAtPath<SceneAsset>(scenePath)==null)throw new ArgumentException("Falta la escena: "+scenePath);
        SessionState.SetString(Key+".scene",AssetDatabase.GetAssetPath(EditorSceneManager.playModeStartScene));
        SessionState.SetString(Key+".save",Environment.GetEnvironmentVariable("NEO_DEMO_SAVE_PATH")??"");
        SessionState.SetBool(Key+".background",Application.runInBackground);SessionState.SetFloat(Key+".scale",Time.timeScale);
        Environment.SetEnvironmentVariable("NEO_DEMO_SAVE_PATH",System.IO.Path.GetFullPath(isolatedSave));
        Directory.CreateDirectory(NeoAstarGridMigration.Evidence);SessionState.SetBool(Key,true);running=false;
        EditorSceneManager.playModeStartScene=AssetDatabase.LoadAssetAtPath<SceneAsset>(scenePath);
        EditorApplication.isPlaying=true;return "Validación AILerp en Play iniciada.";
    }
    static void Tick()
    {
        if(!SessionState.GetBool(Key,false)||!EditorApplication.isPlaying)return;
        Application.runInBackground=true;EditorApplication.QueuePlayerLoopUpdate();
        if(running)return;
        if(SceneManager.GetActiveScene().path!=ScenePath)return;
        running=true;started=EditorApplication.timeSinceStartup;results.Clear();
        var host=Object.FindObjectsByType<NeoGridMotor>().Single(m=>m.name=="TestHuman");host.StartCoroutine(Guarded(Scenarios()));
    }
    static IEnumerator Guarded(IEnumerator test)
    {
        var stack=new Stack<IEnumerator>();stack.Push(test);string error=null;
        while(stack.Count>0)
        {
            object current;
            try
            {
                if(EditorApplication.timeSinceStartup-started>120)throw new TimeoutException("La prueba excedió dos minutos.");
                if(!stack.Peek().MoveNext()){stack.Pop();continue;}current=stack.Peek().Current;
            }
            catch(Exception ex){error=ex.ToString();break;}
            if(current is IEnumerator nested){stack.Push(nested);continue;}
            yield return current;
        }
        File.WriteAllText(NeoAstarGridMigration.Evidence+"/playmode.json",JsonConvert.SerializeObject(new{passed=error==null,results,error},Formatting.Indented));
        EditorApplication.isPlaying=false;
    }
    static IEnumerator WaitArrival(NeoGridMotor motor,float seconds=2)
    {
        float deadline=Time.realtimeSinceStartup+seconds;
        while(motor.IsMoving&&Time.realtimeSinceStartup<deadline)yield return null;
        if(motor.IsMoving)throw new TimeoutException("No llegó "+motor.name);
    }
    static IEnumerator WaitFollow(NeoGridMotor motor,Vector2Int target,float seconds=4)
    {
        float deadline=Time.realtimeSinceStartup+seconds;
        while((motor.Cell!=target||motor.IsMoving)&&Time.realtimeSinceStartup<deadline)yield return null;
        if(motor.Cell!=target||motor.IsMoving)throw new TimeoutException("Seguimiento no llegó: "+motor.name+" "+motor.Cell+" -> "+target);
    }
    static IEnumerator Scenarios()
    {
        yield return null;Paused(false);
        var board=Object.FindAnyObjectByType<NeoGridBoard>();board.InitializeNavigation();
        var a=Object.FindObjectsByType<NeoGridMotor>().Single(m=>m.name=="TestHuman");
        var b=Object.FindObjectsByType<NeoGridMotor>().Single(m=>m.name=="TestPartner");
        var large=Object.FindObjectsByType<NeoGridMotor>().Single(m=>m.name=="LargeCreature");
        var floor=AssetDatabase.LoadAssetAtPath<TileBase>(FloorPath);
        int arrived=0;bool animatedAtArrival=true;
        var animator=a.visual.GetComponent<Animator>();
        a.Arrived+=()=>{arrived++;animatedAtArrival&=animator.GetBool("RunHorizontal")||animator.GetBool("RunUp")||animator.GetBool("RunDown");};
        Check(new[]{a,b,large}.All(m=>m.GetComponent<NeoGridAstarMover>()!=null),"Todos los actores tienen AILerp.");
        foreach(var direction in new[]{Vector2.right,Vector2.up,Vector2.left,Vector2.down})
        {
            var from=a.Cell;Check(a.Step(direction),"Paso aceptado "+direction);yield return WaitArrival(a);
            Check(a.Cell==from+Vector2Int.RoundToInt(direction)&&a.transform.position==NeoGridBoard.Center(a.Cell),"Llegada cardinal exacta "+direction);
        }
        yield return null;yield return null;
        Check(arrived==4&&animatedAtArrival&&!animator.GetBool("RunHorizontal")&&!animator.GetBool("RunUp")&&!animator.GetBool("RunDown"),"Una llegada por paso, caminata durante llegada y reposo al detenerse.");
        var engine=b.GetComponent<NeoGridAstarMover>();b.enabled=false;
        foreach(int rate in new[]{30,60,144})
        {
            engine.HaltAt(NeoGridBoard.Center(new Vector2Int(6,0)));engine.BeginSegment(NeoGridBoard.Center(new Vector2Int(7,0)));
            var position=b.transform.position;yield return null;
            Check(b.transform.position==position,"AILerp no ejecuta un segundo tick automático a "+rate+" FPS.");
            int frames=0;while(!engine.Advance(1f/rate,5)&&frames<rate)frames++;frames++;
            Check(b.transform.position==NeoGridBoard.Center(new Vector2Int(7,0))&&Mathf.Abs(frames/(float)rate-.2f)<=1f/rate+.0001f,"Velocidad y centro exactos a "+rate+" FPS.");
            engine.HaltAt(b.transform.position);
        }
        b.enabled=true;
        board.walls.SetTile(new Vector3Int(1,0,0),floor);
        Check(!a.Step(Vector2.right),"Pared impide un paso.");board.walls.SetTile(new Vector3Int(1,0,0),null);
        board.floor.SetTile(new Vector3Int(1,0,0),null);Check(!a.Step(Vector2.right),"Suelo vacío impide un paso.");board.floor.SetTile(new Vector3Int(1,0,0),floor);
        board.Reserve(new Vector2Int(1,0),b);Check(!a.Step(Vector2.right),"Reserva ajena impide un paso.");board.Release(b);
        board.walls.SetTile(new Vector3Int(2,5,0),floor);Check(!large.Step(Vector2.right)&&!board.Reserved(new Vector2Int(1,5)),"Huella 2×2 rechazada sin reservas parciales.");
        board.walls.SetTile(new Vector3Int(2,5,0),null);Check(large.Step(Vector2.right)&&large.CellsAt(large.Destination).All(board.Reserved),"Huella 2×2 reserva las cuatro celdas.");
        yield return WaitArrival(large);Check(large.CellsAt(large.Cell).All(c=>!board.Reserved(c)),"Huella grande libera las reservas al llegar.");
        Check(a.Step(Vector2.right),"Paso previo a teletransporte.");yield return new WaitForSeconds(.05f);
        a.Teleport(NeoGridBoard.Center(new Vector2Int(4,0)));yield return new WaitForSeconds(.25f);
        Check(a.Cell==new Vector2Int(4,0)&&!a.IsMoving&&!board.Reserved(new Vector2Int(1,0))&&arrived==4,"Teletransporte cancela segmento sin emitir llegada ni dejar reservas.");
        Check(a.Step(Vector2.up),"Paso previo a pausa.");yield return new WaitForSeconds(.05f);var pausedAt=a.transform.position;
        Paused(true);yield return new WaitForSecondsRealtime(.15f);Check(a.transform.position==pausedAt&&a.IsMoving,"Pausa congela el segmento aprobado.");
        Paused(false);yield return WaitArrival(a);Check(arrived==5,"Reanudar completa la llegada una sola vez.");
        b.Teleport(NeoGridBoard.Center(new Vector2Int(7,0)));Check(b.Step(Vector2.right),"Paso previo a desactivar actor.");yield return new WaitForSeconds(.05f);
        b.gameObject.SetActive(false);Check(b.Cell==new Vector2Int(7,0)&&!b.IsMoving&&!board.Reserved(new Vector2Int(8,0)),"Desactivar vuelve al origen seguro y libera destino.");
        b.gameObject.SetActive(true);yield return new WaitForSeconds(.25f);Check(b.Cell==new Vector2Int(7,0)&&!b.IsMoving,"Reactivar no reanuda rutas antiguas.");
        a.Teleport(NeoGridBoard.Center(new Vector2Int(0,0)));Check(a.Step(Vector2.right),"Paso antes de ruta ajena.");
        bool pathReturned=false;a.GetComponent<Seeker>().StartPath(a.transform.position,NeoGridBoard.Center(new Vector2Int(10,0)),p=>pathReturned=true);
        yield return WaitArrival(a);yield return new WaitForSeconds(.1f);
        Check(pathReturned&&a.Cell==Vector2Int.right&&!a.IsMoving,"Una ruta completa del Seeker no reemplaza el segmento reservado.");
        b.Teleport(NeoGridBoard.Center(new Vector2Int(2,0)));b.Follow(NeoGridBoard.Center(new Vector2Int(6,0)),0);yield return WaitFollow(b,new Vector2Int(6,0));
        Check(b.PathRequests>0,"Seguimiento calcula ruta y llega mediante pasos AILerp.");b.StopFollowing();
        board.Reserve(new Vector2Int(8,0),large);b.Follow(NeoGridBoard.Center(new Vector2Int(8,0)),0);
        float deadline=Time.realtimeSinceStartup+5;while(!b.ReturnBlocked&&Time.realtimeSinceStartup<deadline)yield return null;
        Check(b.ReturnBlocked&&b.Cell!=new Vector2Int(8,0),"Destino reservado activa retorno bloqueado sin atravesarlo.");board.Release(large);
        b.Follow(NeoGridBoard.Center(new Vector2Int(9,0)),0);yield return WaitFollow(b,new Vector2Int(9,0));Check(!b.ReturnBlocked,"Cambio de objetivo recupera el seguimiento.");b.StopFollowing();
        a.GetComponent<PlayerMovement>().SetTarget(NeoGridBoard.Center(new Vector2Int(3,0)));yield return WaitFollow(a,new Vector2Int(3,0));a.StopFollowing();
        Check(a.Cell==new Vector2Int(3,0),"PlayerMovement.SetTarget delega en el motor compartido.");
        b.GetComponent<PartnerMovement>().SetTarget(NeoGridBoard.Center(new Vector2Int(11,0)),0);yield return WaitFollow(b,new Vector2Int(11,0));b.StopFollowing();
        Check(b.Cell==new Vector2Int(11,0),"PartnerMovement.SetTarget delega en el motor compartido.");
        int revision=board.Revision;a.Teleport(NeoGridBoard.Center(new Vector2Int(23,0)));yield return null;yield return null;
        Check(board.Revision>revision&&Vector2.Distance(board.Graph.center,a.transform.position)<5,"El grafo móvil sigue al actor sin cambiar el terreno.");
        b.Teleport(NeoGridBoard.Center(new Vector2Int(20,0)));b.Follow(NeoGridBoard.Center(new Vector2Int(24,0)),0);yield return WaitFollow(b,new Vector2Int(24,0));b.StopFollowing();
        Check(b.Cell==new Vector2Int(24,0),"Seguimiento funciona después de desplazar el grafo.");
        int mismatch=0;board.Graph.GetNodes(n=>{if(n.Walkable==board.Blocked(NeoGridBoard.Cell((Vector3)n.position)))mismatch++;});Check(mismatch==0,"Todos los nodos del grafo coinciden con suelo y bloqueos.");
    }

    static void CreateScene()
    {
        var previous=SceneManager.GetActiveScene();var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Additive);
        try
        {
            Directory.CreateDirectory("Assets/Temp");
            var tile=ScriptableObject.CreateInstance<Tile>();AssetDatabase.CreateAsset(tile,FloorPath);
            var marker=new GameObject("Isolated exploration marker");SceneManager.MoveGameObjectToScene(marker,scene);marker.AddComponent<NeoExplorationScene>().enabled=false;
            var grid=new GameObject("Grid",typeof(Grid));SceneManager.MoveGameObjectToScene(grid,scene);
            Tilemap Map(string name){var go=new GameObject(name,typeof(Tilemap));SceneManager.MoveGameObjectToScene(go,scene);go.transform.SetParent(grid.transform);return go.GetComponent<Tilemap>();}
            var floor=Map("Floor");var walls=Map("Walls");for(int x=-12;x<38;x++)for(int y=-8;y<22;y++)floor.SetTile(new Vector3Int(x,y,0),tile);
            var nav=new GameObject("Navigation",typeof(AstarPath));SceneManager.MoveGameObjectToScene(nav,scene);var pathfinder=nav.GetComponent<AstarPath>();pathfinder.scanOnStartup=false;
            var boardGo=new GameObject("Board",typeof(NeoGridBoard));SceneManager.MoveGameObjectToScene(boardGo,scene);var board=boardGo.GetComponent<NeoGridBoard>();
            board.floor=floor;board.walls=walls;board.pathfinder=pathfinder;board.navigationBounds=new BoundsInt(-8,-4,0,24,16,1);
            var source=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/Characters/PlayerWithCamera.prefab").GetComponent<NeoGridMotor>();
            NeoGridMotor Actor(string name,Vector2Int cell)
            {
                var root=new GameObject(name);SceneManager.MoveGameObjectToScene(root,scene);root.transform.position=NeoGridBoard.Center(cell);
                var visual=new GameObject("Visual",typeof(Animator));visual.transform.SetParent(root.transform,false);visual.GetComponent<Animator>().runtimeAnimatorController=source.visual.GetComponent<Animator>().runtimeAnimatorController;
                var motor=root.AddComponent<NeoGridMotor>();motor.board=board;motor.visual=visual.transform;motor.speed=5;return motor;
            }
            var human=Actor("TestHuman",Vector2Int.zero);human.gameObject.AddComponent<PlayerMovement>().render=human.visual;
            var partner=Actor("TestPartner",new Vector2Int(6,0));partner.gameObject.AddComponent<PartnerMovement>().render=partner.visual;
            var large=Actor("LargeCreature",new Vector2Int(0,5));large.footprint=new Vector2Int(2,2);
            board.actors=new[]{human,partner,large};board.navigationTarget=human.transform;
            EditorSceneManager.SaveScene(scene,ScenePath);
        }
        finally{EditorSceneManager.CloseScene(scene,true);SceneManager.SetActiveScene(previous);}
    }
    static void Cleanup()
    {
        SessionState.SetBool(Key,false);running=false;
        var previous=SessionState.GetString(Key+".scene","");EditorSceneManager.playModeStartScene=string.IsNullOrEmpty(previous)?null:AssetDatabase.LoadAssetAtPath<SceneAsset>(previous);
        var save=SessionState.GetString(Key+".save","");Environment.SetEnvironmentVariable("NEO_DEMO_SAVE_PATH",string.IsNullOrEmpty(save)?null:save);
        Application.runInBackground=SessionState.GetBool(Key+".background",false);Time.timeScale=SessionState.GetFloat(Key+".scale",1);
        AssetDatabase.DeleteAsset(ScenePath);AssetDatabase.DeleteAsset(FloorPath);
    }
}
