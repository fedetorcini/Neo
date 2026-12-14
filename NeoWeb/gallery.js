'use strict';
const clips = {idle:'Reposo',walk:'Caminata',run:'Carrera',interact:'Interacción',action:'Habilidad',sleep:'Descanso',hit:'Impacto',blink:'Parpadeo'};
const directions = ['Frente','Espalda','Izquierda','Derecha'];
const frames = new WeakMap();
function sprite(item,clip='idle',direction=0,zoom=1) {
  const row = Math.min(direction,2);
  const scale = Math.min(zoom,170/item.h,210/item.w);
  return `<span class="sprite" data-frames="${item.clips[clip].join(',')}" style="--w:${item.w}px;--h:${item.h}px;--zoom:${scale};background-image:url(${item.sheet});background-position-y:${-row*item.h*scale}px;transform:scaleX(${direction===3?-1:1})"></span>`;
}
function paint(el,n) {
  const indices=el.dataset.frames.split(',');
  const width=parseFloat(el.style.getPropertyValue('--w'))*parseFloat(el.style.getPropertyValue('--zoom'));
  el.style.backgroundPositionX=-indices[n%indices.length]*width+'px';
}
function animate(time) {
  document.querySelectorAll('.sprite[data-frames]').forEach(el=>{
    if(el.closest('.roster')) return;
    const speed = el.closest('.viewer') ? +document.querySelector('#speed')?.value : 5;
    const n = el.dataset.pause !== undefined ? +el.dataset.pause : Math.floor(time*speed/1000)%el.dataset.frames.split(',').length;
    if(frames.get(el)===n) return;
    frames.set(el,n);
    paint(el,n);
    if(el.closest('.viewer')) document.querySelector('#count').textContent=pad(n+1)+' / '+pad(el.dataset.frames.split(',').length);
  });
  requestAnimationFrame(animate);
}
requestAnimationFrame(animate);
function download(item) {
  const data={...item,pivot:[item.w/2,item.type?item.h-2:46],rows:directions.slice(0,3),
    template:item.template||'cast/plantilla.png',templateClips:item.clips};
  return `<a download href="${item.sheet}">Hoja PNG ↓</a>
    <a download href="${data.template}">Plantilla ↓</a>
    ${item.portrait?`<a download href="${item.portrait}">Retratos ↓</a>`:''}
    <a download="${item.name}.json" href="data:application/json;charset=utf-8,${encodeURIComponent(JSON.stringify(data,null,2))}">Ficha JSON ↓</a>`;
}
function inspect(c) {
  const template=c.template||'cast/plantilla.png';
  const legend=Object.entries(c.clips).map(([key,indices])=>{
    const columns=indices.map(frame=>frame+1).join(' → ');
    return `<span>${clips[key]} · ${columns}</span>`;
  }).join('');
  const poses = c.clips.idle.map((frame,index)=>
    `<figure>${sprite({...c,clips:{idle:[frame]}},'idle',0,2)}<figcaption>${pad(index+1)}</figcaption></figure>`).join('');
  popup(c.name,`<div class="sheet"><img src="${c.sheet}" alt="Hoja de sprites"></div>
    <h3>Reposo · ${c.name}</h3>
    <div class="study">${poses}</div>
    <h3>Plantilla de animación</h3>
    <p>Cuadros de ${c.w} × ${c.h} px. Filas de frente, espalda y perfil izquierdo. Para mirar a la derecha, reflejá el perfil.</p>
    <div class="sheet"><img src="${template}" alt="Plantilla"></div>
    <small>Columnas por movimiento</small><div class="bonds">${legend}</div>
    <div class="downloads">${download(c)}</div>`);
}
function artwork(i=0,illustration=false) {
  const move = delta=>artwork((i+delta+chapters.length)%chapters.length,illustration);
  popup(chapters[i].place,`<div class="painting">${landscape(i,illustration)}</div>
    <div class="bar">${button('‹ Anterior',()=>move(-1))}
    ${button(illustration?'Ver paisaje':'Ver escena',()=>artwork(i,!illustration))}
    ${button('Siguiente ›',()=>move(1))}</div>`);
}
function family(item) {
  let first=item;
  while(CREATURES.some(c=>c.evolves===first.id)) first=CREATURES.find(c=>c.evolves===first.id);
  const line=[first];
  while(line.at(-1).evolves) line.push(species(line.at(-1).evolves));
  return line;
}
function gallery(beasts,id=1,inGame=false) {
  page('library');
  const roster=beasts?CREATURES:CAST;
  let current=roster.find(c=>c.id===id);
  let clip='idle',dir=0,zoom=0,speed=6;
  const switchList=button(beasts?'Personajes':'Bestiario',()=>gallery(!beasts,1,inGame));
  app.innerHTML=header(beasts?'Bestiario':'Galería de arte',switchList+(inGame?button('Volver al viaje',play):button('Escenarios',()=>artwork())))+
    `<div class="gallery"><aside><div class="filters"><input id="find" placeholder="Buscar por nombre…" aria-label="Buscar por nombre">
    <select id="filter" aria-label="Filtrar"><option value="">Todos (${roster.length})</option>${beasts?[...new Set(CREATURES.flatMap(c=>c.type.split(' / ')))].sort().map(t=>`<option>${t}</option>`).join(''):chapters.map((c,i)=>`<option value="${i+1}">${c.place}</option>`).join('')}</select></div>
    <div class="roster"></div></aside><section id="detail"></section></div>`;
  const find=document.querySelector('#find'), filter=document.querySelector('#filter'),grid=document.querySelector('.roster');
  const clean=s=>s.toLowerCase().normalize('NFD').replace(/[\u0300-\u036f]/g,'');
  function pick(c) {
    current=c;
    zoom=0;
    if(!beasts) {
      dir=0;
      clip='idle';
    }
    detail();
    grid.querySelector('.selected')?.classList.remove('selected');
    const btn=grid.querySelectorAll('button')[shown.indexOf(c)];
    btn?.classList.add('selected');
    btn?.scrollIntoView({block:'nearest',inline:'nearest'});
  }
  let shown=[];
  function list() {
    const v=filter.value;
    shown=roster.filter(c=>clean(c.name+' '+c.id).includes(clean(find.value))&&
      (!v || (beasts ? c.type.split(' / ').includes(v) : Math.ceil(c.id/4)===+v)));
    grid.innerHTML=shown.map(c=>button(`${beasts?sprite(c,'idle',0,Math.min(2,56/Math.max(c.w,c.h))):face(c.id)}<span>${c.name}</span>`,()=>pick(c),c===current?'selected':'')).join('')||'<p>Sin resultados</p>';
  }
  find.oninput=filter.onchange=list;
  function detail() {
    const c=current;
    const line=beasts?family(c):[];
    const scale=zoom||Math.max(1,Math.min(5,Math.floor(210/Math.max(c.w,c.h))));
    function controls() {
      return `<div class="toolbar">
      <select aria-label="Movimiento" id="clip">${Object.keys(c.clips).map(k=>`<option value="${k}" ${k===clip?'selected':''}>${clips[k]}</option>`).join('')}</select>
      <select aria-label="Orientación" id="dir">${directions.map((d,i)=>`<option value="${i}" ${i===dir?'selected':''}>${d}</option>`).join('')}</select>
      <input type="range" id="speed" min="1" max="15" value="${speed}" aria-label="Velocidad"><span id="rate">${speed} fps</span>
      ${button('‹',()=>step(-1))}<button id="pause">Pausar</button>${button('›',()=>step(1))}<code id="count"></code></div>`;
    }
    const sheet=button('Inspeccionar hoja',()=>inspect(c));
    document.querySelector('#detail').innerHTML=`<div class="bar"><div><small>№ ${('00'+c.id).slice(-3)}　·　${c.type||c.role}</small><h2>${c.name}</h2></div>
      <div>${button('−',()=>{zoom=Math.max(.5,scale/2);detail();})} ${scale}× ${button('+',()=>{zoom=Math.min(16,scale*2);detail();})}</div></div>
      <div class="viewer">${sprite(c,clip,dir,1)}<small>${c.w} × ${c.h} px</small></div>
      ${controls()}
      ${beasts?'':`<div class="faces">${[0,1,2,3].map(i=>face(c.id,i)).join('')}</div>`}
      <p>${c.bio}</p>
      ${beasts?`<dl>${[['Hábitat',c.habitat],['Dieta',c.food],['Habilidad',c.ability],['Rasgo',c.trait]].map(([k,v])=>`<div><dt>${k}</dt><dd>${v}</dd></div>`).join('')}</dl>`:`<p>${c.look}</p>`}
      ${line.length>1?`<small>Evolución · escala común</small><div class="family">${line.map(a=>button(`${sprite(a)}<span>${a.name}</span>${a.condition?`<em>${a.condition}</em>`:''}`,()=>pick(a))).join('')}</div>`:''}
      <div class="downloads">${beasts?button('Técnicas y atributos',()=>popup(c.name,skillCard(GROWTH.create(c.id,1)))):''}${sheet}${download(c)}</div>`;
    const el=document.querySelector('.viewer .sprite');
    el.style.setProperty('--zoom',scale);
    el.style.backgroundPositionY=-Math.min(dir,2)*c.h*scale+'px';
    const pause=document.querySelector('#pause');
    function step(delta) {
      const n=c.clips[clip].length;
      el.dataset.pause=((frames.get(el)||0)+n+delta)%n;
      pause.textContent='Reproducir';
    }
    pause.onclick=()=>{
      if(el.dataset.pause===undefined) step(0);
      else {delete el.dataset.pause;pause.textContent='Pausar';}
    };
    document.querySelector('#clip').onchange=e=>{clip=e.target.value;detail();};
    document.querySelector('#dir').onchange=e=>{dir=+e.target.value;detail();};
    document.querySelector('#speed').oninput=e=>{
      speed=+e.target.value;
      document.querySelector('#rate').textContent=speed+' fps';
    };
  }
  list();
  pick(current);
}
