'use strict';
(function(root) {
  const floor=Math.floor, min=Math.min, max=Math.max, abs=Math.abs;
  const copy=o=>JSON.parse(JSON.stringify(o));
  const dist=(a,b)=>abs(a%7-b%7)+abs(floor(a/7)-floor(b/7));
  const friendly=k=>['heal','guard','haste'].includes(k.effect);
  const labels={burn:'Quemadura',slow:'Lentitud',weaken:'Debilidad',haste:'Impulso'};
  const effects={burst:'Área en cruz',drain:'Recupera la mitad',heal:'Cura',guard:'Escudo',haste:'Impulso',hit:'Daño',burn:'Quemadura',slow:'Lentitud',weaken:'Debilidad'};

  // Deterministic rule set mirrored by Assets/_Project/Scripts/CauceRpg/Combat.cs. Cell numbers are row-major.
  class Combat {
    constructor(roster=root.RPG,book=root.BOSSES) {
      this.roster=roster;
      this.book=book;
      this.events=[];
    }
    get boss() {return this.book.bosses[this.state.chapter];}
    get units() {return this.state.units;}
    get active() {return this.units[this.state.order[this.state.cursor]];}
    info(u) {return this.roster.units[u.id-1];}
    add(m,cell,enemy=false,leader=false) {
      const a=root.GROWTH.stats(m), chapter=this.state.chapter;
      const pct=!enemy?100:leader?110+chapter*4:59+chapter*3;
      const hp=floor(a.hp*pct/100);
      this.units.push({id:m.id, level:m.level,cell,enemy,leader,maxHp:hp,hp,
        attack:floor(a.attack*(enemy?69+chapter*3:100)/100),
        defense:a.defense,speed:a.speed,energy:3,shield:0,
        burn:0,slow:0,weaken:0,haste:0,cd:this.info(m).skills.map(()=>0)});
    }
    start(chapter,team) {
      this.state={chapter,round:1,cursor:0,phase:1,origin:-1,moved:false,result:'',
        danger:[],order:[],units:[],log:[]};
      const b=this.boss;
      team.slice(0,3).forEach((m,i)=>this.add(m,[14,7,21][i]));
      [b.id,...b.escorts].forEach((id,i)=>this.add({id,level:b.level,bond:0,xp:0},[20,13,27][i],true,!i));
      this.state.order=this.units.map((_,i)=>i).sort((a,b)=>this.units[b].speed-this.units[a].speed||a-b);
      this.begin();
      return this.state;
    }
    resume(snapshot) {this.state=copy(snapshot);this.events=[];}
    say(text) {
      this.events.push(text);
      this.state.log.push(text);
      if(this.state.log.length>12) this.state.log.shift();
    }
    // Distances respect occupancy. An enemy cell can be the final step for path scoring.
    distances(from,goal=-1) {
      const d=Array(35).fill(99),q=[from];
      d[from]=0;
      for(let i=0;i<q.length;i++) {
        const p=q[i];
        for(const t of [p-7,p-1,p+1,p+7]) {
          if(t<0||t>=35||dist(p,t)!==1||d[t]!==99||this.boss.terrain[t]==='#') continue;
          if(t!==goal&&this.units.some(u=>u!==this.active&&u.hp>0&&u.cell===t)) continue;
          d[t]=d[p]+1;
          q.push(t);
        }
      }
      return d;
    }
    moves() {
      const a=this.active;
      if(this.state.result||this.state.moved) return [];
      const d=this.distances(a.cell),steps=2+(a.haste?1:0)-(a.slow?1:0);
      return d.flatMap((n,i)=>n>0&&n<=steps?[i]:[]);
    }
    move(cell) {
      if(!this.moves().includes(cell)) return false;
      this.active.cell=cell;
      this.state.moved=true;
      return true;
    }
    undo() {
      if(this.state.result||!this.state.moved) return false;
      this.active.cell=this.state.origin;
      this.state.moved=false;
      return true;
    }
    available(i) {
      const a=this.active,k=this.info(a).skills[i];
      return !!k&&!this.state.result&&a.level>=k.level&&a.energy>=k.cost&&!a.cd[i];
    }
    canAct(i,j) {
      if(!this.available(i)) return false;
      const a=this.active,k=this.info(a).skills[i],t=this.units[j];
      return !!t&&t.hp>0&&friendly(k)===(a.enemy===t.enemy)&&dist(a.cell,t.cell)<=k.range;
    }
    targets(i) {return this.units.flatMap((_,j)=>this.canAct(i,j)?[j]:[]);}
    preview(i,j) {
      const a=this.active,t=this.units[j],k=this.info(a).skills[i],p=this.info(a).passive;
      const raw=floor(a.attack*k.power/100);
      if(k.effect==='haste') return 25;
      if(k.effect==='heal') return min(t.maxHp-t.hp,floor(raw*(100+(p.effect==='vitality'?p.power:0))/100));
      if(k.effect==='guard') return max(0,min(raw,floor(t.maxHp/2)-t.shield));
      let pct=100+(a.haste?25:0)-(a.weaken?25:0)+(this.boss.terrain[a.cell]==='*'?20:0);
      if((p.effect==='focus'&&!this.state.moved)||(p.effect==='fierce'&&a.hp*2<=a.maxHp)) pct+=p.power;
      const armor=this.info(t).passive;
      if(armor.effect==='armor') pct-=armor.power;
      const match=root.GROWTH.matchup(this.info(a).type,this.info(t).type);
      return max(3,floor((raw-floor(t.defense*45/100))*pct*match/10000));
    }
    heal(u,n) {u.hp=min(u.maxHp,u.hp+n);}
    hurt(u,n) {
      const loss=min(u.hp,max(0,n-u.shield));
      u.shield=max(0,u.shield-n);
      u.hp-=loss;
      if(!u.hp) {
        this.say(this.info(u).name+' se retiró.');
        if(u.leader) this.state.danger=[];
      } else if(u.leader&&this.state.phase===1&&u.hp*100<=u.maxHp*60) {
        this.state.phase=2;
        this.say('Fase 2 · '+this.boss.pulse);
      }
      return loss;
    }
    act(i,j) {
      if(!this.canAct(i,j)) return false;
      const a=this.active,t=this.units[j],k=this.info(a).skills[i],v=this.preview(i,j);
      this.events=[];
      this.say(this.info(a).name+' → '+this.info(t).name+' · '+k.name);
      a.energy-=k.cost;
      a.cd[i]=k.cooldown+1;
      switch(k.effect) {
        case 'guard': t.shield+=v; break;
        case 'heal': this.heal(t,v); break;
        case 'haste': t.haste=t===a?3:2; break;
        default: {
          const loss=this.hurt(t,v);
          if(k.effect==='drain') this.heal(a,floor(loss/2));
          if(labels[k.effect]&&t.hp) t[k.effect]=2;
          if(k.effect==='burst') this.units.forEach((u,h)=>{
            if(u.hp&&u.enemy===t.enemy&&dist(t.cell,u.cell)===1) this.hurt(u,max(1,floor(this.preview(i,h)*65/100)));
          });
        }
      }
      this.finish();
      return true;
    }
    wait() {
      if(this.state.result) return;
      const a=this.active;
      this.events=[];
      this.say(this.info(a).name+' recuperó energía.');
      a.energy=min(6,a.energy+1);
      a.shield=max(a.shield,floor(a.maxHp/12));
      this.finish();
    }
    begin() {
      const s=this.state,a=this.active;
      s.origin=a.cell;
      s.moved=false;
      a.cd=a.cd.map(n=>max(0,n-1));
      if(s.round>1) a.energy=min(6,a.energy+2);
      const p=this.info(a).passive;
      if(p.effect==='regen') this.heal(a,floor(a.maxHp*p.power/100));
      if(a.leader&&s.danger.length) {
        this.say(this.boss.pulse+' · '+labels[this.boss.effect]);
        for(const t of this.units) if(!t.enemy&&t.hp&&s.danger.includes(t.cell)) {
          this.hurt(t,floor(t.maxHp*12/100));
          if(t.hp) t[this.boss.effect]=2;
        }
        s.danger=[];
        this.over();
      }
    }
    warn() {
      const b=this.boss,a=this.active;
      const t=this.units.filter(t=>t.hp&&!t.enemy).sort((x,y)=>dist(x.cell,a.cell)-dist(y.cell,a.cell))[0];
      for(let p=0;p<35;p++) {
        const x=abs(t.cell%7-p%7), y=abs(floor(t.cell/7)-floor(p/7));
        const hit=b.shape==='row'?!y:b.shape==='column'?!x:b.shape==='cross'?x+y<=1:
          b.shape==='diagonal'?x===y:x===y||x+y<=1;
        if(hit&&b.terrain[p]!=='#') this.state.danger.push(p);
      }
      this.say('Salí de las marcas antes de '+b.pulse+'.');
    }
    over() {
      if(!this.units.some(t=>t.hp&&!t.enemy)) this.state.result='lose';
      else if(!this.units.some(t=>t.hp&&t.enemy)) this.state.result='win';
      return !!this.state.result;
    }
    finish() {
      const s=this.state,a=this.active;
      if(this.boss.terrain[a.cell]==='+') this.heal(a,floor(a.maxHp/10));
      if(a.burn) this.hurt(a,floor(a.maxHp*7/100));
      for(const e in labels) a[e]=max(0,a[e]-1);
      if(this.over()) return;
      if(a.hp&&a.leader&&s.phase===2) this.warn();
      do {
        if(++s.cursor===s.order.length) {
          s.cursor=0;
          if(++s.round>40) {s.result='lose';this.say('Se agotaron las 40 rondas.');return;}
        }
      } while(!this.active.hp);
      this.begin();
    }
    // Compare every reachable position and every legal combination, with stable ties.
    plan() {
      const s=this.state,a=this.active,origin=a.cell,moved=s.moved;
      let best={score:-99999,cell:origin,skill:-1,target:-1};
      for(const cell of [origin,...this.moves()]) {
        a.cell=cell;
        s.moved=moved||cell!==origin;
        const reach=min(...this.units.filter(u=>u.hp&&a.enemy!==u.enemy)
          .map(u=>this.distances(cell,u.cell)[u.cell]));
        const base=(this.boss.terrain[cell]==='+'&&a.hp<a.maxHp?8:0)-
          (!a.enemy&&s.danger.includes(cell)?21:0);
        const choose=(score,skill=-1,target=-1)=>{
          if(score>best.score) best={score,cell,skill,target};
        };
        choose(base-reach*4);
        this.info(a).skills.forEach((k,i)=>{
          for(const j of this.targets(i)) {
            const t=this.units[j],v=this.preview(i,j);
            let score;
            if(k.effect==='heal') score=floor(v*85/100);
            else if(k.effect==='guard') score=floor(v*45/100);
            else if(k.effect==='haste') score=t.haste?0:8;
            else {
              score=min(t.hp+t.shield,v)+(v>=t.hp+t.shield?48:0)+(t.leader?4:0);
              if(k.effect==='burst') score+=this.units.filter(u=>u.hp&&u.enemy===t.enemy&&dist(t.cell,u.cell)===1).length*floor(v/2);
              if(labels[k.effect]&&!t[k.effect]) score+=6;
              if(k.effect==='drain') score+=min(a.maxHp-a.hp,floor(v/2));
            }
            if(score>0) choose(base+score-reach,i,j);
          }
        });
      }
      a.cell=origin;
      s.moved=moved;
      return best;
    }
    auto() {
      if(this.state.result) return;
      const p=this.plan();
      if(p.cell!==this.active.cell) this.move(p.cell);
      if(!this.act(p.skill,p.target)) this.wait();
    }
  }

  function start(container,{chapter,team,onSave=()=>{},onEnd=()=>{},state}) {
    const c=new Combat();
    if(state) c.resume(state);
    else c.start(chapter,team);
    const s=c.state,b=c.boss,host=document.createElement('section');
    const get=u=>c.info(u),pic=u=>CREATURES[u.id-1];
    const name=u=>get(u).name;
    const glyph={'+':'+','*':'✦','#':'◆','.':''};
    const terrain={'#':'Roca · bloquea el paso','+':'Manantial · cura 10% al final del turno','*':'Resonancia · +20% de daño','.':'Sendero'};
    const status=u=>Object.keys(labels).filter(e=>u[e]).map(e=>labels[e]+' ×'+u[e]).join(' · ');
    const life=u=>'<i class="bt-life"><i style="width:'+100*u.hp/u.maxHp+'%"></i></i>';
    const detail=u=>name(u)+' · Nv. '+u.level+' · '+get(u).type+' · '+u.hp+'/'+u.maxHp+' PV'+
      (u.shield?' · Escudo '+u.shield:'')+(status(u)?' · '+status(u):'');
    host.className='bt';
    host.style.setProperty('--accent',b.tint);
    host.setAttribute('aria-label','Combate en '+b.region);
    container.replaceChildren(host);
    let skill=-1,fast=false,locked=false,ended=false,timer=null,hint='',page='',resume;
    function save(){onSave(copy(s));}
    function destroy(){
      ended=true;
      clearTimeout(timer);
      sizing.disconnect();
      host.remove();
    }
    function end(outcome){if(!ended){destroy();onEnd(outcome);}}
    function later(fn,ms){
      timer=setTimeout(()=>{
        if(ended||!host.isConnected) return;
        if(page) resume=fn;
        else fn();
      },fast?ms/3:ms);
    }
    function image(u,size,clip='idle'){
      const m=pic(u);
      return sprite(m,clip,u.enemy?2:3,size/max(m.w,m.h));
    }
    function btn(key,label,extra='',off=false,title='',accessible=''){
      return `<button type="button" data-bt="${key}" class="${extra}" ${off?'disabled':''} title="${title}" ${accessible?'aria-label="'+accessible+'"':''}>${label}</button>`;
    }
    function fit(){
      const cell=host.querySelector('.bt-cell');
      if(!cell||locked) return;
      const side=min(cell.clientHeight,cell.clientWidth)*.72;
      host.querySelectorAll('.bt-unit').forEach(token=>{
        const u=c.units[+token.dataset.u];
        token.innerHTML=image(u,side*(u.leader?1.14:1));
      });
    }
    const sizing=new ResizeObserver(fit);
    sizing.observe(host);
    function draw(){
      const focused=host.contains(document.activeElement)?document.activeElement.dataset.bt:null;
      const a=c.active, info=get(a),k=info.skills[skill],idx=s.order[s.cursor];
      const ready=!a.enemy&&!locked&&!s.result;
      const moves=ready&&skill<0?c.moves():[], targets=ready&&k?c.targets(skill):[];
      const giant=host.clientWidth>850;
      const size=max(27,min((host.clientWidth-(giant?406:36))/7,(window.innerHeight-(giant?225:238))/5,108)*.69);
      const order=s.order.slice(s.cursor).concat(s.order.slice(0,s.cursor)).map(i=>c.units[i]).filter(u=>u.hp);
      const line=order.map((u,i)=>btn('info'+c.units.indexOf(u),`
        ${image(u,31)}<span>${u.leader?'♛ ':''}${name(u)}${life(u)}</span>`,
        'bt-order '+(u.enemy?'foe ':'')+(!i?'current':''),false,detail(u))).join('');
      const board=Array.from(b.terrain,(v,p)=>{
        const j=c.units.findIndex(t=>t.hp&&t.cell===p),t=c.units[j],legal=targets.includes(j);
        const range=k&&dist(a.cell,p)<=k.range&&v!=='#',move=moves.includes(p);
        const danger=s.danger.includes(p);
        const css=['bt-cell',move?'path':'',range?'reach':'',legal?'mark':'',danger?'danger':'',
          v==='#'?'rock':'',t&&t.enemy?'foe':'',t===a?'current':''].join(' ');
        const value=legal?(friendly(k)?'+':'−')+c.preview(skill,j)+(k.effect==='haste'?'%':''):'';
        const title=terrain[v]+(t?' · '+detail(t):'')+(danger?' · '+b.pulse:'')+(value?' · '+value:'');
        const accessible=['Fila '+(floor(p/7)+1)+', columna '+(p%7+1),terrain[v],
          t?(t.leader?'Guardián':t.enemy?'Rival':'Aliado')+' '+detail(t):'Vacía',
          t===a?'Turno actual':'',danger?'Peligro, '+b.pulse+', '+labels[b.effect]:'',
          move?'Movimiento disponible':'',legal?'Objetivo de '+k.name+', '+value:
            range?'En alcance, sin objetivo válido':k?'Fuera de alcance':''].filter(Boolean).join(' · ');
        return btn('p'+p,`
          <em>${danger?'!':glyph[v]}</em>
          ${move?'<i class="bt-step"></i>':''}
          ${t?`<span class="bt-unit" data-u="${j}">${image(t,size*(t.leader?1.19:1))}</span>
            <span class="bt-health">${life(t)}${t.hp}${t.shield?' +'+t.shield:''}</span>
            ${t.leader?'<b class="bt-crown">♛</b>':''}
            ${status(t)?'<b class="bt-condition">'+status(t).split(' · ').map(l=>l.charAt(0)).join('')+'</b>':''}` : ''}
          ${value?'<strong>'+value+'</strong>':''}`,css,!t&&!move,title,accessible);
      }).join('');
      const skills=info.skills.map((sk,i)=>{
        const label=a.level<sk.level?'Nv. '+sk.level:a.cd[i]?'En '+a.cd[i]+' t.':'◆ '+sk.cost;
        return btn('s'+i,`<span>${sk.name}<small>${effects[sk.effect]} · Alcance ${sk.range}</small></span><b>${label}</b>`,
          'bt-skill '+(skill===i?'current':''),!ready||!c.available(i),sk.description);
      }).join('');
      const message=hint||(k?k.description+(targets.length?' Elegí un objetivo.':' No hay objetivos al alcance.'):
        a.enemy?'El rival está pensando…':s.moved?'Elegí una habilidad o recuperá energía.':'Movete a un punto iluminado o elegí una habilidad.');
      host.innerHTML=`<div class="bt-art" style="background-image:url(art/${1+floor(s.chapter/3)}.png);background-position:50% ${s.chapter%3*50}%"></div>
        <div class="bt-frame">
        <header><div><small>${b.region} · Nv. ${b.level}</small><h2>${b.title}</h2></div>
          <span>Ronda ${s.round} <i>·</i> Fase ${s.phase}</span>
          ${btn('fast',fast?'×3':'×1','',false,'Velocidad de combate')}${btn('help','Ayuda')}${btn('exit','Salir')}</header>
        <nav aria-label="Orden de iniciativa">${line}</nav>
        <div class="bt-layout"><main>
          <div class="bt-legend">${s.danger.length?'<strong>¡Evitá las marcas rojas! '+b.pulse+' · '+labels[b.effect]+'</strong>':'<span>● Paso</span><span>+ Cura 10%</span><span>✦ Daño +20%</span><span>◆ Roca</span>'}</div>
          <div class="bt-grid">${board}</div>
          <div class="bt-log" aria-live="polite">${s.log.slice(-2).join(' • ')||'Derrotá al guardián y sus dos acompañantes.'}</div>
        </main>
        <aside class="${a.enemy?'foe':''}">
          <div class="bt-name">${image(a,45)}<div><small>${a.enemy?'Turno rival':'Tu turno'} · ${info.type}</small><h3>${info.name}</h3></div>
          ${btn('info'+idx,'ⓘ','',false,'Ver ficha')}</div>
          <div class="bt-meter">${life(a)} <span>${a.hp} / ${a.maxHp} PV</span><b>◆ ${a.energy}/6</b></div>
          <div class="bt-skills">${skills}</div>
          <div class="bt-hint" role="status">${message}</div>
          <div class="bt-controls">${btn('cancel',k?'Cancelar':s.moved?'Deshacer':'Mover','',!ready||(!k&&!s.moved))}
          ${btn('rest','Descansar','',!ready,'Terminá el turno con +1 de energía y escudo.')}</div>
        </aside></div></div>`;
      fit();
      if(page) panel();
      else if(focused){
        const prior=host.querySelector('[data-bt="'+focused+'"]:enabled');
        const target=k&&focused.startsWith('s')&&host.querySelector('.bt-cell.mark');
        (target||prior||host.querySelector('.bt-cell.current')).focus({preventScroll:true});
      }
    }
    let opener;
    function panel(){
      opener=document.activeElement;
      host.querySelector('.bt-frame').inert=true;
      const info=page.startsWith('info')?c.units[+page.slice(4)]:null;
      let content='';
      if(page==='exit') content='<h2>¿Salir del combate?</h2><p>Vas a volver al viaje.</p>'+btn('quit','Salir al viaje');
      else if(page==='result') content=`<small>${b.region} · Ronda ${s.round}</small><h2>${s.result==='win'?'¡Victoria!':'Fin del combate'}</h2>
        <p>${s.result==='win'?'El equipo recuperó la calma.':s.round>40?'Pasaron las 40 rondas.':'Tu equipo necesita descansar.'}</p>`+
        btn('done','Continuar','current');
      else if(info){
        const m=get(info);
        content=`${image(info,80)}<h2>${name(info)}</h2><p>${detail(info)}</p>
          <p>Ataque ${info.attack} · Defensa ${info.defense} · Velocidad ${info.speed} · Energía ${info.energy}</p>
          <p><b>${m.passive.name}</b> · ${m.passive.description}</p>
          ${m.skills.map(k=>'<p><b>'+k.name+'</b> · '+k.description+' · ◆ '+k.cost+' · Alcance '+k.range+' · Recarga '+k.cooldown+'</p>').join('')}`;
      } else content=`<h2>Cómo jugar</h2>
        <p>Derrotá a los tres rivales antes de que terminen las 40 rondas. La fila superior muestra el orden por velocidad. Tocá una criatura para ver su ficha.</p>
        <p>En tu turno podés moverte dos casillas en línea horizontal o vertical, doblando si querés. Las rocas y las criaturas bloquean el paso. Las habilidades atraviesan los obstáculos.</p>
        <p>Elegí una habilidad y después un objetivo marcado. El número anticipa el efecto antes del escudo. El alcance se cuenta sin diagonales. Podés deshacer el movimiento antes de actuar.</p>
        <p>Recuperás 2 de energía por turno, hasta 6. Descansar suma 1 y da escudo. El manantial (+) cura al cerrar el turno. La estrella (✦) da más daño.</p>
        <p>Cuando al guardián le quede 60% de vida o menos, va a marcar el suelo al final de cada turno. Salí antes de su próximo turno para evitar ${b.pulse} (12% de vida y ${labels[b.effect].toLowerCase()}).</p>
        <h3>Últimas jugadas</h3><p>${s.log.join('<br>')||'Empieza la primera ronda.'}</p>`;
      host.insertAdjacentHTML('beforeend',`<div class="bt-veil"><div role="dialog" aria-modal="true" aria-labelledby="bt-heading">${content}
        ${page==='result'?'':btn('close','Volver','current')}</div></div>`);
      host.querySelector('.bt-veil h2').id='bt-heading';
      host.querySelector('.bt-veil button.current').focus();
    }
    function turn(){
      locked=false;
      skill=-1;
      hint='';
      if(s.result) page='result';
      draw();
      if(!s.result&&c.active.enemy) later(()=>{
        const plan=c.plan();
        if(plan.cell!==c.active.cell) walk(plan.cell);
        later(()=>action(plan.skill,plan.target),380);
      },420);
    }
    function walk(p){
      const old=c.active.cell;
      if(!c.move(p)) return;
      save();
      skill=-1;
      hint='';
      draw();
      const token=host.querySelector('[data-u="'+s.order[s.cursor]+'"]');
      if(!token||window.matchMedia('(prefers-reduced-motion: reduce)').matches) return;
      const pos=n=>host.querySelector('[data-bt="p'+n+'"]').getBoundingClientRect();
      const u=pos(old),v=pos(p);
      token.innerHTML=image(c.active,token.querySelector('.sprite').offsetWidth,'walk');
      token.animate([{transform:'translate('+(u.x-v.x)+'px,'+(u.y-v.y)+'px)'},{transform:'none'}],fast?90:290)
        .onfinish=()=>{if(token.isConnected) draw();};
    }
    function action(i,j){
      const actor=s.order[s.cursor],origin=copy(c.units);
      if(i>=0&&!c.canAct(i,j)) return;
      locked=true;
      hint='';
      skill=-1;
      draw();
      if(i<0) c.wait();
      else c.act(i,j);
      save();
      host.querySelectorAll('.bt-unit').forEach(token=>{
        const n=+token.dataset.u,u=origin[n],delta=c.units[n].hp-u.hp;
        if(n!==actor&&!delta&&n!==j) return;
        const clip=n===actor?(i<0?'sleep':'action'):delta<0?'hit':'interact';
        token.innerHTML=image(u,token.querySelector('.sprite').offsetWidth,clip);
        token.classList.add(delta<0?'bt-impact':'bt-pulse');
        if(delta) token.insertAdjacentHTML('beforeend','<b class="bt-float">'+(delta>0?'+':'')+delta+'</b>');
      });
      host.querySelector('.bt-hint').textContent=c.events[0]||'';
      later(turn,730);
    }
    host.addEventListener('keydown',e=>{
      if(e.key==='Escape'){
        const button=host.querySelector(page?'[data-bt="close"]':'[data-bt="cancel"]:enabled');
        if(button){e.preventDefault();e.stopPropagation();button.click();}
      }
    });
    host.addEventListener('click',e=>{
      const target=e.target.closest('[data-bt]');
      if(!target||target.disabled||ended) return;
      const key=target.dataset.bt;
      if(page){
        if(key==='quit'){save();end('exit');}
        if(key==='done') end(s.result);
        if(key==='close'){
          page='';
          host.querySelector('.bt-veil').remove();
          host.querySelector('.bt-frame').inert=false;
          if(host.contains(opener)) opener.focus();
          if(resume){const f=resume;resume=null;f();}
        }
        return;
      }
      if(key==='fast'){fast=!fast;target.textContent=fast?'×3':'×1';return;}
      if(key==='help'||key==='exit'||key.startsWith('info')){
        if(!locked){page=key;panel();}
        return;
      }
      if(c.active.enemy||locked||s.result) return;
      hint='';
      if(key==='rest') return action(-1,-1);
      if(key==='cancel'){
        if(skill<0){c.undo();save();}
        skill=-1;
      } else if(key[0]==='s'){
        const i=+key.slice(1);skill=skill===i?-1:i;
      } else if(key[0]==='p'){
        const p=+key.slice(1),j=c.units.findIndex(u=>u.hp&&u.cell===p);
        if(skill<0&&j<0) return walk(p);
        if(skill<0){page='info'+j;panel();return;}
        if(c.canAct(skill,j)) return action(skill,j);
        hint='Elegí una de las criaturas marcadas.';
      }
      draw();
    });
    save();
    turn();
    return destroy;
  }
  root.BATTLE={Combat,start};
})(typeof window!=='undefined'?window:globalThis);

