function start(container,{chapter,team=[],state,quest='',onSave=()=>{},onEnd=()=>{}}){
 const region=data.regions[chapter],m=region.maps.find(x=>x.quest===(quest||''));
 if(!m)throw Error('Misión desconocida en '+region.name);
 const creature=id=>CREATURES.find(t=>t.id===id);
 const field=id=>window.GROWTH?.unit(id)?.field||{name:creature(id).ability,effect:id===region.guide?m.mode:''};
 const ids=[...new Set(team.map(t=>t.id).filter(creature))];
 const required=chapter===0?5:ids.find(id=>field(id).effect===m.mode)||region.guide;
 const loan=!ids.includes(required)&&!!m.quest;
 if(loan||!ids.length)ids.unshift(required);
 const initial=m.quest?required:ids[0],clone=o=>({...o,stones:o.stones.slice(),values:o.values.slice()});
 let s=(state?.quest===m.quest&&state.chapter===chapter&&state.values?.length===m.values.length&&state.stones?.length===m.stones.length)?clone(state):fresh(m,initial);
 if(!ids.includes(s.selected))s.selected=initial;
 let history=[],stopped=false,timer,idle,context;
 const row=(name,key,title=name)=>'<button type="button" data-w="'+key+'" title="'+title+'" aria-label="'+title+'">'+name+'</button>';
 const keys=[['↑','w','Arriba'],['←','a','Izquierda'],['↓','s','Abajo'],['→','d','Derecha']];
 container.innerHTML=`<section class="neo-world" style="--scenery:url(../art/${1+Math.floor(chapter/3)}.png);--horizon:${chapter%3*50}%">
 <div class="nw-toolbar">${row('‹ Volver','exit')}<div><small>${region.name}</small><h2>${m.title}</h2></div><span class="nw-steps"></span></div>
 <div class="nw-main">
 <div class="nw-map" role="group" aria-label="Mapa de quince por once casillas" style="background-image:url(world/maps/${m.quest||'f'+chapter}.png)">
 <div class="nw-things"></div><div class="nw-person"></div><div class="nw-pet"></div><div class="nw-pointer"></div>
 </div>
 <div class="nw-panel">
 <div class="nw-touch">Tocá el destino para caminar y tu casilla para actuar.</div>
 <div class="nw-task"><small>${m.quest?'Prueba de campo':'Exploración libre'}</small>
 <p>${m.goal}</p><div class="nw-meter"></div></div>
 <div class="nw-party">
 <small>Compañero</small>
 <select aria-label="Elegí un compañero">${ids.map(id=>'<option value="'+id+'">'+creature(id).name+(loan&&id===required?' · préstamo':'')+(loan&&id===required?'':' — '+field(id).name)+'</option>').join('')}</select>
 <div class="nw-line">${row('Cambiar · C','c','Cambiar quién guía al grupo (C)')}${row('Habilidad · E','e','Usar habilidad en esta casilla (E)')}</div>
 <div class="nw-message" role="status"></div></div>
 <div class="nw-foot"><div class="nw-cross">${keys.map(v=>row(...v)).join('')}</div><div>${row('Deshacer','z','Deshacer (Z)')}${row('Reiniciar','r','Reiniciar (R)')}</div></div>
 <div class="nw-help">Caminá con las flechas o WASD. También podés tocar una casilla y volver a tocarla para actuar.</div>
 </div></div></section>`;
 const root=container.querySelector('.neo-world'),$=q=>root.querySelector(q);
 const board=$('.nw-map'),list=$('select'),say=text=>$('.nw-message').textContent=text;
 const position=p=>'left:'+((p%15)*100/15)+'%;top:'+Math.floor(p/15)*100/11+'%';
 const item=(p,frame,caption='',cls='')=>`<div class="nw-item ${cls}" style="${position(p)}">${frame<0?'':'<i style="background-position:'+frame*100/9+'% 0"></i>'}${caption?'<b>'+caption+'</b>':''}</div>`;
 function objects(){
  let html=m.plates.map(p=>item(p,0)).join('');
  for(let p=0;p<m.terrain.length;p++)if('0123!'.includes(m.terrain[p])){
   html+=open(m,s,p)?item(p,2):item(p,-1,m.terrain[p]==='!'?'×':String(+m.terrain[p]+1),'closed');
  }
  if(m.finish>=0)html+=item(m.finish,9,'☀','aura');
  for(const [j,p] of m.nodes.entries()){
   const v=s.values[j],aura=v?'aura':'';
   switch(m.mode){
   case 'free':html+=item(p,7,v?'✓':'',v?'muted':'aura');break;
   case 'circuit':html+=item(p,-1,(j+1)+' '+'→↓←↑'[v],v===arrow(m,j)?'good':'');break;
   case 'tide':html+=item(p,8,String(j+1),aura);break;
   case 'echo':html+=item(p,6,String(j+1),s.progress&&m.sequence[s.progress-1]===j?'aura':'');break;
   case 'light':
   case 'link':html+=item(p,v?4:3,'',aura);break;
   case 'ice':html+=item(p,6,v?'✓':'',v?'muted':'aura');break;
   case 'grow':html+=item(p,v?5:0,v?String(v):j?'':'★',v===s.progress&&v?'aura':'');break;
   case 'memory':html+=item(p,-1,v?'☀♣♥☾'[m.sequence[j]-1]:'?',v===2?'good':'');break;
   }
  }
  for(const p of s.stones)html+=item(p,1,m.plates.includes(p)?'✓':'',m.plates.includes(p)?'aura':'');
  $('.nw-things').innerHTML=html;
 }
 function actors(clip='idle'){
  const facing=[3,0,2,1][s.direction];
  function place(el,actor,p,lead){
    el.style.cssText=position(p)+';z-index:'+(lead?5:3);
    el.classList.toggle('nw-follower',!lead);
    const anim=lead||clip==='walk'?clip:'idle';
    el.innerHTML=sprite(actor,anim,facing,board.clientWidth/15*1.2/Math.max(actor.w,actor.h));
  }
  place($('.nw-person'),CAST.find(c=>c.id===1),s.player,!s.active);
  place($('.nw-pet'),creature(s.selected),s.pet,s.active);
  $('.nw-pointer').style.cssText=position(occupied(s));
 }
 function instruction(){
  const p=occupied(s),j=m.nodes.indexOf(p);
  if(m.mode==='free')return j>=0?'Usá E para leer la página.':'Acercate a las páginas doradas.';
  if(field(s.selected).effect!==m.mode)return 'Elegí a '+creature(required).name+' en el menú de compañeros.';
  if(!s.active)return 'Pulsá C para controlar a '+creature(s.selected).name+'.';
  if(p===m.finish&&m.mode==='tide')return 'Usá E para activar el sol.';
  if(j!==-1){
   const extra=m.mode==='circuit'?'Flecha '+(j+1)+' '+'→↓←↑'[s.values[j]]+'. ':m.mode==='echo'?'Veta '+(j+1)+'. ':'';
   return extra+'Pulsá E para usar '+field(s.selected).name+'.';
  }
  if(m.stones.length&&!plates(m,s))return 'Caminá contra una roca para empujarla. Z deshace el último paso.';
  return 'Parate sobre un objeto y pulsá E.';
 }
 function meter(){
  if(m.mode==='echo')return m.sequence.map((v,j)=>'<span class="'+(j<s.progress?'past':j===s.progress?'now':'')+'">'+(v+1)+'</span>').join('');
  let n=m.nodes.length,done=s.values.filter(Boolean).length;
  if(m.mode==='circuit')done=s.values.filter((v,j)=>v===arrow(m,j)).length;
  if(m.mode==='memory')done=s.values.filter(v=>v===2).length;
  if(m.mode==='tide'){n++;done+=s.progress}
  if(m.stones.length){n+=m.stones.length;done+=m.plates.filter(p=>s.stones.includes(p)).length}
  return '<progress value="'+done+'" max="'+n+'"></progress> '+done+' / '+n;
 }
 function render(clip='idle',message=''){
  objects();actors(clip);
  clearTimeout(idle);
  if(clip!=='idle')idle=setTimeout(()=>actors(),clip==='walk'?230:480);
  list.value=String(s.selected);
  $('.nw-steps').textContent=s.moves+' pasos';
  $('.nw-meter').innerHTML=meter();
  $('[data-w="c"]').textContent=(s.active?'Álex':creature(s.selected).name)+' · C';
  $('[data-w="e"]').textContent=(m.quest?'Habilidad':'Leer')+' · E';
  $('[data-w="z"]').disabled=!history.length;
  say(message||instruction());
  const win=solved(m,s)&&m.quest;
  root.classList.toggle('nw-win',!!win);
  if(win){
    say('¡Prueba resuelta!');
    clearTimeout(timer);
    timer=setTimeout(()=>end('win'),680);
  }
  onSave(clone(s));
 }
 function sound(j){
  if(!window.AudioContext)return;
  try{
   context??=new AudioContext();
   const tone=context.createOscillator(),amp=context.createGain(),t=context.currentTime;
   tone.frequency.value=[330,392,494,587][j%4];
   amp.gain.setValueAtTime(.08,t);amp.gain.exponentialRampToValueAtTime(.001,t+.46);
   tone.connect(amp);amp.connect(context.destination);tone.start();tone.stop(t+.48);
  }catch{}
 }
 function destroy(){
   stopped=true;clearTimeout(timer);clearTimeout(idle);context?.close();
   window.removeEventListener('keydown',keydown,true);resize.disconnect();
   root.remove();
 }
 function end(result){if(!stopped){destroy();onEnd(result)}}
 function act(a){
  if(stopped||solved(m,s)&&m.quest)return;
  clearTimeout(timer);
  if(a==='exit')return end('exit');
  if(a==='z'){if(history.length){s=history.pop();render()}return}
  const before=clone(s),p=occupied(s),j=m.nodes.indexOf(p);
  let msg='';
  if(a==='e'&&m.mode==='push'&&s.stones.includes(p+delta[s.direction]))a=directions[s.direction];
  if(a==='r')s=fresh(m,initial);
  else if(a==='select')s.selected=Number(list.value);
  else{
   const result=step(m,s,a,field(s.selected).effect);
   if(result!=='ok'){
    const error={pet:instruction(),wall:'El paso está bloqueado.',empty:instruction(),rock:'La roca no tiene espacio. Probá desde otro lado.',spent:'Ya activaste este objeto.',seed:'Empezá por la estrella.',chain:'Plantá al lado del último brote. Podés deshacer con Z.'};
    say(error[result]||instruction());return;
   }
   if(a==='e'){
    if(m.mode==='free')msg=region.notes[j];
    if(m.mode==='echo'){sound(j);if(before.progress>=s.progress)msg='Esa nota cambió la melodía. Seguí la marca dorada.'}
    if(m.mode==='memory')msg=['Sol','Trébol','Corazón','Luna'][m.sequence[j]-1]+(s.values[j]===2?' · ¡Pareja!':'');
   }
  }
  history.push(before);if(history.length>180)history.shift();
  render(a==='e'?'action':directions.includes(a)?'walk':'idle',msg);
 }
 function keydown(e){
  if(stopped||!root.isConnected||e.altKey||e.ctrlKey||e.metaKey)return;
  if(e.target===list&&['ArrowDown','ArrowUp','Enter',' '].includes(e.key))return;
  if(e.target.tagName==='BUTTON'&&['Enter',' '].includes(e.key))return;
  const key=({ArrowRight:'d',ArrowLeft:'a',ArrowUp:'w',ArrowDown:'s',Escape:'exit',' ':'e',Enter:'e'})[e.key]||e.key.toLowerCase();
  if(!['a','s','d','w','c','e','z','r','exit'].includes(key))return;
  e.preventDefault();e.stopPropagation();
  if(!e.repeat||directions.includes(key))act(key);
 }
 root.addEventListener('click',e=>{const b=e.target.closest('[data-w]');if(b){act(b.dataset.w);if(e.detail)b.blur()}});
 list.addEventListener('change',()=>{act('select');list.blur()});
 board.addEventListener('click',e=>{
   if(solved(m,s)&&m.quest)return;
   clearTimeout(timer);
   const rect=board.getBoundingClientRect(),target=Math.floor((e.clientX-rect.left)*15/rect.width)+Math.floor((e.clientY-rect.top)*11/rect.height)*15;
   if(target===occupied(s))return act('e');
   const i=delta.indexOf(target-occupied(s));
   if(i>=0)return act(directions[i]);
   const keys=path(m,s,target,field(s.selected).effect);
   if(!keys)return say('No podés llegar desde acá. Probá otra casilla.');
   let n=0;
   function walk(){act(keys[n++]);if(n<keys.length&&!stopped)timer=setTimeout(walk,115)}
   walk();
 });
 window.addEventListener('keydown',keydown,true);
 const resize=new ResizeObserver(()=>actors());resize.observe(board);
 render();
 return destroy;
}
window.WORLD={data,start,step,solved,path,fresh};

