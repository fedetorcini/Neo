# Neo

## La memoria del cauce

Para jugar sin Unity, abrí [NeoWeb/index.html](NeoWeb/index.html) en Chrome o Edge. La aventura narrativa, la galería y el bestiario funcionan sin conexión. **Continuar** recupera la partida en el mismo navegador y ubicación. **Capítulos** permite probar escenas sin modificarla. El archivo del mundo contiene revelaciones del guion.

Las 150 especies del bestiario tienen ocho animaciones. Elegí un movimiento y una orientación para compararlos al cambiar de criatura. **Inspeccionar hoja** muestra el reposo cuadro por cuadro, la secuencia de columnas de cada ciclo y la plantilla descargable.

**Nueva partida → Aventura** conecta 27 misiones principales, 45 secundarias y 24 historias de vínculo. En cada región podés explorar, recuperar tres notas de campo, resolver tres puzzles y desafiar al guardián en un combate de tres contra tres. **Solo historia** conserva el recorrido narrativo anterior. Para probar un jefe sin avanzar la campaña entrá por **Capítulos**, elegí una región y pulsá **Desafiar al guardián**.

En el [mapa](NeoWeb/world/README.md), movete con WASD, cambiá de personaje con C y usá la habilidad con E. En **Equipo** podés relevar, entrenar y evolucionar. En **Bestiario → Técnicas y atributos** se ven los cuatro ataques o apoyos de cada especie, su pasiva y su habilidad de campo. Desde el diario podés exportar una partida para Unity.

- [Taller de personajes](NeoWeb/cast/LEEME.md) y [lámina de retratos](NeoWeb/cast/retratos.png).
- [Catálogo de las 150 especies](NeoWeb/creatures/catalogo.png) y [taller de criaturas](NeoWeb/creatures/LEEME.md).
- [Biblia narrativa](NeoWeb/story/BIBLIA_NARRATIVA.md) y [guion interactivo](NeoWeb/story/story.js). Desde la raíz del repositorio se prueban las ramificaciones con `node NeoWeb/story/story.test.cjs`.

## Proyecto Unity

El [núcleo C#](Assets/_Project/Scripts/CauceRpg) comparte datos con NeoWeb. La [guía de portabilidad](docs/CAUCE.md) explica la importación y los controles. Ejecutá `pwsh -File NeoWeb/verify.ps1` para comparar ambos motores sin abrir Unity.

Proyecto Unity 2D. La escena actual de trabajo es **Visual32BosqueDelCauce**.

- [Bosque del Cauce · recorrido, decisiones y controles](docs/HISTORIA_BOSQUE_PROTOTIPO.md)
- [Guía de carpetas, paletas y herramientas](docs/organization/README.md)
- [Estado y validación de la reorganización](docs/organization/STATUS.md)
- [Paletas de trabajo](Assets/_Project/Palettes)
- [Escena del bosque](Assets/_Project/Scenes/Playable/Visual32BosqueDelCauce.unity)

En Unity, usar **Neo → Proyecto → Paletas de trabajo**. `DemoMenu` conserva su lugar como primera escena de la build. El material histórico permanece recuperable en `Assets/_Archive` y `Backups`.
