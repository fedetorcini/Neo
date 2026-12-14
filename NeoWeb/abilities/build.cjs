'use strict';
// node build.cjs desde cualquier carpeta. Solo se lee el catálogo canónico.
const fs = require('node:fs');
const path = require('node:path');
const vm = require('node:vm');
const assert = require('node:assert/strict');
const read = file => fs.readFileSync(path.join(__dirname, file), 'utf8');
const window = {};
vm.runInNewContext(read('../creatures/creatures.js'), {window});

const fields = {
  push:'Empuja rocas.', circuit:'Gira las flechas del circuito.', tide:'Abre compuertas.',
  echo:'Hace sonar las vetas.', light:'Enciende y apaga faroles.', ice:'Recoge cristales de hielo.',
  grow:'Cultiva semillas en cadena.', memory:'Revela cartas de memoria.',
  link:'Empuja rocas y enciende faroles en la fuente.'
};

// Los perfiles fijan la distribución de atributos y la especialidad pasiva.
const roles = {
  G:['Guardia',116,24,21,10,'armor',10,'Recibe un 10% menos de daño.'],
  A:['Atacante',99,30,15,17,'fierce',25,'Inflige un 25% más de daño con la mitad de vida o menos.'],
  C:['Apoyo',99,25,17,19,'vitality',20,'Sus curaciones recuperan un 20% más de vida.'],
  T:['Control',93,26,15,21,'focus',15,'Si no se movió, inflige un 15% más de daño.'],
  R:['Velocista',89,26,13,26,'regen',5,'Recupera el 5% de su vida máxima por turno.']
};
const effects = {
  h:['heal',100,3,'Cura a un aliado.'],
  s:['slow',85,2,'Golpea y reduce el movimiento en 1 durante 2 turnos.'],
  w:['weaken',85,2,'Golpea y baja el ataque un 25% durante 2 turnos.'],
  t:['haste',25,2,'Otorga a un aliado 1 de movimiento y un 25% más de ataque durante 2 turnos.'],
  b:['burst',100,3,'Golpea al objetivo y a los rivales adyacentes.'],
  f:['burn',75,3,'Golpea y quema durante 2 turnos. Quita un 7% de vida máxima por turno.'],
  d:['drain',95,3,'Recupera la mitad del daño infligido.'],
  g:['guard',100,3,'Da a un aliado un escudo que dura hasta agotarse.']
};

// La familia comparte vocabulario elemental. En las formas mixtas se usa también el segundo tipo.
const names = {
  Planta:['Latigazo','savia'], Agua:['Salpicón','agua'], Fuego:['Fogonazo','fuego'],
  Hielo:['Carámbano','hielo'], Bicho:['Picadura','seda'], Roca:['Pedrada','roca'],
  Tierra:['Sacudida','arena'], Lucha:['Golpe corto','ímpetu'], Volador:['Ráfaga','viento'],
  Hada:['Guiño','luz'], Eléctrico:['Chisporroteo','chispas'], Veneno:['Punción','polen'],
  Psíquico:['Impulso mental','sueños'], Siniestro:['Amague','sombras'], Normal:['Topetazo','vigor'],
  Fantasma:['Escalofrío','bruma'], Dragón:['Rugido','escamas'], Acero:['Impacto','metal']
};
const forms = {
  s:['Lazo','Red'], w:['Velo','Nube'], t:['Carrera','Ritmo'], b:['Onda','Ciclón'],
  d:['Sorbo','Espiral'], g:['Muro','Capa'], f:['Ascua','Lluvia ardiente'], h:['Bálsamo','Pulso']
};
const rows = read('loadouts.txt').trim().split(/\r?\n/);
assert.equal(rows.length,150);
const units = window.CREATURES.map((species,index) => {
  const [setup,signature,passive] = rows[index].split('|');
  const [key,field,profile,codes] = setup.split(' ');
  const {id,name,type,evolves,condition} = species;
  assert.equal(id,+key);
  assert.ok(fields[field] && signature && passive && codes.length === 3);
  const [role,hp,attack,defense,speed,effect,power,description] = roles[profile];
  assert.ok(effect !== 'vitality' || codes.includes('h'), name);
  const evolved = window.CREATURES[index - 1]?.evolves === id;
  const stage = evolved ? (evolves ? 1 : 2) : evolves ? 0 : id >= 145 ? 2 : 1;
  const [main,secondary = main] = type.split(' / ');
  const range = {G:1,A:1,C:2,T:3,R:2}[profile];
  const skills = [{
    name:names[main][0], effect:'hit', power:110-10*range, cost:0, range, cooldown:0,
    level:1, description:'Ataque básico sin costo de energía.'
  }];
  for (const [slot,code] of [...codes].entries()) {
    const [action,base,cost,text] = effects[code];
    const skillName = slot === 2 ? signature :
      forms[code][slot]+' de '+names[slot ? secondary : main][1];
    const distance = Math.min(4,range + (slot === 2 || 'ght'.includes(code) ? 1 : 0));
    skills.push({name:skillName, effect:action,
      power: code === 't' ? 25 : base + slot*15 + (2-range)*5,
      cost:code === 't' ? 2 : cost + slot, range:distance,
      cooldown:code === 't' ? 2 : slot + 1, level:[1,5,10][slot], description:text});
  }
  const evolutionLevel = condition?.startsWith('Nv. ') ? Number(condition.slice(4)) : 0;
  const sturdy = ['Roca','Acero','Tierra','Hielo'].includes(secondary);
  const swift = ['Volador','Bicho','Eléctrico','Siniestro'].includes(secondary);
  const sturdyHp = sturdy ? 3 : swift ? -1 : 1;
  return {
    id,name,type,role,
    hp:hp + stage*8 + sturdyHp, attack:attack + stage*2 - (sturdy ? 1 : 0),
    defense:defense + stage + (sturdy ? 1 : 0), speed:speed + stage*2 + (swift ? 1 : 0),
    evolves:evolves || 0, evolutionLevel, evolutionItem:evolutionLevel ? '' : condition || '',
    skills, passive:{name:passive,effect,power,description},
    field:{name:id === 85 ? 'Destello de cuarzo' : species.ability,effect:field,description:fields[field]}
  };
});
const data = JSON.stringify({units},null,2);
fs.writeFileSync(path.join(__dirname,'units.json'), data+'\n');
fs.writeFileSync(path.join(__dirname,'units.js'), 'window.RPG='+JSON.stringify({units})+';\n');
console.log('Generadas '+units.length+' fichas de combate y exploración.');
