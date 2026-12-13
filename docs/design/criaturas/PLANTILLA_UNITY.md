# Plantilla de criaturas en Unity

Las 15 primeras especies de Neo, elegidas de [IDEAS_150.md](IDEAS_150.md), listas para dibujar sobre la grilla de 32 px (`NeoVisualStandard`: casillas de 32 px, 32 PPU). Se generan con **Neo → Criaturas → Crear plantilla de las 15** (`Assets/Editor/NeoCreatureTemplates.cs`).

![Lámina de escala](lamina-de-escala.png)

## Selección

| Línea | Criaturas | Por qué |
|---|---|---|
| Planta, triple | Brotito → Ramolo → Robledón | Inicial del bosque; la silueta crece de dos hojas a un árbol entero. |
| Lucha / Roca, triple | Pedrugo → Granugo → Montarazo | Ya existen Pedrugo y Granugo; Montarazo completa la línea del ejemplo de escala. |
| Agua | Gotín → Caudalón | Inicial del río; de gota a ajolote, muy legible. |
| Fuego | Chispín → Fogaral | Completa el trío inicial con Brotito y Gotín. |
| Volador | Pluvi → Cumbreal | Único volador; la bola con copete se lee a 12 px. |
| Eléctrico | Lumin → Centellux | Lumin ya existe y es el compañero actual. |
| Legendaria | Sauceano | Guardián del río: ancla la identidad de Bosque del Cauce. |

Quedan dos líneas triples y cuatro dobles, más la legendaria. Faltan bicho, veneno y fantasma; son los primeros candidatos para la próxima tanda.

## Qué genera

| Qué | Dónde | Notas |
|---|---|---|
| Ficha de especie | `Assets/Creatures/Species/NNN_Nombre.asset` (`NeoCreatureSpecies`) | Número, tipos, clase de tamaño, lienzo en píxeles, casillas que ocupa, rasgo de silueta, descripción, evolución y los 30 cuadros. |
| Bestiario | `Assets/Creatures/Bestiary.asset` (`NeoCreatureBestiary`) | Las 15 en orden. |
| Hoja de sprites | `Assets/Visual32/Art/Nombre.png` | Vacía y ya importada (32 PPU, Point, sin compresión) y cortada en 30 cuadros. Solo se crea si no existe; nunca pisa arte dibujado. Mientras falte el arte final, `python tools/Art/CriaturasProvisorias.py` llena las hojas vacías con el dibujo de una pose escalado y animado con saltos y agachadas (todas las filas usan el frente). |
| Controlador de animación | `Assets/Creatures/Animations/Nombre/` | Reposo, caminata y acción en las tres direcciones, con los mismos parámetros que el catálogo de 32 px (`RunDown`, `RunUp`, `RunHorizontal`, `Action*`). Se rehace en cada ejecución. Lumin, Pedrugo y Granugo usan los suyos de `Assets/Visual32/Animations/`. Quedan fuera de esa carpeta para no alterar los 45 clips que exige el validador de Visual 32. |
| Prefab | `Assets/Creatures/Prefabs/Nombre.prefab` | Criatura salvaje armada como las existentes (copia la configuración de `Psyduck`): `Seeker`, `NeoGridMotor` con su ocupación y velocidad, `NeoWildPokemon`, y el hijo `Render` con `SpriteRenderer`, `Animator` y `NeoYSort`. Los voladores flotan. En cada ejecución toma de la ficha la ocupación, la posición de `Render`, el controlador y el sprite; el resto de los cambios hechos en el prefab se conserva. |
| Guía de dibujo | `docs/design/criaturas/plantillas/Nombre_guia.png` | Mismo tamaño que la hoja, para usar como capa de referencia. No se importa a Unity. |
| Lámina de escala | `Assets/Scenes/Creatures/LaminaDeEscala.unity` | Cada línea evolutiva sobre el pasto de 32 px con la cuadrícula y su rótulo, como el ejemplo de Pedrugo, Granugo y Montarazo. |

Las fichas se escriben una sola vez: lo que se cambie después en el Inspector se conserva al volver a generar. Las hojas, la guía y la lámina sí se actualizan cada vez.

## Hoja de sprites

La misma distribución que el catálogo de 32 px (`NeoVisual32Reference`): 10 columnas por 3 filas, todas del tamaño del lienzo.

| | 0–1 | 2–5 | 6–9 |
|---|---|---|---|
| **Frente** | Reposo (2) | Caminata: parado, paso, parado, otro paso | Acción (4) |
| **Espalda** | Reposo (2) | Caminata | Acción (4) |
| **Costado** (mira a la izquierda) | Reposo (2) | Caminata | Acción (4) |

La caminata sigue el ritmo del jugador. El costado derecho se obtiene reflejando el izquierdo.

## Guía de dibujo

- Cada fila tiene un tinte: azul para frente, verde para espalda y naranja para costado.
- Las líneas blancas marcan las casillas de 32 px y el borde oscuro, cada cuadro.
- La línea roja es la fila de los pies; todas las poses apoyan ahí.
- En las XS, la zona oscurecida queda fuera del límite de 24 × 24: el dibujo va solo en el recuadro claro.

## Tamaños

| Especie | Clase | Lienzo | Ocupa |
|---|---|---|---|
| Brotito, Gotín, Chispín, Pluvi | XS | 32 × 32 (dibujo ≤ 24 × 24) | 1 × 1 |
| Ramolo, Pedrugo, Lumin | S | 32 × 32 | 1 × 1 |
| Caudalón, Centellux | M | 64 × 48 | 2 × 1 |
| Granugo, Fogaral | M | 64 × 64 | 2 × 1 |
| Cumbreal | L | 96 × 64 | 3 × 1 |
| Robledón, Montarazo | L | 96 × 96 | 3 × 1 |
| Sauceano | Legendaria | 192 × 192 | 6 × 3 |

«Ocupa» son las casillas del tablero desde los pies (`NeoGridMotor.footprint`); el resto del dibujo sobresale hacia arriba, como Granugo hoy. Lumin, Pedrugo y Granugo conservan sus hojas de 32 px actuales. Los dibujos de una sola pose de [CRIATURAS.md](CRIATURAS.md) sirven de referencia para Brotito, Ramolo, Robledón, Gotín, Caudalón, Chispín, Fogaral, Pluvi y Cumbreal.
