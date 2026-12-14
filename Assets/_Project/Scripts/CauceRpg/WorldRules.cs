using System;
using System.Collections.Generic;
using System.Linq;

namespace NeoCauce
{
    [Serializable] public sealed class WorldData { public WorldRegion[] regions; }
    [Serializable] public sealed class WorldRegion
    {
        public string name;
        public int guide;
        public string[] notes;
        public WorldMap[] maps;
    }
    [Serializable] public sealed class WorldMap
    {
        public int chapter, start, trail, finish;
        public string quest, mode, title, goal, terrain;
        public int[] stones, plates, nodes, values, sequence;
    }
    [Serializable] public sealed class WorldState
    {
        public string quest;
        public int chapter, player, pet, selected, active, direction, progress, moves, found;
        public int[] stones, values;

        public WorldState Copy()
        {
            WorldState copy=(WorldState)MemberwiseClone();
            copy.stones=(int[])stones.Clone();
            copy.values=(int[])values.Clone();
            return copy;
        }
    }
    [Serializable] public sealed class WorldExamples { public WorldExample[] cases; }
    [Serializable] public sealed class WorldExample
    {
        public string quest, actions;
        public int chapter;
        public WorldState state;
    }

    // Reglas sin reloj, entradas ni dependencias de Unity. Filas de 15, origen arriba a la izquierda.
    public static class WorldRules
    {
        public const int Width=15, Height=11;
        private const string Directions="dsaw";
        private static readonly int[] Delta={1,15,-1,-15};
        public static WorldState New(WorldMap m,int selected)
        {
            return new WorldState {
                chapter=m.chapter,quest=m.quest,player=m.start,pet=m.trail,selected=selected,
                direction=1,stones=(int[])m.stones.Clone(),values=(int[])m.values.Clone()
            };
        }
        public static int Occupied(WorldState s) { return s.active==1 ? s.pet : s.player; }
        public static bool Plates(WorldMap m,WorldState s) { return m.plates.All(p=>s.stones.Contains(p)); }
        public static bool Open(WorldMap m,WorldState s,int p)
        {
            if(p<0||p>=m.terrain.Length)return false;
            char tile=m.terrain[p];
            if(tile=='!')return Plates(m,s);
            if(tile>='0'&&tile<='9')return s.values[tile-'0']!=0;
            return tile=='.'||tile=='='||tile=='*';
        }
        public static int Arrow(WorldMap m,int j)
        {
            int shift=(j+1<m.nodes.Length?m.nodes[j+1]:m.finish)-m.nodes[j];
            return shift>0&&shift<15?0:shift>=15?1:shift<=-15?3:2;
        }
        public static IEnumerable<int> Neighbors(WorldMap m,int j)
        {
            yield return j;
            foreach(int d in Delta)
            {
                for(int p=m.nodes[j]+d;p>14&&p<150&&p%15!=0&&p%15!=14;p+=d)
                {
                    int k=Array.IndexOf(m.nodes,p);
                    if(k!=-1){yield return k;break;}
                }
            }
        }
        public static bool Solved(WorldMap m,WorldState s)
        {
            switch(m.mode)
            {
                case "push": return Plates(m,s);
                case "circuit":
                    for(int i=0;i<m.nodes.Length;i++)if(s.values[i]!=Arrow(m,i))return false;
                    return true;
                case "tide": return s.progress==1;
                case "echo": return s.progress==m.sequence.Length;
                case "memory": return s.values.All(v=>v==2);
                case "link": return Plates(m,s)&&s.values.All(v=>v!=0);
                default: return s.values.All(v=>v!=0);
            }
        }
        // effect es el código de la habilidad de campo de la criatura elegida.
        public static string Step(WorldMap m,WorldState s,string action,string effect)
        {
            if(m.quest!=""&&Solved(m,s))return "done";
            if(action=="c")
            {
                int old=s.player;s.player=s.pet;s.pet=old;s.active=1-s.active;
                return "ok";
            }
            if(string.IsNullOrEmpty(action)||action.Length!=1)return "invalid";
            int d=Directions.IndexOf(action[0]),p=Occupied(s);
            bool can=s.active==1&&effect==m.mode;
            if(d>=0)
            {
                int by=Delta[d],to=p+by;
                if(!Open(m,s,to))return "wall";
                int rock=Array.IndexOf(s.stones,to);
                if(rock!=-1)
                {
                    if(!can)return "pet";
                    if(!Open(m,s,to+by)||s.stones.Contains(to+by))return "rock";
                    s.stones[rock]=to+by;
                }
                while(m.terrain[to]=='*'&&Open(m,s,to+by))to+=by;
                s.direction=d;s.moves++;
                s.player=s.active==1?p:to;
                s.pet=s.active==1?to:p;
                return "ok";
            }
            if(action!="e")return "invalid";
            int j=Array.IndexOf(m.nodes,p);
            int[] v=s.values;
            if(m.mode!="free"&&!can)return "pet";
            if(m.mode=="tide"&&p==m.finish&&v.All(x=>x!=0))
            {
                s.progress=1;
                return "ok";
            }
            if(j<0)return "empty";
            switch(m.mode)
            {
                case "free":
                    if(v[j]==0){v[j]=1;s.found++;}
                    break;
                case "circuit":v[j]=(v[j]+1)%4;break;
                case "tide":
                case "ice":
                    if(v[j]!=0)return "spent";
                    v[j]=1;
                    break;
                case "echo":
                    s.progress=j==m.sequence[s.progress]?s.progress+1:j==m.sequence[0]?1:0;
                    break;
                case "light":
                case "link":
                    foreach(int k in Neighbors(m,j))v[k]^=1;
                    break;
                case "grow":
                    if(v[j]!=0)return "spent";
                    if(s.progress==0&&j!=0)return "seed";
                    if(s.progress!=0&&!Delta.Contains(p-m.nodes[Array.IndexOf(v,s.progress)]))return "chain";
                    v[j]=++s.progress;
                    break;
                case "memory":
                    if(v[j]==2)return "spent";
                    if(v.Count(x=>x==1)==2)for(int i=0;i<v.Length;i++)if(v[i]==1)v[i]=0;
                    if(v[j]!=0)return "spent";
                    int prev=Array.IndexOf(v,1);
                    v[j]=1;
                    if(prev!=-1&&m.sequence[j]==m.sequence[prev])v[j]=v[prev]=2;
                    break;
                default:return "empty";
            }
            s.moves++;
            return "ok";
        }
        public static string Path(WorldMap m,WorldState s,int target,string effect)
        {
            int start=Occupied(s);
            var pending=new Queue<int>();
            var routes=new Dictionary<int,string>{{start,""}};
            pending.Enqueue(start);
            while(pending.Count>0)
            {
                int p=pending.Dequeue();
                if(p==target)return routes[p];
                foreach(char a in Directions)
                {
                    WorldState copy=s.Copy();
                    if(copy.active==1)copy.pet=p;else copy.player=p;
                    if(Step(m,copy,a.ToString(),effect)!="ok"||!copy.stones.SequenceEqual(s.stones))continue;
                    int next=Occupied(copy);
                    if(routes.ContainsKey(next))continue;
                    routes.Add(next,routes[p]+a);
                    pending.Enqueue(next);
                }
            }
            return null;
        }
    }
}

