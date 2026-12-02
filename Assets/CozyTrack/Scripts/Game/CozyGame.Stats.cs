using System;
using System.Collections.Generic;
using CozyTrack.Online;
using UnityEngine;

namespace CozyTrack
{
    // ==========================================================================================================
    // Analíticas propias y anónimas (aptas para la política de Familias): no se envía ningún identificador.
    // Cada evento es «nombre + clave + valor» y el servidor solo suma contadores por día (worker/cozytrack/stats.js).
    // La retención sale de «active», que se envía una vez al día con los días desde la instalación (d0, d1, d2…).
    // Resumen: https://alejandrobaenaportfolio.com/api/cozytrack/stats
    // ==========================================================================================================
    public partial class CozyGame
    {
        readonly List<string> evQueue = new List<string>();
        float evFlushT; DateTime sessionStartUtc, pausedAtUtc; int lastTutLogged = -99;
        static bool StatsOff => Application.isEditor;

        void Ev(string e, string k, float v = 1)
        {
            if (botRun || StatsOff) return;
            evQueue.Add("{\"e\":\"" + e + "\",\"k\":\"" + CozyApi.Esc(k) + "\",\"v\":" + CozyApi.F(v) + "}");
            if (evQueue.Count >= 40) FlushEv();
        }

        void FlushEv()
        {
            evFlushT = 0;
            if (evQueue.Count == 0) return;
            string json = "{\"ev\":[" + string.Join(",", evQueue) + "]}";
            evQueue.Clear();
            StartCoroutine(CozyApi.Post("ev", json, null));
        }

        static int DayNumber(DateTime utc) => (int)(utc.Date - new DateTime(2026, 1, 1)).TotalDays;

        // Al abrir el juego (o al volver tras más de 30 min fuera)
        void StatsSession()
        {
            if (botRun || StatsOff) return;
            sessionStartUtc = DateTime.UtcNow;
            int today = DayNumber(sessionStartUtc);
            if (!PlayerPrefs.HasKey("ctInstallDay")) PlayerPrefs.SetInt("ctInstallDay", today);
            if (PlayerPrefs.GetInt("ctActiveDay", -1) != today)
            {
                PlayerPrefs.SetInt("ctActiveDay", today);
                Ev("active", "d" + Mathf.Clamp(today - PlayerPrefs.GetInt("ctInstallDay"), 0, 99));
                Ev("version", Application.version);
                Ev("platform", Application.platform.ToString());
            }
            Ev("session", "s");
            PlayerPrefs.Save();
        }

        void StatsTick()
        {
            if (botRun || StatsOff) return;
            if (tutStep != lastTutLogged) { if (tutStep >= 0) Ev("tutorial", "step" + tutStep); lastTutLogged = tutStep; }
            evFlushT += Time.unscaledDeltaTime;
            if (evFlushT > 60f) FlushEv();
        }

        void OnApplicationPause(bool paused)
        {
            if (botRun || StatsOff) return;
            if (paused)
            {
                pausedAtUtc = DateTime.UtcNow;
                Ev("session_len", "s", (float)(pausedAtUtc - sessionStartUtc).TotalSeconds);
                FlushEv();
            }
            else if (pausedAtUtc != default && (DateTime.UtcNow - pausedAtUtc).TotalMinutes > 30) StatsSession();
        }

        void OnApplicationQuit()
        {
            if (botRun || StatsOff) return;
            Ev("session_len", "s", (float)(DateTime.UtcNow - sessionStartUtc).TotalSeconds);
            FlushEv();
        }

        // clave de la carrera: «L12» en niveles, si no el modo (survival = elim, daily, time, online)
        string RaceKey() => mode == "level" ? "L" + levelNum : mode;
    }
}
