// Import the reviewed native sheets without regenerating species, clips or scenes.
// Requires snapshot_creatures.cs and `calcar.py all --preview Temp/CreatureRebuild/sheets`.
const string folder="Assets/_Project/Art/Characters/Creatures/";
if(UnityEngine.Application.dataPath.Replace('\\','/') != System.IO.Path.GetFullPath("Assets").Replace('\\','/'))
    throw new System.Exception("Wrong Unity project.");
var baseline=Newtonsoft.Json.Linq.JObject.Parse(System.IO.File.ReadAllText("Temp/CreatureRebuild/unity-before.json"));
var paths=baseline["sprites"].Select(s=>(string)s["path"]).Distinct().Where(p=>!p.EndsWith("/Farolin.png")).OrderBy(p=>p).ToArray();
string backup="Backups/CreatureTracing-"+System.DateTime.UtcNow.ToString("yyyyMMdd-HHmmss");
System.IO.Directory.CreateDirectory(backup);
System.Action<string> save=path=>{string dest=System.IO.Path.Combine(backup,path);System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(dest));System.IO.File.Copy(path,dest,false);};
foreach(string path in paths){save(path);save(path+".meta");}
foreach(string path in baseline["renders"].Select(r=>(string)r["path"]).Distinct()){save(path);save(path+".meta");}
System.IO.File.Copy("Temp/CreatureRebuild/unity-before.json",backup+"/unity-before.json");
System.IO.Directory.CreateDirectory("docs/validation/creature-tracing");
System.IO.File.WriteAllText("docs/validation/creature-tracing/backup.txt",backup);
var factories=new UnityEditor.U2D.Sprites.SpriteDataProviderFactories();factories.Init();
foreach(string path in paths) {
    string name=System.IO.Path.GetFileNameWithoutExtension(path);
    var importer=(UnityEditor.TextureImporter)UnityEditor.AssetImporter.GetAtPath(path);
    var provider=factories.GetSpriteEditorDataProviderFromObject(importer);provider.InitSpriteEditorDataProvider();
    var rects=provider.GetSpriteRects();bool legacy=rects.Length==12;
    if(!legacy && rects.Length!=30)throw new System.Exception("Unexpected frame contract: "+path);
    foreach(var rect in rects) {
        int i=int.Parse(rect.name.Substring(rect.name.LastIndexOf('_')+1));
        int row=legacy?i/4:i/10;
        int col=legacy?new[]{0,2,4,7}[i%4]:i%10;
        rect.rect=new UnityEngine.Rect(col*32,(2-row)*32,32,32);
        rect.pivot=new UnityEngine.Vector2(.5f,.5f);rect.alignment=UnityEngine.SpriteAlignment.Center;
    }
    // No Editor update can happen between the file swap and applying its rects.
    System.IO.File.Copy("Temp/CreatureRebuild/sheets/"+name+".png",path,true);
    importer.spritePixelsPerUnit=32;importer.filterMode=UnityEngine.FilterMode.Point;
    importer.mipmapEnabled=false;importer.textureCompression=UnityEditor.TextureImporterCompression.Uncompressed;
    importer.alphaIsTransparency=true;importer.wrapMode=UnityEngine.TextureWrapMode.Clamp;
    provider.SetSpriteRects(rects);
    provider.GetDataProvider<UnityEditor.U2D.Sprites.ISpriteNameFileIdDataProvider>().SetNameFileIdPairs(
        rects.Select(r=>new UnityEditor.SpriteNameFileIdPair(r.name,r.spriteID)));
    provider.Apply();importer.SaveAndReimport();
    foreach(var s in UnityEditor.AssetDatabase.LoadAllAssetsAtPath(path).OfType<UnityEngine.Sprite>()) {
        UnityEditor.AssetDatabase.TryGetGUIDAndLocalFileIdentifier(s,out string guid,out long id);
        var old=baseline["sprites"].Single(v=>(string)v["path"]==path&&(string)v["name"]==s.name);
        if(guid!=(string)old["guid"] || id!=(long)old["id"])throw new System.Exception("Sprite identity changed: "+s.name);
    }
}
// Apply the documented Render scale of three, keeping the existing foot position.
// This edits reusable assets only. A running or dirty user scene is never saved.
int changed=0;
foreach(var group in baseline["renders"].Where(r=>!(string.Equals((string)r["texture"],folder+"Farolin.png"))).GroupBy(r=>(string)r["path"])) {
    var root=UnityEditor.PrefabUtility.LoadPrefabContents(group.Key);
    try {
        foreach(var old in group) {
            var t=string.IsNullOrEmpty((string)old["relative"])?root.transform:root.transform.Find((string)old["relative"]);
            if(!t)throw new System.Exception("Missing visual transform in "+group.Key);
            var r=t.GetComponent<UnityEngine.SpriteRenderer>();var s=r.sprite;
            if(!s)throw new System.Exception("Missing prefab sprite in "+group.Key);
            var tex=new UnityEngine.Texture2D(2,2);UnityEngine.ImageConversion.LoadImage(tex,System.IO.File.ReadAllBytes(UnityEditor.AssetDatabase.GetAssetPath(s)));
            int minY=(int)s.rect.yMax;
            for(int y=(int)s.rect.yMin;y<(int)s.rect.yMax;y++)for(int x=(int)s.rect.xMin;x<(int)s.rect.xMax;x++)
                if(tex.GetPixel(x,y).a>.5f)minY=System.Math.Min(minY,y);
            UnityEngine.Object.DestroyImmediate(tex);
            float bottom=(minY-s.rect.y-s.pivot.y)/s.pixelsPerUnit;
            t.localScale=new UnityEngine.Vector3((float)old["sx"]<0?-3:3,3,(float)old["sz"]);
            t.localPosition=new UnityEngine.Vector3((float)old["x"],(float)old["y"]+(float)old["sy"]*(float)old["bottom"]-3*bottom,(float)old["z"]);
            changed++;
        }
        UnityEditor.PrefabUtility.SaveAsPrefabAsset(root,group.Key);
    } finally {UnityEditor.PrefabUtility.UnloadPrefabContents(root);}
}
return new{sheets=paths.Length,prefabVisuals=changed,backup};
