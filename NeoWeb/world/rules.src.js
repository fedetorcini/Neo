// Núcleo determinista. Índices de casilla de 0 a 164, por filas.
const directions='dsaw', delta=[1,15,-1,-15];
function fresh(m,selected){
 return {chapter:m.chapter,quest:m.quest,player:m.start,pet:m.trail,selected,active:0,direction:1,
  stones:m.stones.slice(),values:m.values.slice(),progress:0,moves:0,found:0};
}
function occupied(s){return s.active?s.pet:s.player}
function plates(m,s){return m.plates.every(p=>s.stones.includes(p))}
function open(m,s,p){
 const t=m.terrain[p];
 if(t==='!')return plates(m,s);
 if(t>='0'&&t<='9')return !!s.values[+t];
 return t==='.'||t==='='||t==='*';
}
function arrow(m,j){
 const v=(m.nodes[j+1]??m.finish)-m.nodes[j];
 return v===1||v>0&&v<15?0:v>=15?1:v<=-15?3:2;
}
function neighbors(m,j){
 const result=[j];
 for(const d of delta){
  for(let p=m.nodes[j]+d;p>14&&p<150&&p%15!==0&&p%15!==14;p+=d){
   const k=m.nodes.indexOf(p);
   if(k!==-1){result.push(k);break}
  }
 }
 return result;
}
function solved(m,s){
 switch(m.mode){
 case 'push': return plates(m,s);
 case 'circuit':return s.values.every((v,j)=>v===arrow(m,j));
 case 'tide':return s.progress===1;
 case 'echo':return s.progress===m.sequence.length;
 case 'memory':return s.values.every(v=>v===2);
 case 'link':return plates(m,s)&&s.values.every(Boolean);
 default:return s.values.every(Boolean);
 }
}
function step(m,s,a,effect){
 if(m.quest&&solved(m,s))return 'done';
 if(a==='c'){
  [s.player,s.pet]=[s.pet,s.player];s.active=1-s.active;return 'ok';
 }
 const d=directions.indexOf(a),p=occupied(s),can=s.active&&effect===m.mode;
 if(d>=0){
  const by=delta[d];let to=p+by;
  if(!open(m,s,to))return 'wall';
  const k=s.stones.indexOf(to);
  if(k!==-1){
   if(!can)return 'pet';
   if(!open(m,s,to+by)||s.stones.includes(to+by))return 'rock';
   s.stones[k]=to+by;
  }
  while(m.terrain[to]==='*'&&open(m,s,to+by))to+=by;
  s.direction=d;s.moves++;
  s.player=s.active?p:to;
  s.pet=s.active?to:p;
  return 'ok';
 }
 if(a!=='e')return 'invalid';
 const j=m.nodes.indexOf(p),v=s.values;
 if(m.mode!=='free'&&!can)return 'pet';
 if(m.mode==='tide'&&p===m.finish&&v.every(Boolean)){s.progress=1;return 'ok'}
 if(j<0)return 'empty';
 switch(m.mode){
 case 'free':if(!v[j]){v[j]=1;s.found++}break;
 case 'circuit':v[j]=(v[j]+1)%4;break;
 case 'tide':
 case 'ice':if(v[j])return 'spent';v[j]=1;break;
 case 'echo':s.progress=j===m.sequence[s.progress]?s.progress+1:j===m.sequence[0]?1:0;break;
 case 'light':
 case 'link':for(const k of neighbors(m,j))v[k]^=1;break;
 case 'grow':{
  if(v[j])return 'spent';
  if(!s.progress&&j!==0)return 'seed';
  if(s.progress&&!delta.includes(p-m.nodes[v.indexOf(s.progress)]))return 'chain';
  v[j]=++s.progress;break;
 }
 case 'memory':{
  if(v[j]===2)return 'spent';
  if(v.filter(x=>x===1).length===2)v.forEach((x,k)=>{if(x===1)v[k]=0});
  if(v[j])return 'spent';
  const k=v.indexOf(1);v[j]=1;
  if(k!==-1&&m.sequence[j]===m.sequence[k])v[j]=v[k]=2;
  break;
 }
 default:return 'empty';
 }
 s.moves++;
 return 'ok';
}
// El recorrido táctil nunca empuja una roca a espaldas del jugador.
function path(m,s,target,effect){
 const start=occupied(s),queue=[[start,'']],seen=new Set([start]);
 for(const [p,keys] of queue){
  if(p===target)return keys;
  for(const a of directions){
   const copy={...s,stones:s.stones.slice(),[s.active?'pet':'player']:p};
   if(step(m,copy,a,effect)!=='ok'||copy.stones.some((v,j)=>v!==s.stones[j]))continue;
   const next=occupied(copy);if(seen.has(next))continue;
   seen.add(next);queue.push([next,keys+a]);
  }
 }
 return null;
}


