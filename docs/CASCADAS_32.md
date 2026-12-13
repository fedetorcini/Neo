> Guía histórica. La edición actual y la paleta simplificada están documentadas en [AGUA_SIMPLIFICADA.md](AGUA_SIMPLIFICADA.md). Las escenas de muestra de esta guía están archivadas fuera de Assets.

# Cascadas de 32×32

Kit añadido el 27 de octubre de 2026. El bosque no se repinta y los nueve assets de río anteriores conservan sus referencias y representación de 16 px.

Para una caída cuya propia superficie sea una pared de piedras expuestas, usar la [variante CascadaRocosa](CASCADA_ROCOSA_32.md), basada en el video del autor. La roca completa descrita aquí se conserva como otro recurso.

## Roca integrada en la caída

La muestra ahora utiliza **RocaCascada_0 … RocaCascada_8**: agua que entra por la parte superior de la piedra, recorre su superficie y cae por pequeños escalones de su frente. Conserva los píxeles de la roca original, excepto el agua y una franja de piedra húmeda junto a los canales. Se mantienen sus dos paredes y su silueta completa de 3×3.

En **04 Agua y orillas**, seleccionar el conjunto completo de las columnas **23–25**, filas **4, 3 y 2**, y pintarlo sobre `Terrain LV1` con agua debajo. No girar ni espejar piezas individuales. Las nueve piezas son AnimatedTile con 16 fotogramas a 10 FPS, mismo inicio y sin velocidades aleatorias. La roca seca de las columnas 18–20 permanece disponible.

La nueva [hoja de roca con agua](../Assets/_Project/Art/Environment/Water/Waterfalls32/RocaCascada32.png) contiene 144 sprites de 32×32. La hoja completa representa la roca antes de cortarla en celdas; así las corrientes continúan entre piezas. Añade 0.5625 MiB de píxeles RGBA sin mipmaps. La [fuente artística de los canales](../ArtSources/Waterfalls32/rock-water-source.png) se generó con la herramienta integrada a partir de la roca original, solicitando pequeños cursos de agua sobre su superficie y frente, piedra visible y fondo transparente. Se utiliza su máscara de agua sobre el dibujo original, sin sustituir la roca por la reinterpretación generada.

[Animación de la integración](validation/waterfalls32/roca-integrada-play.gif).

## Dónde está

- [Escena de muestra](../Assets/_Project/Scenes/Reference/Cascadas32_Muestra.unity): dos saltos escalonados alrededor de una roca completa. A la derecha hay ejemplos de una columna, caída alta, caída ancha y caídas laterales hacia ambos lados. No tiene personajes ni modifica las escenas de la build.
- [Tiles del kit](../Assets/_Project/Tiles/Water/Waterfalls32): tres alturas de agua, agua baja, cascada automática y tres orientaciones explícitas. La roca isla es el conjunto completo de nueve piezas, derivado de la roca actual retirando su fondo verde; los originales no cambian.
- [Paleta 04 Agua y orillas](../Assets/_Project/Palettes/04%20Agua%20y%20orillas.prefab): ocho iconos nuevos en una fila separada por encima del catálogo anterior; roca isla completa a la derecha, columnas 18–20.
- [Perfil visual](../Assets/_Project/Tiles/Water/Waterfalls32/Cascadas32_Perfil.asset) y [hoja de sprites](../Assets/_Project/Art/Environment/Water/Waterfalls32/Cascadas32.png).

## Cómo pintar

1. Usar los tiles `Agua_N2`, `Agua_N1` y `Agua_N0` del kit para tramos de mayor a menor altura. `AguaBaja_N0` representa agua baja. Todos conservan una celda de una unidad.
2. Pintar `Cascada_Auto` entre los tramos. El ancho se define por columnas y la altura visual por filas. Los extremos, el labio superior y el impacto se resuelven por vecinos.
3. Para reproducir la muestra, dejar una roca completa entre dos sectores de cascada frontal a diferente altura y conectar ambos con un estanque inferior. Usar `Cascada_Frontal` cuando los vecinos laterales hagan ambigua la detección.
4. `Cascada_Este` y `Cascada_Oeste` fijan la dirección de derrame lateral. Las piezas de 32 px tienen el perfil asignado; las anteriores siguen disponibles como estaban.
5. Pintar la huella física en `Colliders`. Los tiles de dibujo tienen collider None. Este kit no añade escalada, natación ni cambios de navegación.

No colocar otra cortina o espuma estática encima: labio, caída, impacto y espuma entrante se componen dentro del mismo tile. El perfil ya usa colores de agua dulce; no requiere el material `RiverFreshwater`.

## Animación y compatibilidad

El perfil contiene seis secuencias de 16 sprites: agua, agua baja, cortina, labio, impacto y espuma, además de orilla y pared. La velocidad inicial es 10 FPS, ciclo completo de 1,6 segundos. Las piezas equivalentes comparten sprites y fase; no hay un GameObject por celda ni generación de texturas por fotograma durante la reproducción.

`NeoRiverTile.visualProfile` es opcional. Sin perfil se ejecuta el compositor anterior. `fallDirection` usa Automatic por defecto y admite Frontal, East y West. No se renombran campos existentes ni se reemplazan GUID. Los sprites del perfil usan Point, 32 PPU, sin mipmaps y sin compresión con pérdida; necesitan Read/Write para la composición.

`Neo > Cascadas 32 > Crear kit y muestra` crea una instalación nueva y rechaza sobrescribir una existente. `Actualizar materiales del kit` recompone únicamente la hoja nueva desde su fuente, conserva los identificadores de sprites y refresca los ríos. No usar este segundo comando después de pintar manualmente sobre la hoja sin respaldarla.

## Comprobaciones y evidencia

- [Informe de Editor](validation/waterfalls32/editmode.txt): 338 celdas, secuencias completas, 47 estados de orilla, orientación automática y tres orientaciones forzadas, reutilización de caché y compatibilidad de la cascada anterior.
- [Prueba de Play](validation/waterfalls32/playmode.txt): 11 ciclos, los 16 fotogramas observados y memoria estable. La muestra consumió 4.25 MiB de atlas RGBA compuestos, además de la hoja fuente de 0.5 MiB y las piezas de roca; se excluyen copias CPU y objetos Sprite.
- [Animación capturada en Play](validation/waterfalls32/roca-integrada-play.gif), [detalle de la roca](validation/waterfalls32/roca-integrada-detalle.gif), [composición](validation/waterfalls32/frame-00.png) y [variantes](validation/waterfalls32/variants.png).
- [Bosque intacto](validation/waterfalls32/forest-after.txt): mismo hash del archivo de escena antes y después. La escena activa del autor se conserva sin guardarla ni sustituir sus cambios pendientes.

Compilación de Unity sin errores. La consola también registra avisos anteriores de APIs obsoletas y del importador DotNetZip de A*, y un fallo del comprobador de actualizaciones de A* por conexión HTTP no permitida; no corresponden al kit. Esta entrega no genera una build Windows.

## Fuente artística

Se utilizó la herramienta integrada de generación de imágenes para crear [materials-source.png](../ArtSources/Waterfalls32/materials-source.png). El prompt pidió una tira de seis materiales de RPG pixel art: agua cian, agua baja con piedras, orilla rocosa marrón, cortina vertical cian y marfil, espuma y pared de roca cálida, sin etiquetas ni separadores. La herramienta de autoría muestrea esos materiales a 32 px, cierra sus bordes y genera desplazamientos y máscaras deterministas para las funciones animadas. La roca reutiliza los sprites actuales 104–106, 112–114 y 120–122; no se redibuja.
