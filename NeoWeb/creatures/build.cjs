// node build.cjs · sin dependencias, Node 22.15+.
const {render,save}=require('./ink.cjs')
const draw=require('./species.cjs')
const fs=require('node:fs'),items=require('./catalogue.cjs')
process.chdir(__dirname)
for(const dir of ['sheets','guides'])fs.mkdirSync(dir,{recursive:true})
const path=s=>s.slice('creatures/'.length)
const mont=new Uint32Array(960*1440).fill(0xe8e4c6ff)
const select=process.argv.slice(2).map(Number)
for(const it of items) {
 const {w,h,id,size}=it, xs=size==='XS'
 if(select.length&&!select.includes(id))continue
 const gw=w*22, gh=h*3
 const grid=new Uint32Array(gw*gh)
 for(let y=0;y<gh;y++)for(let x=0;x<gw;x++){
  const r=Math.floor(y/h),u=x%w,v=y%h,k=Math.floor(x/w)
  const unsafe=xs&&(u<4||u>=28||v<6||v>=30)
  const marker=[0,2,6,10,14,17,19,21].includes(k)
  grid[y*gw+x]=u===0||v===0?0x183445ff:v===h-2?0xff5b54ff:u===w/2&&v>=h-4?0xffe284ff:
    u%32===0||v%32===0?0xf5ffe798:unsafe?0x1d33446a:marker&&v<3?0xffcf60fb:
    [0x5895dc54,0x45b98e54,0xfb9d4c54][r]
 }

 const sheet=new Uint32Array(gw*gh)
 for(let j=0;j<66;j++){
  const row=Math.floor(j/22), col=j%22
  const {buf,stride,x0,y0,x1,y1}=render(it,row,col,draw)
  const targetW=xs?24:w,targetH=xs?24:h-1,base=xs?h-3:h-2
  const dx=Math.min(Math.max(-w/2,(w-targetW)/2-x0),w-1-(w-targetW)/2-x1)
  const dy=Math.min(Math.max(-h/2,base-targetH+1-y0),base-y1)
  const shrinkX=Math.max(1,(x1-x0+1)/targetW),shrinkY=Math.max(1,(y1-y0+1)/targetH)
  const xStart=shrinkX>1?(w-targetW)/2:x0+dx,yStart=shrinkY>1?base+1-targetH:y0+dy
  let count=0
  for(let y=yStart;y<=base&&y0+Math.round((y-yStart)*shrinkY)<=y1;y++)
  for(let x=xStart;x<w&&x0+Math.round((x-xStart)*shrinkX)<=x1;x++) {
    const px=buf[(y0+Math.round((y-yStart)*shrinkY))*stride+x0+Math.round((x-xStart)*shrinkX)]
    if(!px)continue
    count++
    sheet[(y+row*h)*gw+x+col*w]=px
  }
  if(count<10) throw Error('Cuadro vacío '+id+' '+j)
 }
 // Silueta de apoyo en el primer cuadro de cada ciclo. Mantener libres las guías.
 for(const start of [0,2,6,10,14,17,19,21]){
  for(let j=1;j<h-2;j++)for(let x=1;x<w;x++){
    if(x%32===0||j%32===0)continue
    const px=sheet[j*gw+x+start*w]
    if(px)grid[j*gw+x+start*w]=(px&0xffffff00)|0x4a
  }
 }
 save(path(it.template),gw,gh,grid)
 save(path(it.sheet),gw,gh,sheet)
 let sc=Math.min(1.85,93/w,90/h)
 for(let y=0;y<Math.floor(h*sc);y++)for(let x=0;x<Math.floor(w*sc);x++){
  const out=(Math.floor((id-1)/10)*96+93-Math.floor(h*sc)+y)*960+(id-1)%10*96+Math.round((96-w*sc)/2)+x
  let px=sheet[Math.floor(y/sc)*gw+Math.floor(x/sc)]
  if(px)mont[out]=px
 }
}
if(!select.length){
 fs.writeFileSync('creatures.js','window.CREATURES='+JSON.stringify(items,null,1)+';\n')
 save('catalogo.png',960,1440,mont)
}
console.log('Generadas '+(select.length||items.length)+' especies.')
