var scene = UnityEditor.SceneManagement.EditorSceneManager.NewPreviewScene();
UnityEngine.RenderTexture rt = null;
UnityEngine.Texture2D image = null;
var previous = UnityEngine.RenderTexture.active;
try
{
    var elder = (UnityEngine.GameObject)UnityEditor.PrefabUtility.InstantiatePrefab(
        UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.GameObject>("Assets/_Project/Prefabs/Story/AncianoDelColgante.prefab"), scene);
    var medallion = (UnityEngine.GameObject)UnityEditor.PrefabUtility.InstantiatePrefab(
        UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.GameObject>("Assets/_Project/Prefabs/Story/MedallonPerdido.prefab"), scene);
    elder.transform.position = new UnityEngine.Vector3(-.65f, 0, 0);
    medallion.transform.position = new UnityEngine.Vector3(.65f, .4f, 0);
    var cameraObject = new UnityEngine.GameObject("QuestPreviewCamera");
    UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(cameraObject, scene);
    var camera = cameraObject.AddComponent<UnityEngine.Camera>();
    camera.scene = scene;
    camera.transform.position = new UnityEngine.Vector3(0, .4f, -10);
    camera.orthographic = true;
    camera.orthographicSize = .85f;
    camera.clearFlags = UnityEngine.CameraClearFlags.SolidColor;
    camera.backgroundColor = new UnityEngine.Color(.13f, .17f, .15f);
    rt = new UnityEngine.RenderTexture(512, 256, 24);
    camera.targetTexture = rt;
    camera.Render();
    UnityEngine.RenderTexture.active = rt;
    image = new UnityEngine.Texture2D(512, 256, UnityEngine.TextureFormat.RGBA32, false);
    image.ReadPixels(new UnityEngine.Rect(0, 0, 512, 256), 0, 0);
    image.Apply();
    string path = "docs/validation/medallion-quest/prefabs.png";
    System.IO.File.WriteAllBytes(path, image.EncodeToPNG());
    return path;
}
finally
{
    UnityEngine.RenderTexture.active = previous;
    if (rt != null) UnityEngine.Object.DestroyImmediate(rt);
    if (image != null) UnityEngine.Object.DestroyImmediate(image);
    UnityEditor.SceneManagement.EditorSceneManager.ClosePreviewScene(scene);
}
