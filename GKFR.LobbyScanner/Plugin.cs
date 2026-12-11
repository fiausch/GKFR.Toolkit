using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace GKFR.LobbyScanner
{
    /// <summary>
    /// Searches the Europe, America and Asia servers, one after the other, for an open multiplayer lobby and joins it.
    /// It runs while you are on the Multiplayer "Single Race / Grand Prix" screen of the join menu. See mod_description.txt.
    /// </summary>
    [BepInPlugin(PluginGuid, PluginName, PluginVersion)]
    public class Plugin : BaseUnityPlugin
    {
        public const string PluginGuid = "gkfr.lobbyscanner";
        public const string PluginName = "Fiausch GKFR Lobby Scanner";
        public const string PluginVersion = "2.0.0";

        internal static Plugin Instance;
        internal static ManualLogSource Log;

        ConfigEntry<bool> enabledEntry;
        ConfigEntry<KeyCode> toggleKey;
        ConfigEntry<KeyCode> autoJoinKey;
        ConfigEntry<bool> autoStart;
        ConfigEntry<string> regionsEntry;
        ConfigEntry<float> listenSeconds;
        ConfigEntry<int> maxCycles;
        ConfigEntry<float> retrySeconds;
        ConfigEntry<bool> autoJoin;
        ConfigEntry<string> modeFilter;
        ConfigEntry<int> minPlayers;
        ConfigEntry<int> maxPlayers;
        ConfigEntry<bool> otherPlatforms;

        Harmony harmony;
        Coroutine loop;
        bool scanning;
        string status = "";
        float statusUntil;

        // The multiplayer join screen (MenuHDMultiplayerGameMode): set by the Enter / Exit patches.
        internal static MenuHDMultiplayerGameMode Menu;

        // Rooms that refused us recently (full by the time we arrived...): not tried again for a while.
        readonly Dictionary<string, float> skipped = new Dictionary<string, float>();

        static readonly FieldInfo CrossplayField = AccessTools.Field(typeof(GamePreferences.ConsoleVariable<bool>), "m_value");
        bool? crossplayBefore;

        static readonly FieldInfo MenuModeField = AccessTools.Field(typeof(MenuHDMultiplayerGameMode), "m_chosenGameMode");
        static readonly FieldInfo MenuRoomField = AccessTools.Field(typeof(MenuHDMultiplayerGameMode), "m_currentPhotonRoom");

        public string Id => PluginGuid;
        public string DisplayName => "Lobby Scanner";
        public string Description => "Looks for an open lobby on the Europe, America and Asia servers and joins it.";

        public bool Enabled
        {
            get => enabledEntry.Value;
            set
            {
                if (enabledEntry.Value == value)
                {
                    return;
                }

                enabledEntry.Value = value;
                if (!value)
                {
                    StopScan("Scanner switched off.");
                }
            }
        }

        void Awake()
        {
            Instance = this;
            Log = Logger;

            enabledEntry = Config.Bind("General", "Enabled", true, "Master switch.");
            toggleKey = Config.Bind("Input", "ToggleKey", KeyCode.F9, "Start / stop scanning (on the multiplayer join screen).");
            autoJoinKey = Config.Bind("Input", "AutoJoinKey", KeyCode.F10, "Turn auto join on / off while the game runs.");
            autoStart = Config.Bind("Scan", "AutoStart", true, "Start scanning as soon as you open the multiplayer join screen.");
            regionsEntry = Config.Bind("Scan", "Regions", "eu,us,asia", "Servers to search, in order (after your current one). eu = Europe, us = America, asia = Asia.");
            listenSeconds = Config.Bind("Scan", "ListenSeconds", 5f, new ConfigDescription("Seconds to wait for the lobby list of each server.", new AcceptableValueRange<float>(2f, 30f)));
            maxCycles = Config.Bind("Scan", "MaxCycles", 0, "How many rounds through all servers before giving up. 0 = keep going until you stop it.");
            retrySeconds = Config.Bind("Scan", "RetrySeconds", 2f, "Pause between rounds.");
            autoJoin = Config.Bind("AutoJoin", "Enabled", true, "Join the first suitable lobby automatically. When off, the scan stops and tells you where it is.");
            modeFilter = Config.Bind("Filter", "GameMode", "Any", "Any, SingleRace or GrandPrix.");
            minPlayers = Config.Bind("Filter", "MinPlayers", 1, "Only lobbies with at least this many players inside.");
            maxPlayers = Config.Bind("Filter", "MaxPlayers", 7, "Only lobbies with at most this many players inside (7 = not full).");
            otherPlatforms = Config.Bind("Filter", "IncludeOtherPlatforms", true, "Also join lobbies created on other platforms (turns on the game's crossplay option while scanning).");

            harmony = new Harmony(PluginGuid);
            harmony.PatchAll(typeof(Plugin).Assembly);

            Logger.LogInfo(PluginName + " " + PluginVersion + " loaded. Open Multiplayer > Join; " + toggleKey.Value + " starts / stops the scan.");
        }

        void OnDestroy()
        {
            StopScan(null);
            if (harmony != null)
            {
                harmony.UnpatchSelf();
                harmony = null;
            }

            Menu = null;
        }

        // ------------------------------------------------------------------ menu hooks

        internal void OnMenuEntered(MenuHDMultiplayerGameMode menu)
        {
            Menu = menu;
            if (Enabled && autoStart.Value && !MenuHDMultiplayerGameMode.Creating)
            {
                StartScan();
            }
        }

        internal void OnMenuExited(MenuHDMultiplayerGameMode menu)
        {
            if (Menu == menu)
            {
                Menu = null;
            }

            StopScan(null);
        }

        // ------------------------------------------------------------------ start / stop

        void Update()
        {
            if (!Enabled)
            {
                return;
            }

            if (Input.GetKeyDown(toggleKey.Value))
            {
                if (scanning)
                {
                    StopScan("Scan stopped.");
                }
                else if (Menu != null && !MenuHDMultiplayerGameMode.Creating)
                {
                    StartScan();
                }
                else
                {
                    Say("Open Multiplayer > Join first (the scan runs on that screen).", 4f);
                }
            }

            if (Input.GetKeyDown(autoJoinKey.Value))
            {
                autoJoin.Value = !autoJoin.Value;
                Say("Auto join " + (autoJoin.Value ? "ON" : "OFF"), 3f);
            }
        }

        void StartScan()
        {
            if (scanning || Menu == null)
            {
                return;
            }

            scanning = true;
            SetCrossplay(otherPlatforms.Value);
            loop = StartCoroutine(ScanLoop());
        }

        void StopScan(string message)
        {
            if (loop != null)
            {
                StopCoroutine(loop);
                loop = null;
            }

            bool was = scanning;
            scanning = false;
            if (was)
            {
                RestoreCrossplay();
            }

            if (was && message != null)
            {
                Say(message, 5f);
            }
        }

        void Say(string message, float seconds)
        {
            status = message ?? "";
            statusUntil = Time.unscaledTime + seconds;
            if (!string.IsNullOrEmpty(status))
            {
                Logger.LogInfo(status);
            }
        }

        void OnGUI()
        {
            if (string.IsNullOrEmpty(status) || (!scanning && Time.unscaledTime > statusUntil))
            {
                return;
            }

            var style = new GUIStyle(GUI.skin.box);
            style.fontSize = 18;
            style.wordWrap = true;
            style.alignment = TextAnchor.MiddleCenter;
            float width = Mathf.Min(760f, Screen.width - 40f);
            GUI.Box(new Rect((Screen.width - width) / 2f, 12f, width, 44f), "LOBBY SCANNER  -  " + status, style);
        }

        // ------------------------------------------------------------------ the scan

        bool MustStop(out string reason)
        {
            reason = null;
            if (!Enabled || Menu == null)
            {
                reason = "";
                return true;
            }

            if (MenuHDMultiplayerGameMode.Creating)
            {
                reason = "";
                return true;
            }

            GkNetMgr.ConnectionState state = GkNetMgr.Instance.State;
            if (state == GkNetMgr.ConnectionState.CREATING_ROOM || state == GkNetMgr.ConnectionState.IN_ROOM)
            {
                reason = "";
                return true;
            }

            return false;
        }

        IEnumerator ScanLoop()
        {
            yield return new WaitForSecondsRealtime(1f); // let the menu finish opening and the lobby list arrive
            List<string> regions = ParseRegions();
            int cycle = 0;
            string reason;

            while (true)
            {
                if (MustStop(out reason))
                {
                    break;
                }

                cycle++;
                string current = CurrentRegion();
                List<string> order = OrderFor(regions, current);
                Logger.LogInfo("Scan round " + cycle + ": " + string.Join(", ", order.ToArray()) + " (now connected to " + (current ?? "?") + ")");

                foreach (string region in order)
                {
                    if (MustStop(out reason))
                    {
                        scanning = false;
                        RestoreCrossplay();
                        loop = null;
                        yield break;
                    }

                    if (!SameRegion(CurrentRegion(), region) || GkNetMgr.Instance.IsDisconnected)
                    {
                        yield return SwitchRegion(region);
                        if (GkNetMgr.Instance.State != GkNetMgr.ConnectionState.CONNECTED_TO_MASTER_SERVER)
                        {
                            Say("Could not connect to " + Label(region) + ", skipping.", 3f);
                            continue;
                        }
                    }

                    Say("Round " + cycle + ": looking in " + Label(region) + "...", 30f);
                    float waited = 0f;
                    while (waited < listenSeconds.Value)
                    {
                        if (MustStop(out reason))
                        {
                            scanning = false;
                            RestoreCrossplay();
                            loop = null;
                            yield break;
                        }

                        GkNetMgr.Room room = FindJoinable();
                        if (room != null)
                        {
                            string where = Label(region);
                            string what = room.NbPlayers + " player(s), " + room.GameModeType + ", " + room.Platform;
                            if (!autoJoin.Value)
                            {
                                Say("Open lobby in " + where + ": " + what + ". Auto join is off: scan stopped.", 20f);
                                scanning = false;
                                RestoreCrossplay();
                                loop = null;
                                yield break;
                            }

                            Say("Found a lobby in " + where + " (" + what + "). Joining...", 10f);
                            yield return JoinRoom(room);
                            if (GkNetMgr.Instance.State == GkNetMgr.ConnectionState.IN_ROOM)
                            {
                                Say("Joined a lobby in " + where + ".", 6f);
                                scanning = false;
                                RestoreCrossplay();
                                loop = null;
                                yield break;
                            }

                            Say("Could not join (probably full now). Looking again...", 4f);
                            skipped[room.Id] = Time.unscaledTime + 30f;
                            waited = 0f;
                        }

                        waited += Time.unscaledDeltaTime;
                        yield return null;
                    }
                }

                if (maxCycles.Value > 0 && cycle >= maxCycles.Value)
                {
                    Say("No open lobby found in " + cycle + " round(s). Press " + toggleKey.Value + " to try again.", 15f);
                    break;
                }

                Say("No open lobby yet, trying again...", 3f);
                yield return new WaitForSecondsRealtime(Mathf.Max(0.5f, retrySeconds.Value));
            }

            scanning = false;
            RestoreCrossplay();
            loop = null;
        }

        /// <summary>Disconnects and reconnects to the given region. The game reads ForcedRegion while connecting.</summary>
        IEnumerator SwitchRegion(string region)
        {
            GkNetMgr net = GkNetMgr.Instance;
            Say("Switching to " + Label(region) + "...", 30f);

            if (net.IsConnected)
            {
                net.Disconnect();
                float t = 0f;
                while (!net.IsDisconnected && t < 10f)
                {
                    t += Time.unscaledDeltaTime;
                    yield return null;
                }

                if (!net.IsDisconnected)
                {
                    yield break;
                }

                yield return new WaitForSecondsRealtime(0.5f);
            }

            PhotonPun2NetworkMgr.ForcedRegion = region;
            net.Connect(GkNetMgr.NetworkType.PHOTON_CLOUD);

            float waited = 0f;
            while (net.State == GkNetMgr.ConnectionState.CONNECTING_TO_MASTER_SERVER && waited < 20f)
            {
                waited += Time.unscaledDeltaTime;
                yield return null;
            }
        }

        /// <summary>Joins through the game's own join screen so that it moves on to the track selection by itself.</summary>
        IEnumerator JoinRoom(GkNetMgr.Room room)
        {
            try
            {
                if (Menu != null)
                {
                    if (MenuModeField != null)
                    {
                        MenuModeField.SetValue(Menu, room.GameModeType);
                    }

                    if (MenuRoomField != null)
                    {
                        MenuRoomField.SetValue(Menu, room);
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogWarning("Could not prepare the join screen: " + ex.Message);
            }

            GkNetMgr.Instance.JoinRoom(room);
            float t = 0f;
            while (GkNetMgr.Instance.State == GkNetMgr.ConnectionState.JOINING_ROOM && t < 15f)
            {
                t += Time.unscaledDeltaTime;
                yield return null;
            }
        }

        GkNetMgr.Room FindJoinable()
        {
            GkNetMgr.Room best = null;
            List<GkNetMgr.Room> rooms = GkNetMgr.Instance.RoomsList;
            if (rooms == null)
            {
                return null;
            }

            string mode = (modeFilter.Value ?? "Any").Trim().ToLowerInvariant();
            for (int i = 0; i < rooms.Count; i++)
            {
                GkNetMgr.Room room = rooms[i];
                if (room == null || !room.IsOpen || !room.IsJoinable(false))
                {
                    continue;
                }

                float until;
                if (skipped.TryGetValue(room.Id, out until) && Time.unscaledTime < until)
                {
                    continue;
                }

                if (room.NbPlayers < minPlayers.Value || room.NbPlayers > maxPlayers.Value)
                {
                    continue;
                }

                if (mode == "singlerace" && room.GameModeType != E_GameModeType.SINGLE)
                {
                    continue;
                }

                if (mode == "grandprix" && room.GameModeType != E_GameModeType.CHAMPIONSHIP)
                {
                    continue;
                }

                // Prefer the lobby with the most people in it: that is the one that will start soonest.
                if (best == null || room.NbPlayers > best.NbPlayers)
                {
                    best = room;
                }
            }

            return best;
        }

        // ------------------------------------------------------------------ regions

        List<string> ParseRegions()
        {
            var list = new List<string>();
            foreach (string part in (regionsEntry.Value ?? "").Split(new[] { ',', ';', ' ' }, StringSplitOptions.RemoveEmptyEntries))
            {
                string r = part.Trim().ToLowerInvariant();
                if (r == "america" || r == "usa" || r == "na") r = "us";
                if (r == "europe") r = "eu";
                if (!list.Contains(r))
                {
                    list.Add(r);
                }
            }

            if (list.Count == 0)
            {
                list.AddRange(new[] { "eu", "us", "asia" });
            }

            return list;
        }

        // Start with the server we are already on (no reconnect needed), then the others in the configured order.
        static List<string> OrderFor(List<string> regions, string current)
        {
            var order = new List<string>();
            foreach (string r in regions)
            {
                if (SameRegion(current, r))
                {
                    order.Add(r);
                }
            }

            foreach (string r in regions)
            {
                if (!order.Contains(r))
                {
                    order.Add(r);
                }
            }

            return order;
        }

        static bool SameRegion(string current, string wanted)
        {
            return !string.IsNullOrEmpty(current) && string.Equals(current, wanted, StringComparison.OrdinalIgnoreCase);
        }

        static string Label(string region)
        {
            switch (region)
            {
                case "eu": return "Europe";
                case "us": return "America";
                case "asia": return "Asia";
                default: return region;
            }
        }

        /// <summary>Photon's current region code ("eu", "us", "asia", sometimes with a suffix), read by reflection.</summary>
        static string CurrentRegion()
        {
            try
            {
                foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
                {
                    Type type = assembly.GetType("Photon.Pun.PhotonNetwork", false);
                    if (type == null)
                    {
                        continue;
                    }

                    PropertyInfo property = type.GetProperty("CloudRegion", BindingFlags.Public | BindingFlags.Static);
                    string code = property != null ? property.GetValue(null, null) as string : null;
                    if (string.IsNullOrEmpty(code))
                    {
                        return null;
                    }

                    code = code.ToLowerInvariant();
                    int slash = code.IndexOf('/');
                    return slash >= 0 ? code.Substring(0, slash) : code;
                }
            }
            catch
            {
            }

            return null;
        }

        // ------------------------------------------------------------------ crossplay switch (same trick as GKFR.Crossplay)

        void SetCrossplay(bool on)
        {
            try
            {
                if (!on || CrossplayField == null || GamePreferences.NetCrossPlatform == null)
                {
                    return;
                }

                if (!crossplayBefore.HasValue)
                {
                    crossplayBefore = GamePreferences.NetCrossPlatform.Value;
                }

                CrossplayField.SetValue(GamePreferences.NetCrossPlatform, true);
            }
            catch (Exception ex)
            {
                Logger.LogWarning("Could not switch on crossplay: " + ex.Message);
            }
        }

        void RestoreCrossplay()
        {
            // Leave it on after a join: the lobby may hold players from other platforms and the game filters the list again.
            crossplayBefore = null;
        }
    }

    [HarmonyPatch(typeof(MenuHDMultiplayerGameMode), nameof(MenuHDMultiplayerGameMode.Enter))]
    static class MenuEnterPatch
    {
        static void Postfix(MenuHDMultiplayerGameMode __instance)
        {
            if (Plugin.Instance != null)
            {
                Plugin.Instance.OnMenuEntered(__instance);
            }
        }
    }

    [HarmonyPatch(typeof(MenuHDMultiplayerGameMode), nameof(MenuHDMultiplayerGameMode.Exit))]
    static class MenuExitPatch
    {
        static void Postfix(MenuHDMultiplayerGameMode __instance)
        {
            if (Plugin.Instance != null)
            {
                Plugin.Instance.OnMenuExited(__instance);
            }
        }
    }
}
