# Bosque del Cauce: historia, lógica y primera vuelta del core loop

Estado: plan actualizado el 26 de octubre de 2026. No es una descripción de funcionalidades ya integradas en el bosque.

Seguimiento: la primera implementación está documentada en [IMPLEMENTACION_CORE_LOOP_VISUAL32.md](IMPLEMENTACION_CORE_LOOP_VISUAL32.md), con informes de integración, conservación del ambiente y build. La revisión manual de ritmo y recorrido en Windows permanece pendiente.

## Escena objetivo y conservación del ambiente

La historia se implementará en **Visual32 Bosque del Cauce**, escena `Assets/Scenes/Visual32BosqueDelCauce.unity`. La escena anterior `BosqueDelCauce.unity` queda como referencia; no es el destino de esta implementación.

**La historia y la lógica se adaptan al mapa existente. El ambiente solo se modifica si es estrictamente imprescindible para completar el core loop.** Conservar composición, escala Visual32, terreno, vegetación, agua, montañas, caminos, puente, decoración y colisiones estáticas existentes. No repintar tilemaps, regenerar el bosque ni ejecutar herramientas de autoría que reconstruyan el ambiente como parte de la integración.

Ubicar personajes, encuentros, disparadores y checkpoints en espacios ya disponibles, verificando sus huellas y rutas antes de fijar las posiciones. Las ubicaciones del recorrido narrativo son funciones del mapa, no autorización para construir claros, abrir senderos o desplazar elementos existentes. Si una situación no cabe, reubicarla o adaptar su puesta en escena primero.

La roca del rescate y los elementos eléctricos serán objetos de misión localizados, con estados propios de ocupación. Reutilizar instalaciones y accesos existentes; no añadir una compuerta arbitraria sobre un camino para obligar al jugador a completar la historia. Si no existe un acceso adecuado, el relé habilitará el servicio del refugio y la siguiente etapa mediante su interacción, sin levantar una barrera nueva en el paisaje.

Solo después de descartar reubicación, ajuste de huellas y adaptación de la interacción podrá proponerse una modificación ambiental mínima. Documentar la necesidad, las celdas u objetos afectados y comprobar visualmente el resultado. Las diferencias de la escena deben permitir distinguir los objetos de misión de cualquier excepción ambiental.

## Decisiones de implementación confirmadas

- Jugar inicia la aventura en `Visual32BosqueDelCauce`; Continuar restaura la escena y el progreso de la partida. Conservar la compatibilidad de partidas anteriores con su escena original.
- Reutilizar el combate actual en tiempo real, el control directo de compañeros y la energía, adaptando los recursos al aspecto y escala Visual32 de la escena objetivo.
- Para esta demo, la captura de Pikachu es garantizada al alcanzar como máximo el 25 % de salud. Su salud no baja de 1 HP. El guardabosques entrega una Poké Ball tras el rescate; solo se consume en una captura válida, una única vez. Intentar capturar antes del umbral muestra una indicación y no consume el objeto. La captura probabilística queda fuera de esta entrega.
- Reutilizar el guardado central con formato versión 4 para el capítulo. Las partidas válidas de versión 3 continúan en `DemoLevel1`, sin trasladar artificialmente su historia al bosque.
- Checkpoints tras el rescate, tras la captura y antes de Electrode. Guardar también la activación eléctrica, la victoria final y el cierre. Reintentar restaura salud y energía completas, conserva compañeros y consecuencias confirmadas y reinicia los encuentros pendientes.

## Objetivo confirmado por el autor

Toda la escena debe presentar la historia y funcionar como tutorial mediante una vuelta completa del core loop. El autor delega la elección creativa de cómo conseguir al primer compañero. Una sala de empuje o el paseo de los Pokémon, por sí solos, no cumplen este objetivo.

Como contrato de trabajo proponemos esta vuelta, a partir del recorrido anterior documentado y de las mecánicas existentes:

**Explorar → descubrir una necesidad → vincularse con un compañero → controlar y usar su habilidad → combatir → capturar otro compañero → utilizar su nueva capacidad → superar el encuentro final → alcanzar un lugar seguro, recibir la recompensa y guardar.**

Las decisiones narrativas que siguen son propuestas; no canon previamente acordado.

## Dirección narrativa confirmada: aventura shōnen, de cero a héroe

El autor define una trayectoria zero to hero, cercana al anime shōnen, de tono bastante ligero y con momentos impactantes. La historia debe transmitir crecimiento, amistad, humor, rivalidad amistosa y valor frente al miedo. El protagonista empieza sin experiencia y gana reconocimiento mediante decisiones que el jugador ejecuta.

Título de tono provisional para la aventura: **«Pokémon: Hasta alcanzar la cima»**. No fija todavía el objetivo de la campaña ni sustituye el nombre del proyecto.

Título propuesto del capítulo tutorial: **«El día que Machop me eligió»**.

## Propuesta narrativa del primer capítulo

El protagonista está haciendo uno de sus primeros recorridos fuera de casa. Tiene entusiasmo, poca experiencia y un deseo de aventura cuyo objetivo de campaña concretaremos después. Una serie de descargas ha alterado a los Pokémon y un desprendimiento dejó al guardabosques atrapado al otro lado de un paso.

Un Machop joven intenta ayudar. Empuja con fuerza, se frustra y vuelve a intentarlo en la dirección equivocada. El protagonista descubre un hueco lateral: coordinarse y mover la roca hacia ese lugar permite despejar el paso. La solución enseña literalmente que la fuerza y la observación se complementan.

El primer control de Machop nace de una interacción breve para colaborar. Tras el rescate, Machop decide seguir al jugador. Esa decisión es el primer reconocimiento emocional del capítulo y se representa con una acción visible del Pokémon. No requiere introducir un sistema numérico de afinidad.

El guardabosques tiene experiencia, humor y afecto por los Pokémon. Agradece la ayuda y orienta hacia el campamento. Su función es acompañar el descubrimiento mediante frases cortas y reacciones, dejando que el jugador resuelva los problemas.

En el bosque encontramos a un Pikachu alterado por las descargas. El encuentro enseña combate y captura; después muestra su carácter mediante gestos curiosos o pequeñas travesuras. Conseguirlo aporta una capacidad nueva, útil para restablecer el acceso a una instalación del campamento. La incorporación al equipo y la construcción de confianza son momentos diferentes de su vínculo.

La explanada final contiene a Electrode, recuperando el cierre del plan anterior. Sus descargas ponen en riesgo el acceso al refugio. El jugador aplica las habilidades aprendidas y mantiene la iniciativa durante el encuentro. El peso emocional está en comprobar que aquel protagonista y aquel Machop inseguros ahora consiguen actuar juntos bajo presión.

El cierre vuelve al tono cálido: descanso, un gesto cómico entre los compañeros y el reconocimiento concreto del guardabosques por haberlo ayudado. Se resuelve una emergencia local y queda una pregunta sobre las descargas para el capítulo siguiente. Este primer paso permite que el jugador se gane un lugar en la aventura.

### Ritmo emocional y consecuencias para el diseño

- Inicio: curiosidad, torpeza y humor; enseñar al protagonista y a Machop mediante acciones.
- Primer pico: rescate jugable y elección de Machop de acompañarnos.
- Desarrollo: exploración y personalidades distintas; espacio para respirar entre desafíos.
- Segundo pico: encuentro final que exige aplicar lo aprendido y demuestra confianza.
- Cierre: alivio, reconocimiento y una promesa concreta de aventura.

Los momentos impactantes deben apoyarse en preparación y participación del jugador. Las escenas breves pueden destacar una consecuencia, manteniendo legibles los avisos de ataque y respetando el control. La expresividad puede construirse con pausas, orientación, emotes sencillos, sonido y diálogos cortos; no exige producir una cinemática grande antes de completar el core loop.

Para los capítulos posteriores, cada compañero debería aportar una personalidad, una capacidad y una pequeña historia compartida. El crecimiento se expresa mediante nuevas posibilidades, retos mayores y reconocimiento de personajes recurrentes. La meta de campaña y un posible rival quedan por definir.

## Recorrido y aprendizajes

| Momento | Lo que ocurre | Lo que aprende el jugador | Cambio verificable |
| --- | --- | --- | --- |
| 1. Entrada y emergencia | Se oyen/ven indicios del desprendimiento y el guardabosques pide ayuda. | Caminar, mirar el entorno y acercarse a interactuar. | Se presenta un objetivo corto. |
| 2. Ayuda de Machop | Interacción breve para colaborar; se habilita el compañero. | Cambiar de control y regresar al humano. | Machop pasa a ser controlable; su estado se registra. |
| 3. Despejar el paso | Empujar una roca una casilla hasta un lugar seguro. | Habilidad de campo, ocupación y energía. | La roca se mueve realmente y el paso queda libre. No se introduce una placa aquí. |
| 4. Exploración | El guardabosques orienta hacia el campamento; el bosque tiene señales, Pokémon y un desvío breve. | Leer rutas, observar comportamientos, decidir dónde ir. | Checkpoint seguro y dirección clara. |
| 5. Pikachu | Encuentro anunciado, ataques legibles y oportunidad de captura tras debilitarlo. | Atacar, esquivar, reconocer el umbral de captura y capturar. | Se retira su rol de enemigo y se incorpora al equipo una sola vez. |
| 6. Nueva capacidad | Pikachu activa un relé de acceso reconocible junto a una instalación. | Elegir compañero por capacidad y usarla fuera de combate. | Cambian juntos el estado visible y el bloqueo del acceso. |
| 7. Electrode | Encuentro final con ataques anunciados, basado en el prototipo existente. | Aplicar control, posicionamiento, cambio de compañero y recuperación. | El encuentro se completa; se habilita el campamento. |
| 8. Campamento | Reencuentro, descanso y breve cierre de historia. | Entender la recompensa y la continuidad de la aventura. | Curación/recuperación, siguiente destino y avance guardado. |

La capacidad eléctrica resuelve una instalación, no una supuesta debilidad de Electrode a la electricidad. El combate y cualquier sistema de tipos deben definirse expresamente; no inferir reglas que el proyecto todavía no implementa.

El bosque Visual32 actual aporta los espacios para este recorrido. Elegir las celdas de cada situación a partir de su composición y comprobar el recorrido de ambos actores. Conservar el puente y las rutas existentes. El relé debe asociarse a una instalación reconocible; la compuerta solo se contempla si el mapa ya ofrece un acceso apropiado. En caso contrario se restablece el servicio del refugio sin modificar el terreno ni cerrar un sendero existente.

## Qué existe y qué todavía hay que integrar

Inspección de archivos, no una nueva prueba completa de gameplay:

| Base existente | Evidencia | Límite actual |
| --- | --- | --- |
| Jugador y cámara reutilizables | `Assets/Prefabs/PlayerWithCamera.prefab` | Verificar sus enlaces al controlador en la escena definitiva. |
| Movimiento, ocupación y rutas | `NeoGridMotor`, `NeoGridBoard`, A* | Conservar una sola autoridad de paso y las huellas de cada actor. |
| Control del compañero y energía | `Controller`, `PartnerAI`, `PartnerMovement` | El bosque debe conectar correctamente compañeros, UI y progreso. |
| Roca móvil y primer tutorial | `NeoPushRock`, `NeoFirstRoom`, `NeoRanger` | El flujo del primer cuarto no representa por sí solo el capítulo del bosque. |
| Combate de Machop/Pikachu | `DemoPartnerCombat` | Hay que conectarlo con los actores correctos y revisar su apariencia. |
| Enemigos, captura de Pikachu y Electrode | `DemoBattleEnemy`, `DemoAdventureCourse` | Están acoplados al curso anterior; no activar su constructor sobre el bosque. |
| Diálogos, objetivos, pausa y guardado | `DemoBootstrap` | Su guardado actual admite checkpoints concretos de la primera sala; requiere extensión/migración. |
| Pokémon del bosque con prefabs y paseo | `Assets/Prefabs/Pokemon/`, `NeoWildPokemon` | Pasear/animarse no demuestra combate, captura, afinidad ni misiones. |
| Inicio de exploración del bosque | `NeoExplorationScene` | Inicializa navegación y control; no es todavía un director de capítulo. |

`Catchable.cs` contiene el comportamiento antiguo comentado: no tratarlo como sistema de captura listo para enchufar.

## La inteligencia del mapa

### Un estado de capítulo que coordina consecuencias

Separar el progreso de la misión del comportamiento individual de actores y del dibujo del terreno. Para este capítulo basta un coordinador pequeño con estados explícitos; no hace falta empezar con un editor universal de misiones.

Estados propuestos: emergencia descubierta, ayuda de Machop obtenida, paso despejado, Pikachu incorporado, acceso restablecido, encuentro final resuelto y campamento alcanzado.

Los objetos notifican hechos —roca asentada, interacción completada, captura confirmada, enemigo derrotado— y el coordinador decide qué objetivo y consecuencias corresponden. No comprobar cada cuadro si un sprite tiene cierto nombre o si un personaje casualmente llegó a una coordenada.

Cada consecuencia debe poder restaurarse desde guardado: por ejemplo, una compuerta abierta vuelve a cargar abierta, con el mismo bloqueo y diálogo que corresponde. Los eventos repetidos no duplican compañeros ni recompensas.

### Roles de los personajes

- Guardabosques: emergencia → rescatado → guía → cierre en campamento. Diálogos según progreso, sin volver a ofrecer el compañero después de obtenerlo.
- Machop: colaborador → compañero que sigue → control directo → regreso por energía/seguridad. Una sola fuente de órdenes mueve su cuerpo.
- Pikachu del encuentro: reposo/alerta → ataque anunciado → recuperación → debilitado capturable → compañero. La captura desactiva la decisión salvaje y el rol enemigo antes de habilitar seguimiento/control.
- Electrode: espera → aviso de ataque → ataque → recuperación → derrota. No disparar daño antes del aviso ni atacar durante pausa/diálogo.
- Pokémon ambientales: paseo y descanso dentro de su territorio, con su huella física real. Beedrill, Psyduck, Haunter, Dratini y Machoke pueden ambientar y anticipar futuras interacciones sin necesitar cinco misiones adicionales en este capítulo.

A* decide por dónde llegar; el comportamiento decide por qué moverse, cuándo detenerse y a quién responder. Volar o pertenecer a cierta especie no habilita automáticamente cruzar agua o colisiones.

### Reglas de interacción

Cada interactivo especifica quién puede usarlo, distancia, capacidad requerida, respuesta si no se cumple la condición y efecto al completarlo. Una roca responde a la habilidad de empuje; el relé responde a la capacidad eléctrica, no solo a un nombre de especie escrito en un diálogo.

Las reacciones de agua y vegetación son presentación. No deben activar misiones, modificar navegación ni convertirse en evidencia de que el personaje puede atravesar una celda.

## Prefabs y contenido

| Elemento | Reutilización | Trabajo propuesto |
| --- | --- | --- |
| Jugador | `PlayerWithCamera.prefab` | Enlazarlo al capítulo y al progreso. |
| Machop compañero | `Assets/Prefabs/Machop.prefab` y sistemas de compañero | Verificar sprites/Animator/identidad; configurar incorporación narrativa. No sustituirlo silenciosamente por Machoke. |
| Pikachu | Prefab visual del bosque y recursos de ataque de la demo | Preparar rol de encuentro y rol de compañero con transferencia segura. |
| Electrode | Sprites y lógica del prototipo | Crear/configurar un prefab de encuentro persistido en Editor. |
| Guardabosques | `Assets/Resources/Demo/Art/Ranger.png` | Prefab interactivo reutilizable con referencia a sus diálogos. |
| Roca desplazable | Sprite MovableRock y `NeoPushRock` | Empaquetar el objeto de puzzle como prefab; origen, destino y reinicio configurables. |
| Relé y acceso | Consecuencias de puerta existentes como referencia | Prefab interactivo de relé y acceso con estados apagado/activo y cerrado/abierto. |
| Campamento/checkpoint | Flujo de descanso/checkpoint de la demo | Punto de cierre, interacción y posición segura de reaparición. |
| Señales/tutorial | Diálogo, objetivo y HUD existentes | Indicaciones contextuales, aviso de ataque y oportunidad de captura legibles. |

Los nombres finales de estos prefabs no son una API acordada. Los assets visuales compartidos pueden reutilizarse; los roles deben tener una configuración clara para que no queden dos IA activas en el mismo actor.

### Arte que hace falta comprobar o preparar

Prioridad funcional: idle/caminata del jugador y compañeros; ataque/daño/derrota cuando corresponda; roca móvil reconocible; guardabosques; aviso de ataque; feedback de captura; estado visible del relé y del acceso; punto de descanso.

El proyecto ya contiene buena parte de los sprites de personajes y combate. Debemos verificar los frames, escala y pivotes adecuados para Visual32 antes de pedir material nuevo. Si hace falta arte para el relé o un punto de descanso, será un objeto localizado que encaje en un espacio disponible; no requiere recomponer el ambiente ni construir un campamento nuevo. Podemos probar la lógica con recursos existentes y reemplazar los provisionales después.

Retratos de diálogo, cinematográficas, voces, más variantes ambientales y nuevas especies no bloquean la primera vuelta. No son requisitos para empezar.

## Guardado y recuperación

Reutilizar el guardado central, ampliando su formato con una migración explícita; no crear otro archivo de progreso competidor para el bosque. La validación actual del formato y de checkpoints de `DemoBootstrap` es una restricción real que hay que cambiar y probar.

Persistir IDs estables de capítulo/encuentro/objeto, compañeros obtenidos, captura única, posición/estado de la roca, acceso, encuentro final, recompensa y checkpoint. Al cargar, reconstruir un estado seguro y coherente, no restaurar a un actor en medio de un ataque o sobre otra huella.

Reintentar Electrode conserva a los compañeros ya obtenidos. Reiniciar el puzzle no borra toda la misión y solo está disponible antes de completar el rescate. Cada reintento recupera salud y energía completas en un checkpoint seguro. Probar sin sobrescribir la partida normal del autor.

## Orden de construcción

1. Registrar una referencia visual y del estado ambiental de `Visual32BosqueDelCauce`. Localizar entrada, rescate, encuentro de captura, instalación eléctrica, encuentro final y descanso dentro de los espacios existentes. Comprobar recorridos y puntos seguros sin repintar ni reconstruir el mapa.
2. Conectar una primera pasada completa de principio a fin con arte provisional disponible y acciones reales: control, empuje, combate, captura, nueva habilidad y cierre. No reemplazar estas acciones por botones de «misión completada». El objetivo de entrega sigue siendo el ciclo entero.
3. Conectar persistencia, derrota/reintento, reinicio local y eventos que no puedan duplicarse. Recuperar lo útil del prototipo sin reconstruir el bosque en Play.
4. Ajustar comportamiento, claridad de objetivos, ataques y tutorial. Una instrucción nueva por situación; después permitir que el jugador aplique lo aprendido.
5. Revisar arte y jugar el recorrido completo. Evaluar tanto funcionamiento como legibilidad y composición; pasar una prueba de reglas o compilar no certifica el resultado visual.

No fijar todavía una duración ni una fecha de cierre: requieren medir un recorrido real. El plan anterior aspiraba a una demo de 10–15 minutos; sigue siendo una intención por validar.

## Cuándo estará completo

- Una partida nueva puede recorrer todos los momentos hasta el campamento usando entradas reales.
- La aventura se integra en `Visual32BosqueDelCauce`, con recursos coherentes con Visual32 y el ambiente conservado. Comparar el estado inicial y final; cualquier modificación ambiental imprescindible debe estar localizada y justificada.
- El jugador entiende la necesidad de cambiar de compañero y demuestra dos capacidades distintas.
- Se realiza un combate y una captura reales, y la captura incorpora correctamente al nuevo compañero.
- Se resuelve el encuentro final, con posibilidad de perder y reintentar sin repetir capturas ni recompensas.
- Los cambios de roca/acceso coinciden con navegación, dibujo y diálogos.
- Guardar, salir y continuar reconstruye los checkpoints y consecuencias correctos.
- Pausa/diálogos detienen combate e IA que corresponda; ninguna acción atraviesa la UI.
- El recorrido se revisa visualmente en Unity y después en una build Windows antes de presentarlo como tutorial terminado.

## Qué necesitamos del autor

Las decisiones imprescindibles para proponer el capítulo ya fueron delegadas: completar un core loop y elegir creativamente al primer compañero. No pedir al autor que prepare scripts o prefabs antes de poder empezar.

Si existen, serán útiles: la formulación exacta del core loop hablado fuera de estos documentos; ideas/nombres de la historia que debamos respetar; referencias del tono; y rutas a sprites, animaciones o prefabs propios que no estén ya dentro de Neo. Son insumos para ajustar esta propuesta, no una exigencia de rehacer el diseño ni de volver a subir assets accesibles en el proyecto.

Antes del acabado visual conviene comprobar que relé, acceso y punto de descanso encajen en los espacios y recursos existentes de Visual32, y confirmar si se conservan los nombres/personajes propuestos. Para una campaña posterior harán falta la meta del protagonista, el conflicto general y el papel de los compañeros; no hace falta resolver toda esa campaña para construir este tutorial.
