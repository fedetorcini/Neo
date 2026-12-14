# Explorar el Cauce

La aventura usa nueve regiones. Cada una admite un recorrido libre con tres entradas de cuaderno y tres misiones principales. El guía prestado sólo acompaña durante la prueba. El equipo del jugador no cambia.

## Jugar en la web

Cargá `world/world.css` y `world/world.js` desde la página principal de NeoWeb junto con `gallery.js`, el reparto, las criaturas y las habilidades. El paquete incluye los 36 fondos en `maps/` y el atlas de objetos. No requiere servidor ni conexión.

- Usá las flechas o WASD para caminar. En el hielo avanzás hasta la próxima barrera.
- C cambia quién encabeza la marcha. Elegí otro compañero en el menú desplegable.
- E activa la casilla actual. Para empujar, caminá contra la roca con un compañero apto.
- También podés tocar el destino. La búsqueda de caminos evita mover rocas por accidente. Tocá de nuevo tu casilla para actuar.
- Z deshace y R reinicia. Esc sale guardando. La pila de deshacer pertenece a la sesión actual.

`WORLD.start(container,{chapter,team,quest,state,onSave,onEnd})` devuelve una función para desmontar la vista. `chapter` empieza en cero, `quest` es el identificador de historia (por ejemplo, `m12`) o null para el paseo libre. Cada actualización envía una copia del estado a `onSave`. Al reabrir el mismo lugar y misión, pasale ese objeto en `state`. Guardá una entrada por capítulo y misión si querés conservar varios recorridos. `onEnd` recibe `win` al terminar una prueba o `exit` al salir. El paseo libre sigue abierto después de leer las tres páginas.

## Datos y Unity

Importá `Assets/_Project/Scripts/CauceRpg/WorldRules.cs` y leé `world.json` con `JsonUtility.FromJson<NeoCauce.WorldData>`. Cada entrada de `regions[chapter].maps` es un `WorldMap`. Los índices de las casillas se calculan como `15 * y + x` desde la esquina superior izquierda. Usá los PNG con filtro Point, sin compresión ni mipmaps. Los fondos miden 480 × 352 píxeles. Para `objects.png`, cortá diez cuadros de 32 × 32 en orden horizontal. Son placa, roca, puente, farol apagado, farol encendido, planta, cristal, nota, válvula y sol.

```csharp
var region = data.regions[0];
var map = System.Array.Find(region.maps, x => x.quest == "m11");
var state = NeoCauce.WorldRules.New(map, region.guide);
foreach (char key in "cdddddd")
    NeoCauce.WorldRules.Step(map, state, key.ToString(), "push");
bool win = NeoCauce.WorldRules.Solved(map, state);
```

El último parámetro de `Step` corresponde a `field.effect` de la criatura seleccionada. El resultado es `ok` si se pudo realizar la acción. Los demás códigos describen un bloqueo y dejan el estado intacto. Para deshacer, guardá `state.Copy()` antes de aplicar un paso. Para cambiar de criatura, actualizá `state.selected` y pasá el efecto nuevo. La vista y la gestión del equipo quedan a cargo del anfitrión.

El terreno usa `#` para obstáculos, `.` para suelo, `*` para hielo, `~` para agua, `=` para puentes, dígitos para vados sujetos a una válvula y `!` para el puente de las placas. Las direcciones 0 a 3 representan derecha, abajo, izquierda y arriba.

## Reproducir las pruebas

- `node world/build.cjs` regenera los datos, el paquete web y `solutions.json`. Comprueba que los 36 recorridos lleguen a la meta sin saltarse ningún paso.
- `node world/art.cjs` dibuja los fondos de forma determinista con el escritor PNG de criaturas. Requiere una versión de Node con zlib.crc32.
- `pwsh -File world/verify.ps1` compila el núcleo C# en memoria, reproduce los 1.021 pasos de los casos de referencia y compara todos los campos del resultado con los de JavaScript.


