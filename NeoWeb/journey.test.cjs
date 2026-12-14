// Prueba la navegación y el guardado sin navegador. Los adaptadores de vista
// de mapa y batalla se sustituyen por entradas reproducibles a sus motores.
const fs=require('node:fs'),vm=require('node:vm'),assert=require('node:assert/strict');
const element=()=>({innerHTML:'',insertAdjacentHTML(_,html){this.innerHTML+=html},close(){},showModal(){}});
const root=element(),dialog=element();
let disk;
const env={document:{addEventListener(){},querySelector:q=>q==='#modal'?dialog:root},
  scrollTo(){},requestAnimationFrame(){},structuredClone,localStorage:{getItem(){},setItem(k,v){disk=v}},
  cases:require('./world/solutions.json').cases,assert};
env.window=env;
const run=src=>vm.runInNewContext(src,env);
for(const file of [...fs.readFileSync(__dirname+'/index.html','utf8').matchAll(/script src="([^"]+)"/g)])
  run(fs.readFileSync(__dirname+'/'+file[1],'utf8'));
for(const [key,file] of Object.entries({CAMPAIGN:'story/campaign',RPG:'abilities/units',BOSSES:'battle/bosses'})){
  assert.deepEqual(JSON.parse(JSON.stringify(env[key])),require('./'+file+'.json'));
}
assert.deepEqual(JSON.parse(JSON.stringify(env.WORLD.data)),require('./world/world.json'));
for(const r of env.WORLD.data.regions) {
  for(const m of r.maps) {
    assert(fs.existsSync(__dirname+'/world/maps/'+(m.quest||'f'+m.chapter)+'.png'));
    if(m.quest) assert.equal(env.GROWTH.unit(r.guide).field.effect,m.mode);
  }
}
run(String.raw`
function press(pattern,container=app){
  const button=[...container.innerHTML.matchAll(/<button [^>]*data-id="(\d+)">([\s\S]*?)<\/button>/g)].find(m=>m[2].includes(pattern));
  assert(button,pattern);
  links.get(+button[1])();
}
let pendingTest;
const capture=(_,options)=>{pendingTest=options;return ()=>{}};
const rules=WORLD, Fight=BATTLE.Combat;
window.WORLD={start:capture};window.BATTLE={start:capture};
home();press('Nueva partida');press('Aventura',modal);
const scores=[], checkpoints={maps:[],battles:[],swaps:[]};
for(let i=0;i<9;i++){
  assert.equal(game.i,i);
  press('Entrar en');
  for(const q of chapters[i].main){
    assert(!app.innerHTML.includes('Cerrar capítulo'));
    press(q.title);
    const map=rules.data.regions[i].maps.find(m=>m.quest===q.id);
    const {actions,state}=cases.find(t=>t.quest===q.id);
    const s=rules.fresh(map,state.selected);
    const effect=GROWTH.unit(s.selected).field.effect;
    const half=actions.length>>1;
    for(const a of actions.slice(0,half)) rules.step(map,s,a,effect);
    pendingTest.onSave(s);pendingTest.onEnd('exit');
    checkpoints.maps.push({save:structuredClone(portable(saved)),actions:actions.slice(half),effect});
    game=structuredClone(saved);play();press(q.title);
    const resume=pendingTest.state;
    for(const a of actions.slice(half)) rules.step(map,resume,a,effect);
    assert(rules.solved(map,resume),q.id);
    pendingTest.onEnd('win');
    while(app.innerHTML.includes('Siguiente ›')) press('Siguiente ›');
    press(q.choices[0].label);
    press('Volver a ');
  }
  assert(!app.innerHTML.includes('Cerrar capítulo'));
  const fight=new Fight();
  press('Desafiar al guardián');
  fight.start(i,pendingTest.team);
  fight.auto(); pendingTest.onSave(fight.state); pendingTest.onEnd('exit');
  checkpoints.battles.push(structuredClone(portable(saved)));
  game=structuredClone(saved);play();press('Retomar duelo');
  fight.resume(pendingTest.state);
  for(let turn=0;!fight.state.result&&turn<500;turn++)fight.auto();
  assert(fight.state.result);
  // La prueba de las puertas de campaña también cubre una derrota y el reintento.
  if(fight.state.result==='lose'){
    pendingTest.onEnd('lose');
    assert(!app.innerHTML.includes('Cerrar capítulo'));
    const ids=i===8?[148,149,150]:[6,40,44];
    checkpoints.swaps.push({chapter:i,ids});
    ids.forEach((value,slot)=>{
      modal.querySelector=()=>({value});
      teamPanel(slot);
      press('Relevar',modal);
    });
    press('Desafiar al guardián');
    fight.start(i,pendingTest.team);
    for(let turn=0;!fight.state.result&&turn<500;turn++)fight.auto();
  }
  assert.equal(fight.state.result,'win','Guardián '+i);
  scores.push(fight.state.result);
  pendingTest.onEnd(fight.state.result);
  press('Cerrar capítulo');press('Seguir viaje',modal);press('Continuar');
}
assert.equal(game.stage,'end');
assert.equal(game.rpg.solved.length,27);
assert.equal(game.rpg.wins.length,9);
`);
assert.equal(JSON.parse(disk).stage,'end');
const json=run('JSON.stringify(portable(game))');
if(process.argv.includes('--checkpoints'))process.stdout.write(run('JSON.stringify({...checkpoints,end:portable(game)})'));
else if(process.argv.includes('--save'))process.stdout.write(json);
else console.log('9 capítulos, 27 puzzles retomados, 9 duelos retomados. Resultados automáticos',run('scores.join(" ")'));
