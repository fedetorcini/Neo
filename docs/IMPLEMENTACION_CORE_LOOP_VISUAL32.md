# Capítulo tutorial en Visual32 Bosque del Cauce

La integración usa `Assets/Scenes/Visual32BosqueDelCauce.unity`. El menú inicia las partidas nuevas en esta escena. Las partidas versión 3 siguen cargando `DemoLevel1`; las partidas del bosque se guardan en versión 4 mediante el archivo central de `DemoBootstrap`.

## Recorrido implementado

1. Hablar con el guardabosques junto a la roca del sendero sur. Machop está visible como colaborador antes de incorporarse al equipo.
2. Controlar a Machop y empujar la roca desde la izquierda hacia el hueco derecho. Otra posición no completa el rescate. El guardabosques entrega una Poké Ball.
3. Encontrar a Pikachu en el claro oeste, debilitarlo al 25 % o menos y volver al humano para capturarlo con E desde una celda adyacente. La captura tutorial está garantizada; Pikachu conserva al menos 1 HP. No hay captura probabilística ni inventario general en esta entrega.
4. Usar a Pikachu para activar el relé del mirador norte. El relé restablece el servicio del refugio: no agrega una barrera sobre los senderos existentes.
5. Enfrentar a Electrode en el claro este y volver al guardabosques para descansar y cerrar el capítulo.

Controles: WASD para moverse, ESPACIO para alternar humano/compañero, 1/2 para seleccionar compañero, clic izquierdo para atacar hacia el cursor, E para interactuar y ESC para pausa. Los diálogos también tienen un botón Continuar.

## Conservación del ambiente

Se añadieron objetos de misión, prefabs de compañeros Visual32 y el coordinador del capítulo. Se reutilizó el Lumin ambiental para el encuentro de captura y se conservaron los demás habitantes. No se ejecutaron generadores del bosque ni migraciones de terreno.

`docs/validation/forest-environment.json` registra el mismo SHA-256 antes y después de la integración de los tilemaps, incluyendo referencias de tiles, matrices, colores, sorting y estado de colisión. Las comprobaciones de rutas usan el mapa existente; el movimiento del juego sigue usando `NeoGridBoard`, `NeoGridMotor` y A*.

El relé usa un pequeño sprite provisional de terminal. Electrode y el guardabosques reutilizan los recursos existentes; los compañeros usan Pedrugo y Lumin con sus controladores Visual32. No se añadieron especies ni sistemas de afinidad o de tipos.

## Progreso y recuperación

`NeoForestChapter` coordina siete etapas: llegada, colaboración, rescate, captura, energía restablecida, jefe resuelto y cierre. Los objetos notifican sus interacciones; no se deriva progreso de nombres o sprites.

El guardado registra la etapa y un checkpoint estable. Reintentar conserva compañeros y consecuencias confirmadas, recupera salud y energía y reinicia enemigos pendientes. Reiniciar el puzzle solo está disponible antes de completar el rescate. Captura y cierre no se repiten al insistir o al cargar una partida.

El capítulo restaura el mundo desde sus referencias serializadas, sin reconstruir el ambiente al entrar en Play. El guardado normal del autor se mantiene separado de los archivos temporales utilizados en las pruebas.

## Validación reproducible

- `NeoForestChapterAuthoring.Build()` integra los objetos una sola vez; si ya existe el capítulo, no duplica entidades. Requiere la escena objetivo abierta y guardada en Edit.
- `NeoForestChapterValidation.ValidateRoutes()` comprueba en Edit que los puntos de misión se alcanzan por pasos cardinales sin cambiar el ambiente. Es una comprobación espacial estática, no otro planificador de gameplay.
- `NeoForestChapterValidation.Run()` ejecuta comprobaciones de integración en Play, exige `NEO_DEMO_SAVE_PATH` aislado y escribe `docs/validation/forest-runtime.json`. Usa motores, interacciones, combate y botones de diálogo reales mediante llamadas de prueba; no equivale a una partida completa con teclado y mouse.
- `NeoForestChapterValidation.BuildWindows()` compila las escenas habilitadas en `Builds/ForestChapter/Neo.exe` y registra el resultado en `docs/validation/forest-build.json`.

Los informes y capturas de `docs/validation/forest-*` documentan los resultados observados. La duración de 10–15 minutos y la claridad del tutorial para una persona nueva requieren una sesión de juego manual; no se deducen de las comprobaciones automáticas.

### Resultado observado el 26 de octubre de 2026

- 32 comprobaciones de integración aprobadas en Play, incluyendo ataque cuerpo a cuerpo, proyectil, cooldown, empuje a destino incorrecto, captura única, pausa y derrota/reintento.
- Jugar inicia Visual32; Continuar restaura el cierre con dos compañeros. Un guardado versión 3 abre `DemoLevel1`.
- Checkpoint final separado del guardabosques y checkpoint previo al jefe fuera de su alcance inicial. Todos los puntos de misión son alcanzables sin modificar el terreno.
- Build Windows generada con 0 errores y 506 advertencias. Entre ellas hay importadores antiguos de A*, métodos de tiles que ocultan métodos heredados y búsquedas de objetos con APIs obsoletas. No se declara una compilación sin advertencias.
- El ejecutable inició y respondió sin excepciones en su log de arranque. La prueba completa con teclado y mouse en Windows queda pendiente; la prueba de arranque no sustituye esa sesión.
- Escena guardada fuera de Play, ambiente con la misma huella de comprobación y variable de guardado de prueba retirada al finalizar.
