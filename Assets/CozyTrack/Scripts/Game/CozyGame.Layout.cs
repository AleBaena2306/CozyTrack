using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace CozyTrack
{
    // ==========================================================================================================
    // Pantallas que vienen del lienzo de diseño (HTML).
    //
    // tools/canvas2unity/export.py abre cada artboard en Chrome, deja que el navegador maquete y vuelca el
    // resultado a Resources/UI/Layout/<Pantalla>.json (+ imágenes de lo que no es una caja simple). Aquí se
    // reconstruye con uGUI: misma posición, tamaño, giro, colores, bordes, sombras, radios y textos.
    // El código solo «engancha» la lógica por los ids (data-u="..." en el lienzo).
    // ==========================================================================================================
    public partial class CozyGame
    {
        [Serializable] class LNode { public int p; public string n, id, img, t, font, align; public float x, y, w, h, rot, sc = 1, op = 1, r, bw, size, pad; public float[] bg, bc, sh, color; public int btn, mask; }
        [Serializable] class LDoc { public string screen; public float w, h; public LNode[] nodes; }

        class UiLayout
        {
            public RectTransform root;
            public readonly Dictionary<string, RectTransform> rt = new Dictionary<string, RectTransform>();
            public readonly Dictionary<string, Image> face = new Dictionary<string, Image>(), img = new Dictionary<string, Image>();
            public readonly Dictionary<string, Text> text = new Dictionary<string, Text>();
            public readonly Dictionary<string, Button> btn = new Dictionary<string, Button>();
            public Text T(string id) => text.TryGetValue(id, out var t) ? t : null;
            public void On(string id, Action a) { if (btn.TryGetValue(id, out var b)) b.onClick.AddListener(() => a()); }
        }

        static Color LCol(float[] c, int o = 0) => c == null || c.Length < o + 4 ? Color.clear : new Color(c[o] / 255f, c[o + 1] / 255f, c[o + 2] / 255f, c[o + 3]);
        void RoundOrSoft(Image i, float r) { if (r > 0.5f) { i.sprite = CozyTex.Round(); Radius(i, r); } else Soft(i); }

        UiLayout BuildLayout(string screen, Transform parent)
        {
            var ta = Resources.Load<TextAsset>("UI/Layout/" + screen); if (!ta) return null;
            LDoc doc;
            try { doc = JsonUtility.FromJson<LDoc>(ta.text); } catch (Exception e) { Debug.LogWarning("Lienzo " + screen + ": " + e.Message); return null; }
            if (doc?.nodes == null || doc.nodes.Length == 0) return null;
            var L = new UiLayout();
            var content = new Transform[doc.nodes.Length];
            for (int i = 0; i < doc.nodes.Length; i++)
            {
                var n = doc.nodes[i];
                if (n.p < 0)
                {
                    var root = R("Lienzo · " + screen, parent);
                    root.anchorMin = root.anchorMax = new Vector2(0.5f, 1); root.pivot = new Vector2(0.5f, 1); root.anchoredPosition = Vector2.zero;
                    root.sizeDelta = new Vector2(doc.w * K, doc.h * K);
                    root.gameObject.AddComponent<LayoutFit>();
                    L.root = root; content[i] = root; continue;
                }
                var par = content[n.p] ? content[n.p] : L.root;
                var rt = R(string.IsNullOrEmpty(n.id) ? n.n : n.id, par);
                rt.anchorMin = rt.anchorMax = new Vector2(0, 1); rt.pivot = new Vector2(0.5f, 0.5f);
                rt.anchoredPosition = new Vector2((n.x + n.w / 2) * K, -(n.y + n.h / 2) * K);
                rt.sizeDelta = new Vector2(n.w * K, n.h * K);
                rt.localRotation = Quaternion.Euler(0, 0, -n.rot);
                if (Mathf.Abs(n.sc - 1) > 0.001f && n.sc > 0) rt.localScale = Vector3.one * n.sc;
                if (n.op < 0.999f) { var cg = rt.gameObject.AddComponent<CanvasGroup>(); cg.alpha = n.op; }
                Transform cont = rt; Graphic target = null;

                if (!string.IsNullOrEmpty(n.t))
                {
                    // texto: caja exacta medida en el navegador; crece hacia donde crecía en el lienzo
                    var t = rt.gameObject.AddComponent<Text>();
                    t.font = n.font == "big" ? fontBig : n.font == "black" ? fontBlack : font;
                    t.fontSize = Mathf.RoundToInt(n.size * K); t.color = LCol(n.color); t.text = n.t;
                    t.alignment = n.align == "c" ? TextAnchor.MiddleCenter : n.align == "r" ? TextAnchor.MiddleRight : TextAnchor.MiddleLeft;
                    t.horizontalOverflow = HorizontalWrapMode.Overflow; t.verticalOverflow = VerticalWrapMode.Overflow;
                    t.supportRichText = true; t.raycastTarget = false;
                    var owner = doc.nodes[n.p];
                    if (!string.IsNullOrEmpty(owner.id) && !L.text.ContainsKey(owner.id)) L.text[owner.id] = t;
                }
                else if (!string.IsNullOrEmpty(n.img))
                {
                    // lo que no es una caja simple (SVG, degradados, cuadros...): imagen rasterizada a 3x
                    var sp = Resources.Load<Sprite>("UI/Layout/" + n.img);
                    if (!sp) { var tex = Resources.Load<Texture2D>("UI/Layout/" + n.img); if (tex) sp = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f)); }
                    var im = Img(rt, Color.white, sp, "Imagen"); im.type = Image.Type.Simple; im.raycastTarget = false;
                    Fill(im.rectTransform, -n.pad * K, -n.pad * K, -n.pad * K, -n.pad * K);
                    target = im;
                    if (!string.IsNullOrEmpty(n.id)) L.img[n.id] = im;
                }
                else
                {
                    if (n.sh != null && n.sh.Length >= 6)
                    {
                        var s = Img(rt, LCol(n.sh, 2), null, "Sombra"); RoundOrSoft(s, n.r); s.raycastTarget = false;
                        Fill(s.rectTransform, n.sh[0] * K, -n.sh[1] * K, -n.sh[0] * K, n.sh[1] * K);
                    }
                    Image faceImg = null;
                    if (n.bw > 0)
                    {
                        var b = Img(rt, LCol(n.bc), null, "Borde"); RoundOrSoft(b, n.r); Fill(b.rectTransform); b.raycastTarget = false;
                        faceImg = Img(b.transform, n.bg != null ? LCol(n.bg) : Color.clear, null, "Cara"); RoundOrSoft(faceImg, Mathf.Max(0, n.r - n.bw));
                        Fill(faceImg.rectTransform, n.bw * K, n.bw * K, n.bw * K, n.bw * K);
                    }
                    else if (n.bg != null)
                    {
                        faceImg = Img(rt, LCol(n.bg), null, "Cara"); RoundOrSoft(faceImg, n.r); Fill(faceImg.rectTransform);
                    }
                    if (faceImg)
                    {
                        faceImg.raycastTarget = false; cont = faceImg.transform; target = faceImg;
                        if (n.mask == 1) faceImg.gameObject.AddComponent<Mask>().showMaskGraphic = true;
                        if (!string.IsNullOrEmpty(n.id)) L.face[n.id] = faceImg;
                    }
                }
                if (n.btn == 1)
                {
                    if (!target) { var hit = rt.gameObject.AddComponent<Image>(); hit.color = Color.clear; target = hit; }
                    target.raycastTarget = true;
                    var b = rt.gameObject.AddComponent<Button>(); b.targetGraphic = target; b.transition = Selectable.Transition.None;
                    if (!string.IsNullOrEmpty(n.id)) L.btn[n.id] = b;
                }
                if (!string.IsNullOrEmpty(n.id)) L.rt[n.id] = rt;
                content[i] = cont;
            }
            return L;
        }

        // ---------------- INICIO ----------------
        bool BuildHomeLayout(Transform T0)
        {
            var L = BuildLayout("Home", T0); if (L == null) return false;
            // coche 3D en el hueco «showroom» (con la proporción de su textura)
            if (L.rt.TryGetValue("showroom", out var sr))
            {
                if (!showRT) { showRT = new RenderTexture(1024, 640, 24, RenderTextureFormat.ARGB32) { name = "Escaparate", antiAliasing = 1 }; showRT.Create(); }
                var ri = R("Coche", sr).gameObject.AddComponent<RawImage>(); ri.texture = showRT; ri.raycastTarget = false;
                var rr = ri.rectTransform; rr.anchorMin = rr.anchorMax = new Vector2(0.5f, 0.5f);
                float w = sr.sizeDelta.x * 1.65f; rr.sizeDelta = new Vector2(w, w / 1.6f); rr.anchoredPosition = Vector2.zero;
            }
            lvlChip = L.T("lvl"); lvlNext = L.T("lvlNext");
            if (L.img.TryGetValue("lvlBarFill", out var lf)) { lvlBar = lf; MakeFill(lf, 0); } else if (L.face.TryGetValue("lvlBarFill", out var lf2)) { lvlBar = lf2; MakeFill(lf2, 0); }
            coinPill = L.T("coinsText");
            L.On("settings", OpenSettings);
            for (int k = 0; k < 4; k++)
            {
                int kk = k; string s = "." + k;
                L.On("chest" + s, () => ChestTap(kk));
                L.face.TryGetValue("chest" + s, out chestFace[k]);
                if (L.img.TryGetValue("chestImg" + s, out chestImg[k])) chestImg[k].preserveAspect = true;
                chestLabel[k] = L.T("chestLabel" + s); chestSub[k] = L.T("chestSub" + s);
            }
            L.On("race", () => OpenPick("race")); raceNo = L.T("raceNo");
            L.On("survival", () => OpenPick("elim"));
            L.On("online", OpenOnline); onlineSub = L.T("onlineSub"); onlineBadge = L.T("onlineBadge");
            return lvlChip && coinPill && chestFace[0] && raceNo;
        }

        // ---------------- HUD DE CARRERA ----------------
        Text posSuf, posOf; int posNumSize;
        RectTransform safeLabel;
        bool BuildHudLayout(Transform s)
        {
            var L = BuildLayout("HudRace", s); if (L == null) return false;
            posText = L.T("posNum"); posSuf = L.T("posSuf"); posOf = L.T("posOf"); if (posText) posNumSize = posText.fontSize;
            if (L.rt.TryGetValue("pause", out var pr)) pauseBtn = pr.gameObject; L.On("pause", OpenPause);
            lapText = L.T("lapText"); coinText = L.T("hudCoinsText"); timeText = L.T("timeText");
            if (L.rt.TryGetValue("time", out var tr)) timeRoot = tr.gameObject;
            L.rt.TryGetValue("item", out itemRect); L.face.TryGetValue("item", out itemBg);
            if (L.btn.TryGetValue("item", out var ib)) Destroy(ib);   // el objeto se usa con el multitáctil, no con el EventSystem
            if (L.img.TryGetValue("itemIcon", out itemIcon)) itemIcon.preserveAspect = true;
            itemName = L.T("itemName"); itemHint = L.T("itemSub");
            curveLbl = L.T("curveChip"); L.face.TryGetValue("curveChip", out curveBg);
            Image fill = null; if (!L.img.TryGetValue("speedFill", out fill)) L.face.TryGetValue("speedFill", out fill);
            if (fill) { MakeFill(fill, 0); fill.sprite = CozyTex.Round(); Radius(fill, 7); fill.type = Image.Type.Sliced; fill.color = SunC; fillImg = fill; fillRect = (RectTransform)fill.transform.parent; }
            L.rt.TryGetValue("safeNotch", out safeRect); L.rt.TryGetValue("safeLabel", out safeLabel);
            if (safeLabel && safeRect) safeLabel.SetParent(safeRect, true);   // la etiqueta SAFE se mueve con la marca
            bool ok = posText && lapText && coinText && timeText && itemRect && itemBg && itemIcon && itemName && itemHint && curveLbl && curveBg && fillImg && safeRect && pauseBtn;
            if (!ok) { Debug.LogWarning("Lienzo HudRace: faltan ids, se usa el HUD por código"); Destroy(L.root.gameObject); posSuf = posOf = null; safeLabel = null; }
            return ok;
        }
        // marca de la velocidad segura sobre la barra (0..1)
        void SetSafe(float sx)
        {
            if (safeLabel == null) { safeRect.anchorMin = new Vector2(sx, -0.45f); safeRect.anchorMax = new Vector2(sx, 1.45f); return; }
            var p = safeRect.anchoredPosition; safeRect.anchorMin = safeRect.anchorMax = new Vector2(sx, 1); safeRect.anchoredPosition = new Vector2(0, p.y);
        }

        // barra de progreso: el relleno pasa a estirarse con anclas (SetBar mueve su anchorMax.x)
        static void MakeFill(Image fill, float v)
        {
            if (!fill) return;
            var node = (RectTransform)fill.transform.parent;
            node.localRotation = Quaternion.identity; node.name += " (barra)";
            node.anchorMin = Vector2.zero; node.anchorMax = new Vector2(Mathf.Clamp01(v), 1); node.pivot = new Vector2(0, 0.5f);
            node.offsetMin = node.offsetMax = Vector2.zero;
            Fill(fill.rectTransform);
        }
    }
}
