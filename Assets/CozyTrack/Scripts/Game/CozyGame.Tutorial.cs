using UnityEngine;
using UnityEngine.UI;

namespace CozyTrack
{
    // ==========================================================================================================
    // Primer contacto (FTUE): solo la primera vez que se juega el nivel 1.
    // Paso a paso, y el juego se queda congelado hasta que el jugador hace lo que se le pide:
    //   1. MANTÉN el dedo para arrancar
    //   2. SUELTA antes de la curva (cuando aparece la línea de frenada)
    //   3. DESLIZA para cambiar de carril
    //   4. TOCA el objeto (se le da un turbo)
    // Cada paso: pantalla atenuada, un dedo animado que muestra el gesto y una sola palabra.
    // ==========================================================================================================
    public partial class CozyGame
    {
        int tutStep = -1; float tutT; int tutLane; bool tutFrozen;
        GameObject tutRoot; Image tutDim, tutFinger, tutRing; Text tutWord; RectTransform tutFingerRt;

        void BuildTutorial()
        {
            tutRoot = R("Tutorial", col).gameObject; Fill((RectTransform)tutRoot.transform);
            tutDim = Img(tutRoot.transform, new Color(0.17f, 0.14f, 0.25f, 0.45f), null, "Atenuado"); Fill(tutDim.rectTransform); Soft(tutDim); tutDim.raycastTarget = false;
            var f = R("Dedo", tutRoot.transform); tutFingerRt = f; f.anchorMin = f.anchorMax = new Vector2(0.5f, 0.5f); f.sizeDelta = new Vector2(70 * K, 70 * K);
            tutRing = Img(f, new Color(1, 1, 1, 0.9f), CozyTex.CircleSprite(), "Onda"); tutRing.type = Image.Type.Simple; Fill(tutRing.rectTransform); tutRing.raycastTarget = false;
            tutFinger = Img(f, SunC, CozyTex.CircleSprite(), "Yema"); tutFinger.type = Image.Type.Simple; tutFinger.raycastTarget = false;
            tutFinger.rectTransform.anchorMin = tutFinger.rectTransform.anchorMax = new Vector2(0.5f, 0.5f); tutFinger.rectTransform.sizeDelta = new Vector2(44 * K, 44 * K);
            var border = tutFinger.gameObject.AddComponent<Outline>(); border.effectColor = Ink; border.effectDistance = new Vector2(3 * K, -3 * K);
            tutWord = TB(tutRoot.transform, "", 40, Cream); tutWord.rectTransform.anchorMin = tutWord.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
            tutWord.rectTransform.sizeDelta = new Vector2(320 * K, 60 * K);
            var sh = tutWord.gameObject.AddComponent<Shadow>(); sh.effectColor = Ink; sh.effectDistance = new Vector2(3 * K, -3 * K);
            tutRoot.SetActive(false);
        }

        // ¿toca tutorial en esta carrera? (primera vez en el nivel 1)
        bool TutorialWanted() => !botRun && prof != null && !prof.tutorialDone && prof.level == 0 && mode == "level" && levelNum == 1;

        // se llama al empezar la carrera: sin cuenta atrás, directamente al primer paso
        void TutorialBegin()
        {
            if (!tutRoot) BuildTutorial();
            tutStep = 0; tutT = 0; state = "race"; countT = 0; SetCount("");
            TutFreeze(true);
        }

        void TutFreeze(bool on) { tutFrozen = on; Time.timeScale = on ? 0 : 1; tutRoot.SetActive(on); tutT = 0; }

        void TutorialTick()
        {
            if (tutStep < 0 || player == null) return;
            if (state != "race") { if (state == "end") TutorialEnd(); return; }
            float ut = Time.unscaledDeltaTime; tutT += ut;
            switch (tutStep)
            {
                case 0: // MANTÉN
                    TutShow("HOLD", new Vector2(0, -200), "hold");
                    if (holding) { TutFreeze(false); tutStep = 1; }
                    break;
                case 1: // SUELTA antes de la curva
                    if (!tutFrozen)
                    {
                        if (player.mustBrake && holding && player.crash <= 0) TutFreeze(true);
                        else if (raceT > 25) { tutStep = 2; }   // por si no llega el momento
                    }
                    else
                    {
                        TutShow("LET GO", new Vector2(0, -200), "release");
                        if (!holding) { TutFreeze(false); tutStep = 2; tutT = 0; }
                    }
                    break;
                case 2: // DESLIZA en la siguiente recta
                    if (!tutFrozen)
                    {
                        tutT += Time.deltaTime;
                        if (tutT > 1.2f && Track.Pieces[player.i].straight && player.crash <= 0 && player.v > 2) { TutFreeze(true); tutLane = player.lane; }
                    }
                    else
                    {
                        TutShow("SWIPE", new Vector2(0, -200), "swipe");
                        if (player.lane != tutLane) { TutFreeze(false); tutStep = 3; tutT = 0; }
                    }
                    break;
                case 3: // TOCA el objeto
                    if (!tutFrozen)
                    {
                        tutT += Time.deltaTime;
                        if (tutT > 1.5f && player.crash <= 0) { player.item = "turbo"; player.uses = 0; TutFreeze(true); }
                    }
                    else
                    {
                        Vector2 at = Vector2.zero;
                        if (itemRect) { var lp = ((RectTransform)tutRoot.transform).InverseTransformPoint(itemRect.position); at = new Vector2(lp.x, lp.y); }
                        TutShow("TAP", at, "tap");
                        if (player.item == null) { TutFreeze(false); TutorialEnd(); }
                    }
                    break;
            }
        }

        // dedo animado: «hold» se queda apretando, «release» sube, «swipe» va de lado a lado, «tap» golpea el botón
        void TutShow(string word, Vector2 pos, string gesture)
        {
            float t = tutT, k = Mathf.Repeat(t, 1.2f) / 1.2f;
            var p = pos * K;
            float pulse = 1, ring = 0;
            switch (gesture)
            {
                case "hold": pulse = 0.9f + 0.06f * Mathf.Sin(t * 6); ring = k; break;
                case "release": p += new Vector2(0, Mathf.SmoothStep(0, 90 * K, Mathf.Clamp01(k * 1.4f))); pulse = 1.1f - 0.2f * k; ring = 0; break;
                case "swipe": p += new Vector2(Mathf.Sin(t * 3.2f) * 110 * K, 0); ring = 0.3f; break;
                case "tap": pulse = k < 0.25f ? 0.8f : 1f; ring = k; break;
            }
            tutFingerRt.anchoredPosition = p; tutFinger.rectTransform.localScale = Vector3.one * pulse;
            tutRing.rectTransform.localScale = Vector3.one * (0.6f + ring * 1.1f); tutRing.color = new Color(1, 1, 1, 0.85f * (1 - ring));
            tutWord.text = word; tutWord.rectTransform.anchoredPosition = p + new Vector2(0, (gesture == "tap" ? -95 : 95) * K);
            tutWord.rectTransform.localScale = Vector3.one * (1 + 0.04f * Mathf.Sin(t * 5));
        }

        void TutorialEnd()
        {
            if (tutStep < 0) return;
            tutStep = -1; if (tutRoot) tutRoot.SetActive(false);
            if (tutFrozen) { tutFrozen = false; Time.timeScale = 1; }
            prof.tutorialDone = true; SaveProfile(); Ev("tutorial", "done");
        }
    }
}
