using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Tilemaps;
using Object=UnityEngine.Object;

/// <summary>Isolated real Play check; never runs the author's actors or save systems.</summary>
[InitializeOnLoad]
public static class NeoWaterPlayValidation
{
    const string Key="Neo.WaterSimplification.Play";
    static readonly HashSet<int>[] frames={new HashSet<int>(),new HashSet<int>()};
    static readonly Vector3Int[] cells={new Vector3Int(1,1,0),new Vector3Int(8,1,0)};
    static double started;
    static float gameStart;
    static int firstFrame;
    static long warmBytes;
    static NeoRiverVisualProfile[] profiles;
    static NeoWaterPlayValidation()
    {
        EditorApplication.update+=Tick;
        EditorApplication.playModeStateChanged+=state=>
        {if(state==PlayModeStateChange.EnteredEditMode&&SessionState.GetBool(Key,false))Cleanup();};
    }
    public static string Start()
    {
        if(EditorApplication.isPlaying)throw new InvalidOperationException("Ya está en Play.");
        NeoWaterSimplificationValidation.CreatePlayScene();
        SessionState.SetString(Key+".previous",AssetDatabase.GetAssetPath(EditorSceneManager.playModeStartScene));
        SessionState.SetFloat(Key+".timeScale",Time.timeScale);
        SessionState.SetBool(Key+".background",Application.runInBackground);
        SessionState.SetString(Key+".savePath",Environment.GetEnvironmentVariable("NEO_DEMO_SAVE_PATH")??"");
        Environment.SetEnvironmentVariable("NEO_DEMO_SAVE_PATH",Path.GetFullPath(NeoWaterSimplificationValidation.Folder+"/isolated-save.json"));
        SessionState.SetBool(Key,true);started=0;foreach(var set in frames)set.Clear();
        EditorSceneManager.playModeStartScene=AssetDatabase.LoadAssetAtPath<SceneAsset>(NeoWaterSimplificationValidation.PlayScene);
        EditorApplication.isPlaying=true;return "Prueba de Play iniciada; resultado en docs/validation/water-simplification/playmode.txt";
    }
    static void Tick()
    {
        if(!SessionState.GetBool(Key,false)||!EditorApplication.isPlaying||EditorApplication.isCompiling)return;
        try
        {
            if(UnityEngine.SceneManagement.SceneManager.GetActiveScene().path!=NeoWaterSimplificationValidation.PlayScene)return;
            Application.runInBackground=true;EditorApplication.QueuePlayerLoopUpdate();
            var map=Object.FindObjectsByType<Tilemap>().Single();
            if(started==0)
            {
                Time.timeScale=1;
                started=EditorApplication.timeSinceStartup;gameStart=Time.time;firstFrame=Time.frameCount;
                profiles=cells.Select(p=>map.GetTile<NeoRiverTile>(p).visualProfile).ToArray();
                warmBytes=profiles.Sum(p=>p.TextureBytes);
            }
            for(int i=0;i<cells.Length;i++)
            {
                int frame=map.GetAnimationFrame(cells[i]);
                if(frame>=0)frames[i].Add(frame); // -1 means Unity has not initialized this animation yet.
            }
            double wall=EditorApplication.timeSinceStartup-started;
            if(Time.time-gameStart<18)
            {
                if(wall>60)throw new Exception("El juego no avanza con suficiente velocidad: "+(Time.time-gameStart));
                return;
            }
            if(Time.frameCount-firstFrame<60)throw new Exception("No avanzan los frames reales de Play.");
            if(frames.Any(f=>f.Count!=16))throw new Exception("Frames observados: "+string.Join(" / ",frames.Select(f=>string.Join(",",f.OrderBy(x=>x))))+"; reloj: "+map.GetAnimationTime(cells[0])+"; frecuencia: "+map.animationFrameRate);
            if(profiles.Sum(p=>p.TextureBytes)!=warmBytes)throw new Exception("Creció la caché durante Play.");
            Capture();
            File.WriteAllText(NeoWaterSimplificationValidation.Folder+"/playmode.txt",
                $"PASS: {Time.frameCount-firstFrame} frames reales; {Time.time-gameStart:F2} segundos de juego; 16 frames distintos en ambas cascadas; más de 10 ciclos a 10 FPS.\nPASS: {warmBytes} bytes RGBA de atlas, estables durante la prueba.\nEscena aislada sin actores ni guardado del jugador.\n");
        }
        catch(Exception ex){File.WriteAllText(NeoWaterSimplificationValidation.Folder+"/playmode.txt","FAIL: "+ex);}
        EditorApplication.isPlaying=false;
    }
    static void Capture()
    {
        var cam=Camera.main;var original=cam.targetTexture;var active=RenderTexture.active;
        var rt=new RenderTexture(960,480,24){filterMode=FilterMode.Point};rt.Create();
        var image=new Texture2D(960,480,TextureFormat.RGBA32,false);
        try
        {
            cam.targetTexture=rt;cam.Render();RenderTexture.active=rt;
            image.ReadPixels(new Rect(0,0,960,480),0,0);image.Apply();
            File.WriteAllBytes(NeoWaterSimplificationValidation.Folder+"/play-preview.png",image.EncodeToPNG());
        }
        finally{cam.targetTexture=original;RenderTexture.active=active;Object.DestroyImmediate(image);rt.Release();Object.DestroyImmediate(rt);}
    }
    static void Cleanup()
    {
        SessionState.SetBool(Key,false);started=0;
        var previous=SessionState.GetString(Key+".previous","");
        EditorSceneManager.playModeStartScene=string.IsNullOrEmpty(previous)?null:AssetDatabase.LoadAssetAtPath<SceneAsset>(previous);
        Time.timeScale=SessionState.GetFloat(Key+".timeScale",1);
        Application.runInBackground=SessionState.GetBool(Key+".background",false);
        var savePath=SessionState.GetString(Key+".savePath","");
        Environment.SetEnvironmentVariable("NEO_DEMO_SAVE_PATH",string.IsNullOrEmpty(savePath)?null:savePath);
        AssetDatabase.DeleteAsset(NeoWaterSimplificationValidation.PlayScene);
    }
}
