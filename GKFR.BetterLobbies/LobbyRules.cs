using System;

namespace GKFR.BetterLobbies
{
    /// <summary>The live rules of the room you are in: player limit, forced engine class, re-rolling the tracks.</summary>
    internal static class LobbyRules
    {
        public const int MinPlayers = 2;
        public const int MaxPlayersCap = 8; // the room screen and the race both have exactly 8 slots

        public static bool InRoom
        {
            get
            {
                try
                {
                    return GkNetMgr.Instance != null && GkNetMgr.Instance.IsConnected && GkNetMgr.Instance.CurrentRoom != null;
                }
                catch
                {
                    return false;
                }
            }
        }

        public static bool IsHost
        {
            get { return InRoom && GkNetMgr.Instance.IsMasterClient; }
        }

        public static int PlayerCount
        {
            get { return InRoom ? GkNetMgr.Instance.Players.Count : 0; }
        }

        public static int ForcedCc
        {
            get
            {
                object value = PhotonBridge.GetRoomProperty(PhotonBridge.CcKey);
                try
                {
                    return value == null ? 0 : Convert.ToInt32(value);
                }
                catch
                {
                    return 0;
                }
            }
        }

        // ---------------------------------------------------------------- Photon callbacks

        public static void BeforeCreateRoom()
        {
            if (Plugin.IsEnabled)
            {
                GkNetMgr.Instance.MaxPlayers = Math.Max(MinPlayers, Math.Min(MaxPlayersCap, Settings.MaxPlayers.Value));
                Plugin.Log.LogInfo("Creating a room for " + GkNetMgr.Instance.MaxPlayers + " players.");
            }
        }

        public static void OnJoined()
        {
            if (!Plugin.IsEnabled)
            {
                return;
            }

            if (IsHost)
            {
                SetMaxPlayers(Settings.MaxPlayers.Value);
                if (Settings.ForcedCc.Value > 0)
                {
                    PhotonBridge.SetRoomProperty(PhotonBridge.CcKey, Settings.ForcedCc.Value);
                }
            }

            SyncFromRoom();
        }

        public static void OnLeft()
        {
            CcBridge.Restore();
            try
            {
                GkNetMgr.Instance.MaxPlayers = MaxPlayersCap; // the value the game itself sets when it connects
            }
            catch
            {
            }
        }

        /// <summary>Applies the engine class the host forced (or gives you your own back when the host does not force one).</summary>
        public static void SyncFromRoom()
        {
            if (!Plugin.IsEnabled || !InRoom)
            {
                return;
            }

            int cc = ForcedCc;
            if (cc > 0)
            {
                if (CcBridge.Force(cc))
                {
                    Plugin.Log.LogInfo("This lobby uses " + cc + "cc.");
                }
            }
            else
            {
                CcBridge.Restore();
            }
        }

        // ---------------------------------------------------------------- host actions

        public static void SetMaxPlayers(int wanted)
        {
            if (!IsHost)
            {
                return;
            }

            int value = Math.Max(MinPlayers, Math.Min(MaxPlayersCap, wanted));
            value = Math.Max(value, PlayerCount); // never below the players already inside
            GkNetMgr.Instance.MaxPlayers = value;
            PhotonBridge.SetRoomMaxPlayers(value);
        }

        public static void SetCc(int cc)
        {
            if (!IsHost)
            {
                return;
            }

            PhotonBridge.SetRoomProperty(PhotonBridge.CcKey, Math.Max(0, cc));
            SyncFromRoom();
        }

        /// <summary>Draws a new set of tracks with the current bans / number of choices. False when there is nothing to re-roll yet.</summary>
        public static bool Reroll(out string message)
        {
            message = "";
            if (!IsHost)
            {
                message = "Only the host can re-roll the tracks.";
                return false;
            }

            if (GkNetMgr.Instance.CurrentRoom.MenuTracks == null)
            {
                message = "Open the track selection screen first: the tracks are drawn when it opens.";
                return false;
            }

            if (global::Singleton<GameConfigurator>.Instance.GameModeType == E_GameModeType.CHAMPIONSHIP)
            {
                message = "Grand Prix lobbies vote between cups, not tracks.";
                return false;
            }

            GkNetMgr.Instance.SetMenuTracks(TrackPlan.Build(), () => { });
            GkNetMgr.Instance.VoteForTrack(GkNetMgr.DEFAULT_TRACK_VOTE); // your own vote pointed at the old tracks
            message = "New tracks drawn. Players who already voted may need to vote again.";
            return true;
        }
    }
}
