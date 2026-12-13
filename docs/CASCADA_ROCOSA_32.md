> Guía histórica. La edición actual y la paleta simplificada están documentadas en [AGUA_SIMPLIFICADA.md](AGUA_SIMPLIFICADA.md). Las escenas de muestra de esta guía están archivadas fuera de Assets.

# Cascada sobre pared rocosa

Actualización: el agua se unificó con el río del bosque y se incorporaron [esquinas exteriores, interiores y diagonales](CASCADAS_ESQUINAS_32.md). Esa guía describe las piezas actuales y su ubicación en la paleta.

Variante basada en el video del autor del 27 de octubre: la propia cara de la cascada está formada por piedras expuestas, con agua descendiendo entre ellas y espuma al pie. Es distinta de la roca completa de 3×3 atravesada por arroyos; ese asset permanece disponible.

## Uso

En **04 Agua y orillas**, la fila superior nueva contiene:

- **CascadaRocosa_Auto**: orientación por vecinos.
- **CascadaRocosa_Frontal**: pared que mira hacia la cámara; recomendada para el ejemplo del video.
- **CascadaRocosa_Este / Oeste**: variantes laterales.

Pintar estas piezas en `Rio` entre agua superior e inferior. El ancho y la altura los define el número de columnas y filas pintadas. No necesita colocar una roca separada encima. El compositor incorpora labio, extremos e impacto. Las colisiones se pintan en `Colliders`, como en el resto del mapa.

[Escena de muestra](../Assets/_Project/Scenes/Reference/CascadaRocosa32_Muestra.unity): una pared ancha con un salto escalonado, inspirada en la composición del video. No se aplicó al bosque ni se añadió a las escenas de la build.

## Recursos

- [Cuatro tiles y perfil](../Assets/_Project/Tiles/Water/Waterfalls32/Rocosa).
- [Hoja animada](../Assets/_Project/Art/Environment/Water/Waterfalls32/CascadaRocosa32.png): 16 fotogramas de 32×32, 10 FPS, Point, sin mipmaps ni compresión con pérdida.
- [Referencia del autor](validation/rocky-waterfall32/user-reference.png).
- [Muestra animada](validation/rocky-waterfall32/cascada-rocosa.gif).

La piedra conserva su posición y color entre fotogramas. Solo se anima el agua: 270 píxeles por pieza, frente a 754 píxeles de material estático. No se desplaza la textura completa de roca.

La herramienta integrada de generación de imágenes creó [rock-face-source.png](../ArtSources/Waterfalls32/rock-face-source.png) usando el video como referencia de estilo: una textura repetible de pared vertical con grandes piedras marrones y canales finos de agua cian y blanca, sin silueta de roca completa ni banda de espuma dibujada. La herramienta de autoría genera los fotogramas con piedra fija y reflejos que bajan por los canales. Comparte los demás materiales con el perfil de cascada anterior.

## Validación

[Prueba de Play](validation/rocky-waterfall32/playmode.txt): 11 ciclos completos, 16 fotogramas observados, memoria de las piezas de cascada estable en 0.625 MiB RGBA. Este valor excluye el resto del río, las hojas importadas, copias CPU y objetos Sprite.

[Validación de material y escena](validation/rocky-waterfall32/validation.txt): piedra estática, agua animada, celdas sin sprites vacíos, colisiones separadas, cascada anterior y roca completa conservadas. Unity recompiló sin errores.

Durante la generación del arte se detectó un guardado del bosque a las 15:14:29, anterior a la creación del perfil (15:15:34) y la muestra (15:15:36), hora de Buenos Aires. Se conservó ese guardado; el hash inicial no se utiliza para revertirlo. La implementación modifica únicamente nuevos recursos, la paleta de agua y herramientas de autoría/validación.
