// Pixel art original a 32 px por casilla. Atlas y fondos sin dependencias de motor.
const fs=require('node:fs'),{save}=require('../creatures/ink.cjs');
process.chdir(__dirname);
fs.mkdirSync('maps',{recursive:true});
let seed,width,height,buf;
const rnd=n=>(seed=seed*16807%2147483647)%n;
function begin(w,h,id){width=w;height=h;seed=id;buf=new Uint32Array(w*h)}
const C=c=>typeof c==='number'?c:parseInt(c+'ff',16)>>>0;
function mix(a,b,n){let c=255;a=C(a);b=C(b);for(const s of [8,16,24])c|=Math.round((a>>>s&255)*(1-n)+(b>>>s&255)*n)<<s;return c>>>0}
function dot(x,y,c){x=Math.round(x);y=Math.round(y);if(x>=0&&x<width&&y>=0&&y<height)buf[y*width+x]=C(c)}
function oval(x,y,a,b,c){
 for(let h=-b;h<=b;h++){const u=Math.round(a*Math.sqrt(1-h*h/(b*b)));for(let k=-u;k<=u;k++)dot(x+k,y+h,c)}
}
function box(x,y,w,h,c){for(let i=0;i<w;i++)for(let j=0;j<h;j++)dot(x+i,y+j,c)}
function ray(x,y,u,v,c){const n=Math.max(Math.abs(u-x),Math.abs(v-y),1);for(let i=0;i<=n;i++)dot(x+(u-x)*i/n,y+(v-y)*i/n,c)}
function ramps(s){return s.split(' ').map(C)}
const [ink,dark,steel,light,gold,cream,mint]=ramps('112939 243948 455165 b9c8c9 fbb95a fff2b9 8dfad7');
const stone=ramps('364559 757789 bba88c ffdda2');
const timber=ramps('4b3432 925440 bf7645 f5bd74');
const blue=ramps('0b475b 14667a 18878d 61bcb3 98e4d1');
const palettes=[
 '234a44 487d55 83ab62 adca77 0e3032 10473d 196149 368352 68aa59 b0d761',
 '293d54 536f7a 829795 b6b89a 102a3a 294452 476276 688398 a1b5ad ffe7a7',
 '244650 346976 619a99 97b19a 142c40 295364 318183 60a489 9cd589 eace8f',
 '54323a 96604e c38956 dfa65d 322439 673c44 a25843 cf7944 e9a34f f9d367',
 '192544 2a3e66 49577b 9a7680 10172f 242447 383562 574778 8e6685 f9ad6c',
 '425b83 749abe b8d9df e8f7e9 172a4c 35547d 567ea2 8eaec6 c9dfda fdfcea',
 '27473c 578154 8faf61 cecb74 142b38 244b46 496445 a2635e df8477 ffb479',
 '173453 315979 528096 8fa9b2 142443 263356 344d75 536b94 7ca2ab e8b68e',
 '243d45 42786e 7fae80 c0cf8b 102c38 184c53 196a66 259178 73c689 fde288'
].map(ramps);
function rock(x,y,a,p){
 oval(x,y,a,a-2,ink);oval(x,y-2,a-1,a-2,p[0]);
 oval(x-1,y-4,a-2,a-3,p[1]);oval(x-2,y-6,a-3,a-4,p[2]);
 ray(x-a+2,y-7,x-2,y-a,p[3]);ray(x+1,y-3,x+4,y-5,p[0]);
 ray(x+3,y-5,x+1,y-8,p[1]);dot(x+4,y-2,p[2]);
}
function wood(x,y,w,h,p=timber){
 box(x,y,w,h,ink);box(x+1,y+1,w-2,h-3,p[1]);box(x+1,y+1,w-2,1,p[3]);box(x+2,y+2,w-5,1,p[2]);
 box(x+3,y+4,w/2,1,p[0]);box(x+2,y+2,1,1,ink);box(x+w-3,y+2,1,1,ink)
}
function tower(x,y,p,lit){
 oval(x,y+5,14,6,p[0]);wood(x-11,y-4,22,10,p);
 box(x-8,y-29,16,25,p[4]);box(x-7,y-29,4,25,p[6]);box(x-6,y-26,1,21,p[8]);
 box(x-2,y-26,6,18,ink);box(x-1,y-24,4,14,lit?gold:p[7]);box(x-1,y-21,2,10,lit?cream:p[9]);
 box(x-5,y-17,10,1,p[4]);wood(x-10,y-30,20,6,p);wood(x-13,y-36,26,9,p);
 for(let i=0;i<7;i++)box(x-12+i*4,y-35,3,4,p[2]);
}
function crown(x,y,a,p){
 oval(x,y,a,a-2,p[4]);oval(x-1,y-2,a-1,a-3,p[5]);
 for(let i=0;i<30;i++){
  const dx=rnd(a*2)-a,dy=rnd(a*2)-a;if(dx*dx+dy*dy>a*a)continue;
  const j=dy+dx/3>0?5:6;
  oval(x+dx,y+dy,5,4,p[j-1]);oval(x+dx-1,y+dy-2,5,3,p[j]);
 }
 for(let i=0;i<48;i++){
  const dx=rnd(a*2)-a,dy=rnd(a*2)-a;if(dx*dx+dy*dy>a*a)continue;
  const j=dy+dx*.45<-4?8:dy+dx*.4<1?7:6;
  oval(x+dx,y+dy-4,2+rnd(3),2,p[j-1]);box(x+dx-1,y+dy-6,3,2,p[j]);dot(x+dx+2,y+dy-6,p[j+1]);
 }
}
function plant(x,y,p,c){
 const h=3+rnd(4);
 ray(x,y,x-3,y-h,p[5]);ray(x,y,x+4,y-h,p[6]);ray(x,y,x+1,y-h-2,p[8]);
 if(c){box(x-1,y-h-1,4,2,c);box(x,y-h-2,2,4,c);dot(x,y-h-1,cream)}
}
function scene(m){
 const r=m.chapter,p=palettes[r],urban=[1,4].includes(r);
 begin(480,352,107+r+100*Number(m.quest.slice(-1)));
 const tile=(x,y)=>m.terrain[(x>>5)+(y>>5)*15]||'#';
 // Rastro de luz, dosel y suelo en manchas grandes y pequeñas.
 const base=mix(p[1],p[2],.2);
 const road=mix(p[2],p[3],.2),edge=mix(p[0],p[1],.34);
 const time=seed;
 const river=y=>250+Math.sin(y*.022+time)*86+Math.sin(y*.06)*14;
 for(let y=0;y<height;y++)for(let x=0;x<width;x++){
  const t=tile(x,y),wall=t==='#',ice=t==='*',water='~0123!='.includes(t);
  let c;
  if(water){
   c=mix(blue[0],blue[2],.34+.2*Math.sin(y*.06+x*.19));
   if((x%32)<3)c=blue[0];if((x%32)>28)c=blue[3];
  }else if(ice){
   c=mix('5b96b9','b5e8ef',.35+.17*Math.sin((x+y)*.13));
   if((x+y*2)%109<3)c='c3ecf7';
  }else if(urban){
   c=mix(base,edge,.12*((x>>4)+(y>>3))%0.26);
   if((y%8===0||(x+(y>>3)%2*9)%19===0))c=mix(base,edge,.63);
  }else{
   const trail=Math.abs(y-173-18*Math.sin(x/53)-5*Math.sin(x/13));
   const noise=.14*Math.sin(x*.045+y*.02)+.1*Math.cos(y*.08)+.09*Math.sin(.14*x+Math.cos(y*.19))+.04*Math.sin(.66*y+.32*x);
   const n=Math.round(6*(.5+noise+rnd(12)*.01))/6;
   c=mix(edge,base,n);
   if(trail<27+noise*18)c=mix(base,road,.44+noise);
  }
  if(wall)c=p[4];
  const fade=Math.max(0,Math.min(1,Math.min(x,y,width-x,height-y)/49));
  dot(x,y,mix(c,p[4],(1-fade)*.7));
 }
 for(let k=0;k<3000;k++){
  const x=rnd(width),y=rnd(height),t=tile(x,y);
  if(t==='~'||t==='!'||t==='='||/[0-3]/.test(t)){
   if(rnd(6)===1){box(x,y,3+rnd(5),1,blue[3]);box(x+4,y+1,3,1,blue[2])}
   if(!rnd(34)){oval(x,y,4,2,blue[1]);oval(x,y-1,3,1,blue[3]);dot(x+1,y-1,cream)}
  }else if(t==='*'){
   if(!rnd(4))ray(x,y,x+4,y-2,'c9f0ff');
  }else if(t==='.'){
   const tint=buf[x+y*width];
   box(x,y,2+rnd(3),1,mix(tint,rnd(2)?p[3]:p[0],.22));dot(x-1,y-1,mix(tint,p[3],.22));
   if(!urban&&(!rnd(23)||Math.abs(y-175)>72&&!rnd(10)))plant(x,y,p,!rnd(4)?rnd(2)?cream:'ff9688':null);
  }
 }
 for(let j=0;j<165;j++){
  const x=j%15*32+16,y=Math.floor(j/15)*32+16,t=m.terrain[j];
  if(t==='='){for(let i=-16;i<16;i+=8)wood(x-19,y+i,38,9);continue}
  if(t!=='#')continue;
  const edge=j<15||j>149||j%15===0||j%15===14;
  oval(x,y+8,18,9,p[0]);
  if(urban){
   if(edge)wood(x-17,y-18,34,34,p);
   tower(x,y+6,p,r===4);
  }else if(r===3||r===5){
   rock(x+3,y+3,18,p.slice(5));rock(x-10,y+10,9,p.slice(6));
   if(r===3&&rnd(2))for(let k=-8;k<7;k+=6){
    let h=10+rnd(14);for(let z=0;z<h;z++){let a=Math.min(3,h-z);box(x+k-a,y-z,a*2+1,1,p[5]);box(x+k-a+1,y-z,a,1,gold);dot(x+k-a+1,y-z,cream)}
   }
  }else{
   wood(x-5,y-4,11,17);crown(x-2,y-3,edge?20:14,p);
   if(rnd(3)===1)plant(x+11,y+12,p,p[9]);
  }
 }
 for(let k=0;k<70;k++){
  let x=rnd(width),y=rnd(height);
  if(tile(x,y)==='#'){
   const tint=buf[x+width*y];
   for(let i=5;i>0;i--)oval(x,y,i,i,mix(tint,gold,.08*(6-i)));
   box(x-1,y-1,2,2,cream)
  }
 }
 save('maps/'+(m.quest||'f'+r)+'.png',width,height,buf);
}
for(const region of require('./world.json').regions)for(const m of region.maps)scene(m);
begin(32*10,32,516);
oval(16,19,13,10,ink);oval(16,18,12,9,gold);oval(16,18,10,7,ink);oval(16,18,7,4,'b77e46');oval(16,18,4,2,cream);
rock(48,19,12,stone);ray(46,9,50,14,cream);ray(50,14,46,18,gold);ray(46,18,42,13,gold);ray(42,13,46,9,cream);
for(let y=0;y<=24;y+=8)wood(64,y,32,9);
for(const x of [112,144]){
 oval(x,27,9,3,dark);wood(x-6,23,13,5);box(x-2,14,5,10,ink);
 oval(x,14,9,9,ink);oval(x,14,7,8,x===144?gold:steel);oval(x,13,4,6,x===144?cream:dark);
 wood(x-7,4,15,4);wood(x-7,20,15,4);box(x-1,1,3,4,gold)
}
wood(166,18,21,9);plant(176,18,palettes[6],'ff9e8c');plant(172,15,palettes[6],cream);plant(179,12,palettes[6],gold);
oval(208,22,11,5,ink);
for(let y=0;y<21;y++){const a=Math.min(7,y,20-y);box(208-a,y+2,a*2+1,1,ink);if(a>1){box(209-a,y+2,a*2-1,1,'317fa5');box(209-a,y+2,a,1,mint);dot(209-a,y+2,'ffffff')}}
wood(227,8,26,20);box(230,5,20,19,gold);box(231,6,18,17,cream);for(let y=9;y<21;y+=3)box(234,y,8+rnd(6),1,timber[1]);
wood(260,19,24,10);box(270,8,4,14,ink);oval(272,11,8,8,ink);oval(272,11,6,6,'e47849');oval(272,11,3,3,dark);
oval(304,19,12,10,ink);oval(304,18,11,9,'b85c38');oval(304,18,9,7,gold);oval(304,17,7,5,cream);
save('objects.png',width,height,buf);
