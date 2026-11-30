using UnityEngine;

namespace CozyTrack
{
    // El lienzo se dibuja a 390×844: se escala entero (sin deformar) para caber en la columna de la pantalla.
    public class LayoutFit : MonoBehaviour
    {
        Vector2 design;
        void Awake() { design = ((RectTransform)transform).sizeDelta; }
        void LateUpdate()
        {
            var me = (RectTransform)transform; var p = me.parent as RectTransform; if (!p || design.x <= 0) return;
            var size = p.rect.size; float s = Mathf.Min(size.x / design.x, size.y / design.y);
            if (s > 0) me.localScale = Vector3.one * s;
        }
    }
}
