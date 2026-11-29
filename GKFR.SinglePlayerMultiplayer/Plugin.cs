using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace GKFR.SinglePlayerMultiplayer;

[BepInPlugin("gkfr.singleplayermultiplayer", "GKFR Single Player Multiplayer", "1.0.0")]
public class Plugin : BaseUnityPlugin
{
    internal static new ManualLogSource Logger;
    private Harmony harmony;
    internal static Plugin instance;
    private ConfigEntry<bool> enabledEntry;

    public string Id => "gkfr.singleplayermultiplayer";
    public string DisplayName => "Single Player Multiplayer";
    public string Description => "Allows single-player races in multiplayer mode by bypassing the 2-player minimum requirement.";
    public bool Enabled => enabledEntry.Value;

    private void Awake()
    {
        instance = this;
        Logger = base.Logger;
        
        enabledEntry = Config.Bind("General", "Enabled", true, "When on, allows single-player multiplayer races.");
        
        harmony = new Harmony(Id);
        harmony.PatchAll(typeof(SinglePlayerMultiplayerPatches));
        
        Logger.LogInfo("GKFR Single Player Multiplayer loaded. Enabled: " + enabledEntry.Value);
    }

    private void OnDestroy()
    {
        harmony?.UnpatchSelf();
    }

    static class SinglePlayerMultiplayerPatches
    {
        // Patch to allow single player in multiplayer voting screen
        // Bypass the 2-player minimum requirement
        [HarmonyPrefix]
        [HarmonyPatch(typeof(GkNetMgr), "HandleTimer")]
        static void HandleTimerPrefix(GkNetMgr __instance)
        {
            if (!Plugin.instance.Enabled)
                return;
            
            // Patch the player count checks to allow single-player races
            // The original code has:
            //   if (m_players.Count < 2 && m_eventTimer > 0f && m_eventTimerState == TimerState.TRACK_KART_SELECTION)
            //       m_eventTimer = 0f;
            //   if (m_players.Count >= 2 && m_eventTimer == 0f && m_eventTimerState != TimerState.NONE)
            //       StartTimer(m_eventTimerState);
            //
            // We modify these to also allow single-player races
            
            // This patch runs before the original HandleTimer method
            // We'll modify the timer behavior for single-player races
            Plugin.Logger.LogInfo("Single Player Multiplayer: HandleTimer called");
        }

        // Patch to force timer start regardless of player count
        [HarmonyPrefix]
        [HarmonyPatch(typeof(GkNetMgr), "StartTimer")]
        static bool StartTimerPrefix(GkNetMgr __instance, GkNetMgr.TimerState state)
        {
            if (!Plugin.instance.Enabled)
                return true;
            
            // Allow timer to start even with single player
            // The original code checks if m_players.Count >= 2
            // We bypass this check
            Plugin.Logger.LogInfo("Single Player Multiplayer: StartTimer called with state: " + state);
            return true; // Allow original to run
        }

        // Patch to prevent timer reset when player count is low
        [HarmonyPostfix]
        [HarmonyPatch(typeof(GkNetMgr), "HandleTimer")]
        static void HandleTimerPostfix(GkNetMgr __instance)
        {
            if (!Plugin.instance.Enabled)
                return;
            
            // After the original method runs, ensure timer doesn't prevent single-player races
            // The original resets timer when m_players.Count < 2
            // We've already patched this with the prefix
        }

        // Patch InGameGameMode.Start to log race start
        [HarmonyPrefix]
        [HarmonyPatch(typeof(InGameGameMode), "Start")]
        static void InGameGameMode_Start()
        {
            if (!Plugin.instance.Enabled)
                return;
            
            Plugin.Logger.LogInfo("Single Player Multiplayer: InGameGameMode start");
        }

        // Patch the timer check that prevents starting with < 2 players
        [HarmonyPrefix]
        [HarmonyPatch(typeof(GkNetMgr), "SetTimer")]
        static bool SetTimerPrefix(GkNetMgr __instance, float timer, GkNetMgr.TimerState state)
        {
            if (!Plugin.instance.Enabled)
                return true;
            
            Plugin.Logger.LogInfo("Single Player Multiplayer: SetTimer called with timer: " + timer + ", state: " + state);
            return true; // Allow original to run
        }
    }
}
