# Movimiento por casillas con A*

`NeoGridMotor` conserva la API y las reglas del tablero. El desplazamiento ahora lo ejecuta `NeoGridAstarMover`, un adaptador de `Pathfinding.AILerp` de A* 4.2.17. No se actualizó el paquete.

## Responsabilidades

- `NeoGridBoard` valida terreno, paredes, rocas y reservas.
- `NeoGridMotor` decide el paso cardinal, reserva toda la huella, coordina rutas, animación y eventos de llegada.
- `NeoGridAstarMover` recibe un segmento aprobado entre dos centros y lo recorre con `AILerp.MovementUpdate` y `FinalizeMovement`.
- `Seeker` sigue calculando las rutas completas de seguimiento o paseo. El adaptador no escucha sus callbacks: una ruta completa no puede sustituir el paso reservado.

El motor llama a AILerp una sola vez por fotograma. Se desactivan el movimiento automático, la búsqueda automática, la rotación y el suavizado de cambios de ruta. Se conserva el plano XY y la velocidad configurada en `NeoGridMotor`.

## Uso

Se mantienen `Step`, `Follow`, `StopFollowing`, `Teleport`, `IsMoving`, `Destination`, `Route`, `TargetCell`, `ReturnBlocked` y `Arrived`. `PlayerMovement` y `PartnerMovement` delegan en el motor cuando está presente. Los actores antiguos que no usan `NeoGridMotor` mantienen su comportamiento anterior.

`StopFollowing` cancela el seguimiento futuro y deja finalizar el paso ya reservado. `Teleport` cancela tanto el segmento como el seguimiento anterior. Al desactivar un actor a mitad de paso, vuelve a su origen seguro, libera las reservas y no reanuda ese paso al activarse otra vez. `Arrived` solo se emite al completar un paso.

`NeoGridMotor` requiere automáticamente `NeoGridAstarMover`, que a su vez requiere `Seeker`. Esto también cubre los actores creados por herramientas de autoría. No agregar `AIPath` u otro componente que mueva el mismo Transform en paralelo.

## Migración y comprobaciones

Los prefabs fueron guardados con el nuevo componente. La escena de referencia se migró conservando su firma de terreno y actores. El bosque que estaba abierto recibe los componentes en memoria y conserva los cambios sin guardar; se persistirán al guardar la escena de la forma habitual. Los archivos antiguos también incorporan el componente requerido al cargarse.

Respaldo previo: `Backups/AstarGridMovement-20261029`, incluyendo una copia del bosque con sus cambios sin guardar. Informes: `docs/validation/astar-grid-movement/`.

`NeoAstarGridValidation.Start()` ejecuta las pruebas de movimiento en una escena temporal: cuatro direcciones, velocidad con pasos de tiempo equivalentes a 30/60/144 FPS, animación, huella 2×2, reservas, pausa, teletransporte, reactivación, rutas ajenas y seguimiento con grafo móvil. La prueba usa un guardado aislado, restaura la escena de inicio de Play y elimina los recursos temporales al terminar.
