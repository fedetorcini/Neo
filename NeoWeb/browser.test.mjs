// Node 24. Usa Chrome con un perfil temporal independiente de la partida del usuario.
import {spawn} from 'node:child_process';
import fs from 'node:fs';
import os from 'node:os';
import path from 'node:path';
import assert from 'node:assert/strict';
import {setTimeout as wait} from 'node:timers/promises';
const chrome=process.env.NEO_CHROME||'C:/Program Files/Google/Chrome/Application/chrome.exe';
assert(fs.existsSync(chrome),'Indicá la ruta del navegador en NEO_CHROME');
const profile=fs.mkdtempSync(path.join(os.tmpdir(),'neo-ui-'));
const child=spawn(chrome,['--headless=new','--disable-gpu','--no-first-run','--no-default-browser-check',
  '--remote-debugging-port=0','--user-data-dir='+profile,'about:blank'],{windowsHide:true,stdio:'ignore'});
const exited=new Promise(resolve=>child.once('exit',resolve));
const portFile=path.join(profile,'DevToolsActivePort');
const errors=[];
let ws,seq=0;
const pending=new Map();
function send(method,params={}){
  const id=++seq;
  return new Promise((resolve,reject)=>{
    const timeout=setTimeout(()=>reject(Error(method+' agotó el tiempo')),45000);
    pending.set(id,msg=>{
      clearTimeout(timeout);
      if(msg.error)reject(Error(msg.error.message));
      else resolve(msg.result);
    });
    ws.send(JSON.stringify({id,method,params}));
  });
}
async function evaluate(expression){
  const out=await send('Runtime.evaluate',{expression,returnByValue:true,awaitPromise:true});
  if(out.exceptionDetails)throw Error(out.exceptionDetails.exception?.description||out.exceptionDetails.text);
  return out.result.value;
}
async function exercise(cases){
  const find=s=>document.querySelector(s);
  const check=(value,label)=>{if(!value)throw Error(label)};
  const click=s=>{check(find(s),s);find(s).click()};
  const keys=actions=>{
    for(const key of actions) window.dispatchEvent(new KeyboardEvent('keydown',{key}));
  };
  const sleep=ms=>new Promise(resolve=>setTimeout(resolve,ms));
  const frame=()=>new Promise(resolve=>requestAnimationFrame(()=>requestAnimationFrame(resolve)));
  const widthOK=s=>check(find(s).scrollWidth<=find(s).clientWidth+1,'Desborde '+s+' '+game.i);
  const pageBefore=localStorage.getItem('neo.cauce.v1');
  let steps=0;
  for(let i=0;i<9;i++){
    chapterSelect();
    document.querySelectorAll('.chapter')[i].click();
    click('.intro button');
    widthOK('.hub');
    journal();
    check(find('#modal').getAttribute('aria-label')||find('#modal h2[id]')?.id===find('#modal').getAttribute('aria-labelledby'),'Diario sin nombre');
    modal.close();
    for(const {quest,actions} of cases.filter(c=>c.chapter===i)){
      challenge(quest);
      await frame();
      widthOK('.neo-world');
      if(innerWidth===390) {
        const rect=find('[data-w="w"]').getBoundingClientRect();
        check(rect.width>=44&&rect.height>=44,'Flecha pequeña '+quest);
        check(find('.nw-touch')?.offsetHeight||find('.nw-help')?.offsetHeight,'Ayuda oculta '+quest);
      }
      const half=actions.length>>1;
      keys(actions.slice(0,half));
      click('[data-w="exit"]');
      challenge(quest);
      keys(actions.slice(half));
      steps+=actions.length;
      const map=WORLD.data.regions[i].maps.find(m=>m.quest===quest);
      check(WORLD.solved(map,game.rpg.maps.find(m=>m.quest===quest)),'Sin resolver '+(quest||i));
      if(quest){
        for(let n=0;n<50&&game.stage!=='scene';n++)await sleep(50);
        check(game.stage==='scene'&&game.quest===quest,'No se abrió '+quest);
        go('hub');
      }else click('[data-w="exit"]');
    }
    challenge(null);
    await frame();
    widthOK('.bt');
    const cells=[...document.querySelectorAll('.bt-cell')];
    check(cells.length===35&&cells.every(c=>c.getAttribute('aria-label')),'Casillas sin nombre '+i);
    click('[data-bt="exit"]');click('[data-bt="quit"]');
    check(game.rpg.battle?.chapter===i,'Duelo sin guardar '+i);
    challenge(null);
    click('[data-bt="exit"]');click('[data-bt="quit"]');
  }
  check(pageBefore===localStorage.getItem('neo.cauce.v1'),'Se modificó la partida durante la vista previa');
  return {width:innerWidth,steps};
}
try{
  for(let i=0;i<200&&!fs.existsSync(portFile);i++)await wait(100);
  const port=parseInt(fs.readFileSync(portFile,'utf8'));
  const list=await (await fetch('http://127.0.0.1:'+port+'/json/list')).json();
  ws=new WebSocket(list.find(t=>t.type==='page').webSocketDebuggerUrl);
  await new Promise((resolve,reject)=>{ws.onopen=resolve;ws.onerror=reject});
  ws.onmessage=e=>{
    const m=JSON.parse(e.data);
    if(m.id){pending.get(m.id)?.(m);pending.delete(m.id)}
    if(m.method==='Runtime.exceptionThrown')errors.push(m.params.exceptionDetails.exception?.description);
  };
  await send('Runtime.enable');
  await send('Page.enable');
  const fixtures=JSON.parse(fs.readFileSync(new URL('world/solutions.json',import.meta.url))).cases;
  assert.equal(fixtures.length,36);
  for(const [width,height] of [[390,844],[1366,768]]){
    await send('Emulation.setDeviceMetricsOverride',{width,height,deviceScaleFactor:1,mobile:false});
    await send('Page.navigate',{url:new URL('index.html',import.meta.url).href});
    for(let i=0;i<100&&!await evaluate("!!document.querySelector('.menu')");i++)await wait(100);
    console.log(await evaluate('('+exercise.toString()+')('+JSON.stringify(fixtures)+')'));
    assert.deepEqual(errors,[]);
  }
}finally{
  if(ws?.readyState===1){
    ws.send(JSON.stringify({id:++seq,method:'Browser.close'}));
    ws.close();
  }
  for(let i=0;i<40&&child.exitCode===null;i++)await wait(100);
  if(child.exitCode===null)child.kill();
  await exited;
  fs.rmSync(profile,{recursive:true,force:true,maxRetries:5,retryDelay:250});
}
