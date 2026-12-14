# Neo · Campaña portable

Abrí [NeoWeb/index.html](../NeoWeb/index.html) directamente en Chrome o Edge. Para trasladarlo a otra máquina copiá la carpeta NeoWeb entera. El navegador guarda el progreso localmente en `neo.cauce.v1`. Al mover los archivos, el navegador puede asignarles otro almacenamiento. **Diario → Exportar partida JSON** genera una copia intercambiable con C#. El navegador todavía no carga archivos externos.

## Qué se juega

La campaña conserva los cuatro finales, las escenas condicionales y las decisiones pendientes del bosque. **Solo historia** y las partidas narrativas anteriores recorren los mismos diálogos sin los desafíos. **Capítulos** crea una prueba aislada que habilita todo el elenco y permite ensayar el duelo de cada región. En una partida normal, completá las tres misiones principales antes del duelo. Podés volver a las secundarias hasta confirmar el cierre del capítulo.

| Región | Prueba | Compañero guía |
|---|---|---|
| Bosque del Cauce | Empujar rocas hasta las placas | 5 |
| Academia | Orientar circuitos | 39 |
| Pueblo Sumergido | Abrir pasos de agua | 31 |
| Canteras de Ámbar | Repetir secuencias | 12 |
| Ciudad de los Faroles | Alternar luces conectadas | 47 |
| Cordillera Blanca | Patinar hasta los cristales | 16 |
| Jardines del Sur | Encadenar brotes | 1 |
| Delta de los Ecos | Encontrar parejas | 45 |
| Nacimiento del Cauce | Combinar placas y luces | 42 |

Cada guía puede acompañar al jugador durante la prueba. Las 27 páginas del recorrido libre quedan en el diario. El [manual de mapas](../NeoWeb/world/README.md) incluye controles y referencias del atlas.

Los combates usan un tablero de 7 × 5. Revisá el orden de turnos y las casillas de peligro antes de moverte. Se puede deshacer el desplazamiento antes de actuar. Descansar recupera energía y da escudo. Los guardianes cambian de fase y cuentan con dos aliados. El botón **Salir** conserva el duelo. Para cambiar de equipo durante una pelea suspendida hay que abandonarla desde **Equipo**.

Las misiones otorgan experiencia y vínculo a los tres compañeros activos. Cada diez puntos de vínculo suman un 1 % a sus atributos. Los relevos conservan su progreso. Las especies disponibles se amplían por número de catálogo hasta llegar a las 150 en la última región. Las gotas permiten entrenar y pagar una evolución por objeto o intercambio. El nivel máximo es 60.

## Importar en el proyecto Unity

1. Conservá `NeoWeb` junto a `Assets`. Abrí el proyecto con la versión de [ProjectVersion.txt](../ProjectSettings/ProjectVersion.txt).
2. Ejecutá **Neo → Cauce → Importar contenido**. El [importador](../Assets/_Project/Editor/Authoring/CauceImport.cs) copia cinco JSON y 266 PNG a `Assets/_Project/Resources/NeoCauce`. Esa carpeta es generada. Los cambios se hacen en los originales. Al reimportar conserva los archivos idénticos y los GUID de los ya importados.
3. Usá **Neo → Cauce → Verificar partida web** para leer el archivo exportado y ver en consola la región, etapa, decisiones y gotas. La prueba no modifica la partida del bosque.
4. Conectá los controladores de escena al [núcleo](../Assets/_Project/Scripts/CauceRpg) y a [CauceLibrary](../Assets/_Project/Scripts/CauceUnity/CauceLibrary.cs). La demo Unity conserva sus escenas y su sistema de guardado. La interfaz de campaña, el dibujo de los tableros, los controles y las transiciones actuales se ejecutan en NeoWeb. Quedan pendientes su montaje en escenas nativas y la validación en Editor y Play Mode.

Ejemplo de uso en una escena con `using NeoCauce;` y `using UnityEngine;`. Conservá una biblioteca durante la escena y llamá a `lib.Dispose()` al desmontarla.

```csharp
var lib = new CauceLibrary();
var journey = new Journey(lib.campaign, lib.roster);
var map = lib.world.regions[0].maps[1];
var state = WorldRules.New(map, 5);
foreach (char action in "cdddddd")
    WorldRules.Step(map, state, action.ToString(), Growth.Find(lib.roster, state.selected).field.effect);
if (WorldRules.Solved(map, state) && journey.Solve(map.quest) && journey.Open(map.quest))
    Debug.Log(journey.story.Lines(map.quest)[0].text);
```

- `Journey.Open` prepara la escena. Llamá a `Choose` con el índice de respuesta. Al ganar el duelo llamá a `Win`. `Close` y `Continue` cierran el capítulo y avanzan.
- `lib.LoadJourney(json)` recupera el estado exportado. `lib.StartOrResume(journey.save)` crea o recupera un combate. Guardá `JsonUtility.ToJson(combat.state)` en `journey.save.party.battle` al suspenderlo. Para conservar un mapa, actualizá `party.maps` por capítulo y misión. Serializá el conjunto con `JsonUtility.ToJson(journey.save)` en un archivo separado de la demo.
- `lib.Draw(renderer, lib.art.cast[0], "walk", 3, tick)` reproduce la caminata de Álex a la derecha. `tick` es un índice entero, por ejemplo `Mathf.FloorToInt(Time.time * 6)`. El orden de dibujo es frente, espalda, izquierda y derecha. Convertí la dirección del mapa mediante `new[] { 3, 0, 2, 1 }`. `lib.Portrait(info, expression)` usa las cuatro expresiones en orden neutro, alegría, tristeza y enojo.
- `lib.Texture("world/maps/m11.png")` carga el primer mapa. El atlas `world/objects.png` usa cuadros de 32 px. Los paisajes de `art/1.png` a `art/3.png` y las ilustraciones de `art/4.png` a `art/6.png` contienen tres capítulos por imagen de arriba abajo.

## Editar y verificar

Con Node 24 y PowerShell 7 en Windows, desde la raíz del proyecto, ejecutá sólo los generadores de los datos que cambiaste. Los paquetes JS permiten jugar desde disco sin servidor.

| Fuente | Regeneración |
|---|---|
| `story/campaign.json` | `node NeoWeb/story/build.cjs` |
| `abilities/loadouts.txt`, catálogo y reglas de atributos | `node NeoWeb/abilities/build.cjs` |
| `battle/bosses.json` | `node NeoWeb/battle/build.cjs` |
| `world/build.cjs`, títulos de campaña y `world/*.src.js` | `node NeoWeb/world/build.cjs` y luego `node NeoWeb/world/art.cjs` |
| Hojas y fichas de personajes y criaturas | `node NeoWeb/visuals.cjs` |

`pwsh -File NeoWeb/verify.ps1` ejecuta la batería integrada. Incluye rutas narrativas, evolución, afinidades, navegación de campaña, guardado al retomar, mapas y simulaciones de combate. La prueba de campaña usa las reglas reales con entradas programadas y reemplaza las vistas de los tableros. La verificación de C# compila las reglas fuera del editor con .NET. El importador y la biblioteca gráfica requieren Unity para la prueba definitiva.

La [guía anterior](INTEGRACION_UNITY.md) conserva detalles del bosque físico, pruebas de migración y referencias de escenas existentes.

### Control visual y de interacción

Ejecutá `node NeoWeb/browser.test.mjs` desde la raíz con Node 24 y Chrome. Si Chrome está instalado en otra ubicación, definí `NEO_CHROME` con la ruta del ejecutable. La prueba usa un perfil temporal, recorre las nueve regiones a 390 × 844 y 1366 × 768, resuelve los 36 mapas mediante eventos de teclado y comprueba la suspensión de mapas y combates. Los duelos completos se simulan por separado en `verify.ps1`. Esta última prueba también reanuda en C# las partidas web parciales y compara el turno siguiente.

En Jardines del Sur, la casilla de fila 3, columna 6 pasó de manantial a suelo común. Para trasladar el ajuste a Unity, volvé a importar el contenido. El terreno de combate usa el mismo `battle/bosses.json` en ambas versiones.
