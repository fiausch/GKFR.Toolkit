using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace GKFR.Speedometer
{
    // Speedometer - Shows current kart speed in km/h
    //
    // Usage:
    // - Press F6 to toggle speedometer on/off
    //
    [BepInPlugin(PluginGuid, PluginName, PluginVersion)]
    public class Plugin : BaseUnityPlugin
    {
        public const string PluginGuid = "gkfr.speedometer";
        public const string PluginName = "Tera GKFR Speedometer";
        public const string PluginVersion = "1.0.0";

        internal static Plugin Instance;
        internal static new ManualLogSource Logger;

        ConfigEntry<bool> enabledEntry;
        ConfigEntry<KeyCode> toggleKey;
        ConfigEntry<bool> showKmh;
        ConfigEntry<bool> showMph;
        ConfigEntry<float> updateInterval;

        bool speedometerActive;
        float speed;
        float lastUpdate;
        Harmony harmony;

        public string Id => PluginGuid;
        public string DisplayName => "Speedometer";
        public string Description => "Shows current kart speed. F6 toggle.";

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
            toggleKey = Config.Bind("Input", "ToggleKey", KeyCode.F6, "Key to toggle speedometer.");
            showKmh = Config.Bind("Display", "ShowKmh", true, "Show speed in km/h.");
            showMph = Config.Bind("Display", "ShowMph", false, "Show speed in mph.");
            updateInterval = Config.Bind("General", "UpdateInterval", 0.1f, "Update interval (seconds).");

            harmony = new Harmony(PluginGuid);
            harmony.PatchAll(typeof(SpeedometerPatches));
            
            Logger.LogInfo("Tera GKFR Speedometer loaded. Press " + toggleKey.Value + " to toggle.");
        }

        void Update()
        {
            if (!Enabled) return;
            
            if (Input.GetKeyDown(toggleKey.Value))
            {
                speedometerActive = !speedometerActive;
                Logger.LogInfo("Speedometer " + (speedometerActive ? "enabled" : "disabled"));
            }
            
            // Update speed from Kart physics
            if (Time.time >= lastUpdate + updateInterval.Value)
            {
                UpdateSpeed();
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
                        // Get speed from physics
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

        void OnGUI()
        {
            if (!Enabled || !speedometerActive) return;
            
            // Calculate speeds
            float kmh = speed * 3.6f; // Convert from m/s to km/h
            float mph = kmh * 0.621371f;
            
            // Create style
            GUIStyle style = new GUIStyle();
            style.fontSize = 24;
            style.normal.textColor = Color.white;
            style.alignment = TextAnchor.MiddleRight;
            
            // Get screen dimensions
            float width = Screen.width;
            float height = Screen.height;
            
            // Draw background panel
            GUI.backgroundColor = new Color(0f, 0f, 0f, 0.7f);
            GUI.Box(new Rect(width - 180f, 20f, 160f, 80f), "");
            
            // Draw speed
            GUI.contentColor = Color.white;
            if (showKmh.Value)
            {
                GUI.Label(new Rect(width - 165f, 35f, 140f, 20f), string.Format("KM/H: {0:0}", kmh), style);
            }
            if (showMph.Value)
            {
                GUI.Label(new Rect(width - 165f, 60f, 140f, 20f), string.Format("MPH: {0:0}", mph), style);
            }
        }

        void OnDisable()
        {
            harmony?.UnpatchSelf();
        }
    }
    
    static class SpeedometerPatches
    {
    }
}
