# Fondo de arboleda — 27 de octubre de 2026

La escena `Assets/_Project/Scenes/Playable/Visual32BosqueDelCauce.unity` rellena sus huecos y un margen exterior de 32 casillas con follaje de los árboles existentes. No se crea suelo ni se amplía el recorrido.

Se reutilizan las capas `Foreground` y `Foreground LV1`: follaje opaco más oscuro debajo y copas completas de dos por dos casillas en filas alternadas encima. Los nuevos tiles de decoración son `ArboledaFondo` y `ArboledaCopa_0..3`, en `Assets/_Project/Tiles/Vegetation`; ninguno tiene colisión. Sus sprites referencian la hoja existente `treeForeground.png`, sin modificar el PNG ni las subdivisiones originales.

Para actualizar el relleno después de pintar el mapa: **Neo → Mapa → Rellenar vacíos con arboleda de fondo**. La herramienta excluye todas las celdas visuales existentes, preserva Terrain y Colliders, y comprueba las referencias, matrices y colores de los tiles originales antes de guardar. Solo reemplaza los tiles de fondo que ella misma creó. Los nuevos espacios vacíos continúan siendo inaccesibles porque no reciben Terrain.

Antes de cada aplicación se conserva una copia del estado completo de la escena, incluidos los cambios pendientes del autor, en `Backups/ForestBackground`. La evidencia automática está en `docs/validation/forest-background.json`. La revisión es visual y de integridad de tiles; no incluye una partida completa.
