# Neo · Plan original de integración en Unity

> **Documento histórico.** El importador y los motores de campaña, mapas, combate y progreso ya están en el proyecto. Seguí primero la [guía vigente](CAUCE.md). Las propuestas siguientes sirven como referencia para conectar las escenas físicas de la demo y migrar sus partidas.

Esta guía describe el trabajo pendiente en la máquina con Unity. El proyecto ya tiene menú, movimiento por casillas, bosque y guardado. [NeoWeb](../NeoWeb/index.html) es la referencia jugable del arte y el guion. Los nombres nuevos de herramientas, estados y carpetas son propuestas. El objetivo es conservar el bosque jugable y usar una escena narrativa reutilizable para los capítulos 2 a 9. Construir ocho mapas explorables sería una etapa adicional.

## 1. Prepará una copia de trabajo

Transferí la raíz con Assets, Packages, ProjectSettings, docs y NeoWeb, incluidos los archivos .meta y los PNG locales. Revisá `git status --short` antes de confiar en un clon porque puede haber contenido sin seguimiento. Guardá una copia del proyecto y del archivo neo-demo-save.json de Application.persistentDataPath.

Desde la raíz, con Node 24 y PowerShell, comprobá los originales. El taller humano vuelve a dibujar las hojas, por eso corre sobre una copia temporal. Si hubo retoques manuales compará además los PNG originales en la galería.

```powershell
node NeoWeb/creatures/check.cjs
node NeoWeb/story/story.test.cjs
$work = Join-Path $env:TEMP ("Neo-" + [guid]::NewGuid())
Copy-Item NeoWeb/cast $work -Recurse
Push-Location $work
try { node taller.cjs --prueba } finally { Pop-Location }
```

Esperá 150 especies, 36 humanos y 96 escenas. Ante un fallo, revisá los [originales humanos](../NeoWeb/cast/LEEME.md) y el [taller de criaturas](../NeoWeb/creatures/LEEME.md) antes de regenerar nada.

Usá Unity **6000.6.7f1** según [ProjectVersion.txt](../ProjectSettings/ProjectVersion.txt). Para aislar el guardado, con el proyecto cerrado iniciá el editor desde el mismo PowerShell. Ajustá la ruta si Hub instaló el editor en otra carpeta. Conservá el valor de la variable para probar Continuar y lanzá la build desde esa terminal.

```powershell
$env:NEO_DEMO_SAVE_PATH = Join-Path $env:TEMP ("neo-test-" + [guid]::NewGuid() + ".json")
& "C:\Program Files\Unity\Hub\Editor\6000.6.7f1\Editor\Unity.exe" -projectPath (Get-Location).Path
```

Abrí Assets/_Project/Scenes/Playable/DemoMenu.unity y probá Nueva partida, movimiento, guardado y Continuar en Visual32BosqueDelCauce. Registrá los errores previos. Trabajá primero en una copia de la escena.

## 2. Importá cuatro actores a mano

Creá Assets/_Project/NeoWeb/Art con subcarpetas cast, creatures/sheets y art. Copiá desde NeoWeb conservando esas rutas. Usá prefijos H y C en el catálogo para separar IDs numéricos iguales.

| Actor | Hoja | Retrato |
|---|---|---|
| H001 Álex | cast/01.png | cast/01-face.png |
| H002 Draconia | cast/02.png | cast/02-face.png |
| C005 Granugo | creatures/sheets/005.png | — |
| C043 Junquin | creatures/sheets/043.png | — |

1. Seleccioná las texturas. En Inspector elegí Sprite (2D and UI), Multiple, 32 Pixels Per Unit, Full Rect, Point, Compression None, Wrap Clamp y mipmaps desactivados. Conservá transparencia y resolución original. Aplicá los cambios.
2. En Sprite Editor elegí Slice → Grid By Cell Size, sin separación ni margen. Para humanos usá 40 × 48 px (35 columnas y 3 filas). Granugo usa 64 × 64 px y Junquin 32 × 32 px, ambos con 22 columnas y 3 filas. Para retratos usá 64 × 64 px (4 × 1). Confirmá siempre w y h en el catálogo.
3. Usá pivote Custom normalizado (0.5, 2/48) para cuerpos humanos y (0.5, 2/h) para criaturas. Ingresá el decimal correspondiente. El apoyo web está dos píxeles por encima del borde inferior. Centrá los retratos, de izquierda a derecha neutro, alegría, tristeza y enojo.
4. Numerá desde cero por fila y columna, por ejemplo H001_r0_c03. Aplicá, arrastrá un cuadro por actor a la escena y compará pies y tamaño con una casilla. Probá la animación de la sección 4 antes de multiplicar el trabajo. Reimportá y reiniciá Unity para comprobar referencias.

## 3. Automatizá la importación del catálogo

Generá una copia de datos fuera de Assets. Este ejemplo ejecuta los catálogos locales del repo con Node y deja intactos los originales.

```powershell
@'
const fs = require('node:fs');
global.window = {};
require('./NeoWeb/cast/cast.js');
require('./NeoWeb/creatures/creatures.js');
const campaign = require('./NeoWeb/story/campaign.json');
const humans = window.CAST, creatures = window.CREATURES;
if (humans.length !== 36 || creatures.length !== 150 || campaign.quests.length !== 96)
  throw Error('Revisar cobertura');
const file = require('node:path').join(require('node:os').tmpdir(), 'neo-' + Date.now() + '.json');
fs.writeFileSync(file, JSON.stringify({humans, creatures, campaign}), {flag:'wx'});
console.log(file);
'@ | node
```

Creá una herramienta en Assets/_Project/Editor que lea ese archivo y permita filtrar por los cuatro IDs del piloto. Procesá el lote entero después de validar la segunda importación. Usá clases serializables con campos públicos y arrays para JsonUtility. Modelá clips con ocho campos int[] y normalizá antes los valores nulos o campos opcionales que requieran distinguir ausencia de cero. El JSON aporta datos. Las reglas se portan en la sección 5.

- Generá un ScriptableObject por actor con ID, nombre, ficha, sprites por fila, clips y retratos o datos de especie. Resolvé sheet y portrait desde NeoWeb. Conservá type, trait, habitat, food, ability, evolves y condition. Validá referencias de evolución y unicidad dentro de cada grupo. Excluí plantillas, guías y láminas de resumen de la build.
- Leé las dimensiones **por especie**. Para una hoja de alto H, el rectángulo Unity de fila r y columna c es `Rect(c*w, H-(r+1)*h, w, h)`. Verificá el tamaño contra el PNG. Para Sauceano, 4224 × 576, elevá Max Size a 8192 también en el perfil de destino o dividí la hoja en bloques de columnas enteras si el dispositivo lo exige.
- Usá Sprite Editor Data Provider para cortes repetibles. Conservá los spriteID y pares nombre/ID existentes por clave estable. Actualizá los assets en su ruta, incluidos los del piloto, conservando cada .meta. Abortá ante IDs duplicados, rutas ausentes o índices fuera de rango. Compará el diff de dos ejecuciones consecutivas.
- Importá art/0.png como portada Single de 1672 × 941. Cortá art/1.png a 3.png en tres franjas verticalmente apiladas de 1024 × 512 cada una. Repetí con 4.png a 6.png para ilustraciones. Para capítulo i desde cero, elegí atlas `1 + floor(i/3)` o `4 + floor(i/3)` y fila superior a inferior `i % 3`. Mantené la relación de aspecto en UI.

## 4. Generá los clips y conectá el movimiento

Cada actor usa fila 0 frente, 1 espalda y 2 izquierda. Reflejá solo el perfil para derecha. Los índices son inclusivos. Las velocidades son una propuesta para juego. Para comparar con [la galería](../NeoWeb/gallery.js) igualá sus fps.

| Clip | Humanos | Criaturas | FPS | Bucle |
|---|---|---|---:|---|
| idle | 0–3 | 0–1 | 5 | Sí |
| walk | 4–7 | 2–5 | 8 | Sí |
| run | 8–13 | 10–13 | 12 | Sí |
| interact | 14–17 | 14,15,16,15 | 8 | No |
| action | 18–23 | 6–9 | 10 | No |
| sleep | 24–27 | 17–18 | 3 | Sí |
| hit | 28–31 | 19–20 | 10 | No |
| blink | 32–34 | 0,21,0 | 12 | No |

Creá 24 AnimationClip por actor. Animá SpriteRenderer.m_Sprite en el mismo objeto del Animator con claves en n/fps y duración total de N/fps. Verificá la duración del último cuadro y las repeticiones. Usá un Animator Controller base y un Animator Override Controller por actor. Volvé de los clips de una sola ejecución a la locomoción actual al terminar. Desactivá root motion.

Conservá raíz, colisiones y footprint. Asigná el hijo visual antes de iniciar [NeoGridMotor](../Assets/_Project/Scripts/World/NeoGridMotor.cs). Mantené sus booleanos RunHorizontal, RunUp, RunDown y los nombres de estados que busca FaceTowards. Para distinguir caminata y carrera agregá un parámetro de velocidad y para las acciones usá triggers. Guardá la última orientación al detenerse. Con Animator el motor ya cambia el signo de la escala X. Evitá sumar flipX y restablecé el signo positivo al volver a frente o espalda. En UI usá Image y cambiá su sprite con las mismas secuencias.

## 5. Portá las interfaces y las reglas de la historia

En esta copia local ya aparece `Assets/_Project/Scripts/CauceRpg/Campaign.cs`. Antes de programar, revisá qué reglas cubre y reutilizá los tipos de NeoCauce. Su CampaignBook corresponde al contenido de campaign.json, no al contenedor completo del ejemplo de exportación. Si transferís el proyecto por Git, verificá que el archivo viaje con los demás cambios locales.

Usá [campaign.json](../NeoWeb/story/campaign.json) para contenido, [story.js](../NeoWeb/story/story.js) para reglas y [neo.js](../NeoWeb/neo.js) para navegación. Contrastá el resultado con la [biblia narrativa](../NeoWeb/story/BIBLIA_NARRATIVA.md). Conservá el orden original de las 27 principales, 45 secundarias y 24 personales en 12 cadenas.

1. Creá una escena narrativa y agregala a Build Profiles junto con las escenas existentes, manteniendo el menú inicial. En un Canvas prepará introducción, lista de objetivos, diálogo, opciones, resultado, diario, salida y epílogo. Vinculá capítulo, paisaje y texto por índice. En cada línea buscá who por ID humano y face por índice. Limpiá el retrato si falta hablante. Usá creature para la especie.
2. Conectá galería, bestiario y archivo de lore al catálogo. Permití elegir actor, dirección, ciclo y velocidad. Al cerrar recuperá el diálogo previo. Para previsualizar capítulos creá estado descartable con guardado deshabilitado.
3. Implementá un servicio C# independiente de la UI. Indexá quests por id y agrupá por chapter, kind y chain. En capítulos abiertos ofrecé la primera principal incompleta más las opcionales disponibles. Exigí requires cuando exista. Habilitá la salida al completar las tres principales.
4. Al abrir, registrá seen para s11 y s12. Tras defer, conservá el pendiente y usá resume al retomar. Para el diálogo normal anteponé echoes según decisiones previas y la línea trusted si el vínculo alcanza 4 y who difiere de 1. En m93 mostrá la postura líder y las que pueden alcanzarla con ocho votos.
5. Validá disponibilidad e índice de opción. Aplazar deja la misión abierta. Al resolver, borrá el pendiente, registrá el índice, sumá bond al interlocutor y weight a la postura si vote es no negativo. Sumá reward a las gotas y registrá la decisión una sola vez. Para m93 usá resistance si la opción elegida pierde después del recuento.
6. Al cerrar el bosque aplicá la sección 6. Después elegí departures según la tercera principal del capítulo. Persistí el cierre. Para los cuatro finales gana el máximo de votos, con preferencia por la opción de m93 en empate y luego el primer máximo. Agregá epilogues por elección (índice 2 si falta), resultados de cadenas completas, nilo si el vínculo 6 alcanza 4 y last. Compará estado y textos con [las pruebas web](../NeoWeb/story/story.test.cjs).

## 6. Conectá el bosque físico con la campaña

**Decisión de integración propuesta.** Conservá el recorrido libre de la demo para partidas anteriores. En la campaña nueva, el bosque sigue siendo explorable y la salida a la Academia requiere las tres principales. Las decisiones del rescate y del medallón siguen siendo independientes y opcionales. Si el jugador se acerca al puente antes de tiempo, mostrá el objetivo pendiente y permití volver al mapa.

Usá [NeoForestStoryDirector](../Assets/_Project/Scripts/Story/NeoForestStoryDirector.cs) para los hechos del mapa y [NeoForestStoryProgress](../Assets/_Project/Scripts/Story/NeoForestStoryProgress.cs) para su persistencia. El servicio de campaña recibe esos hechos y registra sus efectos narrativos una sola vez.

| ID web | Punto de integración | Cuándo resolver |
|---|---|---|
| `m11` | Introducción de Elio, H003, y radio | Presentá la elección del parte al terminar la llegada. Evitá repetir la introducción. |
| `m12` | Tilo, H004, préstamo de C005 y roca de práctica | Guardá la opción como intención. Aplicá su resultado cuando la roca se desplace una casilla a la derecha. |
| `m13` | Puente y Caucel, C045 | Al llegar tras la práctica, presentá el aviso y registrá la elección antes de ofrecer salir. |
| `s11` | Draconia H002, Junquin C043 y Granugo salvaje C005 | Marcá visto con la persecución. La opción positiva se confirma en `OnRescue()` después de despejar las dos rocas, tres empujes al norte por roca. |
| `s12` | Encargo, recogida y devolución a Tilo | Conservá los tres hechos de `NeoMedallionProgress`. Confirmá el positivo solo al retornar éxito en `TryReturnMedallion()`. |
| Resto | Diario o NPC del capítulo | Mostrá secundarias y personales según disponibilidad. Incluí visitantes de otros capítulos por su ID. |

- Respetá el orden libre de exploración. Si el jugador vio el derrumbe antes de hablar con Tilo, ofrecé volver después del préstamo. Conservar el medallón o ir por ayuda permite retomar el encuentro. Un estado diferido debe seguir diferido al reabrir la conversación.
- En NeoWeb ver `s12` abre un pendiente porque el encuentro incluye el hallazgo. En Unity se puede aceptar el encargo sin tener el objeto, o recogerlo sin conocer al dueño. En el bosque físico marcá el pendiente penalizable solo cuando se cumplen **Accepted y HasMedallion**. Si falta una de las dos condiciones, dejá el resultado neutral al salir. Esta regla evita atribuirle al jugador una retención imposible.
- Al confirmar la salida, ejecutá una vez `CloseForest`, traducí Positive a opción 0, Negative a opción 1 de cierre y Pending a desconocido. Para un negativo aplicá el cierre de campaña con su pérdida de vínculo, sin ejecutar la opción de aplazamiento de nuevo. Conservá el préstamo durante todo el bosque.
- Integrá los cambios narrativos **antes** de la escritura que ya disparan `Commit()` y la devolución. Evitá cobrar dos veces la recompensa del anciano. El flujo actual llama a `ShowForestEnding()` y luego a créditos. Para v6 mostrá los párrafos del bosque, guardá la transición y pasá a Academia. Reservá los créditos de campaña para el noveno capítulo.

## 7. Guardá y recuperá la partida

[DemoBootstrap.cs](../Assets/_Project/Scripts/Core/DemoBootstrap.cs) ya concentra la lectura y la escritura. Extendé juntos `DemoSave`, `TryReadSave`, `ApplySave`, `WriteSave`, Nueva partida y Continuar. La selección de versión actual depende de la escena y del modo del bosque. Para v6 priorizá el modo campaña, incluso dentro del bosque. De lo contrario, un autosave puede volver a escribir v3 o v5 y perder decisiones.

| Versión | Tratamiento propuesto |
|---|---|
| 3 | Mantener los checkpoints de DemoLevel1 y su flujo de continuación. |
| 4 | Mantener el progreso previo del bosque y validar su checkpoint. |
| 5 | Conservar historia, colgante, piedras y posición. Un bosque ya cerrado sigue abriendo su desenlace original. |
| 6 | Nueva campaña con estado físico y narrativo. Restaurar capítulo y fase guardados antes de decidir qué escena cargar. |

Por defecto las partidas anteriores continúan en su formato. Ofrecé iniciar la campaña v6 desde Nueva partida con confirmación y copia recuperable. Las decisiones previas de la demo no contienen las tres elecciones principales de NeoWeb. Evitá inventar esos votos. El almacenamiento web `neo.cauce.v1` pertenece al navegador. El traslado de partidas entre navegador y Unity requeriría una función de exportación e importación aparte.

**Datos mínimos de v6**. Conservá los campos de demo relevantes, capítulo actual, escena de Unity, fase (`intro`, `hub`, `scene`, `result`, `outro`, `end`), misión activa, índice de línea, intención pendiente de una acción física, elecciones, aplazamientos, vínculos, cuatro votos, gotas, diario y párrafos de cierre. Validá IDs e índices contra el catálogo. Tratar la opción cero como elección válida es imprescindible.

**Reanudación segura**. Componé una instantánea completa antes de escribir. Usá el archivo temporal y reemplazo del guardado actual, con copia válida previa. Si falla la escritura, mantené el estado en memoria, avisá y ofrecé reintentar la misma instantánea. Restaurá el estado del encuentro sin repetir recompensas ni la persecución. En v6 la marca `forestClosed` por sí sola ya no decide Continuar. Al cargar un resultado o epílogo, reproducí el texto guardado.

## 8. Verificá cada entrega

| Etapa | Criterio para avanzar |
|---|---|
| 1. Preparación | Abren menú y bosque. Consola sin errores nuevos y guardado de prueba aislado. |
| 2. Piloto | Cuatro actores, ocho retratos, apoyo estable y controles de giro correctos tras reimportar. |
| 3. Catálogo | 36 humanos, 150 especies, 144 retratos, 13.680 cuadros de animación, 55 evoluciones y 19 imágenes narrativas contando la portada. |
| 4. Animación | 4.464 clips enlazados. Revisá en Play suelo, escalas, perfil derecho, sueño, impacto y regreso a reposo. |
| 5. Interfaces | Todos los retratos coinciden con hablante y emoción. El narrador limpia el retrato. Galería, diario y bestiario vuelven al punto de partida. |
| 6. Narrativa | 27 principales, 45 secundarias y 12 cadenas de dos encuentros. Repetí en C# las pruebas de [story.test.cjs](../NeoWeb/story/story.test.cjs) y compará votos, gotas, vínculos y textos. |
| 7. Bosque | Probá los nueve cruces de rescate y medallón. Sumá encargo sin recoger, objeto sin encargo, aplazar y volver, salida cancelada y guardado a mitad de empuje. |
| 8. Campaña | Nueve inicios de capítulo, cuatro finales, empates y continuaciones desde diálogo, resultado, salida del bosque y final. Las previsualizaciones preservan la partida real. |
| 9. Compilación | Compilá desde Build Profiles para Windows en una carpeta nueva. Probá Nueva partida y Continuar con v3–v6, un archivo dañado y un fallo de escritura controlado. Comprobá funcionamiento sin Node ni acceso a la carpeta de autoría. |

### Validadores que ya existen

- **Neo → Historia → Validar prototipo del bosque** ejecuta `NeoForestStoryValidation.Run()`. Para los nueve desenlaces del prototipo, invocá `NeoForestEndingValidation.Validate()` desde una utilidad de Editor y registrá su resultado.
- `NeoForestChapterValidation.ValidateRoutes()` requiere una escena con `NeoForestChapter` y tablero fuera de Play. Escribe un informe de rutas. `NeoForestChapterValidation.Run()` requiere ese componente, Play y `NEO_DEMO_SAVE_PATH` aislado. Esperá `Last.finished` y revisá `Last.error`. Son pruebas del flujo anterior. Aplican a escenas que tengan sus componentes.
- Para la nueva campaña agregá pruebas de edición sobre el servicio C# y de Play sobre la conexión con el director. Cerrá y reabrí Unity entre dos importaciones. Revisá referencias perdidas y cambios inesperados de archivos `.meta`.

### Si algo falla

| Síntoma | Qué comprobar |
|---|---|
| Frente y espalda intercambiados | Inversión del eje Y en el corte y orden numérico de los subassets. |
| Contornos borrosos o cuadros mezclados | Tamaño importado, excepciones de plataforma, filtro, compresión, cámara y tamaño entero de la UI. |
| Pies que saltan o compañero desplazado | Pivote fijo, posición local del hijo, escala heredada y huella física. |
| Corre hacia el lado contrario | Una única inversión horizontal. Revisá escala X y `flipX`. |
| Sprite perdido después de importar | Detené la regeneración. Recuperá PNG y `.meta` del mismo punto de recuperación, verificá nombres y spriteID y reimportá primero el piloto. |
| Continuar termina en créditos al llegar a Academia | Revisá la versión escrita, la fase y el orden de las ramas de `ContinueGame()`. |
| Se cobra dos veces o cambia el final al cargar | Verificá que la elección esté resuelta antes del guardado y que el cierre use los párrafos persistidos. |

Referencias de Unity para implementar las herramientas: [importación de sprites](https://docs.unity3d.com/6000.0/Documentation/Manual/texture-type-sprite.html), [Sprite Editor Data Provider](https://docs.unity3d.com/Packages/com.unity.2d.sprite@1.0/manual/DataProvider.html) y [serialización JSON](https://docs.unity3d.com/6000.0/Documentation/Manual/json-serialization.html).
