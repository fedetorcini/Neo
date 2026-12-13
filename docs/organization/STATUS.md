# Estado final — reorganización de Neo

La reorganización está completada. Assets contiene _Project, _Archive y AstarPathfindingProject. La carpeta vacía Sprites se pudo archivar, con su metadata original, después de guardar y reabrir Unity.

## Comprobaciones aprobadas

- 1.936 assets originales conservan su GUID y están en el destino registrado. El mapa incluye los traslados de refinamiento por familia.
- 4.099 sprites conservan nombre, identificador local, rectángulo, pivote, bordes y PPU. Los recursos internos de los assets también mantienen sus referencias.
- No hay GUID duplicados ni archivos .meta originales perdidos.
- Las seis paletas tienen su subasset GridPalette y usan Tiles existentes. Los 60 tiles distintos actualmente pintados en el bosque están accesibles; ninguno falta.
- Las rocas de tres por tres y los árboles compuestos se revisaron desde sus referencias reales. Los puentes se colocaron por las coordenadas de su hoja; las copias históricas siguen guardadas y no se duplican en la paleta de trabajo.
- La escena abierta coincide con la escena guardada, incluyendo celdas, referencias de tiles, transformaciones, colores, capas y configuración de colliders. Se mantienen las capas de agua y no se reconstruyó el Grid.
- El orden, estado habilitado y GUID de las cuatro escenas de build se conservan.
- Las cargas Resources mantienen sus rutas relativas. Se comprobaron las rutas históricas del catálogo, las fuentes externas de arte y la laguna con sus 47 estados.
- Las 32 comprobaciones existentes del capítulo pasaron en Play con un guardado aislado: movimiento, diálogo, seguimiento, empuje, combate, captura, persistencia y conservación del ambiente.
- La laguna conserva ocho fotogramas. En ejecución se observó el avance del fotograma 2 al 7 y del reloj de animación de 2,798529 a 7,795852 segundos.
- La build Windows de desarrollo finalizó correctamente: 0 errores, 506 advertencias. Las advertencias incluyen el importador antiguo de DotNetZip/A* y uso de APIs obsoletas; no se actualizaron dependencias como parte de esta tarea.

## Cambios tuyos conservados

Durante el trabajo se detectaron nuevas casillas de escaleras en la escena y una edición de sus reglas. Confirmaste que eran cambios tuyos y pediste conservarlos. Se guardaron el bosque y la configuración de ocho reglas y se agregó un respaldo separado en UserEdits dentro del respaldo inicial. user-edits.json identifica esos dos archivos y sus hashes aprobados, sin sobrescribir el inventario inicial.

La validación distingue estos cambios de la reorganización. Los demás archivos originales que no son código conservan su contenido. Los cambios de código se limitan a la organización y compatibilidad de las herramientas de Editor; no cambia la API de gameplay.

Unity cambia temporalmente la lista interna m_RuntimeSettings del asset global de URP durante BuildPlayer. Después de generar la build se restauró ese caché serializado a su versión inicial y se repitió la validación. El único ProjectSettings modificado es EditorBuildSettings.asset para actualizar las rutas conservando sus GUID y orden.

## Evidencias

- before.json y asset-map.json: inventario inicial, correspondencias y respaldo.
- moves.tsv y validation.txt: movimientos y comprobación final.
- user-edits.json: cambios actuales aprobados del autor.
- palettes.txt, coverage.txt y palette-01.png a palette-06.png: paletas y cobertura.
- runtime.json, runtime.png, routes.json, animation.txt y water.png: pruebas en ejecución.
- build.json: resultado de compilación; ejecutable en Builds/OrganizationValidation/Neo.exe.

No se borraron ni deduplicaron recursos anteriores. Las capturas temporales creadas para comprobar este trabajo se trasladaron a documentación; el historial anterior de informes quedó conservado.
