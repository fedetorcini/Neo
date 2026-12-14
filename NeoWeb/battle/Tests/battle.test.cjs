'use strict';
const assert=require('node:assert/strict');
const path=require('node:path');
const fs=require('node:fs');
global.window=global;
const abilities=process.env.NEO_ABILITIES||path.resolve(__dirname,'../../abilities');
require(path.join(abilities,'units.js'));
require(path.join(abilities,'abilities.js'));
require('../bosses.js');
require('../battle.js');
assert.deepEqual(BOSSES,require('../bosses.json'));
assert.equal(BOSSES.bosses.length,9);
const team=(ids,level,bond)=>ids.map(id=>({id,level,bond,xp:0}));
let total=0, warnings=0;
const traces=[];
for(const [ch,b] of BOSSES.bosses.entries()){
  assert.match(b.terrain,/^[.#*+]{35}$/);
  assert.equal(b.level,5+4*ch);
  for(const [ids,extra,bond] of [
    [ch===0?[5,39,43]:ch===8?[148,149,150]:[6,40,44],0,0],
    [[6,40,44],2,100],
    [[5,39,43],0,0]
  ]){
    const members=team(ids,b.level+extra,bond);
    let c=new BATTLE.Combat(),s=c.start(ch,members);
    const trace={ch,members,states:[]};
    let moves=0;
    while(!s.result){
      assert.ok(moves++<250);
      const cells=s.units.filter(u=>u.hp).map(u=>u.cell);
      assert.equal(new Set(cells).size,cells.length);
      for(const p of cells) assert.notEqual(b.terrain[p],'#');
      for(const u of s.units){
        assert.ok(u.energy>=0&&u.energy<=6);
        assert.ok(u.hp>=0&&u.hp<=u.maxHp);
        assert.ok(u.cd.every(n=>n>=0));
      }
      if(s.danger.length){warnings++;assert.equal(s.phase,2);}
      const prev=JSON.stringify(s);
      assert.equal(c.move(c.active.cell),false);
      assert.equal(c.act(0,-1),false);
      if(c.moves().length){
        assert.ok(c.move(c.moves()[0]));
        assert.equal(c.moves().length,0);
        assert.ok(c.undo());
      }
      assert.equal(JSON.stringify(s),prev);
      const resumed=new BATTLE.Combat();
      resumed.resume(JSON.parse(prev));
      resumed.auto();
      c.auto();
      assert.deepEqual(resumed.state,s);
      if(process.argv.includes('--traces')) trace.states.push(structuredClone(s));
      total++;
    }
    if(ids[0]!==5||ch===0){
      assert.equal(s.result,'win',b.region);
      assert.equal(s.phase,2);
    }
    traces.push(trace);
    console.log(b.region,ids.join('/'),'+'+extra,'bond '+bond,s.result,s.round);
  }
}
assert.ok(warnings>0);
if(process.argv.includes('--traces')) fs.writeFileSync(process.argv.at(-1),JSON.stringify(traces));
console.log(total,'turnos y reanudaciones correctos.');
