using UnityEngine;

// Edge-only mask variation. Shared cell endpoints and all interior texels stay fixed.
public static class NeoOrganicTileEdges
{
    public static float Grain(int x,int y)
    {
        unchecked
        {
            uint n=(uint)((x/3)*73856093^(y/2)*19349663^83492791);
            n^=n>>13;n*=1274126177;n^=n>>16;
            return (n&65535)/65535f;
        }
    }
    public static bool[] Roughen(bool[] clean)
    {
        var result=(bool[])clean.Clone();
        for(int y=1;y<31;y++)for(int x=1;x<31;x++)
        {
            bool filled=clean[y*32+x];int distance=3;
            for(int dy=-2;dy<=2;dy++)for(int dx=-2;dx<=2;dx++)
            {
                int px=x+dx,py=y+dy,d=Mathf.Abs(dx)+Mathf.Abs(dy);
                if(d==0||d>2||px<0||px>=32||py<0||py>=32)continue;
                if(clean[py*32+px]!=filled)distance=Mathf.Min(distance,d);
            }
            float grain=Grain(x,y);
            if(filled&&((distance==1&&grain<.3f)||(distance==2&&grain<.07f)))result[y*32+x]=false;
            else if(!filled&&((distance==1&&grain>.65f)||(distance==2&&grain>.94f)))result[y*32+x]=true;
        }
        return result;
    }
    public static Color Earth(int x,int y)=>Color.Lerp(new Color(.36f,.29f,.17f),new Color(.53f,.43f,.25f),Grain(x,y));
}
