using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;
using System.Collections.Generic;

namespace GKFR.LapTimer
{
    // Lap Timer - Records and displays lap times
    //
    // Usage:
    // - Press F7 to toggle lap timer on/off
    // - Records best lap, current lap, and all laps
    //
    [BepInPlugin(PluginGuid, PluginName, PluginVersion)]
    public class Plugin : BaseUnityPlugin
    {
        public const string PluginGuid = "gkfr.laptimer";
        public const string PluginName = "Tera GKFR Lap Timer";
        public const string PluginVersion = "1.0.0";

        internal static Plugin Instance;
        internal static new ManualLogSource Logger;

        ConfigEntry<bool> enabledEntry;
        ConfigEntry<KeyCode> toggleKey;
        ConfigEntry<float> updateInterval;

        bool lapTimerActive;
        float currentLapTime;
        float bestLapTime;
        List<float> lapTimes = new List<float>();
        int currentLap = 1;
        int lastCheckpoint = 0;
        Harmony harmony;

        public string Id => PluginGuid;
        public string DisplayName => "Lap Timer";
        public string Description => "Records and displays lap times. F7 toggle.";

        public bool Enabled
        {
            get => enabledEntry.Value;
            set => enabledEntry.Value = value;
        }

        void Awake()
        {
            Instance = this;
            Logger = base.Logger;
            
            enabledEntry = Config.Bind("General", "Enabled", true, "Master switch.");
            toggleKey = Config.Bind("Input", "ToggleKey", KeyCode.F7, "Key to toggle lap timer.");
            updateInterval = Config.Bind("General", "UpdateInterval", 0.1f, "Update interval (seconds).");

            harmony = new Harmony(PluginGuid);
            harmony.PatchAll(typeof(LapTimerPatches));
            
            Logger.LogInfo("Tera GKFR Lap Timer loaded. Press " + toggleKey.Value + " to toggle.");
        }

        void Update()
        {
            if (!Enabled) return;
            
            if (Input.GetKeyDown(toggleKey.Value))
            {
                lapTimerActive = !lapTimerActive;
                Logger.LogInfo("Lap timer " + (lapTimerActive ? "enabled" : "disabled"));
                Reset();
            }
            
            if (lapTimerActive)
            {
                UpdateLapTime();
            }
        }

        void Reset()
        {
            currentLapTime = 0f;
            currentLap = 1;
            lapTimes.Clear();
            lastCheckpoint = 0;
        }

        void UpdateLapTime()
        {
            currentLapTime += Time.deltaTime;
        }

        void OnGUI()
        {
            if (!Enabled || !lapTimerActive) return;
            
            // Format times
            string currentLapFormatted = FormatTime(currentLapTime);
            string bestLapFormatted = bestLapTime > 0 ? FormatTime(bestLapTime) : "N/A";
            
            // Create style
            GUIStyle style = new GUIStyle();
            style.fontSize = 20;
            style.normal.textColor = Color.white;
            style.alignment = TextAnchor.MiddleLeft;
            
            float x = 20f;
            float y = 20f;
            float width = 200f;
            float height = 100f;
            
            // Draw background panel
            GUI.backgroundColor = new Color(0f, 0f, 0f, 0.7f);
            GUI.Box(new Rect(x, y, width, height), "");
            
            GUI.contentColor = Color.white;
            GUI.Label(new Rect(x + 10f, y + 20f, width, 20f), "Current Lap: " + currentLap, style);
            GUI.Label(new Rect(x + 10f, y + 45f, width, 20f), "Time: " + currentLapFormatted, style);
            GUI.Label(new Rect(x + 10f, y + 70f, width, 20f), "Best Lap: " + bestLapFormatted, style);
        }

        string FormatTime(float seconds)
        {
            int minutes = (int)(seconds / 60f);
            float remainingSeconds = seconds % 60f;
            int milliseconds = (int)((remainingSeconds - (int)remainingSeconds) * 1000f);
            return string.Format("{0:00}:{1:00}.{2:000}", minutes, (int)remainingSeconds, milliseconds);
        }

        void OnDisable()
        {
            harmony?.UnpatchSelf();
        }
    }
    
    static class LapTimerPatches
    {
    }
}
