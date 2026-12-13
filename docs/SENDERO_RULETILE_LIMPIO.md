# Limpieza del RuleTile de sendero

PathTile conserva su GUID, su clase NeoFriendRuleTile, los amigos de escaleras, el collider por defecto y las celdas que lo utilizan. Sus salidas se componen ahora con 47 estados de conexiones, sin reflejar o rotar la textura de arena.

Se aplica un margen uniforme de dos píxeles y esquinas exteriores redondeadas. Las esquinas interiores siguen el mismo margen, de modo que las piezas se conectan sin dientes de pasto, remates abultados ni cortes en los cruces. La textura proviene de la muestra independiente de arena de Terrain.png, que no contiene sombras de borde de la hoja compartida.

Los sprites se guardan en Assets/_Project/Art/Environment/Sheets/Path32Pieces.asset. El horneado repetido reutiliza los 47 subassets, sin cambiar sus identificadores. Los sprites antiguos no se eliminan, porque otras piezas de la paleta pueden seguir utilizándolos. La preparación está en NeoPathRuleCleanup.cs, dentro de Editor/Authoring.

Validación: 256 combinaciones seleccionan su estado correcto a 32 px/32 PPU, con collider por defecto y orientación fija. Se comprueban 128 casos de conexión con la escalera y 65536 muestras de borde compartido en 2048 configuraciones adyacentes. Se verifica la distribución lógica antes y después de cada operación; los giros derivados de las reglas de sendero cambian deliberadamente. La escena no se repinta ni se guarda.

Las pruebas se ejecutan en escenas temporales de previsualización que se cierran al terminar. No se realiza una build ni una partida completa para este cambio de presentación.

Informes: docs/validation/path-cleanup-result.txt y path-cleanup-backup.txt. Las carpetas Backups/PathCleanup-* conservan cada etapa; la más antigua contiene el asset anterior a la limpieza. Evidencias: docs/design/environment32/path-before-cleanup.png, path-after-cleanup.png y path-corners-cleanup.png.
