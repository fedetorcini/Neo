# Plan visual: base de 16 píxeles por tile

Fecha: 25 de octubre de 2026. Estado de este respaldo: implementación del rework todavía no iniciada. El punto de recuperación conserva el proyecto previo a la migración.

## Objetivo

Renovar todo el proyecto funcional para que las criaturas originales, los personajes y el escenario se lean claramente al tamaño real de juego. El 26 de octubre el autor corrigió la base aprobada: **16 píxeles por tile, permitiendo cuadros mayores cuando hagan falta**. Esta decisión reemplaza el objetivo anterior de 32 píxeles por tile. El nombre del archivo se conserva para mantener los enlaces existentes.

## Estándar

- Cada casilla conserva una unidad de mundo y se renderiza a 16 píxeles por unidad.
- Corrección del 26 de octubre: **Pedrugo debe verse del mismo tamaño que el sprite original de Machop**, aproximadamente una casilla y un pequeño excedente lateral. Machop_0 mide 20 píxeles visibles de alto a 20 PPU: una casilla de altura. La medida se toma de la pose de pie, sin contar márgenes transparentes ni usar la pose más encogida para imponer aumentos de 2× o 3×. Las especies grandes conservan su tamaño natural; las muy pequeñas igualmente deben alcanzar una casilla visible.
- Los cuadros de criatura pueden superar 16 × 16; se eligen según el cuerpo y los márgenes que necesitan todas sus poses. El dibujo y la huella física son independientes: ajustar la presencia visual no cambia automáticamente ocupación, colisiones ni puzzles.
- Cámara de referencia: 320 × 180, ampliación entera, sin estiramiento y con márgenes donde sean necesarios. Las cámaras del bosque conservan su campo de visión al pasar de 640 × 480 a 320 × 240.
- Las hojas fuente de mayor resolución ya producidas se conservan con sus subdivisiones e identificadores; la cámara las rasteriza sobre la base de 16 píxeles por tile. No se fuerza cada criatura a caber en un cuadro de 16 × 16 ni se duplica su tamaño físico por cambiar la densidad de la cámara.
- Diseñar y revisar a resolución nativa. Ampliar o reducir automáticamente imágenes no cuenta como acabado final.
- Frente, espalda y costado, con reflejo lateral cuando corresponda. Por orientación: dos poses de reposo, cuatro de movimiento y cuatro de ataque cuando la acción ya exista.
- Revisar escalas heredadas y deformaciones procedurales para preservar nitidez.
- La escala es proporcional y uniforme por hoja, conservando el apoyo y el tamaño entre orientaciones. Se elimina el requisito de ampliación entera que sobredimensionaba a las criaturas. La referencia de tamaño vigente es Machop, según la corrección del autor; Red deja de ser el mínimo obligatorio.

## Alcance

- Criaturas originales, jugador, personajes y enemigos utilizados en bosque, demo y combate.
- Terrenos, caminos, arquitectura, escaleras, puentes, árboles y transiciones.
- Ríos, orillas, cascadas, espuma y animaciones de agua.
- Decoraciones, sombras, transparencias y reacciones a las pisadas.
- Ataques, proyectiles, impactos y efectos de interacción.
- Retratos, iconos, barras y menús; la interfaz no queda restringida a tiles cuadrados.
- Importadores, paletas y generadores, centralizando las medidas actualmente fijadas en 16 píxeles.

Conservar distribución de mapas, coordenadas, velocidades, distancias de interacción, huellas, puzzles, combate y guardados. No añadir mecánicas ni ampliar mapas. Mantener las escenas archivadas como referencias históricas.

## Entregas

1. Crear una referencia jugable separada con jugador, criatura eléctrica, abeja, luchador y criatura grande, más terreno, escalera, árbol, río y decoración. Revisarla dentro del juego antes de producir el catálogo completo.
2. Adaptar cámara, importación y generadores. Crear copias recuperables y correspondencias entre recursos anteriores y nuevos; preservar identificadores y referencias cuando sea posible.
3. Producir e integrar familias completas: personajes y criaturas; terreno y arquitectura; agua y decoración; efectos e interfaz. Regenerar variantes derivadas desde sus familias.
4. Actualizar todas las escenas funcionales y los recursos cargados dinámicamente. Eliminar la mezcla transitoria de estándares y comprobar la compilación.

## Criterios de cierre

- Criaturas y acciones reconocibles al tamaño normal de juego.
- Sin desenfoque, variaciones involuntarias de escala, deslizamiento de pies ni saltos entre direcciones.
- Terrenos y animaciones sin costuras ni fondos opacos accidentales.
- Movimiento, seguimiento, ocupación, empuje, puzzles, combate, transiciones y guardados conservan su comportamiento.
- Escenas funcionales y generadores utilizan el nuevo estándar.

Los diseños recientes son exploraciones, no diseños definitivos obligatorios. Conservar los nombres actuales como identificadores internos durante la migración. El esfuerzo principal es arte y animación, seguido de herramientas, integración y pruebas; no se plantea reescribir el movimiento.
