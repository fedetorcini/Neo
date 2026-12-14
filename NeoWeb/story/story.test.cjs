'use strict';
// Ejecutar con node story.test.cjs desde esta carpeta. Sin dependencias.
const assert = require('node:assert/strict');
global.window = {CAMPAIGN:require('./campaign.json')};
require('./story.js');
const S = window.STORY;
const all = S.chapters.flatMap(c=>[...c.main,...c.side,...c.personal]);
const save = s => JSON.parse(JSON.stringify(s));
const checkLines = ls => {
  assert.ok(ls.length);
  for (const [who,text,face] of ls) {
    assert.ok(Number.isInteger(who) && who>=0 && who<=36);
    assert.ok(typeof text==='string' && text.trim().length>5);
    assert.ok([0,1,2,3].includes(face));
  }
};
assert.equal(S.chapters.length,9);
assert.equal(S.chains.length,12);
assert.equal(new Set(all.map(q=>q.id)).size,96);
assert.equal(all.length,96);
assert.equal(S.endings.length,4);
for (const chain of S.chains) {
  assert.ok(chain.length>=2 && chain[0].chapter<chain[1].chapter);
  assert.equal(chain[1].requires,chain[0].id);
  assert.ok(!S.available(S.init(),chain[1].chapter).includes(chain[1]));
}
for (const [i,c] of S.chapters.entries()) {
  assert.equal(c.main.length,3);
  assert.equal(c.side.length,5);
  const s = S.init();
  assert.deepEqual(S.close(s,i),[]);
  assert.equal(S.choose(s,c.main[1],0),null);
  for(const q of c.main) {
    assert.ok(S.available(s,i).includes(q));
    S.choose(s,q,0);
  }
  assert.ok(S.ready(s,i));
  assert.ok(S.close(s,i).length);
  assert.deepEqual(S.available(s,i),[]);
  assert.equal(S.choose(s,c.side[0],0),null);
}
for (const q of all) {
  checkLines(q.lines);
  assert.ok(q.who>0 && q.who<=36);
  assert.ok(q.creature===null || q.creature>0 && q.creature<=150);
  for(const choice of q.choices) {
    assert.ok(choice.label && choice.result);
    if(choice.defer) assert.equal(choice.reward,0);
    else assert.ok(choice.reward>=1 && choice.reward<=5);
  }
}
for(const a of [0,1,2]) for(const b of [0,1,2]) {
  const s=S.init(), {main,side}=S.chapters[0];
  main.forEach(q=>S.choose(s,q,0));
  [a,b].forEach((v,i)=>{
    const q=side[i];
    if(v===2) return;
    S.seen(s,q);
    if(i===0 || v===0) { S.choose(s,q,1); S.seen(s,q); assert.equal(S.lines(s,q).length,1); }
    assert.ok(S.available(s,0).includes(q));
    if(v===0) S.choose(s,q,0);
  });
  const d=save(s);
  const ep=S.close(d,0);
  assert.equal(ep.length,2);
  assert.equal(d.done.s11??2,a);
  assert.equal(d.done.s12??2,b);
  const after=save(d);
  assert.deepEqual(S.close(d,0),ep);
  assert.deepEqual(after,d);
}
const finals=new Set();
for(const target of [0,1,2,3]) {
  let s=S.init();
  for (let i=0; i<9; i++) {
    for (const q of [...S.chapters[i].side,...S.chapters[i].personal,...S.chapters[i].main]) {
      assert.ok(S.available(s,i).includes(q),q.id);
      S.seen(s,q);
      const orig=save(s);
      checkLines(S.lines(s,q));
      assert.deepEqual(orig,s);
      for(const [k,ch] of q.choices.entries()) {
        const copy=save(s);
        assert.ok(S.choose(copy,q,k));
        if(!ch.defer) {
          const d=save(copy);
          assert.equal(S.choose(copy,q,k),null);
          assert.deepEqual(copy,d);
        }
      }
      const k=q.choices.findIndex(ch=>ch.vote===target);
      S.choose(s,q,k<0?0:k);
      s=save(s);
    }
    assert.ok(S.close(s,i).length);
  }
  assert.equal(Object.keys(s.done).length,96);
  const e=S.ending(s);
  assert.equal(e.id,target);
  assert.ok(e.epilogue.length>=17);
  finals.add(e.id);
}
assert.equal(finals.size,4);
console.log('96 escenas · 9 inicios · 9 combinaciones del bosque · 12 cadenas · 4 finales OK');
