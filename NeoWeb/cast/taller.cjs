// Neo · La memoria del cauce / Taller de personajes.
// node taller.cjs genera todos los recursos sin dependencias.
// node taller.cjs --prueba valida recortes y genera dos láminas de revisión.
const fs = require('node:fs'), path = require('node:path'), zlib = require('node:zlib');
const prueba=process.argv.includes('--prueba');
// tez, pelo, prenda, contraste, detalle, peinado, tocado, facciones, traje, objeto, complexión
const elenco = [
["Álex","Explorador","Lleva una libreta de las orillas que cambian de lugar. Ayer encontró en ella un dibujo que todavía no hizo.","Gorra verde, pañuelo rojo y mochila de cuero.","2 tinta mar azul rojo mechon gorra pecas viaje brujula 0"],
["Draconia","Rival","Entrena hasta que se apaga el último farol. Quiere ganarle a Álex sin deberle nada a la Academia.","Kimono esmeralda, cola rubia alta y peineta dorada.","1 sol jade pino oro cola peine lunar kimono abanico 0"],
["Elio","Guardaparque","Reconoce los pasos de cada criatura en el barro. Desde que llegó la Academia, a veces los rastros empiezan en mitad del camino.","Sombrero de ala ancha y poncho de monte.","4 nogal musgo pino naranja rizo ala barba poncho prismaticos 1"],
["Tilo","Anciano del río","Guarda el medallón de la primera barca. Cuando el río se queda quieto, lo acerca al oído para escuchar a su hermana.","Pelo de plata, barba larga y medallón de cobre.","3 nieve ciruela vino oro calvo nada larga tunica medalla 0"],
["Vera","Rectora de la Academia","Perdió a su hermano en una crecida. Desde entonces cree que tiene derecho a decidir qué recuerdos conserva el pueblo.","Rodete plateado, capa de cuello alto y broche carmesí.","1 plata tinta violeta rojo rodete aguja severa capa cristal 0"],
["Nilo","Compañero de Álex","Se sienta al fondo para arreglar radios a escondidas. Hace poco captó su propia voz en una frecuencia vacía.","Rulos oscuros, antiparras y campera azafrán.","4 tinta oro azul celeste rizo lentes pecas buzo radio 0"],
["Inés","Docente","Les pide a sus alumnos que anoten un recuerdo en papel antes de cada práctica. Guarda las hojas bajo llave.","Trenza castaña, anteojos redondos y chal turquesa.","2 cobre mar pino crema trenza nada gafas chal libro 0"],
["Simón","Archivista","Clasifica los expedientes por el ruido que hacen al abrirse. Hay un estante entero que suena a lluvia.","Flequillo prolijo, monóculo y chaleco bordó.","1 nogal vino tinta oro raya nada monoculo chaleco pluma -1"],
["Mara","Buceadora","Rescata objetos del pueblo hundido. Dejó una taza sobre la mesa de su casa para saber si alguien vuelve.","Traje de inmersión, pelo coral y visor de latón.","3 rojo azul mar oro corto visor marca buzo bombona 0"],
["Lúa","Chica del campanario","Juega a contar los techos bajo el agua. En uno de ellos ve a su amiga saltar a la soga todas las tardes.","Dos rodetes con moños y vestido celeste.","3 nogal celeste azul rosa doble lazos pecas falda caracola -2"],
["Roque","Lanchero","Conoce los atajos entre las casas sumergidas. Todavía cobra el pasaje en monedas del pueblo viejo.","Gorro de lana, barba canosa y chaquetón azul.","4 plata azul tinta naranja corto lana barba viaje remo 1"],
["Celia","Intendenta","Firma cada acta con el nombre de las dos plazas, la de arriba y la que quedó en el fondo.","Melena violeta, saco marfil y banda roja.","5 ciruela crema rojo oro melena flor lunar banda sello 0"],
["Bruna","Capataza","Paró la cantera al oír voces en las vetas. Lleva en el bolsillo la primera piedra que le pidió ayuda.","Casco amarillo, trenza gruesa y mameluco ladrillo.","4 nogal rojo tinta oro trenza casco marca peto pico 1"],
["Teo","Minero","Golpea la roca con los nudillos para orientarse. Una galería le devuelve cuatro golpes aunque él dé tres.","Casco con linterna y tiradores de cuero.","2 cobre musgo nogal oro corto casco bigote peto farol 0"],
["Isa","Ingeniera","Armó un medidor de ecos con piezas de una radio. La aguja se desvía cuando alguien calla un nombre.","Pelo turquesa rapado a un lado, antiparras y overol azul.","5 mar azul tinta naranja cresta lentes aro peto llave 0"],
["Gael","Mensajero","Cruza la cantera en el primer carrito del día. Nunca entrega una carta sin mirar a los ojos a quien la recibe.","Visera roja, bufanda larga y bolso cruzado.","2 tinta rojo vino crema mechon gorra pecas viaje sobre -1"],
["Alba","Cantora","Recuerda una estrofa distinta cada vez que canta en el muelle. El público aprendió a contestarle en coro.","Pelo ondulado, flor roja y mantón color vino.","4 tinta vino ciruela rojo ondas flor lunar chal micro 0"],
["Ciro","Artesano de faroles","Dobla el papel siguiendo las curvas del río. Deja una cara del farol en blanco para los que todavía no volvieron.","Vincha tejida, rulos cobrizos y delantal de trabajo.","1 cobre naranja nogal mar rizo cinta gafas delantal farol 1"],
["Sol","Bailarina","Aprendió los pasos de su abuela mirando las sombras de los faroles. Baila descalza para sentir el pulso del muelle.","Cola alta, cintas coral y pollera de vuelo.","5 nogal rojo oro celeste cola lazos aro falda cinta 0"],
["Dalia","Viuda del farero","Enciende dos luces cada noche. Una guía a las lanchas y la otra señala la ventana donde su amor solía leer.","Velo índigo, trenza gris y chal de luto.","2 plata ciruela tinta violeta trenza velo edad chal vela 0"],
["Uma","Guía de montaña","Marca los senderos con nudos de colores. Desconfía de un camino que cada mañana tiene un nudo más.","Chullo rojo, trenzas negras y poncho ocre.","4 tinta oro rojo mar trenza chullo pecas poncho mapa 0"],
["León","Médico","Escucha el corazón de sus pacientes al ritmo de una copla. Así detectó que varios sueñan el mismo sueño.","Pelo gris, lentes y guardapolvo con bolso rojo.","5 plata crema mar rojo rizo nada gafas bata maletin 1"],
["Iris","Escaladora","Sube con una cuerda que perteneció a su madre. Al tensarla contra el hielo puede oír su risa.","Pelo violeta en punta, vincha y campera turquesa.","1 violeta mar azul naranja cresta cinta marca buzo cuerda 0"],
["Paz","Monje de la cumbre","Toca la campana cuando una voz se pierde en la nieve. A veces pasan días hasta que alguien contesta.","Cabeza afeitada, túnica azafrán y cuentas rojas.","3 nogal naranja vino rojo calvo nada sereno tunica campana 0"],
["Flora","Botánica","Cada mañana les cuenta un secreto a sus plantas. Ya sabe cuáles lo guardan y cuáles se lo pasan a las abejas.","Sombrero de paja con flores y delantal verde.","3 cobre musgo pino rosa ondas ala pecas delantal flor 0"],
["Milo","Jardinero","Trasplanta de noche para que las raíces no se asusten. Le brotó una ramita en el bolsillo del delantal.","Rulos verdes, brote en el pelo y tiradores amarillos.","2 musgo oro pino mar rizo brote pecas peto regadera -1"],
["Violeta","Investigadora","Estudia el polen que flota sobre el cauce. Encontró en un frasco el perfume de una fruta extinta.","Melena lila, anteojos y bata de laboratorio.","4 violeta crema ciruela mar melena nada gafas bata tubo 0"],
["Remo","Cuidador de los jardines","Vigila el vivero donde duermen las semillas más viejas. Acomoda las macetas según el lugar al que quieren volver.","Barba tupida, pañuelo de cabeza y poncho verde oscuro.","5 nogal pino musgo oro corto cinta larga poncho semilla 1"],
["Ada","Bibliotecaria","Seca las páginas mojadas entre hojas de arroz. Encontró una dedicatoria para ella en un libro de hace cien años.","Rodete blanco, anteojos y cuello bordado.","3 nieve vino ciruela crema rodete aguja gafas chal libro -1"],
["Bastián","Balsero","Lleva pasajeros de isla en isla a cambio de un cuento. Dice que el delta cambia al final de cada historia.","Pelo azul, bigote y sombrero de junco.","4 azul celeste tinta rojo mechon ala bigote chaleco remo 1"],
["Ema","Inspectora","Revisa los cargamentos que bajan de la Academia. Anota en su libreta el peso de los frascos antes y después del viaje.","Gorra de servicio, saco azul y guantes de cuero.","2 tinta azul tinta oro melena plato severa banda lupa 0"],
["Noé","Aprendiz de balsero","Practica los nudos con los cordones de las zapatillas. Ya puede cruzar el canal con los ojos cerrados.","Flequillo rubio, gorro de lana y buzo coral.","1 sol rojo azul celeste mechon lana pecas buzo nudo -1"],
["Aina","Fundadora de la Academia","Construyó el primer archivo para que ninguna voz se perdiera. Escondió en la naciente una forma de abrirlo desde adentro.","Cabellera blanca, diadema de río y manto turquesa.","5 nieve mar azul oro ondas corona lunar capa llaveoro 0"],
["Cruz","Vigía de la naciente","Cuenta los segundos entre una gota y la siguiente. Cuando el intervalo cambia, sabe que alguien se acerca.","Cresta cobriza, cicatriz y capa granate.","3 cobre vino tinta naranja cresta nada marca capa reloj 1"],
["Luz","Nena de la naciente","Hizo un barquito con una hoja del archivo. Lo suelta en el agua para que encuentre a quien escribió esa página.","Dos rodetes claros, flores y vestido amarillo.","2 sol oro naranja crema doble flor pecas falda barco -2"],
["Amaro","Anciano de la naciente","Aprendió el nombre del río antes de que hubiera mapas. Lo pronuncia despacio para que el agua lo reconozca.","Pelo blanco, barba larga, vincha y poncho de noche.","4 nieve tinta azul mar ondas cinta larga poncho gota 0"]
];

// Paletas ordenadas de sombra a luz.
const pal = Object.fromEntries(Object.entries({
  1:'ae5060 e88e77 ffc4a0 ffe0b6', 2:'974352 d67158 f6a676 ffd498',
  3:'823945 b9563e e78c54 ffbb78',4:'622c40 994639 c56642 f69a60',5:'48233a 763339 9f4e3b da7851',
  tinta:'111c35 213049 344f68 56819a',nogal:'301c36 57293a 884339 c77049',
  cobre:'552038 963238 dc5b30 ff9d47', sol:'a04a32 e6882d ffc647 fff198',
  nieve:'5c6387 99aec1 d7e5e1 fff7d4',plata:'403952 646483 96a1b5 deddcc',
  mar:'09415a 087078 0ca798 5be7bc',pino:'0d293b 164956 246768 54af8a',
  jade:'06404a 006656 049663 39d98c',musgo:'224147 357353 71a640 b6df66',
  oro:'872f30 ce6322 f4a627 ffe475',naranja:'842537 bd4123 f47128 ffc452',
  rojo:'6a1835 ad2439 ee4435 ff9761', vino:'3f1939 721d43 b7364c ef6860',
  azul:'17254d 214579 296ea3 5dbada',celeste:'1b4680 2086ab 5bd2d3 b2fff1',
  ciruela:'281f48 462d60 7c5184 c780a2',violeta:'392356 633688 9c5abe e6a0f9',
  rosa:'882047 c63b60 f56489 ffb1a5',crema:'6c4650 bb866b eac389 fff1c0'
}).map(([k,v])=>[k,v.split(' ').map(q=>parseInt(q+'ff',16))]));
const ink=0x0b1c2dff, white=0xfff4d6ff, shine=0xffffffff, {oro:G,tinta:K,mar:M,rojo:R,crema:C,nieve:N}=pal;
const crcTable = Array.from({length:256},(_,i)=>{for(let a=0;a<8;a++)i=i&1?0xedb88320^(i>>>1):i>>>1;return i});
function chunk(tag,b){
 const a = Buffer.alloc(b.length+12);
 a.writeUInt32BE(b.length); a.write(tag,4); b.copy(a,8);
 let c=-1;
 for(const x of a.subarray(4,-4))c=crcTable[(c^x)&255]^(c>>>8);
 a.writeUInt32BE((c^-1)>>>0,a.length-4); return a
}
function png(filename,{w,h,d}){
 const rows=Buffer.alloc((4*w+1)*h), ihdr=Buffer.alloc(13);
 ihdr.writeUInt32BE(w);ihdr.writeUInt32BE(h,4);ihdr[8]=8;ihdr[9]=6;
 for(let i=0;i<d.length;i++)rows.writeUInt32BE(d[i],i*4+1+Math.floor(i/w));
 fs.writeFileSync(path.join(__dirname,filename),Buffer.concat([Buffer.from('89504e470d0a1a0a','hex'),chunk('IHDR',ihdr),chunk('IDAT',zlib.deflateSync(rows,{level:9})),chunk('IEND',Buffer.alloc(0))]))
}
function canvas(w,h,color=0){return {w,h,d:new Uint32Array(w*h).fill(color)}}
let dst,tx,ty;
function start(w,h,x=0,y=0){tx=x;ty=y;return dst=canvas(w,h)}
function dot(c,x,y){
 x=Math.round(x+tx);y=Math.round(y+ty);
 if(x>=0&&x<dst.w&&y>=0&&y<dst.h)dst.d[y*dst.w+x]=c;
}
function blit(to,src,x,y,s=1){
 for(let j=0;j<src.h*s;j++)for(let i=0;i<src.w*s;i++){
 const c=src.d[Math.floor(j/s)*src.w+Math.floor(i/s)];
 if(c)to.d[(j+y)*to.w+i+x]=c;
 }
}
function rect(c,x,y,w=1,h=1){for(let j=0;j<h;j++)for(let i=0;i<w;i++)dot(c,x+i,y+j)}
function oval(c,x,y,a,b=a){
 for(let j=-b;j<=b;j++){
 let w=Math.floor((a+.38)*Math.sqrt(1-(j/(b+.38))**2));rect(c,x-w,y+j,2*w+1)
 }
}
function line(c,...v){
 for(let i=0;i<v.length-2;i+=2){
 const [x,y,u,w]=v.slice(i,i+4),steps=Math.max(1,Math.abs(x-u),Math.abs(y-w));
 for(let k=0;k<=steps;k++)dot(c,x+(u-x)*k/steps,y+(w-y)*k/steps);
 }
}
function poly(c,...v){
 let ys=v.filter((_,i)=>i%2);
 for(let j=Math.min(...ys);j<Math.max(...ys);j++){
 let edges=[];
 for(let i=0;i<v.length;i+=2){
 let k=(i+2)%v.length,a=v[i+1],b=v[k+1];
 if((a<=j&&b>j)||(b<=j&&a>j))edges.push(v[i]+(j-a)*(v[k]-v[i])/(b-a));
 }
 edges.sort((a,b)=>a-b);
 for(let i=0;i<edges.length;i+=2)for(let x=Math.ceil(edges[i]);x<edges[i+1];x++)dot(c,x,j);
 }
 line(c,...v,...v.slice(0,2))
}
function outline(){
 const {w,h,d}=dst,src=d.slice();
 for(let i=0;i<d.length;i++)if(!src[i]&&(src[i-w]||src[i+w]||(i%w&&src[i-1])||(i%w<w-1&&src[i+1])))d[i]=ink;
 return dst
}
function gem(c,x,y,n){
 poly(ink,x,y-n-1,x+n+1,y,x,y+n+1,x-n-1,y);
 poly(c[1],x,y-n,x+n,y,x,y+n,x-n,y);
 poly(c[3],x,y-n,x,y,x-n,y);dot(white,x,y-1)
}
function flower(c,x,y,n){
 for(let i=0;i<5;i++){
 const a=2*Math.PI*i/5;
 oval(c,x+Math.sin(a)*n,y-Math.cos(a)*n,n-1);
 }
 oval(G[2],x,y,n-1);dot(white,x,y);
}
function parse(row,i){
 const [name,role,bio,look,desc]=row,[skin,hair,main,sub,acc,style,hat,face,dress,prop,size]=desc.split(' ');
 const [S,H,A,B,D]=[skin,hair,main,sub,acc].map(k=>pal[k]);
 if(!D||!S||!H||!A||!B)throw Error(name);
 return {id:i+1,name,role,bio,look,S,H,A,B,D,style,hat,face,dress,prop,size:+size}
}

// Los bustos miran tres cuartos hacia el interlocutor.
function portrait(o,e){
 const {id,S,H,A,B,D,style:t,hat,face:f,dress:g,size:z}=o;
 start(64,64);
 const child=z===-2,fat=z===1, bald=t==='calvo', dark=H[0], mid=H[1], lit=H[2], top=H[3];
 const hairBall=(x,y,n)=>{
 oval(ink,x,y,n);oval(dark,x,y,n-1);oval(mid,x-1,y-1,n-2);oval(lit,x-1,y-3,n-4);
 line(top,x-n+4,y-3,x-n+6,y-5,x-n+8,y-5);
 };
 // Volumen tras la nuca.
 if(t==='cola'){
 poly(dark,39,11,51,4,58,6,62,15,62,32,59,46,54,51,54,40,49,47);
 poly(mid,45,10,53,5,59,10,61,23,58,41,55,46,57,31,51,16);
 poly(lit,50,9,53,6,58,9,61,19,59,28,57,15);line(top,56,9,59,14,59,16)
 }
 if(t==='rodete')hairBall(44,11,10);
 if(t==='doble'){hairBall(12,17,10);hairBall(50,13,11)}
 if(['ondas','melena','trenza','rodete'].includes(t)){
 poly(dark,10,24,48,11,54,47,57,53,45,51,47,56,10,56,12,48,7,49);
 poly(mid,10,27,16,34,14,51,10,54);poly(mid,50,27,53,46,55,50,50,47,47,42)
 }
 if(t==='ondas')for(let i=0;i<4;i++)hairBall(53-(i%2)*4,28+8*i,8);
 if(hat==='velo'){oval(B[0],33,33,27,27);poly(B[1],13,20,49,13,57,24,61,61,17,53,3,60,6,32)}
 // Hombros y recortes.
 const l=fat?1:child?11:5,r=fat?63:child?55:60;
 poly(ink,l,64,l+4,57,22,50,23,43,42,42,46,50,r-4,56,r+2,64);
 poly(A[0],l+2,64,l+5,58,23,50,43,48,r-4,57,r,64);
 poly(A[2],l+2,64,l+5,58,20,52,40,51,r-7,57,r-3,64);
 poly(A[3],l+2,64,l+6,58,21,52,15,58,14,64);
 poly(A[1],34,63,46,53,r-8,58,r-5,64);
 poly(S[0],23,45,40,41,41,53,26,61,21,55);
 poly(S[1],24,50,39,46,39,52,26,59,23,56);
 poly(B[0],13,54,22,50,26,57,43,46,52,53,35,64,23,64);
 poly(B[2],15,54,21,51,26,58,43,48,49,53,31,64,24,64);
 line(B[3],16,54,21,52,25,58);
 switch(g){
 case 'kimono':case 'bata':case 'tunica':case 'chaleco':case 'banda':
  poly(A[0],14,52,18,50,30,63,25,64);poly(A[3],13,53,17,51,28,64,24,64);
  poly(ink,23,64,42,47,49,52,35,64);poly(A[1],25,64,43,47,48,52,33,64);
  poly(A[3],25,64,43,47,44,49,29,64);
  line(D[2],33,63,45,53);
  if(g==='banda'){poly(B[1],40,64,51,55,56,58,50,64);gem(G,49,60,3)}
  if(g==='kimono')flower(D[3],47,60,2);
  break;
 case 'peto':case 'delantal':case 'viaje':
  for(const x of [13,45]){
   poly(ink,x-3,64,x-1,55,x+4,53,x+7,64);
   poly(B[1],x-2,64,x,55,x+3,54,x+5,64);line(B[3],x-1,64,x+1,55);
   rect(G[2],x-1,60,6,3);rect(B[0],x,61,4);
  }
  if(g==='viaje'){
   poly(D[0],14,48,39,46,47,53,31,61,19,58);
   poly(D[2],14,49,31,53,45,49,43,53,28,58,17,56);line(D[3],15,49,22,52,30,53)
  }
  break;
 case 'capa':case 'buzo':
  poly(ink,9,38,20,43,29,60,47,39,58,36,49,55,33,64,23,64,14,54);
  poly(B[1],11,41,23,48,29,61,49,40,56,38,47,55,30,64,25,63,15,54);
  poly(A[2],11,42,25,59,27,63,15,55);poly(A[2],29,62,56,39,46,56,36,64);
  line(A[3],12,42,25,59);line(A[3],29,62,56,39);
  gem(D,29,59,4);break;
 default:
  poly(B[1],10,54,17,50,27,56,44,47,56,54,33,64,20,62);
  poly(B[2],12,54,17,51,27,57,44,48,52,53,33,61,23,61);
  line(B[3],14,54,27,59,46,50);
  for(let x=0;x<3;x++)gem(D,35+6*x,59-3*x,2);
  gem(G,26,60,3)
 }
 if(t==='trenza')for(let i=0;i<4;i++)hairBall(48+(i%2)*3,40+i*7,7);
 // Óvalo facial, plano de sombra y oreja.
 const chin=child?48:fat?52:50,j=fat?11:13;
 oval(ink,31,25,21,21);oval(bald?S[1]:dark,31,25,20,20);
 poly(ink,j-1,26,24,15,46,20,45,40,36,chin-2,28,chin+1,22,chin,14,chin-6,j-1,39);
 poly(S[0],j,26,24,15,45,20,44,40,35,chin-2,28,chin,22,chin-1,15,chin-6,j,39);
 poly(S[1],j,25,25,17,44,22,41,40,31,chin-2,24,chin-1,15,chin-7,j,39);
 poly(S[2],j,27,25,19,38,23,38,36,35,41,33,45,26,chin-2,21,chin-3,15,42,j,38);
 poly(S[3],j+1,28,21,25,20,29,16,31,j+1,35);
 rect(S[3],17,39,3,1);line(S[3],22,chin-4,25,chin-3,27,chin-3);
 oval(ink,44,35,5,6);oval(S[1],44,35,4,5);oval(S[2],44,34,4,4);
 line(S[0],43,36,44,33,46,33,46,36,44,38);
 if(['aro','lunar'].includes(f)||t==='cola'||g==='capa')gem(D,45,41,2);
 // Iris, pestañas y cejas animadas.
 const eyeColor=[M,pal.azul,pal.nogal,G][(id+1)%4];
 let y=child?33:32;if(['larga','edad','barba','severa'].includes(f))y--;
 for(let i=0;i<2;i++){
  const x=i?29:15,w=i?8:6,s=i?1:-1,inner=i?x:x+w,outer=i?x+w:x;
  const by=y-4;
  const slope=e===2?3:e===3?-3:f==='severa'?-2:0;
  line(dark,inner,by-slope,outer-s,by-1,outer+s,by);
  line(dark,inner,by-slope+1,outer-s,by);
  if(e===1){
   line(ink,x,y+3,x+2,y+1,x+w-2,y+1,x+w,y+3);
   rect(ink,x+1,y+2,w-1);rect(S[1],x+1,y+6,w-1);line(S[0],x+1,y+6,x+2,y+5);
  }else{
   const height=e===3||['edad','larga','severa'].includes(f)||f==='sereno'&&e===0?4:6;
   oval(S[0],x+Math.floor(w/2),y+2,Math.floor(w/2)+1,3);
   rect(white,x,y+1,w+1,height);rect(N[2],x,y+1,w+1);
   const ix=x+(i?1:1);
   rect(ink,ix,y+1,5,height);rect(eyeColor[1],ix+1,y+2,3,height-1);
   rect(ink,ix+1,y+1,2,height-2);rect(eyeColor[3],ix+2,y+height-1,2);
   dot(shine,ix+1,y+1);dot(shine,ix+1,y+2);
   rect(S[0],x+1,y+height+1,w-2);
   const m=e===3?2:e===2?-1:0;
   line(ink,inner,y+m,outer-s,y-1,outer+s,y);
   line(ink,inner,y+m+1,outer-s,y,outer,y+2);
   dot(ink,outer+s*2,y-1);
   if(e===2){rect(pal.celeste[2],outer-s,y+height,2,3);dot(shine,outer-s,y+height)}
  }
 }
 line(S[1],24,35,22,39,25,40);line(S[0],23,40,25,40);dot(S[3],23,38);
 if(f==='pecas')for(let [x,h] of [[15,39],[18,40],[20,39],[31,40],[34,39],[37,40]])dot(S[0],x,h);
 if(f==='lunar')dot(ink,36,40);
 if(f==='marca'){line(S[0],38,24,36,30);line(S[0],34,38,32,43);line(S[3],35,38,33,43)}
 if(['edad','larga','barba'].includes(f)){
  line(S[0],35,39,38,38);line(S[1],31,41,35,45);line(S[1],20,41,18,43);
 }
 if(['barba','larga','bigote'].includes(f)){
  if(f!=='bigote'){
   let bottom=f==='larga'?61:54;
   poly(dark,13,38,20,44,26,42,31,43,41,36,42,44,35,bottom-4,26,bottom,16,bottom-8);
   poly(mid,14,40,22,46,33,45,40,40,37,48,25,bottom-2,20,bottom-6);
   poly(lit,16,44,24,48,31,47,24,bottom-4,20,bottom-7);
   line(top,21,48,23,bottom-6)
  }
  poly(dark,13,45,20,41,26,41,33,42,38,46,31,45,26,43,21,45);
  line(lit,15,44,21,42,24,42);line(lit,27,42,32,43,34,44);
 }
 const my=child?43:f==='larga'||f==='bigote'||f==='barba'?46:44;
 if(e===1){
 poly(ink,21,my-1,31,my-1,29,my+2,25,my+3,23,my+2);
 rect(white,23,my,7);rect(R[3],25,my+2,3);
 }else if(e===3){rect(ink,22,my-1,8,4);rect(white,23,my,6,2);dot(ink,30,my+2)}
 else if(e===2||f==='severa'){line(dark,22,my+1,24,my,28,my,30,my+1)}
 else {line(dark,22,my,28,my,30,my-1);rect(S[1],24,my+2,3)}
 if(['gafas','monoculo'].includes(f)){
  for(let x of f==='gafas'?[18,33]:[33]){
   const r=x===18?5:6;
   line(ink,x-r,y-1,x-r+2,y-3,x+r-2,y-3,x+r,y-1,x+r,y+5,x+r-2,y+7,x-r+2,y+7,x-r,y+5,x-r,y-1);
   line(G[3],x-r+1,y+2,x-r+1,y,x-r+3,y-2);rect(white,x-r+2,y+5,2)
  }
  if(f==='gafas')line(ink,23,y+1,25,y,27,y+1);else line(G[2],39,y+3,41,47,39,52);
  line(ink,39,y,45,y-2)
 }

 // Peinados y mechones. Luces escalonadas en las puntas.
 if(!bald){
  poly(dark,9,29,9,17,14,10,24,6,37,5,48,10,53,19,51,31,45,30,41,37,40,30,35,22,21,22,14,29);
  poly(mid,10,24,12,15,21,8,34,6,45,10,51,18,50,27,44,29,41,25,38,20,23,19,15,24);
  poly(lit,12,21,15,13,23,8,33,7,42,10,46,15,33,12,25,14,14,22);
  line(top,19,13,22,11,27,10);line(top,33,9,38,10);
  if(['raya','rodete','trenza','cola'].includes(t)){
   poly(dark,9,30,10,20,23,11,32,13,29,19,18,25,13,31);
   poly(mid,10,28,12,19,22,12,32,12,27,18,21,21,16,22);
   poly(lit,11,24,16,14,26,10,29,12,23,17,16,19);
   line(top,13,20,18,15,22,14);line(top,22,17,25,15);
   poly(dark,28,12,35,10,46,18,46,27,42,34,39,26,32,23);
   poly(mid,29,11,39,12,44,18,49,21,45,28,36,21);
   poly(lit,31,11,36,11,43,17,48,19,42,20,37,18);
   line(top,36,13,40,16,43,16);
   if(t==='cola'||t==='trenza'){
    poly(dark,23,17,22,24,17,30,23,27,27,21,28,14);
    poly(lit,25,16,23,22,20,26,24,23,27,17);
    poly(mid,39,20,43,22,44,31,43,39,40,31)
   }
  }else if(t==='rizo'){
   for(let [x,l,n] of [[13,20,7],[18,13,8],[26,11,8],[37,11,9],[47,18,8],[46,25,7],[27,19,7],[19,20,6],[37,18,7]])hairBall(x,l,n);
  }else if(t==='cresta'){
   poly(dark,6,31,10,22,5,22,16,12,11,11,29,4,27,2,41,5,46,3,42,13,35,20,26,23,28,19,15,28,18,23);
   poly(mid,9,27,14,20,9,21,21,11,15,12,30,5,40,7,38,14,24,19,21,24,22,19);
   poly(lit,12,19,25,8,22,11,31,6,37,8,27,13,21,17,23,14);
   line(top,17,16,22,12);line(top,25,11,30,8,33,8);
   poly(H[1],37,23,43,17,50,16,51,29,44,29,42,32);
   line(lit,42,22,48,21);line(lit,44,25,49,24);
  }else if(t==='ondas'||t==='melena'){
   poly(dark,7,40,8,23,14,15,32,10,35,14,28,23,17,26,13,34,13,43);
   poly(mid,8,36,10,22,16,16,30,11,34,14,26,22,17,24,11,34);
   poly(lit,10,26,15,15,29,10,30,14,24,19,16,20);
   line(top,12,23,18,17,23,16);line(top,18,19,21,18);
   poly(dark,31,12,40,13,48,21,47,29,42,34,45,45,39,39,40,29,36,24);
   poly(mid,33,13,39,12,47,20,47,27,43,29,37,23);
   poly(lit,33,12,39,12,46,19,45,22,40,20);
   line(top,37,15,41,18,45,19);
   if(t==='melena'){
    poly(dark,40,24,51,20,52,42,48,49,41,49,40,43,38,45);
    poly(mid,41,27,50,22,51,41,46,47,43,47);
    line(lit,44,26,45,39,44,43);line(lit,49,22,49,36)
   }
  }else{
   poly(dark,7,32,11,21,10,16,20,12,38,10,47,19,45,27,42,35,36,24,37,28,27,21,20,28,21,24,13,29,15,24);
   poly(mid,9,27,13,20,19,14,34,11,44,18,47,23,42,27,32,17,34,23,28,18,23,23,23,20,15,25,17,21);
   poly(lit,12,22,16,15,27,11,37,12,43,18,38,17,32,14,29,17,28,14,18,21,20,17);
   line(top,15,18,19,15,24,14);line(top,32,13,36,14);
   if(t==='mechon'){poly(mid,38,18,52,14,55,12,52,21,57,20,50,28,43,31);line(lit,43,22,50,19,52,16)}
  }
 }else{
  oval(S[1],29,16,18,10);oval(S[2],27,16,16,9);oval(S[3],22,14,8,4);
  rect(white,18,13,4,2);
  if(f==='larga'){hairBall(48,24,9);hairBall(12,21,6);line(S[1],20,20,31,20);line(S[1],22,23,28,23)}
 }
 // Accesorios.
 switch(hat){
 case 'gorra':case 'plato':case 'casco':case 'ala':{
  const Q=hat==='ala'?C:hat==='casco'?G:hat==='gorra'&&id===1?pal.jade:A;
  
  poly(Q[1],10,19,14,10,23,5,34,3,45,7,51,13,52,22,12,22);
  poly(Q[2],10,19,15,9,21,6,31,4,39,6,43,16,39,20,15,18);
  poly(Q[3],13,15,17,9,25,6,32,5,22,10,18,15);
  poly(ink,10,19,21,16,38,17,51,21,53,28,39,24,28,23,12,24,8,23);
  poly(Q[1],11,19,22,17,38,18,51,22,52,26,39,23,26,22,11,23);
  if(hat==='gorra'||hat==='plato'){
    line(Q[0],36,5,40,10,41,19);
    poly(ink,12,18,28,18,40,22,34,25,9,27,3,25,2,23);
    poly(Q[0],12,19,28,19,38,22,28,24,9,26,3,24);
    poly(Q[2],13,18,29,19,35,21,18,21,4,24);
    line(Q[3],4,23,13,19,26,19);
    gem(hat==='gorra'?N:G,23,12,5);poly(Q[1],21,13,24,9,24,12,22,14);
    rect(Q[0],28,2,6,2);rect(Q[2],29,1,4,2);
    dot(Q[3],47,15)
  }else if(hat==='ala'){
    poly(ink,2,19,17,15,39,17,60,22,62,26,55,30,45,26,25,22,6,25,1,23);
    poly(Q[0],3,20,18,16,40,18,60,23,60,26,55,28,45,25,23,21,4,24);
    poly(Q[2],3,20,19,16,40,18,60,23,54,25,28,20,4,23);
    line(Q[3],2,21,14,18,29,18,50,21);
    poly(D[0],11,13,22,11,43,13,50,16,51,20,26,16,11,17);
    line(D[2],12,14,22,12,41,14,49,16);
    if(id===25){flower(D[2],46,15,4);flower(C[3],53,19,3)}
    else {poly(A[1],44,17,47,7,54,3,52,11);line(A[3],44,17,52,6)}
  }else{
    line(Q[3],10,19,18,17,40,18,51,21);
    line(Q[0],32,4,37,8,39,16);
    oval(ink,24,14,7);oval(K[2],24,14,6);oval(G[2],24,14,4);oval(white,23,13,3);rect(shine,21,12,3,2)
  }
  // Recorte del arco inferior.
  break}
 case 'chullo':case 'lana':{
  poly(A[1],10,18,15,8,25,4,37,3,47,8,52,16,52,21);
  poly(A[2],10,18,13,11,25,4,37,4,43,11,43,19);
  for(let i=0;i<5;i++)line(A[3],14+5*i,14,17+4*i,9,22+i*3,6);
  if(hat==='chullo'){
   oval(D[2],37,5,4);
   poly(B[1],44,19,52,19,51,38,47,43,45,38);line(B[3],46,24,47,38);gem(D,48,45,3)
  }
  poly(ink,8,15,21,12,44,14,54,18,53,27,36,23,19,22,8,25);
  poly(B[1],9,16,21,13,44,15,53,19,52,25,35,22,19,21,9,23);
  line(B[3],10,16,23,14,41,15,52,18);
  for(let i=0;i<7;i++){let x=13+i*6;gem(hat==='lana'?A:G,x,17+Math.floor(Math.abs(x-23)/7),2)}
  break}
 case 'cinta':case 'lentes':case 'visor':case 'corona':case 'velo':{
  const Q=hat==='velo'?A:hat==='corona'?G:D;
  poly(ink,8,18,20,16,41,17,54,21,54,28,38,24,20,23,8,25);
  poly(Q[1],9,19,20,17,41,18,53,22,53,26,38,23,20,22,9,24);
  line(Q[3],9,20,22,18,39,19,53,23);
  if(hat==='corona'||hat==='velo'){
   gem(G,24,20,5);gem(M,24,20,3);gem(Q,36,20,2);gem(Q,14,20,2);
   if(hat==='velo'){
    poly(B[0],4,40,6,18,15,6,32,2,50,7,58,20,59,50,50,40,49,22,41,15,23,10,13,16,9,29);
    line(A[2],5,38,9,17,16,9,29,6,46,11,54,21,56,40)
   }
  }else if(hat==='cinta'){gem(B,24,20,3);gem(B,34,20,2)}
  else for(let x of [17,35]){
   oval(ink,x,17,9,8);oval(G[1],x,17,8,7);
   oval(G[3],x-1,16,7,6);oval(ink,x,17,6);oval(K[2],x,17,5);
   poly(pal.celeste[1],x-5,16,x-2,12,x+2,12,x+4,14,x-3,20);
   line(white,x-4,16,x-1,13,x+1,13);line(pal.celeste[2],x-2,21,x+3,17)
  }
  break}
 case 'lazos':
  for(let x of t==='doble'?[14,45]:[46]){
   poly(D[1],x-7,4,x,9,x+7,5,x+6,16,x,12,x-6,15);
   line(D[3],x-6,6,x,10,x+6,7);gem(G,x,10,2)
  }
  break;
 case 'flor':flower(D[1],47,18,5);flower(D[3],46,17,4);gem(G,46,17,2);break;
 case 'brote':poly(A[0],30,9,32,2,40,1,38,6);poly(M[2],30,9,23,3,19,3,23,7);line(M[3],30,9,35,4);break;
 case 'aguja':case 'peine':
  line(G[3],39,22,54,4);line(G[2],40,22,55,4);
  gem(D,51,9,4);gem(G,45,16,3);line(G[2],53,12,53,28);gem(D,53,29,2);break;
 }
 return outline()
}

// Cabezas diseñadas a la resolución de juego. Origen bajo el flequillo.
function head(o,dir,closed,tilt,wind,hurt){
 const {id,S,H,A,B,D,style:t,hat,face:f,dress:g,size:z}=o;
 const side=dir===2,back=dir===1,bald=t==='calvo',fat=z===1;
 const curl=(x,y,n=3)=>{
  oval(H[0],x,y,n);oval(H[1],x,y-1,n-1);rect(H[2],x-1,y-2,2,2);dot(H[3],x-1,y-2)
 }
 if(t==='rodete')curl(side?6:1,-9,5);
 if(t==='doble'){curl(-8,-6,5);curl(8,-6,5)}
 if(t==='cola'&&!back){
  poly(H[0],4,-7,9,-12,13,-9,14+wind,1,12+wind,12,9,15,10,5,7,7);
  poly(H[1],5,-7,9,-11,12,-9,13+wind,1,11+wind,11,10,13,11,1);
  poly(H[2],6,-8,9,-10,11,-8,12+wind,-2,11+wind,4,10,-4);
  line(H[3],8,-9,10,-8,11,-6);
 }
 if(t==='melena'||t==='ondas'){
  poly(H[0],-9,-1,9,-3,11,10,7,9,6,11,-7,11,-8,8,-11,10);
  line(H[2],-9,3,-9,7);line(H[1],8,3,10,9);
  if(t==='ondas')for(let i=0;i<3;i++){curl(9,3+i*4);if(!side)curl(-9,3+i*4)}
 }
 if(hat==='velo'){oval(B[0],0,0,12);poly(B[1],-10,-5,10,-7,12,12,5,10,-10,12)}
 const wide=9+(fat?1:0);
 oval(ink,0,0,wide+1,10);oval(H[0],0,0,wide,9);
 // Orejas y mejillas.
 if(!back){
  const x=side?-3:0;
  if(!side){oval(S[1],-9,4,2);rect(S[2],-10,3,2,2)}
  oval(S[1],x,2,side?7:8,7);
  oval(S[2],x-1,2,side?6:7,6);
  rect(S[2],x-3,7,6,2);
  if(side)rect(S[2],-11,4,3,2);
  rect(S[3],side?-9:-7,0,3,3);
  if(!side)rect(S[1],5,5,3,1);
  rect(S[1],side?-7:-7,5,2);
  if(f==='pecas'){dot(S[0],-6,5);dot(S[0],-4,5);if(!side)dot(S[0],5,5)}
  if(f==='marca'){line(S[0],side?-4:6,-2,side?-6:4,5)}
  if(f==='lunar')dot(ink,side?-4:6,6);
  if(f==='larga'||f==='barba'||f==='bigote'){
   let m=side?-7:0;
   if(f!=='bigote'){
    const n=f==='larga'?14:10;
    poly(H[0],side?-10:-8,5,m,8,side?1:8,4,side?0:7,8,m,n,side?-10:-6,9);
    poly(H[1],side?-10:-7,6,m,8,side?0:7,5,m+2,n-3,m,n-1,side?-10:-5,9);
    line(H[2],m-2,9,m,n-2,m+3,9)
   }
   poly(H[0],m-4,8,m-2,6,m+2,6,m+4,8,m,7);
   line(H[2],m-3,7,m-1,6,m+1,6,m+3,7)
  }else if(hurt){rect(S[0],x-1,7,3);rect(ink,x,6,1,2)}
  else if(closed&&tilt){rect(S[0],x-1,7,2)}
  else rect(S[0],side?-9:-1,7,side?2:3);
  oval(S[1],side?1:9,4,2);rect(S[2],side?0:8,3,2,2);
  dot(S[0],side?1:9,4);
  if(f==='aro'||f==='lunar'||t==='cola'||g==='capa')gem(D,side?1:9,6,1);
  for(let a of side?[-7]:[-5,4]){
   const u=side?1:a<0?-1:1;
   if(hurt){line(ink,a+u,1,a-u,3,a+u,4)}
   else if(closed){line(ink,a-1,3,a,4,a+2,4);dot(ink,a+2,3)}
   else if(f==='sereno'){
    rect(white,a-1,2,4,2);rect(ink,a-1,1,4);rect(ink,a,2,2,2);
    dot(G[1],a,3);dot(shine,a,2)
   }
   else {
    rect(white,a-1,1,4,4);rect(ink,a-1,0,4,1);dot(ink,a+2*u,0);
    rect(ink,a-1,1,3,4);rect([M,pal.azul,pal.nogal,G][(id+1)%4][2],a,4,2);dot(ink,a+2,4);
    dot(shine,a,1);
    if(f==='severa')line(ink,a-2*u,1,a+u,0)
   }
   if(f==='gafas'||f==='monoculo'&&(side||a>0)){
    line(ink,a-3,0,a-2,-1,a+2,-1,a+3,0,a+3,4,a+2,5,a-2,5,a-3,4,a-3,0);
    line(G[3],a-2,0,a-2,1);
    if(!side&&f==='gafas')rect(ink,-2,1,4);
    if(side)rect(ink,-4,1,5)
   }
  }
 }
 // Casco de pelo y cortes sobre la frente.
 if(!bald){
  if(back){
   oval(H[0],0,0,wide,9);oval(H[1],0,-2,wide,7);
   poly(H[1],-9,0,-6,7,-5,5,-1,8,2,5,6,7,9,-2);
   poly(H[2],-9,-3,-6,-8,2,-9,7,-6,7,-4,3,-6,-3,-5,-7,-2);
   line(H[3],-7,-5,-4,-7,0,-7);line(H[2],-6,1,-4,4,-3,5);
   if(['ondas','melena'].includes(t)){
    poly(H[0],-10,-3,8,-4,10,10,6,9,6,12,0,10,-6,12,-6,9,-10,11);
    poly(H[1],-9,-3,6,-5,8,8,5,7,2,9,-3,7,-7,9);
    for(let i=-6;i<=4;i+=3)line(H[2],i,-4,i+1,1,i,5)
   }
  }else{
   poly(H[0],-10,1,-10,-3,-7,-8,-2,-10,4,-9,9,-6,10,-1,8,3,6,-1,1,-3,-6,-2);
   poly(H[1],-10,-1,-9,-5,-5,-9,2,-10,7,-7,9,-2,6,-1,3,-4,-5,-4);
   poly(H[2],-9,-3,-7,-7,-2,-9,4,-8,6,-6,0,-7,-6,-4);
   line(H[3],-6,-6,-3,-8,0,-8);
   if(side){
    poly(H[0],-7,-6,8,-5,9,3,5,8,3,7,1,3,-2,4,-2,0);
    poly(H[1],-6,-7,3,-7,8,-4,8,1,5,5,4,2,1,1,-1,2,-2,-2);
    poly(H[2],-2,-7,3,-7,7,-4,6,-2,3,-4,1,-3);
    line(H[3],1,-6,4,-5);line(H[2],5,0,6,2,7,0)
   }
   if(['raya','trenza','cola','rodete','melena','ondas'].includes(t)){
    let x=side?-3:2;
    poly(H[0],-10,2,-9,-4,x,-8,x+1,-5,x-4,-1,x-3,-3,-8,0);
    poly(H[1],-9,-1,-8,-5,x,-8,x,-5,-6,-2);
    line(H[2],-9,-2,-6,-5,x,-7);line(H[3],-7,-4,-4,-6);
    poly(H[0],x,-6,x+4,-6,x+7,-1,x+6,4,x+4,0);
    poly(H[1],x,-6,x+3,-6,x+6,-2,x+6,1,x+3,-2);
    line(H[2],x+1,-5,x+4,-3,x+5,-3);
    if(t==='melena'){
     poly(H[0],x+5,-5,x+8,-3,x+8,7,x+5,9);
     rect(H[1],x+6,-2,2,9);rect(H[2],x+6,0,1,5)
    }
   }else if(t==='corto'||t==='mechon'||t==='doble'){
    poly(H[0],-11,1,-9,-5,-2,-7,4,-4,6,0,1,-2,-2,1,-2,-2,-7,0,-5,-2);
    poly(H[1],-9,-1,-7,-5,-1,-6,3,-4,4,-2,0,-4,-1,-1,-1,-3,-5,-2,-4,-4);
    line(H[2],-8,-3,-4,-5,0,-5);
    if(t==='mechon'){poly(H[1],6,-5,11,-6,9,-3,12,-3,9,1,7,0);line(H[2],8,-4,10,-5)}
   }
  }
  if(t==='cresta'){
   poly(H[0],-11,0,-8,-4,-12,-3,-6,-8,-7,-10,-3,-10,3,-13,8,-10,9,-7,3,-5,-1,-2,-1,-4);
   poly(H[1],-9,-2,-6,-6,-9,-5,-2,-9,3,-12,7,-10,0,-6,-3,-3,-3,-5);
   line(H[2],-8,-4,-3,-8,3,-10,4,-10);line(H[3],-4,-7,-2,-8)
  }
  if(t==='rizo'){
   for(let [x,y] of [[-9,-4],[-7,-7],[-2,-9],[3,-8],[8,-6],[9,-2],[3,-4],[-3,-4]])curl(x,y,4);
   if(back)for(let x=-8;x<=8;x+=4)curl(x,2,4)
  }
  if(t==='cola'&&back){
   poly(H[0],0,-8,4,-7,6,1,5+wind,9,1+wind,15,-1,12,-4,13,-6,5,-5,-3);
   poly(H[1],0,-7,3,-6,5,1,4+wind,8,1+wind,12,0,9,-3,11,-5,3,-4,-4);
   poly(H[2],-2,-6,1,-7,3,-4,4,2,2,0,0,2,-3,6,-4,0);
   line(H[3],-3,-3,0,-5,2,-3);line(H[2],1,4,2,8,1,10)
  }
  if(t==='trenza'){
   const x=back?0:side?8:9;
   for(let i=0;i<4;i++)curl(x+(i%2?1:-1)+Math.floor(wind*i/3),5+i*4,3);
   rect(D[2],x-1+wind,18,5,2);rect(H[1],x+wind,20,3,2)
  }
 }else{
  oval(back?S[1]:S[2],0,-5,9,5);
  oval(S[3],-4,-7,3,1);rect(white,-6,-7,2);
  if(back){oval(S[1],0,0,9,9);oval(S[2],-1,-3,8,6);oval(S[3],-4,-6,3,2)}
  if(f==='larga'){curl(8,-2,4);curl(-9,-3,3);if(!back)rect(S[1],-4,-3,6);else{oval(H[1],0,5,8,4);rect(H[2],-8,2,17,4);rect(H[3],-6,3,7)}}
 }

 // Tocados.
 const i=side?-6:0;
 switch(hat){
 case 'gorra':case 'plato':case 'casco':case 'ala':{
  const Q=hat==='ala'?C:hat==='casco'?G:hat==='gorra'&&id===1?pal.jade:A;
  poly(ink,-11,-4,-9,-9,-4,-13,4,-13,9,-10,11,-5,11,-2,7,-3,2,-4,-7,-3);
  poly(Q[0],-10,-4,-8,-9,-4,-12,4,-12,8,-9,10,-5,10,-3,1,-5);
  poly(Q[1],-10,-4,-8,-9,-4,-12,3,-12,8,-8,8,-4,1,-5);
  poly(Q[2],-10,-5,-8,-9,-4,-12,1,-12,5,-8,5,-5);
  line(Q[3],-9,-6,-7,-9,-4,-11,0,-11);
  if(hat==='gorra'||hat==='plato'){
   rect(Q[1],-1,-14,4,2);rect(Q[3],-1,-14,2);
   line(Q[0],3,-11,6,-7,6,-4);
   if(back){rect(Q[0],-9,-5,19,3);rect(K[0],-3,-5,7,4);rect(Q[2],-4,-2,9);dot(G[2],4,-2)}
   else {
    poly(ink,-10+i,-3,-5+i,-5,4+i,-5,10+i,-3,9+i,-1,0+i,-2,-9+i,-1);
    poly(Q[0],-10+i,-3,-5+i,-5,4+i,-5,9+i,-3,4+i,-3,-9+i,-2);
    line(Q[3],-10+i,-3,-6+i,-5,3+i,-5,8+i,-3);
    gem(hat==='plato'?G:N,i,-8,2);dot(Q[0],i,-8)
   }
  }else if(hat==='ala'){
   oval(ink,0,-4,14,3);oval(Q[1],0,-4,14,2);rect(Q[3],-12,-5,20);
   rect(D[1],-9,-8,19,3);rect(D[3],-8,-8,14);
   const sign=back?-1:1;
   if(id===25){
    flower(D[2],sign*6,-9,3);
    flower(white,sign*10,-6,2);
    dot(G[1],sign*10,-6)
   }else{
    poly(M[1],6*sign,-7,9*sign,-12,12*sign,-13,11*sign,-10);
    line(M[3],6*sign,-7,11*sign,-12)
   }
  }else{
   rect(Q[0],-11,-5,23,3);rect(Q[3],-11,-5,20);
   if(!back){oval(ink,i,-6,4);oval(K[2],i,-6,3);oval(G[2],i,-6,2);rect(white,i-1,-7,2,2)}
  }
  break}
 case 'lana':case 'chullo':{
  poly(A[1],-10,-4,-9,-9,-3,-12,4,-12,9,-9,10,-4);
  poly(A[2],-10,-4,-9,-8,-3,-12,3,-12,6,-6);
  for(let k=-7;k<5;k+=3)line(A[3],k,-7,k+2,-10);
  if(hat==='chullo'){oval(D[1],2,-13,2);rect(B[2],8,-5,3,11);gem(D,9,7,1)}
  rect(B[1],-11,-6,23,5);rect(B[3],-10,-6,20);
  for(let x=-8;x<=8;x+=4)gem(hat==='lana'?A:G,x,-4,1);
  break}
 case 'cinta':case 'corona':case 'visor':case 'lentes':case 'velo':{
  const Q=hat==='corona'?G:hat==='velo'?A:D;
  rect(Q[0],-10,-5,21,4);rect(Q[2],-10,-5,20,2);rect(Q[3],-8,-5,13);
  if(hat==='velo'){
   poly(B[0],-12,7,-11,-6,-7,-11,0,-13,8,-11,11,-6,12,10,9,4,7,-5,0,-9,-7,-6);
   line(A[2],-11,2,-9,-7,-3,-11,4,-11,9,-7,11,4);
   if(back)oval(B[1],0,0,10,10)
  }
  if(!back){
   if(hat==='visor'||hat==='lentes'){
    for(let x of side?[-7,1]:[-5,5]){
     oval(ink,x,-5,4);oval(G[2],x,-5,3);oval(pal.azul[1],x,-5,2);rect(pal.celeste[2],x-1,-6,2,2);dot(white,x-1,-6)
    }
   }else gem(hat==='cinta'?B:M,i,-4,2)
  }
  break}
 case 'lazos':for(let x of t==='doble'?[-7,7]:[back?0:7]){
  poly(D[1],x-3,-11,x,-9,x+3,-11,x+3,-6,x,-8,x-3,-6);gem(G,x,-8,1)
 }break;
 case 'flor':{
  const x=back?-7:7;
  flower(D[2],x,-6,3);
  oval(G[0],x,-6,2);oval(G[3],x,-6,1);dot(white,x,-7);
  break
 }
 case 'aguja':case 'peine':{
  const sign=back?-1:1;
  line(G[3],4*sign,-4,11*sign,-13);gem(D,9*sign,-9,2);
  rect(G[2],10*sign,-8,1,6);gem(G,10*sign,-2,1);break
 }
 case 'brote':poly(M[1],-2,-10,0,-15,4,-15,3,-12);line(M[3],-2,-10,2,-14);poly(M[2],-2,-10,-6,-14,-3,-14);break;
 }
}
// Cada objeto se dibuja a mano, centrado en la muñeca.
function item(o,x,y,p){
 const {A,B,D,prop}=o;
 tx+=x;ty+=y;
 const handle=(c=pal.nogal)=>{rect(ink,-2,-7,4,11);rect(c[2],-1,-7,2,10);rect(c[3],-1,-7,1,8)};
 switch(prop){
 case 'abanico':{
  const n=[2,4,6,6,5,2][p];
  poly(ink,0,2,-n,-5,-n+3,-8,0,-9,n-3,-8,n,-5);
  poly(C[2],0,1,-n,-5,-n+3,-8,0,-8,n-3,-8,n,-5);
  for(let i=-n;i<=n;i+=2)line(G[1],0,1,i,-7+Math.floor(Math.abs(i)/3));
  line(R[2],-n,-5,-n+3,-7,0,-8,n-3,-7,n,-5);gem(A,0,-3,2);break}
 case 'brujula':case 'medalla':case 'reloj':
  oval(ink,0,-6,2);dot(G[2],0,-6);oval(ink,0,-2,5);oval(G[1],0,-2,4);oval(G[3],-1,-3,3);oval(B[1],0,-2,3);
  if(prop==='brujula'){line(R[2],0,-2,p-2,-5);line(C[3],0,-2,2-p,1)}else if(prop==='reloj'){line(white,0,-4,0,-2,2,-2)}else gem(D,0,-2,2);
  dot(white,-2,-4);break;
 case 'prismaticos':
  for(let a of [-3,3]){rect(ink,a-2,-6,5,8);oval(ink,a,0,3);oval(M[2],a,0,2);dot(shine,a-1,-1);rect(K[2],a-1,-6,2,3)}break;
 case 'cristal':case 'gota':case 'semilla':case 'caracola':
  gem(prop==='gota'?pal.celeste:D,0,-3,4);line(white,0,-6,2,-4);
  if(prop==='caracola'){line(C[3],-4,-3,-4,0,1,1,3,-2,1,-4,-1,-3)}
  if(prop==='semilla'){poly(M[2],0,-6,-4,-9,-4,-7);line(M[3],0,-6,4,-9)}
  break;
 case 'radio':
  rect(ink,-3,-6,8,10);rect(K[2],-2,-5,6,7);rect(M[3],-1,-4,4,3);line(ink,-2,-6,-3,-12);dot(R[2],-3,-12);rect(ink,-1,0,4);break;
 case 'libro':case 'mapa':case 'sobre':
  rect(ink,-6,-6,13,9);rect(C[3],-5,-5,11,7);
  if(prop==='libro'){rect(D[1],-5,-5,10,6);rect(B[1],-5,-5,2,6);gem(G,1,-3,1)}
  if(prop==='mapa'){line(M[2],-3,-4,-1,-4,1,0,3,0);rect(R[2],3,-4,2,2)}
  if(prop==='sobre'){line(C[1],-5,-5,0,-1,5,-5);gem(R,0,-2,1)}
  break;
 case 'pluma':
  poly(ink,-1,0,0,-7,6,-11,5,-4);poly(C[3],0,-1,1,-6,5,-9,4,-4);line(G[2],-2,2,4,-7);break;
 case 'bombona':
  rect(ink,-3,-8,7,12);rect(N[1],-2,-7,5,10);rect(white,-2,-7,2,9);rect(A[1],-3,-5,7,2);rect(G[2],-1,-10,3,2);break;
 case 'remo':
  handle();poly(C[0],-3,-7,-3,-13,1,-14,2,-7,-1,-6);rect(C[2],-2,-12,3,6);rect(C[3],-2,-12,1,4);break;
 case 'sello':case 'micro':
  handle();oval(ink,0,-6,3);oval(prop==='sello'?R[2]:N[1],0,-6,2);rect(white,-1,-7,2);if(prop==='sello')rect(G[2],-4,1,8,2);break;
 case 'pico':
  handle();poly(ink,-6,-5,-4,-9,2,-10,6,-8,6,-6,1,-8,-4,-7);line(N[2],-5,-7,-3,-9,1,-9,5,-8);break;
 case 'farol':
  oval(ink,0,-8,3);rect(ink,-4,-7,9,10);rect(G[1],-3,-6,7,8);rect(G[3],-2,-5,5,6);rect(white,-1,-4,2,4);rect(R[1],-4,-7,9);break;
 case 'llave':case 'llaveoro':{
  const F=prop==='llave'?N:G;handle(F);oval(ink,-1,-8,4);oval(F[2],-1,-8,3);oval(K[1],-1,-9,1);rect(F[2],0,1,3,2);
  if(prop==='llave')rect(K[1],-2,-12,3,4);break}
 case 'cinta':case 'cuerda':case 'nudo':
  for(let k=0;k<3;k++){oval(D[1],k-1,-3+k,5,4);oval(B[1],k-1,-3+k,3,2)}
  line(D[3],-4,-5,-1,-6,3,-4,5,0,3,4);break;
 case 'vela':
  rect(ink,-2,-5,5,8);rect(C[3],-1,-5,3,7);oval(G[2],0,-8,2,3);dot(white,-1,-7);break;
 case 'maletin':
  oval(ink,0,-5,3);rect(ink,-6,-4,13,8);rect(R[1],-5,-3,11,6);rect(white,-2,-1,5);rect(white,0,-3,1,5);break;
 case 'campana':
  oval(ink,0,-3,4);rect(G[2],-3,-5,7,6);rect(G[1],-5,0,11,2);rect(G[3],-2,-5,2,5);dot(G[2],0,2);break;
 case 'flor':
  rect(M[1],0,-5,2,8);line(M[3],0,1,-4,-2);flower(D[2],0,-6,3);break;
 case 'regadera':
  oval(ink,-2,-4,4);poly(M[1],-5,-4,1,-4,4,-7,6,-6,2,1,-5,1);rect(M[3],-4,-3,2,4);dot(pal.celeste[2],6,-4);break;
 case 'tubo':
  rect(ink,-2,-9,5,12);rect(N[2],-1,-8,3,9);rect(M[2],-1,-5,3,6);rect(white,-1,-7,1,6);rect(ink,-3,-10,7,2);break;
 case 'lupa':
  handle();oval(ink,0,-7,5);oval(G[2],0,-7,4);oval(pal.celeste[1],0,-7,3);line(white,-2,-7,0,-9,1,-9);break;
 case 'barco':
  poly(ink,-6,-3,-3,-2,0,-7,3,-2,6,-3,3,1,-3,1);
  poly(C[3],-5,-2,5,-2,3,0,-3,0);poly(N[2],-2,-3,0,-6,2,-3);break;
 default:throw Error(prop);
 }
 tx-=x;ty-=y
}

const clips={},w=40,h=48;
let col=0;
for(let [clip,n] of Object.entries({idle:4,walk:4,run:6,interact:4,action:6,sleep:4,hit:4,blink:3}))clips[clip]=Array.from({length:n},()=>col++);
function sprite(o,d,clip,p){
 const {id,S,H,A,B,D,dress:g,size:z}=o;
 const short=z===-2, fat=z===1,back=d===1,side=d===2,
       walk=clip==='walk',run=clip==='run',sleep=clip==='sleep',hit=clip==='hit',
       act=clip==='action',reach=clip==='interact',blink=clip==='blink',
       move=run||walk,closed=(blink&&p===1)||sleep;
 const bounce=run?[-1,-2,0,-1,-2,0][p]:walk?[0,1,0,1][p]:act?[1,0,-1,-1,-1,0][p]:hit?[0,-2,-1,0][p]:sleep?3:reach?[0,1,2,1][p]:0;
 const step=run?[5,2,-3,-5,-2,3][p]:walk?[3,0,-3,0][p]:0;
 const swing=run?[-1,0,1,2,1,0][p]:walk?[1,0,-1,0][p]:p%2;
 const breath=move?0:blink?[0,1,0][p]:sleep?[1,0,0,1][p]:clip==='idle'?[1,0,0,1][p]:0;
 const cx=20+(hit&&p===1?2:0),cy=sleep?34+Number(short):27+(short?4:z===-1?2:0)+bounce;
 const W=(side?4:6)+z,T=sleep?6:9+Math.min(z,0);
 start(w,h,cx,cy);
 // Piernas y botines.
 function leg(a){
  const s=step*a*(back?-1:1),x=side?0:a*(fat?4:3);
  const u=sleep?(side?-10+a*2:a*7):side?-s:x;
  const lift=(run?(a===1?[0,1,3,4,3,1]:[4,3,1,0,1,3])[p]:walk?(a===1?[0,0,2,1]:[2,1,0,0])[p]:0);
  const base=45-cy-lift+(run?Math.min(0,bounce):0)+(hit?bounce:0);
  const L=g==='falda'?S:B;
  poly(ink,x-3,T-2,x+2,T-2,u+2,base-2,u-3,base-2);
  poly(L[0],x-2,T-2,x+1,T-2,u+1,base-2,u-2,base-2);
  line(L[2],x-2,T-1,u-2,base-3);
  const toe=u+(side?-2:a);
  rect(ink,u-3,base-4,6,5);rect(ink,toe-3,base-2,6,3);
  rect(K[2],u-2,base-3,4,3);rect(K[1],toe-2,base-1,4);rect(C[1],u-2,base-3,4);
  rect(N[1],toe-2,base-1,2);
  if(id===19){
   rect(S[1],u-2,base-3,4,3);rect(S[2],toe-2,base-1,4);
   rect(G[3],u-2,base-3,4)
  }
 }
 if(!sleep||back){leg(-1);leg(1)}
 const arm=(a,far)=>{
  const x=side?(far?-2:1):(back?-a:a)*(W+1);
  let u=side?x+step*a:x+Math.sign(x),v=T-1-Math.round((side?Math.abs(step)/2:step*a/2));
  if(clip==='idle'&&p>=2)v--;
  if(blink&&p===2)v--;
  if(sleep){u=side?-7:a*(back?-7:5);v=T+breath}
  if((act||reach)&&!far){
   u=side?-9:back?-11:10;
   v=act?[7,5,2,1,2,4][p]:[7,4,2,5][p];
   if(act){
    const read=['libro','sobre','mapa','brujula','medalla','prismaticos','radio','reloj'].includes(o.prop);
    const cast=['abanico','cinta','cuerda','campana','pico','regadera','remo'].includes(o.prop);
    if(read){
     v=[8,6,4,3,4,5][p];
     if(!side&&!back)u=[8,7,4,1,3,6][p]
    }
    if(cast){
     v=[8,4,0,-2,1,5][p];
     if(!side&&!back)u=[8,10,11,11,9,7][p]
    }
    if(back)u=-12;
    if(side)u=-11
   }
   if(reach)u+=Math.sign(u)*[0,2,4,2][p]
  }
  if(hit&&p<3){u=side?-7:x+4*Math.sign(x);v=[5,0,1][p]}
  const X=Math.round((x+u)/2),Y=Math.round(v/2)+1;
  const cloth=g==='kimono'||g==='capa'?B:A;
  line(ink,x,1,X,Y,u,v);
  for(let j=0;j<=5;j++){
   const k=j/5,dx=Math.round(x+(u-x)*k),dy=Math.round(1+(v-1)*k);
   oval(ink,dx,dy,fat?4:3)
  }
  for(let j=0;j<=4;j++){
   const k=j/5,dx=Math.round(x+(u-x)*k),dy=Math.round(1+(v-1)*k);
   oval(cloth[1],dx,dy,fat?3:2);rect(cloth[2],dx-1,dy-1,2,2)
  }
  rect(D[2],u-2,v-2,4,2);
  oval(S[0],u,v,2);rect(S[2],u-1,v-1,3,3);dot(S[3],u-1,v-1);
  if(act&&!far&&p>0){
   item(o,u,v,p);
   if(['libro','sobre','mapa'].includes(o.prop)){
    // El pulgar se apoya sobre la tapa y los dedos rodean el borde inferior.
    const grip=u+3;
    line(ink,grip,v+2,grip+3,v+2,grip+4,v+1);
    rect(cloth[2],grip+2,v+1,2,1);
    oval(ink,grip,v+2,3,2);oval(S[1],grip,v+2,2,1);
    rect(S[2],grip-1,v,2,3);dot(S[3],grip-1,v)
   }else rect(S[2],u-2,v+1,3,2);
   if(p===2||p===3||p===4){
    let q=side||back?-16:16,b=v-8-(p-2)*3;
    rect(white,q-1,b,3);rect(white,q,b-1,1,3);dot(D[3],q-2,b+4)
   }
  }
 };
 arm(-1,true);
 if(g==='capa'||g==='viaje'){
  if(g==='capa'){
   poly(B[0],-W,0,W,0,W+3+swing,T+6,4,T+4,-3,T+6,-W-3,T+5);
   poly(B[1],-W,2,W,1,W+2+swing,T+5,2,T+3,-W-2,T+4);
   line(D[2],-W-2,T+4,2,T+3,W+2+swing,T+5);
  }else{
   poly(D[1],0,1,W+6,2+swing,W+4,4+swing,W+7,7+swing,W+1,6+swing)
  }
 }
 // Volumen del torso y ribetes.
 const skirt=['falda','kimono','tunica','bata','chal','delantal'].includes(g);
 const n=sleep?T+2:skirt?T+4:T+1,l=W+(skirt?3:0);
 poly(ink,-W,0,W,0,l,n,0,n+1,-l,n);
 poly(A[0],-W+1,0,W-1,0,l-1,n-1,0,n,-l+1,n-1);
 poly(A[1],-W+1,0,W-2,0,l-2,n-2,0,n-1,-l+1,n-2);
 poly(A[2],-W+1,0,1,0,1,n-2,-l+2,n-2);
 line(A[3],-W+1,2,-l+2,n-3);
 if(skirt){line(D[2],-l+1,n-2,0,n-1,l-1,n-2);line(A[0],2,6,3,n-1)}
 switch(g){
 case 'poncho':case 'chal':
  poly(B[0],-W-1,0,W+1,0,W+4,T-2,0,T+2,-W-4,T-2);
  poly(A[2],-W,0,W,0,W+3,T-3,0,T,-W-3,T-3);
  poly(A[1],1,2,W,1,W+3,T-3,1,T);
  line(D[2],-W-2,T-4,0,T-1,W+2,T-4);
  line(B[1],-W,2,0,T-3,W,2);
  for(let a of [-1,1])gem(B,a*5,T-4,1);
  if(!back)gem(D,0,4,2);
  break;
 case 'peto':case 'delantal':
  rect(B[0],-W+2,3,2*W-3,n-3);rect(B[2],-W+2,3,2*W-5,n-4);
  for(let a of [-1,1]){rect(B[1],a*(W-2)-1,0,2,5);dot(G[3],a*(W-2),4)}
  rect(B[0],-2,6,5,2);rect(B[3],-2,6,4);break;
 case 'banda':case 'kimono':case 'bata':case 'tunica':
  if(!back){
   poly(B[1],-W,-1,W,-1,0,6);
   line(A[3],-W,0,0,6,W,0);line(D[2],0,6,W,1);
  }
  rect(B[0],-W,T-3,W*2+1,4);rect(D[2],-W,T-3,W*2,2);if(!back)gem(G,0,T-2,id===4?3:1);else if(g==='kimono'){rect(D[1],-4,T-4,9,4);gem(G,0,T-2,2)}break;
 case 'falda':
  rect(B[1],-W,T-3,W*2+1,3);gem(D,0,T-2,2);
  line(B[3],-W,0,0,4,W,0);break;
 default:
  if(!back){rect(B[0],0,1,2,T);rect(D[2],0,2,1,T-1)}
  rect(B[0],-W,T-1,W*2+1,2);rect(G[2],-1,T-1,3,2);
  if(g==='chaleco')for(let a of [-1,1]){rect(B[1],a*(W-2)-1,1,3,6);dot(D[3],a*(W-2),5)}
  if(g==='viaje'||g==='buzo'||g==='capa'){
   let scarf=g==='viaje'?D:B;
   poly(scarf[0],-W-1,-1,W+1,-1,W,3,0,5,-W,3);
   poly(scarf[2],-W,-1,W,-1,W,2,0,4,-W,2);
   line(scarf[3],-W,1,0,3,W,1);
   if(!back&&g!=='viaje')gem(D,0,4,2)
  }
 }
 if(g==='viaje'){
  const Q=id===1?pal.nogal:B;
  if(!side)for(let a of [-1,1]){rect(Q[0],a*(W-2)-1,2,3,6);rect(Q[2],a*(W-2),2,1,6)}
  if(back||side){
   let x=side?6:0;
   rect(ink,x-4,1,10,10);rect(Q[1],x-3,2,8,8);rect(Q[2],x-3,2,7,4);
   rect(Q[3],x-3,2,6);rect(G[2],x,5,2,3)
  }
 }
 if(sleep&&!back){
  // Rodillas flexionadas delante del cuerpo, con los talones en el suelo.
  for(const a of [-1,1]){
   const knee=side?-6+a:a*5;
   oval(ink,knee,7,4,3);oval(skirt?A[1]:B[1],knee,7,3,2);
   leg(a)
  }
 }
 const behind=back&&(act||reach||sleep);
 if(behind||!side&&!act&&!reach)arm(1,false);
 tx+=(side&&run?-2:0)+(side&&reach?-1:0)+(sleep?(side?-2:back?2:-2):0);
 ty+=-9+breath+(sleep?-1:0)+(reach&&p===2?1:0);
 head(o,d,closed,sleep,swing,hit&&p<3);
 tx=cx;ty=cy;
 if(!behind&&(side||act||reach))arm(1,false);
 if(hit&&p<3){
  const x=-14+p,y=-14-p*2;
  rect(G[3],x-2,y,5);rect(white,x,y-2,1,5);
  dot(white,x-3,y+4);dot(G[2],x+3,y-3)
 }
 if(sleep){
  const x=side?14-p:-15+p,y=-28-p;
  line(N[3],x-2,y,x+2,y,x-2,y+4,x+2,y+4)
 }
 return outline()
}

// Grilla reutilizable. El centro del signo + corresponde al pivote (20,46).
const grid=start(w*col,h*3),colors=[M,pal.azul,R,G,pal.violeta,N,pal.rosa,pal.musgo];
for(let [j,frames] of Object.values(clips).entries()){
 for(let y=0;y<3;y++)for(let c of frames){
  tx=w*c;ty=h*y;
  rect(colors[j][1],0,0,w,1);rect(colors[j][1],0,1,1,h-1);
  if(c===frames[0])rect(colors[j][3],0,0,2,h);
  rect(colors[j][2],3,2,3+4*(c-frames[0]),2);
  for(let k=6;k<h-2;k+=3)dot(0xaadcc852,20,k);
  for(let k=2;k<w;k+=3)dot(0xaadcc852,k,46);
  rect(G[3],18,46,5);rect(G[3],20,44,1,4);dot(R[2],20,46);
 }
}
png('plantilla.png',grid);
const gallery=canvas(66*6*3,66*6*3,0x285363ff),people=canvas(40*6*4,48*6*4,0x386779ff),
     detail=canvas(40*7*3,48*6*3,0x326070ff),express=canvas(64*4*3,64*5*3,0x365972ff);
const cast=[],reported=[],uniquePeople=new Set(),uniqueFaces=new Set();
for(let o of elenco.map(parse)){
 const {id,name,role,bio,look}=o;
 const number=String(id).padStart(2,'0'),sheet=number+'.png',face=number+'-face.png';
 const body=canvas(w*col,h*3),faces=canvas(256,64),gx=(id-1)%6,gy=Math.floor((id-1)/6);
 for(let e=0;e<4;e++){
  let f=portrait(o,e);
  blit(faces,f,e*64,0);
  if(prueba)uniqueFaces.add(Buffer.from(f.d.buffer).toString('base64'));
  if(!e)blit(gallery,f,(1+gx*66)*3,(1+gy*66)*3,3);
  if(id<=5)blit(express,f,e*64*3,(id-1)*64*3,3)
 }
 for(let d=0;d<3;d++){
  for(let [clip,indices] of Object.entries(clips)){
   const distinct=new Set();
   for(let [p,c] of indices.entries()){
    let f=sprite(o,d,clip,p);
    blit(body,f,w*c,h*d);
    if(!d&&!c)blit(people,f,gx*40*4,gy*48*4,4);
    if(id<=6){
     const sample=[[0,0],[1,0],[2,0],[2,8],[0,20],[0,25],[0,29]].findIndex(([x,y])=>d===x&&c===y);
     if(sample>=0)blit(detail,f,sample*w*3,(id-1)*h*3,3)
    }
    if(prueba){
     distinct.add(Buffer.from(f.d.buffer).toString('base64'));
     if(!f.d.some(a=>a!==0)||f.d.some((a,k)=>a&&a!==ink&&(k<w||k>=w*(h-1)||k%w===0||k%w===w-1)))reported.push([id,d,clip,p,'borde'])
    }
   }
   if(prueba&&distinct.size<indices.length)reported.push([id,d,clip,distinct.size])
  }
 }
 if(prueba)uniquePeople.add(require('node:crypto').createHash('sha256').update(Buffer.from(body.d.buffer)).digest('hex'));
 png(sheet,body);png(face,faces);
 cast.push({id,name,role,bio,look,sheet:'cast/'+sheet,portrait:'cast/'+face,w,h,clips})
}
fs.writeFileSync(path.join(__dirname,'cast.js'),'// Generado por taller.cjs. Filas delante, detrás, izquierda. Retratos en orden neutro, alegría, tristeza y enojo.\nwindow.CAST = '+JSON.stringify(cast,null,0)+';\n');
png('retratos.png',gallery);png('personajes.png',people);
if(prueba){
 png('_muestra.png',detail);png('_gestos.png',express);
 if(uniqueFaces.size!==144||uniquePeople.size!==36||reported.length){
  throw Error(JSON.stringify({retratos:uniqueFaces.size,cuerpos:uniquePeople.size,alertas:reported.slice(0,10)}))
 }
 console.log('Verificado. No hay recortes, fotogramas vacíos ni cuadros repetidos dentro de un mismo ciclo.');
}
console.log(cast.length,'personajes,',cast.length*3*col,'fotogramas,',4*cast.length,'expresiones.');
