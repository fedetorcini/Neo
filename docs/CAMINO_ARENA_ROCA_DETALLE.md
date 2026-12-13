# Detalle de camino, arena y roca — 27 de octubre de 2026

Se añaden granos, pequeñas piedras y variaciones de material al camino y a la arena. La roca recibe una modulación fina de hasta seis niveles RGB, conservando sus caras, sombras y siluetas. Las tres fuentes se generaron con la herramienta de imágenes a partir de los materiales existentes y se conservan, junto con sus muestras nativas, en `ArtSources/GroundDetail`.

`NeoGroundDetailAuthoring` integra el arte dentro de las máscaras actuales. Se preservan los dos píxeles exteriores de cada cuadro, el alfa, las referencias de sprites y los metadatos de importación. Se actualizaron siete recursos, incluyendo el pasto de transición ya trabajado sin modificarlo. No se cambia la base de 16 píxeles por tile ni se guarda o reconstruye la escena del autor.

Validación: distribución y colisiones idénticas; sprites con los mismos identificadores, rectángulos y referencias; píxeles de pasto y agua de los PNG conservados; bordes y alfa sin cambios. Compilación del Editor completada y revisión visual en Unity. Informe: `docs/validation/ground-detail.json`. Respaldo: `Backups/GroundDetail/20261027-202330`.

![Materiales dentro del mapa](images/ground-detail.png)
