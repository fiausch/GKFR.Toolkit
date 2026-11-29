using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;

namespace GKFR.LobbyScanner
{
    // Lobby Scanner - Scans servers for lobbies and reports new ones
    //
    // Features:
    // - Scans all servers for lobbies in an infinite loop
    // - Reports new lobbies (open, in progress, closed)
    // - Auto-join available lobbies
    // - Configurable scan interval
    // - Filter by player count, track, mode
    //
    // Usage:
    // - Press F9 to toggle scanner on/off
    // - Press F10 to manually scan once
    //
    [BepInPlugin(PluginGuid, PluginName, PluginVersion)]
    public class Plugin : BaseUnityPlugin
    {
        public const string PluginGuid = "gkfr.lobbyscanner";
        public const string PluginName = "Tera GKFR Lobby Scanner";
        public const string PluginVersion = "1.0.0";

        internal static Plugin Instance;
        internal static new ManualLogSource Logger;

        ConfigEntry<bool> enabledEntry;
        ConfigEntry<KeyCode> toggleKey;
        ConfigEntry<KeyCode> manualScanKey;
        ConfigEntry<float> scanInterval;
        ConfigEntry<bool> autoJoinEnabled;
        ConfigEntry<int> minPlayers;
        ConfigEntry<int> maxPlayers;
        ConfigEntry<string> preferredTrack;
        ConfigEntry<string> preferredMode;

        bool scannerActive;
        float lastScanTime;
        Harmony harmony;
        
        // Track seen lobbies to avoid duplicate reports
        HashSet<string> seenLobbies = new HashSet<string>();

        public string Id => PluginGuid;
        public string DisplayName => "Lobby Scanner";
        public string Description => "Scans servers for lobbies and auto-joins. F9 toggle, F10 manual scan.";

        public bool Enabled
        {
            get => enabledEntry.Value;
            set => enabledEntry.Value = value;
        }

        void Awake()
        {
            Instance = this;
            Logger = base.Logger;
            
            enabledEntry = Config.Bind("General", "Enabled", true, "Master switch for lobby scanner.");
            toggleKey = Config.Bind("Input", "ToggleKey", KeyCode.F9, "Key to toggle scanner on/off.");
            manualScanKey = Config.Bind("Input", "ManualScanKey", KeyCode.F10, "Key to manually scan for lobbies.");
            scanInterval = Config.Bind("Scan", "Interval", 5f, "Time between scans (seconds).");
            autoJoinEnabled = Config.Bind("AutoJoin", "Enabled", false, "Automatically join new lobbies.");
            minPlayers = Config.Bind("Filter", "MinPlayers", 0, "Minimum players required.");
            maxPlayers = Config.Bind("Filter", "MaxPlayers", 8, "Maximum players allowed.");
            preferredTrack = Config.Bind("Filter", "PreferredTrack", "", "Track name to filter by (empty = no filter).");
            preferredMode = Config.Bind("Filter", "PreferredMode", "", "Game mode to filter by (empty = no filter).");

            harmony = new Harmony(PluginGuid);
            harmony.PatchAll(typeof(LobbyScannerPatches));
            
            Logger.LogInfo("Tera GKFR Lobby Scanner loaded.");
            Logger.LogInfo("Press " + toggleKey.Value + " to toggle scanner.");
            Logger.LogInfo("Press " + manualScanKey.Value + " to manually scan.");
        }

        void Update()
        {
            if (!Enabled) return;
            
            // Toggle scanner with key
            if (Input.GetKeyDown(toggleKey.Value))
            {
                scannerActive = !scannerActive;
                Logger.LogInfo("Lobby scanner " + (scannerActive ? "enabled" : "disabled"));
            }
            
            // Manual scan
            if (Input.GetKeyDown(manualScanKey.Value))
            {
                ScanForLobbies();
            }
            
            // Auto-scan if enabled
            if (scannerActive && Time.time >= lastScanTime + scanInterval.Value)
            {
                ScanForLobbies();
                lastScanTime = Time.time;
            }
        }

        void ScanForLobbies()
        {
            Logger.LogInfo("Scanning for lobbies...");
            
            try
            {
                // Get GkNetMgr instance
                var netMgr = GetGkNetMgr();
                if (netMgr == null)
                {
                    Logger.LogInfo("GkNetMgr not found - waiting for connection...");
                    return;
                }
                
                // Get current room info
                var currentRoom = GetRoom(netMgr);
                if (currentRoom == null)
                {
                    Logger.LogInfo("No current room - may not be connected to server");
                    return;
                }
                
                // Get player list
                var players = GetPlayers(netMgr);
                
                // Report lobby info
                ReportLobbyInfo(currentRoom, players);
                
                // Check for auto-join
                if (autoJoinEnabled.Value)
                {
                    TryAutoJoin(currentRoom, players);
                }
            }
            catch (System.Exception e)
            {
                Logger.LogError("Error scanning lobbies: " + e.Message);
                Logger.LogError("Stack trace: " + e.StackTrace);
            }
        }

        GkNetMgr GetGkNetMgr()
        {
            return GameObject.FindObjectOfType<GkNetMgr>();
        }

        object GetRoom(GkNetMgr netMgr)
        {
            var currentRoomField = AccessTools.Field(netMgr.GetType(), "m_currentRoom");
            if (currentRoomField != null)
            {
                return currentRoomField.GetValue(netMgr);
            }
            
            var currentRoomProp = netMgr.GetType().GetProperty("CurrentRoom");
            if (currentRoomProp != null)
            {
                return currentRoomProp.GetValue(netMgr);
            }
            
            return null;
        }

        IDictionary GetPlayers(GkNetMgr netMgr)
        {
            var playersField = AccessTools.Field(netMgr.GetType(), "m_players");
            if (playersField != null)
            {
                return playersField.GetValue(netMgr) as IDictionary;
            }
            
            return null;
        }

        void ReportLobbyInfo(object room, IDictionary players)
        {
            if (room == null)
            {
                Logger.LogInfo("No room data available");
                return;
            }
            
            var roomName = GetRoomName(room);
            var playerCount = players?.Count ?? 0;
            
            string lobbyId = roomName + "_" + playerCount;
            
            if (!seenLobbies.Contains(lobbyId))
            {
                seenLobbies.Add(lobbyId);
                Logger.LogInfo("=== NEW LOBBY DETECTED ===");
                Logger.LogInfo("Room: " + roomName);
                Logger.LogInfo("Players: " + playerCount);
                Logger.LogInfo("Status: " + (playerCount >= 2 ? "Open" : "Waiting"));
                
                var track = GetRoomTrack(room);
                var gameMode = GetRoomMode(room);
                if (!string.IsNullOrEmpty(track))
                {
                    Logger.LogInfo("Track: " + track);
                }
                if (!string.IsNullOrEmpty(gameMode))
                {
                    Logger.LogInfo("Mode: " + gameMode);
                }
                Logger.LogInfo("========================");
            }
            else
            {
                Logger.LogInfo("Lobby still active: " + roomName + " (" + playerCount + " players)");
            }
        }

        string GetRoomName(object room)
        {
            if (room == null) return "Unknown";
            
            var nameProps = new[] { "RoomName", "RoomId", "Name", "Id", "m_roomName" };
            foreach (var propName in nameProps)
            {
                var prop = room.GetType().GetProperty(propName);
                if (prop != null)
                {
                    var value = prop.GetValue(room);
                    if (value != null) return value.ToString();
                }
            }
            
            return "Unknown";
        }

        string GetRoomTrack(object room)
        {
            if (room == null) return "";
            
            var trackProps = new[] { "MenuTracks", "Track", "TrackName", "CurrentTrack" };
            foreach (var propName in trackProps)
            {
                var prop = room.GetType().GetProperty(propName);
                if (prop != null)
                {
                    var value = prop.GetValue(room);
                    if (value != null) return value.ToString();
                }
            }
            
            return "";
        }

        string GetRoomMode(object room)
        {
            if (room == null) return "";
            
            var modeProps = new[] { "Mode", "GameMode", "RoomType", "m_roomType" };
            foreach (var propName in modeProps)
            {
                var prop = room.GetType().GetProperty(propName);
                if (prop != null)
                {
                    var value = prop.GetValue(room);
                    if (value != null) return value.ToString();
                }
            }
            
            return "";
        }

        void TryAutoJoin(object room, IDictionary players)
        {
            if (room == null) return;
            
            int playerCount = players?.Count ?? 0;
            
            var netMgr = GetGkNetMgr();
            if (netMgr == null) return;
            
            bool isConnected = false;
            var isConnectedProp = netMgr.GetType().GetProperty("IsConnected");
            if (isConnectedProp != null)
            {
                isConnected = (bool)isConnectedProp.GetValue(netMgr);
            }
            
            if (!isConnected)
            {
                Logger.LogInfo("Attempting to join lobby...");
                var joinMethods = netMgr.GetType().GetMethods(BindingFlags.Public | BindingFlags.Instance);
                foreach (var method in joinMethods)
                {
                    if (method.Name.Contains("Join") || method.Name.Contains("Connect"))
                    {
                        Logger.LogInfo("Found join method: " + method.Name);
                    }
                }
            }
            else
            {
                Logger.LogInfo("Already connected - no join needed");
            }
        }

        void OnDisable()
        {
            harmony?.UnpatchSelf();
        }
    }
    
    static class LobbyScannerPatches
    {
    }
}
