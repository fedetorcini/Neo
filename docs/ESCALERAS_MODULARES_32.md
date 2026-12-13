# Escaleras modulares de montaña a 32×32

Disponibles en **07 Escaleras modulares**, dentro de Assets/_Project/Palettes. La paleta contiene los cuatro RuleTiles y ejemplos de uno a seis tiles de ancho.

## Uso

Elegir EscaleraMontana_Norte, Este, Sur u Oeste y pintar un rectángulo. El nombre indica la dirección de subida; el mismo tramo se baja caminando en sentido contrario.

- Norte/Sur: ancho horizontal de 1 a 6 tiles; largo vertical de 1 a 4 filas.
- Este/Oeste: ancho vertical de 1 a 6 tiles; largo horizontal de 1 a 4 columnas.
- Un nivel visual equivale a una fila de desnivel, según la definición del autor.
- Inicio, salida, tramo central, paredes laterales y remates de una sola celda se eligen por los vecinos. Las diagonales no cambian las piezas.
- Pintar el arte sobre Terrain o Terrain LV1. El bloqueo continúa en Colliders: dejar libres las celdas del paso, como en el resto del mapa.

El sistema sigue usando el movimiento actual del Grid; no se añade un sistema nuevo de alturas físicas ni teletransportes. Los ejemplos son rectángulos continuos; una vuelta o bifurcación de escalera requiere un descansillo de terreno.

## Integración

EscaleraMontana.asset mantiene su GUID y sus 16 sprites MountainStairs_0..15 mantienen sus identificadores, recortes, pivotes y 32 PPU. La escalera horizontal antigua recibe una versión compatible de una celda. Las tres orientaciones nuevas son RuleTiles separados, con 16 piezas cada uno.

Mountain y PathTile reconocen las cuatro orientaciones como conexiones. Mountain recibe el soporte NeoFriendRuleTile ya existente en el proyecto, conservando sus condiciones de vecinos y salidas. El generador antiguo delega en NeoModularStairsAuthoring y deja de volver a importar sprites a 16 PPU. El empaquetador histórico del terreno no sobrescribe estas hojas con los escalones metálicos antiguos.

No se repinta ni se guarda la escena. La cámara de revisión se restaura a su posición y tamaño anteriores.

## Validación y arte

Se validan las 96 combinaciones de cuatro orientaciones, cuatro largos y seis anchos: 840 celdas. También se prueban 1024 patrones de vecinos, la conservación de los 16 identificadores anteriores y las conexiones con ambos terrenos. Los 512 casos puros de montaña/sendero producen exactamente el mismo sprite, orientación y collider antes y después del soporte de escaleras.

Evidencias: docs/design/stairs32/stairs-overview.png, stairs-catalogue.png y stairs-in-scene.png. El catálogo recorre Norte, Este, Sur y Oeste de arriba hacia abajo, con largos 1–4 en filas y anchos 1–6 en columnas. Informe: docs/validation/modular-stairs32.txt. Respaldos: Backups/ModularStairs-*; el más antiguo contiene los assets previos al reemplazo.

Arte generado con la herramienta integrada ImageGen, a partir de las referencias Visual32 del proyecto. Fuente guardada en docs/design/stairs32/generated-masters.png. El recorte y empaquetado en módulos usa vecino más cercano; se preservan las proporciones nativas de las losas y se preparan tapas para piezas únicas. Prompt completo en docs/design/stairs32/prompt.md.
