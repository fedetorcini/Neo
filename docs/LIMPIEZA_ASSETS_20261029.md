# Limpieza de assets — 29 de octubre de 2026

## Resultado

| Elemento | Antes | Después |
| --- | ---: | ---: |
| Tiles de agua importados | 130 | 61 |
| Entradas de la paleta 04 Agua y orillas | 127 | 58 |
| Texturas en Assets/_Project/Art | 125 | 98 |

Se retiraron 117 archivos de assets, junto con sus metadatos: 69 tiles antiguos de agua, 27 imágenes sin referencias (346 subassets de sprite) y 21 archivos históricos de `_Archive`. Estos últimos incluyen 12 escenas antiguas, cuatro paletas, cuatro capturas y una nota. Se quitaron también 12 carpetas que quedaron vacías.

Las dos piezas de orilla conservadas `Pallete1_211` y `Pallete1_212` se acercaron a la fila de piezas pequeñas de la paleta; las demás piezas conservadas mantienen su colocación. La grilla conserva el tamaño de una unidad. Se eliminaron las filas antiguas de recortes sueltos de agua, no las piezas que se usan en el mapa.

## Criterio de conservación

La auditoría cruzó dependencias de los assets conservados, escenas y prefabs, los objetos vivos de la escena abierta, paletas distintas de la de agua y referencias por nombre/GUID o carpeta específica desde código y herramientas. Resources y assets con nombre de bundle se protegieron.

Se conservaron 51 variantes útiles de río y cascada: niveles de agua, aguas bajas, orientaciones y esquinas, además de los conjuntos completos de roca de nueve piezas. Las familias que conviven en el mapa no se consolidaron ni cambiaron de aspecto. Las hojas de imágenes compartidas con sprites utilizados permanecen completas. Las fuentes nativas y ArtSources no se limpiaron.

Los archivos históricos se sacaron de Assets para que dejen de importarse y aparecer como recursos de trabajo. Los scripts de migración y las auditorías antiguas no se ejecutaron ni se eliminaron; si se necesita repetir una auditoría sobre una escena histórica retirada, primero debe restaurarse su conjunto desde el respaldo.

## Respaldo y recuperación

Todo lo retirado conserva su ruta original y su `.meta` en:

`Backups/AssetCleanup-20261029-195021/Assets/`

El respaldo incluye la paleta de agua anterior a la limpieza, el estado vivo de la escena antes de empezar (`CurrentSceneBeforeCleanup.unity`), el manifiesto de archivos y sus metadatos de carpeta. Para recuperar un asset, copiar el archivo y su `.meta` desde el respaldo a la misma ruta dentro del proyecto y refrescar Unity. Para revertir la paleta, restaurar su prefab y meta del mismo respaldo. No se sobrescribió la escena de trabajo durante la limpieza.

Lista completa: [retired-files.csv](validation/asset-cleanup-20261029/retired-files.csv).

## Verificación

- 1.807 assets serializados revisados: cero referencias a los GUID de archivos o carpetas retirados.
- Las 10.865 celdas pintadas se comprobaron contra la copia inicial. Dieciséis cambios de sprites de árboles caídos fueron confirmados por el autor como edición simultánea; se conservaron.
- La escena mantiene sus cambios pendientes de guardar; la limpieza no guardó ni reemplazó el mapa del autor.
- Unity no reporta errores de compilación.
- La paleta se renderizó antes y después desde una escena de inspección aislada y se revisaron ambas imágenes.
- No se interrumpió la edición del autor con una prueba de gameplay en Play.

[Validación](validation/asset-cleanup-20261029/validation.json) · [Paleta anterior](validation/asset-cleanup-20261029/water-palette-before.png) · [Paleta limpia](validation/asset-cleanup-20261029/water-palette-after.png)
