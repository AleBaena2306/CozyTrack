# Lienzo de diseño → Unity

El lienzo «Cozy Track · UI» (https://claude.ai/artifact/Gx52dEyfb7Nc6CAgPDWzSa) es la fuente de la UI.
Lo que se mueva, gire, recoloree o reescriba allí se ve igual en Unity.

## Flujo
1. Alejandro edita la pantalla en el lienzo.
2. Pide a Claude «pasa el diseño a Unity».
3. Claude descarga los artboards y ejecuta:
   `python3 tools/canvas2unity/export.py <carpeta con los .dc.html> . Home=HomeToybox HudRace=HudRaceToybox`
4. Se generan `Assets/CozyTrack/Resources/UI/Layout/<Pantalla>.json` y sus imágenes; commit, push y pull.
5. Unity reconstruye la pantalla al arrancar (`CozyGame.Layout.cs`). Si falta el JSON o algún id, usa la UI antigua por código.

## Reglas en el lienzo
- `data-u="id"`: elemento que el código necesita (textos dinámicos, botones, barras, huecos). No borrarlo; moverlo sí.
- `data-mock`: solo de muestra (coche 3D, escena de carrera, avisos). No se exporta; con `data-u` queda solo su caja.
- Cajas con color, borde, radio y sombra se rehacen como piezas de Unity; lo demás (SVG, degradados, bordes
  discontinuos o distintos por lado) se exporta como imagen a 3x.

## Pantallas pasadas
| Unity | Artboard |
|---|---|
| Home | HomeToybox (B · Home: toy box) |
| HudRace | HudRaceToybox (HUD · Race / level) |
