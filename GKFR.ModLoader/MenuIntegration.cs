using System;
using System.Reflection;
using HarmonyLib;
using UnityEngine;
using UnityEngine.UI;

namespace GKFR.ModLoader
{
    /// <summary>Reads the private button array of the main menu.</summary>
    internal static class MainMenuAccess
    {
        static readonly FieldInfo ButtonsField = AccessTools.Field(typeof(MenuHDMain), "m_buttons");

        public static Button[] Buttons(MenuHDMain menu)
        {
            try
            {
                object array = ButtonsField != null ? ButtonsField.GetValue(menu) : null;
                if (array != null)
                {
                    PropertyInfo raw = array.GetType().GetProperty("RawArray");
                    var buttons = raw != null ? raw.GetValue(array, null) as Button[] : null;
                    if (buttons != null && buttons.Length > 0)
                    {
                        return buttons;
                    }
                }
            }
            catch (Exception ex)
            {
                Plugin.Log.LogWarning("Could not read the main menu buttons by reflection: " + ex.Message);
            }

            return menu.GetComponentsInChildren<Button>(true);
        }
    }

    /// <summary>Adds the MOD LOADER entry to the main menu and routes the Back action to the screen while it is open.</summary>
    [HarmonyPatch(typeof(MenuHDMain), nameof(MenuHDMain.Init))]
    static class MainMenuInitPatch
    {
        static void Postfix(MenuHDMain __instance)
        {
            try
            {
                ModLoaderScreen.Attach(__instance);
            }
            catch (Exception ex)
            {
                Plugin.Log.LogError("Could not add the MOD LOADER button: " + ex);
            }
        }
    }

    [HarmonyPatch(typeof(MenuHDMain), nameof(MenuHDMain.Enter))]
    static class MainMenuEnterPatch
    {
        static void Postfix(MenuHDMain __instance)
        {
            ModLoaderScreen.OnMainMenuEnter(__instance);
        }
    }

    [HarmonyPatch(typeof(MenuHDMain), nameof(MenuHDMain.Exit))]
    static class MainMenuExitPatch
    {
        static void Postfix(MenuHDMain __instance)
        {
            ModLoaderScreen.OnMainMenuExit(__instance);
        }
    }

    // MenuHDMain does not override OnCancelAction, so the base method is patched and filtered to the main menu.
    [HarmonyPatch(typeof(AbstractMenuHD), nameof(AbstractMenuHD.OnCancelAction))]
    static class MainMenuCancelPatch
    {
        static bool Prefix(AbstractMenuHD __instance)
        {
            if (__instance is MenuHDMain && ModLoaderScreen.IsOpen)
            {
                ModLoaderScreen.Instance.HandleCancel();
                return false;
            }

            return true;
        }
    }
}
