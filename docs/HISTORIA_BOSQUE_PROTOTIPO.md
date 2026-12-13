# Bosque del Cauce — guía del capítulo

Escena: `Assets/_Project/Scenes/Playable/Visual32BosqueDelCauce.unity`.

## La decisión del jugador

El guardabosques recibe una señal de auxilio y aconseja evitar problemas. Desde el cruce el jugador puede ir al este, conocer al anciano y aprender a guiar a Granugo, seguir al norte para descubrir qué causó el estruendo o tomar el desvío oeste hacia el puente. La compañera de Draconia es Junquin. El Granugo rojizo que las persigue es salvaje.

La ayuda a Draconia y la devolución del medallón son independientes. El epílogo combina un párrafo por decisión. Ver el derrumbe y marcharse deja a Draconia atrás. Llevarse el colgante después de conocer el encargo deja al anciano buscándolo. Los hechos que el jugador desconocía reciben un cierre neutral.

## Qué probar

1. Iniciar Play: flash, diálogo inicial, caminata y despedida del guardabosques.
2. Buscar al anciano en el sector derecho, aproximadamente `(66.5, -18.5)`. Hablar con **E**: primero presta su criatura. Volver a hablar permite conocer el pedido del colgante.
3. **ESPACIO** cambia entre humano y criatura; **WASD** mueve. La roca de práctica está en `(62.5, -18.5)`: acercarse desde la izquierda con la criatura y pulsar **E**. Se desplaza una casilla a la derecha.
4. Caminar como humano por la zona de persecución del sendero: origen `(38, -13)`, tamaño `4 × 2`. Draconia y su criatura corren hacia el estrecho. **La perseguidora golpea el suelo y provoca el terremoto**; dos árboles cierran el norte y dos piedras caen desde la ladera sobre el regreso.
5. Las piedras comienzan en `(39, -2)` y `(40, -2)`. Acercar al humano al estrecho para no agotar la energía del vínculo. Controlar la criatura, colocarse al sur de cada piedra y pulsar **E**: cada empuje avanza una casilla al norte. Sus destinos son `(39, 1)` y `(40, 1)`, tres empujes por piedra. Entre empujes, avanzar a la casilla que dejó libre la piedra. Al despejar ambas se registra el rescate y queda abierta la salida al sur. Los árboles permanecen caídos.
6. Recoger el colgante al pie de las escaleras en `(33, -20)` y hablar nuevamente con el anciano. **Devolver** registra la entrega y revela la pista del río; **Conservar por ahora** mantiene la decisión pendiente.
7. Al oeste del cruce, subir las escaleras y seguir el camino hasta el puente. La salida ocupa cinco por dos casillas a partir de `(26, -9)`. Se puede confirmar la salida o seguir explorando. La confirmación guarda las decisiones, muestra el epílogo y abre los créditos. Continuar con un bosque cerrado vuelve al desenlace. La academia queda para otro capítulo.

Las coordenadas entre paréntesis sin decimales son celdas; sus centros están en `x + 0.5, y + 0.5`.

## Scripts y responsabilidades

| Script | Uso |
| --- | --- |
| `NeoForestStoryProgress` | Datos guardables y decisiones pendientes/positivas/negativas. No calcula todavía luz/sombra. |
| `NeoForestStoryDirector` | Referencias de la historia, objetivo, restauración y cierre del tramo. |
| `NeoStoryTrigger` | Zona rectangular activada por el humano al terminar un paso. No requiere collider. Eventos Encuentro, Salida o Custom con UnityEvent. |
| `NeoCreatureLoan` | Préstamo independiente del colgante y del rescate; activa y registra una sola compañera. |
| `NeoDraconiaEncounter` | Recorridos simultáneos, ataque de la perseguidora, terremoto, dos árboles, caída de piedras, cámara y diálogos. |
| `NeoRescueLog` | Roca de práctica o tronco de rescate, usando la ocupación y navegación del empuje existente. |
| `NeoCreatureAbilities` | Capacidad explícita `canPushLogs`, independiente del nombre o especie. |
| `NeoRescueBoulder` | Piedras del derrumbe, empujes cardinales y notificación del progreso parcial. Requiere `canPushBoulders`. |
| `NeoEncounterBarrier` | Árboles caídos fijos; bloquean el norte y no se pueden empujar. |

Se adaptaron `DemoBootstrap`, `NeoMedallionElder`, `Controller`, `NeoPushRock`, `NeoGridBoard` y el nombre opcional de `DemoPartnerCombat`. La introducción y los movimientos existentes se reutilizan.

## Dónde editar

- **Eventos → Historia del bosque:** director, zonas, práctica, rescate y destinos editables.
- **Personajes → NPC:** Draconia, su criatura, perseguidora provisional y criatura prestada inicialmente inactiva.
- **AncianoDelColgante:** conserva su posición actual y tiene el componente de préstamo conectado. Sus textos de colgante y pista se editan aquí.
- **Rescate de Draconia:** recorridos, preparación del ataque, intensidad de sacudida, duración de caída, árboles, piedras, orígenes de caída, actores y conversaciones. Los destinos están conectados al estrecho.

Para mover la roca de práctica: cambiar su Transform y actualizar `Initial Cell` y `Solution Cell`. La solución debe estar a una casilla cardinal de distancia. `Footprint` expresa la huella física; el dibujo puede ocupar más altura. La escena de ejemplo usa empujes hacia la derecha y únicamente acepta empujar desde ese lado.

Para mover todo el encuentro: reubicar actores, recorridos, árboles de pie, barrera final, piedras, orígenes visuales de caída, destinos, encuadre y zona de activación. Las piedras usan `Initial Cell` y `Solution Cell`; se mueven una casilla por pulsación a lo largo de esa línea. Su posición parcial queda guardada. El recinto de rocas provisional anterior fue retirado por el autor; esta escena utiliza la montaña y el estrecho existentes.

La cámara vuelve al objetivo anterior al completar o desactivar la secuencia. Si se interrumpe, el encuentro restaura su estado estable con Draconia atrapada; no vuelve a representar la persecución.

## Prefabs

En `Assets/_Project/Prefabs/Story`:

- `CriaturaPrestada.prefab`.
- `TroncoPractica.prefab` y `PiedraDesprendimiento.prefab`. El antiguo `TroncoRescate.prefab` se conserva como recurso de referencia, pero ya no dirige este rescate.
- `DisparadorPersecucion.prefab` y `SalidaBosque.prefab`.
- Los prefabs anteriores del anciano, medallón y zona de retroceso permanecen disponibles.

Las referencias a objetos de escena no pueden guardarse dentro de un prefab independiente. Al arrastrar otra copia de un tronco o zona, asignar **Director**, **Board** cuando corresponda y las celdas/destinos. La escena entregada ya está conectada.

`Neo → Historia → Instalar prototipo del bosque` es una herramienta de instalación única: rechaza duplicados y sitios ocupados. No volver a ejecutarla para actualizar el encuentro instalado. `Neo → Historia → Validar prototipo del bosque` comprueba reglas y referencias sin iniciar Play.

## Decisiones y guardado

- Rescatar registra positivo; salir sin ayudar después de conocer el encierro registra negativo.
- Devolver el colgante registra positivo. Conservarlo al salir sólo registra negativo si se conoce al dueño.
- Lo que no se descubrió queda pendiente. Alejarse para explorar no cierra decisiones.
- Confirmar la salida cierra los resultados; no se recalculan después.
- La criatura sigue prestada durante todo el prototipo, incluso al abandonar a Draconia.
- La recompensa `On Reward` del anciano se ejecuta una vez al elegir **Devolver**, antes del agradecimiento y de la pista. La entrega queda guardada antes de revelar esa información.
- Guardado nuevo: versión 5. Los guardados previos aceptados mantienen sus datos del colgante y comienzan los eventos nuevos pendientes.
- Abrir directamente esta escena en Play usa progreso temporal y no sobrescribe la partida real. **Nueva partida** y **Continuar** desde el flujo de menú usan el guardado normal.

El capítulo anterior de Machop/Pikachu/Electrode conserva su código, pero está desactivado en esta escena y no dirige el progreso nuevo.

`Neo → Historia → Adaptar rescate al estrecho` instaló esta variante una sola vez. Rechaza una segunda instalación; los cambios posteriores se hacen en el Inspector. La prueba específica está en `tools/Validation/NeoNarrowPassSmoke.cs` y requiere un guardado aislado en Temp.

## Alcance y respaldo

Este montaje usa arte existente, preparación visual del golpe de la perseguidora, sacudida, caída de dos árboles y dos piedras. La persecución y su causa se mantienen: el terremoto lo provoca la criatura que persigue a Draconia. La casa colocada por el autor se conserva. No incluye academia, IA de combate para la perseguidora, nuevos tipos de combate ni entrega de luz/sombra. La compañera conserva el ataque básico existente.

El montaje inicial se respalda en `Backups/ForestStory-20261029/Before.unity`. La escena con las modificaciones espaciales del autor, antes de adaptar el estrecho, está en `Backups/NarrowPass-20261029/Before.unity`. Se retiraron los árboles caídos pintados anteriormente y sus bloqueos; los dos árboles del estrecho se sustituyeron por sus versiones de la secuencia. Las pruebas del montaje original están en `docs/validation/narrow-pass`. Ver [validación del capítulo](validation/forest-finale/README.md) para la nueva versión.
