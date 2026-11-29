using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

using System.Linq;
namespace GKFR.DebugItemSpawner
{
    // Press a number key to give yourself any item via KartBonusMgr.DoSetItem
    //
    //   1-9  give item (GKFR items: Pie, AutoLockPie, Spring, Lasagna, Diamond, UFO, Nap, Parfume, Magic)
    //
    // Item types in GKFR (GKFR doesn't have "bananas" or "shells" - those are KartRider items):
    // 1 = Pie, 2 = AutoLockPie, 3 = Spring, 4 = Lasagna, 5 = Diamond
    // 6 = UFO, 7 = Nap, 8 = Parfume, 9 = Magic
    //
    [BepInPlugin(PluginGuid, PluginName, PluginVersion)]
    public class Plugin : BaseUnityPlugin
    {
        public const string PluginGuid = "gkfr.debugitemspawner";
        public const string PluginName = "Tera GKFR Debug Item Spawner";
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
        
        Harmony harmony;
        
        public string Id => PluginGuid;
        public string DisplayName => "Debug Item Spawner";
        public string Description => "Press number keys 1-9 to spawn GKFR items (Pie, AutoLockPie, Spring, etc.)";

        // GKFR item mapping - GKFR doesn't have "bananas" or "shells", these are KartRider items
        // GKFR items: Pie, AutoLockPie, Spring, Lasagna, Diamond, UFO, Nap, Parfume, Magic
        private static readonly string[] ITEM_NAMES = {
            "Unknown", "Pie", "AutoLockPie", "Spring", "Lasagna", "Diamond", "UFO", "Nap", "Parfume", "Magic"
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

            harmony = new Harmony(PluginGuid);
            harmony.PatchAll(typeof(ItemSpawnerPatches));
            
            Logger.LogInfo("Tera GKFR Debug Item Spawner loaded.");
            Logger.LogInfo("Item 1-9: " + string.Join(", ", ITEM_NAMES.Skip(1).Take(9).ToArray()));
            Logger.LogInfo("Note: GKFR items are Pie, AutoLockPie, Spring, Lasagna, Diamond, UFO, Nap, Parfume, Magic (NOT bananas/shells)");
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
        }

        void GiveItem(int itemType)
        {
            var gameMode = Singleton<GameManager>.Instance.GameMode;
            if (gameMode == null) return;

            // Get the first human driver (usually player)
            Driver targetDriver = null;
            foreach (var driver in gameMode.Drivers.Values)
            {
                if (driver != null && driver.IsHuman)
                {
                    targetDriver = driver;
                    break;
                }
            }
            
            if (targetDriver == null || targetDriver.Kart == null)
            {
                Logger.LogError("No human driver or kart found!");
                return;
            }

            try
            {
                var kartBonusMgr = targetDriver.Kart.GetComponent<KartBonusMgr>();
                if (kartBonusMgr != null)
                {
                    Logger.LogInfo($"Gave item {itemType} ({ITEM_NAMES[itemType]}) to player kart");
                    ItemSpawnerPatches.GiveItemInternal(kartBonusMgr, itemType);
                }
                else
                {
                    Logger.LogError("KartBonusMgr not found on kart!");
                }
            }
            catch (System.Exception e)
            {
                Logger.LogError("Error giving item: " + e.Message);
                Logger.LogError("Stack trace: " + e.StackTrace);
            }
        }

        void OnDisable()
        {
            harmony?.UnpatchSelf();
        }
    }
    
    static class ItemSpawnerPatches
    {
        private static Plugin plugin => Plugin.Instance;
        
        [HarmonyPrefix]
        [HarmonyPatch(typeof(KartBonusMgr), "DoSetItem")]
        static bool GiveItemPrefix(KartBonusMgr __instance, int driverId, byte byteItem, bool needToWaitAnim, int iQuantity, int byPassSlot)
        {
            if (plugin == null || !plugin.Enabled)
                return true;
            
            // Patch the method and give the item directly
            try
            {
                // Get the m_ItemTab field
                var itemTabField = AccessTools.Field(typeof(KartBonusMgr), "m_ItemTab");
                if (itemTabField == null)
                {
                    Plugin.Logger?.LogWarning("Could not find m_ItemTab field");
                    return true;
                }

                var itemTab = itemTabField.GetValue(__instance);
                if (itemTab == null)
                {
                    Plugin.Logger?.LogWarning("itemTab is null");
                    return true;
                }

                // Handle as array
                var itemArray = itemTab as System.Array;
                if (itemArray == null)
                {
                    Plugin.Logger?.LogWarning("itemTab is not an array");
                    return true;
                }

                // Find an empty or modifiable slot and set the item
                for (int i = 0; i < itemArray.Length; i++)
                {
                    var kartBonus = itemArray.GetValue(i);
                    if (kartBonus != null)
                    {
                        // Get the current quantity field
                        var quantityField = AccessTools.Field(kartBonus.GetType(), "m_iQuantity");
                        if (quantityField != null)
                        {
                            int currentQuantity = (int)quantityField.GetValue(kartBonus);
                            if (currentQuantity <= 0)
                            {
                                // Set the item type
                                var byteItemField = AccessTools.Field(kartBonus.GetType(), "m_byteItem");
                                if (byteItemField != null)
                                {
                                    byteItemField.SetValue(kartBonus, byteItem);
                                }
                                
                                // Set quantity to 1
                                quantityField.SetValue(kartBonus, 1);
                                
                                Plugin.Logger?.LogInfo($"Set item {byteItem} in slot {i}");
                                return false; // Skip original method
                            }
                        }
                    }
                }
                
                // If no empty slot found, try the first slot
                if (itemArray.Length > 0)
                {
                    var kartBonus = itemArray.GetValue(0);
                    if (kartBonus != null)
                    {
                        var quantityField = AccessTools.Field(kartBonus.GetType(), "m_iQuantity");
                        if (quantityField != null)
                        {
                            quantityField.SetValue(kartBonus, 1);
                        }
                        
                        var byteItemField = AccessTools.Field(kartBonus.GetType(), "m_byteItem");
                        if (byteItemField != null)
                        {
                            byteItemField.SetValue(kartBonus, byteItem);
                        }
                        
                        Plugin.Logger?.LogInfo($"Overwrote item slot 0 with item {byteItem}");
                        return false; // Skip original method
                    }
                }
            }
            catch (System.Exception e)
            {
                Plugin.Logger?.LogError("Error in GiveItemPrefix: " + e.Message);
                Plugin.Logger?.LogError("Stack trace: " + e.StackTrace);
            }
            
            return true; // Fall back to original method
        }
        
        public static void GiveItemInternal(KartBonusMgr kartBonusMgr, int itemType)
        {
            if (kartBonusMgr == null) return;
            
            try
            {
                // Call DoSetItem directly with the item type
                var doSetItemMethod = AccessTools.Method(typeof(KartBonusMgr), "DoSetItem");
                if (doSetItemMethod != null)
                {
                    // Get the current player ID
                    var driverId = 0; // Usually player is driver 0
                    doSetItemMethod.Invoke(kartBonusMgr, new object[] { driverId, (byte)itemType, false, 1, 0 });
                    Plugin.Logger?.LogInfo($"Successfully called DoSetItem with item {itemType}");
                }
                else
                {
                    Plugin.Logger?.LogError("DoSetItem method not found!");
                }
            }
            catch (System.Exception e)
            {
                Plugin.Logger?.LogError("Error in GiveItemInternal: " + e.Message);
                Plugin.Logger?.LogError("Stack trace: " + e.StackTrace);
            }
        }
    }
}
