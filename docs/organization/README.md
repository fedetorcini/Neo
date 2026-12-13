# Empezar por acá

## Para trabajar en el juego

- **Escena del bosque:** [Visual32BosqueDelCauce](../../Assets/_Project/Scenes/Playable/Visual32BosqueDelCauce.unity).
- **Paletas de trabajo:** [carpeta Palettes](../../Assets/_Project/Palettes). En Unity: **Neo → Proyecto → Paletas de trabajo**.
- **Menú del juego:** [DemoMenu](../../Assets/_Project/Scenes/Playable/DemoMenu.unity). El orden de escenas de la build se conserva.
- **Cascadas animadas de 32 px:** [guía del kit y muestra](../CASCADAS_32.md), disponibles en **04 Agua y orillas**. El bosque mantiene el río anterior.
- **Cascada sobre pared de piedra:** [variante rocosa basada en el video](../CASCADA_ROCOSA_32.md), en la fila superior de la paleta de agua.
- **Esquinas de cascada:** [agua unificada, exteriores, interiores y diagonales](../CASCADAS_ESQUINAS_32.md), grupos de la derecha en la paleta de agua.
- **Profundidad del río:** [bandas por distancia a la orilla, como las lagunas](../RIO_PROFUNDIDAD_POR_DISTANCIA.md), sin mezclar el suelo de abajo.

| Paleta | Uso |
|---|---|
| 01 Terreno | Pasto, arena, senderos y bordes |
| 02 Rocas y escaleras | Tres conjuntos de roca de 3×3, esquinas interiores, paredes, pendientes y escaleras |
| 03 Vegetacion | Árboles completos, copas, hierba y flores animadas |
| 04 Agua y orillas | RuleTiles de laguna, río, cascadas, orillas y piezas manuales |
| 05 Objetos | Puentes y piezas de decoración |
| 06 Colisiones | Bloqueos y límites invisibles |

Las piezas automáticas están separadas de las manuales. En la paleta de rocas, las tres variantes completas empiezan en las columnas 0, 4 y 8; sus filas son 0, -1 y -2. Los demás perfiles se conservan en otra sección. En vegetación, los árboles y copas se mantienen armados. Todas las paletas reutilizan los mismos Tiles: no hay copias nuevas de los recursos de gameplay.

## Dónde guardar cada cosa

| Carpeta | Contenido |
|---|---|
| `Assets/_Project/Art` | Imágenes, hojas compartidas, materiales y shaders |
| `Assets/_Project/Animations` | Clips y controladores; las fuentes de distinta procedencia se conservan separadas |
| `Assets/_Project/Tiles` | Assets Tile, RuleTile y agua; `Library` conserva el catálogo amplio sin clasificarlo falsamente como obsoleto |
| `Assets/_Project/Prefabs` | Personajes, criaturas, objetos y prefabs del capítulo |
| `Assets/_Project/Data` | Especies, navegación y configuración |
| `Assets/_Project/Scenes` | Escenas jugables y referencias vigentes |
| `Assets/_Project/Scripts` | Código de juego por sistema |
| `Assets/_Project/Editor` | Autoría, validación y organización; no entra en el ejecutable |
| `Assets/_Project/Resources` | Cargas de runtime; se conservan las rutas relativas `Demo/Art/...` |
| `Assets/_Project/Settings` | Perfiles y configuración gráfica |
| `Assets/_Archive` | Paletas originales, escenas anteriores, recuperaciones y capturas |
| `Assets/AstarPathfindingProject` | Dependencia de terceros que necesita conservar esta ubicación |
| `ArtSources/Environment32` | Atlas, referencia de roca completa y correspondencia usados para preparar el arte |
| `tools/Art` | Generadores de fuentes; ejecutarlos puede modificar arte, no son comprobaciones |
| `tools/Environment` | Importación del entorno |
| `tools/Validation` | Comprobaciones; algunos ensayos requieren Play y guardado aislado |
| `tools/Archive` | Auditorías puntuales y scripts históricos conservados |
| `Backups` | Respaldos recuperables; no se eliminó contenido |
| `Builds/OrganizationValidation` | Build Windows de comprobación de esta reorganización |
| `docs/design`, `docs/validation` | Evidencias e informes históricos |

Unity administra `Library`, `Temp`, `Logs`, `Packages`, `ProjectSettings` y `UserSettings`. No mezclar estas carpetas con los assets editables.

## Reglas para mantener el orden

1. Mover assets desde Unity para conservar sus `.meta` y GUID. No recrear un Tile para cambiarlo de carpeta.
2. Mantener completas las hojas compartidas; sus sprites conservan nombres, rectángulos e identificadores.
3. Conservar las rocas de tres columnas por tres filas y las esquinas interiores distintas. No deducir funciones solo por el número del sprite.
4. `Colliders`, `Terrain`, `Terrain LV1` y `Foreground` conservan su función. Las capas de agua existentes también se mantienen; no hubo reconstrucción del Grid.
5. Las paletas originales están en `_Archive/Palettes`. Son un catálogo histórico completo, no la paleta de trabajo recomendada.
6. Para nuevas herramientas, resolver referencias mediante `NeoAssetCatalog.Resolve` o GUID. Las herramientas anteriores usan un adaptador para que los inventarios originales sigan funcionando.
7. Las fuentes de producción van en `ArtSources`; las capturas, en documentación; el staging, en `Temp/Environment32`, fuera de Assets.

## Registro y recuperación

- [Mapa completo de ubicaciones](asset-map.json): GUID, origen, destino y hash de cada archivo.
- [Movimientos realizados](moves.tsv).
- [Inventario previo](before.json): dependencias y los 4.099 sprites con recortes, pivotes y tamaño.
- [Paletas creadas](palettes.txt).
- El respaldo inicial completo se identifica en `backup`, dentro del mapa de ubicaciones.
- Los inventarios anteriores de arte conservan sus rutas originales. El catálogo traduce sus referencias al lugar actual sin reescribir su historia.
- `NeoProjectOrganization.RollbackMoves()` revierte movimientos por GUID; para recuperar también cambios de código se usa el ZIP del respaldo. No ejecutar la preparación original de nuevo sobre el proyecto reorganizado.

## Estado de cierre

Consultar [estado de validación](STATUS.md). La carpeta original `Assets/Sprites` quedó archivada después de liberar su bloqueo de Windows. El Editor se dejó con la paleta de rocas seleccionada.
