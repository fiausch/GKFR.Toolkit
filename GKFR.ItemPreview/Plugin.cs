using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace GKFR.ItemPreview
{
    // Item Preview - Shows what item you'll get before taking the box
    //
    // Usage:
    // - Press F11 to toggle item preview on/off
    //
    [BepInPlugin(PluginGuid, PluginName, PluginVersion)]
    public class Plugin : BaseUnityPlugin
    {
        public const string PluginGuid = "gkfr.itempreview";
        public const string PluginName = "Fiausch GKFR Item Preview";
        public const string PluginVersion = "1.0.0";

        internal static Plugin Instance;
        internal static new ManualLogSource Logger;

        ConfigEntry<bool> enabledEntry;
        ConfigEntry<KeyCode> toggleKey;

        bool itemPreviewActive;
        Harmony harmony;

        // GKFR item names
        string[] itemNames = { "Unknown", "Pie", "AutoLockPie", "Spring", "Lasagna", "Diamond", "UFO", "Nap", "Parfume", "Magic" };

        public string Id => PluginGuid;
        public string DisplayName => "Item Preview";
        public string Description => "Shows upcoming items before boxes. F11 toggle.";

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
            toggleKey = Config.Bind("Input", "ToggleKey", KeyCode.F11, "Key to toggle item preview.");

            harmony = new Harmony(PluginGuid);
            harmony.PatchAll(typeof(ItemPreviewPatches));
            
            Logger.LogInfo("Fiausch GKFR Item Preview loaded. Press " + toggleKey.Value + " to toggle.");
        }

        void Update()
        {
            if (!Enabled) return;
            
            if (Input.GetKeyDown(toggleKey.Value))
            {
                itemPreviewActive = !itemPreviewActive;
                Logger.LogInfo("Item preview " + (itemPreviewActive ? "enabled" : "disabled"));
            }
        }

        void OnGUI()
        {
            if (!Enabled || !itemPreviewActive) return;
            
            var gameMode = Singleton<GameManager>.Instance?.GameMode;
            if (gameMode == null) return;
            
            // Get player kart
            Driver playerDriver = null;
            foreach (var driver in gameMode.Drivers.Values)
            {
                if (driver != null && driver.IsHuman)
                {
                    playerDriver = driver;
                    break;
                }
            }
            
            if (playerDriver == null || playerDriver.Kart == null) return;
            
            var kartBonusMgr = playerDriver.Kart.GetComponent<KartBonusMgr>();
            if (kartBonusMgr == null) return;
            
            // Get the next item from the queue
            var nextItem = GetNextItem(kartBonusMgr);
            
            if (nextItem > 0)
            {
                GUIStyle style = new GUIStyle();
                style.fontSize = 24;
                style.normal.textColor = Color.white;
                style.alignment = TextAnchor.MiddleCenter;
                
                float x = Screen.width / 2f - 100f;
                float y = Screen.height - 100f;
                
                GUI.contentColor = Color.white;
                GUI.Label(new Rect(x, y, 200f, 30f), "Next: " + itemNames[nextItem], style);
            }
        }

        int GetNextItem(KartBonusMgr kartBonusMgr)
        {
            // Get the m_ItemTab field
            var itemTabField = AccessTools.Field(kartBonusMgr.GetType(), "m_ItemTab");
            if (itemTabField == null) return 0;
            
            var itemTab = itemTabField.GetValue(kartBonusMgr);
            if (itemTab == null) return 0;
            
            // Get the first non-empty item
            var itemArray = itemTab as System.Array;
            if (itemArray == null) return 0;
            
            for (int i = 0; i < itemArray.Length; i++)
            {
                var kartBonus = itemArray.GetValue(i);
                if (kartBonus != null)
                {
                    var byteItemField = AccessTools.Field(kartBonus.GetType(), "m_byteItem");
                    if (byteItemField != null)
                    {
                        byte itemValue = (byte)byteItemField.GetValue(kartBonus);
                        if (itemValue > 0)
                        {
                            return itemValue;
                        }
                    }
                }
            }
            
            return 0;
        }

        void OnDisable()
        {
            harmony?.UnpatchSelf();
        }
    }
    
    static class ItemPreviewPatches
    {
    }
}
