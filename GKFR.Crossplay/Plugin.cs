using System;
using System.Reflection;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;

namespace GKFR.Crossplay
{
    /// <summary>
    /// Switches on the game's own (hidden) crossplay option, so the lobby list shows rooms created on other platforms.
    /// See mod_description.txt for how the game decides which rooms you see.
    /// </summary>
    [BepInPlugin(PluginGuid, PluginName, PluginVersion)]
    public class Plugin : BaseUnityPlugin
    {
        public const string PluginGuid = "gkfr.crossplay";
        public const string PluginName = "Fiausch GKFR Crossplay";
        public const string PluginVersion = "1.0.0";

        internal static ManualLogSource Log;
        internal static Plugin Instance;

        ConfigEntry<bool> enabledEntry;
        Harmony harmony;

        // GamePreferences.NetCrossPlatform is a ConsoleVariable<bool>. Its Value property has no setter, but the value
        // lives in the protected field m_value, which is what the game reads (GkNetMgr.OnRoomListUpdate).
        static readonly FieldInfo ValueField = AccessTools.Field(typeof(GamePreferences.ConsoleVariable<bool>), "m_value");
        bool? original;

        public string Id => PluginGuid;
        public string DisplayName => "Crossplay";
        public string Description => "Shows and joins multiplayer lobbies created on other platforms.";

        public bool Enabled
        {
            get => enabledEntry.Value;
            set
            {
                if (enabledEntry.Value == value)
                {
                    return;
                }

                enabledEntry.Value = value;
                Apply();
            }
        }

        void Awake()
        {
            Instance = this;
            Log = Logger;
            enabledEntry = Config.Bind("General", "Enabled", true, "Allow lobbies from other platforms in the multiplayer list.");
            Apply();
        }

        void OnDestroy()
        {
            Remove();
        }

        void Apply()
        {
            if (!Enabled)
            {
                Remove();
                return;
            }

            if (harmony == null)
            {
                harmony = new Harmony(PluginGuid);
                // The game filters its room list every time Photon sends an update; make sure the switch is on right before.
                MethodInfo list = AccessTools.Method(typeof(GkNetMgr), nameof(GkNetMgr.OnRoomListUpdate));
                if (list != null)
                {
                    harmony.Patch(list, prefix: new HarmonyMethod(typeof(Plugin), nameof(BeforeRoomList)));
                }
                else
                {
                    Log.LogError("GkNetMgr.OnRoomListUpdate not found (game update?): crossplay cannot be applied.");
                }
            }

            Set(true);
        }

        void Remove()
        {
            if (harmony != null)
            {
                harmony.UnpatchSelf();
                harmony = null;
            }

            if (original.HasValue)
            {
                Set(original.Value);
                original = null;
            }
        }

        void Set(bool value)
        {
            try
            {
                if (ValueField == null || GamePreferences.NetCrossPlatform == null)
                {
                    Log.LogError("Could not find the crossplay setting (game update?).");
                    return;
                }

                if (!original.HasValue)
                {
                    original = GamePreferences.NetCrossPlatform.Value;
                }

                if (GamePreferences.NetCrossPlatform.Value != value)
                {
                    ValueField.SetValue(GamePreferences.NetCrossPlatform, value);
                    Log.LogInfo("Net.CrossPlatform is now " + value + ".");
                }
            }
            catch (Exception ex)
            {
                Log.LogWarning("Could not change the crossplay setting: " + ex.Message);
            }
        }

        static void BeforeRoomList()
        {
            if (Instance != null && Instance.Enabled)
            {
                Instance.Set(true);
            }
        }
    }
}
