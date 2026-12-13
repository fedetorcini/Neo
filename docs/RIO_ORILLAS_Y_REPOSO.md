# Orillas graduales y reposo del río

**Reemplazado:** la mezcla con el suelo y el oscurecimiento por altura fueron descartados. El criterio vigente es [profundidad por distancia a la orilla, como las lagunas](RIO_PROFUNDIDAD_POR_DISTANCIA.md). Se conserva la desaceleración por altura. Este documento registra el prototipo anterior.

El río mantiene el agua celeste elegida. Ahora incorpora una transición de suelo húmedo a lecho sumergido y agua, tomando el material del terreno vecino: pasto, arena o tierra. La franja tiene 1.25 celdas de ancho por defecto, utiliza ocho bandas con tramado de píxeles y resuelve también entrantes y diagonales. No se añaden líneas duras de roca en estos márgenes.

## Niveles del cauce

| Nivel | Brillo del agua | Animación base |
|---|---|---|
| N3, superior | 100% | 10 FPS |
| N2 | 88% | 8 FPS |
| N1 | 72% | 5.5 FPS |
| N0, inferior | 56% | 3.5 FPS |

El nivel inferior se lee más oscuro y reposado. Las cascadas siguen rápidas y la espuma conserva su brillo. Las pequeñas superficies de agua dibujadas dentro de las esquinas toman el tono del nivel de entrada o salida correspondiente.

Las celdas de un mismo nivel comparten velocidad y fase. La corriente continúa orientándose hacia el siguiente salto, con los rápidos y la espuma existentes cerca de las caídas. Esto representa el reposo visual por nivel; no simula transporte de sedimentos ni modifica la velocidad de los personajes.

## Uso y configuración

Se actualizaron los assets existentes del río y los perfiles de 32 px conservando sus GUID, referencias y tipos. El bosque recibe la presentación nueva sin repintar celdas, reconstruir el Grid ni modificar bloqueos.

- [OrillasYReposo.asset](../Assets/_Project/Tiles/Water/Waterfalls32/OrillasYReposo.asset): ancho de la franja, brillo y velocidad por nivel; referencias a los suelos reconocidos. X/Y/Z/W corresponden a N0/N1/N2/N3.
- La clasificación consulta los Tilemaps del mismo Grid, respetando su orden de dibujo. Un suelo desconocido usa pasto; se puede registrar su Tile en el catálogo del asset.
- Se añadió `Agua_N3` en **04 Agua y orillas**, completando los cuatro niveles de las piezas nuevas.
- `TierraHumeda` aparece en **01 Terreno**, a la derecha de las piezas anteriores. Es un suelo sin colisión, derivado del grano de la arena con una paleta de tierra; también sirve como ejemplo de borde de tierra.
- **Neo > Cascadas 32 > Actualizar orillas y reposo** conecta los tiles y perfiles del proyecto a la configuración compartida.

La superficie dibujada cerca de la orilla no determina su transitabilidad: `Colliders` conserva esa responsabilidad. Las orillas son presentación, no un cambio de navegación o natación.

## Muestra y comprobación

[Rio32_OrillasYReposo](../Assets/_Project/Scenes/Reference/Rio32_OrillasYReposo.unity) compara tres cauces: pasto a la izquierda, tierra al centro y arena a la derecha. Cada uno baja de N3 a N0. Incluye un entrante para comprobar la continuidad de la franja.

[Captura de la muestra](validation/river-banks/frame-00.png).

[Validación en Editor](validation/river-banks/validation.txt): tres materiales detectados, gradiente continuo entre celdas, niveles inferiores progresivamente más oscuros, 359 celdas sin sprites vacíos ni colisión en la capa de dibujo, caché estable. [Validación en Play](validation/river-banks/playmode.txt): velocidades reales medidas de 10, 8, 5.5 y 3.5 FPS, y once ciclos del nivel superior sin crecimiento de atlas.

Los materiales se derivan de sprites actuales del proyecto y mantienen Point, sin mipmaps ni compresión con pérdida. No se redibujó ni recortó la hoja compartida. Respaldo de los assets de agua anteriores a esta conexión: `Backups/RiverBanks-20261027/Water`.

La comprobación final detectó que faltaban `rio_cauce.png` y su `.meta`, aunque los tiles originales todavía conservaban su referencia. Se recuperaron los dos archivos del respaldo de organización con el mismo GUID `1b322e6a0c2273241bdb3efb898e571f` y hash de imagen `f26aecc1edf5f0d0753752e8448568b70c1e714b815965063709a7a05225d549`. La revisión posterior confirmó también las doce formas de cascada y sus ocho giros automáticos.
