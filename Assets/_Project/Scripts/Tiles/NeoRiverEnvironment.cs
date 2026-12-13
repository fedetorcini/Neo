using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

/// <summary>Lake-style bands from the river mask. Never inspects terrain below the river.</summary>
[CreateAssetMenu(menuName="Neo/Tiles/Profundidad y reposo del río")]
public sealed class NeoRiverEnvironment : ScriptableObject
{
    public TileBase[] otherWaterTiles=Array.Empty<TileBase>();
    [Tooltip("Brillo de las tres bandas: borde, un tile hacia adentro, centro profundo. No depende de la altura.")]
    public Vector3 depthBrightness=new Vector3(1,.78f,.56f);
    [Range(.1f,.5f),Tooltip("Ancho de la unión entre bandas, en fracciones de celda.")]
    public float bandTransitionWidth=.25f;
    [Tooltip("Velocidad por altura N0/N1/N2/N3. Cada tramo conserva su fase común.")]
    public Vector4 levelSpeed=new Vector4(.35f,.55f,.8f,1);
    readonly Dictionary<(long,int),ShorePixel[]> shores=new Dictionary<(long,int),ShorePixel[]>();
    static readonly int[] Dither={0,8,2,10,12,4,14,6,3,11,1,9,15,7,13,5};
    static readonly Vector3Int[] Neighbours={new Vector3Int(0,1,0),new Vector3Int(1,1,0),new Vector3Int(1,0,0),new Vector3Int(1,-1,0),new Vector3Int(0,-1,0),new Vector3Int(-1,-1,0),new Vector3Int(-1,0,0),new Vector3Int(-1,1,0)};
    public struct ShorePixel { public float blend; public byte band; public bool clipped; }
    public float Speed(int level)=>Mathf.Max(.05f,levelSpeed[Mathf.Clamp(level,0,3)]);
    public bool IsWater(TileBase tile)=>tile!=null&&(tile is NeoRiverTile||Array.IndexOf(otherWaterTiles,tile)>=0);

    /// <summary>Same three-ring convention as NeoShoreTile: shore=0, next ring=1, then 2.</summary>
    public int BandAt(Tilemap map,Vector3Int p)
    {
        if(!IsWater(map.GetTile(p)))return -1;
        for(int radius=1;radius<3;radius++)
            for(int dx=-radius;dx<=radius;dx++)for(int dy=-radius;dy<=radius;dy++)
                if((Mathf.Abs(dx)==radius||Mathf.Abs(dy)==radius)&&!IsWater(map.GetTile(p+new Vector3Int(dx,dy,0))))return radius-1;
        return 2;
    }

    /// <summary>Band in bits 52..53; equal/deeper neighbours in bits 54..61.</summary>
    public long Encode(Tilemap river,Vector3Int p,int level)
    {
        int band=Mathf.Max(0,BandAt(river,p));long key=(long)band<<52;
        // Altitude affects playback, not the distance-based art key.
        for(int i=0;i<8;i++)if(BandAt(river,p+Neighbours[i])>=band)key|=1L<<(54+i);
        return key;
    }

    public ShorePixel[] ShoreFor(long key,int size)
    {
        long signature=(key>>52)&1023;
        if(shores.TryGetValue((signature,size),out var cached))return cached;
        int band=(int)(signature&3),mask=(int)(signature>>2);
        bool Deep(int n)=>(mask&1<<n)!=0;
        var quarters=new[]{NeoShoreTile.QuarterFor(Deep(6),Deep(0),Deep(7)),NeoShoreTile.QuarterFor(Deep(2),Deep(0),Deep(1)),NeoShoreTile.QuarterFor(Deep(6),Deep(4),Deep(5)),NeoShoreTile.QuarterFor(Deep(2),Deep(4),Deep(3))};
        var result=new ShorePixel[size*size];
        for(int y=0;y<size;y++)for(int x=0;x<size;x++)
        {
            bool right=x>=size/2,bottom=y>=size/2;
            float h=right?size-x-.5f:x+.5f,v=bottom?size-y-.5f:y+.5f;
            var quarter=quarters[(bottom?2:0)+(right?1:0)];float distance=size;
            switch(quarter)
            {
                case NeoShoreTile.Quarter.OpenVertical:distance=v;break;
                case NeoShoreTile.Quarter.OpenHorizontal:distance=h;break;
                case NeoShoreTile.Quarter.InnerCorner:distance=Mathf.Sqrt(h*h+v*v);break;
                case NeoShoreTile.Quarter.OuterCorner:
                    float radius=size*.25f;
                    distance=h<radius&&v<radius?radius-Mathf.Sqrt((radius-h)*(radius-h)+(radius-v)*(radius-v)):Mathf.Min(h,v);break;
            }
            result[y*size+x]=new ShorePixel{band=(byte)band,blend=Mathf.SmoothStep(0,1,Mathf.Clamp01(distance/(size*bandTransitionWidth))),clipped=band==0&&distance<0};
        }
        shores[(signature,size)]=result;return result;
    }

    public Color32 Tint(Color32 color,int band)
    {
        float brightness=Mathf.Clamp01(depthBrightness[Mathf.Clamp(band,0,2)]);
        if(color.b>color.r*1.2f&&color.g>color.r*1.2f)
            color=new Color32((byte)(color.r*brightness),(byte)(color.g*brightness),(byte)(color.b*brightness),color.a);
        return color;
    }
    public Color32 Finish(long key,int x,int y,int size,Color32 color,ShorePixel shore)
    {
        if(shore.clipped)return new Color32(0,0,0,0);
        var deep=Tint(color,shore.band);
        if(shore.blend>=1)return deep;
        Color shallow=shore.band>0?(Color)Tint(color,shore.band-1):Color.Lerp(color,new Color(.4f,.82f,.9f),.2f);
        float steps=shore.blend*8;
        float t=(Mathf.Floor(steps)+(steps-Mathf.Floor(steps)>(Dither[(y&3)*4+(x&3)]+.5f)/16?1:0))/8;
        Color result=Color.Lerp(shallow,deep,t);result.a=1;return result;
    }
    public void Clear()=>shores.Clear();
    void OnDisable()=>Clear();
#if UNITY_EDITOR
    void OnValidate()=>UnityEditor.EditorApplication.delayCall+=()=>
    {
        if(this==null)return;Clear();
        foreach(var profile in Resources.FindObjectsOfTypeAll<NeoRiverVisualProfile>())profile.ClearCache();
        NeoRiverTile.RefreshAll(UnityEngine.Object.FindObjectsByType<Tilemap>());
    };
#endif
}
