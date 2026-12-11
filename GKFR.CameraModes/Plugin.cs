using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace GKFR.CameraModes
{
    // Camera Modes - Multiple camera views for better viewing
    //
    // Usage:
    // - Press F8 to cycle through camera modes
    // - Modes: Chase, Cockpit, Free Look, Top Down
    //
    [BepInPlugin(PluginGuid, PluginName, PluginVersion)]
    public class Plugin : BaseUnityPlugin
    {
        public const string PluginGuid = "gkfr.cameramodes";
        public const string PluginName = "Fiausch GKFR Camera Modes";
        public const string PluginVersion = "1.0.0";

        internal static Plugin Instance;
        internal static new ManualLogSource Logger;

        ConfigEntry<bool> enabledEntry;
        ConfigEntry<KeyCode> toggleKey;

        bool cameraModesActive;
        int currentMode = 0;
        Camera mainCamera;
        Harmony harmony;

        string[] modeNames = { "Chase", "Cockpit", "Free Look", "Top Down" };

        public string Id => PluginGuid;
        public string DisplayName => "Camera Modes";
        public string Description => "Multiple camera views. F8 to cycle.";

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
            toggleKey = Config.Bind("Input", "ToggleKey", KeyCode.F8, "Key to cycle camera modes.");

            harmony = new Harmony(PluginGuid);
            harmony.PatchAll(typeof(CameraModesPatches));
            
            Logger.LogInfo("Fiausch GKFR Camera Modes loaded. Press " + toggleKey.Value + " to cycle modes.");
        }

        void Start()
        {
            mainCamera = Camera.main;
        }

        void Update()
        {
            if (!Enabled) return;
            
            if (Input.GetKeyDown(toggleKey.Value))
            {
                currentMode = (currentMode + 1) % modeNames.Length;
                Logger.LogInfo("Camera mode: " + modeNames[currentMode]);
                ApplyCameraMode();
            }
        }

        void ApplyCameraMode()
        {
            if (mainCamera == null) return;
            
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
            
            switch (currentMode)
            {
                case 0: // Chase
                    mainCamera.transform.position = playerDriver.Kart.transform.position + Vector3.back * 5f + Vector3.up * 2f;
                    mainCamera.transform.LookAt(playerDriver.Kart.transform.position);
                    break;
                case 1: // Cockpit
                    mainCamera.transform.position = playerDriver.Kart.transform.position + Vector3.up * 1.5f + Vector3.forward * 0.5f;
                    break;
                case 2: // Free Look
                    mainCamera.transform.position = playerDriver.Kart.transform.position + Vector3.up * 3f + Vector3.right * 3f;
                    break;
                case 3: // Top Down
                    mainCamera.transform.position = playerDriver.Kart.transform.position + Vector3.up * 10f;
                    mainCamera.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
                    break;
            }
        }

        void OnDisable()
        {
            harmony?.UnpatchSelf();
        }
    }
    
    static class CameraModesPatches
    {
    }
}
