using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;
using System;
using System.Linq;

namespace GKFR.DebugItemSpawner
{
    [BepInPlugin(PluginGuid, PluginName, PluginVersion)]
    public class Plugin : BaseUnityPlugin
    {
        public const string PluginGuid = "gkfr.debugitemspawner";
        public const string PluginName = "Fiausch GKFR Debug Item Spawner";
        public const string PluginVersion = "1.0.0";

        internal static Plugin Instance;
        internal static new ManualLogSource Logger;

        ConfigEntry<bool> enabledEntry;
        ConfigEntry<KeyCode> item1Key;
        ConfigEntry<KeyCode> item2Key;
        ConfigEntry<KeyCode> item3Key;
        ConfigEntry<KeyCode> item4Key;
        ConfigEntry<KeyCode> item5Key;
        ConfigEntry<KeyCode> item6Key;
        ConfigEntry<KeyCode> item7Key;
        ConfigEntry<KeyCode> item8Key;
        ConfigEntry<KeyCode> item9Key;
        ConfigEntry<KeyCode> allItemsKey;
        ConfigEntry<KeyCode> resetItemsKey;
        
        Harmony harmony;
        
        public string Id => PluginGuid;
        public string DisplayName => "Debug Item Spawner";
        public string Description => "Press number keys 1-9 to spawn GKFR items. Bypasses all item checks.";

        private static readonly string[] ITEM_NAMES = {
            "None", "Pie", "AutoLockPie", "Spring", "Lasagna", "Diamond", "UFO", "Nap", "Parfume", "Magic"
        };
        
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
            item1Key = Config.Bind("Items", "Item1Key", KeyCode.Alpha1, "Key to give item 1 (Pie)");
            item2Key = Config.Bind("Items", "Item2Key", KeyCode.Alpha2, "Key to give item 2 (AutoLockPie)");
            item3Key = Config.Bind("Items", "Item3Key", KeyCode.Alpha3, "Key to give item 3 (Spring)");
            item4Key = Config.Bind("Items", "Item4Key", KeyCode.Alpha4, "Key to give item 4 (Lasagna)");
            item5Key = Config.Bind("Items", "Item5Key", KeyCode.Alpha5, "Key to give item 5 (Diamond)");
            item6Key = Config.Bind("Items", "Item6Key", KeyCode.Alpha6, "Key to give item 6 (UFO)");
            item7Key = Config.Bind("Items", "Item7Key", KeyCode.Alpha7, "Key to give item 7 (Nap)");
            item8Key = Config.Bind("Items", "Item8Key", KeyCode.Alpha8, "Key to give item 8 (Parfume)");
            item9Key = Config.Bind("Items", "Item9Key", KeyCode.Alpha9, "Key to give item 9 (Magic)");
            allItemsKey = Config.Bind("Items", "AllItemsKey", KeyCode.Keypad0, "Key to give all items");
            resetItemsKey = Config.Bind("Items", "ResetItemsKey", KeyCode.R, "Key to reset all items");

            harmony = new Harmony(PluginGuid);
            
            Logger.LogInfo("Fiausch GKFR Debug Item Spawner loaded.");
            Logger.LogInfo("Item 1-9: " + string.Join(", ", ITEM_NAMES.Skip(1).Take(9).ToArray()));
            Logger.LogInfo("Item 0: Give all items. R: Reset all items.");
        }

        void Update()
        {
            if (!Enabled) return;
            
            if (Input.GetKeyDown(item1Key.Value)) GiveItem(1);
            if (Input.GetKeyDown(item2Key.Value)) GiveItem(2);
            if (Input.GetKeyDown(item3Key.Value)) GiveItem(3);
            if (Input.GetKeyDown(item4Key.Value)) GiveItem(4);
            if (Input.GetKeyDown(item5Key.Value)) GiveItem(5);
            if (Input.GetKeyDown(item6Key.Value)) GiveItem(6);
            if (Input.GetKeyDown(item7Key.Value)) GiveItem(7);
            if (Input.GetKeyDown(item8Key.Value)) GiveItem(8);
            if (Input.GetKeyDown(item9Key.Value)) GiveItem(9);
            if (Input.GetKeyDown(allItemsKey.Value)) GiveAllItems();
            if (Input.GetKeyDown(resetItemsKey.Value)) ResetItems();
        }

        void GiveItem(int itemType)
        {
            try
            {
                var kartBonusMgr = GetKartBonusMgr();
                if (kartBonusMgr == null) { Logger.LogError("KartBonusMgr not found!"); return; }

                if (SetItemDirectly(kartBonusMgr, itemType))
                {
                    Logger.LogInfo($"Gave item {itemType} ({ITEM_NAMES[itemType]}) to player kart");
                }
                else
                {
                    Logger.LogWarning("Could not set item - no empty slot found");
                }
            }
            catch (System.Exception e) { Logger.LogError("Error giving item: " + e.Message); }
        }

        void GiveAllItems()
        {
            try
            {
                var kartBonusMgr = GetKartBonusMgr();
                if (kartBonusMgr == null) { Logger.LogError("KartBonusMgr not found!"); return; }
                for (int i = 1; i <= 9; i++) SetItemDirectly(kartBonusMgr, i);
                Logger.LogInfo("Gave all items to player kart");
            }
            catch (System.Exception e) { Logger.LogError("Error giving all items: " + e.Message); }
        }

        void ResetItems()
        {
            try
            {
                var kartBonusMgr = GetKartBonusMgr();
                if (kartBonusMgr == null) { Logger.LogError("KartBonusMgr not found!"); return; }

                var itemTabField = AccessTools.Field(typeof(KartBonusMgr), "m_ItemTab");
                if (itemTabField == null) { Logger.LogError("Could not find m_ItemTab field"); return; }

                var itemTab = itemTabField.GetValue(kartBonusMgr) as Array;
                if (itemTab == null) { Logger.LogError("itemTab is null or not an array"); return; }

                for (int i = 0; i < itemTab.Length; i++)
                {
                    var kartBonus = itemTab.GetValue(i);
                    if (kartBonus != null)
                    {
                        var itemField = AccessTools.Field(kartBonus.GetType(), "m_eItem");
                        if (itemField != null) itemField.SetValue(kartBonus, 0);
                        var quantityField = AccessTools.Field(kartBonus.GetType(), "m_iQuantity");
                        if (quantityField != null) quantityField.SetValue(kartBonus, 0);
                    }
                }
                Logger.LogInfo("Reset all item slots");
            }
            catch (System.Exception e) { Logger.LogError("Error resetting items: " + e.Message); }
        }

        KartBonusMgr GetKartBonusMgr()
        {
            var gm = Singleton<GameManager>.Instance;
            if (gm == null || gm.GameMode == null) return null;
            
            foreach (var pair in gm.GameMode.Drivers)
            {
                Driver d = pair.Value;
                if (d != null && d.Kart != null && d.IsHuman && d.IsLocal)
                {
                    return d.Kart.GetComponent<KartBonusMgr>();
                }
            }
            return null;
        }

        bool SetItemDirectly(KartBonusMgr kartBonusMgr, int itemType)
        {
            try
            {
                var itemTabField = AccessTools.Field(typeof(KartBonusMgr), "m_ItemTab");
                if (itemTabField == null) { Logger.LogError("Could not find m_ItemTab field"); return false; }

                var itemTab = itemTabField.GetValue(kartBonusMgr) as Array;
                if (itemTab == null) { Logger.LogError("itemTab is null or not an array"); return false; }

                for (int i = 0; i < itemTab.Length; i++)
                {
                    var kartBonus = itemTab.GetValue(i);
                    if (kartBonus != null)
                    {
                        var itemField = AccessTools.Field(kartBonus.GetType(), "m_eItem");
                        if (itemField == null) continue;
                        var currentItem = itemField.GetValue(kartBonus);
                        if (currentItem == null) continue;
                        int currentItemType = Convert.ToInt32(currentItem);
                        if (currentItemType == 0)
                        {
                            itemField.SetValue(kartBonus, (int)(BonusCategory)itemType);
                            var quantityField = AccessTools.Field(kartBonus.GetType(), "m_iQuantity");
                            if (quantityField != null) quantityField.SetValue(kartBonus, 1);
                            Logger.LogInfo($"Set item {itemType} ({ITEM_NAMES[itemType]}) in slot {i}");
                            return true;
                        }
                    }
                }
                return false;
            }
            catch (System.Exception e) { Logger.LogError("Error setting item directly: " + e.Message); return false; }
        }

        void OnDisable() { harmony?.UnpatchSelf(); }
    }
}
