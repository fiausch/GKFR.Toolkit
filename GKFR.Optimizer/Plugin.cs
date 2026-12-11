using System;
using System.Collections.Generic;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace GKFR.Optimizer
{
    /// <summary>
    /// Performance mod: lowers shadows, lights, particles, effects and engine overhead so the game runs faster,
    /// especially under Proton / on weak GPUs. Presets Off / Balanced / Aggressive / Potato / Custom.
    /// Rules only ever lower quality, and everything it changes is restored when you pick Off or unload the mod.
    /// See mod_description.txt for the details of every rule.
    /// </summary>
    [BepInPlugin(PluginGuid, PluginName, PluginVersion)]
    public class Plugin : BaseUnityPlugin
    {
        public const string PluginGuid = "gkfr.optimizer";
        public const string PluginName = "Fiausch GKFR Optimizer";
        public const string PluginVersion = "1.0.0";

        internal static ManualLogSource Log;

        // ModLoader duck-typing (it lists mods that expose these)
        public string Id => PluginGuid;
        public string DisplayName => "Optimizer";
        public string Description => "Aggressive performance tweaks: shadows, lights, particles, effects, frame cap.";
        public bool Enabled
        {
            get { return enabledEntry.Value; }
            set
            {
                if (enabledEntry.Value == value) return;
                enabledEntry.Value = value;
                if (value) Reapply(true); else Revert();
            }
        }

        ConfigEntry<bool> enabledEntry;
        ConfigEntry<Preset> presetEntry;
        ConfigEntry<KeyCode> windowKey;
        ConfigEntry<bool> showFps;
        ConfigEntry<int> manualW, manualH, manualFull;   // Display.* : your own resolution (0 = not used)
        string fieldW = "", fieldH = "";
        bool fieldsInit;
        ConfigEntry<float> scanSeconds;
        ConfigEntry<string> effectNames;
        ConfigEntry<string> effectNamesKeep;
        Profile custom = new Profile();
        Action<Profile> customBinder;

        Preset appliedPreset = Preset.Off;
        Profile active;
        Snapshot snap;
        float nextApply, nextScan;
        int lastQualityLevel;
        bool pendingGc;
        string summary = "";

        // per-object originals so everything can be put back
        readonly Dictionary<Camera, CamState> cams = new Dictionary<Camera, CamState>();
        readonly Dictionary<ParticleSystem, int> particles = new Dictionary<ParticleSystem, int>();
        readonly Dictionary<MirrorReflection, int> mirrors = new Dictionary<MirrorReflection, int>();

        // frame statistics (ring buffer of the last 240 frame times)
        readonly float[] frames = new float[240];
        int frameIx, frameCount;
        float shownAvg, shown1Low, nextStats;

        bool windowOpen;
        Rect windowRect = new Rect(40, 40, 420, 10);

        sealed class CamState
        {
            public bool Hdr, Msaa;
            public float Far;
            public List<Behaviour> Disabled = new List<Behaviour>();
            public bool Touched;
        }

        sealed class Snapshot
        {
            public ShadowQuality Shadows;
            public float ShadowDistance;
            public int Cascades;
            public ShadowResolution ShadowRes;
            public int PixelLights;
            public AnisotropicFiltering Aniso;
            public int TextureLimit;
            public int Msaa;
            public bool SoftParticles, Probes;
            public float LodBias;
            public int MaxLod, RaycastBudget;
            public BlendWeights Skin;
            public int VSync, TargetFps;
            public StackTraceLogType StLog, StWarn;
            public bool LogEnabled;
            public int ResW, ResH;
            public bool Fullscreen;
        }

        void Awake()
        {
            Log = Logger;
            enabledEntry = Config.Bind("General", "Enabled", true, "Master switch.");
            presetEntry = Config.Bind("General", "Preset", Preset.Aggressive,
                "Off, Balanced (safe), Aggressive (big gain, plainer look), Potato (lowest possible), Custom (use the [Custom] section).");
            windowKey = Config.Bind("Input", "WindowKey", KeyCode.End, "Opens the Optimizer window (FPS, preset buttons).");
            showFps = Config.Bind("Overlay", "ShowFps", false, "Always show a small FPS counter in the corner.");
            scanSeconds = Config.Bind("Advanced", "ScanSeconds", 3f, new ConfigDescription("How often cameras, particles and mirrors are checked for new objects.", new AcceptableValueRange<float>(1f, 30f)));
            effectNames = Config.Bind("Advanced", "ImageEffectNames",
                "Bloom,SunShafts,SSAO,ScreenSpaceAmbient,AmbientOcclusion,MotionBlur,DepthOfField,Vignette,ColorGrading,ColorCorrection,Antialiasing,PostProcess,GlobalFog,Fisheye,Tonemapping,NoiseAndGrain,EdgeDetection,Blur",
                "Camera components whose type name contains one of these words are switched off by presets that disable image effects.");
            effectNamesKeep = Config.Bind("Advanced", "ImageEffectKeep", "",
                "Words that protect a component from being switched off even if it matches the list above (comma separated).");
            manualW = Config.Bind("Display", "Width", 0, "Your own render width in pixels. 0 = leave the game's resolution alone. Set it from the Optimizer window.");
            manualH = Config.Bind("Display", "Height", 0, "Your own render height in pixels. 0 = leave the game's resolution alone.");
            manualFull = Config.Bind("Display", "Fullscreen", -1, "-1 keep the game's mode, 0 windowed, 1 fullscreen (used together with Width / Height).");
            BindCustom();

            SceneManager.sceneLoaded += OnSceneLoaded;
            lastQualityLevel = QualitySettings.GetQualityLevel();
            snap = Capture();
            Reapply(true);
            Logger.LogInfo(PluginName + " " + PluginVersion + " loaded, preset " + presetEntry.Value + ". " + windowKey.Value + " opens the window.");
        }

        void OnDestroy()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            Revert();
        }

        // ---------------------------------------------------------------- config for Custom

        void BindCustom()
        {
            Profile d = Profile.For(Preset.Aggressive);
            custom.TargetFps = Config.Bind("Custom", "TargetFps", d.TargetFps, "-1 keep the game's, 0 uncapped, N cap at N fps.").Value;
            custom.VSyncOff = Config.Bind("Custom", "VSyncOff", d.VSyncOff, "Turn vertical sync off (can tear, but removes sync latency / stalls).").Value;
            custom.ShadowMode = Config.Bind("Custom", "ShadowMode", d.ShadowMode, "0 no shadows, 1 hard shadows only, 2 keep.").Value;
            custom.ShadowDistanceCap = Config.Bind("Custom", "ShadowDistanceCap", d.ShadowDistanceCap, "Metres, 0 = no cap.").Value;
            custom.ShadowCascadesMax = Config.Bind("Custom", "ShadowCascadesMax", d.ShadowCascadesMax, "1, 2 or 4. -1 keep.").Value;
            custom.ShadowResolutionMax = Config.Bind("Custom", "ShadowResolutionMax", d.ShadowResolutionMax, "0 Low, 1 Medium, 2 High, 3 VeryHigh, -1 keep.").Value;
            custom.PixelLightsMax = Config.Bind("Custom", "PixelLightsMax", d.PixelLightsMax, "Per-pixel lights per object. -1 keep.").Value;
            custom.AnisotropicOff = Config.Bind("Custom", "AnisotropicOff", d.AnisotropicOff, "Disable anisotropic texture filtering.").Value;
            custom.TextureLimit = Config.Bind("Custom", "TextureLimit", d.TextureLimit, "0 full, 1 half, 2 quarter resolution textures (-1 keep). Reloads textures when applied.").Value;
            custom.MsaaOff = Config.Bind("Custom", "MsaaOff", d.MsaaOff, "Turn anti-aliasing off.").Value;
            custom.SoftParticlesOff = Config.Bind("Custom", "SoftParticlesOff", d.SoftParticlesOff, "Disable soft particles.").Value;
            custom.ReflectionProbesOff = Config.Bind("Custom", "ReflectionProbesOff", d.ReflectionProbesOff, "Disable realtime reflection probes.").Value;
            custom.LodBiasMax = Config.Bind("Custom", "LodBiasMax", d.LodBiasMax, "Cap for the model detail bias, 0 = no cap. Lower = simpler models sooner.").Value;
            custom.MaximumLodLevel = Config.Bind("Custom", "MaximumLodLevel", d.MaximumLodLevel, "1 = never use the most detailed model. -1 keep.").Value;
            custom.ParticleRaycastBudgetMax = Config.Bind("Custom", "ParticleRaycastBudgetMax", d.ParticleRaycastBudgetMax, "Max particle collision raycasts per frame. -1 keep.").Value;
            custom.SkinWeightsMax = Config.Bind("Custom", "SkinWeightsMax", d.SkinWeightsMax, "Bones per vertex on animated models (1, 2, 4). -1 keep.").Value;
            custom.CameraHdrOff = Config.Bind("Custom", "CameraHdrOff", d.CameraHdrOff, "Turn HDR rendering off on every camera.").Value;
            custom.CameraMsaaOff = Config.Bind("Custom", "CameraMsaaOff", d.CameraMsaaOff, "Turn MSAA off on every camera.").Value;
            custom.KillImageEffects = Config.Bind("Custom", "KillImageEffects", d.KillImageEffects, "Disable bloom, blur, SSAO and similar camera effects.").Value;
            custom.FarClipCap = Config.Bind("Custom", "FarClipCap", d.FarClipCap, "Draw distance cap in metres, 0 = no cap. Pop-in warning: tracks have long views.").Value;
            custom.ParticleMaxCap = Config.Bind("Custom", "ParticleMaxCap", d.ParticleMaxCap, "Max particles per particle system, 0 = no cap.").Value;
            custom.MirrorTextureMax = Config.Bind("Custom", "MirrorTextureMax", d.MirrorTextureMax, "Max size of mirror / water reflection textures, 0 = no cap.").Value;
            custom.QuietLogs = Config.Bind("Custom", "QuietLogs", d.QuietLogs, "Stop Unity logging every message (saves CPU; hides game messages from the BepInEx log).").Value;
            custom.CollectOnSceneLoad = Config.Bind("Custom", "CollectOnSceneLoad", d.CollectOnSceneLoad, "Run the garbage collector while scenes load.").Value;
            custom.UnloadUnusedOnSceneLoad = Config.Bind("Custom", "UnloadUnusedOnSceneLoad", d.UnloadUnusedOnSceneLoad, "Also free unused assets while scenes load.").Value;
            custom.ResolutionPercent = Config.Bind("Custom", "ResolutionPercent", 100, new ConfigDescription("Render resolution in percent of the current one (windowed mode friendly).", new AcceptableValueRange<int>(40, 100))).Value;
        }

        Profile Resolve()
        {
            if (!enabledEntry.Value) return Profile.For(Preset.Off);
            return presetEntry.Value == Preset.Custom ? custom : Profile.For(presetEntry.Value);
        }

        // ---------------------------------------------------------------- snapshot / revert

        static Snapshot Capture()
        {
            var s = new Snapshot();
            s.Shadows = QualitySettings.shadows;
            s.ShadowDistance = QualitySettings.shadowDistance;
            s.Cascades = QualitySettings.shadowCascades;
            s.ShadowRes = QualitySettings.shadowResolution;
            s.PixelLights = QualitySettings.pixelLightCount;
            s.Aniso = QualitySettings.anisotropicFiltering;
            s.TextureLimit = QualitySettings.masterTextureLimit;
            s.Msaa = QualitySettings.antiAliasing;
            s.SoftParticles = QualitySettings.softParticles;
            s.Probes = QualitySettings.realtimeReflectionProbes;
            s.LodBias = QualitySettings.lodBias;
            s.MaxLod = QualitySettings.maximumLODLevel;
            s.RaycastBudget = QualitySettings.particleRaycastBudget;
            s.Skin = QualitySettings.blendWeights;
            s.VSync = QualitySettings.vSyncCount;
            s.TargetFps = Application.targetFrameRate;
            s.StLog = Application.GetStackTraceLogType(LogType.Log);
            s.StWarn = Application.GetStackTraceLogType(LogType.Warning);
            s.LogEnabled = Debug.unityLogger.logEnabled;
            s.ResW = Screen.width;
            s.ResH = Screen.height;
            s.Fullscreen = Screen.fullScreen;
            return s;
        }

        void Revert()
        {
            if (snap == null) return;
            QualitySettings.shadows = snap.Shadows;
            QualitySettings.shadowDistance = snap.ShadowDistance;
            QualitySettings.shadowCascades = snap.Cascades;
            QualitySettings.shadowResolution = snap.ShadowRes;
            QualitySettings.pixelLightCount = snap.PixelLights;
            QualitySettings.anisotropicFiltering = snap.Aniso;
            QualitySettings.masterTextureLimit = snap.TextureLimit;
            QualitySettings.antiAliasing = snap.Msaa;
            QualitySettings.softParticles = snap.SoftParticles;
            QualitySettings.realtimeReflectionProbes = snap.Probes;
            QualitySettings.lodBias = snap.LodBias;
            QualitySettings.maximumLODLevel = snap.MaxLod;
            QualitySettings.particleRaycastBudget = snap.RaycastBudget;
            QualitySettings.blendWeights = snap.Skin;
            QualitySettings.vSyncCount = snap.VSync;
            Application.targetFrameRate = snap.TargetFps;
            Application.SetStackTraceLogType(LogType.Log, snap.StLog);
            Application.SetStackTraceLogType(LogType.Warning, snap.StWarn);
            Debug.unityLogger.logEnabled = snap.LogEnabled;
            if (resolutionApplied)
            {
                Screen.SetResolution(snap.ResW, snap.ResH, snap.Fullscreen);
                resolutionApplied = false;
            }

            foreach (var kv in cams)
            {
                if (!kv.Key) continue;
                if (kv.Value.Touched)
                {
                    kv.Key.allowHDR = kv.Value.Hdr;
                    kv.Key.allowMSAA = kv.Value.Msaa;
                    kv.Key.farClipPlane = kv.Value.Far;
                }

                foreach (Behaviour b in kv.Value.Disabled)
                {
                    if (b) b.enabled = true;
                }
            }

            cams.Clear();
            foreach (var kv in particles)
            {
                if (!kv.Key) continue;
                var main = kv.Key.main;
                main.maxParticles = kv.Value;
            }

            particles.Clear();
            foreach (var kv in mirrors)
            {
                if (kv.Key) kv.Key.m_TextureSize = kv.Value;
            }

            mirrors.Clear();
            active = null;
            appliedPreset = Preset.Off;
            summary = "Optimizer off.";
        }

        // ---------------------------------------------------------------- applying

        bool resolutionApplied;

        /// <summary>Changes the render resolution now. The original size is kept in the snapshot so Native / Revert can undo it.</summary>
        void SetResolutionNow(int w, int h, int fullscreenMode)
        {
            w = Mathf.Clamp(w, 320, 7680);
            h = Mathf.Clamp(h, 240, 4320);
            bool full = fullscreenMode < 0 ? Screen.fullScreen : fullscreenMode != 0;
            Screen.SetResolution(w, h, full);
            resolutionApplied = true;
        }

        void ApplyUserResolution(int w, int h, int fullscreenMode)
        {
            manualW.Value = w;
            manualH.Value = h;
            manualFull.Value = fullscreenMode;
            SetResolutionNow(w, h, fullscreenMode);
            summary = "Resolution set to " + manualW.Value + " x " + manualH.Value + ".";
        }

        void ResetResolution()
        {
            manualW.Value = 0;
            manualH.Value = 0;
            manualFull.Value = -1;
            if (resolutionApplied && snap != null)
            {
                Screen.SetResolution(snap.ResW, snap.ResH, snap.Fullscreen);
                resolutionApplied = false;
            }

            summary = "Resolution back to the game's own.";
            fieldsInit = false;
        }

        void Reapply(bool fresh)
        {
            Profile p = Resolve();
            if (fresh)
            {
                Revert();
                snap = Capture();
                lastQualityLevel = QualitySettings.GetQualityLevel();
            }

            active = p;
            appliedPreset = enabledEntry.Value ? presetEntry.Value : Preset.Off;
            ApplyGlobals(p);
            ScanObjects(p);
            if (enabledEntry.Value && manualW.Value > 0 && manualH.Value > 0 && !resolutionApplied)
            {
                SetResolutionNow(manualW.Value, manualH.Value, manualFull.Value);
            }

            summary = enabledEntry.Value ? "Preset " + presetEntry.Value + " active." : "Optimizer off.";
        }

        /// <summary>
        /// Unity has just reset every quality setting to the new level's values, so the current values are clean:
        /// they become the new "original". Things Unity does not reset (frame cap, logging, our resolution) keep the old original.
        /// </summary>
        void OnQualityLevelChanged(int level)
        {
            Snapshot old = snap;
            snap = Capture();
            if (old != null)
            {
                snap.TargetFps = old.TargetFps;
                snap.StLog = old.StLog;
                snap.StWarn = old.StWarn;
                snap.LogEnabled = old.LogEnabled;
                if (resolutionApplied)
                {
                    snap.ResW = old.ResW;
                    snap.ResH = old.ResH;
                    snap.Fullscreen = old.Fullscreen;
                }
            }

            lastQualityLevel = level;
            if (active != null) ApplyGlobals(active);
        }

        static int MinCap(int current, int cap)
        {
            return cap >= 0 && current > cap ? cap : current;
        }

        void ApplyGlobals(Profile p)
        {
            if (p.TargetFps >= 0 && Application.targetFrameRate != (p.TargetFps == 0 ? -1 : p.TargetFps))
            {
                Application.targetFrameRate = p.TargetFps == 0 ? -1 : p.TargetFps;
            }

            if (p.VSyncOff && QualitySettings.vSyncCount != 0) QualitySettings.vSyncCount = 0;

            if (p.ShadowMode == 0 && QualitySettings.shadows != ShadowQuality.Disable) QualitySettings.shadows = ShadowQuality.Disable;
            else if (p.ShadowMode == 1 && QualitySettings.shadows == ShadowQuality.All) QualitySettings.shadows = ShadowQuality.HardOnly;

            if (p.ShadowDistanceCap > 0f && QualitySettings.shadowDistance > p.ShadowDistanceCap) QualitySettings.shadowDistance = p.ShadowDistanceCap;
            if (p.ShadowCascadesMax > 0 && QualitySettings.shadowCascades > p.ShadowCascadesMax) QualitySettings.shadowCascades = p.ShadowCascadesMax >= 4 ? 4 : (p.ShadowCascadesMax >= 2 ? 2 : 0);
            if (p.ShadowResolutionMax >= 0 && (int)QualitySettings.shadowResolution > p.ShadowResolutionMax) QualitySettings.shadowResolution = (ShadowResolution)p.ShadowResolutionMax;

            int pl = MinCap(QualitySettings.pixelLightCount, p.PixelLightsMax);
            if (pl != QualitySettings.pixelLightCount) QualitySettings.pixelLightCount = pl;

            if (p.AnisotropicOff && QualitySettings.anisotropicFiltering != AnisotropicFiltering.Disable) QualitySettings.anisotropicFiltering = AnisotropicFiltering.Disable;
            if (p.TextureLimit >= 0 && QualitySettings.masterTextureLimit < p.TextureLimit) QualitySettings.masterTextureLimit = p.TextureLimit;
            if (p.MsaaOff && QualitySettings.antiAliasing != 0) QualitySettings.antiAliasing = 0;
            if (p.SoftParticlesOff && QualitySettings.softParticles) QualitySettings.softParticles = false;
            if (p.ReflectionProbesOff && QualitySettings.realtimeReflectionProbes) QualitySettings.realtimeReflectionProbes = false;
            if (p.LodBiasMax > 0f && QualitySettings.lodBias > p.LodBiasMax) QualitySettings.lodBias = p.LodBiasMax;
            if (p.MaximumLodLevel >= 0 && QualitySettings.maximumLODLevel < p.MaximumLodLevel) QualitySettings.maximumLODLevel = p.MaximumLodLevel;
            int rb = MinCap(QualitySettings.particleRaycastBudget, p.ParticleRaycastBudgetMax);
            if (rb != QualitySettings.particleRaycastBudget) QualitySettings.particleRaycastBudget = rb;
            if (p.SkinWeightsMax > 0)
            {
                BlendWeights want = p.SkinWeightsMax >= 4 ? BlendWeights.FourBones : (p.SkinWeightsMax >= 2 ? BlendWeights.TwoBones : BlendWeights.OneBone);
                if ((int)QualitySettings.blendWeights > (int)want) QualitySettings.blendWeights = want;
            }

            if (p.QuietLogs)
            {
                if (Application.GetStackTraceLogType(LogType.Log) != StackTraceLogType.None) Application.SetStackTraceLogType(LogType.Log, StackTraceLogType.None);
                if (Application.GetStackTraceLogType(LogType.Warning) != StackTraceLogType.None) Application.SetStackTraceLogType(LogType.Warning, StackTraceLogType.None);
                if (Debug.unityLogger.logEnabled) Debug.unityLogger.logEnabled = false;
            }

            if (manualW.Value <= 0 && p.ResolutionPercent < 100 && !resolutionApplied)
            {
                Screen.SetResolution(Mathf.Max(320, snap.ResW * p.ResolutionPercent / 100), Mathf.Max(240, snap.ResH * p.ResolutionPercent / 100), snap.Fullscreen);
                resolutionApplied = true;
            }
        }

        static string[] Words(string csv)
        {
            return (csv ?? "").Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries);
        }

        static bool Matches(string typeName, string[] words)
        {
            for (int i = 0; i < words.Length; i++)
            {
                string w = words[i].Trim();
                if (w.Length > 0 && typeName.IndexOf(w, StringComparison.OrdinalIgnoreCase) >= 0) return true;
            }

            return false;
        }

        void ScanObjects(Profile p)
        {
            // drop dead entries
            var dead = new List<Camera>();
            foreach (var kv in cams) { if (!kv.Key) dead.Add(kv.Key); }
            for (int i = 0; i < dead.Count; i++) cams.Remove(dead[i]);

            if (p.CameraHdrOff || p.CameraMsaaOff || p.KillImageEffects || p.FarClipCap > 0f)
            {
                string[] kill = Words(effectNames.Value);
                string[] keep = Words(effectNamesKeep.Value);
                foreach (Camera cam in Camera.allCameras)
                {
                    if (!cam) continue;
                    CamState st;
                    if (!cams.TryGetValue(cam, out st))
                    {
                        st = new CamState { Hdr = cam.allowHDR, Msaa = cam.allowMSAA, Far = cam.farClipPlane };
                        cams[cam] = st;
                    }

                    if (p.CameraHdrOff && cam.allowHDR) { cam.allowHDR = false; st.Touched = true; }
                    if (p.CameraMsaaOff && cam.allowMSAA) { cam.allowMSAA = false; st.Touched = true; }
                    if (p.FarClipCap > 0f && cam.farClipPlane > p.FarClipCap) { cam.farClipPlane = p.FarClipCap; st.Touched = true; }
                    if (p.KillImageEffects)
                    {
                        foreach (MonoBehaviour b in cam.GetComponents<MonoBehaviour>())
                        {
                            if (!b || !b.enabled) continue;
                            string n = b.GetType().Name;
                            if (Matches(n, kill) && !Matches(n, keep))
                            {
                                b.enabled = false;
                                st.Disabled.Add(b);
                            }
                        }
                    }
                }
            }

            if (p.ParticleMaxCap > 0)
            {
                foreach (ParticleSystem ps in UnityEngine.Object.FindObjectsOfType<ParticleSystem>())
                {
                    if (!ps || particles.ContainsKey(ps)) continue;
                    var main = ps.main;
                    int orig = main.maxParticles;
                    particles[ps] = orig;
                    if (orig > p.ParticleMaxCap) main.maxParticles = p.ParticleMaxCap;
                }
            }

            if (p.MirrorTextureMax > 0)
            {
                foreach (MirrorReflection m in UnityEngine.Object.FindObjectsOfType<MirrorReflection>())
                {
                    if (!m || mirrors.ContainsKey(m)) continue;
                    mirrors[m] = m.m_TextureSize;
                    if (m.m_TextureSize > p.MirrorTextureMax) m.m_TextureSize = p.MirrorTextureMax;
                }
            }
        }

        void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            // old objects are gone; new ones are caught by the next scan (forced soon)
            var deadP = new List<ParticleSystem>();
            foreach (var kv in particles) { if (!kv.Key) deadP.Add(kv.Key); }
            for (int i = 0; i < deadP.Count; i++) particles.Remove(deadP[i]);
            var deadM = new List<MirrorReflection>();
            foreach (var kv in mirrors) { if (!kv.Key) deadM.Add(kv.Key); }
            for (int i = 0; i < deadM.Count; i++) mirrors.Remove(deadM[i]);

            nextScan = 0f;
            if (active != null && (active.CollectOnSceneLoad || active.UnloadUnusedOnSceneLoad))
            {
                pendingGc = true;
            }
        }

        // ---------------------------------------------------------------- per frame

        void Update()
        {
            float dt = Time.unscaledDeltaTime;
            frames[frameIx] = dt;
            frameIx = (frameIx + 1) % frames.Length;
            if (frameCount < frames.Length) frameCount++;

            if (Input.GetKeyDown(windowKey.Value)) windowOpen = !windowOpen;
            GKFR.Shared.CursorGuard.Set(this, windowOpen);

            if (Time.unscaledTime >= nextStats)
            {
                nextStats = Time.unscaledTime + 0.5f;
                ComputeStats();
            }

            if (!enabledEntry.Value) return;

            // the settings menu changed the quality level: Unity reset everything, so measure again and re-apply
            int level = QualitySettings.GetQualityLevel();
            if (level != lastQualityLevel)
            {
                OnQualityLevelChanged(level);
                return;
            }

            if (presetEntry.Value != appliedPreset)
            {
                Reapply(true);
                return;
            }

            if (pendingGc)
            {
                pendingGc = false;
                if (active != null)
                {
                    if (active.UnloadUnusedOnSceneLoad) Resources.UnloadUnusedAssets();
                    if (active.CollectOnSceneLoad) GC.Collect();
                }
            }

            if (Time.unscaledTime >= nextScan && active != null)
            {
                nextScan = Time.unscaledTime + scanSeconds.Value;
                ApplyGlobals(active);   // re-assert in case the game changed lodBias / shadow distance / fps cap
                ScanObjects(active);
            }
        }

        void ComputeStats()
        {
            if (frameCount == 0) return;
            float sum = 0f;
            var sorted = new float[frameCount];
            for (int i = 0; i < frameCount; i++) { sorted[i] = frames[i]; sum += frames[i]; }
            Array.Sort(sorted);
            shownAvg = sum > 0f ? frameCount / sum : 0f;
            float worst = sorted[Mathf.Max(0, (int)(frameCount * 0.99f) - 1)];
            shown1Low = worst > 0f ? 1f / worst : 0f;
        }

        // ---------------------------------------------------------------- window

        void OnGUI()
        {
            if (showFps.Value && !windowOpen)
            {
                GUI.Label(new Rect(Screen.width - 150, 6, 144, 24), shownAvg.ToString("0") + " FPS");
            }

            if (!windowOpen) return;
            windowRect = GUILayout.Window(0x0F71, windowRect, DrawWindow, "Optimizer (" + windowKey.Value + " closes)");
        }

        void DrawResolution()
        {
            int nativeW = snap != null ? snap.ResW : Screen.width;
            int nativeH = snap != null ? snap.ResH : Screen.height;
            if (!fieldsInit)
            {
                fieldW = Screen.width.ToString();
                fieldH = Screen.height.ToString();
                fieldsInit = true;
            }

            GUILayout.Space(6f);
            GUILayout.Label("Resolution  (now " + Screen.width + " x " + Screen.height + ", game's own " + nativeW + " x " + nativeH + ")");
            GUILayout.BeginHorizontal();
            GUILayout.Label("W", GUILayout.Width(18f));
            fieldW = GUILayout.TextField(fieldW, 5, GUILayout.Width(70f));
            GUILayout.Label("H", GUILayout.Width(18f));
            fieldH = GUILayout.TextField(fieldH, 5, GUILayout.Width(70f));
            if (GUILayout.Button("Apply"))
            {
                int w, h;
                if (int.TryParse(fieldW, out w) && int.TryParse(fieldH, out h) && w >= 320 && h >= 240)
                {
                    ApplyUserResolution(w, h, manualFull.Value);
                }
                else
                {
                    summary = "Enter a width and height (at least 320 x 240).";
                }
            }

            if (GUILayout.Button("Game's own")) ResetResolution();
            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();
            GUILayout.Label("Scale:", GUILayout.Width(50f));
            foreach (int pct in new[] { 100, 85, 75, 66, 50, 33 })
            {
                if (GUILayout.Button(pct + "%"))
                {
                    int w = Mathf.Max(320, nativeW * pct / 100), h = Mathf.Max(240, nativeH * pct / 100);
                    fieldW = w.ToString();
                    fieldH = h.ToString();
                    if (pct == 100) ResetResolution(); else ApplyUserResolution(w, h, manualFull.Value);
                }
            }

            GUILayout.EndHorizontal();

            string[] modes = { "Game's mode", "Windowed", "Fullscreen" };
            int sel = GUILayout.Toolbar(manualFull.Value + 1, modes);
            if (sel != manualFull.Value + 1)
            {
                manualFull.Value = sel - 1;
                if (manualW.Value > 0) SetResolutionNow(manualW.Value, manualH.Value, manualFull.Value);
                else if (sel > 0) SetResolutionNow(Screen.width, Screen.height, manualFull.Value);
            }

            GUILayout.Label("Lower = faster. Windowed mode is the safest on Proton; some setups need a restart for fullscreen changes.");
        }

        void DrawWindow(int id)
        {
            GUILayout.Label("FPS " + shownAvg.ToString("0") + "   1% low " + shown1Low.ToString("0") + "   frame " + (shownAvg > 0 ? (1000f / shownAvg).ToString("0.0") : "-") + " ms");
            bool on = GUILayout.Toggle(enabledEntry.Value, "Optimizer enabled");
            if (on != enabledEntry.Value) Enabled = on;

            GUILayout.Label("Preset");
            GUILayout.BeginHorizontal();
            foreach (Preset p in new[] { Preset.Off, Preset.Balanced, Preset.Aggressive, Preset.Potato, Preset.Custom })
            {
                bool sel = presetEntry.Value == p;
                if (GUILayout.Toggle(sel, p.ToString(), "Button") && !sel)
                {
                    presetEntry.Value = p;
                }
            }

            GUILayout.EndHorizontal();
            DrawResolution();
            GUILayout.Label(summary);
            if (active != null)
            {
                GUILayout.Label("Tracking: " + cams.Count + " cameras, " + particles.Count + " particle systems, " + mirrors.Count + " mirrors");
            }

            GUILayout.Label("Custom values: BepInEx/config/" + PluginGuid + ".cfg, section [Custom].");
            GUI.DragWindow();
        }
    }
}
