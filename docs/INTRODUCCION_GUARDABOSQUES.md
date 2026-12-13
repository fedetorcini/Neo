# Introducción al entrar al gameplay

El componente `NeoArrivalIntro` presenta un flash blanco de despertar, una conversación inicial, la caminata y la despedida antes de entregar el control. Se configura en la escena; el texto y los destinos se editan en el Inspector.

## Preparar una primera prueba

1. Abrir la escena de gameplay del capítulo (`Visual32BosqueDelCauce`), fuera de Play. El flujo actual de Nueva partida carga ese capítulo. No regenerar el mapa.
2. Crear un GameObject vacío llamado `Introduccion` y agregar `NeoArrivalIntro` con Add Component.
3. Asignar el Controller de la escena y el NeoGridMotor del jugador en Player.
4. Preparar un guardabosques con NeoGridMotor. Asignarle el mismo NeoGridBoard del jugador y su objeto visual en Visual. El visual necesita el Animator de caminata compatible con RunHorizontal, RunUp y RunDown. No agregar PlayerAI ni registrar al guardabosques como personaje controlable. Desactivar cualquier otra IA que intente moverlo durante la secuencia.
5. Crear una carpeta de objetos vacíos `RecorridoIntro`, fuera de las jerarquías de los personajes. Dentro, crear puntos `Jugador_01`, `Guarda_01`, `Jugador_02`, `Guarda_02`, etc. Ubicarlos sobre casillas transitables, con dos caminos separados. El último par es el lugar de la despedida. Los puntos son destinos, no puntos iniciales: ubicar inicialmente a ambos actores antes del primer par. El capítulo restaura al jugador en su entryCell al preparar el mapa.
6. En Walking Steps, agregar un elemento por tramo y arrastrar el par correspondiente. Comenzar con un solo tramo recto de dos o tres casillas. Los actores avanzan primero en X y luego en Y; agregar puntos en cada curva para definir el camino. Se conservan las colisiones y reservas del tablero. Evitar trayectos cruzados o que los personajes se bloqueen entre sí. Ambos esperan al otro antes de pasar al siguiente tramo.
7. Editar Opening Dialogue con la charla previa a caminar y Farewell con la despedida al llegar. Ambos se miran durante las dos conversaciones. Flash Hold Duration controla cuánto dura el blanco completo y Flash Fade Duration su desvanecimiento, en segundos; valores actuales: 0,08 y 0,35. El flash aparece al iniciar la secuencia y usa tiempo independiente de la pausa. El sistema existente permite avanzar con E, Espacio o clic. Si el guardabosques usa una imagen fija en lugar de Animator, asignar Idle Front, Idle Back e Idle Side en su NeoGridMotor; Idle Side debe mirar hacia la izquierda.
8. Return Points permite indicar la salida del guardabosques después del diálogo. Puede quedar vacío en la primera prueba. En esta versión se entrega el control cuando termina ese regreso.
9. Activar Preview On Gameplay Ready para probar entrando directamente en Play desde el mapa. En una escena con NeoExplorationScene, esta opción reproduce solamente la llegada y su diálogo, sin inicializar las misiones del capítulo ni cargar o escribir un guardado. Esto permite probarla aunque NeoForestChapter todavía tenga referencias sin asignar. Guardar la escena y probar. Desactivarlo para que Continuar no repita la secuencia.

## Qué inicia el evento

`DemoBootstrap.PrepareGameplay` prepara el capítulo y, antes de habilitar los controles, llama a `BeginIntro(this)` cuando viene de Nueva partida y encuentra este componente. No se usa Start del personaje para decidir si corresponde una introducción. La opción Preview permite probar el mismo evento sin pasar por el menú.

La futura cinemática inicial debe terminar antes de cargar o preparar el gameplay. El orden queda: Nueva partida → cinemática del ensueño → preparar mapa → BeginIntro → flash de despertar → conversación inicial → caminata → despedida → regreso y desaparición del guardabosques → control.

En la prueba de exploración, NeoExplorationScene inicializa primero el tablero y llama a BeginExploration. DemoBootstrap crea la presentación de diálogos para esa prueba y llama a BeginIntro, sin entrar a NeoForestChapter.Initialize. Fuera del modo de prueba, el capítulo completo sigue requiriendo sus referencias de rescate, compañeros y enemigos.

## Responsabilidades

- NeoArrivalIntro: orden de acciones y configuración de recorrido y texto.
- NeoGridMotor: movimiento, animación, suelo y colisiones.
- Controller.GameplayInputLocked: bloquea caminar, interactuar, atacar y cambiar de personaje, sin congelar el mundo. La pausa y los diálogos mantienen su comportamiento existente.
- DemoBootstrap.ShowRoomDialogue: muestra el texto y avisa al terminar. Su pausa se libera antes de que continúe el regreso.

On Completed queda disponible en el Inspector para conectar otras acciones. HasCompleted impide repetir el evento en la misma instancia. No es un dato de guardado: Continuar omite la introducción porque no viene de Nueva partida. Si se cierra el juego a mitad de la introducción, se conserva el punto inicial guardado por el flujo existente; no se reanuda la caminata.

## Comprobación manual pendiente

- Al empezar una partida nueva, la introducción corre una vez.
- WASD, E, Espacio y clic no producen acciones de gameplay durante la caminata; la pausa sigue disponible.
- Ambos llegan a los puntos sin atravesar obstáculos ni deslizarse sin animación.
- El flash revela a los dos quietos y mirándose. La conversación inicial espera la lectura antes de comenzar la caminata; la despedida aparece al llegar y luego permite el regreso.
- Se recuperan los controles al finalizar y el guardabosques no responde al teclado.
- Con Preview desactivado, Continuar omite la introducción.
- Si el camino está bloqueado durante cinco segundos de juego, se informa en consola y se devuelve el control.

La escena y sus referencias todavía deben configurarse: agregar el script por sí solo no crea el guardabosques ni el camino. No se modificaron mapas ni prefabs para esta implementación.
