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

        bool scannerActive;
        float lastScanTime;
        Harmony harmony;
        
        HashSet<string> seenLobbies = new HashSet<string>();
        List<RoomInfo> currentLobbies = new List<RoomInfo>();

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

            harmony = new Harmony(PluginGuid);
            
            Logger.LogInfo("Tera GKFR Lobby Scanner loaded.");
            Logger.LogInfo("Press " + toggleKey.Value + " to toggle scanner.");
            Logger.LogInfo("Press " + manualScanKey.Value + " to manually scan.");
        }

        void Update()
        {
            if (!Enabled) return;
            
            if (Input.GetKeyDown(toggleKey.Value))
            {
                scannerActive = !scannerActive;
                Logger.LogInfo("Lobby scanner " + (scannerActive ? "enabled" : "disabled"));
            }
            
            if (Input.GetKeyDown(manualScanKey.Value))
            {
                ScanForLobbies();
            }
            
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
                var netMgr = GetGkNetMgr();
                if (netMgr == null)
                {
                    Logger.LogInfo("GkNetMgr not found - waiting for connection...");
                    return;
                }
                
                var isConnected = GetIsConnected(netMgr);
                if (!isConnected)
                {
                    Logger.LogInfo("Not connected to Photon - attempting to connect...");
                    ConnectToPhoton(netMgr);
                    return;
                }
                
                var currentRoom = GetCurrentRoom(netMgr);
                if (currentRoom != null)
                {
                    ReportRoomInfo(currentRoom, netMgr);
                }
                else
                {
                    Logger.LogInfo("No current room - browsing available lobbies...");
                }
                
                if (autoJoinEnabled.Value && currentRoom == null)
                {
                    TryJoinAvailableLobby(netMgr);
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

        bool GetIsConnected(GkNetMgr netMgr)
        {
            var isConnectedProp = netMgr.GetType().GetProperty("IsConnected");
            if (isConnectedProp != null)
            {
                return (bool)isConnectedProp.GetValue(netMgr);
            }
            return false;
        }

        object GetCurrentRoom(GkNetMgr netMgr)
        {
            var currentRoomProp = netMgr.GetType().GetProperty("CurrentRoom");
            if (currentRoomProp != null)
            {
                return currentRoomProp.GetValue(netMgr);
            }
            return null;
        }

        void ReportRoomInfo(object room, GkNetMgr netMgr)
        {
            if (room == null)
            {
                Logger.LogInfo("No room data available");
                return;
            }
            
            var roomName = GetRoomName(room);
            var playerCount = GetRoomPlayerCount(room, netMgr);
            var masterClientId = GetMasterClientId(netMgr);
            
            string lobbyId = roomName + "_" + playerCount + "_" + masterClientId;
            
            if (!seenLobbies.Contains(lobbyId))
            {
                seenLobbies.Add(lobbyId);
                Logger.LogInfo("=== NEW LOBBY DETECTED ===");
                Logger.LogInfo("Room: " + roomName);
                Logger.LogInfo("Players: " + playerCount + "/" + GetMaxPlayers(netMgr));
                Logger.LogInfo("Master Client ID: " + masterClientId);
                
                var track = GetRoomTrack(room);
                var gameMode = GetRoomMode(room);
                if (!string.IsNullOrEmpty(track)) Logger.LogInfo("Track: " + track);
                if (!string.IsNullOrEmpty(gameMode)) Logger.LogInfo("Mode: " + gameMode);
                
                Logger.LogInfo("Status: " + (playerCount >= 2 ? "Open" : "Waiting"));
                Logger.LogInfo("========================");
            }
            else
            {
                Logger.LogInfo("Lobby active: " + roomName + " (" + playerCount + " players)");
            }
        }

        int GetRoomPlayerCount(object room, GkNetMgr netMgr)
        {
            var playersProp = room.GetType().GetProperty("Players");
            if (playersProp != null)
            {
                var players = playersProp.GetValue(room) as ICollection;
                return players?.Count ?? 0;
            }
            return 0;
        }

        int GetMaxPlayers(GkNetMgr netMgr)
        {
            try
            {
                var currentRoomProp = netMgr.GetType().GetProperty("CurrentRoom");
                if (currentRoomProp == null) return 8;
                var room = currentRoomProp.GetValue(netMgr);
                if (room == null) return 8;
                
                var maxPlayersProp = room.GetType().GetProperty("MaxPlayers");
                if (maxPlayersProp != null)
                {
                    return (int)maxPlayersProp.GetValue(room);
                }
                return 8;
            }
            catch { return 8; }
        }

        int GetMasterClientId(GkNetMgr netMgr)
        {
            var masterClientProp = netMgr.GetType().GetProperty("MasterClientRoomId");
            if (masterClientProp != null)
            {
                return (int)masterClientProp.GetValue(netMgr);
            }
            return -1;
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

        void TryJoinAvailableLobby(GkNetMgr netMgr)
        {
            var currentRoom = GetCurrentRoom(netMgr);
            if (currentRoom != null) return;
            
            var stateProp = netMgr.GetType().GetProperty("State");
            if (stateProp != null)
            {
                var state = stateProp.GetValue(netMgr);
                var stateStr = state.ToString();
                if (stateStr.Contains("Connected") || stateStr.Contains("Joined"))
                {
                    Logger.LogInfo("Attempting to join lobby...");
                    var joinRoomMethods = netMgr.GetType().GetMethods(BindingFlags.Public | BindingFlags.Instance);
                    foreach (var method in joinRoomMethods)
                    {
                        if (method.Name.Contains("JoinRoom") || method.Name.Contains("JoinOrCreate"))
                        {
                            Logger.LogInfo("Found join method: " + method.Name);
                            try
                            {
                                var parameters = method.GetParameters();
                                object[] args = new object[parameters.Length];
                                for (int i = 0; i < args.Length; i++)
                                {
                                    args[i] = GetDefaultValue(parameters[i].ParameterType);
                                }
                                method.Invoke(netMgr, args);
                            }
                            catch { }
                        }
                    }
                }
            }
        }

        object GetDefaultValue(System.Type t)
        {
            if (t.IsValueType) return System.Activator.CreateInstance(t);
            return null;
        }

        void ConnectToPhoton(GkNetMgr netMgr)
        {
            var connectMethod = netMgr.GetType().GetMethod("Connect");
            if (connectMethod != null)
            {
                try
                {
                    connectMethod.Invoke(netMgr, new object[] { 0, true });
                }
                catch { }
            }
        }

        void OnDisable()
        {
            harmony?.UnpatchSelf();
        }
    }
}
