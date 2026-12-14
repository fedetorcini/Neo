'use strict';
const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');
const {test} = require('node:test');
global.window = {};
require('../../creatures/creatures.js');
require('../units.js');
require('../abilities.js');
const {GROWTH:g, RPG:roster, CREATURES:catalog} = window;
const {units} = roster;
const types = [...new Set(units.flatMap(u=>u.type.split(' / ')))];
const unique = values => new Set(values).size;

test('Fichas, campos, habilidades activas y pasivas', () => {
  assert.deepEqual(roster,require('../units.json'));
  assert.equal(units.length,150);
  assert.equal(unique(units.map(u=>u.id)),150);
  for(const key of ['passive','field']) assert.equal(unique(units.map(u=>u[key].name)),150);
  assert.equal(unique(units.map(u=>u.skills[3].name)),150);
  const reps = {5:'push',39:'circuit',31:'tide',12:'echo',47:'light',16:'ice',1:'grow',45:'memory',42:'link'};
  for (const [id,effect] of Object.entries(reps)) assert.equal(g.unit(+id).field.effect,effect);
  for (const u of units) {
    const ref = catalog[u.id-1];
    assert.equal(u.name,ref.name);
    assert.equal(u.type,ref.type);
    assert.equal(u.evolves,ref.evolves||0);
    assert.equal(u.evolutionLevel ? 'Nv. '+u.evolutionLevel : u.evolutionItem,ref.condition||'');
    assert.ok(u.hp>=88 && u.hp<=135 && u.attack>=22 && u.attack<=34);
    assert.ok(u.defense>=12 && u.defense<=24 && u.speed>=10 && u.speed<=31);
    assert.ok(Object.values(reps).includes(u.field.effect));
    assert.ok(['armor','fierce','regen','focus','vitality'].includes(u.passive.effect));
    assert.equal(unique(u.skills.map(s=>s.name)),4);
    assert.deepEqual(u.skills.map(s=>s.level),[1,1,5,10]);
    assert.equal(u.skills[0].effect,'hit');
    assert.equal(u.skills[0].cost + u.skills[0].cooldown,0);
    for (const [i,s] of u.skills.entries()) {
      assert.ok(s.name && s.description && s.range >= 1 && s.range <= 4);
      assert.ok(['hit','heal','guard','haste','slow','weaken','drain','burn','burst'].includes(s.effect));
      assert.ok(s.effect==='haste' ? s.power===25 : s.power>=70 && s.power<=145);
      if (i) assert.ok(s.cooldown>=1 && s.cooldown<=3 && s.cost>=2 && s.cost<=5);
    }
    assert.ok(u.skills[1].cost<=3);
    assert.ok(u.passive.effect!=='vitality'||u.skills.some(s=>s.effect==='heal'));
  }
});

test('Crecimiento sin mutación, nivel máximo y 55 evoluciones del catálogo', () => {
  let changes = 0;
  for(const u of units){
    const m = Object.freeze(g.create(u.id));
    assert.equal(g.learned(m).length,2);
    const atFive = g.train(m,45+50+55+60,40);
    assert.deepEqual(atFive,{id:u.id,level:5,bond:40,xp:0});
    assert.equal(g.learned(atFive).length,3);
    const max = g.train(atFive,999999,100);
    assert.deepEqual(max,{id:u.id,level:60,xp:0,bond:100});
    assert.equal(g.required(60),0);
    assert.equal(g.learned(max).length,4);
    for(const stat in g.stats(m)) assert.ok(g.stats(max)[stat]>g.stats(atFive)[stat]);
    if(!u.evolves) {
      assert.equal(g.canEvolve(max),false);
      continue;
    }
    changes++;
    const ready = g.create(u.id,u.evolutionLevel||1,38,12);
    assert.equal(g.canEvolve(u.evolutionLevel?{...ready,level:ready.level-1}:ready),false);
    assert.equal(g.canEvolve(ready,u.evolutionItem),true);
    assert.deepEqual(g.evolve(ready,u.evolutionItem),{...ready,id:u.evolves});
    assert.ok(g.unit(u.evolves));
  }
  assert.equal(changes,55);
});

test('18 tipos con tres ventajas cada uno. Los tipos dobles no acumulan multiplicadores.', () => {
  assert.equal(types.length,18);
  for (const t of types) {
    assert.equal(types.filter(d=>g.matchup(t,d)===125).length,3);
    assert.equal(types.filter(d=>g.matchup(t,d)===80).length,3);
  }
  for(const a of units) for(const d of units)
    assert.equal(g.matchup(a.type,d.type)*g.matchup(d.type,a.type),10000);
  assert.equal(g.matchup('Planta','Agua / Volador'),100);
  assert.equal(g.matchup('Fuego','Planta / Bicho'),125);
});

test('Casos compartidos con C#', () => {
  const fixtures = {
    growth:units.map((u,i)=>{
      const member = g.create(u.id,[1,4,9,16,23,33,50,59,60][i%9],i%101,13);
      const xp = [0,49,130,700,1800,6000][i%6];
      const bond = 11;
      const item = i%2 ? '' : u.evolutionItem;
      const trained = g.train(member,xp,bond);
      const result = g.evolve(trained,item);
      return {member,xp,bond,item,result,stats:g.stats(result),
        learned:g.learned(result).length,required:g.required(result.level)};
    }),
    types:types.flatMap(a=>types.map(d=>({a,d,value:g.matchup(a,d)})))
      .concat(units.map((u,i)=>({a:u.type,d:units[149-i].type,value:g.matchup(u.type,units[149-i].type)})))
  };
  const file = path.join(__dirname,'parity.json');
  if (process.argv.includes('--fixtures')) fs.writeFileSync(file,JSON.stringify(fixtures)+'\n');
  assert.deepEqual(fixtures,JSON.parse(fs.readFileSync(file,'utf8')));
});
