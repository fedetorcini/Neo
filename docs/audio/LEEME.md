# Música de Neo

La música se compone como código y se sintetiza con instrumentos al estilo de la GBA. No hay grabaciones ni samples.

| Archivo | Qué es |
| --- | --- |
| `tools/Audio/chiptune.py` | Sintetizador: pulso (melodía, arpegios), triangular de 4 bits (bajo), ruido LFSR (percusión), eco y exportación a WAV y MIDI. |
| `tools/Audio/bosque_del_cauce.py` | Partitura del tema del Bosque del Cauce: acordes, melodía por compás, forma y mezcla. |
| `Assets/_Project/Audio/Music/BosqueDelCauce.wav` | El tema renderizado (83,5 s, loop sin corte). |
| `docs/audio/BosqueDelCauce.mid` | La misma partitura en MIDI, para reorquestarla en un DAW. |

## Bosque del Cauce

- **Forma:** Re mayor, 92 BPM, 32 compases: A – A' – B – A'.
- **Secciones A:** presentan el tema.
- **Sección B:** pasa a acordes menores con un registro más bajo y suena unos 2 dB más suave, para que la vuelta del tema se destaque.
- **Color lidio:** el do# sobre sol, en el compás 6 de A', es la única nota "mágica".

Para regenerarla:

`python tools/Audio/bosque_del_cauce.py`

El script verifica que todas las pistas sumen los 128 tiempos. Las colas de las notas y del eco se superponen al inicio para que el loop no tenga corte.

## Importación en Unity

| Ajuste | Valor |
| --- | --- |
| Load Type | Streaming |
| Compresión | Vorbis |
| Calidad | 0,7 |
| Preload Audio Data | desactivado |

La escena usa un `AudioSource` en el objeto `Musica`, configurado así:

| Ajuste | Valor |
| --- | --- |
| Loop | activado |
| Play On Awake | activado |
| Volumen | 0,5 |
| Spatial Blend | 0 (2D) |
