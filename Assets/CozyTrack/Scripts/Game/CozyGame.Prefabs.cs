using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace CozyTrack
{
    // ==========================================================================================================
    // Pantallas editables en Unity.
    //
    // El código sigue construyendo la UI (y toda su lógica). Si existe un prefab con el mismo nombre en
    // Resources/UI/Screens, se aplica encima: posiciones, tamaños, giros, colores, imágenes, fuentes y textos
    // tal como los haya dejado en el prefab. Las piezas que añada en el prefab aparecen en el juego y las que
    // borre se ocultan. Los prefabs se crean con el menú Cozy Track > UI (en Play).
    // ==========================================================================================================
    public partial class CozyGame
    {
        public RectTransform UiColumn => col;

        public static string UiKey(Transform t)
        {
            int k = 0; var p = t.parent;
            if (p) for (int i = 0; i < t.GetSiblingIndex(); i++) if (p.GetChild(i).name == t.name) k++;
            return k == 0 ? t.name : t.name + "#" + k;
        }

        void ApplyScreenPrefabs()
        {
            if (!col) return;
            var kids = new List<Transform>(); foreach (Transform c in col) kids.Add(c);
            foreach (var live in kids)
            {
                var pre = Resources.Load<GameObject>("UI/Screens/" + UiKey(live));
                if (!pre) continue;
                try { ApplyTree(pre.transform, live, true); }
                catch (System.Exception e) { Debug.LogWarning("Prefab de pantalla " + live.name + ": " + e.Message); }
            }
        }

        static void ApplyTree(Transform pre, Transform live, bool isRoot)
        {
            if (!isRoot) CopyUiProps(pre, live);
            var map = new Dictionary<string, Transform>();
            foreach (Transform lc in live) map[UiKey(lc)] = lc;
            var orig = pre.GetComponent<UiOrig>();
            var seen = new HashSet<string>();
            foreach (Transform pc in pre)
            {
                string key = UiKey(pc);
                if (map.TryGetValue(key, out var lc)) { seen.Add(key); ApplyTree(pc, lc, false); lc.SetSiblingIndex(Mathf.Min(pc.GetSiblingIndex(), live.childCount - 1)); }
                else if (!pc.GetComponent<UiOrig>())
                {
                    // pieza nueva que ha añadido usted en el prefab
                    var add = Instantiate(pc.gameObject, live, false); add.name = pc.name;
                    add.transform.SetSiblingIndex(Mathf.Min(pc.GetSiblingIndex(), live.childCount - 1));
                }
            }
            // piezas que existían al crear el prefab y usted ha borrado: se ocultan
            if (orig != null && orig.kids != null)
                foreach (var k in orig.kids) if (!seen.Contains(k) && map.TryGetValue(k, out var gone)) gone.gameObject.SetActive(false);
        }

        static void CopyUiProps(Transform pre, Transform live)
        {
            if (pre is RectTransform a && live is RectTransform b)
            {
                b.anchorMin = a.anchorMin; b.anchorMax = a.anchorMax; b.pivot = a.pivot;
                b.sizeDelta = a.sizeDelta; b.anchoredPosition3D = a.anchoredPosition3D;
                b.localRotation = a.localRotation; b.localScale = a.localScale;
            }
            var o = pre.GetComponent<UiOrig>();
            var pi = pre.GetComponent<Image>(); var li = live.GetComponent<Image>();
            if (pi && li)
            {
                li.color = pi.color; li.type = pi.type; li.pixelsPerUnitMultiplier = pi.pixelsPerUnitMultiplier; li.preserveAspect = pi.preserveAspect; li.enabled = pi.enabled;
                if (o == null || pi.sprite != o.sprite) li.sprite = pi.sprite;   // solo si usted ha cambiado la imagen
            }
            var pt = pre.GetComponent<Text>(); var lt = live.GetComponent<Text>();
            if (pt && lt)
            {
                lt.font = pt.font; lt.fontSize = pt.fontSize; lt.fontStyle = pt.fontStyle; lt.color = pt.color; lt.alignment = pt.alignment;
                lt.lineSpacing = pt.lineSpacing; lt.resizeTextForBestFit = pt.resizeTextForBestFit; lt.resizeTextMinSize = pt.resizeTextMinSize; lt.resizeTextMaxSize = pt.resizeTextMaxSize;
                lt.horizontalOverflow = pt.horizontalOverflow; lt.verticalOverflow = pt.verticalOverflow; lt.enabled = pt.enabled;
                if (o == null || !o.hasText || pt.text != o.text) lt.text = pt.text;   // solo si usted ha cambiado el texto
            }
            var pr = pre.GetComponent<RawImage>(); var lr = live.GetComponent<RawImage>();
            if (pr && lr) { lr.color = pr.color; lr.uvRect = pr.uvRect; }
            if (!pre.gameObject.activeSelf && live.gameObject.activeSelf && o != null) live.gameObject.SetActive(false);
        }
    }
}
