using System;

namespace GKFR.Optimizer
{
    public enum Preset { Off, Balanced, Aggressive, Potato, Custom }

    /// <summary>
    /// One complete set of optimisation rules. Every number follows the same convention:
    /// -1 (or 0 for "caps") means "leave the game's own value alone". Rules only ever LOWER quality
    /// (a cap is applied as min(current, cap)), so the mod can never make the game look better than you set it.
    /// </summary>
    public sealed class Profile
    {
        // --- frame pacing
        public int TargetFps = -1;            // -1 keep, 0 = uncapped, N = cap at N
        public bool VSyncOff;

        // --- shadows
        public int ShadowMode = 2;            // 0 = all shadows off, 1 = hard shadows only, 2 = keep
        public float ShadowDistanceCap;       // metres, 0 = no cap
        public int ShadowCascadesMax = -1;    // 1, 2 or 4; -1 keep
        public int ShadowResolutionMax = -1;  // 0 Low, 1 Medium, 2 High, 3 VeryHigh; -1 keep

        // --- global quality settings
        public int PixelLightsMax = -1;
        public bool AnisotropicOff;
        public int TextureLimit = -1;         // 0 full, 1 half, 2 quarter textures; applies as max(current, value)
        public bool MsaaOff;
        public bool SoftParticlesOff;
        public bool ReflectionProbesOff;
        public float LodBiasMax;              // 0 = no cap; 0.5 makes models drop to simple versions sooner
        public int MaximumLodLevel = -1;      // 0 keep; 1 never show the most detailed LOD
        public int ParticleRaycastBudgetMax = -1;
        public int SkinWeightsMax = -1;       // 1, 2 or 4 bones per vertex

        // --- per camera
        public bool CameraHdrOff;
        public bool CameraMsaaOff;
        public bool KillImageEffects;         // disable bloom / SSAO / blur / etc. components on cameras
        public float FarClipCap;              // metres, 0 = no cap

        // --- scene objects
        public int ParticleMaxCap;            // ParticleSystem.main.maxParticles ceiling, 0 = none
        public int MirrorTextureMax;          // MirrorReflection render texture size ceiling, 0 = none

        // --- engine overhead
        public bool QuietLogs;                // stop Unity formatting stack traces / logging for every message
        public bool CollectOnSceneLoad;       // GC.Collect while the loading screen hides it
        public bool UnloadUnusedOnSceneLoad;  // also Resources.UnloadUnusedAssets()
        public int ResolutionPercent = 100;   // 100 = untouched. Below 100 shrinks the render resolution (window mode friendly)

        public static Profile For(Preset p)
        {
            switch (p)
            {
                case Preset.Balanced:
                    return new Profile
                    {
                        ShadowDistanceCap = 60f, PixelLightsMax = 2, SoftParticlesOff = true, ReflectionProbesOff = true,
                        LodBiasMax = 1f, ParticleMaxCap = 500, MirrorTextureMax = 128, CollectOnSceneLoad = true,
                        ShadowResolutionMax = 1, ShadowCascadesMax = 2,
                    };
                case Preset.Aggressive:
                    return new Profile
                    {
                        TargetFps = 0, VSyncOff = true,
                        ShadowMode = 1, ShadowDistanceCap = 35f, ShadowCascadesMax = 1, ShadowResolutionMax = 0,
                        PixelLightsMax = 1, AnisotropicOff = true, MsaaOff = true, SoftParticlesOff = true,
                        ReflectionProbesOff = true, LodBiasMax = 0.7f, ParticleRaycastBudgetMax = 16, SkinWeightsMax = 2,
                        CameraHdrOff = true, CameraMsaaOff = true, KillImageEffects = true,
                        ParticleMaxCap = 150, MirrorTextureMax = 64,
                        QuietLogs = true, CollectOnSceneLoad = true, UnloadUnusedOnSceneLoad = true,
                    };
                case Preset.Potato:
                    return new Profile
                    {
                        TargetFps = 0, VSyncOff = true,
                        ShadowMode = 0, ShadowDistanceCap = 15f, ShadowCascadesMax = 1, ShadowResolutionMax = 0,
                        PixelLightsMax = 0, AnisotropicOff = true, TextureLimit = 1, MsaaOff = true, SoftParticlesOff = true,
                        ReflectionProbesOff = true, LodBiasMax = 0.4f, MaximumLodLevel = 1, ParticleRaycastBudgetMax = 4,
                        SkinWeightsMax = 1, CameraHdrOff = true, CameraMsaaOff = true, KillImageEffects = true,
                        ParticleMaxCap = 40, MirrorTextureMax = 32,
                        QuietLogs = true, CollectOnSceneLoad = true, UnloadUnusedOnSceneLoad = true, ResolutionPercent = 75,
                    };
                default:
                    return new Profile(); // Off / Custom start: everything untouched
            }
        }
    }
}
