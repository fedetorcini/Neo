using System;
using System.Collections.Generic;
using System.Linq;
using static System.Math;

namespace NeoCauce
{
    [Serializable] public class BossBook { public Boss[] bosses; }
    [Serializable] public class Boss
    {
        public int id, level;
        public int[] escorts;
        public string region, title, pulse, shape, effect, tint, terrain;
    }
    [Serializable] public class Fighter
    {
        public int id, level, cell, maxHp, hp, attack, defense, speed, energy, shield;
        public bool enemy, leader;
        public int burn, slow, weaken, haste;
        public int[] cd;
        public int Status(string effect)
        {
            switch (effect)
            {
                case "burn": return burn;
                case "slow": return slow;
                case "weaken": return weaken;
                case "haste": return haste;
                default: return -1;
            }
        }
        public void Inflict(string effect)
        {
            switch (effect)
            {
                case "burn": burn=2; break;
                case "slow": slow=2; break;
                case "weaken": weaken=2; break;
            }
        }
    }
    [Serializable] public class BattleState
    {
        public int chapter, round=1, cursor, phase=1, origin=-1;
        public bool moved;
        public string result="";
        public List<int> danger=new List<int>();
        public int[] order;
        public Fighter[] units;
        public List<string> log=new List<string>();
    }
    public struct Choice { public int score, cell, skill, target; }

    // No scene references or clock. Serialize state after Move, Undo, Wait or Act.
    public class Combat
    {
        readonly Roster roster;
        readonly BossBook book;
        public BattleState state;
        public readonly List<string> events=new List<string>();
        public Boss Boss { get { return book.bosses[state.chapter]; } }
        Fighter[] Units { get { return state.units; } }
        public Fighter Active { get { return Units[state.order[state.cursor]]; } }
        public Unit Info(Fighter u) { return roster.units[u.id-1]; }
        public Combat(Roster roster, BossBook book) { this.roster=roster; this.book=book; }
        public static int Distance(int a,int b) { return Abs(a%7-b%7)+Abs(a/7-b/7); }
        static bool Friendly(Skill k) { return k.effect=="heal" || k.effect=="guard" || k.effect=="haste"; }
        Fighter Make(Member m,int cell,bool enemy=false,bool leader=false)
        {
            StatBlock a=Growth.Stats(roster.units[m.id-1],m);
            int pct=!enemy?100:leader?110+state.chapter*4:59+state.chapter*3;
            int hp=a.hp*pct/100;
            return new Fighter { id=m.id, level=m.level, cell=cell, enemy=enemy, leader=leader,
                maxHp=hp, hp=hp, attack=a.attack*(enemy?69+state.chapter*3:100)/100,
                defense=a.defense, speed=a.speed, energy=3, cd=new int[roster.units[m.id-1].skills.Length] };
        }
        public BattleState Start(int chapter,Member[] team)
        {
            state=new BattleState { chapter=chapter };
            events.Clear();
            var list=team.Take(3).Select((m,i)=>Make(m,new[]{14,7,21}[i])).ToList();
            int[] ids={Boss.id,Boss.escorts[0],Boss.escorts[1]};
            for(int i=0;i<3;i++)
                list.Add(Make(new Member{id=ids[i],level=Boss.level},new[]{20,13,27}[i],true,i==0));
            state.units=list.ToArray();
            state.order=Enumerable.Range(0,Units.Length).OrderByDescending(i=>Units[i].speed).ToArray();
            Begin();
            return state;
        }
        public void Resume(BattleState snapshot) { state=snapshot; events.Clear(); }
        void Say(string text)
        {
            events.Add(text);
            state.log.Add(text);
            if(state.log.Count>12) state.log.RemoveAt(0);
        }
        int[] Distances(int from,int goal=-1)
        {
            var d=Enumerable.Repeat(99,35).ToArray();
            var q=new Queue<int>();
            q.Enqueue(from);
            d[from]=0;
            while(q.Count>0)
            {
                int p=q.Dequeue();
                foreach(int t in new[]{p-7,p-1,p+1,p+7})
                {
                    if(t<0 || t>=35 || Distance(p,t)!=1 || d[t]!=99 || Boss.terrain[t]=='#') continue;
                    if(t!=goal && Units.Any(u=>u!=Active && u.hp>0 && u.cell==t)) continue;
                    d[t]=d[p]+1;
                    q.Enqueue(t);
                }
            }
            return d;
        }
        public int[] Moves()
        {
            if(state.result!="" || state.moved) return new int[0];
            Fighter a=Active;
            int[] d=Distances(a.cell);
            int steps=2+(a.haste>0?1:0)-(a.slow>0?1:0);
            return Enumerable.Range(0,35).Where(i=>d[i]>0 && d[i]<=steps).ToArray();
        }
        public bool Move(int cell)
        {
            if(!Moves().Contains(cell)) return false;
            Active.cell=cell;
            state.moved=true;
            return true;
        }
        public bool Undo()
        {
            if(state.result!="" || !state.moved) return false;
            Active.cell=state.origin;
            state.moved=false;
            return true;
        }
        public bool Available(int i)
        {
            Fighter a=Active;
            Skill[] skills=Info(a).skills;
            if(i<0 || i>=skills.Length || state.result!="") return false;
            return a.level>=skills[i].level && a.energy>=skills[i].cost && a.cd[i]==0;
        }
        public bool CanAct(int i,int j)
        {
            if(!Available(i) || j<0 || j>=Units.Length) return false;
            Fighter a=Active,t=Units[j];
            Skill k=Info(a).skills[i];
            return t.hp>0 && Friendly(k)==(a.enemy==t.enemy) && Distance(a.cell,t.cell)<=k.range;
        }
        public int[] Targets(int i)
        {
            return Enumerable.Range(0,Units.Length).Where(j=>CanAct(i,j)).ToArray();
        }
        public int Preview(int i,int j)
        {
            Fighter a=Active,t=Units[j];
            Skill k=Info(a).skills[i];
            Passive p=Info(a).passive;
            int raw=a.attack*k.power/100;
            if(k.effect=="haste") return 25;
            if(k.effect=="heal") return Min(t.maxHp-t.hp,raw*(100+(p.effect=="vitality"?p.power:0))/100);
            if(k.effect=="guard") return Max(0,Min(raw,t.maxHp/2-t.shield));
            int pct=100+(a.haste>0?25:0)-(a.weaken>0?25:0)+(Boss.terrain[a.cell]=='*'?20:0);
            if((p.effect=="focus" && !state.moved)||(p.effect=="fierce" && a.hp*2<=a.maxHp)) pct+=p.power;
            Passive armor=Info(t).passive;
            if(armor.effect=="armor") pct-=armor.power;
            int match=Growth.Matchup(Info(a).type,Info(t).type);
            return Max(3,(raw-t.defense*45/100)*pct*match/10000);
        }
        static void Heal(Fighter u,int n) { u.hp=Min(u.maxHp,u.hp+n); }
        int Hurt(Fighter u,int n)
        {
            int loss=Min(u.hp,Max(0,n-u.shield));
            u.shield=Max(0,u.shield-n);
            u.hp-=loss;
            if(u.hp==0)
            {
                Say(Info(u).name+" se retiró.");
                if(u.leader) state.danger.Clear();
            }
            else if(u.leader && state.phase==1 && u.hp*100<=u.maxHp*60)
            {
                state.phase=2;
                Say("Fase 2 · "+Boss.pulse);
            }
            return loss;
        }
        public bool Act(int i,int j)
        {
            if(!CanAct(i,j)) return false;
            Fighter a=Active,t=Units[j];
            Skill k=Info(a).skills[i];
            int v=Preview(i,j);
            events.Clear();
            Say(Info(a).name+" → "+Info(t).name+" · "+k.name);
            a.energy-=k.cost;
            a.cd[i]=k.cooldown+1;
            switch(k.effect)
            {
                case "guard": t.shield+=v; break;
                case "heal": Heal(t,v); break;
                case "haste": t.haste=t==a?3:2; break;
                default:
                    int loss=Hurt(t,v);
                    if(k.effect=="drain") Heal(a,loss/2);
                    if(t.hp>0) t.Inflict(k.effect);
                    if(k.effect=="burst")
                        for(int h=0;h<Units.Length;h++)
                        {
                            Fighter u=Units[h];
                            if(u.hp>0 && u.enemy==t.enemy && Distance(t.cell,u.cell)==1)
                                Hurt(u,Max(1,Preview(i,h)*65/100));
                        }
                    break;
            }
            Finish();
            return true;
        }
        public void Wait()
        {
            if(state.result!="") return;
            Fighter a=Active;
            events.Clear();
            Say(Info(a).name+" recuperó energía.");
            a.energy=Min(6,a.energy+1);
            a.shield=Max(a.shield,a.maxHp/12);
            Finish();
        }
        void Begin()
        {
            Fighter a=Active;
            state.origin=a.cell;
            state.moved=false;
            for(int i=0;i<a.cd.Length;i++) a.cd[i]=Max(0,a.cd[i]-1);
            if(state.round>1) a.energy=Min(6,a.energy+2);
            Passive p=Info(a).passive;
            if(p.effect=="regen") Heal(a,a.maxHp*p.power/100);
            if(a.leader && state.danger.Count>0)
            {
                Say(Boss.pulse+" · "+(Boss.effect=="burn"?"Quemadura":Boss.effect=="slow"?"Lentitud":"Debilidad"));
                foreach(Fighter t in Units)
                    if(!t.enemy && t.hp>0 && state.danger.Contains(t.cell))
                    {
                        Hurt(t,t.maxHp*12/100);
                        if(t.hp>0) t.Inflict(Boss.effect);
                    }
                state.danger.Clear();
                Over();
            }
        }
        void Warn()
        {
            Fighter a=Active;
            Fighter t=Units.Where(u=>u.hp>0 && !u.enemy).OrderBy(u=>Distance(a.cell,u.cell)).First();
            for(int p=0;p<35;p++)
            {
                int x=Abs(t.cell%7-p%7), y=Abs(t.cell/7-p/7);
                bool hit=Boss.shape=="row"?y==0:Boss.shape=="column"?x==0:Boss.shape=="cross"?x+y<=1:
                    Boss.shape=="diagonal"?x==y:x==y || x+y<=1;
                if(hit && Boss.terrain[p]!='#') state.danger.Add(p);
            }
            Say("Salí de las marcas antes de "+Boss.pulse+".");
        }
        bool Over()
        {
            if(!Units.Any(t=>t.hp>0 && !t.enemy)) state.result="lose";
            else if(!Units.Any(t=>t.hp>0 && t.enemy)) state.result="win";
            return state.result!="";
        }
        void Finish()
        {
            Fighter a=Active;
            if(Boss.terrain[a.cell]=='+') Heal(a,a.maxHp/10);
            if(a.burn>0) Hurt(a,a.maxHp*7/100);
            a.burn=Max(0,a.burn-1);
            a.slow=Max(0,a.slow-1);
            a.weaken=Max(0,a.weaken-1);
            a.haste=Max(0,a.haste-1);
            if(Over()) return;
            if(a.hp>0 && a.leader && state.phase==2) Warn();
            do
            {
                if(++state.cursor==state.order.Length)
                {
                    state.cursor=0;
                    if(++state.round>40) {state.result="lose"; Say("Se agotaron las 40 rondas."); return;}
                }
            } while(Active.hp==0);
            Begin();
        }
        public Choice Plan()
        {
            Fighter a=Active;
            int origin=a.cell;
            bool moved=state.moved;
            Choice best=new Choice{ score=-99999,cell=origin,skill=-1,target=-1 };
            foreach(int cell in new[]{origin}.Concat(Moves()))
            {
                a.cell=cell;
                state.moved=moved || cell!=origin;
                int reach=Units.Where(u=>u.hp>0 && a.enemy!=u.enemy).Min(u=>Distances(cell,u.cell)[u.cell]);
                int bias=(Boss.terrain[cell]=='+' && a.hp<a.maxHp?8:0)-(!a.enemy && state.danger.Contains(cell)?21:0);
                int idle=bias-reach*4;
                if(idle>best.score) best=new Choice{score=idle,cell=cell,skill=-1,target=-1};
                for(int i=0;i<Info(a).skills.Length;i++)
                {
                    Skill k=Info(a).skills[i];
                    foreach(int j in Targets(i))
                    {
                        Fighter t=Units[j];
                        int v=Preview(i,j);
                        int score;
                        if(k.effect=="heal") score=v*85/100;
                        else if(k.effect=="guard") score=v*45/100;
                        else if(k.effect=="haste") score=t.haste>0?0:8;
                        else
                        {
                            score=Min(t.hp+t.shield,v)+(v>=t.hp+t.shield?48:0)+(t.leader?4:0);
                            if(k.effect=="burst") score+=Units.Count(u=>u.hp>0 && u.enemy==t.enemy && Distance(t.cell,u.cell)==1)*(v/2);
                            if(t.Status(k.effect)==0) score+=6;
                            if(k.effect=="drain") score+=Min(a.maxHp-a.hp,v/2);
                        }
                        if(score>0 && bias+score-reach>best.score)
                            best=new Choice{score=bias+score-reach,cell=cell,skill=i,target=j};
                    }
                }
            }
            a.cell=origin;
            state.moved=moved;
            return best;
        }
        public void Auto()
        {
            if(state.result!="") return;
            Choice p=Plan();
            if(p.cell!=Active.cell) Move(p.cell);
            if(!Act(p.skill,p.target)) Wait();
        }
    }
}
