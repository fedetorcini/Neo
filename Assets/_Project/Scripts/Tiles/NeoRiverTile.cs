using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;

/// <summary>
/// River water with height levels. Paint water (deep or shallow) with the asset of each level and
/// waterfall cells where the river drops: every cell reads its neighbours and draws banks, the
/// current flowing toward the nearest drop, lips where water spills to a lower level, falling
/// sheets, splashes and foam. Waterfalls take any width and height; a fall painted between two
/// waters of different level side by side pours sideways.
/// Pieces are composed on demand from six shared 32 px materials and kept in memory, so every
/// combination exists; tilemaps holding river tiles are refreshed when a scene loads.
/// </summary>
[CreateAssetMenu(menuName = "Neo/Tiles/Río con niveles", fileName = "Rio_N0")]
public sealed class NeoRiverTile : TileBase
{
    public enum Kind { Agua, Bajo, Cascada }

    [Tooltip("Agua profunda, agua baja (se ve el lecho) o cascada (la caída entre dos niveles).")]
    public Kind kind;
    [Tooltip("Altura del agua. Las cascadas no usan nivel: lo toman del agua de arriba y de abajo.")]
    [Min(0)] public int level;
    [Tooltip("Hacia dónde corre el agua cuando no hay una caída cerca (por ejemplo, un río que sale del mapa).")]
    public Vector2Int defaultFlow = new Vector2Int(0, -1);
    public float framesPerSecond = 10;
    [Tooltip("Perfil de 32 px; comparte las seis bases de agua.")]
    public NeoRiverVisualProfile visualProfile;
    public NeoRiverEnvironment Environment => visualProfile != null ? visualProfile.environment : null;
    public enum FallDirection
    {
        Automatic, Frontal, East, West,
        OuterSE, OuterSW, OuterNE, OuterNW,
        InnerSE, InnerSW, InnerNE, InnerNW,
        DiagonalSE, DiagonalSW, DiagonalNE, DiagonalNW
    }
    [Tooltip("Permite resolver saltos ambiguos; Automatic conserva la detección por vecinos.")]
    public FallDirection fallDirection;

    public const int Frames = 16, Size = 32;
    const int SearchLimit = 1500, RapidsDistance = 1;

    /// <summary>Deep water and falls block the way; shallow water can be walked. For collider tools.</summary>
    public bool Walkable => kind == Kind.Bajo;

    // ---------------------------------------------------------------- neighbourhood

    enum Rel { Land, Same, Lower, Higher, FallIn, Variant }
    enum Fall { Frontal, ToEast, ToWest, OuterSE, OuterSW, OuterNE, OuterNW, InnerSE, InnerSW, InnerNE, InnerNW, DiagonalSE, DiagonalSW, DiagonalNE, DiagonalNW }

    static readonly Vector2Int[] Cardinals = { new Vector2Int(0, 1), new Vector2Int(1, 0), new Vector2Int(0, -1), new Vector2Int(-1, 0) }; // N E S W
    static readonly Vector2Int[] Diagonals = { new Vector2Int(1, 1), new Vector2Int(1, -1), new Vector2Int(-1, -1), new Vector2Int(-1, 1) }; // NE SE SW NW
    static readonly Vector2Int[] FlowDirs =
    {
        new Vector2Int(0, 1), new Vector2Int(1, 1), new Vector2Int(1, 0), new Vector2Int(1, -1),
        new Vector2Int(0, -1), new Vector2Int(-1, -1), new Vector2Int(-1, 0), new Vector2Int(-1, 1),
    };

    delegate NeoRiverTile Lookup(Vector3Int p);
    static Vector3Int V(Vector2Int d) => new Vector3Int(d.x, d.y, 0);
    static bool IsWater(NeoRiverTile t) => t != null && t.kind != Kind.Cascada;
    static bool IsFall(NeoRiverTile t) => t != null && t.kind == Kind.Cascada;

    /// <summary>Level of the first water found walking from p through waterfall cells, or -1.</summary>
    static int WaterLevelPast(Lookup at, Vector3Int p, Vector3Int step)
    {
        for (int i = 0; i < 8; i++)
        {
            p += step;
            var t = at(p);
            if (!IsFall(t)) return IsWater(t) ? t.level : -1;
        }
        return -1;
    }

    /// <summary>Waterfall cells in a row from p (p included) along +step and -step.</summary>
    static int FallRun(Lookup at, Vector3Int p, Vector3Int step)
    {
        int run = 1;
        for (var q = p + step; run < 16 && IsFall(at(q)); q += step) run++;
        for (var q = p - step; run < 16 && IsFall(at(q)); q -= step) run++;
        return run;
    }

    /// <summary>
    /// A fall between two waters of different level on its sides pours sideways; any other faces the camera.
    /// When there are different levels both above/below and left/right (a wide fall whose row ends at a lower
    /// pool on one side, or a tall side fall between two channels), the fall runs along its longer side:
    /// wider than tall faces the camera, taller than wide pours sideways.
    /// </summary>
    static Fall Orientation(Lookup at, Vector3Int p)
    {
        var tile = at(p);
        if (tile != null && tile.fallDirection != FallDirection.Automatic)
            return (Fall)((int)tile.fallDirection - 1);
        if (tile != null && tile.visualProfile != null && tile.visualProfile.cornerSupport)
        {
            bool n=IsFall(at(p+Vector3Int.up)),e=IsFall(at(p+Vector3Int.right)),s=IsFall(at(p+Vector3Int.down)),w=IsFall(at(p+Vector3Int.left));
            int Level(int x,int y){var t=at(p+new Vector3Int(x,y,0));return IsWater(t)?t.level:-1;}
            bool Lower(int ax,int ay,int bx,int by){int a=Level(ax,ay),b=Level(bx,by);return a>=0&&b>=0&&a<b;}
            if(n&&w&&!e&&!s)return Lower(-1,1,1,-1)?Fall.InnerNW:Fall.OuterSE;
            if(n&&e&&!w&&!s)return Lower(1,1,-1,-1)?Fall.InnerNE:Fall.OuterSW;
            if(s&&w&&!e&&!n)return Lower(-1,-1,1,1)?Fall.InnerSW:Fall.OuterNE;
            if(s&&e&&!w&&!n)return Lower(1,-1,-1,1)?Fall.InnerSE:Fall.OuterNW;
        }
        int west = WaterLevelPast(at, p, Vector3Int.left), east = WaterLevelPast(at, p, Vector3Int.right);
        if (west < 0 || east < 0 || west == east) return Fall.Frontal;
        int north = WaterLevelPast(at, p, Vector3Int.up), south = WaterLevelPast(at, p, Vector3Int.down);
        bool dropsToCamera = north >= 0 && south >= 0 && north > south;
        if (dropsToCamera && FallRun(at, p, Vector3Int.right) > FallRun(at, p, Vector3Int.up)) return Fall.Frontal;
        return west > east ? Fall.ToEast : Fall.ToWest;
    }

    static bool SameFall(Lookup at, Vector3Int p, Fall orientation) => IsFall(at(p)) && Orientation(at, p) == orientation;

    static bool Downstream(Fall orientation,Vector2Int d)
    {
        if(orientation==Fall.Frontal)return d.y<0;
        if(orientation==Fall.ToEast)return d.x>0;
        if(orientation==Fall.ToWest)return d.x<0;
        int quadrant=((int)orientation-3)%4;
        return quadrant==0?d.x>0||d.y<0:quadrant==1?d.x<0||d.y<0:quadrant==2?d.x>0||d.y>0:d.x<0||d.y>0;
    }

    Rel Relation(Lookup at, Vector3Int p, Vector2Int d)
    {
        var n = at(p + V(d));
        if (n == null) return Rel.Land;
        if (n.kind == Kind.Cascada)
        {
            var o = Orientation(at, p + V(d));
            bool pouringHere = Downstream(o,-d);
            return pouringHere ? Rel.FallIn : Rel.Same;
        }
        if (n.level < level) return Rel.Lower;
        if (n.level > level) return Rel.Higher;
        return n.kind == kind ? Rel.Same : Rel.Variant;
    }

    /// <summary>Whether water at p drops from there: a fall it feeds or a lower water beside it.</summary>
    static bool DropToward(Lookup at, Vector3Int p, int level, Vector2Int d)
    {
        var n = at(p + V(d));
        if (IsWater(n)) return n.level < level;
        if (!IsFall(n)) return false;
        var o = Orientation(at, p + V(d));
        return Downstream(o,d);
    }

    /// <summary>Breadth-first search through water of the same level for the nearest drop.</summary>
    bool FindFlow(Lookup at, Vector3Int start, out Vector2Int flow, out int distance)
    {
        flow = defaultFlow; distance = int.MaxValue;
        var parent = new Dictionary<Vector3Int, Vector3Int> { [start] = start };
        var queue = new Queue<Vector3Int>();
        queue.Enqueue(start);
        while (queue.Count > 0 && parent.Count < SearchLimit)
        {
            var p = queue.Dequeue();
            foreach (var d in Cardinals)
            {
                if (!DropToward(at, p, level, d)) continue;
                // Walk back to the start: the direction toward a cell a few steps along the path
                // (or toward the drop itself when it is close) gives smooth diagonals.
                var path = new List<Vector3Int> { p + V(d), p };
                while (path[path.Count - 1] != start) path.Add(parent[path[path.Count - 1]]);
                distance = path.Count - 2;
                var target = path[Mathf.Max(0, path.Count - 1 - 3)];
                flow = Quantise(target - start);
                return true;
            }
            foreach (var d in Cardinals)
            {
                var q = p + V(d);
                if (parent.ContainsKey(q)) continue;
                var t = at(q);
                if (!IsWater(t) || t.level != level) continue;
                parent[q] = p;
                queue.Enqueue(q);
            }
        }
        return false;
    }

    static Vector2Int Quantise(Vector3Int v)
    {
        float m = Mathf.Max(Mathf.Abs(v.x), Mathf.Abs(v.y));
        if (m == 0) return Vector2Int.zero;
        int Axis(int c) => Mathf.Abs(c) >= m * 0.4f ? (int)Mathf.Sign(c) : 0;
        return new Vector2Int(Axis(v.x), Axis(v.y));
    }

    // ---------------------------------------------------------------- piece key
    // Everything a piece depends on, packed in a long. Pieces never depend on the cell position.

    long KeyAt(Lookup at, Vector3Int p,Tilemap map)
    {
        long key = (long)kind;
        if (kind == Kind.Cascada)
        {
            var o = Orientation(at, p);
            // Keep legacy cardinal keys unchanged; extra shapes occupy previously unused bits.
            key |= (int)o<3?(long)o<<2:((long)o+1)<<24;
            bool Edge(Vector2Int d) => visualProfile!=null&&visualProfile.cornerSupport ? !IsFall(at(p+V(d))) : !SameFall(at,p+V(d),o);
            bool Land(Vector2Int d) => at(p + V(d)) == null;
            bool Water(Vector2Int d) => IsWater(at(p + V(d)));
            int bits = 0;
            for (int i = 0; i < 4; i++)
            {
                if (Edge(Cardinals[i])) bits |= 1 << i;
                if (Land(Cardinals[i])) bits |= 1 << (4 + i);
                if (Water(Cardinals[i])) bits |= 1 << (8 + i);
            }
            key|=(long)bits<<4;
            if(Environment!=null)
            {
                int low=int.MaxValue,high=0;
                foreach(var d in Cardinals)
                {int l=WaterLevelPast(at,p,V(d));if(l>=0){low=Mathf.Min(low,l);high=Mathf.Max(high,l);}}
                foreach(var d in Diagonals)
                {var t=at(p+V(d));if(IsWater(t)){low=Mathf.Min(low,t.level);high=Mathf.Max(high,t.level);}}
                if(low==int.MaxValue)low=high=level;
                key|=(long)Mathf.Clamp(low,0,15)<<28|(long)Mathf.Clamp(high,0,15)<<32;
                if(map!=null)key|=(long)Mathf.Max(0,Environment.BandAt(map,p))<<36;
            }
            return key;
        }
        int flowIndex = 0, rapids = 0;
        if (FindFlow(at, p, out var flow, out int distance) || flow != Vector2Int.zero)
        {
            flowIndex = 1 + System.Array.IndexOf(FlowDirs, new Vector2Int(Mathf.Clamp(flow.x, -1, 1), Mathf.Clamp(flow.y, -1, 1)));
            rapids = distance <= RapidsDistance ? 1 : 0;
        }
        key |= (long)flowIndex << 2 | (long)rapids << 6;
        for (int i = 0; i < 4; i++) key |= (long)Relation(at, p, Cardinals[i]) << (7 + 3 * i);
        for (int i = 0; i < 4; i++) if (at(p + V(Diagonals[i])) == null) key |= 1L << (19 + i);
        var style=Environment;
        if(style!=null&&map!=null)key|=style.Encode(map,p,level);
        return key;
    }

    Sprite[] Piece(Vector3Int position, ITilemap tilemap)
    {
        Lookup at = q => tilemap.GetTile(q) as NeoRiverTile;
        var map=tilemap.GetComponent<Tilemap>();
        if (visualProfile != null) return visualProfile.Get(KeyAt(at, position,map));
        return null;
    }

    // ---------------------------------------------------------------- TileBase

    public override void RefreshTile(Vector3Int position, ITilemap tilemap)
    {
        // Edges depend on neighbours, but the current depends on drops anywhere along the river:
        // refresh the whole river connected to this cell (8 neighbours, so erasing a cell also works).
        const int limit = 8000;
        var seen = new HashSet<Vector3Int> { position };
        var queue = new Queue<Vector3Int>();
        queue.Enqueue(position);
        tilemap.RefreshTile(position);
        while (queue.Count > 0 && seen.Count < limit)
        {
            var p = queue.Dequeue();
            for (int dx = -1; dx <= 1; dx++)
                for (int dy = -1; dy <= 1; dy++)
                {
                    var q = p + new Vector3Int(dx, dy, 0);
                    if (!seen.Add(q) || !(tilemap.GetTile(q) is NeoRiverTile)) continue;
                    tilemap.RefreshTile(q);
                    queue.Enqueue(q);
                }
        }
    }

    public override void GetTileData(Vector3Int position, ITilemap tilemap, ref TileData tileData)
    {
        var piece = Piece(position, tilemap);
        tileData.sprite = piece != null && piece.Length > 0 ? piece[0] : null;
        tileData.color = Color.white;
        tileData.transform = Matrix4x4.identity;
        tileData.flags = TileFlags.LockTransform | TileFlags.LockColor;
        tileData.colliderType = Tile.ColliderType.None; // Blocking stays on the Colliders tilemap.
    }

    public override bool GetTileAnimationData(Vector3Int position, ITilemap tilemap, ref TileAnimationData data)
    {
        var piece = Piece(position, tilemap);
        if (piece == null || piece.Length == 0) return false;
        data.animatedSprites = piece;
        data.animationSpeed = framesPerSecond*(kind==Kind.Cascada||Environment==null?1:Environment.Speed(level));
        data.animationStartTime = 0; // Every cell in step, so the current reads as one surface.
        return true;
    }

    // ---------------------------------------------------------------- refresh on load

    static readonly HashSet<NeoRiverTile> Loaded = new HashSet<NeoRiverTile>();
    public override void OnEnable() { base.OnEnable(); Loaded.Add(this); }
    public override void OnDisable() { Loaded.Remove(this); base.OnDisable(); }

#if UNITY_EDITOR
    public static void ClearGeneratedPieces()=>NeoRiverVisualProfile.ClearAllCaches();
    static bool refreshQueued;
    // Recompose after an Inspector change; tilemaps can't be refreshed inside OnValidate itself.
    void OnValidate()
    {
        if(refreshQueued)return;refreshQueued=true;
        UnityEditor.EditorApplication.delayCall+=()=>
        {
            refreshQueued=false;NeoRiverVisualProfile.ClearAllCaches();RefreshAll(Object.FindObjectsByType<Tilemap>());
        };
    }
#endif

    /// <summary>Recomposes every river cell of the given tilemaps (sprites live only in memory).</summary>
    public static void RefreshAll(IEnumerable<Tilemap> maps)
    {
        foreach (var map in maps)
            foreach (var tile in Loaded)
                if (tile != null && map != null && map.ContainsTile(tile)) { map.RefreshAllTiles(); break; }
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void RefreshOnSceneLoad() =>
        SceneManager.sceneLoaded += (scene, mode) => RefreshAll(Object.FindObjectsByType<Tilemap>());
}
