using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace GKFR.KartScale
{
    // Grow/shrink your kart + hitbox
    //
    //   NUMPAD +  / NUMPAD -   increase/decrease kart scale
    //
    [BepInPlugin(PluginGuid, PluginName, PluginVersion)]
    public class Plugin : BaseUnityPlugin
    {
        public const string PluginGuid = "gkfr.kartscale";
        public const string PluginName = "Tera GKFR Kart Scale";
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
            harmony.PatchAll(typeof(ScalePatches));
            
            Logger.LogInfo("Tera GKFR Kart Scale loaded. Use keypad +/- to adjust scale.");
        }

        void Update()
        {
            if (!Enabled) return;
            
            if (Input.GetKeyDown(scaleUpKey.Value))
            {
                currentScale = Mathf.Min(currentScale + scaleStep.Value, maxScale.Value);
                ScalePatches.SetCurrentScale(currentScale);
                Logger.LogInfo("Kart scale: " + currentScale.ToString("F2"));
            }
            
            if (Input.GetKeyDown(scaleDownKey.Value))
            {
                currentScale = Mathf.Max(currentScale - scaleStep.Value, minScale.Value);
                ScalePatches.SetCurrentScale(currentScale);
                Logger.LogInfo("Kart scale: " + currentScale.ToString("F2"));
            }
        }

        void OnDisable()
        {
            ScalePatches.ResetScale();
        }
        
        void OnDestroy()
        {
            harmony?.UnpatchSelf();
        }
    }
    
    static class ScalePatches
    {
        private static float currentScale = 1.0f;
        private static bool isScaling = false;
        
        public static void SetCurrentScale(float scale)
        {
            currentScale = scale;
            isScaling = true;
        }
        
        public static void ResetScale()
        {
            currentScale = 1.0f;
            isScaling = false;
        }
        
        [HarmonyPostfix]
        [HarmonyPatch(typeof(Kart), "Awake")]
        static void ScaleKartTransform(Kart __instance)
        {
            if (!Plugin.Instance.Enabled || !isScaling)
                return;
                
            try
            {
                if (__instance.transform != null)
                {
                    __instance.transform.localScale = new Vector3(currentScale, currentScale, currentScale);
                    Plugin.Logger.LogInfo($"Scaled kart transform to {currentScale}");
                }
            }
            catch (System.Exception e)
            {
                Plugin.Logger.LogError($"Error scaling kart transform: {e.Message}");
            }
        }
        
        [HarmonyPostfix]
        [HarmonyPatch(typeof(Kart), "Start")]
        static void ScaleKartCollider(Kart __instance)
        {
            if (!Plugin.Instance.Enabled || !isScaling)
                return;
                
            try
            {
                var colliders = __instance.GetComponents<Collider>();
                foreach (var collider in colliders)
                {
                    if (collider == null) continue;
                    
                    if (collider is CapsuleCollider capsule)
                    {
                        capsule.radius = capsule.radius * currentScale;
                        capsule.height = capsule.height * currentScale;
                    }
                    else if (collider is SphereCollider sphere)
                    {
                        sphere.radius = sphere.radius * currentScale;
                    }
                    else if (collider is BoxCollider box)
                    {
                        box.size = box.size * currentScale;
                    }
                }
                
                Plugin.Logger.LogInfo($"Scaled kart colliders to {currentScale}");
            }
            catch (System.Exception e)
            {
                Plugin.Logger.LogError($"Error scaling kart colliders: {e.Message}");
            }
        }
    }
}