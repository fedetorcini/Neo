// Catálogo de cortes en píxeles, con origen superior izquierdo.
const fs=require('node:fs'),path=require('node:path'),assert=require('node:assert/strict');
global.window={};
require('./cast/cast.js');
require('./creatures/creatures.js');
function dims(file){
  const buf=fs.readFileSync(path.join(__dirname,file));
  return [buf.readUInt32BE(16),buf.readUInt32BE(20)];
}
function entry({id,name,w,h,sheet,portrait='',clips,type,bio,role,look,habitat,food,trait,ability}){
  const [width,height]=dims(sheet);
  assert.equal(height,h*3,sheet);
  assert.equal(width%w,0);
  assert.equal(Object.keys(clips).length,8);
  for(const sequence of Object.values(clips)){
    assert(sequence.length&&sequence.every(f=>Number.isInteger(f)&&f>=0&&f<width/w),sheet);
  }
  if(portrait){
    const [x,y]=dims(portrait);
    assert.equal(x,4*y);
  }
  return {id,name,w,h,sheet,portrait,bio,role,look,habitat,food,trait,ability,type,
    foot:type?h-2:46,clips:Object.entries(clips).map(([name,frames])=>({name,frames}))};
}
const cast=window.CAST.map(entry),creatures=window.CREATURES.map(entry);
assert.equal(cast.length,36);
assert.equal(creatures.length,150);
const backgrounds=Array.from({length:7},(_,i)=>'art/'+i+'.png');
for(const file of backgrounds) assert(Math.max(...dims(file))<=8192);
const json=JSON.stringify({cast,creatures,backgrounds},null,2)+'\n';
const output=path.join(__dirname,'visuals.json');
if(process.argv.includes('--check')) assert(fs.readFileSync(output,'utf8').replaceAll('\r','')===json,'Regenerá visuals.json');
else fs.writeFileSync(output,json);
console.log('186 hojas, 1488 clips, 144 expresiones y 7 atlas verificados');
