using System;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace GKFR.ModLoader
{
    internal static class Settings
    {
        public static ConfigEntry<string> LastFolder;
        public static ConfigEntry<bool> CopyOnLoad;
        public static ConfigEntry<KeyCode> WindowKey;
        public static ConfigEntry<bool> UseNativeDialog;
        public static ConfigEntry<bool> AllowDragDrop;
        public static ConfigEntry<int> LogBufferSize;
        public static ConfigEntry<bool> UseGameButtonSprite;
        public static ConfigEntry<string> TextColor;
        public static ConfigEntry<string> AccentColor;
        public static ConfigEntry<string> PanelColor;
        public static ConfigEntry<string> GoldColor;
    }

    [BepInPlugin(PluginGuid, PluginName, PluginVersion)]
    public class Plugin : BaseUnityPlugin
    {
        public const string PluginGuid = "gkfr.modloader";
        public const string PluginName = "Fiausch GKFR Mod Loader";
        public const string PluginVersion = "2.2.1";

        internal static ManualLogSource Log;
        internal static Plugin Instance;

        void Awake()
        {
            Instance = this;
            Log = Logger;

            Settings.WindowKey = Config.Bind("General", "WindowKey", KeyCode.F1,
                "Opens the small mod window (enable / disable / load / unload). The full screen is the MOD LOADER button on the main menu.");
            Settings.LastFolder = Config.Bind("Load dialog", "LastFolder", "",
                "Folder the in-game 'Load mod' dialog opens in. Updated automatically.");
            Settings.CopyOnLoad = Config.Bind("Load dialog", "CopyToPlugins", true,
                "Copy a DLL chosen in the load dialog into BepInEx/plugins so it also loads on the next launch.");
            Settings.UseNativeDialog = Config.Bind("Load dialog", "UseSystemDialog", true,
                "LOAD MOD... opens the operating system's file dialog. Set to false to open the in-game browser instead.");
            Settings.AllowDragDrop = Config.Bind("Load dialog", "AllowDragAndDrop", true,
                "Allow dropping .dll files onto the game window while the main menu is open.");
            Settings.LogBufferSize = Config.Bind("Logs", "BufferLines", 600,
                "How many recent BepInEx log lines the in-game Logs tab keeps.");
            Settings.UseGameButtonSprite = Config.Bind("Theme", "UseGameButtonArt", true,
                "Use the artwork of the game's own main menu buttons for buttons (only when it can be stretched safely). Set to false for flat colours.");
            Settings.TextColor = Config.Bind("Theme", "TextColor", "#FFF5D1", "Main text colour.");
            Settings.AccentColor = Config.Bind("Theme", "AccentColor", "#FF8C1F", "Highlight colour of buttons and the selected row.");
            Settings.PanelColor = Config.Bind("Theme", "PanelColor", "#2A1409", "Background colour of the screen.");
            Settings.GoldColor = Config.Bind("Theme", "TitleColor", "#FFD147", "Colour of titles and pressed buttons.");

            LogBuffer.Install(Settings.LogBufferSize.Value);
            new Harmony(PluginGuid).PatchAll();
            Logger.LogInfo(PluginName + " " + PluginVersion + " ready: open it from the MOD LOADER button on the main menu, or press " + Settings.WindowKey.Value + " for the quick window.");
        }

        readonly QuickWindow window = new QuickWindow();

        void OnGUI()
        {
            window.OnGUI();
        }

        void Update()
        {
            if (Input.GetKeyDown(Settings.WindowKey.Value))
            {
                window.Toggle();
            }

            string[] files = NativeWindow.TakeDropped();
            if (files != null && Settings.AllowDragDrop.Value)
            {
                ModLoaderScreen.OnFilesDropped(files);
            }
        }

        void OnDestroy()
        {
            LogBuffer.Uninstall();
        }

        public static string FormatRaceMs(int ms)
        {
            if (ms <= 0)
            {
                return "--:--.---";
            }

            var span = TimeSpan.FromMilliseconds(ms);
            return string.Format("{0:00}:{1:00}.{2:000}", (int)span.TotalMinutes, span.Seconds, span.Milliseconds);
        }

        public static string FormatSignedMs(int ms)
        {
            if (ms == 0)
            {
                return "+0.000";
            }

            string sign = ms > 0 ? "+" : "-";
            int abs = ms < 0 ? -ms : ms;
            var span = TimeSpan.FromMilliseconds(abs);
            if (span.TotalMinutes >= 1.0)
            {
                return sign + string.Format("{0:00}:{1:00}.{2:000}", (int)span.TotalMinutes, span.Seconds, span.Milliseconds);
            }

            return sign + string.Format("{0:00}.{1:000}", span.Seconds, span.Milliseconds);
        }
    }
}
