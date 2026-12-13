using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>Composes animated pieces from shared editable bases; optional rock frames keep stone fixed.</summary>
[CreateAssetMenu(menuName = "Neo/Tiles/Perfil visual de río")]
public sealed class NeoRiverVisualProfile : ScriptableObject
{
    [Min(1)] public int pixelsPerCell = 32;
    public NeoRiverMaterials materials;
    [Tooltip("Solo la cascada rocosa: 16 fotogramas con piedra fija y agua animada.")]
    public Sprite[] rockFrames = Array.Empty<Sprite>();
    [Tooltip("Esquinas exteriores, interiores y caídas diagonales; no cambia perfiles antiguos.")]
    public bool cornerSupport;
    [Tooltip("La roca conserva su orientación y llega al borde, sin tiras de otra textura.")]
    public bool continuousRockFace;
    public NeoRiverEnvironment environment;
    public const int FrameCount = 16;
    [NonSerialized] readonly Dictionary<long, Sprite[]> pieces = new Dictionary<long, Sprite[]>();
    [NonSerialized] readonly Dictionary<Sprite, Color32[]> pixels = new Dictionary<Sprite, Color32[]>();
    [NonSerialized] readonly List<Texture2D> atlases = new List<Texture2D>();
    public int CachedPieces => pieces.Count;
    public long TextureBytes => (long)atlases.Count * pixelsPerCell * pixelsPerCell * FrameCount * 4;

    public bool IsValid => pixelsPerCell == 32 && materials != null && materials.IsValid &&
        (rockFrames == null || rockFrames.Length == 0 ||
         rockFrames.Length == FrameCount && Array.TrueForAll(rockFrames, ValidSprite));
    public static void ClearAllCaches()
    {
        foreach (var profile in Resources.FindObjectsOfTypeAll<NeoRiverVisualProfile>()) profile.ClearCache();
    }
    bool ValidSprite(Sprite sprite) => sprite != null && sprite.rect.width == pixelsPerCell && sprite.rect.height == pixelsPerCell && sprite.texture.isReadable;

    Color32 Sample(Sprite sprite, int x, int y)
    {
        if (!pixels.TryGetValue(sprite, out var data))
        {
            var r = sprite.rect;
            var colors = sprite.texture.GetPixels((int)r.x, (int)r.y, (int)r.width, (int)r.height);
            data = Array.ConvertAll(colors, c => (Color32)c);
            pixels[sprite] = data;
        }
        int s = pixelsPerCell;
        return data[(s - 1 - ((y % s + s) % s)) * s + (x % s + s) % s];
    }
    enum Material { Water, Shallow, Curtain, Lip, Impact, Foam, Bank, Wall }
    Color32 MaterialPixel(Material role, int f, int x, int y)
    {
        switch (role)
        {
            case Material.Water: return Sample(materials.water, x, y - 2*f);
            case Material.Shallow: return Sample(materials.shallow, x, y - 2*f);
            case Material.Curtain:
                return rockFrames != null && rockFrames.Length == FrameCount
                    ? Sample(rockFrames[f], x, y) : Sample(materials.curtain, x, y - 4*f);
            case Material.Lip:
                if (y < 3) return MaterialPixel(Material.Water,f,x,y);
                if (y < 5) return new Color32(106,200,207,255);
                if (y < 7) return new Color32(230,251,241,255);
                if (y == 7) return new Color32(185,237,235,(byte)(Sample(materials.foam,x-2*f,y).r>190?220:60));
                return new Color32(0,0,0,0);
            case Material.Impact:
                if (y < 22) return new Color32(0,0,0,0);
                var hit=Sample(materials.foam,x-2*f,y);
                hit.a=(byte)Mathf.Clamp((y-21)*28,0,240); return hit;
            case Material.Foam:
                var foamPixel=Sample(materials.foam,x-2*f,y+2*f);
                foamPixel.a=y<10?(byte)((10-y)*20):(byte)0; return foamPixel;
            case Material.Bank: return Sample(materials.bank,x,y);
            default: return Sample(materials.wall,x,y);
        }
    }
    static Color32 Over(Color32 under, Color32 over)
    {
        Color bottom=under,top=over;float alpha=top.a+bottom.a*(1-top.a);
        if(alpha<=0)return new Color32(0,0,0,0);
        Color mixed=(top*top.a+bottom*(bottom.a*(1-top.a)))/alpha;mixed.a=alpha;return mixed;
    }
    static readonly Vector2Int[] Flow = { Vector2Int.up, new Vector2Int(1,1), Vector2Int.right, new Vector2Int(1,-1), Vector2Int.down, new Vector2Int(-1,-1), Vector2Int.left, new Vector2Int(-1,1) };

    public Sprite[] Get(long key)
    {
        if (pieces.TryGetValue(key, out var found) && found[0] != null) return found;
        if (!IsValid) return null;
        int s = pixelsPerCell;
        var atlas = new Texture2D(s * FrameCount, s, TextureFormat.RGBA32, false)
        { name = name + " composite", filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.HideAndDontSave };
        var sprites = new Sprite[FrameCount];
        var output = new Color32[s * FrameCount * s];
        bool soft=environment!=null&&(key&3)!=2;
        var shore=soft?environment.ShoreFor(key,s):null;
        for (int frame = 0; frame < FrameCount; frame++)
        {
            for (int y = 0; y < s; y++) for (int x = 0; x < s; x++)
            {
                var pixel=Compose(key,frame,x,y);
                if(soft)pixel=environment.Finish(key,x,y,s,pixel,shore[y*s+x]);
                output[(s - 1 - y) * s * FrameCount + frame * s + x] = pixel;
            }
            sprites[frame] = Sprite.Create(atlas, new Rect(frame*s,0,s,s), new Vector2(.5f,.5f), s, 0, SpriteMeshType.FullRect);
            sprites[frame].name = $"{name}_{key:X}_{frame}";
            sprites[frame].hideFlags = HideFlags.HideAndDontSave;
        }
        atlas.SetPixels32(output); atlas.Apply(false, false);
        atlases.Add(atlas); pieces[key] = sprites;
        return sprites;
    }

    Color32 Compose(long key, int f, int x, int y)
    {
        int s = pixelsPerCell, kind = (int)(key & 3);
        if (kind == 2)
        {
            int direction = (int)(key >> 2 & 3), bits = (int)(key >> 4);
            int extended=(int)(key>>24&15);
            if(extended!=0)direction=extended-1;
            int depthBand=(int)(key>>36&3);
            Color32 LipPixel(int xx,int yy)
            {var pixel=MaterialPixel(Material.Lip,f,xx,yy);return environment!=null&&yy<3?environment.Tint(pixel,depthBand):pixel;}
            bool Edge(int side) => (bits & 1 << side) != 0;
            bool Water(int side) => (bits & 1 << (8 + side)) != 0;
            if(direction>=3)
            {
                int quadrant=(direction-3)%4;
                float qx=quadrant==1||quadrant==3?s-1-x:x;
                float qy=quadrant>=2?s-1-y:y;
                float depth;
                if(direction>=11)depth=(qx+qy)*.70710678f-6.6f;
                else if(direction>=7)depth=s-1-Mathf.Sqrt((s-1-qx)*(s-1-qx)+(s-1-qy)*(s-1-qy));
                else depth=Mathf.Sqrt(qx*qx+qy*qy);
                var surface=MaterialPixel(Material.Water,f,x,y);
                if(environment!=null)surface=environment.Tint(surface,depthBand);
                if(depth<0||depth>s+7)return surface;
                int u=Mathf.Clamp(Mathf.FloorToInt(depth),0,s-1);
                int along=(x+y)%s;
                if(depth>=s)return Over(surface,MaterialPixel(Material.Foam,f,along,(int)(depth-s)));
                var curved=MaterialPixel(Material.Curtain,f,x,y);
                if(u<8)curved=Over(curved,LipPixel(along,u));
                if(u>=s-10)curved=Over(curved,MaterialPixel(Material.Impact,f,along,u));
                return curved;
            }
            if (direction != 0)
            {
                int u = direction == 2 ? s-1-x : x;
                var side = MaterialPixel(Material.Curtain,f,direction == 2 ? s-1-x : x,y);
                if (u < 8) side = Over(side, LipPixel(y,u));
                if (u >= s-10) side = Over(side, MaterialPixel(Material.Impact,f, y, u));
                if (!continuousRockFace&&(Edge(0) && y < 3 || Edge(2) && y >= s-3)) side = Sample(materials.wall,x,y);
                return side;
            }
            var c = MaterialPixel(Material.Curtain,f, x, y);
            if (Edge(0) && Water(0)) c = Over(c, LipPixel(x,y));
            if (Edge(2) && Water(2)) c = Over(c, MaterialPixel(Material.Impact,f, x, y));
            if (!continuousRockFace&&(Edge(3) && x < 3 || Edge(1) && x >= s-3)) c = Sample(materials.wall,x,y);
            return c;
        }
        int flowIndex = (int)(key >> 2 & 15);
        var flow = flowIndex > 0 ? Flow[flowIndex-1] : Vector2Int.zero;
        int speed = (key & 1L << 6) != 0 ? 4 : 2;
        // Use source frame zero with a spatial scroll, retaining one phase across the surface.
        var color = Sample(kind == 1 ? materials.shallow : materials.water, x-flow.x*f*speed,y+flow.y*f*speed);
        int[] dist = {y,s-1-x,s-1-y,x};
        for (int side = 0; side < 4; side++)
        {
            int relation = (int)(key >> (7+3*side) & 7);
            if (environment==null&&relation == 0 && dist[side] < 3) color = Sample(materials.bank,x,y);
            if ((relation == 4 || relation == 3) && dist[side] < 10)
            {
                int u = side % 2 == 0 ? x : y;
                color = Over(color, MaterialPixel(Material.Foam,f,u,dist[side]));
            }
            if (relation == 2 && dist[side] < 3) color = new Color32(210,245,240,255);
        }
        // A missing diagonal with water on both cardinal sides is an inside bank corner.
        for (int corner=0;environment==null&&corner<4;corner++)
        {
            if ((key & 1L << (19+corner)) == 0) continue;
            int a=corner, b=(corner+1)%4;
            if (((key >> (7+3*a)) & 7) == 0 || ((key >> (7+3*b)) & 7) == 0) continue;
            if (dist[a]*dist[a]+dist[b]*dist[b] < 12) color=Sample(materials.bank,x,y);
        }
        return color;
    }

    public void ClearCache()
    {
        foreach (var frames in pieces.Values) foreach (var sprite in frames) Release(sprite);
        foreach (var texture in atlases) Release(texture);
        pieces.Clear(); pixels.Clear(); atlases.Clear();
    }
    static void Release(UnityEngine.Object obj)
    {
        if (obj == null) return;
        if (Application.isPlaying) Destroy(obj); else DestroyImmediate(obj);
    }
    void OnDisable() => ClearCache();
#if UNITY_EDITOR
    void OnValidate()
    {
        UnityEditor.EditorApplication.delayCall += () =>
        {
            if (this == null) return;
            ClearCache();
            NeoRiverTile.RefreshAll(UnityEngine.Object.FindObjectsByType<UnityEngine.Tilemaps.Tilemap>());
        };
    }
#endif
}
