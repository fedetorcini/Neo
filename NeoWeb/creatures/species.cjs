// Anatomías compartidas y poses. Las formas se construyen de atrás hacia adelante.
module.exports=function({id,side,back,run,walk,sleep,hit,blink,act,step,sw,leap,f,moving,hover,oval:o,poly:P,line:L,dot:D}){
 const s=side?-1:0,B=back,T=side,A=act,U=sw,F=f,down=sleep,shut=blink
 const both=fn=>{fn(-1);fn(1)}
 const p=(c,...a)=>P(c,a), q=(c,...a)=>P(c,a,false)
 const ball=(x,y,r,c)=>o(x,y,r,r,c)
 const stroke=(c,w,...path)=>{L('K',w+1.9,...path);L(c,w,...path)}
 function gem(x,y,r,c='a'){p(c,x-r,y,x,y-r*1.4,x+r,y,x,y+r*1.4);D(x-.2*r,y-.4*r,.23*r,'W')}
 function star(x,y,r,c='a3'){q(c,x-r,y,x-r*.25,y-r*.25,x,y-r*1.5,x+r*.22,y-r*.26,x+r,y,x+r*.2,y+.26*r,x,y+r*1.4,x-r*.2,y+.25*r);D(x,y,.6,'W')}
 function flower(x,y,r,c='p'){for(let i=0;i<5;i++)D(x+r*Math.cos(i*1.256),y+r*Math.sin(i*1.256),r*.78,c);D(x,y,r*.64,'a4')}
 function branch(c,x,y,X,Y,r=1){stroke(c,r,x,y,(x*2+X)/3,Y+1,X,Y)}
 function leaf(x,y,X,Y,c='g',w=2){
   const z=Math.hypot(X-x,Y-y)||1,b=(Y-y)*w/z,d=(x-X)*w/z,h=(x+X)/2,k=(y+Y)/2
   p(c,x,y,h+b,k+d,X,Y,h-b,k-d);q(c[0]+'1',x,y,X,Y,h-b,k-d)
 }
 function fan(x,y,i,c='i',v=0,r=1){
   for(let j=0;j<4;j++){
    const X=x+i*(12-1.4*j)*r,Y=y+(-10+5*j+v)*r
    p(c,x,y-2,X,Y,X-i*.75,Y+4*r,x+i*2,y+5*r)
    q(c[0]+'4',x,y,X,Y,X-i*3*r,Y+2*r)
   }
   leaf(x,y+4*r,x+i*8*r,y+(-5+v)*r,c,2.8*r)
 }
 function flame(x,y,r,c='r'){
  p(c,x-r,y,x-.9*r,y-r*1.3,x-.37*r,y-.85*r,x+.33*r,y-r*2.2,x+.49*r,y-r,x+r,y-r*1.4,x+r*.8,y,x,y+r*.62)
  q(c==='r'?'a3':'i3',x-.64*r,y,x+.23*r,y-1.24*r,x+.18*r,y-.43*r,x+.63*r,y-.72*r,x+.48*r,y+.16*r,x,y+.39*r)
 }
 function eye(x,y,r=1,c='I',i=1,closed=shut){
  if(closed){L('I',1.18*r,x-r*1.25,y,x,y+.6*r,x+1.25*r,y-.1*r);return}
  o(x,y,1.27*r,1.9*r,'I',false)
  if(c!=='I')o(x,y+.36*r,.9*r,1.12*r,c,false)
  D(x-.4*r,y-.94*r,.43*r,'W')
 }
 function face(x,y,g=4,r=1,c='I',kind='happy'){
  if(B)return
  const fierce=kind==='fierce', nap=kind==='nap'
  for(const i of T?[-1]:[-1,1]){
    const u=x+g*i
    if(kind==='happy'&&!down)o(u+i*r,y+r*1.95,1.33*r,.61*r,'p2',false)
    eye(u,y,r,c,i,shut||nap)
    if(fierce)L('I',1.2*r,u-i*r*1.3,y-.94*r,u+i*r*1.7,y-2*r)
  }
  const z=x+(T?-g*2:0),j=y+2.1*r
  if(kind==='beak')p('a',z-2*r,j-r,z+2*r,j-r,z+1.4*r,j+.45*r,z+(T?-3:0)*r,j+1.53*r)
  else if(kind==='nose'||fierce){q('I',z-1.35*r,j-.85*r,z+1.35*r,j-.85*r,z,j+.68*r)}
  else if(!T&&!nap&&kind!=='plain'&&g>2){
    if(A>.4&&!shut)o(x,j+.35,r,1.12*r,'r0','K')
    else L('I',.72*r,x-r,j,x,j+.65*r,x+r,j)
  }
 }
 function paws(g,y,c,r=2,x=0){
  both(i=>{
    const d=i*step, X=x+i*g+(T?d*2.1:0),Y=y-Math.max(0,d)*1.9
    o(X,Y-r*.62,r*1.17,r*.76,c)
    L(c[0]+'3',.8,X-r*.55,Y-.7,X,Y-.9)
  })
 }
 function ears(x,y,g,h,c,inside='p'){
   both(i=>{
    const X=x+g*i,Y=y-h-i*U*.7+(down?3:0)
    p(c,X-i*3,y,X+i,y-1,X+i*2.4,Y)
    if(!B)q(inside,X-i*1.6,y-.7,X+i*.43,y-1,X+i*1.8,Y+2.6)
   })
 }
 function animal(c='e',x=0,y=15,g=7,m='c',kind='nose'){
   paws(4,29,c,2.45)
   o(0,22,6.8,6,c)
   if(!B)o(s*2,23,4.8,4.1,m,false)
   ears(x,y-2,g*.67,g*.97,c)
   o(x,y,g,g*.84,c)
   if(!B)o(x+s*3,y+2.5,g*.61,g*.34,m,false)
   face(x,y,g*.53,g*.16,'I',kind)
 }
 function curl(x,y,r,c){
   let pts=[]
   for(let j=0;j<18;j++){const a=j*.403+1.4,t=r*(1-.047*j);pts.push(x+t*Math.cos(a),y+t*Math.sin(a))}
   stroke(c,1.8,...pts)
 }
 function cloud(x,y,r,c='i'){
   for(let k=0;k<7;k++)ball(x+r*.82*Math.cos(k*.9),y+r*.42*Math.sin(k*.9),r*(k%2?.53:.62),c)
   o(x,y,1.13*r,.7*r,c,false)
 }
 function fins(x,y,c='p'){
  both(i=>{for(let j=0;j<3;j++)leaf(x+i*4,y+1,x+i*(j===1?12:10),y-6+j*6+i*U,c,1.64)})
 }
 function reptile(c='t',k=0){
   const x=-6,y=10
   if(k===2)both(i=>fan(i*1,15,i,'t',0,.93))
   stroke(c,5,0,13,6,17,5,21,-4,23,-4,26,6,27,11,23)
   L('c3',1.5,4,16,5,20,-5,22)
   if(k)fins(-1,y,'a')
   ears(x,y,4,8,c,'a')
   o(x,y+2,6.8,5.25,c);o(x-2,y+4,4.8,2.3,'c',false)
   face(x,y+1,3.6,1,'a','fierce')
 }
 function crown(x,y,r=1,c='a'){
  p(c,x-r*4,y,x-r*5,y-r*5,x-r*2,y-r*2.5,x,y-r*6,x+2*r,y-r*2.5,x+5*r,y-r*5,x+4*r,y)
  D(x,y-1.6*r,r,'r2')
 }
 function bird(c='b',k=false){
   const x=s*4,y=14+U*.55
   paws(3,29,'a',1.6)
   both(i=>{if(k)fan(i*2,16,i,c,3*U-5*A,.96);else o(i*8,20-2*U,3,4.9,c)})
   o(0,20,k?6:8,7.7,c)
   if(!B)o(s*3,21,k?4:5,5.5,'i',false)
   if(k)crown(x,y-4,.95)
   else {leaf(x,y-3,x-4+U,2,c); leaf(x,y-3,x+4+U,4,c)}
   o(x,y,6.5,5.8,c)
   if(!B)o(x+s*2,y+2,5.6,3.7,'i',false)
   face(x,y,3,1.08,'I','beak')
   if(B||T)leaf(3,20,9,26+U,c,2.7)
 }
 // Las firmas de acción cambian según el elemento.
 if(A>.5||hit){
   const color=hit?'p3':[1,2,3,149].includes(id)?'l3':[31,32,45,145,148].includes(id)?'b3':'a3'
   for(let i=0;i<3;i++)star((i===1?-1:1)*(11+i*.75),7+i*5-2*A,1.7-A*.28,color)
 }
 switch(id){
 case 1:case 2:case 3:{
   const big=id===3,c=big?'e':'g',x=s*(big?5:2),y=big?20:id===2?14:19
   paws(big?6:4,29,big?'e1':'g1',big?3:2.45)
   if(id>1){
     both(i=>o(i*8,21-i*step*1.2-A*6,big?3.65:2.3,big?5.5:3.8,c))
     o(0,22,big?9:7,6.5,c)
     if(!B)o(s*2,23,5.5,3.7,big?'c':'l',false)
   }
   if(big){
     p('e',-7,20,-4,11,-9,8,-4,7,0,11,6,6,8,8,4,13,7,20)
     const u=U*.57
     for(let j=0;j<7;j++){const a=j*2.399;const X=Math.sin(a)*8.7+u,Y=8+Math.cos(a)*3.4
       o(X,Y,5.1,3.8,j%2?'g':'t');flower(X+1,Y+.3,.63,j%3?'a':'p')}
     o(u,5,6.8,4.5,'g');flower(u-3,4,.76,'m');flower(u+2,6,.63,'a')
   }else if(id===2){
     both(i=>{branch('e',x+i*2,11,x+i*7+U,3,1.45);leaf(x+4*i,7,x+i*12,4,'g',2.48);leaf(x+4*i,7,x+2*i,1,'l')})
     crown(x,11,.8,'g')
   }else{
     both(i=>leaf(x,13,x+i*11+U,2+i*U-A*2,i<0?'g':'l',3.76))
     L('g1',1.65,x,15,x,8)
     both(i=>o(8*i,21-i*step-A*5,2.25,3,c))
   }
   o(x,y,id===1?8.9:7,id===1?7.44:5.63,c)
   if(!B){
     o(x+s*2,y+2.75,4.74,2.38,big?'c':'l',false)
     q(big?'c3':'l4',x-1.7,y-4,x,y-1.8,x+1.7,y-4)
   }else leaf(x-3,y+1,x+3,y-3,big?'g':'l')
   face(x,y-.4,big?3.7:4,1.23,big?'a':'I',big?'nose':'happy')
   break
 }
 case 4:case 5:case 6:{
   const b=id>4,x=s*3,c=b?'s':'e',m=b?'e':'s'
   paws(4.7,29,c,3.1)
   p(c,-8,11,-6,21,-2,26,4,26,8,19,8,11)
   if(!B){q('K',-6,14,0,20,6,14,1,22,-1,22);gem(0,18,1.8,'a')}
   both(i=>{
    const Y=12+i*step*1.4-A*2
    o(i*8,Y,b?5.24:3.75,b?5:3.74,c)
    if(id===6){p('s',i*4,Y,i*8,Y-8,i*12,Y-6,i*14,Y+1,i*11,Y+4);cloud(i*8,Y-3.5,3.3,'g');leaf(i*9,Y-5,i*11,Y-10,'l');flower(i*6,Y-3,1,'a')}
   })
   p(c,x-6,6,x-3,2,x+3,2,x+6,6,x+5,12,x+2,15,x-3,15,x-5.8,12)
   if(!B){p('n',x-5,7,x+5,7,x+4,11,x,12,x-4,11)
     for(const i of T?[-1]:[-1,1]){
       if(shut)L('a3',.91,x+i*1.55,10,x+i*3.9,10)
       else q('a4',x+i,10,x+i*4.2,8.25,x+i*3.7,10.6,x+i*1.8,10.95)
     }
   }
   gem(x,5,1.53,'a')
   both(i=>{
    const y=20+i*step*2-A*(i>0?3:8),u=i*9.1+s*A*1.1
    p(m,u-4,y-2,u-2,y-4,u+3,y-4,u+4.5,y,u+3.1,y+4,u-2.4,y+4,u-4.4,y+1)
    for(let k=0;k<3;k++)L(m+'1',.7,u-2+k*2,y-2,u-2+k*2,y+1)
    if(id===6)gem(u,y+1,1.68,'l')
   });break
 }
 case 31:case 32:{
   const b=id===32,x=s*3
   if(b){
    stroke('t',3.4,1,25,9,24,12,20+U)
    fins(x,12+U)
    paws(5,29,'t',2.6)
    o(0,22,8,6.3,'t')
    if(!B)o(s,22,5.13,4,'i',false)
   }else p('b',-8,18,1+U,2,4+U,10,8,16,8,21,-7,23)
   both(i=>o(8*i,b?22+i*step-A*4:21+i*step-A*5,2.7,3.4,b?'t':'b'))
   const y=b?12:20
   o(x,y,8.32,b?6:7.65,b?'t':'b')
   if(!B)o(x+s*1.48,y+2,5,3,'i',false)
   for(let j=-1;j<=1;j++)D(x+j*2,y-3.2-Math.abs(j),.65,'i3')
   face(x,y-.25,3.82,1.28)
   if(B)leaf(-3,y+1,4,y+4,'i')
   break
 }
 case 33:case 34:case 39:case 40:{
   const bunny=id>=39,adult=id%2===0
   const c=bunny?'t':'r',x=s*3.8-1,y=bunny?15:14,g=adult?6.4:7.4
   if(!B&&!bunny){stroke('r',3,1,25,8,24,10,20);flame(10,19+U,4+A);if(adult)flame(9.41,12+U,3.91)}
   paws(3.86,29,bunny?'n':'e',2.5)
   o(0,22,6.1,6.3,c)
   if(!B)o(s*2,23,4.14,4,bunny?'i':'c',false)
   both(i=>{
    const X=i*5.5,Y=22+i*step*1.65-4*A
    o(X,Y,1.98,3.25,c)
    if(adult&&!bunny){flame(x+i*6.3,16+i*U,4.37);leaf(x+2*i,19,x+8*i,22,'a',2.08)}
   })
   if(id===34){both(i=>leaf(x,23.5,x+i*5.7,16.2,'a',2.63));gem(x,19.74,2.56,'r')}
   if(bunny)both(i=>{
     const X=x+4*i,Y=y-2,R=X+i*5+U
     if(adult){
       p('n',X-i*2,Y,R-i*3,6,R-i*5,6,R+i*3,1,R,5,R+i*2,5,X+i*2,Y)
       q('a',X,Y,R,5,R-i*2,6,R+i*1,5)
     }else{
       o(R,6+U*i,3.89,5.2,'n')
       o(R,6+U*i,2.57,3.76,B?'t':'a',false)
       o(X,10,2.62,2.8,'t',false)
     }
   })
   else ears(x,y-2,g*.74,10,c,'a')
   o(x,y,g,g*.78,c)
   if(!B){
    q(bunny?'i':'c',x-g+1,y+1,x-1,y+2,x,y+1,x+1,y+2,x+g-1,y+1,x+3,y+4,x,y+5,x-3,y+4)
    both(i=>D(x+i*5.18,y+1.5,1.37,bunny?'a3':'p3'))
    if(bunny)q('a3',x-1,y-5,x+2,y-5,x,y-2.8,x+1,y-3,x-2,y-.9,x-1,y-3)
    else q('c4',x-1.6,y-4,x,y-2,x+1.6,y-4)
   }
   face(x,y-.7,3.2,1.15,adult?'a':'I',adult?'fierce':'nose')
   if(B||T){
    if(!bunny)flame(7,22+U,4.65)
    else {ball(5,24+U,3,'a');leaf(4,23,10,17+U,'a',2.3)}
   }
   break
 }
 case 37:case 38:bird(id===37?'b':'n',id===38);break
 case 41:{
  const y=15+U*.4,x=s*4
  both(i=>{o(8.3*i,11+U*3,5.04,5.8-U*1.3,'i');o(8*i,18+U,4,2.8,'t')})
  p('n',-2,23,0,29,2,23);o(0,19,6.6,7.2,'a')
  for(let i=0;i<2;i++)L('n',2.2,-5+i,19+i*4,0,20+i*4,5-i,19+i*4)
  both(i=>{L('K',1.3,x+i*2,11,x+i*4,6+U);D(x+i*4,6+U,1.24,'K')})
  o(x,y-2,6.9,5.8,'a')
  face(x,y-2.1,3.62,1.36)
  break
 }
 case 43:{
  const x=s*5,y=13
  paws(4,29,'a',2);leaf(4,23,13,14+U,'l',3)
  o(0,21,8.3,6.33,'t')
  if(!B)o(s*3,22,5.4,4.4,'c',false)
  stroke('g',4,x,y,-.5,19)
  both(i=>{leaf(i*5,24,11*i,16+i*U-A*4,'g',2.85); leaf(x,y-2,x+6*i+U,y-9,'l')})
  o(x,y,6.34,5.57,'g')
  if(!B){o(x+s*2,y+1,5.48,3.75,'c',false);o(x+s*4,y+2.6,3.8,1.65,'a')}
  face(x,y,3.37,1,'I','plain');break
 }
 case 45:{
   if(!B&&!T){
    const y=16+U-2*A
    const wave=U*2+step
    leaf(4,9,9+wave,3,'p',2.1)
    stroke('t',4.5,4,9,-4+wave,11,6,16+U,5,23,-4,24,0,y)
    both(i=>leaf(i*2,y,i*8,y-6+i*wave,'p',1.85))
    o(0,y,4.25,6.6,'t')
    face(0,y,2.15,1.14,'a')
    break
   }
   const x=T?-9:B?4:-6,y=13+U,c='t'
   const body=[-7,19,-3,24+U,2,22,7,14-U*2,11,15,13,22+U]
   leaf(12,20,14,25+U,'p')
   stroke(c,4.5,...body)
   L('i3',1,-6,20,-3,25+U,3,22,7,14-U*2,11,15)
   for(let j=0;j<3;j++)leaf(x+2,y,x+5+j*.8,y-9+j*5,'p',1.6)
   if(B)stroke(c,4,2,22,x,y)
   o(x,y+3,4.84,6,c);face(x,y+3,2.22,1.1,'a','happy')

   break
 }
 case 47:{
  const x=s*3,y=12+U
  for(const i of T?[1]:[-1,1]){const X=i*14,Y=5+U*4-A*5
   p('d',i*2,13,X,Y,X-i,Y+6,X,20,i*10,17,i*8,21,i*4,18)
   q('v',i*4,14,X-i*2,Y+3,X-i*2,17,i*9,15,i*8,18)}
  const X=U*2+(T?5:0)
  L('K',1.48,0,17,X,24)
  ball(X,24,2.9,'a');star(X,24,1.95)
  ears(x,y,4,9,'v')
  o(x,y+1,6.48,6.12,'v')
  if(!B)o(x,y+2,5.27,3.36,'d',false)
  face(x,y+1.4,2.9,1.32,'a','plain');break
 }
 case 145:{
  // Ballenube. La aleta caudal rompe por encima del banco de nubes.
  const X=T?-5:B?2:-2,y=14+U*.5
  const tx=T?10:B?-5:7,ty=5-U*1.56
  function fluke(){
   stroke('b',3.97,X+2,17,tx,16,tx+1,ty+3)
   both(i=>leaf(tx+1,ty+4,tx+i*5.3,ty-.5-i*U,'b',2.17))
   L('i3',.5,tx+2,ty+2,tx+1,15)
  }
  if(!B)fluke()
  for(let j=0;j<4;j++)cloud(X-5+j*3,y-5+Math.sin(j+U),2.43,'i')
  o(X,y+2,9.83,7.84,'b')
  o(X,y+5,9.13,4.23,'i','b1')
  for(let k=-3;k<=3;k++)L('b2',.31,X+k*1.49,y+6,X+k*1.77,y+8.32-Math.abs(k)*.29)
  for(let i=0;i<9;i++){
   const x=X-7+i*1.51
   D(x,y-2-Math.sin(i*.62+U*.5),i%2?.32:.51,'i3')
   if(i%2)star(x,y-2-Math.sin(i*.62+U*.5),.6)
  }
  for(const i of T?[1]:[-1,1]){
   leaf(X+i*6.6,y+2,X+i*11.8,y+6+U*2.57-A*6,'b',2.49)
   cloud(X+i*7.43,y-2,1.52,'i')
  }
  if(!B){
   const cx=X+s*1.4
   for(const i of T?[-1]:[-1,1])eye(cx+i*5.41,y+1,.86,'a',i)
   L('n0',.35,cx-4.5,y+3.1,cx,y+3.84,cx+4.4,y+3.1)
   gem(cx,y+1,.82)
  }else fluke()
  for(let j=0;j<5;j++)gem(-10+j*5,25+(j+F*2)%4,.43,'b')
  break
 }
 case 146:case 147:{
  // Ardentía y Tronarión. Cada remera se articula desde el hombro.
  const fire=id===146,c=fire?'r':'n',m=fire?'a':'b',x=s*4.2,v=U*2.55-A*2
  function wings(){
    for(const i of T?[1]:[-1,1]){
      for(let k=6;k>=0;k--){
       const X=i*(14-k*.82),Y=3+v+k*3.11,base=9+.89*k
       if(fire){
         p(k%2?'r':'a',i*2,base,X-i*3,Y+2,X,Y-1,X-i*.39,Y+2.25,X+i*.44,Y+1,X-i*.5,Y+5,i*3,base+4)
         q(k%2?'a3':'r2',i*3,base+.8,X-i*.6,Y+1,X-i*1.8,Y+3.75)
       }else{
         p('n',i,base,X-i*2,Y+1,X,Y-1,X-i*.4,Y+3,X-i*2.7,Y+4.55,i*3,base+3)
         q('a3',i*4,base,X-i*2,Y+2,X-i*2.9,Y+2.9,X-i*.7,Y+2,X-i*4.2,Y+4.2)
       }
      }
      for(let j=0;j<4;j++){
       const h=i*(4.1+j*2.14),k=11-j*1.08+v*j/4
       if(!fire)cloud(h,k,2.18,j%2?'b':'n')
       else leaf(h-i*1.2,k+2,h+i*3,k-2.4,'r',1.67)
       star(h,k,1,'a4')
      }
    }
  }
  if(!B)wings()
  for(let i=-2;i<=2;i++)leaf(i*.5,17,i*3+U,29-Math.abs(i)*2,i%2?m:c,1.44)
  both(i=>{o(i*2.6,21+i*step,1.11,1.95,'a');for(let k=0;k<3;k++)leaf(i*2.6,21+i*step,i*2.6+k-1,23+i*step,'a',.29)})
  o(0,15.9,4.62,6.17,c)
  for(let k=0;k<3;k++)both(i=>leaf(i*3.8,13.1+k*1.43,0,16+k*1.62,k===1?'a':'i',1.06))
  if(B)wings()
  if(fire){for(let j=-1;j<=1;j++)flame(x+j*2,6+Math.abs(j),2.1+U*.2)}
  else {both(i=>leaf(x+i*1.5,7,x+i*5,1.4,'a',1.2));cloud(x,6,2.58,'n')}
  o(x,9.6,3.89,3.59,c)
  if(!B){
   for(const i of T?[-1]:[-1,1]){
    leaf(x+i*.36,9.3,x+i*5.33,7.19,fire?'c':'i',1.1)
    eye(x+i*1.87,9.99,.57,'a')
   }
   p('a',x+s*2-1.2,11.03,x+s*2,10.13,x+s*2+1.2,11.03,x+s*3,13.53)
   gem(x,7.73,.7,fire?'t':'a')
  }
  break
 }
 case 148:{
  // Sauceano. Espiral de escamas y barbas de hojas.
  const x=T?-7.3:B?5:U*.54,y=10.8+U*.53,c='t'
  const nodes=T||B ? [x,y+2,-2,15,5,14-U,9,17,9,20,-3,23,-6,25,3,27,10,26,12,22+U] :
    [x,y+2,0,18,-7,17-U,-10,20,-7,23,6,22,8,25,-3,27,9,27,12,22+U]
  for(let k=nodes.length-4;k>=0;k-=2){
   const a=nodes[k],b=nodes[k+1],X=nodes[k+2],Y=nodes[k+3]
   stroke(c,5.2-k*.21,a,b,X,Y)
   L('i2',.7,a,b+1.6-k*.06,X,Y+1.6-k*.06)
   for(let j=0;j<3;j++){
    const u=a+(X-a)*j/3,v=b+(Y-b)*j/3
    leaf(u,v-.69,u+.14,v-2.9+k*.1,'g',.73)
    D(u,v+.38,.27,'a3')
   }
  }
  for(let j=0;j<3;j++)leaf(12,23+U,10+j*2,17+U+j*.9,'g',1)
  for(const i of T?[1,-1]:[-1,1]){
   branch('e',x+i*2,y-1,x+i*6,y-8,1.12)
   branch('e',x+i*4,y-5,x+i*2.8,y-9,.65)
   for(let j=0;j<4;j++){
    const a=x+i*(2.94+j*1.57),b=y-5.69+j*.79
    const h=7.17+j*1.74
    L('g1',.39,x+i*2,y-4,a,b,a+i*.93,b+h*.42,a+i*.33+U*.55,b+h)
    for(let k=0;k<6;k++){
     const u=a+i*.71+Math.sin(k*.8+U)*.55,v=b+k*h/6
     leaf(u,v,u+i*(k%2?-1:1)*.86,v+2.7,k%2?'g':'l',.53)
    }
    gem(a+i*.33+U*.55,b+h+.55,.47,'a')
   }
  }
  o(x,y,4.5,4.1,c)
  if(B){leaf(x-3.4,y-1,x,y+4,'g');leaf(x+3.4,y-1,x,y+4,'l')}
  else{
   const h=x+s*2.5
   o(h,y+2.6,3.72,1.96,'i','t1')
   for(const i of T?[-1]:[-1,1]){
    leaf(x+i*.82,y-1,x+i*5,y-3.14,'a',1)
    eye(x+i*2.28,y-.35,.87,'a')
    D(h+i*1.27,y+2.4,.35,'K')
    L('c3',.38,h+i*2,y+2.86,h+i*5,y+2.14,h+i*7,y+5+U,h+i*6,y+9+U,h+i*5.26,y+8.21)
   }
   gem(x,y-2,1.17,'a')
   L('t0',.25,h-1.49,y+3.46,h,y+3.61,h+1.5,y+3.46)
  }
  break
 }
 case 150:{
  const x=s*4,y=15+U
  for(let j=0;j<8;j++){
   const a=j*Math.PI/4+U*.11,b=Math.cos(a),d=Math.sin(a)
   leaf(7*b,y+7*d,13*b,y+13*d,j%2?'v':'a',1.68)
   D(9*b,y+9*d,.62,'W')
  }
  ball(0,y,9.3,'a')
  ball(0,y,8.17,'d')
  for(let j=0;j<8;j++)star(Math.sin(2.4*j)*6,y+Math.cos(j*.59)*6,.67,'i3')
  if(!B){
   const X=x*.4
   if(A>.3){o(X,y,5.82,3.4,'i');ball(X,y,3,'v');ball(X,y,1.73,'d');D(X-.78,y-.85,.66,'W')}
   else{L('a3',1.27,X-5.2,y-.5,X-3,y+1.4,X,y+2-shut,X+3,y+1.4,X+5.2,y-.5)
    for(let j=-2;j<=2;j++)L('a3',.74,X+j*2,y+1.5-Math.abs(j)*.66,X+j*2.5,y+3.6-Math.abs(j)*.73)}
   gem(X,y-4,1.34,'p')
  }else{curl(0,y,5,'v');star(0,y,2.21)}
  break
 }
 case 42:{
  const y=15+U*.4-A*1.66,x=s*4
  const wing=i=>{
   const u=i,lift=U*3-4*A
   leaf(u*3,13,u*14,4+lift,'t',3.18);leaf(u*5,16,u*13,23+lift*.72,'i',3.24)
   gem(u*8,22+lift*.72,2.42,'a')
   o(8.3*u,11+lift,5.04,5.8-U*1.3,'i')
   o(8*u,18+U-3*A,4,2.8,'t')
  }
  if(!T)both(wing)
  const z=T?3:0
  p('n',z-2,23,z+U,29,z+2,23);o(z,19,6.6,7.2,'a')
  for(let i=0;i<2;i++)L('n',2.2,z-5+i,19+i*4,z,20+i*4,z+5-i,19+i*4)
  if(T)wing(1)
  both(i=>{L('K',1.3,x+i*2,y-4,x+i*4+U,y-9+U);D(x+i*4+U,y-9+U,1.24,'K')})
  crown(x,y-6-A,1.35+A*.24)
  o(x,y-2,6.9,5.8,'a')
  if(B){
   both(i=>leaf(i,14,i*6,10+U,'a1',1.53))
   gem(0,17,1.91,'t')
  }else face(x,y-2.1,3.62,1.36)
  break
 }
 case 44:{
  const x=s*5+U*.8-A*1.6,y=7+U*.71+3*A
  paws(4,29,'a',2)
  const tail=()=>leaf(4,23,13,14+U*2,'l',3)
  if(!B)tail()
  o(0,21,8.3,6.33,'t')
  if(!B)o(s*3,22,5.4,4.4,'c',false)
  stroke('g',4,x,y,-.5,19)
  for(const i of T?[1]:[-1,1])leaf(i*5,24,11*i,16+i*U-A*4,'g',2.85)
  both(i=>leaf(x,y-2,x+6*i+U,y-9+i*U,'l'))
  o(x,y,6.34,5.57,'g')
  if(!B){
    o(x+s*2,y+1,5.48,3.75,'c',false)
    o(x+s*4,y+2.6,3.8,1.65+A*.65,'a')
    face(x,y,3.37,1,'I','plain')
  }else{tail();leaf(-2,18,1,24+U,'t',2.3)}
  if(A>.52)both(i=>leaf(i*6,27,i*13,12+2*i,'l',2))
  break
 }
 case 46:{
   if(!T&&!B){
    const y=13+U*.7-A*2
    const wave=U*1.6+step
    both(i=>leaf(0,10,i*4+wave,4+i*U,'p',1.55))
    stroke('b',4.6,0,10,-6+wave,14,7,18,5,24,-3,23,0,y)
    both(i=>{
     leaf(i*2,y-1,i*4,y-10+i*U,'a',1)
     leaf(i*2,y,i*6,y-6+i*U,'p',1.9)
     stroke('a',.84,i*2,y+3,i*7,y+1,i*10,17+i*U,i*9+wave,26-A*4,i*6,23)
    })
    o(0,y,4.2,6.8,'b')
    o(0,y+3,3.4,3,'i',false)
    face(0,y,2.3,1.22,'a','fierce')
    gem(0,y-4,1.26,'a')
    break
   }
   const h=B?-1:1,x=-7*h+(T?-1:0),y=11+U*.85-A*2
   const path=[x,y,-4*h,21+U*1.43,2*h,23-U,6*h,12-2*U,9*h,11-U,11*h,21+2*U]
   stroke('b',5.28,...path)
   L('i3',1.37,x-h,y+1,-5*h,23+U*1.43,2*h,24-U,6*h,13-U*2,9*h,12-U,11*h,21+2*U)
   leaf(10.5*h,20+U*2,14*h,24+U*3,'p',2.75)
   leaf(10.5*h,20+2*U,11.5*h,28+U,'p',1.42)
   for(let j=0;j<7;j++){
    const z=19-7*Math.sin(j*.9-2.8)-U*1.45*Math.sin(j*.66-.5)
    leaf(h*(-4+j*2),z,h*(-3+j*2),z-5-A,'t',.89)
   }
   both(i=>{
    leaf(x+i*2,y-1,x+1+i*3,y-10+i*U,'a',.9)
    leaf(x+1+i*2,y,x+1+i*5,y-7+i*U,'p',1.33)
   })
   o(x,y,4.46,6.17,'b')
   if(!B){
    o(x+s*1.9,y+3,3.56,3.08,'i',false)
    face(x,y-1,2.55,1.17,'a','fierce')
   }
   for(let i of T?[-1]:[-1,1]){
    const v=U*i-1.43*A
    stroke('a',.64,x+i*2,y+3,x+i*5,y+1,x+i*6,18+v,x+i*5.54+U,27+v,x+i*4+U,23+v)
   }
   if(!B)gem(x+s,y-4,1.26,'a')
   else for(let j=0;j<3;j++)leaf(x+j,10+j*3,x+4+j,8+j*3,'t',1.19)
   if(A>.51)L('i3',1.54,-11,27,-4,25,3,28,9,24)
   break
 }
 case 48:{
  const x=s*3,y=12+U-A*2
  const wing=i=>{
   const X=i*(down?8:14-Math.abs(U)*1.46),Y=5+U*4-A*5+(down?7:0)
   p('d',i*2,13,X,Y,X-i,Y+6,X,20+U*2,i*10,17+U,i*8,21+U,i*4,18)
   q('v',i*4,14,X-i*2,Y+3,X-i*2,17+U,i*9,15+U,i*8,18+U)
  }
  if(!T)both(wing)
  const X=(9+U*2)*(B?-1:1),Y=24+U-5*A
  L('K',1.48,0,17,X,Y)
  p('a',X-3,Y-3,X+3,Y-3,X+3,Y+3,X-3,Y+3)
  ball(X,Y,2.9+A*.76,'a');star(X,Y,1.95+A*1.67)
  ears(x,y,4,9,'v')
  o(x,y+1,6.48,6.12,'v')
  if(!B)o(x+s*1.4,y+2,5.27,3.36,'d',false)
  if(T)wing(1)
  if(B)both(i=>leaf(i*2,y+1,i*6,y+5,'v1',1.63))
  else face(x,y+1.4,2.9,1.32,'a','fierce')
  break
 }
 case 7:{
  const c='g', wave=moving?(F%4)*Math.PI/2:U*.68
  const H=B?1:-1,span=T?3.76:3.6
  let hx,hy
  for(let j=0;j<6;j++){
   const x=H*(j*span-10)+(j-2.5)*.42*(down?-2:U),base=B?5-j:j
   const y=18+Math.sin(base*1.55-wave)*(moving?3.8:3)-A*j*.94
   ball(x,y,j===5?5:3.67,j%2?c:'a')
   if(j===5){hx=x;hy=B||T?y:y-3-3*Math.sin(j*1.55)}
  }
  const spread=(T?3:5)+(down?1:0)-2.6*A
  both(i=>leaf(hx,hy-3,hx+i*spread+U,hy-9-i*U+A,c))
  if(B)leaf(hx-2,hy+1,hx+3,hy-2,'l',1.48)
  else face(hx,hy,T?2.45:2.6,T?1.62:1)
  break
 }
 case 8:{
  const x=U*(moving?2.1:1.24)+A*3,y=15+(down?3:0)+.33*U,r=T?4.4:7
  L('s',2,0,0,x,y-5)
  p('l',x*.4,y-10,x-r,y,x-r*.87,y+8,x+U,y+13,x+r*.87,y+8,x+r,y)
  L('g',2.7,x-r*6/7,y+4+U,x+r*5/7,y+8+U)
  if(B){L('g1',1.5,x,y-8,x+U,y+10);leaf(x,y-2,x+4,y-6,'g')}
  else face(x,y+1,T?2:3,T?1.58:1)
  if(A>.4)both(i=>L('g2',1,x+i*8,y-3,x+i*(9+A),y+1,x+i*8,y+5))
  break
 }
 case 9:case 57:case 58:{
  const c=id===9?'r':id===57?'c':'v'
  const wing=(i,front=false)=>{
   const lift=(down?7:0)+U*3.1-A*6,span=T?(front?12:9):14
   const X=(T?span:i*span)*(down?.58:1-Math.abs(U)*.12),base=T?-1:i
   for(let j=0;j<2;j++){
    const Y=(j?26:5)+lift*(j?.57:1)+(T&&front?3:0)
    leaf(base,16,X,Y,c,5)
    L(id===9?'a3':'m2',.84,base*2,16,X*6/7,Y+(j?-2:2))
    if(id===58){
     const x=X*4/7,y=(j?21:11)+.47*(Y-(j?26:5))
     ball(x,y,2.93,A>.5?'a4':'a')
     o(x,y,1.78,shut?.48:1.78,'d',false)
    }
   }
  }
  const x=T?-5:0,y=13+.45*U-A*1.5
  if(T)wing(-1);else both(i=>wing(i))
  both(i=>leaf(x+i*2,y-1,x+i*(T?3:6)+U,y-12+i*U+A,c,id===57?2.4:1))
  o(T?-2:0,20,2.58,8.46,'n')
  if(T)wing(1,true)
  o(x,y,4.8,4,c)
  if(B){
   for(let k=0;k<3;k++)L(c+'2',1.3,-2,18+k*3,0,19+k*3,2,18+k*3)
   gem(0,y,1.52,id===9?'a':'m')
  }else face(x,y,2.74,T&&id===57?1.57:1,'a','plain')
  if(A>.5)for(let k=0;k<3;k++)flower(8-3*k,19+3*k+A,1,id===9?'p':'i')
  break
 }
 case 10:{
  const h=B?1:-1,x=h*(T?5:4),y=18+U*.46-A*2
  const r=7+U*.96+A*1.7,tip=T?7:6
  curl(-h*tip,13+U*2.44-A*2,r,'b')
  ball(x,y,8.56,'b')
  if(B){
   stroke('b',3.2,x,y,x-4,y+1,-3,y-1)
   L('b3',1,x-1,y-1,x-4,y)
  }else face(x,y-1,4,T?1.68:1)
  break
 }
 case 11:case 12:{
  const c=id===11?'g':'t',large=id===12
  const x=T?-5:0,y=12+U*.64-A*2.4,kick=A>0?A*3:0
  const leg=i=>{
   const foot=(T?4+step*i*3:i*13),Y=27-Math.max(0,step*i)*2.2-kick
   stroke(c,large?5:4,T?1:i*5,24,T?10:11*i,17+step*i+kick,T?9:i*10,Y,foot,Y)
  }
  if(T)leg(-1);else both(leg)
  o(T?2:0,20,8,7,c)
  if(large){
   both(i=>o(T?-2+4*i:i*9,19+step*i,4,6,'t'))
   if(!B)ball(T?-4:0,20,7.6+A*1.8,'c')
  }
  if(T)leg(1)
  o(x,y,9.1,4.85,c)
  for(const i of T?[-1]:[-1,1]){
   ball(x+i*5.3,y-4-.4*U,3.8,c)
   if(!B)eye(x+i*5.3,y-4-.4*U,1.39,'a')
  }
  if(B){
   for(let k=0;k<3;k++)both(i=>D((k===1?5:3)*i,16+k*3+U,1.42,c+'0'))
   L(c+'3',1,0,13,0,22)
  }else if(A>.4)o(x+s*3,y+1,T?3:5,2*A,'r0')
  else L('K',1,x-5+(T?-3:0),y+1,x,y+2.22,x+5+(T?-3:0),y+1)
  if(large&&A>.4)both(i=>L('i3',1.19,i*10,26,i*13,24,i*14,21))
  break
 }
 case 15:{
   // La corona exhala lava cuando se abren las alas.
   const x=T?-5:0,y=U*.43-1.5*A,lift=2.65*U-4*A
   const wing=i=>{
    const u=T?1:i,X=T?3:i*3,r=T?14:i*14
    p('n',X,16,u*8,7+lift,r,3+lift,u*12,13+lift,r,17+lift,u*9,15+lift,u*7,21)
    q('r',u*5,16,u*9,8+lift,u*13,5+lift,u*11,12+lift,u*12,15+lift,u*9,13+lift,u*7,18)
    L('a2',.53,u*8.5,9+lift,u*9.21,14+lift)
   }
   const foot=i=>{
    const z=T?i*step*2.7:i*6,m=Math.max(0,step*i)*2.5
    o(z,23-m,4.23,4.58,'n')
    for(let j=0;j<3;j++)leaf(z+i*(-2+j*2),25-m,z+i*(-2+j*2.31)+(T?-2:0),29-m,'a',1.13)
   }
   if(T){wing(1);foot(-1)}else both(i=>{wing(i);foot(i)})
   o(0,19,7.34,8.11,'r')
   if(B){
    for(let j=0;j<4;j++)gem(0,16+3*j,1.55,'n')
    stroke('n',3.35,0,24,4,26,8,24+U,10,21+2*U)
    flame(10,20+2*U,2+A)
   }else{
    o(T?-3:0,20,5.1,5.56,'a',false)
    for(let k=0;k<3;k++)L('r1',.62,-4.34+s*3,18.56+k*2,s*3,20+k*2,4.34+s*3,18.56+k*2)
   }
   if(T){foot(1);wing(1)}
   for(let i of T?[1]:[-1,1]){
    const u=T?-2-step:i*6.4,v=17+i*step-4*A
    o(u,v,2.46,3.69,'n');gem(u,v,1.43,'r')
   }
   for(let j=-2;j<=2;j++){
    const u=x+j*2.21,v=1+Math.abs(j)*1.22+y+.2*U*j
    p('n',u-1,10+y,u-1.7,v,u+1,v,u+1.1,10+y)
    L('r2',.58,u-.89,v+1,u+.4,v+3.19,u-.47,v+4.66)
    if(A>.45&&Math.abs(j)<2)flame(u,v,1.5*A)
   }
   p('n',x-6,y+8,x,y+6,x+6,y+8,x+5,y+14,x,y+17,x-5,y+14)
   if(!B){
    both(i=>{leaf(x+i*3,y+11,x+i*7,y+8,'r',1.38);leaf(x+i*3,y+14,x+i*2.8,y+17,'i',.65)})
    o(x+s*2,y+14,3.77,1.94,'r')
    face(x,y+11,2.64,.91,'a','fierce');gem(x,y+8,1.12,'a')
   }else both(i=>L('r1',1,x+4*i,10+y,x,13+y))
   break
 }
 case 13:case 14:{
  const h=B?-1:1,x=-6*h+(T?-1:0),y=15+.55*U-2.3*A
  const tail=()=>stroke('r',4,2*h,23,10*h,22+U,13*h,17+3*U-5*A)
  if(!B)tail()
  paws(5,28,'r',2.62)
  o(h,20,8.44,6.25,'r')
  if(id===14)for(let j=0;j<3;j++)leaf(x-5+j*2,y-1,x-4+j*2+U,y-9+j*.82-2*A,'a',1.74)
  const ridge=()=>{
   for(let j=0;j<3;j++){
    const u=U*(j%2?-1:1)
    if(id===13)ball(h*(j*4-1),14+u*.86,2.2+A*.97,'a')
    else flame(h*j*4,14+j+.6*u,(j===1?4.56:3.2)+A*1.55+.36*u)
   }
  }
  if(!B)ridge()
  o(x,y,6.5,5.2,'r')
  if(!B){
   o(x-1+(T?-1:0),y+3,5.36,2.1,'a',false)
   face(x,y-1,3,T&&id===13?1.64:1.17,'a',id===13?'happy':'fierce')
  }else{ridge();tail();L('a2',.9,-2,21,-8,21+U,-11,18+U*2)}
  break
 }
 case 16:{
   const phase=U*.24+step*.12+A*.67+(B?.43:0),Y=15+U*.91
   for(let j=0;j<6;j++){
    const a=j*Math.PI/3+phase,x=Math.sin(a)*(T?.52:1),y=Math.cos(a),r=13+A*1.9
    stroke('i',2.4,0,Y,r*x,Y+r*y)
    both(i=>L('b3',1.67,8*x,Y+8*y,11*x+i*3*y,Y+11*y-i*3*x))
   }
   if(T)o(0,Y,4,6,'i');else ball(0,Y,6,'i')
   if(B)gem(0,Y,3.4,'b');else face(s,Y,T?1.67:3,T?1.5:1)
   break
 }
 case 17:case 18:{
   const h=B?-1:1,x=-4*h+(T?-1:0),y=14+.6*U-1.9*A
   const brush=()=>{
    for(let j=0;j<(id===17?1:3);j++)leaf(0,25,h*(12-j*3)+U,7-j*2+2.45*U-4*A,['i','t','v'][j],5-j+.42*A)
   }
   if(!B)brush()
   paws(4,29,'i',2.45)
   o(0,22,6.8,6,'i')
   if(!B)o(s*2,23,4.8,4.1,'m',false)
   ears(x,y-2,4.69,6.79,'i')
   o(x,y,7,5.88,'i')
   if(!B){
    o(x+s*3,y+2.5,4.27,2.38,'m',false)
    face(x,y,3.71,T&&id===17?1.36:1.12,'I','nose')
    if(id===18)gem(x+s,y-4,1.79,'v')
   }else brush()
   if(A>.44)for(let j=0;j<3;j++)leaf(1+4*j,28,3+4*j,25-j*A,'i',1.48)
   break
 }
 case 19:case 20:case 21:{
   const x=T?-2:0,y=18+.58*U-1.38*A
   const wing=i=>{
    if(id===21)fan(i,17,i,'d',12+U*2-11*A,.96)
    else if(B||T)leaf(i*2,y-1,i*10,y+6+U*2-10*A,'n',3.8)
   }
   if(!T)both(wing)
   paws(4,29,'a')
   ball(x,y,10,'d')
   if(!B){
    for(let i of T?[-1]:[-1,1])eye(x+4*i,y-3,T&&id===19?1.75:1.35,'a')
    const u=T?-8:0,v=y+1
    if(A>.24)p('a',u-5,v,u+4,v,u,v+4+3*A,u-7,v+3+A)
    p('a',u-5,v,u,v-3,u+5,v,u-1,v+4-3*A,u-7,v+3-3*A)
    if(id===19&&A>.4)gem(u-3,v+3,2,'i')
   }else{
    for(let i=-1;i<=1;i++)leaf(i*3,y+3,i*5+U,y+11-Math.abs(i),'n',2.15)
   }
   if(T)wing(1)
   if(id>19)for(let j=0;j<3;j++)leaf(x+j*3-5,y-5,x+2+j*3+U,y-15+j-A*2,'n',2.45)
   break
 }
 case 22:case 23:{
   const h=B?-1:1,x=T?-6:U*.68,y=10+U*.63-A*1.68
   const spine=[x,y+2,6*h,17+U,5*h+U,21,-4*h,23-A,-4*h,26,6*h+U,27,11*h,23+3*U-4*A]
   stroke('t',5,...spine)
   L('c3',1.5,4*h,16+U,5*h+U,20,-5*h,22-A)
   if(id===23){
    for(let i of T?[1]:[-1,1])for(let j=0;j<3;j++)leaf(-h+i*4,y+1,-h+i*(j===1?12:10),y-6+j*6+i*U-3*A,'a',1.64)
   }
   ears(x,y,4,8,'t','a')
   o(x,y+2,6.8,5.25,'t')
   if(!B){
    o(x+s*2,y+4,4.8,2.3,'c',false)
    face(x,y+1,3.6,T&&id===22?1.47:1,'a','fierce')
   }else{
    for(let j=0;j<4;j++)leaf(x-2*j,y+1+j*1.2,x-2*j+1,y-2+j*1.2,'a',1.3)
   }
   break
 }
 case 24:{
   const x=T?-8:0,y=.55*U-A*1.83,h=B?-1:1,lift=U*3-4*A
   const wing=i=>{
     const X=i*14
     p('b',i*2,12,i*8,4+lift,X,1+lift,X-i*2,10+lift,X,13+lift,i*9,13+lift,i*6,17)
     for(let j=0;j<3;j++){
       leaf(i*4,11,X-i*(j===0?1:2*j),4+j*4+lift,'i',1.81)
       D(i*(5+j*1.21),8-j+lift*.63,.56,'a3')
     }
     leaf(i*3,13,i*9,8+lift,'t',1.81)
   }
   if(!T)both(wing)
   const spine=[x-h,11+y,T?-2:4*h+U,14,3*h,17-A,-5*h,19,-8*h-U,23,-2*h,26,7*h+U,26,10*h,23,8*h+U*3,20-A*4]
   stroke('b',4.22,...spine)
   L('i2',1,x-h,12+y,T?-3:3*h+U,15,2*h,16-A,-6*h,18,-9*h-U,23,-2*h,27,7*h+U,27,10.6*h,23)
   for(let j=0;j<8;j++){
    const u=spine[j*2],v=spine[j*2+1]
    leaf(u,v-.76,u+.5+U*.6,v-3.54-A,'t',.89)
    D(u-.5,v+.29,.48,'a3')
   }
   if(T)wing(1)
   both(i=>leaf(x+i*2,8+y,x+i*4+U,1+y,'a',1.1))
   o(x,9+y,4.53,3.93,'t')
   if(!B){
    o(x+s,11+y,3.61,1.91,'i',false);face(x,8.89+y,2.51,.89,'a','fierce')
    gem(x+s,6.77+y,.84,'a')
   }else leaf(-2,y+10,2,y+5,'b',2)
   if(A>.4)L('i4',1.15,x-3,y+11,x-9,y+15,x-5,y+16,x-11,y+21)
   break
 }
 case 25:case 26:case 27:{
  const y=.82*U-A*1.68,h=B?-1:1
  if(id===27){
    const z=T?.65:h
    p('v',6*z,1+y,-3*z,3+y,-11*z,10+y,-12*z,20+y,-5*z,27+y,3*z,29+y,11*z,24+y,3*z,23+y,-2*z,16+y,-z,8+y)
    const X=6*h+U,Y=12+y-2.5*A
    star(X,Y,5+U*.46+1.9*A)
    if(!B)face(-6*z,15+y,T?1.6:3,1,'I',A>.45?'plain':'nap')
    else {o(7,12+y,2.6,3.84,'v1',false);ball(9,19+y,1.74,'v')}
  }else{
    const x=T?-2:0
    cloud(x,17+y,8+.64*U+.8*A,'v')
    if(id===26){
     p('p',x-8,11+y,x-2+U,2+y,x+11,8+y+U*2,x+4,8+y,x+6,12+y)
     ball(x+11,9+y+U*2,2.3,'m')
    }
    if(B)curl(0,17+y,4+U,'v')
    else face(x+s*2,17+y,4,1.35,'I',A>.48?'plain':'nap')
    if(A>.4)cloud(5,7-2*A,3.4*A,'i')
  }
  break
 }
 case 28:{
   const turn=step*1.24+U*1.38+A*3.14,reach=down?-3:2*A
   stroke('s',6,0,12,0,25+reach)
   for(let j=0;j<3;j++){
    const y=18+j*3+Math.sin(turn)*1.21+j*reach/3
    L('K',1.5,-4,y+1,4,y-1)
   }
   const x=T?-2:0,y=11+.54*U
   o(x,y,T?7:9.3,7.5,'s')
   const dx=5*Math.cos(turn),dy=2.8*Math.sin(turn)
   L('n',2,x-dx,y-3-dy,x+dx,y-3+dy)
   if(B){L('n',2,x-3,y+3,x+3,y+3);ball(x,y+3,1.5,'s')}
   else face(x+s*1.4,y+2,T?3:4,T?1.6:1)
   break
 }
 case 29:{
   const rot=U*.39+step*.24+A*.82,h=B?-1:1
   both(i=>{
    const x=i*h*(T?4.3:6),y=15+i*5+i*.44*U
    for(let j=0;j<8;j++){
      const a=j*Math.PI/4+rot*i
      stroke('s',3.5,x,y,x+(T?4:7)*Math.cos(a),y+7*Math.sin(a))
    }
    o(x,y,T?3.92:5.81,5.81,'s')
    o(x+s*.78,y,T?2.6:3.71,3.71,'n')
    if(B){gem(x,y,1.95,'s');L('s2',1,x-1,y+1,x+1,y-1)}
    else eye(x+s*1.45,y,1.57,'a')
   })
   if(A>.4)L('a4',1.2,-4,19,-1,14,1,16,4,11)
   break
 }
 case 30:{
   const c='s',x=T?-2:0,y=.5*U-1.23*A
   paws(5,29,c,3.65)
   const arm=i=>{
    const X=T?2+i*step*3:i*11,Y=19-i*step*1.56-A*6+U*.62
    o(T?2:i*10,11+y,3.5,4.37,c);o(X,Y,3.42,5.17,c);gem(X,Y,1.87,A>.42?'i':'a')
   }
   if(T)arm(-1);else both(arm)
   const r=T?6:8
   p(c,x-r,5+y,x+r,5+y,x+r,20,5,24,-5,24,x-r,20)
   if(B){
    for(let k=0;k<3;k++)L('n',1.74,-4,y+9+3*k,4,y+9+3*k)
    both(i=>gem(i*4,20,1.4,'a'))
   }else{
    const X=T?-7:0,Y=13+y
    o(X,Y,T?3.53:6.69,6.69,'n')
    o(X,Y,T?2.42:4.1,shut?.67:4.1,A>.5?'t':'r')
    if(!shut)D(X-1,Y-1,1.7,'W')
   }
   crown(x,6+y,.71)
   if(T)arm(1)
   break
 }
 case 35:case 36:{
   const x=T?-4:0,y=.54*U-A*1.43
   const dig=i=>{
    const X=T?i*4:i*8,Y=23+step*i*2-5*A+U*i*.71
    o(X,Y,4.3,4,'e')
    for(let j=0;j<3;j++)leaf(X+(T?-1:i)*(1+j),Y,X+(T?-1:i)*(1+j*2),Y+5+A*2,'i',1)
   }
   if(T)dig(1);else both(dig)
   o(x*.42,19+y,9.45,8.42,'e')
   if(B){
    for(let j=0;j<3;j++)leaf(-2+j*2,14+y,j-1,19+y+j%2,'e1',1.1)
    ball(0,25+y,2.24,'e')
   }else{
    o(x,22+y,6.7,3.78,'c',false)
    face(x,17+y,T?3.6:5,T&&id===35?1.69:1,'I','nose')
    o(x+s*5.83,20+y,2.3,1.55,'p',false)
   }
   if(T)dig(-1)
   if(id===35)cloud(x,11+y,6.36+U*.31,'g')
   else{
    p('s',x-11,14+y,x-8,7+y,x,2+y,x+8,7+y,x+11,14+y)
    L('n',1.31,x-10,13+y,x+10,13+y)
    if(!B)gem(x+s*6,9+y,2,'a')
    else L('n',1.25,x,3+y,x,13+y)
   }
   if(A>.44)both(i=>leaf(i*9,27,i*13,23-A*5,'e',1.93))
   break
 }
 case 49:case 50:{
   const x=U*.59,y=17+.62*U-A*1.55
   paws(4,29,'g')
   const arm=i=>{
    const X=i*10,Y=(i>0?9:12)+i*step*1.86-A*5-U
    stroke('g',4,0,18,X,18,X,Y)
   }
   if(id===50&&!T)both(arm)
   o(x,y,T?6:7.5,10.5,'g')
   for(let j=-1;j<2;j++){
    const u=x+j*4+s,v=y-8
    L('g1',.96,u,v,u,y+8)
    leaf(u,v,x+j*6+U,y-15+Math.abs(j)*2-A*2,'l',1.4)
   }
   if(id===50){
    if(T)arm(1)
    flower(x,y-11,2.4+.28*U+1.27*A)
   }
   if(B){both(i=>leaf(x+i*2,y-1,x+i*6,y-5+U,'l',1.54));leaf(x,y+3,x+U,y-1,'l',1.4)}
   else face(x+s*1.55,y-1,T?2.74:4,T&&id===49?1.57:1)
   break
 }
 case 51:case 52:{
   const c=id===51?'p':'s'
   const close=down?.78:hit?.68:F>=6&&F<=9?[.18,.48,.76,.36][F-6]:Math.max(0,A*.58)
   const u=T?-3:0,y=16+U*.4+close*2
   const shell=()=>{
    for(let i=-2;i<=2;i++){
      const x=T?8+i*2.4:i*5.7
      leaf(0,22,x+U*.63-(T?12*close:0),3+Math.abs(i)*3*(1-close)+U*i*.69+13*close,c,4.38)
    }
   }
   if(!B)shell()
   if(!B){
    const r=id===52?7:5
    o(u,y,r,r*(1-.52*close),'m')
    if(close<.6)face(u,y-1,3,T?1.49:1)
   }
   o(0,23,T?10:12,4.15,c)
   if(B)shell()
   else{
    if(close>.3)o(u,22-close*2,T?7:10,close*3.4,c)
    gem(T?-8:0,23,1.82,'b')
   }
   break
 }
 case 53:case 54:{
   if(id===54){
    const h=B?-1:1,x=-6*h,y=13+U*1.23-A*2
    for(let j=0;j<3;j++)stroke('e',2.73,-12,21+j*3+U,12,21+j*3-U)
    o(3*h,18,9,5.6,'e')
    if(!B)o(4*h,16,6.9,3.5,'c')
    ball(x,y,6.5,'e')
    if(!B)face(x,y-1,3.44,1,'I','nose')
    else leaf(0,19,-11,18+U,'e',3.42)
    both(i=>ball((i*7-1)*h,18+i*step*2-(i>0?5:2)*A,2.32,'e'))
    if(A>.42)stroke('e',1.6,6*h,15-5*A,11*h,24)
    break
   }
   const h=B?-1:1,x=-3*h+(T?-1:0),y=13+U*.52-A*1.82
   const tail=()=>leaf(-2*h,25,12*h,8+U*3.7-A*4,'e',5.1)
   if(!B)tail()
   paws(4,29,'e',2.45)
   o(0,22,6.8,6,'e')
   if(!B)o(s*2,23,4.8,4.1,'c',false)
   ears(x,y-2,4.69,6.79,'e')
   o(x,y,7,5.88,'e')
   if(!B){
    o(x+s*3,y+2.5,4.27,2.38,'c',false)
    face(x,y,3.71,T?1.56:1.12,'I','nose')
   }
   both(i=>ball(x+i*4.5,y-4,2.54,'e'))
   if(B)tail()
   else if(id===53){
    const u=T?-8:-2,v=23+U*.64-6*A
    ball(u,v,4,'s')
    both(i=>ball(u+i*4,v,2,'e'))
    if(A>.3)ball(u,26,1.97,'c')
   }else{L('W',2.3,x,y+4,x,y+6);stroke('e',3,-12,25,5,22)}
   break
 }
 case 55:case 56:{
   const h=B?-1:1,x=(id===55?-4:0)*h+(T?-2:0),y=15+U*.63-A*1.62
   const fanTail=()=>{
    if(id===55){
     const Y=13+U*2.28-A*4
     ball(5*h,Y,8.61,'e');curl(6*h,Y,6.48+A*.89,'c')
    }else{
     for(let i of T?[1]:[-1,1])p('e',i,14,i*13,10+U*3-A*6,i*10,25-4*A,i*3,21)
    }
   }
   if(!B)fanTail()
   paws(4,29,'e',2.45)
   o(0,22,6.8,6,'e')
   if(!B)o(s*2,23,4.8,4.1,'c',false)
   ears(x,y-2,4.36,6.31,'e')
   o(x,y,6.51,5.47,'e')
   if(!B){
     o(x+s*3,y+2.5,3.97,2.21,'c',false)
     face(x,y,3.45,T?1.48:1.04,'I','nose')
     if(id===55&&A>.18){
      const v=24-4*A
      ball(x,v,2.3,'c');o(x,v-1,2.8,.9,'e');both(i=>ball(x+i*3,v,1.86,'e'))
     }
   }else fanTail()
   break
 }
 case 59:case 60:{
   const c='r'
   const leg=i=>{
    for(let j=0;j<3;j++){
     const move=step*i*(j===1?-1:1),u=T?(j-1)*4+i*3:i*(11-j)
     L('K',1.4,i*3,19,u,20+j*2-Math.max(0,move),u+i+move,23+j*2-Math.max(0,move)*1.93)
    }
   }
   both(leg)
   const claw=i=>{
    const x=T?(i>0?3:-10):i*10,y=15+U*i*1.8-4*A+i*step*.92,g=id===59&&i>0?1:2
    stroke(c,2.89,i*3,19,x,y)
    const bite=A>.4?1.5:-A
    p(id===60?'s':c,x-g*2,y,x-g*2+bite,y-5-g,x,y-3,x+g*2-bite,y-7-g,x+g*2,y,x,y+3)
   }
   if(T)claw(-1);else both(claw)
   o(0,20,T?6:7.6,5.73,c)
   if(B){
    both(i=>L(c+'0',1.28,i*5,18,0,20,i*4,23))
    gem(0,20,1.66,id===60?'s':'a')
   }else face(T?-1:0,18,T?2.8:3.89,T?1.64:1.28)
   if(T)claw(1)
   break
 }
 case 79:case 80:case 149:{
   if((!B&&!T&&!F)||id===149){
    const spirit=id===149,small=id===79,c=spirit?'i':'e',m=spirit?'t':'c',x=s*5,y=small?11:13+U*.33
    if(!small)both(i=>{
      const X=x+i*3
      branch('e',x+i*1.39,11,x+i*11+U,3,1.07)
      branch('e',X,8,x+i*6+U,1.4,.81)
      branch('e',x+i*5,6,x+i*12,7,.73)
      branch('e',x+i*8,5,x+i*9,1.65,.61)
      for(let j=0;j<6;j++){
        const a=x+i*(4+j*1.5),b=3+j%2*2
        leaf(a,b,a+i*2,b-1.89,j%2?'t':'g',.96)
        if(j!==1)flower(a,b,.92,j%2?'a':'p')
      }
    })
    const hip=T?3:0
    leaf(hip+4,20,hip+9,14+U,m,1.83)
    for(let j=1;j>=0;j--)both(i=>{
     const X=hip+(j?4.63:2.59)*i,Y=28-j-i*step
     stroke(j?m:c,1.31,X,20,X+.31*i,24,X+i*step,Y)
     o(X+i*step,Y,.96,.85,'a')
     if(spirit&&step*i>0)flower(X,Y+1,.89)
    })
    o(hip,20,6.53,4.37,c)
    for(let k=0;k<5;k++)both(i=>D(hip+i*(3.4+k*.48),19+k%2*1.34,.42,spirit?'t2':'W'))
    stroke(c,4.5,x,13,0,20.2)
    if(!B)for(let j=0;j<3;j++)leaf(x,15,x*.43,22-j*1.6,j%2?'a':m,2.11)
    both(i=>leaf(x+i*2,13,x+i*7.31,8.9,c,1.8))
    o(x,y,4.78,4.17,c)
    if(!B){o(x+s*2,y+2.22,2.66,1.82,'m',false);gem(x,y-2.37,1.05,'a')}
    face(x,y,2.59,.77,spirit?'a':'I','nose')
    if(spirit)for(let j=0;j<7;j++)star(Math.sin(j*2.1+U*.3)*11,11+j*2.39,.77)
    break
   }
   // Zancada en diagonal, corvejones flexionados y reverencia de la cornamenta.
   const small=id===79,dip=F>=6&&F<=9?[2,5,3,-1][F-6]:-A
   const x=s*6-.47*U, y=(small?11:13)+U*.33+dip+(down?4:0)
   const hip=T?3:0
   for(let j=1;j>=0;j--)both(i=>{
    const d=i*step*(j?-1:1),lift=Math.max(0,d)*1.74
    const X=hip+(j?4.63:2.59)*i,Y=28-j-lift
    const u=X+(T?d*1.97:d*.61)
    stroke(j?'c':'e',1.31,X,20,X+.31*i+d,24-lift*.6,u,Y)
    o(u,Y,.96,.85,'a')
   })
   o(hip,20,6.53,4.37,'e')
   for(let k=0;k<5;k++)both(i=>D(hip+i*(3.4+k*.48),19+k%2*1.34,.42,'W'))
   leaf(hip+(B?0:4),20,hip+(B?U*3:9),14+U,'c',1.83)
   stroke('e',4.5,x,y,0,20.2)
   if(!B)for(let j=0;j<3;j++)leaf(x,y+2,x*.43,22-j*1.6,j%2?'a':'c',2.11)
   if(!small)for(const i of T?[1]:[-1,1]){
    const ax=x+i*3
    branch('e',x+i*1.39,y-2,x+i*11+U,y-10,1.07)
    branch('e',ax,y-5,x+i*6+U,y-11.6,.81)
    branch('e',x+i*5,y-7,x+i*12,y-6,.73)
    branch('e',x+i*8,y-8,x+i*9,y-11.35,.61)
    for(let j=0;j<6;j++){
      const a=x+i*(4+j*1.5),b=y-10+j%2*2
      leaf(a,b,a+i*2,b-1.89,j%2?'t':'g',.96)
      if(j!==1)flower(a,b,.92+A*.28,j%2?'a':'p')
    }
   }
   both(i=>leaf(x+i*2,y,x+i*7.31,y-4.1+U*i,'e',1.8))
   o(x,y,4.78,4.17,'e')
   if(!B){o(x+s*2,y+2.22,2.66,1.82,'m',false);gem(x,y-2.37,1.05,'a')}
   face(x,y,2.59,.77,'I','nose')
   break
 }
 case 61:case 62:{
   if(!B&&!T&&!F){
     animal('s',-2,15,8)
     leaf(-2,8,-2,18,'m',2.3)
     if(id===62)both(i=>{ball(i*8,21,4.21,'n');for(let j=0;j<3;j++)leaf(i*(6+j*2),22,i*(7+j*2),27,'i',.94)})
     break
   }
   // Carrera baja de tejón. Las garras despejan el suelo en el impulso.
   const x=T?-5:B?0:-2,y=15+.6*U-2*A+(down?3:0)
   const rump=T?3:0
   paws(4,29,'s',2.45,rump)
   o(rump,22,T?8:6.8,6,'s')
   if(!B)o(s*2,23,4.8,4.1,'c',false)
   ears(x,y-2,5.36,7.76,'s')
   o(x,y,8,6.72,'s')
   if(!B){
     o(x+s*3,y+2.5,4.88,2.72,'c',false)
     face(x,y,4.24,1.28,'I','nose')
     leaf(x+s*2,y-7,x+s*4,y+3,'m',2.3)
   }else{
     leaf(0,y-7,0,22,'m',2.65)
     leaf(0,26,5+U*2,20+A*3,'s',2.32)
   }
   const dig=F>=6&&F<=9?[-2.5,6,-2.5,1][F-6]:A*4
   for(const i of T?[1]:[-1,1]){
     const dx=T?-2-step*2.46:i*(8+step*.5),dy=21+i*step*2-dig
     if(id===62){
       ball(dx,dy,4.21,'n')
       for(let j=-1;j<2;j++)leaf(dx+2*j,dy+1,dx+2.4*j+s*(2+A),dy+6,'i',.94)
     }else if(B||T||moving||A) o(dx*.8,dy,2.13,3,'s')
   }
   break
 }
 case 63:case 64:{
   if(!B&&!T&&!F){
     const c=id===63?'e':'s'
     for(let j=0;j<12;j++){
      const a=j*Math.PI/6
      leaf(Math.sin(a)*6,16+Math.cos(a)*6,Math.sin(a)*14,16+Math.cos(a)*13,c,2.51)
     }
     ball(0,16,9.83,c);o(0,19,7,5.84,'c',false)
     face(0,17);break
   }
   // Enroscarse para rodar, abrir las púas al terminar.
   const c=id===63?'e':'s',roll=run?-(F-10)*Math.PI/2:walk?-step*.18:0
   const pulse=F>=6&&F<=9?A*2.71:U*.35
   const centerY=16-(moving?Math.abs(step)*.76:0)
   for(let j=0;j<12;j++){
    const a=j*Math.PI/6+roll+.04*U
    const length=14+pulse+(j%2?.51:-.51)
    leaf(Math.sin(a)*6,centerY+Math.cos(a)*6,Math.sin(a)*length,centerY+Math.cos(a)*(length-1),c,2.51)
   }
   ball(0,centerY,9.83,c)
   if(B){
    for(let j=0;j<5;j++){
      const r=j===4?0:5.6,b=j*Math.PI/2+roll
      const u=Math.sin(b)*r,v=centerY+Math.cos(b)*r
      leaf(u,v-2.31,u+U*.63,v+2.54,c,1.64)
    }
   }else{
     const x=T?-6.91:0,y=centerY+3+U*.61
     if(T)o(-10,y,4.41,3.34,'c')
     o(x,y,T?5.46:7,5.84,'c',false)
     if(T){eye(x-1,y-1.82,1.2);D(x-6.29,y,1.4,'I')}
     else face(x,y-2)
   }
   break
 }
 case 65:case 66:{
   if(!B&&!T&&!F){
     both(i=>leaf(i*2,16,i*12,8,'i',3.41))
     o(0,20,6.91,8,'n');o(0,23,6.12,5.35,'a');star(0,23,3.41)
     both(i=>stroke('n',1,i*2,10,i*5,3))
     ball(0,12,6.14,'t');face(0,12,3);if(id===66)both(i=>leaf(i*5,14,i*10,24,'g',2.64));break
   }
   // La linterna queda detrás del tórax y pulsa al desplegar los élitros.
   const y=12-U*.74+(down?2:0),X=T?5:0,x=T?-6:0
   const power=F>=6&&F<=9?A*1.54:U*.37
   const wing=i=>{
     leaf(x+i*2,y+4,T?10:i*(12-2*Math.abs(U)),y-4+U*5-A*4,'i',3.41)
     if(id===66)leaf(x+i*5,y+2,T?8:i*10,y+12+i*step-6*A,'g',2.64)
   }
   if(!B)both(wing)
   o(X,y+8,6.91,8,'n')
   o(X,y+11,6.12+power,5.35+power,'a')
   star(X,y+11,3.41+power,'a4')
   both(i=>stroke('n',1,x+i*2,y-2,x+i*5+U,y-9-2*A))
   ball(x,y,6.14,'t')
   if(!B)face(x,y,3)
   else both(wing)
   if(T)wing(1)
   if(B)L('n0',1,0,y+3,0,y+7)
   break
 }
 case 67:case 68:{
   // El pie muscular se contrae mientras la concha avanza con retraso.
   const v=moving?step:U*.46,d=moving?Math.abs(v):0
   if(!B&&!T){
     const y=14+U*.63
     o(0,24,8-d,4.5+d*.45,'l')
     o(v,y,7.5,9,'e')
     both(i=>L('c',1.25,v+i*2,y-6,v+i*4,y,v+i*3,y+5))
     if(id===68){
       p('s',v-5,y-4,v-5,y-13,v-2,y-13,v-2,y-10,v+2,y-10,v+2,y-13,v+5,y-13,v+5,y-4)
       o(v,y-6,1.6,2.2,'d')
     }
     both(i=>{
       const tip=13+step*i+U-A*4+(down?7:0)
       stroke('g',2,i*2,22,i*6,tip)
       ball(i*6,tip,2.84,'g')
       eye(i*6,tip,1.12)
     })
     o(0,22,5,3.8,'g')
     L('K',1,-2,22,0,23+A,2,22)
     break
   }
   const x=B?-3+v:T?4+v:4+v*.62,y=17+U*.56
   const head=B?8:T?-9:-8,h=12+U*1.16-A*4.1+(down?6:0)
   o(0,24,12-d,3.6+d*.46,'l')
   if(moving) o(v*3,24,5.1,3.86,'g',false)
   const shell=()=>{
    ball(x,y,8.92,'e')
    curl(x+(B?-1:.1),y-1,6.76,'c')
    if(id===68){
     p('s',x-6,y-5,x-6,y-15,x-3,y-15,x-3,y-12,x,y-12,x,y-15,x+4,y-15,x+4,y-5)
     if(!B)o(x-1,y-7,1.6,2.21,'d')
     else L('s1',1,x-5,y-8,x+3,y-8)
    }
   }
   if(!B)shell()
   for(const i of T?[-1]:[-1,1]){
     const u=head+i*3+v
     stroke('g',1.64,head,23,u,h+i*step)
     ball(u,h+i*step,2.59,'g')
     if(!B)eye(u+s*.82,h+i*step,.92)
   }
   if(B)shell()
   break
 }
 case 69:case 70:{
   if(!B&&!T&&!F){
     const c=id===69?'g':'v'
     stroke(c,5,2,13,8,18,-6,23,1,27,12,24)
     if(id===70){o(0,12,11.9,10.48,'v');o(0,7,5.83,2.86,'a');eye(0,7,1.13)}
     o(-3,14,6.52,5.1,c);face(-3,13,3.6,1,'a','fierce')
     L('p',1.3,-3,17,-3,21,-5,22);break
   }
   const c=id===69?'g':'v'
   const sway=U*.93+step*.52,dart=F>=6&&F<=9?A*4.2:A*1.32
   const x=T?-6+sway-dart*.51:B?3+sway:-3+sway,y=14-dart+U*.73+(down?2:0)
   const tail=()=>stroke(c,5,2+sway,13,8-sway,18,-6+sway,23,1,27,12-sway,24-2*U)
   if(!B)tail()
   if(id===70){
     o(x+3,y-2,(T?7.41:11.9)+A,10.48+A,'v')
     if(!B){
       o(x+(T?0:3),y-7,T?3.6:5.83,2.86,'a')
       eye(x+(T?-1:3),y-7,1.13)
     }else both(i=>leaf(x+3+i*7,y-4,x+3+i*2,y+5,'v',2.2))
   }
   o(x,y,6.52,5.1,c)
   if(!B){
     face(x,y-1,3.6,1,'a','fierce')
     if(!down)L('p',1.3,x+s*5,y+3,x+s*6,y+7+A*2,x-2+s*6,y+8+U+A*2)
   }else tail()
   break
 }
 case 71:case 72:case 143:{
   const c=id===71?'b':id===72?'a':'n',y=16+U*1.04-2*A
   if(!T&&!B){
     const bite=id===143, fin= bite?'r':'p'
     const x=step*.64
     leaf(x,y-3,x+U*2,y-13,fin,2.6)
     both(i=>leaf(x+i*4,y,x+i*13,y+5+i*step*2-U*3-A*4,fin,2.8))
     o(x,y,7.9,8.2,c)
     o(x,y+4,6.3,3.82,'i',false)
     both(i=>eye(x+4.4*i,y-2,1.35,'a'))
     if(bite){
       const jaw=Math.max(0,A)*2
       o(x,y+3,5.4,2.2+jaw,'d')
       for(let j=-3;j<=3;j+=2)leaf(x+j,y+1-jaw,x+j,y+4,'m',1.04)
     }else o(x,y+2,2.25,1.18+Math.max(0,A),'p')
     break
   }
   if(id===143&&T){
     both(i=>leaf(6,y,14,y+(9+U*1.6)*i+step*2,'n',3.94))
     leaf(-4,y-2,4+step,y-13,'r',3.53)
     o(-2,y,11,7.5,'n')
     o(-4,y+4,7.6,3.26,'i',false)
     for(let j=0;j<3;j++)L('t1',1,1+j*2,y-3,j*2,y,1+j*2,y+2)
     eye(-9,y-2,1.55,'a')
     const jaw=3*Math.max(0,A)
     if(jaw)o(-9,y+4,4,1.3+jaw,'d')
     for(let j=0;j<4;j++)leaf(-11+j*2.2,y+3,-12+j*2.2,y+8+U*.8+jaw,'m',1.3)
     leaf(-1,y+1,6,y+6+U*2+step,'n',2.6)
     break
   }
   const fin=()=>both(i=>leaf(B?0:6,y,B?i*6:14,y+9*i+U*3,c,3.94))
   if(!B)fin()
   leaf(B?0:-4,y-2,(B?0:4)+U*2.1,y-13-A*2,id===143?'r':'p',3.53)
   o(B?0:-2,y,B?7.41:11,7.5,c)
   if(!B){
     o(-4,y+4,7.6,3.26,'i',false)
     for(let j=0;j<3;j++)L(id===72?'a4':'t1',1,1+j*2,y-3,j*2,y,1+j*2,y+2)
     eye(T?-9:-7,y-2,1.55,'a')
     leaf(-1,y+1,6+U,y+7-U*4-A*2,'p',2.6)
     if(T||A>.4)o(-12,y+1.6,1.76,1.03+A,'p')
   }else{
     both(i=>leaf(i*5,y,i*11,y+5-4*U,id===143?'n':'p',2.41))
     fin()
   }
   break
 }
 case 73:case 74:{
   // Alternar el apoyo e inclinar el cuello hasta el agua para pescar.
   const dip=F>=6&&F<=9?[-1.42,7,11,5][F-6]:A*3
   const body=T?3:0,x=T?-7:step*.52,y=7+dip+U*.52+(down?5:0)
   both(i=>{
     const stepY=Math.max(0,step*i)*2.6
     const a=body+i*1.56,b=28-stepY-(moving?0:i>0?2:0)
     stroke('a',1.39,a,18,a+2+step*i,23,a-step*i*2,b,a-step*i*2-3,b)
   })
   stroke('i',3.88,x,y,x+(T?5:1),10+dip*.43,x+1,14+dip*.39,body+(T?-3:0),18)
   o(body,18,7.63,4.14,'i')
   for(const i of T?[1]:[-1,1]){
    for(let j=0;j<3;j++)leaf(body+(T?-3:3)*i,16+j,body+(11-2*j)*i,19+j*2+U*1.41-(run?5:0),'b',1.52)
   }
   if(!T&&!B)stroke('i',3.66,0,18,x,y)
   ball(x,y,3.94,'i')
   if(T){leaf(x-1,y+1,x-9,y+3+dip*.61,'a',1.27);eye(x-1,y-1,.76)}
   else if(!B){
     both(i=>eye(x+2*i,y-.5,.82))
     leaf(x,y+1,x,y+6+dip*.28,'a',1.4)
   }
   if(id===74)leaf(x+1,y-2,x+(T?11:4),y-5+U,'m',1.69)
   break
 }
 case 75:case 76:{
   if(!B&&!T&&!F){
     for(let j=0;j<8;j++){
      const x=Math.sin(j)*3,y=27-j*3
      o(x,y,3+j*1.1,2.45,j%2?'t':'i');leaf(x+j-2,y,x+j+4,y-4,'g',1.93)
     }
     face(-1,13,4,1.26);break
   }
   // Los anillos exteriores y las hojas orbitan a distinta velocidad.
   const wind=(B?-1:1)*(moving?F%4*1.57:U*.84)
   for(let j=0;j<8;j++){
    const x=Math.sin(j+wind)*3+s*j*.46,y=27-j*3+Math.sin(wind)*j*.11
    const r=3+j*1.1+A*j*.32,dx=Math.cos(wind+j)
    const a=x+dx*(r-4)
    const blade=()=>leaf(a-3,y,a+4+U,y-4-A*2,'g',1.93)
    if(dx<0)blade()
    o(x,y,r,2.45,j%2?'t':'i')
    if(dx>=0)blade()
   }
   face(T?-4:-1,13,4,1.26)
   break
 }
 case 77:case 78:{
   if(!B&&!T&&!F){
     if(id===78)both(i=>{p('a',i*2,14,i*13,6,i*9,22,i*4,24); for(let j=0;j<4;j++)L('I',.7,i*(4+j*2),13-j*1.25,i*(4+j*1.56),22)})
     both(i=>{stroke('g',1.8,i*3,21,i*9,13,i*11,26,i*13,26)
      L('K',1,i*2,12,i*6,3,i*11,5)
     })
     o(0,20,4.4,7.6,'g');o(0,12,6.2,4.8,'l');face(0,12,3.53,1.38)
     if(id===78)for(let j=-1;j<=1;j++)L('a3',.78,j*2,17,j*2,24)
     break
   }
   const x=T?-5:0,y=12+U*.74-2*A
   const harp=i=>{
      const u=T?12:i*13,h=6+i*U*2.06-A*4
      p('a',x+i*2,y+2,u,h,i*9,22,i*4,24)
      for(let j=0;j<4;j++)L('I',.7,i*(4+j*2),h+7-j*1.25,i*(4+j*1.56),22)
   }
   if(id===78&&!B)for(const i of T?[1]:[-1,1])harp(i)
   both(i=>{
     const lift=Math.max(0,i*step)*2.83+(A>0?A*4:0),footX=T?6+i*step*2:i*11
     stroke('g',1.8,i*3,21,i*9,13-lift*.52,footX,26-lift,footX+i*2,26-lift)
     L('K',1,x+i*2,y,x+i*6,y-9,x+i*11+U*2,y-7)
   })
   o(0,20,4.4,7.6,'g');o(x,y,6.2,4.8,'l')
   face(x,y,3.53,1.38)
   if(B&&id===78)both(harp)
   if(id===78&&!B)for(let j=-1;j<=1;j++)L('a3',.78,j*2,17,j*2+U,24)
   break
 }
 case 81:case 82:{
   if(!B&&!T&&!F){
    const c=id===81?'e':'v'
    o(0,24,13.8,4,c)
    for(let k=0;k<4;k++)ball(-8+5*k,22-k%2*3,5,c)
    o(0,21,10,5,c,false)
    if(id===82)for(let k=0;k<6;k++)ball(-9+4*k,12-6*Math.sin(k*2),k%2?1.5:3,'l')
    face(0,20,4,1.48,'a',id===81?'happy':'fierce');break
   }
   const c=id===81?'e':'v',u=T?-4:0,phase=U+step*.71
   const splash=F>=6&&F<=9?A*5:A*2
   const y=21-splash
   o(0,24,13.8-Math.abs(step),4,c)
   for(let k=0;k<4;k++){
     const h=y+1-k%2*3+Math.sin(phase+k)*1.81
     ball(-8+5*k+U,h,5,c)
   }
   o(u*.33,y,10,5+Math.max(0,splash*.56),c,false)
   if(id===82)for(let k=0;k<6;k++)ball(-9+4*k+U,12-6*Math.sin(k*2+phase)-splash,k%2?1.5:3,'l')
   if(B||T)for(let k=0;k<3;k++)o(2+k*3,y+Math.sin(phase+k)*2,1.4,1.03,c+'1',false)
   if(A>.61)for(let k=-1;k<=1;k++)ball(8*k,11-splash+Math.abs(k)*4,1.38,c)
   face(u,y-1,4,1.48,'a',id===81?'happy':'fierce')
   break
 }
 case 83:case 84:{
   if(!B&&!T&&!F){
     const u=(x,y,r,c)=>{
      stroke(c,4*r,x-6*r,y-6*r,x-6*r,y+3*r,x-3*r,y+6*r,x+3*r,y+6*r,x+6*r,y+3*r,x+6*r,y-6*r)
      both(i=>o(x+i*6*r,y-5*r,2.31*r,2.15*r,'s'))
     }
     if(id===83){u(0,16,1.4,'r');both(i=>eye(i*8,19,1))}
     else{u(-6,10,.85,'r');u(6,21,.85,'b');star(6,6,3);star(-7,24,3);face(-6,14,2.6,.76)}
     break
   }
   // Los polos se atraen y giran. De perfil se ve el espesor de la pieza.
   const sway=U*.15+step*.22
   const magnet=(x,y,r,c,angle)=>{
    function xy(a,b){
      return [x+(T?.54:1)*r*(Math.cos(angle)*a-Math.sin(angle)*b),y+r*(Math.sin(angle)*a+Math.cos(angle)*b)]
    }
    const pts=[[-6,-6],[-6,3],[-3,6],[3,6],[6,3],[6,-6]].flatMap(([a,b])=>xy(a,b))
    if(T)stroke('n',r*4.72,...pts.map((v,k)=>v+(k%2===0?2:0)))
    stroke(c,4*r,...pts)
    both(i=>{
      o(...xy(i*6,-5),2.31*r,2.15*r,'s')
      if(B||T)L('s1',1,...xy(i*6-1,-5),...xy(i*6+1,-5))
    })
    return xy
   }
   const power=F>=6&&F<=9?A*1.23:A*.21
   if(id===83){
    const xy=magnet(0,16-U,1.4,'r',sway+power)
    if(!B)for(const i of T?[-1]:[-1,1])eye(...xy(i*5.71,2.14),1)
    if(A>.54)L('a3',1.64,...xy(-6,-7),...xy(1,-9),...xy(-1,-5),...xy(6,-7))
   }else{
    const x=6-Math.min(2,power*2),y=10+U*1.6
    const red=()=>magnet(-x,y,.85,'r',sway+power)
    const blue=()=>magnet(x,31-y,.85,'b',-sway-power)
    if(B){blue();red()}else{red();blue()}
    star(6,6+U,3+A);star(-7,24-U,3+A)
    face(-x,y+4,2.6,.76)
   }
   break
 }
 case 85:case 86:case 95:case 96:{
   if(!B&&!T&&!F){
     const c='s'
     if(id===95)ball(0,18,10,'s')
     else p(c,-12,21,-8,9,0,5,8,8,12,20,7,27,-8,27)
     if(id===85)gem(0,10,4.42,'b')
     if(id===86){o(0,15,9.1,8.4,'d');for(let j=0;j<5;j++)gem(j*3-6,14-Math.sin(j)*3,2.85,['v','b','p','t','a'][j])}
     if(id===96){L('n0',1.5,-10,21,-5,19,-1,22,4,18,10,21);L('n0',.78,-3,7,0,11,-1,14)}
     face(0,id===86?22:17,4.42,1.24,'a',id===96?'fierce':'plain');break
   }
   const rock=id>=95
   const tilt=(step*.18+U*.05)+(rock&&run?(F-10)*-.85:A*.23)
   const c=Math.cos(tilt),v=Math.sin(tilt)
   const xy=(x,y)=>[x*c-(y-17)*v,17+x*v+(y-17)*c]
   const strike=F>=6&&F<=9?A*2.41:A*.7
   const x=T?-5:0
   if(id===95)ball(0,18,10,'s')
   else p('s',...xy(-12,21),...xy(-8,9),...xy(0,5),...xy(8,8),...xy(12,20),...xy(7,27),...xy(-8,27))
   if(B||T){
     const i=B?-1:1
     q('s1',...xy(6*i,10),...xy(10*i,20),...xy(6*i,25),...xy(1*i,23))
     L('s3',1.55,...xy(3,12),...xy(5,15))
     if(B)L('s1',1,...xy(-5,18),...xy(-2,21),...xy(-6,25))
   }
   if(id===85&&!B)gem(...xy(x,10-strike),4.42+strike*.51,'b')
   if(id===86&&!B){
     o(...xy(x,15),T?6.2:9.1,8.4,'d')
     for(let j=0;j<5;j++)gem(...xy(x+(j-2)*(T?2:3),14-Math.sin(j)*3-strike),2.85,['v','b','p','t','a'][j])
   }
   if(id===96&&!B){
      const lip=[...xy(-10,21),...xy(-5,19),...xy(-1,22),...xy(4,18),...xy(10,21)]
      L('n0',1.5+Math.max(strike,0),...lip)
      L('n0',.78,...xy(-3,7),...xy(0,11),...xy(-1,14))
   }
   if(!B){
     for(const i of T?[-1]:[-1,1]){
       const ex=x*.63+i*4.42
       eye(...xy(ex,id===86?22:17),1.24,'a')
       if(id===96)L('I',1.48,...xy(ex-i*1.61,15.84),...xy(ex+i*2.11,14.52))
     }
   }
   if(strike>1.1)both(i=>{
     if(rock)gem(i*11,22-strike*2,2.53,'s')
     else gem(i*10,8-strike,2.53,i>0?'b':'v')
   })
   break
 }
 case 87:case 88:case 99:case 100:{
   const wolf=id>=99,c=wolf?'n':'d',big=id%2===0
   const stretch=F>=6&&F<=9?A*3:A
   const x=T?-5:step*.52,y=14-U*.63-stretch+(down?3:0)
   const tail=()=>{
     const root=B?0:3,t=B?U*4+5:13,h=(B?17:14)+U*2.27+step*1.51
     if(wolf){leaf(root,23,t,h,c,4.18);leaf(root+2,21,t+1,h-1,'i',2.32)}
     else stroke('d',2,root,24,t-3,25,t,h+1,t-2,h-3)
   }
   if(!B)tail()
   if(big){
    for(let j=1;j>=0;j--)both(i=>{
      const d=step*i*(j?-1:1),X=(T?(j?4:6):(j?5:3))*i,Y=27-2*Math.max(d,0)-(!T&&j?2:0)
      stroke(c,3.1,X,20,X+i+d,24,X+(T?2*i-2+d*1.61:0),Y)
      if(!j)o(X,19,4.3,5.2,c)
    })
    o(T?2:0,19,T?9:6.5,5.51,c)
    if(wolf&&T)for(let j=0;j<5;j++)leaf(x+1,y-3+j,x+10,y-5+j*3,'i',3.14)
    if(wolf&&!T&&!B)for(let j=-3;j<=3;j++)leaf(x+j,y,x+j*3.2,y+10-Math.abs(j)*2+U*.6,'i',2.35)
   }else{paws(3,29,c);o(0,22,5.52,5.3,c)}
   ears(x,y-3,5.56,9,c,wolf?'i':'d')
   o(x,y,7.62,6.25,c)
   if(B){
     if(wolf){
       for(let j=-2;j<=2;j++)leaf(j*3.24,y,j*4.47,24-Math.abs(j)*2.15+U,'i',2.9)
     }
     if(big)o(0,22,7.44,3.69,c)
     tail()
   }
   else{
    if(wolf){
     o(x+s*3,y+2.21,4,2.33,'i',false)
     o(x+s*5,y+1.66,1.46,.94,'I',false)
    }
    const eyes=T?[-1]:[-1,1]
    for(const i of eyes){
     const u=x+i*3.74
     if(shut)L('s3',1.13,u-1.53,y,u+1.53,y)
     else{o(u,y,1.93,1.19,'a',false);D(u,y,.62,'I')}
    }
    if(T)o(x-7,y+2,1.82,1.25,'n')
    if(stretch>1.5)o(x+s*4,y+3,1.67,1.31,'r0')
   }
   break
 }
 case 89:case 90:{
   if(!B&&!T&&!F){
     const c=id===89?'r':'b'
     if(id===89)stroke('e',3,0,14,0,28)
     else {o(0,27,10.3,2,'a');stroke('m',8,0,13,0,25);both(i=>o(4*i,16+i,1.8,4.2,'m'))}
     flame(0,13,6,c);face(0,11,3);break
   }
   const c=id===89?'r':'b'
   const sway=U*1.46+step*.82,root=T?-2:0,x=root+sway,y=13-U*.64-A
   if(id===89)stroke('e',3,x,y,root,28)
   else {
    o(0,27,T?7:10.3,2,'a')
    stroke('m',8,x,y,root,25)
    for(const i of T?[1]:[-1,1])o(x+i*4,y+3+i+U,1.8,4.2+U,'m')
   }
   const r=6+.43*U+A*1.1
   flame(x,y,r,c)
   if(B)flame(x*.63,y-.39,r*.54,id===89?'a':'i')
   else face(x,y-2,3)
   if(A>.61)both(i=>flame(x+i*8,18-U*4,2.64,c))
   break
 }
 case 91:case 92:{
   if(!B&&!T&&!F){
     curl(6,11,7,'e');both(i=>ball(-3+i*7,15,3.73,'c'))
     paws(4,29,'e');o(-1,22,6.2,5.86,'e')
     if(id===92)for(let j=0;j<7;j++)leaf(j-5,18,j*3-11,25-j%2*3,'g',2.1)
     ball(-3,15,7.4,'e');o(-3,16,5.84,4.89,'c',false)
     face(-3,15,3,1);if(id===92)crown(-3,9,1.19,'g');break
   }
   // La cola equilibra las manos en la parte alta del salto.
   const x=T?-5:B?0:-3,y=15+U*.61-A*2.33
   const tail=()=>curl((B?3:6)+U*.72,11+U*2.57,7+A*.51,'e')
   if(!B)tail()
   both(i=>ball(x+i*7,y,3.73,'c'))
   paws(4,29,'e');o(-1,22,6.2,5.86,'e')
   if(id===92)for(let j=0;j<7;j++)leaf(j-5,y+3,j*3-11,25-j%2*3+U,'g',2.1)
   for(const i of T?[1]:[-1,1]){
     const h=22+i*step*2-A*9
     if(A||moving||T)stroke('e',2.34,x+i*4,19,x+i*8,h)
   }
   ball(x,y,7.4,'e')
   if(!B)o(x+s*2,y+1,5.84,4.89,'c',false)
   else tail()
   face(x,y,3,1)
   if(id===92)crown(x,y-6,1.19,'g')
   break
 }
 case 93:case 94:{
   if(!B&&!T&&!F){
     if(id===94)for(let j=0;j<8;j++)ball(Math.cos(j*.79)*9,15+Math.sin(j*.79)*9,4.21,['p','v','b','t'][j%4])
     const y=16
     ball(0,y,9,'b')
     o(1,y-1,6,5,'i',false);D(-4,y-5,1.6,'W');face(0,y,3.74,1.12)
     if(id===93)ball(8,5,2,'i')
     break
   }
   const y=16-U*1.31,x=s*3.66
   const w=(moving?F%4*.79:U*.26)+A*.65
   const ring=j=>{
    const r=9+A*2.41
    ball(Math.cos(j*.79+w)*r,15+Math.sin(j*.79+w)*r,4.21,['p','v','b','t'][j%4])
   }
   if(id===94&&!B)for(let j=0;j<8;j++)ring(j)
   o(0,y,9+U*.43,9-U*.42,'b')
   if(!B){
    o(x+1,y-1,6,5,'i',false)
    D(x-4,y-5,1.6,'W')
    face(x,y,3.74,1.12)
    if(T&&A)o(x-5,y+3,1.35,1.46,'p')
   }else{
    o(2,y-3,4,2.15,'i',false)
    if(id===94)for(let j=0;j<8;j++)ring(j)
   }
   if(id===93)ball((B?-8:8)+U,5+U,2+A,'i')
   if(A>.58)both(i=>ball(x+i*7,y-9-A*3,2.46,'i'))
   break
 }
 case 97:case 98:{
   if(!B&&!T&&!F){
     const c=id===97?'e':'v'
     paws(4,29,'a')
     o(0,20,9.4,7.75,c)
     both(i=>{leaf(i*8,14,i*11,25,c,3.23);ball(i*4.63,14,5.75,'m');ball(i*4.63,14,4,'a');eye(i*4.63,14,1.75,'n')})
     leaf(0,15,0,21,'a',2.47)
     if(id===98){both(i=>leaf(0,12,i*13,3,'i',2.8));gem(0,7,2.32,'a')}
     break
   }
   const c=id===97?'e':'v'
   const x=T?-2.6:0,y=14+U*.51-A*1.53
   paws(4,29,'a')
   o(0,20,9.4,7.75,c)
   for(const i of T?[1]:[-1,1]){
    const spread=run?U*5+A*3:U*1.71+A*8
    leaf(i*8,14,i*(11+A*3),25-spread,c,3.23)
   }
   if(B){
     o(0,y,8.58,5.72,c)
     both(i=>leaf(i*6,y-1,i*3,y+6,c,2.24))
     leaf(0,20,-U*2,28,c,3.42)
   }else{
    for(const i of T?[-1]:[-1,1]){
     const u=x+4.63*i
     ball(u,y,5.75,'m');ball(u,y,4,'a');eye(u,y,1.75,'n')
    }
    leaf(x+s*6,y+1,x+s*10.91,y+(T?4:7),'a',T?1.71:2.47)
   }
   if(id===98){
    for(const i of T?[-1]:[-1,1])leaf(x,y-2,x+i*(T?11:13),y-11+U,'i',2.8)
    if(!B)gem(x,y-7,2.32,'a')
   }
   break
 }
 case 101:{
   if(!B&&!T&&!F){
     paws(4,29,'a',2.58)
     o(0,20,7.42,7.11,'m')
     o(0,12,13.2,7.85,'v');o(0,16,12.26,2.3,'v1',false)
     for(let k=0;k<4;k++)D(-8+k*5.4,11-k%2*3,1.68,'m')
     face(0,21,3.6,1.24);break
   }
   const x=s*2+U*.87,y=12+U*.54-3.2*A
   paws(4,29,'a',2.58)
   o(0,20,7.42,7.11,'m')
   o(x,y,T?10.6:13.2,7.85+A,'v')
   o(x,y+4,T?10:12.26,2.3,'v1',false)
   for(let k=0;k<4;k++)D(x-8+k*5.4,y-1-k%2*3,1.68,'m')
   if(B){
     both(i=>leaf(i*6,22,i*10,26-A,'a',1.95))
     o(0,24,1.76,1.27,'c',false)
   }else face(s*2,21,3.6,1.24)
   if(A>.57)for(let j=0;j<5;j++)ball(x-10+j*5,5+j%2*2-U*2,1.36,'m')
   break
 }
 case 102:{
   if(!B&&!T&&!F){
     const c='m'
     paws(4,28,'n')
     cloud(0,16,8,c)
     both(i=>curl(i*8,11,4,'a'))
     o(0,17,6.18,4.7,'v')
     face(0,16,3.05,1.2,'a','happy');break
   }
   const x=T?-5:0,y=16+U*.73-A*2
   paws(T?5:4,28,'n')
   if(T)paws(2.46,27,'n')
   cloud(0,y,8+A*.73,'m')
   const horns=()=>both(i=>curl(x+i*8,y-5+U*i,4,'a'))
   if(B){
     horns()
     cloud(0,y-1,6.51,'m')
     ball(U*2,y+6,3.07,'i')
   }else{
     if(T)curl(x+6,y-5+U,4,'a')
     else horns()
     o(x,y+1,6.18,4.7,'v')
     face(x,y,3.05,1.2,'a','happy')
     if(T)leaf(x+1,y-4,6,y,'i',2.14)
   }
   if(A>.51)both(i=>cloud(i*9,20-6*A,2.86,'i'))
   break
 }
 case 113:{
   // La onda avanza desde las branquias a la punta rosada.
   const x=T?-9:B?5:-6,y=13+U-(T?1:0)+A*.6
   const bend=U*1.8+A*2.3,tail=22+U+step*1.7
   const spine=B?[6,y+3,4,22+U,-2,23,-7,14-bend,-11,15,-13,tail]:
     [x-1,19,-3,24+U,2,22,7,14-bend,11,15,13,tail]
   const d=B?-1:1
   leaf(12*d,tail-2,(14-.9*U)*d,tail+3+U,'p')
   stroke('n',4.5,...spine)
   L('i3',1,(T?-9:-6)*d,20,-3*d,25+U,3*d,22,7*d,14-bend,11*d,15)
   if(!down)q(A>.5?'W':'a3',-4*d,20,6*d,12-bend,4*d,18,12*d,11-bend,2*d,23,3*d,17)
   if(A>.5)L('a3',1,4*d,11,7*d,6,7*d,9,11*d,4)
   if(B){o(5,y+3,4.84,6,'n');leaf(5,y,6+U,y+6,'b',2.7)}
   else {o(x,y+3,T?5.9:4.84,6,'n');face(x,y+3,2.22,1.1,'a','fierce')}
   break
 }
 case 120:{
   const coil=Math.max(0,A-.15)*6,phase=moving?(F-2)%4*Math.PI/2:U*.7
   // Los seis pares de patas siguen una onda desfasada.
   const nodes=Array.from({length:6},(_,j)=>{
     const a=j*1.55+phase, lift=coil*(1-j/5)
     return [(B?-1:1)*(10-j*3.6-lift*.95+step*Math.sin(a)),
       18+Math.sin(a)*(3+step*.25)-lift*2+(down?3:0)+(T?j*.63-1:0)]
   })
   for(const j of B?[5,4,3,2,1,0]:[0,1,2,3,4,5]){
     const [x,y]=nodes[j]
     both(i=>{
       const d=Math.sin(j*1.75+phase)*i*(moving?2.6:U)
       L('K',1.3,x,y,x+i*2+d*.55,y+5,x+i*2.5+d,y+7-Math.max(0,d))
     })
     ball(x,y,j===5?5:3.67,j%2?'v':'a')
     if(T||B)L('v3',.77,x-1,y-2,x+1.5,y-1.5)
   }
   const [hx,hy]=nodes[5],root=B||T||F?hy-2:12
   both(i=>leaf(hx,root,hx+i*(5+U)+(T?-1:0),root-6+i*U+A*2,'v'))
   if(B)leaf(nodes[0][0],nodes[0][1],nodes[0][0]-2-U,13,'v',1.7)
   else face(hx,F||T?hy-.4:15,2.6,1)
   break
 }
 case 125:{
   const flap=U*3-A*4+step*1.8, x=T?-7:0,y=T?14:13
   function wing(i,j){
     const X=T?7+4*j+flap*.4:14*i,Y=T?(j?13:5)+flap:(j?26:5)+flap*(j?-1:1)
     leaf(T?-2:i,16,X,Y,'t',2.29)
     L('m2',.84,T?-1:i*2,16,T?X-1:i*12,Y+(j?-2:2))
   }
   both(i=>{
     if(!T){wing(i,0);wing(i,1)}
     else if(i<0){leaf(-3,16,1+flap,2,'i',2);leaf(-3,16,7,21+flap,'i',2)}
     leaf(x+i*2,y-1,x+i*6+U,y-12+i*U,'t',1)
   })
   if(T){stroke('n',4,-5,16,1,18,10,20+flap*.45);wing(1,0);wing(1,1)}
   else o(0,20,2.58,8.46,'n')
   o(x,y,4.8,4,'t')
   if(B){for(let j=0;j<4;j++)L('t3',1,-1.5,18+j*2.5,1.5,18+j*2.5);o(0,12,3,1.8,'t1',false)}
   else face(x,y,2.74,1,'a','plain')
   break
 }
 case 136:{
   const x=T?-3:0,z=down?2.2:0
   if(T)both(i=>stroke('e1',3,-3+i*3,21,-2+i*4+step*i*2.1,26-Math.max(0,step*i)))
   paws(T?4:5,29,'e',3.65,T?-2:0)
   function arm(i){
     const d=i*step,X=i*(T?4:11)+(T?d*3:i*A),Y=19+d*2.3-A*7
     if(T||step)stroke('e1',2.7,i*(T?3:10),11+z,X,Y)
     o(i*(T?3:10),11+z,3.5,4.37,'e')
     o(X,Y,3.42,5.17,'e');gem(X,Y,1.87,'a')
   }
   if(T)arm(-1);else both(arm)
   p('e',x-8,5+z,x+8,5+z,x+8,20,x+5,24,x-5,24,x-8,20)
   cloud(x-3+U*.45,5+z,4,'g');cloud(x+5-U*.3,4+z,3,'l')
   if(B){
     p('e0',-6,10,6,10,5,20,-5,20)
     for(let j=0;j<3;j++)L('e3',.9,-4,12+j*3,4,12+j*3)
     leaf(-3,7,-4+U,16,'g',1.7)
   }else{
     o(x+(T?-2:0),14+z,T?5:7,4,'n')
     face(x,13+z,4,1.59,'a','fierce')
     gem(x+(T?-4:0),21,2+Math.max(A,0)*.7,'t')
   }
   if(T)arm(1)
   break
 }
 case 124:{
   const x=T?-6:B?1:-3,y=13-U*.6+A
   const paddle=()=>leaf(-2,25,T?13:12-step,8+U*3+step*2+6*A,'e',5.1)
   if(!B)paddle()
   animal('e',x,y)
   both(i=>ball(x+i*4.5,y-4+i*U*.55,2.54,'e'))
   if(B){
     paddle();L('e1',1,1,22,7,17+U*2+step)
   }else{
     L('W',2.3,x+(T?-5:0),y+4,x+(T?-5:0),y+6)
     const h=25-6*A+step
     stroke('e',3,-12,h,5,h-3+U*2)
     if(A>.1||T)both(i=>ball(-3+i*4,h-1+i*U,1.85,'e'))
   }
   break
 }
 case 115:{
   const X=T?6:U*1.5,Y=6+U*2-3*A
   const tail=()=>{
     stroke('v',3.42,T?5:0,22,T?11:0,10+U,T?11:3,4+U,X,Y)
     gem(X,Y+2,2.1,'p')
   }
   if(!B)tail()
   both(i=>{
     for(let j=0;j<3;j++){
       const d=i*step*(j%2?-1:1)
       L('K',1.4,i*3,19,i*(11-j)+d,20+j*2,i*(12-j)+d,23+j*2-Math.max(0,d*2))
     }
   })
   function claw(i){
     const x=T?-9+3*i:i*(10-A),y=(T?18:15)+step*i-3*A+U*i,g=2-(A>0?A:0)
     stroke('v',2.89,i*3,19,x,y)
     p('v',x-g*2,y,x-g*2,y-5-g,x,y-3,x+g*2,y-7-g,x+g*2,y,x,y+3)
   }
   if(T)claw(-1);else both(claw)
   o(0,20,7.6,5.73,'v')
   if(B)tail()
   else if(T){claw(1);eye(-6,16.4,1.19,'a')}
   else {
     o(0,19,7.3,5.4,'v')
     both(i=>{
       o(i*3.4,18,2.36,2.83,'v3',false)
       eye(i*3.4,18,1.44,'a')
       leaf(i*2,22,i,25,'m',1)
     })
   }
   break
 }
 case 133:{
   const x=T?-5:0,y=15+U*.6+A
   function rings(){
     for(let j=0;j<6;j++)ball((B?0:5)+Math.sin(j*.59+U*.5+A)*5+step*j*.4,23-j*3+U*j*.3,3.48,j%2?'n':'s')
   }
   if(!B)rings()
   animal('s',x,y,8)
   if(B)rings()
   else {
     o(x+(T?-2:0),y,T?5.6:7,2.6,'d')
     o(x+s*4,y+2.5,3.6,2.1,'c',false)
     face(x,y,3.83,1,'a','nose')
     o(x+s*5,y+2,1.52,.91,'I',false)
     if(A>.1){stroke('s',3.4,-3,22,-6-A*5,24-A*5);ball(-6-A*5,24-A*5,2,'a')}
   }
   break
 }
 case 144:{
   const swell=A*1.9+.57*U+(down?-1:0),R=9.83+swell
   for(let j=0;j<12;j++){
     const a=j*Math.PI/6+U*.12+step*.17
     const dx=Math.sin(a),dy=Math.cos(a)
     leaf(dx*6,16+dy*6,dx*(14+swell),16+dy*(13+swell),'b',2.51)
   }
   ball(0,16,R,'b')
   if(B){both(i=>leaf(0,16,i*(4+U),21+swell,'t',2.7));leaf(0,16,U*2,7-swell,'b',2.4)}
   else {
     o(T?-3:0,19,T?5.6:7,5.84+swell*.5,'a',false)
     if(T){leaf(1,17,9,14+3*U,'t',2.7);eye(-6,15,1.35);o(-9-swell,19,1.8,1.28,'p')}
     else face(0,17)
   }
   break
 }
 case 106:{
   const x=T?-5:0,y=12+.65*U+A
   function limb(i){
     const d=i*step,heel=i*11+d,z=26-Math.max(d,0)*2
     stroke('g',1.8,i*3,21,i*9,13+d,heel,z,heel+i*2,z)
     L('K',1,x+i*2,y,x+i*6+U,3+i*U,x+i*11+U,5+i*U)
     const X=T?-8+i*3:i*11,h=21+d*2-A*3
     if(T)stroke('g',2,-3,17,X,h)
     leaf(X,h,T?-13+2*i:i*(14-6*A),7+U*i+4*A,'l',2)
   }
   if(T)limb(-1);else both(limb)
   o(0,20,T?6:4.4,7.6,'g')
   if(B)both(i=>leaf(0,15,i*3+U,25+step*i,'l',2))
   o(x,y,6.2,4.8,'l');face(x,y,3.53,1.38)
   if(T){limb(1);eye(x-3.53,y,1.38)}
   break
 }
 case 130:{
   const k=step*.7+U*.36,z=A*1.5
   const left=T?-9:-12,right=T?10:12
   p('e',left+k,21,-8,9,T?4:0,5,8,8,right+k,20,7-step,27,-8-step,27)
   if(B)q('e1',-10,20,-3,18,3,24,10,19,7,26,-8,26)
   for(let j=0;j<6;j++){
     const tier=Math.abs(j-2.5)
     const y=T||B?11-Math.sin(j+U*.36)*3:6+tier*1.3+U*.44
     cloud(j*(T?2.2:3)-(T?4:7.5)+k,y-z,2+j%2,j%2?'g':'l')
   }
   for(let j=0;j<8;j++)D(-7+j*2+k,22+Math.sin(j+U*.3)*2,.78,j%2?'g':'l')
   if(B||T)for(let j=0;j<3;j++)leaf(3,11,3+j*2+U,13+2*j+z,'g',1.6)
   if(A>.3)flower(1,8-z,A*2)
   if(T)eye(-6.42,17,1.37,'a')
   else if(!B){
     both(i=>{
       o(i*4.3,17,3.11,3.72,'c',false)
       eye(i*4.3,17,1.62,'a')
     })
     L('e0',1.28,-2,20,0,21,2,20)
   }
   break
 }
 case 135:{
   const x=T?-4:0, flap=1+U*4+step*2-3*A
   if(T)fan(-2,15,1,'i',flap-4,.96)
   else both(i=>fan(0,15,i,'i',flap,.96))
   p('b',x-6,19,x+U*2+(T?4:0),3,x+6,19)
   ball(x,19,7,'b')
   if(!B)o(x+1,18,6,5,'i',false)
   D(x-4,14,1.6,'W')
   face(x,19,3.74,1.12)
   if(T)fan(0,16,1,'i',flap+2,.96)
   if(B)leaf(0,21,U,14,'b',1.8)
   break
 }
 case 123:case 131:case 137:{
   const big=id===131,c=big?'i':'m',x=T?-3:0
   if(big){
     if(T||B||F)both(i=>stroke('b1',2.4,x+i*2,18,i*4+(T?step*i*2.1:0),26-Math.max(0,i*step)*1.9))
     paws(4,28,'n')
   }
   else {leaf(0,16,-6+U*2,28-step,'g',2.2);leaf(0,17,8+U,25+step,'l',2)}
   if(id===123)for(let k=0;k<14;k++){
     const a=k*.449+U*.13+step*.2,X=Math.sin(a)*(T?10:13)+U,Y=15+Math.cos(a)*(13+A)
     L('c',1,x,16,X,Y);D(X,Y,1.34,'W')
   }
   const fist=i=>{
     const X=T?i*3-3-A*4:i*(9-3*A),Y=21+i*step*2-A*(i>0?7:3)+U*i
     ball(X,Y,4.48,'b');L('n',1.46,X,Y-2,X,Y+1)
   }
   if(big&&T){stroke('b1',3.5,x,18,-3+3-A*4,21+step*2-A*7+U);fist(-1)}
   cloud(x,16,id===123?6:8,c)
   if(big){if(T)fist(1);else both(fist)}
   if(id===137)flower((T?-3:4)+U*2,9+U+step,2.39+.4*A)
   if(big&&!B)o(x+(T?-2:0),17,6.18,4.7,'v')
   if(B){leaf(-2,18,U*2,10,c,2);leaf(2,18,U+5,12,c,2)}
   face(x,16,3.05,1.2,'a',big?'fierce':'happy')
   break
 }
 case 103:case 134:{
   const roll=id===134,x=roll&&T?6:T?-2:0
   const a=U*.36+step*.8+A*1.4,h=18+U*.6
   const boulder=(cx,cy,r)=>{
     ball(cx,cy,r,'e')
     L('e1',1.6,cx+Math.cos(a)*3,cy+Math.sin(a)*3,cx+Math.cos(a+.65)*6,cy+Math.sin(a+.65)*6)
     D(cx-2,cy-3,1.1,'c3')
   }
   if(roll&&T)boulder(-6,h,8.44)
   if(roll&&B)boulder(step,9+U,7.3)
   for(let k=0;k<3;k++)both(i=>{
     const d=i*step*(k%2?-1:1)
     L('K',1.67,x,18+k*3,x+i*(roll?7:11)+d,16+k*4-Math.max(0,d*2)-U*i)
   })
   const head=()=>{
     if(!roll)both(i=>stroke('s',2.73,x,13,x,7+U*.6,x+i*4+(T?-3:0),5+U,x+i*4+(T?-4:0),2+U+4*A))
     o(x+(T?-3:0),13+U,6.32,4.3,'d');face(x+(T?-3:0),13+U,3.03,1.15,'a','plain')
   }
   if(B)head()
   o(x,20,roll?6:9,8.71,'n')
   L('s',1.26,x,16,x+U,28)
   if(B)both(i=>leaf(x,15,x+i*(roll?4:7),23+i*U,'n',2))
   else head()
   if(roll&&!T&&!B){
     boulder(step,22+U-A*4,6.66)
     both(i=>stroke('s',1.6,i*5,15,i*7,20+U-A*4))
   }
   break
 }
 case 104:case 129:{
   const blue=id===104,x=T?-3:0,v=U+step*.5
   if(blue){
     flame(x+v*1.6,15,7+.7*A,'b')
     both(i=>leaf(x,18,x+7*i+v*2,27+i*v+2*A,'v'))
   }else for(let j=0;j<5;j++)o(Math.cos(j*2+v*.43)*3+(T?j:0),10+j*3,8+Math.sin(j+v*.38)*4,3.4+A*.6,'i')
   cloud(x,17,blue?5.68:6.93,blue?'v':'i')
   if(B)cloud(v*2,17+v,3.7,blue?'b':'i')
   else face(x,16,4,1.25,'I','plain')
   break
 }
 case 105:{
   const swing=U*1.7+step*.9+A*2.8,shell=T?8:11
   ball(-swing*.5,6,3,'a')
   ball(swing*1.6,24-Math.abs(swing)*.48,3.28,'e')
   p('a',-shell+swing,22,-7+swing*.4,17,-6,10,-swing*.5,6,6,10,7+swing*.4,17,shell+swing,22)
   L('e',1.9,-shell+2+swing,21,shell-2+swing,21)
   if(B){L('a3',1.2,-4,12,4,12);gem(swing*.4,16,2.1,'e')}
   else face((T?-1:0)+swing*.3,15,3.7,1.23)
   break
 }
 case 107:{
   const x=T?-9:step*.6,y=21+U*.6-A*3
   paws(6,28,'g',3.44)
   if(B){ball(x,y-3,5.81,'t');leaf(-3,22,-5+U,28,'t',1.7)}
   o(0,18,11.21,7.94,'e')
   if(T||B)both(i=>L('e1',1.3,i*4,17,i*7,22,i*4,24))
   o(0,12,10.65,5.47,'g');o(0,12,9.25,4.1,'b')
   const l=2+U*1.7+step
   o(l,11,4.86,2.34,'l');flower(l+1,9-A*2,1.59+.49*A)
   if(!B){ball(x,y,5.81,'t');face(x,y,3.19)}
   break
 }
 case 108:{
   const a=.67+(moving?((F-2)%4)*(run?.7854:.3927):U*.35+A*.84)
   const w=T?5:7,x=T?-6:0
   p('c',-w+step,28,-4,12,4,12,w-step,28)
   if(T||B){o(0,12,5,3.8,'e');L('e',2,-6,11,5,11)}
   for(let j=0;j<4;j++){
     const u=Math.cos(a+j*1.57),v=Math.sin(a+j*1.57)
     leaf(x,11,x+u*(T?6:14),11+v*11,j%2?'b':'r',T?2:3.41)
   }
   ball(x,11,3.63,'a')
   if(B){gem(0,11,2.1,'e');p('e',-2,27,-2,21,2,21,2,27)}
   else face(T?-1:0,22,3,1.25)
   break
 }
 case 109:{
   for(let j=0;j<3;j++){
     const x=(2-j)*U*.86+step*(j-1),y=6+j*9-Math.max(0,A)*(2-j)*1.2
     const w=T?8:11,c=['e','s','t'][j],v=step*.6+U*.36*(1-j)
     p(c,x-w,y-4-v,x+w,y-4+v,x+w-1,y+4+v,x-w+1,y+4-v)
     if(B){
       L(c+'0',1.2,x-6,y-1,x,y+2,x+6,y-1)
       L(c+'4',.84,x-4,y-2,x,y,x+4,y-2)
     }else{
       face(x,y-.5,5.3,1.17,'a',['nap','fierce','happy'][j])
       gem(x+(T?-2:0),y-1,1.74,'a')
     }
   }
   break
 }
 case 110:case 119:{
   const ink=id===110,c=ink?'d':'p',x=T?-3:0,h=U*.8+A
   for(let i=-2;i<=2;i++){
     const wave=Math.cos(i*1.8)*(2*U+step*2)+2*A
     stroke(c,1.75,i*2,15,i*4-wave*.55,22+h,i*4+2+wave,26-Math.abs(i)*1.5-wave*.38)
   }
   if(ink){
     o(-7+U,26,6.21+2*A,1.37,'d')
     if(A>.3)stroke('d',1.9,-9,26,-12,24,-7,22)
     gem(x+U,11+h,7.46,'v')
   }else o(x,13+h,10-U*.62,8.61+A,c)
   o(x,16+h,T?8:9.84,4.42,c)
   if(B)both(i=>L(ink?'v2':'p3',1.2,i*2,13+h,i*5+U,17+h))
   else face(x,15+h,4.5,1.27,'a','plain')
   break
 }
 case 111:{
   const x=T?-3:0,z=step+U*.7,w=T?7:14,h=4*A
   stroke('e',2.35,x,13,step*1.6,28)
   stroke('e',2,-w,16-z-h,x,16,w,16+z-h)
   p('r',x-10,15-z-h,x+10,15+z-h,x+9,18+z-h,x+4,18,x+7+z,23,-1+x,21,x-8+z,24,x-4,18,x-9,18-z-h)
   ball(x,11,6.07,'c')
   p('a',x-13,9-z,x-6,6,x-3,2,x+5,3,x+7,7,x+13,9+z)
   if(B){L('e',1.2,-5,12,4,12);leaf(1,12,5+z,18,'a',1.4);L('c',1.2,-5,17,4,19+U)}
   else face(x,12,3.47,.88)
   break
 }
 case 112:{
   const x=T?-6:-4,y=17+step*.63+U*.5
   if(!B)curl(8,15+U,4,'p')
   paws(5,28,'p')
   o(0,18,11.45,8.05,'p')
   L('I',1.82,-3,11,4,11)
   const Y=6+3*A+U*.86
   if(!T&&!B&&F===0)ball(0,Y,2.97,'a')
   else o(U,Y,Math.max(1,2.97-1.4*Math.abs(U)),2.97,'a')
   if(B){both(i=>leaf(3*i,13,i*6+U,8,'p',2));curl(1+step,18+U,4.4,'p')}
   else{
     ears(x,y,4,9,'p','e');face(x,y,3.96,1.12,'I','plain')
     const z=x+(T?-4:0)
     o(z,y+4,4.42,2.47,'p')
     both(i=>D(z+i*1.41,y+4,.81,'K'))
   }
   break
 }
 case 114:{
   const x=T?-3:0,y=10+U*.74,z=U*2+step*2
   both(i=>stroke('e',1.5,i*7,20,i*(T?10:13),16+i*z-4*A))
   o(0,21,10.37,7.37,'i');ball(x,y,7.04,'i')
   L('r',2.37,-7,16,7,16,11+step,20+z-A*3)
   if(B)L('r',2.37,6,16,3+U,23)
   else{
     face(x,y,3.64,1.04,'I','plain')
     ball(x+(T?-7:0),y+2,1.52,'n')
     D(T?-7:0,20,1,'n');D(T?-6:0,24,1,'n')
   }
   break
 }
 case 116:{
   const x=T?-7:B?1:-5,y=20+U
   for(let j=0;j<3;j++){
     const tip=B?5*(j-1):3+5*j
     leaf(x+1,y,tip+U*1.4-step,1+j*4+step*2+U-A*3,['r','p','a'][j],3.15)
   }
   ball(x,y,7.73,'a')
   if(B)star(x,y,3.6,'a4')
   else face(x,y,3.3)
   star(8+step,18+U*3,2+A*1.8)
   break
 }
 case 117:{
   const flap=U*3.5+step*1.6+A*2,x=T?-2:B?5:0
   // El pliegue central queda fijo mientras se abren las dos alas.
   if(B)p('i',-8,10,3,16,4,6,9,5,12,9,7,8,7,19,0,23)
   else p('i',-13+x,12+U,-8+x,7+U,-6+x,7+U,-4,16,13,9+step,4,21,-5,20,-8+x,10+U)
   const u=T?2:B?-11:-3,v=T?13:B?9:11
   p('m',-4,17,u,2+flap,1,14,v,4+flap*.7,6,18,0,23)
   q('p',u,3+flap,0,17,-4,18)
   if(B)q('i',-4,17,0,22,8,11+U)
   else eye(-8+x,9+U,.76)
   break
 }
 case 118:{
   const tuck=Math.max(0,A),roll=step*.3+U*.18+(T?-2.1:2.1)*tuck
   if(tuck<.7)paws(4,28,'e')
   ball(0,17,10.37,'s')
   for(let i=-2;i<=2;i++){
     const co=Math.cos(roll),si=Math.sin(roll)
     L('n',1.7,i*4*co+6*si,17+i*4*si-6*co,i*3*co-5*si,17+i*3*si+5*co)
   }
   if(T&&tuck>.6)o(-3,17,2.2,2.9,'s2')
   if(B)leaf(0,20,3*U,28-4*tuck,'e',2.8)
   else if(tuck<.75){
     const x=T?-8+tuck*4:step*.39,y=22+U-tuck*3
     o(x,y,T?6.82:5.4,4.12,'c')
     for(const i of T?[-1]:[-1,1])eye(x+i*2.58,y-1,1)
     D(x+s*6,y+1,1.69,'K')
   }
   break
 }
 case 121:{
   const x=T?-5:0,y=18+.67*U+step*.32
   const radius=4.81+U*.84+A*1.55,dx=(T?7:B?-5:2)+step,dy=(T?13:8)+U*2-A*2
   cloud(T?-1:0,21,8.54,'c')
   if(!B){o(x,y,8.43,6.09,'v');face(x,y,3.43,1.24,'I','nap')}
   else {cloud(0,18+U,6,'c');curl(-4,19,3.8,'v')}
   ball(dx,dy,radius,'i');D(dx-1,dy-2,1.59,'W')
   if(A>.4)star(dx,dy,3,'v3')
   break
 }
 case 122:{
   const x=T?-5:0
   function wing(i){
     const w=T?1:i,h=4+U*2+i*step-A*4
     p('s',w,19,w*13,h,w*12,15+U,w*9,22,w*5,22)
     if(B||T)L('s1',1,w*4,18,w*10,h+6)
   }
   if(B||T)wing(-1);else both(wing)
   animal('s',x,13+U*.6,6.12,'n','fierce')
   if(B){wing(-1);wing(1)}
   else {gem(T?-5:0,21,2.3+.52*A,'v');if(T)wing(1)}
   break
 }
 case 126:{
   const x=T?-6:0,y=18+U-4*A,w=T?7:10
   p('e',-w+step,28,-w,12,0,4,w,12,w+step,28)
   p('r',-14,12+U,0,1,14,12-U,10,12,0,6,-10,12)
   if(B){
     o(0,18,6,6,'c')
     L('K',1.5,0,18,Math.sin(U)*4,18-Math.cos(U)*4)
     L('e',1.5,0,18,3+step,18+U)
     stroke('a',1.2,0,24,step+U*2,27)
   }else{
     o(x,19,T?4:7,7,'n');ball(x,y,5.7,'a');face(x,y-1,3,1,'I','beak')
     stroke('c',1.45,x-6,25,x+6,25)
   }
   break
 }
 case 127:{
   const v=U+step*.69,z=A*2
   for(let j=0;j<3;j++)cloud(-2+j*3+v*(1+j*.5)+(T?j:0),11-j*3+v*.5-z,3+j*.68+.6*A,'s')
   p('n',-13+step,27,-5,13,5,13,13+step,27)
   q('r',-6,13,6,13,7,19+v,3,14,0,19+z,-2,15,-9,21-v)
   if(B)q('n1',-7,25,2+U,17,7,25)
   else face(T?-3:0,22,4,1.2,'a','fierce')
   break
 }
 case 128:{
   const x=U*1.84+step*2+(T?-3:0),y=24+U-A*2
   p('i',-9,5,8,5,5+x*.42,13,x,y,-7+x*.35,14)
   if(B){q('i1',-6,8,1+U,8,x,y-2);q('i3',1,8,6,8,4,13)}
   else face(x*.51,11,3.7,1.12)
   ball(x,27+U+A,1.62+.44*U,'b')
   break
 }
 case 132:{
   const phase=U*.86+step*.68,x=T?-7:-6
   const tail=()=>curl(B?1+phase:7,16+phase,5.6-U*.8,'t')
   if(!B)tail()
   paws(4,28,'l')
   for(let j=0;j<5;j++){
     const k=B?4-j:j,d=Math.sin(k*1.12)*phase
     ball(6-k*3,22-k*1.8+d,4+k*.58,['v','b','t','g','l'][(k+Math.max(0,Math.round(A*3)))%5])
   }
   if(B)tail()
   else{
     for(const i of T?[-1]:[-1,1]){ball(x+i*4,12+i*U,3.4,'g');eye(x+i*4,12+i*U,1.42)}
     L('p',1.2,x-1,17,-12-2*A,21+phase+3*A)
   }
   break
 }
 case 138:{
   const x=T?-6:-4,y=13+U-step*.7-3*A
   function tail(){
     for(let j=0;j<3;j++)leaf(2,22,(B?-4+j*4:9+j*2)+U,5+j*4+U*2+step,['g','t','n'][j],3.73)
   }
   if(!B)tail()
   paws(3,28,'a');o(1,20,8,6,'c')
   for(let j=0;j<3;j++)o(x-3+j*3,y-6+U*.31,2.35,4.21-j*.71,'r')
   ball(x,y,5.83,'m')
   if(B)tail()
   else{
     face(x,y,2.91,.95,'I','beak')
     if(T)leaf(0,17,6,24+step-6*A,'c',3)
     if(A>.45)leaf(x+(T?-6:0),y+3,x+(T?-7:0),y+6,'r',1.3)
   }
   break
 }
 case 139:{
   const dive=Math.max(A,0)*9+(down?4:0),v=U*1.7+step*2
   o(0,24,14,4.35,'a')
   const d=B?-1:1
   p('e',-12*d,23,-6*d,14+dive,(5+v)*d,5+dive,4*d,16+dive*.6,10*d,24)
   if(T)q('e1',-8,21,4+U,11+dive,4,18+dive*.6,8,23)
   for(let j=0;j<4;j++)o((3*j-8+v*Math.sin(j+1))*d,24+j%2+U*.55,3.81,1.52,'c',false)
   if(!B&&dive<6)eye(T?-8:-5,18+dive*.6,1.32)
   break
 }
 case 140:{
   const x=T?-3:0,w=T?5.24:9.31,y=14+A*.8
   stroke('a',3.35,x,18,step*1.54,28)
   o(x,y,w,12,'a')
   if(B){
     o(0,y,7.44,9.97,'e')
     gem(U*.5,y,4.1+.73*U,'a')
     both(i=>L('a4',1.16,5*i,11+U,5*i,17+step*i))
   }else{
     o(x,y,w-1.87,9.97,'i')
     const gleam=step+U*2.2+2*A
     L('W',1.32,x-(T?2:5)+gleam,15,x+2+gleam,6)
     face(x,15,3.72)
   }
   gem(x+U*.42,4+(down?1:0),2.04,'p')
   break
 }
 case 141:{
   const dive=Math.max(A,0),x=T?-3:0,y=13+U+dive*5
   paws(4,28-3*dive,'a')
   function flipper(i){
     const u=T?1:i
     leaf(u*4,15,u*(11+U*i),24+U*2+i*step*2-7*dive,'n',2.52)
   }
   if(T)flipper(-1);else both(flipper)
   o(0,17,8.23+dive*3,11-dive*4,'n')
   if(B){leaf(0,19,2*U,26-dive*5,'n',2.5);L('n3',1.3,-4,14+U,0,16+U,4,14+U)}
   else{
     o(x,20,6.08,7.27-3*dive,'i',false)
     for(const i of T?[-1]:[-1,1])ball(x+i*3.23,y,3.72,'i')
     face(x,y,3.4,1.07,'I','beak')
     if(T)flipper(1)
   }
   break
 }
 case 142:{
   const h=16+U*.64+step*.37,x=T?-5:0
   function train(){
     for(let j=-4;j<=4;j++){
       const a=j*(.35+.062*A+.026*U)+step*.15
       const X=T?8+Math.sin(a)*5:13*Math.sin(a),Y=17-13*Math.cos(a)+U*Math.sin(j)
       leaf(0,23,X,Y,'t',3.2);ball(X,Y,2.5,'a');D(X,Y,1.54,'v');D(X-.33,Y-.39,.67,'W')
     }
   }
   if(!B)train()
   paws(3,29,'a');o(0,22,5.78,5.27,'t');ball(x,h,4.86,'b')
   face(x,h,2.63,.85,'I','beak');crown(x,h-4,.64)
   if(B)train()
   if(T)leaf(-2,20,6,23+U,'b',2.34)
   break
 }
 default:throw Error('Sin diseño '+id)
 }
 if(down){
   const X=F===17?8:9,Y=F===17?5:3
   stroke('i',.94,X,Y,X+4,Y,X,Y+4,X+4,Y+4)
 }
}
