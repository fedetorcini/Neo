# Laguna: continuidad de orillas

Los salientes aparecieron porque el horneado combinaba una esquina exterior de Pallete1_200 que alcanzaba el límite de la celda con tramos rectos de lago_pasto que dejaban seis píxeles de margen. La diferencia era visible al unir piezas, aunque cada regla seleccionara el estado correcto.

Se elimina esa mezcla: las cinco formas de cuarto (centro, interior, exterior, borde horizontal y vertical) utilizan la misma plantilla existente. Se conservan los 47 estados, ocho fotogramas sincronizados, los 376 identificadores de sprites y las referencias del asset Pond. No se modifica ni se guarda el mapa.

Validación: 65536 muestras de borde compartido en 2048 configuraciones de dos celdas adyacentes, tanto horizontales como verticales. Todas coinciden. Las 256 configuraciones individuales mantienen sus ocho fotogramas, orientación fija y densidad 32. La distribución actual de la escena coincide con la capturada antes del cambio.

El inventario histórico completo no puede validarse porque PondExtras.png fue eliminado del proyecto fuera de esta corrección. No se recrea ese recurso retirado; la laguna animada utiliza Pond32Frames.asset, cuyos identificadores se verifican por separado.

Evidencia: docs/design/environment32/pond-shore-seams-fixed.png. Informes: docs/validation/pond-shore-seams.txt. Respaldo: Backups/PondSeams-20261027-001132.
