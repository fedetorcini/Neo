// Fuente de mapas. Coordenadas en base 15, origen en el extremo noroeste.
'use strict';
const fs=require('node:fs'),assert=require('node:assert/strict');
process.chdir(__dirname);
global.window=global;
global.CAMPAIGN=require('../story/campaign.json');
require('../story/story.js');
const modes=['push','circuit','tide','echo','light','ice','grow','memory','link'];
const guides=[5,39,31,12,47,16,1,45,42];
const goals=[
 'Empujá las rocas hasta los círculos dorados. Caminá contra una roca para moverla.',
 'Orientá las flechas de menor a mayor. La última apunta al sol. Usá la habilidad sobre cada flecha para girarla.',
 'Abrí las compuertas desde los mandos del mismo número. Cruzá los puentes que aparezcan.',
 'Tocá las vetas en el orden de la partitura. Si fallás, volvé a empezar la melodía.',
 'Encendé todos los faroles. Al tocar uno también cambiás a sus vecinos inmediatos de la misma fila y columna.',
 'Deslizate por el hielo. Frená sobre cada cristal y usá la habilidad para recogerlo.',
 'Cultivá las semillas en una sola cadena desde la estrella. Cada brote debe tocar el anterior por un lado.',
 'Encontrá las parejas de memorias. Al revelar una tercera carta, la pareja fallida se vuelve a ocultar.',
 'Llevá las rocas a los círculos para tender el puente. Cruzá y encendé todos los faroles. Cada uno cambia también los vecinos de su fila y columna.'
];
const fieldNotes=[
 ['En el barro hay dos huellas. Una tiene el contorno de una bota. La otra parece un abanico.','El puesto de Elio huele a lana mojada. Todavía cuelga un piloto de talle chico.','Hay migas en una grieta del puente. Un pico diminuto dejó dos marcas en la corteza.'],
 ['Alguien escribió en el banco «Nilo estuvo acá». Abajo, otra letra agregó «Presente».','En un frasco vacío quedó un círculo de sal. En la etiqueta se lee «Orilla sur».','Desde la claraboya se ve el patio donde Inés ensaya con las lentes.'],
 ['La ventana de la escuela asoma con la marea baja. Se ve el borde de un pizarrón.','Roque dejó atado el bote a un picaporte. La calle se convirtió en canal.','El agua hinchó las tablas del horno. La pala todavía descansa contra la pared.'],
 ['El aire de la galería te devuelve el ruido de tus pasos con un latido de atraso.','Una veta sostiene una burbuja inmóvil. Del otro lado suena el molino.','Hay una taza en la repisa del teléfono. El asa está reparada con alambre.'],
 ['En cada balcón queda un gancho para la vela de reserva.','Dos golondrinas hicieron nido entre el cable y el vidrio.','Del escenario llega el golpeteo del bastón de Alba. Están probando la acústica.'],
 ['Unos palos unidos por una cuerda marcan la ruta cuando baja la niebla.','En la cocina se seca un guante de cada color. León nunca tira los que quedan sueltos.','La nieve se hunde bajo tus pies. El agua del deshielo ya corre por debajo.'],
 ['Un cartel de Milo pide dejar una fruta para los pájaros. Los pájaros eligieron tres.','Sobre la mesa hay una tijera de podar y una libreta con dibujos de raíces.','Una gota tarda lo que dura una respiración en pasar de una hoja a otra.'],
 ['Cada balsa lleva un número de estante. Los libros se ordenan con la corriente.','Una cajita de botones hace de pisapapeles. En el fondo hay harina.','Un remo señala la hora de lectura. Los chicos se sientan en la borda.'],
 ['Las ramas del sauce llegan al agua. Cada punta escribe un círculo.','En la piedra queda la marca de una mano chica, justo a la altura de la tuya.','En el silencio de la sala distinguís el rumor de las nueve tomas.']
];
const regions=STORY.chapters.map((c,i)=>({name:c.place,guide:guides[i],notes:fieldNotes[i],maps:[]}));
const pos=(x,y)=>x+15*y, cells=a=>a.map(([x,y])=>pos(x,y));
const routes=[];
const floor=Array.from({length:165},(_,i)=>i<15||i>149||i%15===0||i%15===14?'#':'.');
function map(n,defaults={}){
 const chapter=Math.floor(n/10)-1,index=n%10-1,quest=index<0?'':'m'+n,mode=quest?modes[chapter]:'free';
 let m={chapter,quest,mode,title:quest?STORY.chapters[chapter].main[index].title:'Cuaderno de campo',goal:quest?goals[chapter]:'Buscá las tres páginas doradas y leelas sobre el terreno con Álex o tu compañero.',start:pos(2,5),trail:pos(1,5),stones:[],plates:[],nodes:[],values:[],sequence:[],finish:-1,terrain:floor.slice(),...defaults};
 // Escollos del perímetro. La prueba construye el recorrido sobre la topología final.
 for(let [x,y] of [[1,1],[13,9],[1,9],[13,1],[2,1],[12,9],[1,8],[13,2]])if((x*7+y+n)%3)m.terrain[pos(x,y)]='#';
 const ground=(symbol,points)=>cells(points).forEach(p=>m.terrain[p]=symbol);
 const wall=(x,bridge,ch)=>{for(let y=1;y<=9;y++)m.terrain[pos(x,y)]=y===bridge?ch:'~'};
 const blocks=(...a)=>ground('#',a);
 const route=[];
 const nodes=(a,v)=>{m.nodes=cells(a);m.values=v||a.map(()=>0)};
 const visit=(...a)=>a.forEach(i=>route.push([m.nodes[i],'e']));
 const push=(x,y,moves)=>route.push([pos(x,y),moves]);
 const finish=()=>{
   if(mode==='light'||mode==='link'){
    const buttons=route.filter(t=>t[1]==='e').map(t=>m.nodes.indexOf(t[0]));
    m.values.fill(1);
    for(const j of buttons) for(const k of connected(m,j))m.values[k]^=1;
   }
   for(const p of [m.start,m.trail,...m.nodes,...m.stones,...m.plates])if(m.terrain[p]==='#')m.terrain[p]='.';
   m.terrain=m.terrain.join('');
   regions[chapter].maps.push(m);routes.push({m,route});
 };
 return {m,ground,wall,blocks,nodes,visit,push,finish};
}
function connected(m,j){
 const at=m.nodes[j],res=[j];
 for(const d of [-1,1,-15,15])for(let p=at+d;p>14&&p<150&&p%15!==0&&p%15!==14;p+=d){
  const k=m.nodes.indexOf(p);if(k!==-1){res.push(k);break;}
 }
 return res;
}
for(let i=0;i<9;i++){
 const {m,wall,blocks,nodes,visit,finish}=map((i+1)*10);
 wall(4+i%2,2+i%6,'=');wall(9+i%3,8-i%6,'=');
 blocks([2,4],[3,7],[7,4+i%3],[8,1],[12,9],[12,1]);
 nodes([[2,2+i%2],[7,8-i%2],[12,2+i%4]]);visit(0,1,2);finish();
}
for(const [n,rocks,plates,walls,moves] of [
 [11,[[5,5]],[[9,5]],[[6,4],[7,4],[7,6],[10,6]],[[4,5,'dddd']]],
 [12,[[5,6],[10,3]],[[8,4],[11,6]],[[6,3],[7,3],[8,3],[9,4],[7,7],[6,7]],[[4,6,'ddd'],[8,7,'ww'],[10,2,'sss'],[9,6,'d']]],
 [13,[[4,3],[8,7],[11,4]],[[6,5],[5,7],[10,2]],[[4,4],[5,4],[8,4],[8,5],[9,5],[10,5],[10,6],[7,8]],[[3,3,'dd'],[6,2,'ss'],[9,7,'aaa'],[12,4,'a'],[10,5,'ww']]]
]){
 const {m,blocks,push,finish}=map(n);m.stones=cells(rocks);m.plates=cells(plates);blocks(...walls.filter(([x,y])=>n!==13||x!==10||y!==5));for(const args of moves)push(...args);finish();
}
for(const [n,path,turns] of [
 [21,[[4,5],[7,5],[7,2],[11,2]],[1,2,1]],
 [22,[[3,7],[3,3],[7,3],[7,7],[11,7],[11,4]],[2,0,1,3,1]],
 [23,[[3,3],[11,3],[11,8],[5,8],[5,5],[8,5],[8,7]],[3,1,2,0,1,2]]
]){
 const {m,blocks,nodes,visit,finish}=map(n);blocks([5,4],[6,4],[8,4],[9,4],[9,6],[10,6]);m.finish=pos(...path.pop());nodes(path);
 m.nodes.forEach((p,i)=>{let v=(m.nodes[i+1]??m.finish)-p;m.values[i]=([1,15,-1,-15].indexOf(Math.sign(v)*(Math.abs(v)>13?15:1))+4-turns[i])%4;for(let t=0;t<turns[i];t++)visit(i)});
 finish();
}
for(const [n,bridges,switches] of [
 [31,[[5,3],[10,7]],[[3,7],[7,2]]],
 [32,[[4,7],[8,2],[11,8]],[[3,2],[6,8],[10,5]]],
 [33,[[3,3],[6,7],[9,4],[12,2]],[[2,8],[4,2],[7,3],[10,8]]]
]){
 const {m,wall,blocks,nodes,visit,finish}=map(n);bridges.forEach(([x,y],i)=>wall(x,y,String(i)));nodes(switches);m.finish=pos(13,5);m.goal+=' Llegá al sol y activalo.';visit(...switches.map((_,i)=>i));visitEnd();finish();
 function visitEnd(){visitTarget(m.finish)}
 function visitTarget(p){const i=m.nodes.length;m.nodes.push(p);visit(i);m.nodes.pop()}
}
for(const [n,veins,notes] of [
 [41,[[3,4],[7,7],[11,3]],[0,2,1,2]],
 [42,[[5,2],[4,6],[10,7],[11,4]],[1,0,0,3,2]],
 [43,[[3,8],[5,4],[9,6],[12,3]],[3,0,2,1,3,1]]
]){
 const {m,blocks,nodes,visit,finish}=map(n);
 blocks([6,3],[6,4],[6,5],[8,6],[8,7],[8,8],[10,4],[4,4]);nodes(veins);m.sequence=notes;visit(...notes);finish();
}
for(const [n,lamps,taps] of [
 [51,[[4,5],[7,5],[10,5]],[0,2]],
 [52,[[5,3],[8,3],[11,3],[5,6],[8,6],[11,6]],[0,1,4]],
 [53,[[4,2],[7,2],[10,2],[4,5],[7,5],[10,5],[4,8],[7,8],[10,8]],[0,2,3,7,8]]
]){
 const {m,blocks,nodes,visit,finish}=map(n);blocks([3,3],[3,7],[12,5],[6,4],[9,6]);nodes(lamps);visit(...taps);finish();
}
for(const [n,stops,crystals] of [
 [61,[[9,5],[8,1],[13,2]],[[8,5],[8,2],[12,2]]],
 [62,[[7,5],[6,9],[12,8],[11,3],[7,4]],[[6,8],[11,8],[11,4],[8,4]]],
 [63,[[5,5],[4,1],[11,2],[10,8],[5,7],[6,3],[13,4]],[[4,2],[10,2],[10,7],[6,7],[6,4],[12,4]]]
]){
 const {m,blocks,nodes,visit,finish}=map(n);
 m.terrain=m.terrain.map((t,i)=>floor[i]==='.'?'*':t);blocks(...stops);
 nodes(crystals);visit(...crystals.map((_,i)=>i));finish();
}
for(const [n,beds] of [
 [71,[[5,5],[6,5],[7,5],[7,4],[8,4],[8,5],[9,5]]],
 [72,[[5,4],[6,4],[7,4],[7,5],[8,5],[8,6],[7,6],[6,6],[6,5],[5,5]]],
 [73,[[5,6],[5,5],[5,4],[6,4],[7,4],[7,3],[8,3],[9,3],[9,4],[9,5],[8,5],[7,5],[6,5],[6,6],[7,6],[8,6]]]
]){
 const {m,blocks,nodes,visit,finish}=map(n);blocks([3,4],[3,3],[4,3],[10,4],[10,5],[10,6],[6,7],[7,7],[8,7]);
 nodes(beds);visit(...beds.map((_,i)=>i));finish();
}
for(const [n,cards,symbols] of [
 [81,[[5,4],[9,4],[5,7],[9,7]],[1,2,2,1]],
 [82,[[4,3],[8,3],[11,3],[4,7],[8,7],[11,7]],[2,1,3,1,3,2]],
 [83,[[4,3],[6,3],[8,3],[10,3],[4,7],[6,7],[8,7],[10,7]],[3,1,4,2,4,3,2,1]]
]){
 const {m,wall,nodes,visit,finish}=map(n);wall(7,5,'=');nodes(cards);m.sequence=symbols;
 for(let i=1;i<=symbols.length/2;i++)visit(symbols.indexOf(i),symbols.lastIndexOf(i));finish();
}
for(const [n,rocks,plates,moves,lamps,taps] of [
 [91,[[4,5]],[[6,5]],[[3,5,'dd']],[[9,5],[11,5],[11,7]],[0,2]],
 [92,[[4,7]],[[6,4]],[[3,7,'dd'],[6,8,'www']],[[9,3],[12,3],[9,6],[12,6]],[0,1]],
 [93,[[4,3],[5,7]],[[6,5],[3,6]],[[3,3,'dd'],[6,2,'ss'],[6,7,'aa'],[3,8,'w']],[[9,3],[11,3],[13,3],[9,6],[11,6],[13,6]],[0,3,5]]
]){
 const {m,wall,nodes,push,visit,finish}=map(n);wall(7,7-(n%10),'!');m.stones=cells(rocks);m.plates=cells(plates);for(const a of moves)push(...a);nodes(lamps);visit(...taps);finish();
}
const data={regions};
const write=(name,value)=>fs.writeFileSync(name,JSON.stringify(value,null,2)+'\n');
write('world.json',data);
fs.writeFileSync('world.js',"// Generado con node world/build.cjs. Editá los fuentes .cjs y .src.js.\n(()=>{\n'use strict';\nconst data="+JSON.stringify(data)+";\n"+['rules','view'].map(f=>fs.readFileSync(f+'.src.js','utf8')).join('\n')+'\n})();\n');
require('./world.js');
const cases=[];
for(const {m,route} of routes){
 const s=WORLD.fresh(m,guides[m.chapter]);let actions='';
 function move(a){
   assert(!WORLD.solved(m,s));
   assert.equal(WORLD.step(m,s,a,m.mode),'ok',m.quest+' '+actions+' '+a);actions+=a;
 }
 if(m.quest)move('c');
 for(const [target,tail] of route){
  const path=WORLD.path(m,s,target,m.mode);
  assert.notEqual(path,null,m.quest+' '+actions+' hacia '+target);
  for(const a of path+tail)move(a);
 }
 assert(WORLD.solved(m,s),m.quest);cases.push({quest:m.quest,chapter:m.chapter,actions,state:s});
}
write('solutions.json',{cases});
console.log('Pruebas resueltas:',cases.length,'Recorridos:',cases.reduce((n,t)=>n+t.actions.length,0));



