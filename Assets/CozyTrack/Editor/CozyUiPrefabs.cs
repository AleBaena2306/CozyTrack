using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace CozyTrack.EditorTools
{
    // Cozy Track > UI: convierte cada pantalla del juego en un prefab que se puede editar a mano.
    // Se usa en Play (las pantallas se construyen al arrancar). Después, cualquier cambio guardado en esos
    // prefabs se aplica solo sobre la UI del juego (CozyGame.Prefabs.cs).
    public static class CozyUiPrefabs
    {
        const string ScreensDir = "Assets/CozyTrack/Resources/UI/Screens";
        const string GenDir = "Assets/CozyTrack/UI/Generated";

        [MenuItem("Cozy Track/UI/Crear prefabs de pantallas (en Play)", priority = 10)]
        static void CreateMissing() => Run(false);

        [MenuItem("Cozy Track/UI/Rehacer TODOS los prefabs (borra sus cambios)", priority = 11)]
        static void RebuildAll()
        {
            if (EditorUtility.DisplayDialog("Rehacer prefabs", "Se sobrescribirán todos los prefabs de pantalla con la UI actual del código y se perderán sus cambios. ¿Seguro?", "Rehacer", "Cancelar")) Run(true);
        }

        [MenuItem("Cozy Track/UI/Abrir carpeta de prefabs", priority = 12)]
        static void Reveal() { var a = AssetDatabase.LoadAssetAtPath<Object>(ScreensDir); if (a) { Selection.activeObject = a; EditorGUIUtility.PingObject(a); } else Debug.Log("Aún no hay prefabs: use «Crear prefabs de pantallas» en Play."); }

        static readonly Dictionary<Sprite, Sprite> spriteCache = new Dictionary<Sprite, Sprite>();

        static void Run(bool force)
        {
            if (!Application.isPlaying) { EditorUtility.DisplayDialog("Cozy Track", "Dale a Play primero: las pantallas se construyen al arrancar el juego. Después vuelve a pulsar este menú.", "Vale"); return; }
            var game = Object.FindFirstObjectByType<CozyGame>();
            if (!game || !game.UiColumn) { Debug.LogWarning("No encuentro la UI del juego."); return; }
            Directory.CreateDirectory(ScreensDir); Directory.CreateDirectory(GenDir);
            spriteCache.Clear();
            var col = game.UiColumn; var size = col.rect.size; if (size.x < 10) size = new Vector2(1080, 1920);
            int made = 0, kept = 0;
            try
            {
                AssetDatabase.StartAssetEditing();
                var kids = new List<Transform>(); foreach (Transform c in col) kids.Add(c);
                foreach (var live in kids)
                {
                    string key = CozyGame.UiKey(live), path = $"{ScreensDir}/{Safe(key)}.prefab";
                    if (Safe(key) != key) continue;   // nombres raros: se salta
                    if (File.Exists(path) && !force) { kept++; continue; }
                    var clone = Object.Instantiate(live.gameObject); clone.name = live.name; clone.SetActive(true);
                    // raíz con el tamaño de la pantalla del móvil, para verla bien en el modo prefab
                    var r = (RectTransform)clone.transform; r.anchorMin = r.anchorMax = new Vector2(0.5f, 0.5f); r.pivot = new Vector2(0.5f, 0.5f); r.sizeDelta = size; r.anchoredPosition = Vector2.zero; r.localScale = Vector3.one; r.localRotation = Quaternion.identity;
                    Prepare(clone.transform);
                    PrefabUtility.SaveAsPrefabAsset(clone, path);
                    Object.Destroy(clone); made++;
                }
            }
            finally { AssetDatabase.StopAssetEditing(); AssetDatabase.Refresh(); }
            Debug.Log($"[Cozy Track] Prefabs de pantalla: {made} creados, {kept} ya existían (no se tocan). Carpeta: {ScreensDir}");
            Reveal();
        }

        static string Safe(string s) => new string(s.Where(ch => char.IsLetterOrDigit(ch) || ch == ' ' || ch == '_' || ch == '-' || ch == '#' || ch == '·').ToArray());

        // marca cada pieza con su estado original y pasa a archivo las imágenes creadas por código
        static void Prepare(Transform t)
        {
            foreach (var img in t.GetComponentsInChildren<Image>(true)) if (img.sprite) img.sprite = AsAsset(img.sprite);
            foreach (var ri in t.GetComponentsInChildren<RawImage>(true)) if (ri.texture && !AssetDatabase.Contains(ri.texture)) ri.texture = null;
            foreach (var tr in t.GetComponentsInChildren<Transform>(true))
            {
                var o = tr.gameObject.GetComponent<UiOrig>(); if (!o) o = tr.gameObject.AddComponent<UiOrig>();
                var tx = tr.GetComponent<Text>(); if (tx) { o.hasText = true; o.text = tx.text; }
                var im = tr.GetComponent<Image>(); if (im) o.sprite = im.sprite;
                var keys = new List<string>(); foreach (Transform c in tr) keys.Add(CozyGame.UiKey(c)); o.kids = keys.ToArray();
            }
        }

        static Sprite AsAsset(Sprite s)
        {
            if (AssetDatabase.Contains(s)) return s;
            if (spriteCache.TryGetValue(s, out var done)) return done;
            var tex = s.texture; Sprite result = null;
            if (tex && AssetDatabase.Contains(tex))
            {
                // textura de Resources usada con Sprite.Create: se usa el sprite del propio archivo
                var p = AssetDatabase.GetAssetPath(tex);
                result = AssetDatabase.LoadAllAssetsAtPath(p).OfType<Sprite>().FirstOrDefault();
            }
            else if (tex)
            {
                byte[] png;
                try { png = tex.EncodeToPNG(); }
                catch
                {
                    var rt = RenderTexture.GetTemporary(tex.width, tex.height, 0, RenderTextureFormat.ARGB32);
                    Graphics.Blit(tex, rt); var prev = RenderTexture.active; RenderTexture.active = rt;
                    var copy = new Texture2D(tex.width, tex.height, TextureFormat.RGBA32, false); copy.ReadPixels(new Rect(0, 0, tex.width, tex.height), 0, 0); copy.Apply();
                    RenderTexture.active = prev; RenderTexture.ReleaseTemporary(rt); png = copy.EncodeToPNG(); Object.Destroy(copy);
                }
                string hash; using (var md5 = System.Security.Cryptography.MD5.Create()) hash = System.BitConverter.ToString(md5.ComputeHash(png)).Replace("-", "").Substring(0, 10).ToLowerInvariant();
                string path = $"{GenDir}/{(string.IsNullOrEmpty(tex.name) ? "img" : Safe(tex.name).Replace(" ", "_").Replace("·", ""))}_{hash}.png";
                if (!File.Exists(path)) File.WriteAllBytes(path, png);
                AssetDatabase.StopAssetEditing();
                AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
                var ti = (TextureImporter)AssetImporter.GetAtPath(path);
                ti.textureType = TextureImporterType.Sprite; ti.spriteImportMode = SpriteImportMode.Single;
                ti.spriteBorder = s.border; ti.spritePixelsPerUnit = s.pixelsPerUnit;
                ti.mipmapEnabled = tex.mipmapCount > 1; ti.wrapMode = tex.wrapMode; ti.filterMode = tex.filterMode;
                ti.alphaIsTransparency = true; ti.textureCompression = TextureImporterCompression.Uncompressed; ti.npotScale = TextureImporterNPOTScale.None;
                ti.SaveAndReimport();
                result = AssetDatabase.LoadAssetAtPath<Sprite>(path);
                AssetDatabase.StartAssetEditing();
            }
            spriteCache[s] = result ? result : s;
            return spriteCache[s];
        }
    }
}
