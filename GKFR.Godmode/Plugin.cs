using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace GKFR.Godmode
{
    [BepInPlugin(PluginGuid, PluginName, PluginVersion)]
    public class Plugin : BaseUnityPlugin
    {
        public const string PluginGuid = "gkfr.godmode";
        public const string PluginName = "Fiausch GKFR Godmode";
        public const string PluginVersion = "1.0.0";

        internal static Plugin Instance;
        internal static new ManualLogSource Logger;

        ConfigEntry<bool> enabledEntry;
        ConfigEntry<KeyCode> toggleKey;
        ConfigEntry<bool> disableDamage;
        ConfigEntry<int> godmodeMode;
        
        bool godmodeActive;
        int currentMode = 0;
        Harmony harmony;
        
        public string Id => PluginGuid;
        public string DisplayName => "Godmode";
        public string Description => "Makes karts invincible. F5 toggles godmode.";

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
            toggleKey = Config.Bind("General", "ToggleKey", KeyCode.F5, "Key to toggle godmode.");
            disableDamage = Config.Bind("General", "DisableDamage", true, "Disable damage when godmode active.");
            godmodeMode = Config.Bind("General", "GodmodeMode", 0, "0=player,1=all humans,2=all karts,3=AI");

            harmony = new Harmony(PluginGuid);
            harmony.PatchAll(typeof(GodmodePatches));
            
            Logger.LogInfo("Fiausch GKFR Godmode loaded. Toggle with " + toggleKey.Value + ".");
        }

        void Update()
        {
            if (Input.GetKeyDown(toggleKey.Value) && Enabled)
            {
                godmodeActive = !godmodeActive;
                currentMode = (currentMode + 1) % 4;
                Logger.LogInfo("Godmode " + (godmodeActive ? "on" : "off") + " - Mode: " + currentMode);
                GodmodePatches.SetGodmodeState(godmodeActive, currentMode);
            }
        }

        void OnDisable()
        {
            if (godmodeActive)
            {
                godmodeActive = false;
                GodmodePatches.SetGodmodeState(false, 0);
            }
        }
        
        void OnDestroy()
        {
            harmony?.UnpatchSelf();
        }
    }
    
    static class GodmodePatches
    {
        private static bool isGodmodeActive = false;
        private static int godmodeMode = 0;
        private static Plugin plugin => Plugin.Instance;
        
        public static void SetGodmodeState(bool active, int mode)
        {
            isGodmodeActive = active;
            godmodeMode = mode;
            
            // Apply godmode to all relevant drivers immediately
            ApplyGodmodeToAll();
        }
        
        private static void ApplyGodmodeToAll()
        {
            if (!plugin.Enabled) return;
            
            var gameMode = Singleton<GameManager>.Instance?.GameMode;
            if (gameMode == null) return;
            
            foreach (var driver in gameMode.Drivers.Values)
            {
                if (driver != null)
                {
                    bool shouldProtect = false;
                    switch (godmodeMode)
                    {
                        case 0: shouldProtect = driver.IsHuman; break;
                        case 1: shouldProtect = driver.IsHuman; break;
                        case 2: shouldProtect = true; break;
                        case 3: shouldProtect = !driver.IsHuman; break;
                    }
                    
                    if (shouldProtect && isGodmodeActive)
                    {
                        driver.SetInvulnerabilityActive(true);
                        Plugin.Logger?.LogInfo("Godmode: Invulnerability enabled for driver " + driver.Id);
                    }
                    else
                    {
                        driver.SetInvulnerabilityActive(false);
                        Plugin.Logger?.LogInfo("Godmode: Invulnerability disabled for driver " + driver.Id);
                    }
                }
            }
        }
        
        // Patch SetInvulnerabilityActive to ensure it works correctly
        [HarmonyPrefix]
        [HarmonyPatch(typeof(Driver), "SetInvulnerabilityActive")]
        static bool SetInvulnerabilityActivePrefix(Driver __instance, bool value)
        {
            if (!isGodmodeActive || !plugin.Enabled)
                return true;
            
            bool shouldProtect = false;
            switch (godmodeMode)
            {
                case 0: shouldProtect = __instance.IsHuman; break;
                case 1: shouldProtect = __instance.IsHuman; break;
                case 2: shouldProtect = true; break;
                case 3: shouldProtect = !__instance.IsHuman; break;
            }
            
            if (shouldProtect && value == false)
            {
                // Prevent disabling invulnerability when godmode is active
                Plugin.Logger?.LogInfo("Godmode: Prevented disabling invulnerability for driver " + __instance.Id);
                return false;
            }
            
            return true;
        }
    }
}
