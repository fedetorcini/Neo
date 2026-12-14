// Pinceles de píxel. Cada rampa va desde la sombra al reflejo.
const zlib = require('node:zlib'), fs=require('node:fs')
const colors={
 K:'132434', W:'fff9db', I:'0c192b',
 a:'9c413c de7139 f7aa3c ffdb64 fff1a0', // ámbar
 r:'74294b b93749 ed553b ff9250 ffd572',
 p:'883965 c04d70 f97a87 ffaf93 ffe7b7',
 t:'164962 106471 14958c 48cfb0 a1f9cf',
 b:'233369 225384 298eb1 62cfd9 b9f4ee',
 n:'18233a 22354d 345574 53789a 8cc0c0',
 v:'3a295d 53417c 8461b9 bb8fde f6c6fe',
 i:'305778 6185a6 91cdda caf7ee fff9dc',
 g:'174b49 207653 3eaa62 8bce61 d8ef85',
 l:'375439 63833a 97ba43 cddb60 fff291',
 e:'563344 8a4843 b96547 e89761 ffc981',
 c:'865055 bf8156 ebbb80 ffde9e fff5c0',
 s:'273648 465366 74838a 9bb2aa e1e5c6',
 m:'87597a b493a0 e3c8b4 fff0d3 fffff2',
 d:'0e1929 15273f 272b50 49406e 8576a6'
}
const ramp={}
for (const [k,v] of Object.entries(colors)) ramp[k]=v.split(' ').map(h=>parseInt(h+'ff',16))
const ink=ramp.K[0]
function tone(c,v=2){return typeof c==='number'?c:ramp[c[0]][Math.min(ramp[c[0]].length-1,Number(c[1]??v))]}
function save(name,w,h,buf){
 function u(n){const b=Buffer.alloc(4); b.writeUInt32BE(n>>>0);return b}
 function block(t,b){let data=Buffer.concat([Buffer.from(t),b]);return Buffer.concat([u(b.length),data,u(zlib.crc32(data))])}
 const px=Buffer.alloc((w*4+1)*h)
 for(let y=0;y<h;y++)for(let x=0;x<w;x++)px.writeUInt32BE(buf[y*w+x]>>>0,y*(w*4+1)+4*x+1)
 fs.writeFileSync(name,Buffer.concat([Buffer.from('89504e470d0a1a0a','hex'),block('IHDR',Buffer.concat([u(w),u(h),Buffer.from([8,6,0,0,0])])),block('IDAT',zlib.deflateSync(px,{level:7})),block('IEND',Buffer.alloc(0))]))
}
// Unidades locales de diseño x = −15…15, y = 0…30. La tinta se deposita sobre los píxeles finales.
function render(item,row,col,draw) {
 const {id,w,h,size}=item, xs=size==='XS'
 const stride=w*2, buf=new Uint32Array(stride*h*2)
 const side=row===2, back=row===1, f=col
 const run=f>=10&&f<14, walk=f>=2&&f<6, moving=run||walk
 const sleep=f===17||f===18, hit=f===19||f===20, blink=f===21||sleep||f===19
 const leap=[0,0,0,0,0,0,0,3,2.2,0,0,2.7,.2,2.1,0,.5,1.5,0,0,2,.4,0][f]
 const sw=[0,1,1,.1,-1,-.2,-1,1.5,1,-.7,1.2,.5,-1.2,-.6,.5,1.1,1.5,-1,-.6,-1,1,.3][f]
 const step=moving?[1,0,-1,0][(f-2)%4]*(run?1.6:1):0
 const act=[0,0,0,0,0,0,-.5,1,.8,-.2,0,0,0,0,.2,.5,.7,0,0,-.6,-.2,0][f]
 const hover=[37,38,41,45,47,145,146,147,148,150].includes(id)
 // Los cuerpos rígidos descansan inclinándose. Los blandos respiran sobre el apoyo.
 const rigid=[16,28,29,30,36,49,50,52,68,83,84,85,86,95,96,105,108,109,112,122,126,127,130,136,140].includes(id)
 const stretch=sleep ? (rigid?1:f===17?.91:.94) :
   [1,.96,1,1.03,.98,1.01,.86,1.03,.98,.91,.93,1,.91,.98,.97,1,.99,1,1,.9,.95,.98][f]
 const sx=(xs?20.7:w-4)/30*(1+(1-stretch)*.23), sy=(xs?20.7:h-4)/30*stretch
 let tx=(w-1)/2+w/2+sx*(hit?(f===19?1.5:.6):step*.5), ty=h*1.5-(xs?3:2)-sy*(leap+(hover&&!sleep?1.1+sw:0)+(walk&&!step?.85:0))
 const lean=sleep&&rigid ? (f===17?-.095:-.063) :
   (run&&side?-.066:0)+[0,0,.022,0,-.022,0,.05,-.056,-.03,.025,-.04,-.02,.04,0,-.026,-.05,-.08,0,0,.09,.04,0][f]
 let x0=Infinity,x1=-Infinity,y0=Infinity,y1=-Infinity
 // Aplicar el contorno antes del color para mantener una línea limpia entre volúmenes.
 const mx=(x,y)=>tx+(x+lean*(30-y))*sx, my=y=>ty+(y-30)*sy
 const round=Math.round
 function shape(x,y,X,Y,c,test,edge=true){
   const a=Math.ceil(x),b=Math.floor(X),m=Math.ceil(y),n=Math.floor(Y)
   if(b<a||n<m)return
   const pal=[0,1,2,3,4].map(v=>tone(c,v))
   const line=edge===true?ink:edge?tone(edge):0
   const tw=Math.max(1,X-x),th=Math.max(1,Y-y)
   let i0=1e6,i1=-1
   for(let j=m;j<=n;j++){
    for(let i=a;i<=b;i++){
     if(!test(i,j)) continue
     i0=Math.min(i0,i);i1=Math.max(i1,i)
     const k=j*stride+i
     if(line){
       if(!test(i-1,j))buf[k-1]=line
       if(!test(i+1,j))buf[k+1]=line
       if(!test(i,j-1))buf[k-stride]=line
       if(!test(i,j+1))buf[k+stride]=line
     }
     const u=(i-x)/tw,v=(j-y)/th
     const bright=((u-.25)**2+(v-.17)**2)
     buf[k]=pal[bright<.022?4:bright<.105?3:v+.31*u>1.07?0:v+.4*u>.91?1:2]
    }
   }
   if(i1>=i0){x0=Math.min(x0,i0);x1=Math.max(x1,i1);y0=Math.min(y0,m);y1=Math.max(y1,n)}
 }
 function oval(x,y,r,q,c,edge=true){
   const a=mx(x,y),b=my(y),rx=Math.max(r*sx,.6),ry=Math.max(q*sy,.6)
   shape(a-rx,b-ry,a+rx,b+ry,c,(i,j)=>((i-a)/rx)**2+((j-b)/ry)**2<=1,edge)
 }
 function poly(c,points,edge=true){
  const xx=[], yy=[]
  for(let k=0;k<points.length;k+=2){xx.push(mx(points[k],points[k+1]));yy.push(my(points[k+1]))}
  shape(Math.min(...xx),Math.min(...yy),Math.max(...xx),Math.max(...yy),c,(x,y)=>{
   let v=false
   for(let r=0,t=xx.length-1;r<xx.length;t=r++)if((yy[r]>y)!=(yy[t]>y)&&x<(xx[t]-xx[r])*(y-yy[r])/(yy[t]-yy[r])+xx[r])v=!v
   return v
  },edge)
 }
 function line(c,size,...p){
  const rad=Math.max(.63,size*Math.min(sx,sy)*.5)
  for(let k=0;k+2<p.length;k+=2){
   const x=mx(p[k],p[k+1]),y=my(p[k+1]),X=mx(p[k+2],p[k+3]),Y=my(p[k+3]),dx=X-x,dy=Y-y
   const norm=dx*dx+dy*dy||1
   shape(Math.min(x,X)-rad,Math.min(y,Y)-rad,Math.max(x,X)+rad,Math.max(y,Y)+rad,c,(i,j)=>{
    const t=Math.min(1,Math.max(0,((i-x)*dx+(j-y)*dy)/norm))
    return (i-x-t*dx)**2+(j-y-t*dy)**2<=rad*rad
   },false)
  }
 }
 const dot=(x,y,r,c)=>oval(x,y,r,r,c,false)
 draw({id,side,back,run,walk,sleep,hit,blink,act,step,sw,leap,f,moving,hover,oval,poly,line,dot})
 if(x0===Infinity)throw Error('Sin imagen '+id)
 return {buf,stride,x0:x0-1,x1:x1+1,y0:y0-1,y1:y1+1}
}
module.exports={render,save,tone}
