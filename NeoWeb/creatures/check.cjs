// Prueba independiente de los archivos que recibe el navegador.
const fs=require('node:fs')
const zlib=require('node:zlib')
const assert=require('node:assert/strict')
process.chdir(__dirname)
global.window={}
require('./creatures.js')
const items=window.CREATURES
function png(file,w,h) {
  const image=fs.readFileSync(file.slice('creatures/'.length))
  assert.equal(image.readUInt32BE(16),w)
  assert.equal(image.readUInt32BE(20),h)
  const bytes=zlib.inflateSync(image.subarray(41,41+image.readUInt32BE(33)))
  assert.equal(bytes.length,(w*4+1)*h)
  return bytes
}
assert.equal(items.length,150)
assert(items.every(a=>a.animated))
assert.equal(items.filter(a=>a.evolves).length,55)
const cycles=['idle','walk','action','run','interact','sleep','hit','blink']
let n=0,min=66,unique=new Set()
for(const {name,w,h,clips,sheet,template,size} of items){
  assert.deepEqual(Object.keys(clips).sort(),cycles.slice().sort(),name)
  assert.equal(new Set(Object.values(clips).flat()).size,22,name+' tiene cuadros sin usar')
  const W=22*w
  const bytes=png(sheet,W,3*h)
  png(template,w*22,h*3)
  const all=new Set()
  const poses=new Set()
  for(let row=0;row<3;row++){
    const hashes=[]
    for(let col=0;col<22;col++){
      let sum=0,lit=0
      for(let j=0;j<h;j++){
        const p=(row*h+j)*(W*4+1)+1+col*w*4
        const slice=bytes.subarray(p,p+w*4)
        sum=zlib.crc32(slice,sum)
        for(let x=0;x<w;x++){
          if(slice[x*4+3]===0) continue
          lit++
          if(size==='XS')assert(x>=4&&x<28&&j>=6&&j<30,name+' fuera del recuadro XS')
        }
      }
      assert(lit>25,name+' vacío')
      hashes.push(sum);all.add(sum);n++
    }
    for(const [clip,cols] of Object.entries(clips)){
      assert(cols.every(k=>Number.isInteger(k)&&k>=0&&k<hashes.length))
      assert(new Set(cols.map(k=>hashes[k])).size>1,name+' '+clip+' sin movimiento en fila '+row)
    }
    poses.add(hashes[0])
    if(!row){assert(!unique.has(hashes[0]),name+' repetido');unique.add(hashes[0])}
  }
  assert.equal(poses.size,3,name+' repite una dirección en reposo')
  assert.equal(all.size,66,name+' tiene cuadros repetidos en la hoja')
  min=Math.min(min,all.size)
}
console.log(items.length+' especies únicas, '+n+' cuadros dibujados, 150 guías, '+min+' cuadros únicos como mínimo por hoja animada.')
