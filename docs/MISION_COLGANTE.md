# El colgante perdido

Objetos listos para arrastrar desde `Assets/_Project/Prefabs/Story` a la escena:

- `MedallonPerdido.prefab`: medallón dorado con piedra verde. Al pisar su casilla se recoge, desaparece y abre un pensamiento. También se puede recoger cerca con E. `Collect On Step` permite desactivar la recogida automática.
- `AncianoDelColgante.prefab`: NPC con poses para mirar al jugador y conversación con E. Incluye el saludo, la referencia a la jovencita que pasó hacia la academia y el pedido del colgante.

No son tiles decorativos: son prefabs con comportamiento. Colocar los pies del anciano y el medallón en el centro de la casilla (por ejemplo X=40.5, Y=-30.5). El controlador debe incluir la capa `Movable` en `Interactables`, como en el mapa actual.

Podés agruparlos bajo `Personajes/NPC` y `Eventos/Objetos recogibles`. Elegí la ubicación de la casa y del objeto al diseñar la ensenada; no se modificó el mapa ni se creó una casa automáticamente.

## Recompensa

Seleccioná al anciano y abrí **Recompensa configurable → On Reward**. Allí se puede conectar una función pública del futuro sistema de inventario, dinero u otro objeto mediante el botón **+**. El evento se dispara una vez al elegir Devolver, antes del agradecimiento. Por ahora no tiene ninguna recompensa económica u objeto asignado.

Las líneas del NPC son editables en el Inspector: `Greeting`, `Request`, `Waiting`, `Returning`, `Completed` y `River Hint`. Cuando elijas una recompensa concreta, podés nombrarla en `Returning`. La integración actual con el bosque está documentada en [HISTORIA_BOSQUE_PROTOTIPO.md](HISTORIA_BOSQUE_PROTOTIPO.md).

## Comportamiento

1. Sin colgante: el anciano saluda, cuenta lo de la jovencita y pide ayuda. Las siguientes visitas muestran un recordatorio.
2. Con colgante: ofrece **Devolver** o **Conservar por ahora**. Elegir devolver registra la entrega y dispara `On Reward` una sola vez; después muestra el agradecimiento y la pista para seguir el río hacia la academia.
3. Si encontraste el objeto antes de conocerlo, primero te saluda y después reconoce su colgante.
4. Después de entregarlo: agradecimiento breve, sin repetir la recompensa ni volver a recoger el objeto.

El objeto solo lo recoge el explorador humano, con el control libre. No se activa durante una secuencia que bloquee `GameplayInputLocked`. Ambas conversaciones usan la UI compartida de `DemoBootstrap`.

## Guardado y pruebas

`DemoBootstrap` mantiene una sola instancia de `NeoMedallionProgress`. El guardado normal incluye el estado; los guardados anteriores comienzan esta misión sin aceptar ni recoger el objeto. Una partida nueva reinicia la misión. En la vista de prueba directa del mapa (`Preview On Gameplay Ready` de Introduccion), el progreso es temporal y no sobrescribe la partida real.

Los objetos requieren el flujo de diálogos de `DemoBootstrap`. El mapa actual lo crea con la introducción de prueba habilitada. No utilizar los prefabs en una escena vacía sin preparar ese flujo.

Validación: compilación del Editor; 17 comprobaciones de estados, compatibilidad de guardado y prefabs; prueba en Play de conversación, recogida al caminar, pensamiento, devolución, evento único y agradecimiento posterior. También se comprobó escritura y lectura del guardado en un archivo temporal aislado, sin usar el guardado del jugador.

Arte: medallón generado con ImageGen; anciano adaptado con ImageGen a partir de la referencia de sprites proporcionada por el usuario. Los originales generados se conservan fuera de Assets. Las hojas importadas y sus recortes se gestionan mediante el importador de Unity.
