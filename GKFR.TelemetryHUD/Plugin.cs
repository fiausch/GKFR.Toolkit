using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;
using System.Collections.Generic;

namespace GKFR.TelemetryHUD
{
    // Telemetry HUD - Shows speed, boost, lap times
    // Merged from Speedometer and LapTimer mods
    //
    // Usage:
    // - Press F3 to toggle telemetry HUD on/off
    // - Shows current speed in km/h and mph
    // - Shows lap times (current, best)
    //
    // Keybinding: F3

    [BepInPlugin(PluginGuid, PluginName, PluginVersion)]
    public class Plugin : BaseUnityPlugin
    {
        public const string PluginGuid = "gkfr.telemetryhud";
        public const string PluginName = "Fiausch GKFR Telemetry HUD";
        public const string PluginVersion = "1.0.0";

        internal static Plugin Instance;
        internal static new ManualLogSource Logger;

        ConfigEntry<bool> enabledEntry;
        ConfigEntry<KeyCode> toggleKey;
        ConfigEntry<bool> showSpeed;
        ConfigEntry<bool> showKmh;
        ConfigEntry<bool> showMph;
        ConfigEntry<bool> showLapTimes;
        ConfigEntry<float> updateInterval;

        bool telemetryActive;
        float speed;
        float lastUpdate;
        float currentLapTime;
        float bestLapTime = -1f; /* initialized to -1 to indicate no best lap yet */
        int currentLap = 1;
        List<float> lapTimes = new List<float>();
        Harmony harmony;

        // IGkfrMod metadata
        public string Id => PluginGuid;
        public string DisplayName => "Telemetry HUD";
        public string Description => "Speed, lap times. F3 toggle.";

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
            toggleKey = Config.Bind("Input", "ToggleKey", KeyCode.F3, "Key to toggle telemetry HUD.");
            showSpeed = Config.Bind("Display", "ShowSpeed", true, "Show current kart speed.");
            showKmh = Config.Bind("Display", "ShowKmh", true, "Show speed in km/h.");
            showMph = Config.Bind("Display", "ShowMph", false, "Show speed in mph.");
            showLapTimes = Config.Bind("Display", "ShowLapTimes", true, "Show lap times.");
            updateInterval = Config.Bind("General", "UpdateInterval", 0.1f, "Update interval (seconds).");

            harmony = new Harmony(PluginGuid);
            harmony.PatchAll(typeof(TelemetryHUDPatches));

            Logger.LogInfo("Fiausch GKFR Telemetry HUD loaded. Press " + toggleKey.Value + " to toggle.");
        }

        void Update()
        {
            if (!Enabled) return;

            if (Input.GetKeyDown(toggleKey.Value))
            {
                telemetryActive = !telemetryActive;
                Logger.LogInfo("Telemetry HUD " + (telemetryActive ? "enabled" : "disabled"));
            }

            // Update speed from kart physics
            if (Time.time >= lastUpdate + updateInterval.Value)
            {
                UpdateSpeed();
                UpdateLapTime();
                lastUpdate = Time.time;
            }
        }

        void UpdateSpeed()
        {
            var gameMode = Singleton<GameManager>.Instance?.GameMode;
            if (gameMode == null) return;

            foreach (var driver in gameMode.Drivers.Values)
            {
                if (driver != null && driver.Kart != null)
                {
                    var kartPhysic = driver.Kart.GetVehiclePhysic();
                    if (kartPhysic != null)
                    {
                        var speedField = AccessTools.Field(kartPhysic.GetType(), "modifiedSpeed");
                        if (speedField != null)
                        {
                            speed = (float)speedField.GetValue(kartPhysic);
                            break;
                        }
                    }
                }
            }
        }

        void UpdateLapTime()
        {
            currentLapTime += Time.deltaTime;
        }

        void OnGUI()
        {
            if (!Enabled || !telemetryActive) return;

            var gameMode = Singleton<GameManager>.Instance?.GameMode;
            if (gameMode == null) return;

            // Find current player kart
            foreach (var driver in gameMode.Drivers.Values)
            {
                if (driver != null && driver.IsHuman && driver.Kart != null)
                {
                    DrawHUD(driver);
                    break;
                }
            }
        }

        void DrawHUD(object driver)
        {
            float x = 10f;
            float y = 10f;
            float width = 200f;
            float height = 25f;
            float spacing = 5f;

            // Draw background panel
            GUI.backgroundColor = new Color(0f, 0f, 0f, 0.6f);
            GUI.Box(new Rect(x - 5f, y - 5f, width + 10f, 200f), "");

            GUI.contentColor = Color.white;
            GUIStyle labelStyle = new GUIStyle();
            labelStyle.fontSize = 16;
            labelStyle.normal.textColor = Color.white;

            // Speed
            if (showSpeed.Value)
            {
                float kmh = speed * 3.6f;
                float mph = kmh * 0.621371f;
                GUI.backgroundColor = new Color(0f, 0f, 0f, 0.5f);
                GUI.Box(new Rect(x, y, width, height * 2f + spacing), "");
                y += spacing;
                if (showKmh.Value)
                    GUI.Label(new Rect(x + 5f, y, width, height), string.Format("Speed: {0:0} km/h", kmh), labelStyle);
                y += height;
                if (showMph.Value)
                    GUI.Label(new Rect(x + 5f, y, width, height), string.Format("{0:0} mph", mph), labelStyle);
                y += height + spacing;
            }

            // Lap times
            if (showLapTimes.Value)
            {
                GUI.backgroundColor = new Color(0f, 0f, 0f, 0.5f);
                GUI.Box(new Rect(x, y, width, height * 3f + spacing * 2f), "");
                y += spacing;

                string currentLapFormatted = FormatTime(currentLapTime);
                string bestLapFormatted = bestLapTime > 0 ? FormatTime(bestLapTime) : "N/A";

                GUI.Label(new Rect(x + 5f, y + 5f, width, height), "Lap: " + currentLap, labelStyle);
                y += height + spacing;
                GUI.Label(new Rect(x + 5f, y + 5f, width, height), "Current: " + currentLapFormatted, labelStyle);
                y += height + spacing;
                GUI.Label(new Rect(x + 5f, y + 5f, width, height), "Best: " + bestLapFormatted, labelStyle);
            }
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

    static class TelemetryHUDPatches
    {
    }
}
