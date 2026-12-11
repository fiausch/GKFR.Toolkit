using System;
using System.Collections.Generic;
using Aube;
using ExitGames.Client.Photon;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

public class PhotonPun2NetworkMgr : MonoBehaviourPunCallbacks, IGkNet
{
	private const string PLAYER_PROPERTY_OSPLATFORM = "o";

	private const string PLAYER_PROPERTY_SYNCHRO_POINT = "s";

	private const string PLAYER_PROPERTY_TRACK_VOTE = "t";

	private const string PLAYER_PROPERTY_ONLINE_ID = "i";

	private const string PLAYER_RANK_MULTIPLAYER = "r";

	private const string ROOM_PROPERTY_NETMGR_VIEWID = "nv";

	private const string ROOM_PROPERTY_GAMEMODE_VIEWID = "gv";

	private const string ROOM_PROPERTY_GAMEMODE = "g";

	private const string ROOM_PROPERTY_PLATFORM = "p";

	private const string ROOM_PROPERTY_MENU_TRACKS = "t";

	private const string ROOM_PROPERTY_ROOM_NAME = "n";

	private const string ROOM_PROPERTY_CREATOR_ONLINE_ID = "c";

	private const string ROOM_PROPERTY_FRIEND_SLOTS = "f";

	private const string ROOM_PROPERTY_FREE_FRIEND_SLOTS = "ff";

	private const string ROOM_PROPERTY_XBOX_SESSION_ID = "x";

	private static Hashtable s_tmpHashtable = new Hashtable();

	private List<GkNetMgr.Room> m_rooms = new List<GkNetMgr.Room>();

	private GkNetMgr.Room m_gkNetMgrRoom;

	private PhotonPun2ViewIdPool m_viewIdPool = new PhotonPun2ViewIdPool();

	private string m_environment;

	private bool m_findBestServer;

	public static string ForcedRegion { get; set; }

	public static bool IsJoiningOrCreatingRoom { get; set; }

	public void CleanupAtRaceExit()
	{
		m_viewIdPool.Clear();
	}

	public void Connect(bool findBestServer = false)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected Obj, but got Unknown
		GkNetMgr.Instance.MaxPlayers = 8;
		PhotonNetwork.SendRate = 10;
		PhotonNetwork.SerializationRate = 10;
		m_rooms.Clear();
		PlayerHandle playerHandle = Singleton<GameConfigurator>.Instance.GetPlayerConfig().PlayerHandle;
		m_findBestServer = findBestServer;
		PhotonNetwork.AuthValues = new AuthenticationValues();
		PhotonNetwork.AuthValues.UserId = playerHandle.GetOnlineId().ToLower() + "_steam";
		CheckPrivilegesAndConnect();
	}

	public void CreateRoom(E_GameModeType gameMode, OSPlatform platform, int friendSlots)
	{
		CreatePhotonRoom(GeneratePhotonRoomName(), gameMode, platform, friendSlots, null);
	}

	public void Disconnect()
	{
		PhotonNetwork.Disconnect();
		m_findBestServer = false;
	}

	public void EnableTransfers(bool enable)
	{
		if (!enable)
		{
			PhotonNetwork.SendAllOutgoingCommands();
		}
		PhotonNetwork.IsMessageQueueRunning = enable;
	}

	public void EndSynchronization()
	{
		((MonoBehaviourPun)this).photonView.RPC("RPCEndSynchronization", (RpcTarget)0, Array.Empty<object>());
	}

	public double GetNetworkTime()
	{
		return PhotonNetwork.Time;
	}

	public void GoToRace()
	{
		((MonoBehaviourPun)this).photonView.RPC("RPCGoToRace", (RpcTarget)0, Array.Empty<object>());
	}

	public void GoToResults()
	{
		((MonoBehaviourPun)this).photonView.RPC("RPCGoToResults", (RpcTarget)0, Array.Empty<object>());
	}

	public void JoinRoom(GkNetMgr.Room room)
	{
		IsJoiningOrCreatingRoom = true;
		JoinPhotonRoom(room);
	}

	public void JoinPhotonRoom(GkNetMgr.Room room)
	{
		PhotonNetwork.JoinRoom(room.Id, (string[])null);
	}

	private void OnLeave(bool success)
	{
		GkNetMgr.Instance.OnJoinRoomFailed();
	}

	public void KickPlayer(int playerRoomId)
	{
		if (PhotonNetwork.IsMasterClient && PhotonNetwork.CurrentRoom.Players.ContainsKey(playerRoomId))
		{
			PhotonNetwork.CloseConnection(PhotonNetwork.CurrentRoom.Players[playerRoomId]);
		}
	}

	public void LeaveRoom(Action<bool> success)
	{
		PhotonNetwork.LeaveRoom(true);
		success(obj: true);
	}

	public void OpenRoomToNewPlayers(bool open)
	{
		PhotonNetwork.CurrentRoom.IsOpen = open;
	}

	public void SetRoomFriendSlots(int friendSlots, int freeFriendSlots)
	{
		SetRoomProperty(PhotonNetwork.CurrentRoom, "f", friendSlots);
		SetRoomProperty(PhotonNetwork.CurrentRoom, "ff", freeFriendSlots);
	}

	public void RespawnKart(int driverId)
	{
		((MonoBehaviourPun)this).photonView.RPC("RPCRespawnKart", (RpcTarget)0, new object[1] { driverId });
	}

	public void SendEventTimer(float timer, GkNetMgr.TimerState state)
	{
		((MonoBehaviourPun)this).photonView.RPC("RPCSetEventTimer", (RpcTarget)1, new object[3]
		{
			timer,
			state,
			(float)PhotonNetwork.Time
		});
	}

	public void SendInstantiateDriver(Driver driver, Vector3 position, Quaternion rotation)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		PhotonView component = ((Component)driver).GetComponent<PhotonView>();
		PhotonNetwork.AllocateViewID(component);
		((MonoBehaviourPun)this).photonView.RPC("RPCInstantiateDriver", (RpcTarget)1, new object[5]
		{
			position,
			rotation,
			component.ViewID,
			driver.Id,
			GkNetMgr.Instance.LocalPlayerRoomId
		});
	}

	public void SendBuildDriver(int characterIndex, int kartIndex, string customName, string hatName, int nbStars, int driverId, int localHumanId, bool lockk, bool isAi, bool isLocal, E_AILevel aiLevel, string nickname, Vector3 color, string playerOnlineId, int multiplayerRankScore)
	{
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		((MonoBehaviourPun)this).photonView.RPC("RPCBuildDriver", (RpcTarget)1, new object[16]
		{
			characterIndex,
			kartIndex,
			customName,
			hatName,
			nbStars,
			driverId,
			localHumanId,
			lockk,
			isAi,
			isLocal,
			aiLevel,
			nickname,
			color,
			GkNetMgr.Instance.LocalPlayerRoomId,
			playerOnlineId,
			multiplayerRankScore
		});
	}

	public void SetTrack(int gameModeType, int championshipIndex, int trackIndex, int difficulty)
	{
		((MonoBehaviourPun)this).photonView.RPC("RPCSetTrack", (RpcTarget)0, new object[4] { gameModeType, championshipIndex, trackIndex, difficulty });
	}

	public void SetSynchronizationPoint(GkNetMgr.SynchroPoint point)
	{
		SetPlayerProperty(PhotonNetwork.LocalPlayer, "s", point);
	}

	public void SetMenuTracks(TrackId[] trackIds, Action callback)
	{
		int[] value = TrackIdsToInt(trackIds);
		SetRoomProperty(PhotonNetwork.CurrentRoom, "t", value);
		callback?.Invoke();
	}

	public void VoteForTrack(int menuTracksIndex)
	{
		SetPlayerProperty(PhotonNetwork.LocalPlayer, "t", menuTracksIndex);
	}

	public int AllocateViewId(GameObject obj)
	{
		PhotonView val = obj.GetComponent<PhotonView>();
		if ((Object)(object)val == (Object)null)
		{
			val = obj.AddComponent<PhotonView>();
		}
		PhotonNetwork.AllocateViewID(val);
		return val.ViewID;
	}

	public void AssignViewId(GameObject obj, int viewId, int ownerDriverId)
	{
		PhotonView component = obj.GetComponent<PhotonView>();
		component.ViewID = 0;
		component.ViewID = viewId;
	}

	public int GetViewId(GameObject obj)
	{
		PhotonView component = obj.GetComponent<PhotonView>();
		if ((Object)(object)component == (Object)null)
		{
			return 0;
		}
		return component.ViewID;
	}

	public GameObject GetGameObject(int viewId)
	{
		PhotonView photonView = PhotonNetwork.GetPhotonView(viewId);
		if ((Object)(object)photonView != (Object)null)
		{
			return ((Component)photonView).gameObject;
		}
		return null;
	}

	public bool IsGameObjectMine(GameObject obj)
	{
		return obj.GetComponent<PhotonView>().IsMine;
	}

	public bool IsGameObjectMyCreation(GameObject obj)
	{
		return obj.GetComponent<PhotonView>().CreatorActorNr == PhotonNetwork.LocalPlayer.ActorNumber;
	}

	public int GetOwnerDriverId(GameObject obj)
	{
		return obj.GetComponent<PhotonView>().OwnerActorNr;
	}

	public int AcquireViewId()
	{
		return m_viewIdPool.AcquireViewId();
	}

	public void ReleaseViewId(GameObject obj)
	{
		PhotonView component = obj.GetComponent<PhotonView>();
		if (component.CreatorActorNr == GkNetMgr.Instance.LocalPlayerRoomId)
		{
			m_viewIdPool.ReleaseViewId(component.ViewID);
		}
		PhotonNetwork.LocalCleanPhotonView(component);
		component.ViewID = 0;
	}

	public void TransferOwnership(GameObject obj, int driverId)
	{
		if (GkNetMgr.Instance.IsMasterClient)
		{
			PhotonView[] componentsInChildren = obj.GetComponentsInChildren<PhotonView>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].TransferOwnership(driverId);
			}
		}
	}

	public void LoadLevelFinalization()
	{
	}

	public void Rpc(MonoBehaviour monoBehaviour, string rpcName, RpcTarget target, object[] parameters)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		((Component)monoBehaviour).GetComponent<PhotonView>().RPC(rpcName, target, parameters);
	}

	public void RpcLessImportant(MonoBehaviour monoBehaviour, string rpcName, RpcTarget target, int maxInFifo, object[] parameters)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		Rpc(monoBehaviour, rpcName, target, parameters);
	}

	[PunRPC]
	public void RPCEndSynchronization()
	{
		if (GkNetMgr.Instance.State >= GkNetMgr.ConnectionState.IN_ROOM)
		{
			GkNetMgr.Instance.OnEndSynchronization();
		}
	}

	[PunRPC]
	public void RPCGoToRace()
	{
		if (GkNetMgr.Instance.State >= GkNetMgr.ConnectionState.IN_ROOM)
		{
			GkNetMgr.Instance.OnGoToRace();
		}
	}

	[PunRPC]
	public void RPCGoToResults()
	{
		if (GkNetMgr.Instance.State >= GkNetMgr.ConnectionState.IN_ROOM)
		{
			GkNetMgr.Instance.OnGoToResults();
		}
	}

	[PunRPC]
	public void RPCRespawnKart(int driverId)
	{
		if (GkNetMgr.Instance.State >= GkNetMgr.ConnectionState.IN_ROOM)
		{
			GkNetMgr.Instance.OnRespawnKart(driverId);
		}
	}

	[PunRPC]
	public void RPCSetEventTimer(float timer, GkNetMgr.TimerState state, float networkTime)
	{
		if (GkNetMgr.Instance.State >= GkNetMgr.ConnectionState.IN_ROOM)
		{
			float num = (float)PhotonNetwork.Time;
			if (num == 0f)
			{
				num = networkTime;
			}
			if (num < networkTime)
			{
				num = networkTime;
			}
			GkNetMgr.Instance.OnSetEventTimer(timer - num + networkTime, state);
		}
	}

	[PunRPC]
	public void RPCSetTrack(int gameModeType, int championshipIndex, int trackIndex, int difficulty)
	{
		if (GkNetMgr.Instance.State >= GkNetMgr.ConnectionState.IN_ROOM)
		{
			GkNetMgr.Instance.OnSetTrack(gameModeType, championshipIndex, trackIndex, difficulty);
		}
	}

	[PunRPC]
	public void RPCInstantiateDriver(Vector3 position, Quaternion rotation, int viewId, int driverId, int creatorDriverId)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if (GkNetMgr.Instance.State >= GkNetMgr.ConnectionState.IN_ROOM)
		{
			GkNetMgr.Instance.OnInstantiateDriver(position, rotation, viewId, driverId, creatorDriverId);
		}
	}

	[PunRPC]
	public void RPCBuildDriver(int characterIndex, int kartIndex, string customName, string hatName, int nbStars, int driverId, int localHumanId, bool lockk, bool isAi, bool isLocal, E_AILevel aiLevel, string nickname, Vector3 color, int creatorDriverId, string playerOnlineId, int multiplayerRankScore)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		if (GkNetMgr.Instance.State >= GkNetMgr.ConnectionState.IN_ROOM)
		{
			GkNetMgr.Instance.OnBuildDriver(characterIndex, kartIndex, customName, hatName, nbStars, driverId, localHumanId, lockk, isAi, isLocal, aiLevel, nickname, color, creatorDriverId, playerOnlineId, multiplayerRankScore);
		}
	}

	public override void OnConnected()
	{
	}

	public override void OnDisconnected(DisconnectCause cause)
	{
		if (GkNetMgr.Instance.State == GkNetMgr.ConnectionState.CONNECTING_TO_MASTER_SERVER)
		{
			GkNetMgr.Instance.OnConnectionToMasterServerFailed();
		}
		else
		{
			GkNetMgr.Instance.OnConnectionLost();
		}
	}

	public override void OnCreatedRoom()
	{
		GkNetMgr.Instance.OnCreatedRoom(PhotonNetwork.MasterClient.ActorNumber);
	}

	public override void OnCreateRoomFailed(short returnCode, string message)
	{
		GkNetMgr.Instance.OnCreateRoomFailed();
	}

	public override void OnJoinedLobby()
	{
		InitOwnPlayer();
		GkNetMgr.Instance.OnConnectedToMasterServer();
	}

	public override void OnJoinRoomFailed(short returnCode, string message)
	{
		GkNetMgr.Instance.OnJoinRoomFailed();
	}

	public override void OnLeftLobby()
	{
	}

	public override void OnRegionListReceived(RegionHandler regionHandler)
	{
	}

	public void ClearRoomList()
	{
		m_rooms.Clear();
	}

	public override void OnRoomListUpdate(List<RoomInfo> roomList)
	{
		foreach (RoomInfo room2 in roomList)
		{
			GkNetMgr.Room room = FindRoom(room2.Name);
			if (room2.RemovedFromList)
			{
				m_rooms.Remove(room);
			}
			else if (room == null)
			{
				room = CreateGkNetMgrRoom(room2, mustIgnoreInRoomProperties: true);
				if (room != null)
				{
					m_rooms.Add(room);
				}
			}
			else
			{
				UpdateGkNetMgrRoom(room2, room);
			}
		}
		GkNetMgr.Instance.OnRoomListUpdate(m_rooms);
	}

	public override void OnJoinedRoom()
	{
		GkNetMgr.Room room = CreateGkNetMgrRoom((RoomInfo)(object)PhotonNetwork.CurrentRoom, GkNetMgr.Instance.IsMasterClient);
		if (room == null)
		{
			LeaveRoom(null);
			return;
		}
		m_gkNetMgrRoom = room;
		AddViewToManager(((Component)this).gameObject, "nv");
		AddViewToManager(Singleton<GameManager>.Instance.GameModeObject, "gv");
		List<GkNetMgr.Player> list = new List<GkNetMgr.Player>();
		foreach (KeyValuePair<int, Player> player2 in PhotonNetwork.CurrentRoom.Players)
		{
			Player value = player2.Value;
			GkNetMgr.Player player = CreateGkNetMgrPlayer(value);
			if (player != null)
			{
				list.Add(player);
			}
		}
		GkNetMgr.Instance.OnJoinedRoom(list, room, PhotonNetwork.MasterClient.ActorNumber);
	}

	public override void OnLeftRoom()
	{
		Object.Destroy((Object)(object)((Component)this).GetComponent<PhotonView>());
		Object.Destroy((Object)(object)Singleton<GameManager>.Instance.GameModeObject.GetComponent<PhotonView>());
		if (GkNetMgr.Instance.State > GkNetMgr.ConnectionState.CONNECTED_TO_MASTER_SERVER)
		{
			GkNetMgr.Instance.OnLeftRoom();
		}
	}

	public override void OnMasterClientSwitched(Player newMasterClient)
	{
		GkNetMgr.Instance.OnMasterClientSwitched(newMasterClient.ActorNumber);
	}

	public override void OnPlayerEnteredRoom(Player photonPlayer)
	{
		GkNetMgr.Player player = CreateGkNetMgrPlayer(photonPlayer);
		if (player == null)
		{
			KickPlayer(photonPlayer.ActorNumber);
		}
		else
		{
			GkNetMgr.Instance.OnPlayerEnteredRoom(player);
		}
	}

	public override void OnPlayerLeftRoom(Player photonPlayer)
	{
		GkNetMgr.Instance.OnPlayerLeftRoom(photonPlayer.ActorNumber);
	}

	public override void OnJoinRandomFailed(short returnCode, string message)
	{
	}

	public override void OnConnectedToMaster()
	{
		PhotonNetwork.JoinLobby();
	}

	public override void OnRoomPropertiesUpdate(Hashtable changedProps)
	{
		if (PhotonNetwork.InRoom)
		{
			if (((Dictionary<object, object>)(object)changedProps).ContainsKey((object)"t"))
			{
				int[] trackIds = (int[])changedProps[(object)"t"];
				TrackId[] trackIds2 = TrackIdsToEnum(trackIds);
				GkNetMgr.Instance.OnMenuTrackIdsReceived(trackIds2);
			}
			UpdateGkNetMgrRoom((RoomInfo)(object)PhotonNetwork.CurrentRoom, m_gkNetMgrRoom);
		}
	}

	public override void OnPlayerPropertiesUpdate(Player photonPlayer, Hashtable changedProps)
	{
		if (PhotonNetwork.InRoom)
		{
			if (((Dictionary<object, object>)(object)changedProps).ContainsKey((object)"s"))
			{
				GkNetMgr.SynchroPoint point = (GkNetMgr.SynchroPoint)changedProps[(object)"s"];
				GkNetMgr.Instance.OnSynchronizationPointChanged(photonPlayer.ActorNumber, point);
			}
			if (((Dictionary<object, object>)(object)changedProps).ContainsKey((object)"t"))
			{
				GkNetMgr.Instance.OnTrackVoteReceived(photonPlayer.ActorNumber, (int)photonPlayer.CustomProperties[(object)"t"]);
			}
		}
	}

	public override void OnFriendListUpdate(List<FriendInfo> friendInfoList)
	{
		List<GkNetMgr.Friend> list = new List<GkNetMgr.Friend>(friendInfoList.Count);
		foreach (FriendInfo friendInfo in friendInfoList)
		{
			GkNetMgr.Friend item = new GkNetMgr.Friend(ConvertUserIdToOnlineId(friendInfo.UserId), friendInfo.IsOnline, friendInfo.Room);
			list.Add(item);
		}
		GkNetMgr.Instance.OnFriendListUpdate(list);
	}

	public bool IsBusy()
	{
		return false;
	}

	public void RequestRoomsList()
	{
	}

	public void FindFriends()
	{
		PhotonNetwork.FindFriends(GetFriendsUserIdList());
	}

	private void ConnectIfPrivilegesOk(BasePlayerHandle.UserAccountErrorType userAccess)
	{
		if (userAccess == BasePlayerHandle.UserAccountErrorType.None)
		{
			PhotonNetwork.PhotonServerSettings.AppSettings.FixedRegion = ForcedRegion;
			if (!PhotonNetwork.ConnectUsingSettings())
			{
				GkNetMgr.Instance.OnConnectionToMasterServerFailed();
			}
			else
			{
				PhotonNetwork.GameVersion = 0.ToString();
			}
		}
		else
		{
			GkNetMgr.Instance.OnConnectionFailedErrorAlreadyShown();
		}
		ForcedRegion = "";
	}

	private void CreatePhotonRoom(string roomName, E_GameModeType gameMode, OSPlatform platform, int friendSlots, string xboxSessionId)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected Obj, but got Unknown
		RoomOptions val = new RoomOptions();
		val.CustomRoomProperties = new Hashtable();
		((Dictionary<object, object>)(object)val.CustomRoomProperties).Add((object)"g", (object)gameMode);
		((Dictionary<object, object>)(object)val.CustomRoomProperties).Add((object)"p", (object)platform);
		((Dictionary<object, object>)(object)val.CustomRoomProperties).Add((object)"n", (object)PhotonNetwork.LocalPlayer.NickName);
		((Dictionary<object, object>)(object)val.CustomRoomProperties).Add((object)"c", PhotonNetwork.LocalPlayer.CustomProperties[(object)"i"]);
		((Dictionary<object, object>)(object)val.CustomRoomProperties).Add((object)"f", (object)friendSlots);
		((Dictionary<object, object>)(object)val.CustomRoomProperties).Add((object)"ff", (object)friendSlots);
		val.CustomRoomPropertiesForLobby = new string[6] { "g", "p", "n", "c", "f", "ff" };
		val.IsOpen = true;
		val.IsVisible = true;
		val.MaxPlayers = (byte)GkNetMgr.Instance.MaxPlayers;
		val.PlayerTtl = 0;
		val.PublishUserId = true;
		val.SuppressRoomEvents = false;
		val.CleanupCacheOnLeave = false;
		if (!PhotonNetwork.CreateRoom(roomName, val, (TypedLobby)null, (string[])null))
		{
			GkNetMgr.Instance.OnCreateRoomFailed();
		}
		else
		{
			IsJoiningOrCreatingRoom = true;
		}
	}

	private string GeneratePhotonRoomName()
	{
		string text = GamePreferences.NetRoomId.Value;
		if (text == "")
		{
			text = new Random().Next().ToString();
		}
		return text;
	}

	private void CheckPrivilegesAndConnect()
	{
		Singleton<GameConfigurator>.Instance.GetPlayerConfig().PlayerHandle.CheckUserPrivileges(ConnectIfPrivilegesOk, (BasePlayerHandle.UserPrivileges)3);
	}

	private void AddViewToManager(GameObject manager, string roomProperty)
	{
		PhotonView val = manager.GetComponent<PhotonView>();
		if ((Object)(object)val == (Object)null)
		{
			val = manager.AddComponent<PhotonView>();
		}
		else
		{
			PhotonNetwork.LocalCleanPhotonView(val);
			val.ViewID = 0;
		}
		if (GkNetMgr.Instance.IsMasterClient)
		{
			PhotonNetwork.AllocateViewID(val);
			SetRoomProperty(PhotonNetwork.CurrentRoom, roomProperty, val.ViewID);
		}
		else
		{
			val.ViewID = (int)((RoomInfo)PhotonNetwork.CurrentRoom).CustomProperties[(object)roomProperty];
		}
	}

	private void InitOwnPlayer()
	{
		if (!m_findBestServer)
		{
			if (Singleton<GameConfigurator>.Instance.GetPlayerConfig().MultiplayerRankScore == 0)
			{
				GkLeaderboardManager.GetMultiplayerRank(PostPonedInitOwnPlayer);
				return;
			}
			SetPlayerData(Singleton<GameConfigurator>.Instance.GetPlayerConfig().PlayerHandle.Nickname, Singleton<GameConfigurator>.Instance.GetPlayerConfig().PlayerHandle.GetOnlineId(), GkUtils.GetOSPlatform(), Singleton<GameConfigurator>.Instance.GetPlayerConfig().MultiplayerRankScore);
			SetSynchronizationPoint(GkNetMgr.SynchroPoint.NONE);
			VoteForTrack(255);
		}
	}

	private void PostPonedInitOwnPlayer(int rank, bool isSuccess)
	{
		if (!isSuccess)
		{
			Log.Error("Couldn't reach leaderboard during startup");
		}
		Singleton<GameConfigurator>.Instance.GetPlayerConfig().MultiplayerRankScore = rank;
		SetPlayerData(Singleton<GameConfigurator>.Instance.GetPlayerConfig().PlayerHandle.Nickname, Singleton<GameConfigurator>.Instance.GetPlayerConfig().PlayerHandle.GetOnlineId(), GkUtils.GetOSPlatform(), Singleton<GameConfigurator>.Instance.GetPlayerConfig().MultiplayerRankScore);
		SetSynchronizationPoint(GkNetMgr.SynchroPoint.NONE);
		VoteForTrack(255);
	}

	private void SetPlayerData(string name, string onlineId, OSPlatform osPlatform, int rank)
	{
		PhotonNetwork.LocalPlayer.NickName = (string.IsNullOrEmpty(name) ? "Test Player" : name);
		SetPlayerProperty(PhotonNetwork.LocalPlayer, "o", osPlatform);
		SetPlayerProperty(PhotonNetwork.LocalPlayer, "i", onlineId);
		SetPlayerProperty(PhotonNetwork.LocalPlayer, "r", rank);
	}

	private GkNetMgr.Player CreateGkNetMgrPlayer(Player photonPlayer)
	{
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		if (photonPlayer.CustomProperties == null || !((Dictionary<object, object>)(object)photonPlayer.CustomProperties).ContainsKey((object)"o") || !((Dictionary<object, object>)(object)photonPlayer.CustomProperties).ContainsKey((object)"s") || !((Dictionary<object, object>)(object)photonPlayer.CustomProperties).ContainsKey((object)"t") || !((Dictionary<object, object>)(object)photonPlayer.CustomProperties).ContainsKey((object)"i") || !((Dictionary<object, object>)(object)photonPlayer.CustomProperties).ContainsKey((object)"r"))
		{
			if (PhotonNetwork.IsMasterClient)
			{
				PhotonNetwork.CloseConnection(photonPlayer);
			}
			return null;
		}
		return new GkNetMgr.Player(photonPlayer.ActorNumber, photonPlayer.UserId, photonPlayer.NickName, (string)photonPlayer.CustomProperties[(object)"i"], Color.gray, (OSPlatform)photonPlayer.CustomProperties[(object)"o"], (GkNetMgr.SynchroPoint)photonPlayer.CustomProperties[(object)"s"], photonPlayer.IsLocal, (int)photonPlayer.CustomProperties[(object)"t"], (int)photonPlayer.CustomProperties[(object)"r"]);
	}

	private GkNetMgr.Room CreateGkNetMgrRoom(RoomInfo photonRoom, bool mustIgnoreInRoomProperties = false)
	{
		if (photonRoom.CustomProperties == null || (!mustIgnoreInRoomProperties && !((Dictionary<object, object>)(object)photonRoom.CustomProperties).ContainsKey((object)"nv")) || (!mustIgnoreInRoomProperties && !((Dictionary<object, object>)(object)photonRoom.CustomProperties).ContainsKey((object)"gv")) || !((Dictionary<object, object>)(object)photonRoom.CustomProperties).ContainsKey((object)"g") || !((Dictionary<object, object>)(object)photonRoom.CustomProperties).ContainsKey((object)"p") || !((Dictionary<object, object>)(object)photonRoom.CustomProperties).ContainsKey((object)"n") || !((Dictionary<object, object>)(object)photonRoom.CustomProperties).ContainsKey((object)"c") || !((Dictionary<object, object>)(object)photonRoom.CustomProperties).ContainsKey((object)"f") || !((Dictionary<object, object>)(object)photonRoom.CustomProperties).ContainsKey((object)"ff"))
		{
			if (photonRoom.CustomProperties != null)
			{
				if (!mustIgnoreInRoomProperties)
				{
					((Dictionary<object, object>)(object)photonRoom.CustomProperties).ContainsKey((object)"nv");
				}
				if (!mustIgnoreInRoomProperties)
				{
					((Dictionary<object, object>)(object)photonRoom.CustomProperties).ContainsKey((object)"gv");
				}
				((Dictionary<object, object>)(object)photonRoom.CustomProperties).ContainsKey((object)"g");
				((Dictionary<object, object>)(object)photonRoom.CustomProperties).ContainsKey((object)"p");
				((Dictionary<object, object>)(object)photonRoom.CustomProperties).ContainsKey((object)"n");
				((Dictionary<object, object>)(object)photonRoom.CustomProperties).ContainsKey((object)"c");
				((Dictionary<object, object>)(object)photonRoom.CustomProperties).ContainsKey((object)"f");
				((Dictionary<object, object>)(object)photonRoom.CustomProperties).ContainsKey((object)"ff");
			}
			return null;
		}
		E_GameModeType gameModeType = (E_GameModeType)photonRoom.CustomProperties[(object)"g"];
		OSPlatform platform = (OSPlatform)photonRoom.CustomProperties[(object)"p"];
		TrackId[] trackIds = (TrackId[])photonRoom.CustomProperties[(object)"t"];
		string name = (string)photonRoom.CustomProperties[(object)"n"];
		string creatorOnlineId = (string)photonRoom.CustomProperties[(object)"c"];
		int friendSlots = (int)photonRoom.CustomProperties[(object)"f"];
		int freeFriendSlots = (int)photonRoom.CustomProperties[(object)"ff"];
		string nativeRoomId = null;
		return new GkNetMgr.Room(photonRoom.Name, name, gameModeType, photonRoom.IsOpen, photonRoom.PlayerCount, platform, trackIds, creatorOnlineId, friendSlots, freeFriendSlots, nativeRoomId);
	}

	private void UpdateGkNetMgrRoom(RoomInfo photonRoom, GkNetMgr.Room room)
	{
		room.IsOpen = photonRoom.IsOpen;
		room.NbPlayers = photonRoom.PlayerCount;
		room.FreeFriendSlots = (int)photonRoom.CustomProperties[(object)"ff"];
	}

	private GkNetMgr.Room FindRoom(string name)
	{
		for (int i = 0; i < m_rooms.Count; i++)
		{
			if (m_rooms[i].Id == name)
			{
				return m_rooms[i];
			}
		}
		return null;
	}

	private void SetPlayerProperty(Player player, string key, object value)
	{
		((Dictionary<object, object>)(object)s_tmpHashtable).Clear();
		((Dictionary<object, object>)(object)s_tmpHashtable).Add((object)key, value);
		player.SetCustomProperties(s_tmpHashtable, (Hashtable)null, (WebFlags)null);
	}

	private void SetRoomProperty(Room room, string key, object value)
	{
		((Dictionary<object, object>)(object)s_tmpHashtable).Clear();
		((Dictionary<object, object>)(object)s_tmpHashtable).Add((object)key, value);
		room.SetCustomProperties(s_tmpHashtable, (Hashtable)null, (WebFlags)null);
	}

	private int[] TrackIdsToInt(TrackId[] trackIds)
	{
		int[] array = new int[trackIds.Length];
		for (int i = 0; i < trackIds.Length; i++)
		{
			array[i] = (int)trackIds[i];
		}
		return array;
	}

	private TrackId[] TrackIdsToEnum(int[] trackIds)
	{
		TrackId[] array = new TrackId[trackIds.Length];
		for (int i = 0; i < trackIds.Length; i++)
		{
			array[i] = (TrackId)trackIds[i];
		}
		return array;
	}

	private string[] GetFriendsUserIdList()
	{
		string[] friendsIDList = Aube.Singleton<FriendManager>.Instance.GetFriendsIDList();
		if (friendsIDList == null)
		{
			return null;
		}
		friendsIDList = (string[])friendsIDList.Clone();
		InitUserIdEnvironment();
		for (int i = 0; i < friendsIDList.Length; i++)
		{
			friendsIDList[i] = friendsIDList[i].ToLower() + m_environment;
		}
		return friendsIDList;
	}

	private string ConvertUserIdToOnlineId(string userId)
	{
		InitUserIdEnvironment();
		return userId.Substring(0, userId.Length - m_environment.Length).ToUpperInvariant();
	}

	private void InitUserIdEnvironment()
	{
		if (m_environment == null)
		{
			PlayerHandle player = Aube.Singleton<PlayerManager>.Instance.GetPlayer<PlayerHandle>(Singleton<GameConfigurator>.Instance.GetPlayerConfig().PlayerId);
			m_environment = PhotonNetwork.LocalPlayer.UserId.Substring(player.GetOnlineId().Length);
		}
	}

	static PhotonPun2NetworkMgr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Expected Obj, but got Unknown
	}
}
