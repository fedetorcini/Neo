# Bordes de pasto recuperados

Se recupera el borde superior horizontal de `Assets/Pallete/Pallete1_2.asset`, disponible en `Pallete`, Layer1, celda (1, 1). Mantiene su GUID y collider; el dibujo vuelve a mostrar la franja superior de tierra sobre el pasto nuevo.

Se unifica el pasto incrustado en las piezas de acantilado de Pallete1 con la muestra Visual32 del suelo, conservando las zonas de roca. El empaquetador distingue estas superficies de la vegetación para conservar hojas y arbustos.

La importación modifica únicamente Pallete1.png. Se comprueban los 1825 identificadores y tamaños físicos del inventario y la distribución actual del mapa; no se guarda ni se reconstruye la escena. El respaldo y la referencia de distribución están en `docs/validation/grass-edges-baseline.txt`. La escena estaba limpia y continúa limpia.

Evidencia: `docs/design/environment32/grass-edges-after.png` y `grass-edges-scene.png`. No se modifican hojas de agua ni metadatos de importación.
