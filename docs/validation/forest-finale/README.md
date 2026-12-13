# Bosque del Cauce · Pruebas del 13 de diciembre de 2026

La entrega para Windows se encuentra en `Builds/BosqueDelCauce/NEO.exe`. El ZIP contiene el juego y sus dependencias. Extraer todo junto antes de abrir NEO.exe.

## Evidencia

- [41 comprobaciones de historia y escena](editmode.json) y [72 comprobaciones de decisiones](endings.json). Las nueve combinaciones de cierre se ejercitaron como estados serializados. Se comprobaron también la devolución única, los dos órdenes de recogida y la inmutabilidad del cierre.
- [Ensayo de interacciones](interactions.txt). La primera partida automatizada completa en Windows usó traslados entre puntos de interés.
- [Recorrido en Windows](runtime.txt). Pasaron 65 comprobaciones. El motor avanzó por casillas hasta el anciano, la práctica, el colgante, la segunda conversación, la persecución y el puente. El ensayo activó las opciones de la interfaz y probó cancelar la salida, salir de nuevo, créditos, menú y continuar. [Partida aislada](test-save.json).
- [Inicio en Play](editor-arrival.png), [préstamo](elder.png), [derrumbe](trapped.png), [rescate](rescue.png), [salida](exit.png), [epílogo](ending.png) y [créditos](credits.png).

## Alcance y reproducción

La prueba automatizada usó la versión de QA para Windows. Adelantó diálogos, llamó a métodos de interacción y colocó a los actores en posiciones de prueba para comprobar las restricciones de empuje del estrecho y el seguimiento. El recorrido completo con teclado sin ayudas y el balance de audio quedan para una revisión humana. El ejecutable de distribución se compiló aparte sin el controlador de pruebas.

Para repetir la prueba en una copia de trabajo aislada, incluir temporalmente `tools/Validation/NeoForestPlayerTest.cs` en Assets y hacer que `DemoBootstrap.AdvancePressed` también acepte un pulso cada 24 fotogramas si NEO_TEST_FOREST vale YES. Compilar un jugador de Windows de prueba. Ejecutarlo con NEO_TEST_FOREST=YES y NEO_DEMO_SAVE_PATH apuntando a un JSON de prueba en un directorio existente y separado llamado forest-finale. Utilizar una carpeta vacía para conservar los resultados previos. La marca de éxito es FINALE_COMPLETE sin líneas FAIL. No incluir esas modificaciones en la distribución.

En el editor 6000.6.7f1 se evita iniciar la interfaz de depuración de URP en Play y se posterga la persistencia del menú hasta la carga del juego. Se verificó que se puede iniciar y detener Play en Visual32BosqueDelCauce. El actualizador de A* aún registra una conexión HTTP rechazada en el editor. No se relajaron las opciones de red.
