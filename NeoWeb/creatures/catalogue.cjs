// Neo · El cuaderno del Cauce
// El diseño canónico sigue en docs. Los apuntes de campo se indexan por especie.
const fs = require('node:fs')
const path = require('node:path')
const ideas = fs.readFileSync(path.join(__dirname,'../../docs/design/criaturas/IDEAS_150.md'),'utf8')
const clips = {
  idle:[0,1], walk:[2,3,4,5], action:[6,7,8,9],
  run:[10,11,12,13], interact:[14,15,16,15], sleep:[17,18], hit:[19,20], blink:[0,21,0]
}
const field = `
Claros húmedos|Rocío|Primer brote
Matorral del Cauce|Arándanos|Paso de zarza
Robledal viejo|Luz de verano|Refugio de copa
Troncos caídos|Ocre rojo|Golpe hueco
Cantera del norte|Arcilla tibia|Hombro firme
Desfiladero|Granito verde|Abrir paso
Sotobosque|Brotes|Mimetismo
Sauce joven|Savia|Vibración
Hojarasca|Polen rojo|Polvo de sueño
Charcos|Algas|Espiral
Nenúfares|Mosquitos|Salto de hoja
Lago hondo|Cangrejos|Voz del lago
Piedras al sol|Carbón|Rescoldo
Riscos calientes|Azufre|Cresta solar
Cráter antiguo|Basalto|Marea de lava
Circo glaciar|Vapor|Seis puntas
Bosque nevado|Moras blancas|Rastro de hielo
Cumbre boreal|Luz polar|Aurora
Copas bajas|Nueces|Hallazgo
Campanario|Semillas|Voz prestada
Torre abandonada|Ciruelas negras|Llamar bandada
Cascada chica|Musgo de agua|Salto de roca
Poza de jade|Truchas|Nado profundo
Nubes altas|Relámpagos|Vuelo de tormenta
Alcobas del valle|Sueños|Modorra
Dormitorios de la Academia|Sueños alegres|Proyección
Laguna de noche|Luz lunar|Vigilia
Taller del aserradero|Limaduras|Rosca
Rueda del molino|Cobre|Chispa doble
Cámara de máquinas|Corriente|Reinicio
Orilla del río|Gotas de lluvia|Rebote
Remanso de las memorias|Larvas|Pulso de agua
Troncos secos|Piñones tostados|Cola ardiente
Pinar de ceniza|Corteza seca|Cerco de brasas
Raíces|Lombrices|Excavación
Cantera vieja|Trufas|Garra de pico
Claro del sur|Mijo|Aviso de lluvia
Peñas del valle|Bayas de altura|Vista de cumbre
Sendero del Cauce|Semillas de ámbar|Mejillas de chispa
Pradera alta|Hierba tierna|Carrera de rayos
Flores silvestres|Néctar|Ronda
Colmena del roble|Jalea real|Corona de cera
Juncos|Lenteja de agua|Camuflaje
Cañaveral|Raíces tiernas|Nido oculto
Río abierto|Algas rojas|Lectura del cauce
Rápidos|Perlas de río|Desvío
Puentes al anochecer|Polillas|Luz de guía
Gruta de los ecos|Reflejos|Señuelo
Arena seca|Rocío|Tres púas
Quebrada del sol|Agua de lluvia|Flor anual
Bancos de grava|Plancton|Cierre rápido
Lecho del río|Nácar|Coraza
Orilla pedregosa|Nueces|Rompenueces
Remanso|Avellanas|Balsa
Bosque de robles|Bellotas|Reserva
Ramas altas|Piñones|Planeo
Fogatas apagadas|Ceniza|Antena
Sendero nocturno|Polen lunar|Falsa mirada
Guijarros|Algas|Paso lateral
Escollera|Mejillones|Pinza de roca
Barranco|Setas|Túnel
Cuevas bajas|Raíces|Guardia
Pastizal|Insectos|Ovillo
Chatarra del molino|Minerales|Erizo de acero
Césped húmedo|Néctar|Destello
Arboleda nocturna|Savia dulce|Baliza
Troncos mojados|Hojas|Huella de plata
Muros del fuerte|Liquen|Bastión
Hierba alta|Grillos|Sigilo
Raíces profundas|Lagartijas|Ojo de miedo
Pie de cascada|Larvas|Contracorriente
Nacimiento del río|Moscas|Salto dorado
Bajíos|Peces|Paciencia
Delta|Anguilas|Vuelo del alba
Claro ventoso|Hojas|Remolino
Valle del norte|Ráfagas|Vendaval
Pastizal|Tréboles|Serenata
Pradera de flores|Semillas|Arpegio
Claro de abedules|Brotes|Paso tímido
Bosque florido|Pétalos|Floración
Barro de lluvia|Arcilla|Absorción
Pantano|Turba|Burbujeo
Herrería|Hierro|Atracción
Molino viejo|Cobre|Polaridad
Cueva de sal|Cuarzo|Destello
Caverna irisada|Ópalo|Refracción
Callejón del pueblo|Sombras|Desaparecer
Monte cerrado|Luz de luna|Acecho
Campamento|Astillas|Encendido
Archivo de la Academia|Cera|Visión pasada
Lianas|Frutas|Balanceo
Dosel del bosque|Higos|Manto de hiedra
Orilla espumosa|Aire|Canto
Salto de agua|Espuma|Arcoíris
Ladera|Arena|Rodada
Cantera|Caliza|Derrumbe
Pinar|Grillos|Premonición
Roble de la memoria|Recuerdos|Archivo vivo
Risco lunar|Bayas|Aullido
Bosque plateado|Agua de luna|Guía de manada
Humus de roble|Hojas secas|Nube de esporas
Prado alto|Vapor|Niebla suave
Troncos huecos|Savia|Horquilla
Cementerio del bosque|Luz azul|Vela
Alero del templo|Brisa|Tañido
Helechos|Moscas|Hoja curva
Laguna|Flores de agua|Estanque
Valle del viento|Viento|Dínamo
Ruinas|Piedras talladas|Tres humores
Poza oscura|Tinta|Caligrafía
Cultivos|Paja|Susto
Pueblo|Manzanas|Ahorro
Fondo del río|Algas|Descarga
Loma nevada|Nieve|Helada
Dunas|Grillos|Emboscada
Cielo de verano|Deseos|Estela
Biblioteca|Papel|Pliegue
Terraplén|Hormigas|Blindaje
Lago|Plancton|Velo
Ramas|Corteza|Cien pasos
Sombra del roble|Sueños|Presagio
Cornisas|Grava|Estatua
Prado|Polen|Deriva
Dique|Sauce|Construcción
Ribera|Mosquitos|Giro rápido
Torre del reloj|Trigo|Hora exacta
Ladera volcánica|Carbón|Humareda
Gruta|Cal|Goteo
Río al alba|Susurros|Bruma
Pared de roca|Liquen|Espera
Cuevas heladas|Bayas heladas|Puño frío
Matorral|Moscas|Pigmento
Campamento|Fruta|Hurto
Sendero de tierra|Humus|Rodillo
Flores al amanecer|Rocío|Gota alada
Ruinas del Cauce|Musgo|Custodia
Campo de tréboles|Polen|Cosquillas
Granja|Granos|Diana
Dunas|Arena|Zambullida
Galería de la Academia|Reflejos|Retorno
Lago congelado|Peces|Deslizamiento
Isla de flores|Frutos rojos|Danza
Pozas profundas|Cangrejos|Mordisco
Aguas quietas|Algas|Inflarse
Océano de nubes|Vapor de río|Lluvia de recuerdos
Caldera del alba|Cenizas|Renacimiento
Filo de tormenta|Rayos|Trueno lejano
Nacimiento del Cauce|Memorias perdidas|Restaurar el cauce
Santuario de las raíces|Luz de luna|Jardín de huellas
Sueño del mundo|Silencio|Primer recuerdo`.trim().split('\n')
const lore = {
  1:'Sus hojas se inclinan hacia los pasos que el bosque recuerda.',
  31:'Si cae sobre un remo, repite la voz de su antiguo dueño.',
  33:'Cada brasa guarda el olor de una fogata distinta.',
  39:'Reconoce los recuerdos alterados por la Academia. Le cosquillean las orejas.',
  45:'Sus aletas tiemblan cuando pasa un recuerdo bajo el agua.',
  47:'Enciende su luz cuando alguien olvida el camino de vuelta.',
  145:'Cuando llueve, el pueblo vuelve a oír voces que el río se había llevado.',
  146:'Cada regreso le cuesta el recuerdo de su primer vuelo.',
  147:'Su trueno deshace por un instante el silencio impuesto por la Academia.',
  148:'En cada rama conserva una vida que la Academia quiso cambiar.',
  149:'Bajo sus flores se oyen las promesas hechas junto al río.',
  150:'Hay quien cree que el río entero corre bajo su párpado.'
}
if(field.length!==150) throw Error('Hay '+field.length+' notas')
module.exports=ideas.split(/\r?\n/).filter(s=>/^\| \d+ \|/.test(s)).map((s,i)=>{
  const [,num,ref,type,size,trait,idea,condition]=s.split('|').map(x=>x.trim())
  const id=+num, name=ref.replace(' ✓','')
  if(id!==i+1) throw Error('Ficha fuera de lugar')
  const [habitat,food,ability]=field[i].split('|')
  const [w,h]=size==='XS'?[32,32]:size.split(' × ').map(n=>n*32)
  const evolves=condition && condition!=='—' ? id+1 : null
  const file=String(id).padStart(3,'0')+'.png'
  return {id,name,type,bio:(idea+(lore[id]?' '+lore[id]:'')).replace(/; (.)/,(_,ch)=>'. '+ch.toUpperCase()).replace('Mítica: dicen','Dicen'),habitat,food,ability,trait,evolves,
    sheet:'creatures/sheets/'+file,template:'creatures/guides/'+file,w,h,clips,
    animated:true,size,condition:evolves?condition:null}
})
