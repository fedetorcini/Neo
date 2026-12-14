'use strict';
const app = document.querySelector('#app');
const modal = document.querySelector('#modal');
const key = 'neo.cauce.v1';
const chapters = STORY.chapters;
const cast = id => CAST.find(c => c.id === id);
const species = id => CREATURES.find(c => c.id === id);
const pad = i => String(i).padStart(2,'0');
const links = new Map();
let seq = 0;
function button(label, fn, cls = '') {
  const id = ++seq;
  links.set(id, fn);
  return `<button class="${cls}" data-id="${id}">${label}</button>`;
}
document.addEventListener('click', e => {
  const btn = e.target.closest('button[data-id]');
  if (btn) links.get(Number(btn.dataset.id))?.();
});
function page(cls) {
  modal.close();
  links.clear();
  app.className = cls;
  window.scrollTo(0,0);
}
function popup(title, html) {
  modal.innerHTML = `<div class="bar"><h2 id="modal-title">${title}</h2>${button('Cerrar ×',()=>modal.close())}</div>${html}`;
  modal.showModal();
  modal.scrollTop = 0;
}
function header(title, more = '') {
  return `<header>${button('NEO',home,'brand')}<span>${title}</span><nav>${more}</nav></header>`;
}
function landscape(i,illustration=false) {
  const atlas = (illustration?4:1) + Math.floor(i/3);
  return `<div class="land" style="background-image:url(art/${atlas}.png);background-position:50% ${(i%3)*50}%"></div>`;
}
function motes() {
  return '<div class="motes">' + Array.from({length:38},(_,i)=>
    `<i style="left:${i*37%100}%;top:${i*71%100}%;animation-delay:-${i*1.71}s;animation-duration:${5+i%8}s"></i>`).join('')+'</div>';
}
let saved;
try { saved = JSON.parse(localStorage.getItem(key)); } catch {}
let game;
let preview = false;
let failedSave = false;
function save() {
  if (preview) return;
  saved = structuredClone(game);
  try { localStorage.setItem(key,JSON.stringify(game)); }
  catch { failedSave = true; }
}
function home() {
  page('home');
  const start = (adventure) => {
    preview = false;
    game = {i:0,state:STORY.init(),drops:0,stage:'intro',log:[]};
    if(adventure) game.rpg=expedition(0);
    save();
    play();
  };
  app.innerHTML = `${motes()}<section class="title">
    <div class="seal">✦</div><h1>NEO</h1>
    <div class="subtitle">La memoria del cauce</div>
    <div class="menu">
    ${saved ? button('Continuar',()=>{preview=false;game=structuredClone(saved);play();},'primary'):''}
    ${button('Nueva partida',()=>popup('Nueva partida',`<p>${saved?'Esto reemplaza tu partida guardada. ':''}En aventura, cada misión principal incluye un puzzle y cada región termina con un duelo táctico.</p>${button('Aventura',()=>start(true),'primary')} ${button('Solo historia',()=>start(false))}`),saved?'':'primary')}
    ${button('Capítulos',chapterSelect)}
    ${button('Galería de arte',()=>gallery(false))}
    ${button('Bestiario',()=>gallery(true))}
    ${button('Archivo del mundo',()=>archive())}
    </div></section>`;
}
function chapterSelect() {
  page('library');
  app.innerHTML = header('Capítulos') + `<p class="note" tabindex="-1">Explorá cualquier escena en una partida de prueba. Tu partida principal queda guardada.</p>
    <div class="chapters">${chapters.map((c,i)=>button(`${landscape(i)}<div><small>${pad(i+1)} · ${c.place}</small><h3>${c.title}</h3></div>`,()=>{
      preview=true;
      game={i,rpg:expedition(i),state:STORY.init(),drops:0,stage:'intro',log:[]};
      play();
    },'chapter')).join('')}</div>`;
  app.querySelector?.('.note')?.focus();
}
function archive() {
  page('library');
  app.innerHTML = header('Archivo del mundo',button('Guion de escenas',scripts)) +
    `<article><h2>La memoria del cauce</h2>${STORY.lore.map(entry=>`<details><summary>${entry.title}</summary><p>${entry.text}</p></details>`).join('')}</article>`;
}
const categories = {main:'Historia',side:'Secundarias',personal:'Vínculos'};
function scripts() {
  page('library');
  app.innerHTML = header('Guion de escenas',button('Archivo del mundo',archive)) +
    `<article>${chapters.map(c=>`<h2>${c.place}</h2>${Object.keys(categories).map(k=>c[k].map(q=>
    `<details><summary>${categories[k]} · ${q.title}</summary><p>${q.goal}</p>
    ${q.lines.map(([id,line])=>`<p><b>${cast(id)?.name || 'Escena'}</b>　${line}</p>`).join('')}
    ${q.choices.map(x=>`<p><b>${x.label}</b> → ${x.result}</p>`).join('')}
    ${button('Ver escena',()=>{preview=true;game={i:q.chapter,state:STORY.init(),drops:0,log:[],stage:'intro'};scene(q,0,true);},'primary')}</details>`).join('')).join('')}`).join('')}</article>`;
}
function journal() {
  const {state,log} = game;
  const notes=(game.rpg?.maps||[]).filter(m=>!m.quest&&m.found).map(m=>{
    const region=WORLD.data.regions[m.chapter];
    return `<details><summary>${region.name} · ${m.found}/3</summary>${region.notes.map((t,j)=>m.values[j]?`<p>${t}</p>`:'').join('')}</details>`;
  });
  const discoveries=STORY.lore.filter(entry=>entry.chapter<game.i ||
    (entry.chapter===game.i && STORY.ready(state,game.i)));
  popup('Diario de viaje',`${button('Exportar partida JSON',exportSave)}<p>${game.drops} gotas de memoria · ${log.length} decisiones</p>
    <h3>Vínculos</h3><div class="bonds">${Object.entries(state.bonds).map(([id,v])=>`<span>${cast(+id)?.name} ${v>0?'+':''}${v}</span>`).join('')||'Sin registros'}</div>
    ${discoveries.length?'<h3>Memorias del río</h3>'+discoveries.map(entry=>`<details><summary>${entry.title}</summary><p>${entry.text}</p></details>`).join(''):''}
    ${notes.length?'<h3>Cuaderno de campo</h3>'+notes.join(''):''}
    <h3>Decisiones</h3>
    ${log.slice().reverse().map(l=>`<details><summary>${l.title} · ${l.label}</summary><p>${l.text}</p></details>`).join('')}`);
}
function stage(illustration=false,reading=false) {
  const {i} = game;
  page('game');
  const options = reading ? button('Volver al guion',scripts) :
    button('Diario · '+game.drops+' ◇',journal) + button('Bestiario',()=>gallery(true,1,true));
  app.innerHTML = landscape(i,illustration)+motes()+header(`${preview?'Prueba · ':''}${pad(i+1)}　${chapters[i].place}${failedSave?' · Partida en memoria':''}`,options);
}
function go(next) {
  game.stage = next;
  save();
  play();
}
function play() {
  const {i,state,stage:mode} = game;
  const c = chapters[i];
  if(mode==='scene') {
    const q = [...c.main,...c.side,...c.personal].find(x=>x.id===game.quest);
    return scene(q,game.step);
  }
  stage(mode==='intro'||mode==='end');
  if(mode==='intro') {
    app.insertAdjacentHTML('beforeend', `<section class="intro"><small>Capítulo ${pad(i+1)}</small><h2 tabindex="-1">${c.title}</h2><p>${c.intro}</p>
    ${button('Entrar en '+c.place,()=>go('hub'),'primary')}</section>`);
  } else if(mode==='hub') {
    const active = STORY.available(state,i);
    const ready = STORY.ready(state,i);
    const list = Object.entries(categories).map(([k,title])=>{
      const group = active.filter(q=>q.kind===k);
      if(!group.length) return '';
      return `<small>${title}</small>`+group.map(q=>button(`${face(q.who)}<span><strong>${q.title}</strong><em>${q.goal}</em></span>›`,()=>openQuest(q),'quest')).join('');
    }).join('');
    app.insertAdjacentHTML('beforeend',`<section class="hub"><h2 tabindex="-1">${c.title}</h2>${toolbar(ready)}${ready&&(!game.rpg||game.rpg.wins.includes(i))?button('Cerrar capítulo →',()=>{
      popup('¿Dejar '+c.place+'?',`<p>Las historias pendientes de este lugar se cerrarán con tus decisiones actuales.</p>${button('Seguir viaje',()=>{
        game.outro=STORY.close(state,i);
        go('outro');
      },'primary')}`);
    },'primary'):''}${list}</section>`);
  } else if(mode==='result') {
    const last = game.log.at(-1);
    app.insertAdjacentHTML('beforeend',`<section class="dialogue"><small tabindex="-1">${last.title} · +${last.reward} ◇</small><p>${last.text}</p>${button('Volver a '+c.place,()=>go('hub'),'primary')}</section>`);
  } else if(mode==='outro') {
    app.insertAdjacentHTML('beforeend',`<section class="intro"><small>Fin del capítulo ${i+1}</small><h2 tabindex="-1">${c.place}</h2>${game.outro.map(x=>`<p>${x}</p>`).join('')}${button('Continuar',()=>{
      if(i===chapters.length-1) go('end');
      else {game.i++;
        if(game.rpg) {
          for(const m of [...game.rpg.team,...game.rpg.reserve]) m.level=Math.max(m.level,5+4*game.i);
          game.rpg.maps=game.rpg.maps.filter(m=>!m.quest);
          game.rpg.battle=null;
        }
        go('intro');}
    },'primary')}</section>`);
  } else {
    const ending = STORY.ending(state);
    app.insertAdjacentHTML('beforeend',`<section class="intro"><small>Desenlace · ${game.drops} ◇</small><h2 tabindex="-1">${ending.title}</h2><p>${ending.text}</p>${ending.epilogue.map(x=>`<p>${x}</p>`).join('')}${button('Volver al inicio',home,'primary')}</section>`);
  }
  app.querySelector?.('section [tabindex="-1"]')?.focus();
}
function face(id,expression=0) {
  const person = cast(id);
  return person ? `<span class="face" style="background-image:url(${person.portrait});background-position:${100*expression/3}% 0"></span>`:'';
}
function scene(q,step,reading=false) {
  stage(false,reading);
  const lines = STORY.lines(game.state,q);
  const [who,line,emotion] = lines[step] || [q.who,q.goal,0];
  const advance = n=>{
    game.step=n;
    if(!reading) save();
    scene(q,n,reading);
  };
  const choose = (choice,j)=>{
    if(reading) return popup(choice.label,`<p>${choice.result}</p>${button('Guion de escenas',scripts)}`);
    const text = STORY.choose(game.state,q,j);
    if(text===null) return;
    game.drops+=choice.reward;
    if(game.rpg&&q.id in game.state.done) grant(40,3);
    game.log.push({title:q.title,label:choice.label,text,reward:choice.reward});
    go('result');
  };
  const actions = step<lines.length ? button('Siguiente ›',()=>advance(step+1),'primary next') :
    q.choices.map((x,j)=>button(x.label,()=>choose(x,j),'choice')).join('');
  const group = [cast(1),species(q.creature),cast(who>1?who:q.who)].filter(Boolean);
  const actors = group.map((a,i)=>{
    const speaking = !a.type && a.id===who;
    const motion = speaking && emotion===3 ? 'action' : speaking && emotion===1 ? 'interact' : 'idle';
    return sprite(a,motion,i===0?3:2,3);
  }).join('');
  app.insertAdjacentHTML('beforeend',`<section class="conversation">
  <div class="actors">${actors}</div>
  <div class="dialogue"><div class="bar"><small>${q.title}</small>${reading?'':button('Volver',()=>go('hub'))}</div>
  <div class="speech" tabindex="-1">${face(who,emotion)}<div><h3>${cast(who)?.name||''}</h3><p>${line}</p></div></div>
  <div class="actions">${step?button('‹ Atrás',()=>advance(step-1)):''}${actions}</div></div></section>`);
  app.querySelector?.('.speech')?.focus();
}
document.addEventListener('keydown',e=>{
  if(modal.open || e.target.matches('input,select,button')) return;
  const next = document.querySelector('.next');
  if(next && (e.key===' '||e.key==='Enter')) {
    e.preventDefault();
    next.click();
  }
});
