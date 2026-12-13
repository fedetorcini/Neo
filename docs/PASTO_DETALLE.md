# Pasto con mayor detalle — 27 de octubre de 2026

Se incorporó una textura con más briznas pequeñas y variaciones de verde, manteniendo la luminosidad media del pasto anterior. Se generó con la herramienta de imágenes usando el tile existente como referencia; la fuente está en `ArtSources/GrassDetail/grass-detailed-source.png` y la muestra normalizada en `grass-detailed-native.png`.

`NeoGrassDetailAuthoring` adapta la muestra al material existente y sustituye únicamente píxeles que coinciden con el pasto anterior, dentro de máscaras de suelo. Conserva los dos píxeles exteriores de cada cuadro para mantener las conexiones. No modifica el PNG de árboles ni añade flores o elementos nuevos al mapa.

Se actualizaron 262 piezas o fotogramas en seis recursos: Pallete1, safari, Path32Pieces, PathNarrow, Pond32Frames y Terrain. La actualización incluye el pasto incrustado en transiciones para mantener una apariencia consistente. Se conserva la base de render de 16 píxeles por tile; las hojas de trabajo mantienen sus tamaños e identificadores.

Comprobaciones: distribución y colisiones idénticas; metadatos de importación, referencias y rectángulos de sprites conservados; alfa y bordes de PNG sin cambios. Compilación del Editor completada y composición revisada desde Unity. Informe: `docs/validation/grass-detail.json`. Respaldo: `Backups/GrassDetail/20261027-201612`. Se conservaron los cambios pendientes de la escena sin guardarla ni reconstruirla.

![Pasto revisado dentro del mapa](images/grass-detail.png)
