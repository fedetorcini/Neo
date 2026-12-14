'use strict';
function expedition(i) {
  return {team:[5,39,43].map(id=>GROWTH.create(id,5+i*4)),reserve:[],solved:[],wins:[],maps:[],battle:null};
}
function skillCard(m) {
  const u=GROWTH.unit(m.id), s=GROWTH.stats(m);
  return `<small>${u.type} · ${u.role} · Nivel ${m.level}</small>
    <p>Salud ${s.hp}　Ataque ${s.attack}　Defensa ${s.defense}　Velocidad ${s.speed}</p>
    ${u.skills.map(a=>`<details><summary>${m.level<a.level?'◇ Nv. '+a.level+' · ':''}${a.name}</summary>
    <p>${a.description}</p><small>Potencia ${a.power} · Costo ${a.cost} · Alcance ${a.range} · Recarga ${a.cooldown}</small></details>`).join('')}
    <p><b>Pasiva · ${u.passive.name}</b><br>${u.passive.description}</p>
    <p><b>En el mapa · ${u.field.name}</b><br>${u.field.description}</p>`;
}
function teamPanel(slot=0) {
  const r=game.rpg, m=r.team[slot], u=GROWTH.unit(m.id);
  const price=u.evolutionItem?3:0, occupied=id=>r.team.some(a=>a.id===id);
  const draw=()=>{save();teamPanel(slot);};
  const unlocked=preview?150:Math.ceil(150*(game.i+1)/9);
  const options=RPG.units.filter(a=>!occupied(a.id)&&(a.id<=unlocked||r.reserve.some(b=>b.id===a.id)));
  const shift=()=>{
    const id=+modal.querySelector('select').value;
    r.team[slot]=r.reserve.find(a=>a.id===id)||GROWTH.create(id,5+4*game.i);
    r.reserve=r.reserve.filter(a=>a.id!==id);
    r.reserve.push(m);
    draw();
  };
  const cost=GROWTH.required(m.level);
  const known=occupied(u.evolves)||r.reserve.some(a=>a.id===u.evolves);
  const evolution=u.evolves?`<p>→ ${species(u.evolves).name}${u.evolutionLevel?' · Nv. '+u.evolutionLevel:''}${price?' · '+u.evolutionItem+' (3 ◇)':''}${known?' · Ya forma parte del grupo':''}</p>`:'';
  const actions=r.battle?button('Abandonar combate guardado para editar',()=>{r.battle=null;draw();}):
    `<div class="teamTools"><select aria-label="Relevo">${options.map(a=>`<option value="${a.id}">${a.name} · ${a.type}</option>`).join('')}</select>${button('Relevar',shift)}
    ${cost&&game.drops>=2?button('Entrenar +1 nivel · 2 ◇',()=>{game.drops-=2;r.team[slot]=GROWTH.train(m,cost,5);draw();}):''}
    ${GROWTH.canEvolve(m,u.evolutionItem)&&game.drops>=price&&!known?button('Evolucionar',()=>{
      game.drops-=price;
      r.team[slot]=GROWTH.evolve(m,u.evolutionItem);
      draw();
    },'primary'):''}</div>`;
  popup('Compañeros · '+game.drops+' ◇',`<div class="teamTabs">${r.team.map((a,i)=>button(sprite(species(a.id),'idle',0,1.2)+`<br>${species(a.id).name}`,()=>teamPanel(i),i===slot?'primary':'')).join('')}</div>
    <p>Vínculo ${m.bond}/100 · ${cost?m.xp+'/'+cost+' XP':'Nivel máximo'}</p>${actions}${evolution}
    <p>Las misiones dan experiencia y vínculo. Cada 10 puntos de vínculo mejoran los atributos un 1 %. Entrenar cuesta 2 ◇.</p>${skillCard(m)}`);
}
function grant(xp,bond) {
  const r=game.rpg;
  r.team=r.team.map(m=>GROWTH.train(m,xp,bond));
}
function toolbar(ready) {
  const r=game.rpg;
  if(!r) return '';
  const boss=BOSSES.bosses[game.i];
  const complete=chapters[game.i].main.filter(q=>q.id in game.state.done).length;
  return `<small>${complete}/3 misiones · ${r.wins.includes(game.i)?'Victoria ante ': 'Guardián · '}${species(boss.id).name} · Nv. ${boss.level}</small>
    <div class="teamTools">${button('Equipo · '+game.drops+' ◇',()=>teamPanel())}${button('Explorar',()=>challenge(''))}
    ${preview||ready?button(r.battle?'Retomar duelo':r.wins.includes(game.i)?'Revancha':'Desafiar al guardián',()=>challenge(null),'primary'):''}</div>`;
}
function challenge(quest) {
  const r=game.rpg, chapter=game.i, combat=quest===null;
  const matches=s=>s.chapter===chapter&&s.quest===quest;
  const state=combat?r.battle:r.maps.find(matches);
  page('challenge');
  app.innerHTML='<div id="arena"></div>';
  const onSave=data=>{
    if(combat) r.battle=structuredClone(data);
    else r.maps=[...r.maps.filter(s=>!matches(s)),structuredClone(data)];
    save();
  };
  const onEnd=result=>{
    if(combat) {
      if(result!=='exit') r.battle=null;
      if(result==='win'&&!r.wins.includes(chapter)){
        r.wins.push(chapter);
        game.drops+=4;
        grant(100,10);
      }
    } else if(quest&&result==='win') {
      if(!r.solved.includes(quest)){
        r.solved.push(quest);
        grant(35,2);
      }
      r.maps=r.maps.filter(s=>!matches(s));
      return openQuest(chapters[chapter].main.find(q=>q.id===quest));
    }
    go('hub');
  };
  (combat?BATTLE:WORLD).start(document.querySelector('#arena'),{chapter,quest,state:state||null,team:structuredClone(r.team),onSave,onEnd});
}
function openQuest(q) {
  if(game.rpg&&q.kind==='main'&&!game.rpg.solved.includes(q.id)) return challenge(q.id);
  STORY.seen(game.state,q);
  game.quest=q.id;
  game.step=0;
  go('scene');
}
function portable(g) {
  const s=g.state;
  return {version:1,chapter:g.i,stage:g.stage,quest:g.quest||'',step:g.step||0,drops:g.drops,
    adventure:!!g.rpg,party:g.rpg?{...g.rpg,battle:g.rpg.battle?JSON.stringify(g.rpg.battle):''}:null,
    story:{votes:s.votes,bonds:Array.from({length:37},(_,i)=>s.bonds[i]||0),
    done:Object.entries(s.done).map(([id,choice])=>({id,choice})),
    pending:Object.entries(s.pending).map(([id,v])=>({id,later:v==='later'})),
    closed:Object.entries(s.closed).map(([i,text])=>({chapter:+i,text}))},log:g.log};
}
function exportSave() {
  const a=document.createElement('a');
  a.href=URL.createObjectURL(new Blob([JSON.stringify(portable(game))],{type:'application/json'}));
  a.download='neo-partida.json';
  a.click();
  setTimeout(()=>URL.revokeObjectURL(a.href),5000);
}
