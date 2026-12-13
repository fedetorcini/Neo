# Zona de retroceso y pensamiento

Componente: `NeoTurnBackZone`. Prefab: `Assets/_Project/Prefabs/Story/Zona_NoIrPorAqui.prefab`.

## Colocarlo

1. Fuera de Play, arrastrar el prefab a la escena, por ejemplo dentro de Eventos.
2. Moverlo sobre la casilla que no debe cruzarse. La zona naranja de Gizmos muestra las casillas afectadas y no aparece durante el juego.
3. `Size` es el ancho y el alto en casillas. `(1, 1)` cubre una; `(2, 1)` permite cubrir un sendero de dos casillas. La posición del objeto determina la casilla inferior izquierda.
4. Editar `Lines` con el pensamiento que corresponda y `Heading` si se quiere cambiar el título. Se pueden poner varias líneas de diálogo.
5. Guardar y probar llegando desde una casilla adyacente. Al terminar el paso, el humano vuelve una casilla y mira hacia la zona; después se muestra el pensamiento. E, Espacio o clic avanzan el texto, como en las demás conversaciones.

No requiere Collider ni Rigidbody. `Player` y `Controller` se resuelven al iniciar si están vacíos; también pueden asignarse explícitamente en el Inspector. Requiere el flujo de UI habitual de Neo (`DemoBootstrap`, también presente en la prueba de introducción).

## Comportamiento

- Se aplica al humano controlado, no al compañero ni a la caminata de una introducción con controles bloqueados.
- Usa el movimiento por casillas existente, con animación y comprobación de obstáculos. No teletransporta al jugador ni lo mueve durante un paso a medio terminar.
- Conserva la última casilla segura y bloquea los controles hasta cerrar el texto.
- `Repeat Delay` evita una reactivación inmediata después del diálogo.
- Dejar `Trigger Once` desactivado para que siga frenando cada intento. Si se activa, después del primer aviso se permite pasar por esa zona durante esa instancia de la escena. No se guarda este estado en la partida.
- Desactivar el objeto o el componente permite abrir el camino desde otro evento.
- Si el jugador aparece o se teletransporta dentro de la zona, no inventa una casilla de regreso: debe salir y volver a entrar caminando.
- Si la casilla anterior está ocupada o bloqueada, muestra el aviso sin atravesar el obstáculo.

## Verificación realizada

En Play, con una zona temporal en el mapa actual: entrada por un paso aceptado, regreso exacto a la casilla anterior, título PENSAMIENTO y texto visible, bloqueo durante la lectura, cierre con E y recuperación del control. Un segundo intento volvió a activar el retroceso. Los objetos de prueba no forman parte de la escena guardada; el prefab queda listo para colocarlo donde se necesite.
