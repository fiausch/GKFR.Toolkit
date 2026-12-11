using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace GKFR.KartScale
{
    [BepInPlugin(PluginGuid, PluginName, PluginVersion)]
    public class Plugin : BaseUnityPlugin
    {
        public const string PluginGuid = "gkfr.kartscale";
        public const string PluginName = "Fiausch GKFR Kart Scale";
        public const string PluginVersion = "1.0.0";

        internal static Plugin Instance;
        internal static new ManualLogSource Logger;

        ConfigEntry<bool> enabledEntry;
        ConfigEntry<KeyCode> scaleUpKey;
        ConfigEntry<KeyCode> scaleDownKey;
        ConfigEntry<float> scaleStep;
        ConfigEntry<float> minScale;
        ConfigEntry<float> maxScale;
        
        float currentScale = 1.0f;
        Harmony harmony;
        
        public string Id => PluginGuid;
        public string DisplayName => "Kart Scale";
        public string Description => "Grow/shrink your kart + hitbox.";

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
            scaleUpKey = Config.Bind("Controls", "ScaleUpKey", KeyCode.KeypadPlus, "Key to increase scale");
            scaleDownKey = Config.Bind("Controls", "ScaleDownKey", KeyCode.KeypadMinus, "Key to decrease scale");
            scaleStep = Config.Bind("Scale", "ScaleStep", 0.1f, "Amount to change scale per press");
            minScale = Config.Bind("Scale", "MinScale", 0.5f, "Minimum scale");
            maxScale = Config.Bind("Scale", "MaxScale", 2.0f, "Maximum scale");

            harmony = new Harmony(PluginGuid);
            
            Logger.LogInfo("Fiausch GKFR Kart Scale loaded. Use keypad +/- to adjust scale.");
        }

        void Update()
        {
            if (!Enabled) return;
            
            if (Input.GetKeyDown(scaleUpKey.Value))
            {
                currentScale = Mathf.Min(currentScale + scaleStep.Value, maxScale.Value);
                ScaleCurrentKart(currentScale);
                Logger.LogInfo("Kart scale: " + currentScale.ToString("F2"));
            }
            
            if (Input.GetKeyDown(scaleDownKey.Value))
            {
                currentScale = Mathf.Max(currentScale - scaleStep.Value, minScale.Value);
                ScaleCurrentKart(currentScale);
                Logger.LogInfo("Kart scale: " + currentScale.ToString("F2"));
            }
        }

        void ScaleCurrentKart(float scale)
        {
            try
            {
                var gm = Singleton<GameManager>.Instance;
                if (gm == null || gm.GameMode == null)
                {
                    Logger.LogWarning("GameMode not found");
                    return;
                }

                Kart kart = null;
                foreach (var pair in gm.GameMode.Drivers)
                {
                    Driver d = pair.Value;
                    if (d != null && d.Kart != null && d.IsHuman && d.IsLocal)
                    {
                        kart = d.Kart;
                        break;
                    }
                }
                
                if (kart == null)
                {
                    Logger.LogWarning("No local human kart found");
                    return;
                }

                // Scale the transform
                if (kart.transform != null)
                {
                    kart.transform.localScale = new Vector3(scale, scale, scale);
                }
                
                // Scale the collider (hitbox)
                var capsuleCollider = kart.GetComponent<CapsuleCollider>();
                if (capsuleCollider != null)
                {
                    capsuleCollider.radius = capsuleCollider.radius * scale;
                    capsuleCollider.height = capsuleCollider.height * scale;
                }
                
                var sphereCollider = kart.GetComponent<SphereCollider>();
                if (sphereCollider != null)
                {
                    sphereCollider.radius = sphereCollider.radius * scale;
                }
                
                var boxCollider = kart.GetComponent<BoxCollider>();
                if (boxCollider != null)
                {
                    boxCollider.size = boxCollider.size * scale;
                }
            }
            catch (System.Exception e)
            {
                Logger.LogError("Error scaling kart: " + e.Message);
            }
        }

        void OnDisable()
        {
            ScaleCurrentKart(1.0f);
        }
        
        void OnDestroy()
        {
            harmony?.UnpatchSelf();
        }
    }
}
