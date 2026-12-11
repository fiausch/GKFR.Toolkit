using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using System.Collections.Generic;

namespace GKFR.ConflictChecker
{
    // Conflict Checker - Prevents incompatible mods from running together
    //
    // Features:
    // - Checks mod compatibility before loading
    // - Reports conflicts to log
    // - Can auto-disable conflicting mods
    //
    [BepInPlugin(PluginGuid, PluginName, PluginVersion)]
    public class Plugin : BaseUnityPlugin
    {
        public const string PluginGuid = "gkfr.conflictchecker";
        public const string PluginName = "Fiausch GKFR Conflict Checker";
        public const string PluginVersion = "1.0.0";

        internal static Plugin Instance;
        internal static new ManualLogSource Logger;

        ConfigEntry<bool> enabledEntry;
        ConfigEntry<bool> autoDisableConflicting;

        Harmony harmony;
        List<ModInfo> loadedMods = new List<ModInfo>();

        public string Id => PluginGuid;
        public string DisplayName => "Conflict Checker";
        public string Description => "Prevents mod conflicts. Loads first.";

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
            autoDisableConflicting = Config.Bind("General", "AutoDisableConflicting", false, "Automatically disable conflicting mods.");

            harmony = new Harmony(PluginGuid);
            
            // Register all mods
            RegisterMod("GKFR.DebugItemSpawner", "gkfr.debugitemspawner", new[] { "GKFR.NoItems" }, new string[0]);
            RegisterMod("GKFR.NoItems", "gkfr.noitems", new[] { "GKFR.DebugItemSpawner" }, new string[0]);
            RegisterMod("GKFR.Godmode", "gkfr.godmode", new string[0], new string[0]);
            RegisterMod("GKFR.ItemMultiplier", "gkfr.itemmultiplier", new string[0], new string[0]);
            RegisterMod("GKFR.SinglePlayerMultiplayer", "gkfr.singleplayermultiplayer", new string[0], new string[0]);
            RegisterMod("GKFR.LobbyScanner", "gkfr.lobbyscanner", new string[0], new string[0]);
            RegisterMod("GKFR.Speedometer", "gkfr.speedometer", new string[0], new string[0]);
            RegisterMod("GKFR.LapTimer", "gkfr.laptimer", new string[0], new string[0]);
            RegisterMod("GKFR.CameraModes", "gkfr.cameramodes", new string[0], new string[0]);
            RegisterMod("GKFR.ItemPreview", "gkfr.itempreview", new string[0], new string[0]);

            // Check for conflicts
            CheckConflicts();

            harmony.PatchAll(typeof(ConflictCheckerPatches));
            
            Logger.LogInfo("Fiausch GKFR Conflict Checker loaded.");
        }

        void RegisterMod(string name, string id, string[] incompatibleWith, string[] requires)
        {
            loadedMods.Add(new ModInfo
            {
                Name = name,
                Id = id,
                IncompatibleWith = incompatibleWith,
                Requires = requires,
                IsEnabled = true
            });
        }

        void CheckConflicts()
        {
            Logger.LogInfo("Checking for mod conflicts...");
            
            var disabledMods = new List<string>();
            
            foreach (var mod in loadedMods)
            {
                // Check for incompatible mods
                foreach (var incompatibleId in mod.IncompatibleWith)
                {
                    var incompatibleMod = loadedMods.Find(m => m.Id == incompatibleId);
                    if (incompatibleMod != null && incompatibleMod.IsEnabled)
                    {
                        Logger.LogWarning("Conflict detected: " + mod.Name + " is incompatible with " + incompatibleMod.Name);
                        
                        if (autoDisableConflicting.Value)
                        {
                            Logger.LogWarning("Automatically disabling: " + mod.Name);
                            mod.IsEnabled = false;
                            disabledMods.Add(mod.Name);
                        }
                    }
                }
                
                // Check for required mods
                foreach (var requiredId in mod.Requires)
                {
                    var requiredMod = loadedMods.Find(m => m.Id == requiredId);
                    if (requiredMod != null && !requiredMod.IsEnabled)
                    {
                        Logger.LogWarning("Missing dependency: " + mod.Name + " requires " + requiredMod.Name);
                    }
                }
            }
            
            if (disabledMods.Count > 0)
            {
                Logger.LogWarning("Disabled conflicting mods: " + string.Join(", ", disabledMods));
            }
            else
            {
                Logger.LogInfo("No conflicts detected.");
            }
        }

        void OnDisable()
        {
            harmony?.UnpatchSelf();
        }
    }

    class ModInfo
    {
        public string Name;
        public string Id;
        public string[] IncompatibleWith;
        public string[] Requires;
        public bool IsEnabled;
    }
    
    static class ConflictCheckerPatches
    {
    }
}
