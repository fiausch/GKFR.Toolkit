using System;
using System.Collections.Generic;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace GKFR.BetterLobbies
{
    internal static class Settings
    {
        public static ConfigEntry<int> MaxPlayers;
        public static ConfigEntry<int> ForcedCc;
        public static ConfigEntry<int> Choices;
        public static ConfigEntry<string> Banned;
        public static ConfigEntry<KeyCode> WindowKey;
    }

    /// <summary>
    /// Host tools for multiplayer lobbies: player limit, engine class (CC), banned tracks, number of track choices
    /// and re-rolling the tracks. The window (Insert) works any time; the settings are what your next lobby uses,
    /// and while you are the host of a lobby they are applied to it right away.
    /// </summary>
    [BepInPlugin(PluginGuid, PluginName, PluginVersion)]
    public class Plugin : BaseUnityPlugin
    {
        public const string PluginGuid = "gkfr.betterlobbies";
        public const string PluginName = "Fiausch GKFR Better Lobbies";
        public const string PluginVersion = "1.0.0";

        internal static ManualLogSource Log;
        internal static Plugin Instance;

        ConfigEntry<bool> enabledEntry;
        Harmony harmony;
        Rect windowRect = new Rect(60f, 60f, 560f, 640f);
        Vector2 scroll;
        bool showWindow;
        bool cursorWasVisible;
        CursorLockMode previousLock;
        string status = "";
        string ccText = "";

        public string Id => PluginGuid;
        public string DisplayName => "Better Lobbies";
        public string Description => "Host tools for multiplayer lobbies: player limit, CC, banned tracks, number of tracks, re-roll.";

        internal static bool IsEnabled
        {
            get { return Instance != null && Instance.Enabled; }
        }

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
                ApplyPatches();
            }
        }

        void Awake()
        {
            Instance = this;
            Log = Logger;
            enabledEntry = Config.Bind("General", "Enabled", true, "Master switch.");
            Settings.WindowKey = Config.Bind("Input", "WindowKey", KeyCode.Insert, "Opens the lobby tools window.");
            Settings.MaxPlayers = Config.Bind("Lobby", "MaxPlayers", 8, new ConfigDescription("How many players fit in a lobby you create (2 to 8).", new AcceptableValueRange<int>(2, 8)));
            Settings.ForcedCc = Config.Bind("Lobby", "ForcedCc", 0, new ConfigDescription("Engine class forced on everyone in your lobby (needs GKFR.CC). 0 = nobody is forced.", new AcceptableValueRange<int>(0, 999)));
            Settings.Choices = Config.Bind("Tracks", "Choices", 4, new ConfigDescription("How many tracks players can vote between (1 to 8). More than 4 adds extra tiles (experimental).", new AcceptableValueRange<int>(1, 8)));
            Settings.Banned = Config.Bind("Tracks", "Banned", "", "Tracks that are never offered (comma separated ids like E1C1,E3C4).");
            ccText = Settings.ForcedCc.Value.ToString();
            ApplyPatches();
            Logger.LogInfo(PluginName + " " + PluginVersion + " loaded. " + Settings.WindowKey.Value + " opens the lobby tools.");
        }

        void OnDestroy()
        {
            if (harmony != null)
            {
                harmony.UnpatchSelf();
                harmony = null;
            }

            CcBridge.Restore();
            if (showWindow)
            {
                SetWindow(false);
            }
        }

        void ApplyPatches()
        {
            if (Enabled)
            {
                if (harmony == null)
                {
                    harmony = new Harmony(PluginGuid);
                    harmony.PatchAll(typeof(Plugin).Assembly);
                }
            }
            else if (harmony != null)
            {
                harmony.UnpatchSelf();
                harmony = null;
                CcBridge.Restore();
            }
        }

        void Update()
        {
            if (Input.GetKeyDown(Settings.WindowKey.Value))
            {
                SetWindow(!showWindow);
            }
        }

        void SetWindow(bool open)
        {
            if (showWindow == open)
            {
                return;
            }

            showWindow = open;
            if (open)
            {
                cursorWasVisible = Cursor.visible;
                previousLock = Cursor.lockState;
                Cursor.visible = true;
                Cursor.lockState = CursorLockMode.None;
            }
            else
            {
                Cursor.visible = cursorWasVisible;
                Cursor.lockState = previousLock;
            }
        }

        void OnGUI()
        {
            if (showWindow)
            {
                windowRect = GUI.Window(0x424C4F42, windowRect, DrawWindow, "Fiausch Better Lobbies  " + Settings.WindowKey.Value + " close");
            }
        }

        void DrawWindow(int id)
        {
            bool on = GUILayout.Toggle(Enabled, "Enabled");
            if (on != Enabled)
            {
                Enabled = on;
            }

            bool inRoom = LobbyRules.InRoom;
            bool host = LobbyRules.IsHost;
            GUILayout.Label(!inRoom ? "Not in a lobby. The settings below are used for the next lobby you create."
                : host ? "You are the HOST: players and CC apply right away; press Re-roll for track changes."
                : "You are a guest: only the host can change the lobby.");

            scroll = GUILayout.BeginScrollView(scroll, GUILayout.ExpandHeight(true));

            // ---- players
            GUILayout.Label("Players: " + Settings.MaxPlayers.Value + (inRoom ? "   (now " + LobbyRules.PlayerCount + " inside)" : ""));
            int players = Mathf.RoundToInt(GUILayout.HorizontalSlider(Settings.MaxPlayers.Value, LobbyRules.MinPlayers, LobbyRules.MaxPlayersCap));
            if (players != Settings.MaxPlayers.Value)
            {
                Settings.MaxPlayers.Value = players;
                LobbyRules.SetMaxPlayers(players);
            }

            GUILayout.Space(8f);

            // ---- CC
            GUILayout.Label("Engine class (CC) for everyone: " + (Settings.ForcedCc.Value == 0 ? "off (everyone uses their own)" : Settings.ForcedCc.Value + "cc"));
            if (!CcBridge.Available)
            {
                GUILayout.Label("GKFR.CC is not installed or not loaded: the CC cannot be applied.");
            }

            GUILayout.BeginHorizontal();
            ccText = GUILayout.TextField(ccText ?? "", GUILayout.Width(80f));
            if (GUILayout.Button("Set", GUILayout.Width(50f)))
            {
                int parsed;
                if (int.TryParse(ccText.Trim(), out parsed))
                {
                    SetCc(parsed);
                }
            }

            if (GUILayout.Button("Off")) SetCc(0);
            if (GUILayout.Button("50")) SetCc(50);
            if (GUILayout.Button("100")) SetCc(100);
            if (GUILayout.Button("150")) SetCc(150);
            GUILayout.EndHorizontal();
            if (inRoom && LobbyRules.ForcedCc > 0)
            {
                GUILayout.Label("This lobby is running at " + LobbyRules.ForcedCc + "cc.");
            }

            GUILayout.Space(8f);

            // ---- tracks
            GUILayout.Label("Tracks to vote between: " + Settings.Choices.Value);
            int choices = Mathf.RoundToInt(GUILayout.HorizontalSlider(Settings.Choices.Value, 1, 8));
            if (choices != Settings.Choices.Value)
            {
                Settings.Choices.Value = choices;
            }

            if (Settings.Choices.Value > 4)
            {
                GUILayout.Label("More than 4 adds extra tiles to the vote screen (experimental).");
            }

            GUILayout.Space(4f);
            GUILayout.Label("Banned tracks (a ticked track is never offered):");
            DrawBans();

            GUILayout.EndScrollView();

            GUI.enabled = host;
            if (GUILayout.Button("Re-roll the tracks"))
            {
                string message;
                LobbyRules.Reroll(out message);
                status = message;
            }

            GUI.enabled = true;
            GUILayout.Label(status);
            GUI.DragWindow(new Rect(0f, 0f, 10000f, 24f));
        }

        void SetCc(int cc)
        {
            cc = Mathf.Clamp(cc, 0, 999);
            Settings.ForcedCc.Value = cc;
            ccText = cc.ToString();
            LobbyRules.SetCc(cc);
        }

        void DrawBans()
        {
            HashSet<TrackId> banned = TrackPlan.Banned();
            bool changed = false;
            List<TrackId> all = TrackPlan.AllTracks();
            for (int row = 0; row < all.Count; row += 4)
            {
                GUILayout.BeginHorizontal();
                for (int i = row; i < row + 4 && i < all.Count; i++)
                {
                    TrackId id = all[i];
                    bool isBanned = banned.Contains(id);
                    bool next = GUILayout.Toggle(isBanned, " " + TrackLabel(id), GUILayout.Width(125f));
                    if (next != isBanned)
                    {
                        changed = true;
                        if (next)
                        {
                            banned.Add(id);
                        }
                        else
                        {
                            banned.Remove(id);
                        }
                    }
                }

                GUILayout.EndHorizontal();
            }

            GUILayout.BeginHorizontal();
            if (GUILayout.Button("Ban none"))
            {
                banned.Clear();
                changed = true;
            }

            GUILayout.EndHorizontal();
            if (changed)
            {
                TrackPlan.SaveBanned(banned);
            }
        }

        // "E1C1" plus the real name when the game has it, e.g. "E1C1 Lasagna".
        static string TrackLabel(TrackId id)
        {
            try
            {
                int cup, track;
                GkUtils.GetChampionshipAndTrackFromTrackId(id, out cup, out track);
                if (cup >= 0)
                {
                    string[] names = PlayerGameEntities.ChampionShipDataList[cup].TracksName;
                    if (names != null && track < names.Length && !string.IsNullOrEmpty(names[track]))
                    {
                        return id + " " + names[track];
                    }
                }
            }
            catch
            {
            }

            return id.ToString();
        }
    }
}
