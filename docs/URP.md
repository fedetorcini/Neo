# URP 2D

El 2026-10-25 el proyecto pasó del render pipeline Built-in a **URP 17.6 con 2D Renderer** (rama `urp-migration`). El objetivo es habilitar las luces 2D para la ambientación: clima, hora del día y relámpagos.

## Qué quedó configurado

- `Assets/URPDefaultResources/`: un URP asset por cada Quality level, más `DefaultRenderPipeline` en Graphics. Todos usan `Default_2D_Renderer`. MSAA desactivado.
- Los renderers y materiales que usaban `Sprites/Default` ahora usan `Universal Render Pipeline/2D/Sprite-Lit-Default`, en todas las escenas de `Assets/Scenes` y en los prefabs.
- La Pixel Perfect Camera ahora es `UnityEngine.Rendering.Universal.PixelPerfectCamera`, con 16 PPU, 320×240 y Upscale Render Texture. La versión de `UnityEngine.U2D` no funciona en URP.
- `Neo/River Freshwater` se portó a URP 2D: mantiene el remapeo de color del agua y ahora recibe luz.
- `BosqueDelCauce` tiene un objeto `Global Light 2D` (blanca, intensidad 1). Esa luz es la que va a manejar el clima.

## Reglas al agregar cosas

- Sprites que deben recibir luz: `Sprite-Lit-Default`. Feedback de interfaz en el mundo (por ejemplo la mira): `Sprite-Unlit-Default`.
- Si una escena con sprites lit no tiene ninguna Light2D, se ve distinta: agregale una Global Light 2D.
- `Neo/Visual32/PixelCutout` ya era URP, pero es unlit: no reacciona a las luces.

## Pendiente

- `Assets/Prefabs/Player 1.prefab` (no se usa) sigue con Sprites-Default, porque Unity no deja guardarlo mientras tenga un script faltante.
- Las otras escenas no tienen Global Light 2D.

Comparación antes/después: `docs/design/evidencias/urp/`. Sacando los tiles animados y el Peñón (que cambió en paralelo), la diferencia es de 1/255 por canal.
