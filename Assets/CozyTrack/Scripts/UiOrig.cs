using UnityEngine;

namespace CozyTrack
{
    // Marca que lleva cada pieza de los prefabs de pantalla: cómo era al crearse el prefab.
    // Sirve para saber qué ha cambiado usted (textos, imágenes, piezas borradas) y aplicarlo sobre la UI del juego.
    [DisallowMultipleComponent]
    public class UiOrig : MonoBehaviour
    {
        public bool hasText; public string text;
        public Sprite sprite;
        public string[] kids;
    }
}
