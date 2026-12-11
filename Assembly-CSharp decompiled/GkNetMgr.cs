using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using Aube;
using Aube.Relays;
using Photon.Pun;
using UnityEngine;

public class GkNetMgr : MonoBehaviour
{
	public class Player
	{
		public int RoomUserId { get; set; }

		public string GlobalUserId { get; set; }

		public string OnlineId { get; set; }

		public string NickName { get; set; }

		public Color Color
		{
			[CompilerGenerated]
			get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return field;
			}
			[CompilerGenerated]
			set
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				field = value;
			}
		}

		public OSPlatform Platform { get; set; }

		public SynchroPoint SynchroPoint { get; set; }

		public bool IsLocal { get; set; }

		public int TrackVote { get; set; }

		public int MultiplayerRankScore { get; set; }

		public Player(int roomUserId, string globalUserId, string nickName, string onlineId, Color color, OSPlatform platform, SynchroPoint synchroPoint, bool isLocal, int trackVote, int multiRankScore)
		{
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			RoomUserId = roomUserId;
			GlobalUserId = globalUserId;
			NickName = nickName;
			OnlineId = onlineId;
			Color = color;
			Platform = platform;
			SynchroPoint = synchroPoint;
			IsLocal = isLocal;
			TrackVote = trackVote;
			MultiplayerRankScore = multiRankScore;
		}
	}

	public class Room
	{
		public string Id { get; set; }

		public string Name { get; set; }

		public E_GameModeType GameModeType { get; set; }

		public bool IsOpen { get; set; }

		public int NbPlayers { get; set; }

		public OSPlatform Platform { get; set; }

		public TrackId[] MenuTracks { get; set; }

		public string CreatorOnlineId { get; set; }

		public int FriendSlots { get; set; }

		public int FreeFriendSlots { get; set; }

		public string NativeRoomId { get; set; }

		public Room(string id, string name, E_GameModeType gameModeType, bool isOpen, int nbPlayers, OSPlatform platform, TrackId[] trackIds, string creatorOnlineId, int friendSlots, int freeFriendSlots, string nativeRoomId)
		{
			Id = id;
			Name = name;
			GameModeType = gameModeType;
			IsOpen = isOpen;
			NbPlayers = nbPlayers;
			Platform = platform;
			MenuTracks = trackIds;
			CreatorOnlineId = creatorOnlineId;
			FriendSlots = friendSlots;
			FreeFriendSlots = freeFriendSlots;
			NativeRoomId = nativeRoomId;
		}

		public bool IsJoinable(bool checkFriendship)
		{
			if (!IsOpen)
			{
				return false;
			}
			if (NbPlayers == Instance.MaxPlayers)
			{
				return false;
			}
			if (NbPlayers + FreeFriendSlots < Instance.MaxPlayers)
			{
				return true;
			}
			if (checkFriendship && Instance.Network != NetworkType.NINTENDO_SWITCH_LOCAL_WIRELESS && Instance.IsFriend(CreatorOnlineId))
			{
				return true;
			}
			return false;
		}

		public override string ToString()
		{
			return string.Concat(new object[18]
			{
				Id,
				"/",
				Name,
				" (",
				IsOpen ? "open" : "closed",
				", ",
				GameModeType,
				", ",
				NbPlayers,
				" players, creator: ",
				CreatorOnlineId,
				", friend slots: ",
				FriendSlots,
				", FreeFriendSlots: ",
				FreeFriendSlots,
				", NativeRoomId: ",
				NativeRoomId,
				")"
			});
		}
	}

	public class Friend
	{
		public string OnlineId { get; protected internal set; }

		public bool IsOnline { get; protected internal set; }

		public string Room { get; protected internal set; }

		public bool IsInRoom
		{
			get
			{
				if (IsOnline)
				{
					return !string.IsNullOrEmpty(Room);
				}
				return false;
			}
		}

		public Friend(string onlineId, bool isOnline, string room)
		{
			OnlineId = onlineId;
			IsOnline = isOnline;
			Room = room;
		}

		public override string ToString()
		{
			string onlineId = OnlineId;
			object? arg;
			if (IsOnline)
			{
				arg = (IsInRoom ? ("in room " + Room) : "on master");
			}
			else
			{
				arg = "offline";
			}
			return $"{onlineId} is {arg}";
		}
	}

	public enum ConnectionState
	{
		DISCONNECTED,
		CONNECTING_TO_MASTER_SERVER,
		CONNECTED_TO_MASTER_SERVER,
		CREATING_ROOM,
		JOINING_ROOM,
		LEAVING_ROOM,
		IN_ROOM
	}

	public enum Event
	{
		CONNECTION_LOST,
		CONNECTION_FAILED,
		CONNECTION_SUCCEEDED,
		DISCONNECTION_SUCCEEDED,
		ROOM_LIST_UPDATED,
		ROOM_CREATION_FAILED,
		ROOM_JOINED,
		ROOM_ENTRY_FAILED,
		OTHER_PLAYER_ENTERED_ROOM,
		OTHER_PLAYER_LEFT_ROOM,
		TRACKS_SELECTION_UPDATED,
		PLAYER_TRACK_VOTE_UPDATED,
		SYNCHRO_POINT_UPDATED,
		MUST_GO_TO_RACE,
		MUST_GO_TO_RESULTS,
		MUST_EXIT_RESULTS,
		FRIEND_LIST_UPDATED,
		MUST_EXIT_PODIUM,
		MASTER_CLIENT_SWITCHED,
		CONNECTION_FAILED_ERROR_ALREADY_SHOWN
	}

	public enum SynchroPoint
	{
		NONE,
		READY_TO_GO,
		REACHED_TRACK_PRESENTATION,
		READY_TO_INSTANTIATE_DRIVERS,
		BONUS_EFFECTS_LOADED,
		RESULTS_RECEIVED
	}

	public enum NetworkType
	{
		PHOTON_CLOUD,
		NINTENDO_SWITCH_LOCAL_WIRELESS
	}

	public enum TimerState
	{
		NONE,
		TRACK_KART_SELECTION,
		END_OF_RACE,
		RESULTS,
		PODIUM
	}

	private struct ObjectToInstantiate
	{
		public Object Prefab { get; set; }

		public Vector3 Position
		{
			[CompilerGenerated]
			get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return field;
			}
			[CompilerGenerated]
			set
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				field = value;
			}
		}

		public Quaternion Rotation
		{
			[CompilerGenerated]
			get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return field;
			}
			[CompilerGenerated]
			set
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				field = value;
			}
		}

		public int ViewId { get; set; }

		public int DriverId { get; set; }

		public int CreatorDriverId { get; set; }

		public ObjectToInstantiate(Object prefab, Vector3 position, Quaternion rotation, int viewId, int driverId, int creatorDriverId)
		{
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			Prefab = prefab;
			Position = position;
			Rotation = rotation;
			ViewId = viewId;
			DriverId = driverId;
			CreatorDriverId = creatorDriverId;
		}
	}

	public const int ProtocolVersion = 0;

	public const int DEFAULT_TRACK_VOTE = 255;

	private static GkNetMgr s_this;

	private IGkNet m_subNetMgr;

	private Dictionary<int, Player> m_players = new Dictionary<int, Player>();

	private Room m_currentRoom;

	private List<Room> m_lobbyRooms = new List<Room>();

	private List<Friend> m_friendList = new List<Friend>();

	private Relay<int, bool> m_roomPlayersChangedRelay = new Relay<int, bool>();

	private Relay<ConnectionState> m_connectionStateChangedRelay = new Relay<ConnectionState>();

	private Relay<Event> m_eventRelay = new Relay<Event>();

	private Relay<SynchroPoint> m_synchronizationRelay = new Relay<SynchroPoint>();

	private SynchroPoint m_currentSynchroPoint;

	private float m_synchroPointWaitTimer;

	private Dictionary<int, GkNetView> m_views = new Dictionary<int, GkNetView>();

	private bool m_askedForDisconnect;

	private float m_eventTimer;

	private TimerState m_eventTimerState;

	private List<ObjectToInstantiate> m_objectsToInstantiate = new List<ObjectToInstantiate>();

	private List<PlayerBuilder.BuildConfig> m_buildConfigs = new List<PlayerBuilder.BuildConfig>();

	private bool m_isDisconnectOrKickDone;

	[SerializeField]
	private float m_trackKartSelectionTimeout = 60f;

	[SerializeField]
	private float m_endRaceTimeout = 10f;

	[SerializeField]
	private float m_resultsTimeout = 10f;

	[SerializeField]
	private float m_podiumTimeout = 10f;

	[SerializeField]
	private float m_maxWaitTimeAtSynchroPoint = 30f;

	public static GkNetMgr Instance
	{
		get
		{
			if ((Object)(object)s_this == (Object)null)
			{
				s_this = Object.FindObjectOfType<GkNetMgr>();
			}
			return s_this;
		}
	}

	public bool IsConnected => State != ConnectionState.DISCONNECTED;

	public bool IsDisconnected => State == ConnectionState.DISCONNECTED;

	public bool IsDisconnectedOrMasterClient
	{
		get
		{
			if (State != ConnectionState.DISCONNECTED)
			{
				return IsMasterClient;
			}
			return true;
		}
	}

	public ConnectionState State { get; private set; }

	public bool IsMasterClient { get; private set; }

	public int MaxPlayers { get; set; } = -1;

	public Dictionary<int, Player> Players => m_players;

	public int LocalPlayerRoomId { get; private set; }

	public int MasterClientRoomId { get; private set; } = -1;

	public Room CurrentRoom => m_currentRoom;

	public List<Room> RoomsList => m_lobbyRooms;

	public List<Friend> FriendList => m_friendList;

	public bool TrackChoiceReceived { get; private set; }

	public float Timer => m_eventTimer;

	public float MaxWaitTimeAtSynchroPoint => m_maxWaitTimeAtSynchroPoint;

	public float BackInTimeDelay => GamePreferences.NetBackInTimeDelay.Value;

	public NetworkType Network { get; set; }

	public bool IsBusy
	{
		get
		{
			if (m_subNetMgr != null)
			{
				return m_subNetMgr.IsBusy();
			}
			return true;
		}
	}

	private bool WaitingSynchronization { get; set; }

	public void CleanupAtRaceExit()
	{
		if (IsConnected)
		{
			m_subNetMgr.CleanupAtRaceExit();
		}
	}

	public void Connect(NetworkType networkType, bool findBestServer = false)
	{
		if (State == ConnectionState.DISCONNECTED)
		{
			m_isDisconnectOrKickDone = false;
			Network = networkType;
			InitializeSubNetMgr(networkType);
			if (m_subNetMgr == null)
			{
				DispatchEvent(Event.CONNECTION_FAILED);
				return;
			}
			m_objectsToInstantiate.Clear();
			SetState(ConnectionState.CONNECTING_TO_MASTER_SERVER);
			m_subNetMgr.Connect(findBestServer);
		}
	}

	public void CreateRoom(E_GameModeType gameMode, int friendSlots)
	{
		if (State == ConnectionState.CONNECTED_TO_MASTER_SERVER)
		{
			if (friendSlots > 0)
			{
				InitLocalPlayerFriendList(sendEvent: false);
			}
			SetState(ConnectionState.CREATING_ROOM);
			m_subNetMgr.CreateRoom(gameMode, GkUtils.GetOSPlatform(), friendSlots);
		}
	}

	public List<Room> GetFriendsRooms()
	{
		List<Room> list = new List<Room>();
		foreach (Room rooms in RoomsList)
		{
			foreach (Friend friend in FriendList)
			{
				if (rooms.Id == friend.Room)
				{
					rooms.Name = Aube.Singleton<FriendManager>.Instance.GetNicknameFromId(friend.OnlineId);
					list.Add(rooms);
					break;
				}
			}
		}
		return list;
	}

	public double GetNetworkTime()
	{
		if (m_subNetMgr == null)
		{
			return Time.time;
		}
		return m_subNetMgr.GetNetworkTime();
	}

	public void Disconnect()
	{
		if (IsConnected)
		{
			m_askedForDisconnect = true;
			m_subNetMgr.Disconnect();
		}
	}

	public void EnableTransfers(bool enable)
	{
		if (IsConnected)
		{
			m_subNetMgr.EnableTransfers(enable);
		}
	}

	private GkNetView GetView(int viewId)
	{
		m_views.TryGetValue(viewId, out var value);
		return value;
	}

	public bool CheckForDisconnectOrKickAfterLoading(bool isInMenu)
	{
		if (Singleton<GameConfigurator>.Instance.IsNetworkGame)
		{
			if (Instance.IsDisconnected)
			{
				HandleDisconnectOrKick(Event.CONNECTION_LOST, isInMenu);
				return true;
			}
			if (Instance.CurrentRoom == null)
			{
				HandleDisconnectOrKick(Event.CONNECTION_SUCCEEDED, isInMenu);
				return true;
			}
		}
		return false;
	}

	public void HandleDisconnectOrKick(Event evt, bool isInMenu)
	{
		if (!m_isDisconnectOrKickDone)
		{
			m_isDisconnectOrKickDone = true;
			PAGE pAGE;
			string key;
			if (evt == Event.CONNECTION_LOST || evt != Event.CONNECTION_SUCCEEDED)
			{
				pAGE = PAGE.GAMETYPE_MENU;
				key = "MENU_POPUP_ERROR_FAIL_CONNECTION";
			}
			else
			{
				pAGE = PAGE.MULTIPLAYER_MAIN;
				key = "POPUP_KICKED_OUT_OF_ROOM";
			}
			PopupManager.OpenPopup(Localization.instance.Get(key), PopupHD.POPUP_TYPE.ERROR, PopupHD.POPUP_PRIORITY.NETWORK);
			LoadingManager.MustWait(mustWait: false);
			if (isInMenu)
			{
				MenuManager.OrderPreviousMenu(pAGE);
			}
			else
			{
				MenuManager.GoToMenuFromRace(pAGE);
			}
		}
	}

	public void JoinRoom(Room room)
	{
		m_isDisconnectOrKickDone = false;
		SetState(ConnectionState.JOINING_ROOM);
		m_subNetMgr.JoinRoom(room);
	}

	public void KickPlayer(int playerRoomId)
	{
		m_subNetMgr.KickPlayer(playerRoomId);
		OnPlayerLeftRoom(playerRoomId);
	}

	public void LeaveRoom(Action<bool> callback)
	{
		SetState(ConnectionState.LEAVING_ROOM);
		m_subNetMgr.LeaveRoom(callback);
	}

	public void LoadLevelPreparation()
	{
		if (IsConnected)
		{
			EnableTransfers(enable: false);
			ClearObjectsToInstantiate();
		}
	}

	public void LoadLevelFinalization()
	{
		if (IsConnected)
		{
			EnableTransfers(enable: true);
			m_subNetMgr.LoadLevelFinalization();
		}
	}

	public void OpenRoomToNewPlayers(bool open)
	{
		if (IsMasterClient)
		{
			m_subNetMgr.OpenRoomToNewPlayers(open);
			m_currentRoom.IsOpen = open;
		}
	}

	public void RegisterRoomPlayersListener(Action<int, bool> callback, bool register)
	{
		m_roomPlayersChangedRelay.RegisterListener(callback, register);
	}

	public void RegisterConnectionStateListener(Action<ConnectionState> callback, bool register)
	{
		m_connectionStateChangedRelay.RegisterListener(callback, register);
	}

	public void RegisterEventListener(Action<Event> callback, bool register)
	{
		m_eventRelay.RegisterListener(callback, register);
	}

	public void RegisterSynchronizationEndedListener(Action<SynchroPoint> callback, bool register)
	{
		m_synchronizationRelay.RegisterListener(callback, register);
	}

	public void GoToRace()
	{
		OpenRoomToNewPlayers(open: false);
		CountVotes(out var championshipIndex, out var trackIndex);
		Singleton<GameConfigurator>.Instance.Difficulty = GamePreferences.NetAiDifficulty.Value;
		SetTrack((int)Singleton<GameConfigurator>.Instance.GameModeType, championshipIndex, trackIndex, (int)Singleton<GameConfigurator>.Instance.Difficulty);
		m_subNetMgr.GoToRace();
	}

	public void GoToResults()
	{
		m_subNetMgr.GoToResults();
	}

	public Driver InstantiateDriver(int driverId, Vector3 position, Quaternion rotation)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		Object val = Object.Instantiate(PlayerGameEntities.PlayerObject, position, rotation);
		Object obj = ((val is GameObject) ? val : null);
		InitNetSyncMethod((GameObject)(object)obj);
		Driver component = ((GameObject)obj).GetComponent<Driver>();
		component.Id = driverId;
		m_subNetMgr.SendInstantiateDriver(component, position, rotation);
		return component;
	}

	public void BuildDriver(int characterIndex, int kartIndex, string customName, string hatName, int nbStars, int driverId, int localHumanId, bool lockk, bool isAi, bool isLocal, E_AILevel aiLevel, string nickname, Vector3 color, string playerOnlineId, int multiplayerRankScore)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		((Component)Singleton<GameManager>.Instance.GameMode.Drivers[driverId]).GetComponent<PlayerBuilder>().Build(characterIndex, kartIndex, customName, hatName, nbStars, driverId, localHumanId, lockk, isAi, isLocal: true, aiLevel, nickname, color, playerOnlineId);
		m_subNetMgr.SendBuildDriver(characterIndex, kartIndex, customName, hatName, nbStars, driverId, -2, lockk, isAi, isLocal: false, aiLevel, nickname, color, playerOnlineId, multiplayerRankScore);
	}

	public void RespawnKart(int driverId)
	{
		m_subNetMgr.RespawnKart(driverId);
	}

	public void SetTrack(int gameModeType, int championshipIndex, int trackIndex, int difficulty)
	{
		m_subNetMgr.SetTrack(gameModeType, championshipIndex, trackIndex, difficulty);
	}

	public void SetMenuTracks(TrackId[] trackIds, Action callback)
	{
		m_subNetMgr.SetMenuTracks(trackIds, callback);
	}

	public void VoteForTrack(int menuTracksIndex)
	{
		if (m_players.ContainsKey(LocalPlayerRoomId))
		{
			m_players[LocalPlayerRoomId].TrackVote = menuTracksIndex;
		}
		m_subNetMgr.VoteForTrack(menuTracksIndex);
	}

	public void StartSynchronization(SynchroPoint point)
	{
		if (IsConnected)
		{
			_ = WaitingSynchronization;
			if (m_currentRoom != null)
			{
				SetSynchronizationPoint(point);
			}
		}
	}

	public void CancelSynchronization()
	{
		if (IsConnected)
		{
			SetSynchronizationPoint(SynchroPoint.NONE);
		}
	}

	public void SetSynchronizationPoint(SynchroPoint point)
	{
		WaitingSynchronization = point != SynchroPoint.NONE;
		m_currentSynchroPoint = point;
		ResetSynchroPointTimer();
		m_subNetMgr.SetSynchronizationPoint(point);
	}

	public void StartTimer(TimerState state)
	{
		if (IsMasterClient && (state != m_eventTimerState || !(m_eventTimer > 0f)) && (state == m_eventTimerState || !(m_eventTimer > 0f)))
		{
			m_eventTimerState = state;
			switch (state)
			{
			case TimerState.TRACK_KART_SELECTION:
				m_eventTimer = m_trackKartSelectionTimeout;
				break;
			case TimerState.END_OF_RACE:
				m_eventTimer = m_endRaceTimeout;
				break;
			case TimerState.RESULTS:
				m_eventTimer = m_resultsTimeout;
				break;
			case TimerState.PODIUM:
				m_eventTimer = m_podiumTimeout;
				break;
			}
			if (m_players.Count > 1)
			{
				SendEventTimer();
			}
		}
	}

	public void StopTimer()
	{
		m_eventTimerState = TimerState.NONE;
		m_eventTimer = 0f;
	}

	public static void InitNetSyncMethod(GameObject obj)
	{
		GkNetTransformSync gkNetTransformSync = obj.GetComponent<GkNetTransformSync>();
		if (Instance.IsConnected && GamePreferences.NetNewSync.Value)
		{
			if ((Object)(object)gkNetTransformSync == (Object)null)
			{
				gkNetTransformSync = obj.AddComponent<GkNetTransformSync>();
				PhotonView component = obj.GetComponent<PhotonView>();
				PhotonTransformView component2 = obj.GetComponent<PhotonTransformView>();
				PhotonRigidbodyView component3 = obj.GetComponent<PhotonRigidbodyView>();
				bool flag = false;
				if ((Object)(object)component2 != (Object)null)
				{
					if (((Behaviour)component2).enabled && component.ObservedComponents.Remove((Component)(object)component2))
					{
						gkNetTransformSync.SetComponentToSynchronize(GkNetTransformSync.ComponentToSynchronize.TRANSFORM);
						flag = true;
					}
					((Behaviour)component2).enabled = false;
				}
				if ((Object)(object)component3 != (Object)null)
				{
					if (((Behaviour)component3).enabled && component.ObservedComponents.Remove((Component)(object)component3))
					{
						gkNetTransformSync.SetComponentToSynchronize(GkNetTransformSync.ComponentToSynchronize.RIGIDBODY);
						flag = true;
					}
					((Behaviour)component3).enabled = false;
				}
				if (!flag)
				{
					if (!((Object)(object)obj.GetComponent<MagicBonusEntity>() == (Object)null))
					{
					}
				}
				else
				{
					component.ObservedComponents.Add((Component)(object)gkNetTransformSync);
				}
			}
			((Behaviour)gkNetTransformSync).enabled = true;
		}
		else if (Instance.IsDisconnected && (Object)(object)gkNetTransformSync != (Object)null)
		{
			((Behaviour)gkNetTransformSync).enabled = false;
		}
	}

	public void EnablePositionSynchro(MonoBehaviour monoBehaviour, bool enable)
	{
		GkNetTransformSync component = ((Component)monoBehaviour).GetComponent<GkNetTransformSync>();
		if (Object.op_Implicit((Object)(object)component) && (IsConnected || !enable))
		{
			((Behaviour)component).enabled = enable;
		}
	}

	public void RegisterPositionUpdateOnce(MonoBehaviour monoBehaviour, Action callback)
	{
		GkNetTransformSync component = ((Component)monoBehaviour).GetComponent<GkNetTransformSync>();
		if (Object.op_Implicit((Object)(object)component))
		{
			component.RegisterPositionUpdateOnce(callback);
		}
	}

	public void RefreshViewComponents(GameObject obj)
	{
		if ((Object)(object)obj != (Object)null)
		{
			GkNetView component = obj.GetComponent<GkNetView>();
			if ((Object)(object)component != (Object)null)
			{
				component.RefreshComponentsCache();
			}
		}
	}

	public void InstantiateNewSceneGameObjects()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		foreach (ObjectToInstantiate item in m_objectsToInstantiate)
		{
			Object val = Object.Instantiate(item.Prefab, item.Position, item.Rotation);
			GameObject val2 = (GameObject)(object)((val is GameObject) ? val : null);
			m_subNetMgr.AssignViewId(val2, item.ViewId, item.CreatorDriverId);
			Driver component = val2.GetComponent<Driver>();
			if ((Object)(object)component != (Object)null)
			{
				val2.SetActive(false);
				component.Id = item.DriverId;
				Singleton<GameManager>.Instance.GameMode.AddDriver(component);
			}
			InitNetSyncMethod(val2);
		}
	}

	public int AllocateViewId(GameObject obj)
	{
		return m_subNetMgr.AllocateViewId(obj);
	}

	public void AssignViewId(GameObject obj, int viewId, int ownerDriverId)
	{
		if (IsConnected)
		{
			m_subNetMgr.AssignViewId(obj, viewId, ownerDriverId);
		}
	}

	public int GetViewId(GameObject obj)
	{
		if (IsConnected)
		{
			return m_subNetMgr.GetViewId(obj);
		}
		return 0;
	}

	public GameObject GetGameObject(int viewId)
	{
		return m_subNetMgr.GetGameObject(viewId);
	}

	public bool IsGameObjectMine(GameObject obj)
	{
		if (IsDisconnected)
		{
			return true;
		}
		return m_subNetMgr.IsGameObjectMine(obj);
	}

	public bool IsGameObjectMyCreation(GameObject obj)
	{
		return m_subNetMgr.IsGameObjectMyCreation(obj);
	}

	public int GetOwnerDriverId(GameObject obj)
	{
		return m_subNetMgr.GetOwnerDriverId(obj);
	}

	public int AcquireViewId()
	{
		return m_subNetMgr.AcquireViewId();
	}

	public void ReleaseViewId(GameObject obj)
	{
		if (Instance.IsConnected)
		{
			m_subNetMgr.ReleaseViewId(obj);
		}
	}

	public void TransferOwnership(GameObject obj, int driverId)
	{
		if (IsConnected)
		{
			m_subNetMgr.TransferOwnership(obj, driverId);
		}
	}

	public void Rpc(MonoBehaviour monoBehaviour, string rpcName, RpcTarget target, params object[] parameters)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		m_subNetMgr.Rpc(monoBehaviour, rpcName, target, parameters);
	}

	public void RpcLessImportant(MonoBehaviour monoBehaviour, string rpcName, RpcTarget target, int maxInFifo, params object[] parameters)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		m_subNetMgr.RpcLessImportant(monoBehaviour, rpcName, target, maxInFifo, parameters);
	}

	public void FindFriends()
	{
		InitLocalPlayerFriendList(sendEvent: true);
	}

	public void ForceTeleport(GameObject obj)
	{
		GkNetTransformSync component = obj.GetComponent<GkNetTransformSync>();
		if ((Object)(object)component != (Object)null)
		{
			component.ForceTeleport();
		}
	}

	public void OnConnectedToMasterServer()
	{
		m_lobbyRooms.Clear();
		SetState(ConnectionState.CONNECTED_TO_MASTER_SERVER);
		DispatchEvent(Event.CONNECTION_SUCCEEDED);
	}

	public void OnConnectionToMasterServerFailed()
	{
		SetState(ConnectionState.DISCONNECTED);
		DispatchEvent(Event.CONNECTION_FAILED);
	}

	public void OnConnectionFailedErrorAlreadyShown()
	{
		SetState(ConnectionState.DISCONNECTED);
		DispatchEvent(Event.CONNECTION_FAILED_ERROR_ALREADY_SHOWN);
	}

	public void OnConnectionLost()
	{
		if (!IsDisconnected)
		{
			StopTimer();
			SetState(ConnectionState.DISCONNECTED);
			if (m_askedForDisconnect)
			{
				m_askedForDisconnect = false;
				DispatchEvent(Event.DISCONNECTION_SUCCEEDED);
			}
			else
			{
				DispatchEvent(Event.CONNECTION_LOST);
			}
		}
	}

	public void OnCreatedRoom(int masterClientId)
	{
		IsMasterClient = true;
		LocalPlayerRoomId = masterClientId;
	}

	public void OnCreateRoomFailed()
	{
		SetState(ConnectionState.CONNECTED_TO_MASTER_SERVER);
		DispatchEvent(Event.ROOM_CREATION_FAILED);
	}

	public void OnEndSynchronization()
	{
		SynchroPoint currentSynchroPoint = m_currentSynchroPoint;
		SetSynchronizationPoint(SynchroPoint.NONE);
		m_synchronizationRelay.Dispatch(currentSynchroPoint);
	}

	public void OnGoToRace()
	{
		StopTimer();
		TrackChoiceReceived = false;
		m_currentRoom.MenuTracks = null;
		DispatchEvent(Event.MUST_GO_TO_RACE);
		ResetVotes();
	}

	public void OnGoToResults()
	{
		StopTimer();
		DispatchEvent(Event.MUST_GO_TO_RESULTS);
	}

	public void OnJoinedRoom(List<Player> players, Room room, int masterClientId)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		StopTimer();
		if (room == null || (room.GameModeType != E_GameModeType.SINGLE && room.GameModeType != E_GameModeType.CHAMPIONSHIP))
		{
			LeaveRoom(null);
			return;
		}
		m_players.Clear();
		foreach (Player player in players)
		{
			player.Color = UIColors.OnlinePlayers[m_players.Count];
			m_players.Add(player.RoomUserId, player);
			if (player.IsLocal)
			{
				LocalPlayerRoomId = player.RoomUserId;
			}
		}
		m_currentRoom = room;
		MasterClientRoomId = masterClientId;
		SetState(ConnectionState.IN_ROOM);
		DispatchEvent(Event.ROOM_JOINED);
	}

	public void OnLeftRoom()
	{
		StopTimer();
		m_currentRoom = null;
	}

	public void OnJoinRoomFailed()
	{
		SetState(ConnectionState.CONNECTED_TO_MASTER_SERVER);
		DispatchEvent(Event.ROOM_ENTRY_FAILED);
	}

	public void OnMasterClientSwitched(int newMasterClientRoomId)
	{
		IsMasterClient = newMasterClientRoomId == LocalPlayerRoomId;
		_ = IsMasterClient;
		MasterClientRoomId = newMasterClientRoomId;
		DispatchEvent(Event.MASTER_CLIENT_SWITCHED);
	}

	public void OnPlayerEnteredRoom(Player player)
	{
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		if (!m_currentRoom.IsOpen)
		{
			KickPlayer(player.RoomUserId);
			return;
		}
		int num = MaxPlayers - m_players.Count;
		if (num == 0)
		{
			KickPlayer(player.RoomUserId);
			return;
		}
		if (m_currentRoom.FreeFriendSlots > 0 && IsMasterClient)
		{
			if (IsFriend(player.OnlineId))
			{
				m_currentRoom.FreeFriendSlots--;
				m_subNetMgr.SetRoomFriendSlots(m_currentRoom.FriendSlots, m_currentRoom.FreeFriendSlots);
			}
			else if (num - m_currentRoom.FreeFriendSlots == 0)
			{
				KickPlayer(player.RoomUserId);
				return;
			}
		}
		if (m_players.ContainsKey(player.RoomUserId))
		{
			m_players.Remove(player.RoomUserId);
			m_roomPlayersChangedRelay.Dispatch(player.RoomUserId, u: false);
			DispatchEvent(Event.OTHER_PLAYER_LEFT_ROOM);
		}
		player.Color = GetEnteredPlayerColor();
		m_players.Add(player.RoomUserId, player);
		m_roomPlayersChangedRelay.Dispatch(player.RoomUserId, u: true);
		DispatchEvent(Event.OTHER_PLAYER_ENTERED_ROOM);
		if (IsMasterClient)
		{
			SendEventTimer();
		}
	}

	public void OnPlayerLeftRoom(int playerId)
	{
		if (m_players == null || !m_players.ContainsKey(playerId))
		{
			return;
		}
		if (IsMasterClient)
		{
			if (m_players[playerId].OnlineId == m_currentRoom.CreatorOnlineId)
			{
				m_currentRoom.FriendSlots = 0;
				m_currentRoom.FreeFriendSlots = 0;
				m_subNetMgr.SetRoomFriendSlots(0, 0);
			}
			else if (m_currentRoom.FreeFriendSlots < m_currentRoom.FriendSlots && IsFriend(m_players[playerId].OnlineId))
			{
				int num = 0;
				foreach (Player value2 in m_players.Values)
				{
					if (IsFriend(value2.OnlineId))
					{
						num++;
					}
				}
				if (num <= m_currentRoom.FriendSlots)
				{
					m_currentRoom.FreeFriendSlots++;
					m_subNetMgr.SetRoomFriendSlots(m_currentRoom.FriendSlots, m_currentRoom.FreeFriendSlots);
				}
			}
		}
		m_players.Remove(playerId);
		PlayerData value = null;
		Singleton<GameConfigurator>.Instance.PlayerDataList.TryGetValue(playerId, out value);
		if (value != null)
		{
			value.IsConnected = false;
		}
		m_roomPlayersChangedRelay.Dispatch(playerId, u: false);
		DispatchEvent(Event.OTHER_PLAYER_LEFT_ROOM);
		CheckEndSynchronization();
	}

	public void OnRespawnKart(int driverId)
	{
		Driver driver = Singleton<GameManager>.Instance.GameMode.Drivers[driverId];
		driver.Kart.DoRespawn();
		GkNetTransformSync component = ((Component)driver).GetComponent<GkNetTransformSync>();
		if ((Object)(object)component != (Object)null)
		{
			component.ForceTeleport();
		}
	}

	public void ClearRoomList()
	{
		if (m_subNetMgr is PhotonPun2NetworkMgr)
		{
			m_lobbyRooms.Clear();
			(m_subNetMgr as PhotonPun2NetworkMgr).ClearRoomList();
		}
	}

	public void removeRoom(Room roomToremove)
	{
		m_lobbyRooms.Remove(roomToremove);
	}

	public void OnRoomListUpdate(List<Room> rooms)
	{
		m_lobbyRooms.Clear();
		m_lobbyRooms.AddRange(rooms);
		if (!GamePreferences.NetCrossPlatform.Value)
		{
			for (int i = 0; i < m_lobbyRooms.Count; i++)
			{
				if (m_lobbyRooms[i].Platform != GkUtils.GetOSPlatform())
				{
					m_lobbyRooms.RemoveAt(i);
					i--;
				}
			}
		}
		if (GamePreferences.NetRoomId.Value != "" && m_subNetMgr is PhotonPun2NetworkMgr)
		{
			for (int j = 0; j < m_lobbyRooms.Count; j++)
			{
				if (m_lobbyRooms[j].Id != GamePreferences.NetRoomId.Value)
				{
					m_lobbyRooms.RemoveAt(j);
					j--;
				}
			}
		}
		DispatchEvent(Event.ROOM_LIST_UPDATED);
	}

	public void OnFriendListUpdate(List<Friend> friendList)
	{
		m_friendList = friendList;
		DispatchEvent(Event.FRIEND_LIST_UPDATED);
	}

	public void OnSetEventTimer(float timer, TimerState state)
	{
		if (m_eventTimerState != TimerState.NONE && m_eventTimerState != state)
		{
			HandleTimer(forceEnd: true);
		}
		if (timer <= 0f)
		{
			timer = 0.01f;
		}
		m_eventTimer = timer;
		m_eventTimerState = state;
	}

	public void OnSetTrack(int gameModeType, int championshipIndex, int trackIndex, int difficulty)
	{
		Singleton<GameConfigurator>.Instance.CurrentTrackIndex = trackIndex;
		Singleton<GameConfigurator>.Instance.GameModeType = (E_GameModeType)gameModeType;
		Singleton<GameConfigurator>.Instance.Difficulty = (Difficulty)difficulty;
		Singleton<GameConfigurator>.Instance.SetChampionshipData(_WithPass: false, championshipIndex);
		Singleton<GameConfigurator>.Instance.StartScene = Singleton<GameConfigurator>.Instance.ChampionShipData.Tracks[trackIndex];
		TrackChoiceReceived = true;
	}

	public void OnMenuTrackIdsReceived(TrackId[] trackIds)
	{
		m_currentRoom.MenuTracks = trackIds;
		DispatchEvent(Event.TRACKS_SELECTION_UPDATED);
	}

	public void OnSynchronizationPointChanged(int playerRoomId, SynchroPoint point)
	{
		if (m_players[playerRoomId].SynchroPoint != point)
		{
			m_players[playerRoomId].SynchroPoint = point;
			DispatchEvent(Event.SYNCHRO_POINT_UPDATED);
			CheckEndSynchronization();
		}
	}

	public void OnTrackVoteReceived(int playerRoomId, int menuTracksIndex)
	{
		m_players[playerRoomId].TrackVote = menuTracksIndex;
		DispatchEvent(Event.PLAYER_TRACK_VOTE_UPDATED);
	}

	public void OnInstantiateDriver(Vector3 position, Quaternion rotation, int viewId, int driverId, int creatorDriverId)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		m_objectsToInstantiate.Add(new ObjectToInstantiate(PlayerGameEntities.PlayerObject, position, rotation, viewId, driverId, creatorDriverId));
	}

	public void OnBuildDriver(int characterIndex, int kartIndex, string customName, string hatName, int nbStars, int driverId, int localHumanId, bool lockk, bool isAi, bool isLocal, E_AILevel aiLevel, string nickname, Vector3 color, int creatorDriverId, string playerOnlineId, int multiplayerRankScore)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		m_buildConfigs.Add(new PlayerBuilder.BuildConfig(characterIndex, kartIndex, customName, hatName, nbStars, driverId, localHumanId, lockk, isAi, isLocal, aiLevel, nickname, color, creatorDriverId, playerOnlineId));
	}

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	public static void LogFunc(params object[] values)
	{
		StackTrace stackTrace = new StackTrace();
		ParameterInfo[] parameters = stackTrace.GetFrame(1).GetMethod().GetParameters();
		StringBuilder stringBuilder = new StringBuilder(100);
		stringBuilder.Append(stackTrace.GetFrame(1).GetMethod().DeclaringType.FullName);
		stringBuilder.Append(".");
		stringBuilder.Append(stackTrace.GetFrame(1).GetMethod().Name);
		stringBuilder.Append("(");
		for (int i = 0; i < parameters.Length; i++)
		{
			ParameterInfo parameterInfo = parameters[i];
			stringBuilder.Append(parameterInfo.Name);
			stringBuilder.Append(" = ");
			stringBuilder.Append((i < values.Length) ? values[i] : "***");
			if (i < parameters.Length - 1)
			{
				stringBuilder.Append(", ");
			}
		}
		stringBuilder.Append(")");
	}

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	public static void LogNotImplemented()
	{
		StackTrace stackTrace = new StackTrace();
		StringBuilder stringBuilder = new StringBuilder(100);
		stringBuilder.Append(stackTrace.GetFrame(1).GetMethod().DeclaringType.FullName);
		stringBuilder.Append(".");
		stringBuilder.Append(stackTrace.GetFrame(1).GetMethod().Name);
		stringBuilder.Append("() is not implemented.");
	}

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	public static void LogInfo(string msg)
	{
	}

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	public static void LogWarning(string msg)
	{
		Log.Warning("[" + DateTime.UtcNow.ToString() + "] " + msg, LogTag.Net);
	}

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	public static void LogError(string msg)
	{
		Log.Error("[" + DateTime.UtcNow.ToString() + "] " + msg, LogTag.Net);
	}

	public int GetReceivedBuildConfigsCount()
	{
		return m_buildConfigs.Count;
	}

	public void DeleteDriverConfigsFromDriverId(int creatorDriverId)
	{
		for (int i = 0; i < m_buildConfigs.Count; i++)
		{
			if (m_buildConfigs[i].CreatorDriverId == creatorDriverId)
			{
				m_buildConfigs.RemoveAt(i);
				i--;
			}
		}
		DeleteObjectsToInstantiateFromDriverId(creatorDriverId);
	}

	public void BuildDriversFromStoredConfig()
	{
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		foreach (PlayerBuilder.BuildConfig buildConfig in m_buildConfigs)
		{
			((Component)Singleton<GameManager>.Instance.GameMode.Drivers[buildConfig.DriverId]).GetComponent<PlayerBuilder>().Build(buildConfig.CharacterIndex, buildConfig.KartIndex, buildConfig.CustomName, buildConfig.HatName, buildConfig.NbStars, buildConfig.DriverId, buildConfig.LocalHumanId, buildConfig.Lock, buildConfig.IsAi, buildConfig.IsLocal, buildConfig.AiLevel, buildConfig.Nickname, buildConfig.Color, buildConfig.PlayerOnlineId);
		}
		m_buildConfigs.Clear();
	}

	public void KickPlayersThatHaveNotSentTheirBuildConfig()
	{
		List<int> list = new List<int>();
		foreach (Player value in m_players.Values)
		{
			if (value.RoomUserId == MasterClientRoomId)
			{
				continue;
			}
			bool flag = false;
			foreach (PlayerBuilder.BuildConfig buildConfig in m_buildConfigs)
			{
				if (buildConfig.CreatorDriverId == value.RoomUserId)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				list.Add(value.RoomUserId);
			}
		}
		foreach (int item in list)
		{
			KickPlayer(item);
		}
	}

	public void RequestRoomsList()
	{
		m_subNetMgr.RequestRoomsList();
	}

	public void SendEventTimer()
	{
		if (IsMasterClient)
		{
			m_subNetMgr.SendEventTimer(m_eventTimer, m_eventTimerState);
		}
	}

	private void InitializeSubNetMgr(NetworkType networkType)
	{
		if (networkType == NetworkType.PHOTON_CLOUD)
		{
			m_subNetMgr = ((Component)this).GetComponent<PhotonPun2NetworkMgr>();
			if (m_subNetMgr == null)
			{
				m_subNetMgr = ((Component)this).gameObject.AddComponent<PhotonPun2NetworkMgr>();
			}
			IGkNet subNetMgr = m_subNetMgr;
			((Behaviour)((subNetMgr is MonoBehaviour) ? subNetMgr : null)).enabled = true;
		}
	}

	private void ClearObjectsToInstantiate()
	{
		m_objectsToInstantiate.Clear();
	}

	private void DeleteObjectsToInstantiateFromDriverId(int creatorDriverId)
	{
		for (int i = 0; i < m_objectsToInstantiate.Count; i++)
		{
			if (m_objectsToInstantiate[i].CreatorDriverId == creatorDriverId)
			{
				m_objectsToInstantiate.RemoveAt(i);
				i--;
			}
		}
	}

	private void Update()
	{
		if (IsConnected)
		{
			HandleTimer(forceEnd: false);
			HandleSlowPlayers();
		}
	}

	private void HandleTimer(bool forceEnd)
	{
		if (IsMasterClient)
		{
			if (m_players.Count < 2 && m_eventTimer > 0f && m_eventTimerState == TimerState.TRACK_KART_SELECTION)
			{
				m_eventTimer = 0f;
			}
			if (m_players.Count >= 2 && m_eventTimer == 0f && m_eventTimerState != TimerState.NONE)
			{
				StartTimer(m_eventTimerState);
			}
		}
		if (!(m_eventTimer > 0f))
		{
			return;
		}
		if (GamePreferences.NetTimers.Value)
		{
			int num = (int)m_eventTimer;
			m_eventTimer -= Time.deltaTime;
			_ = (int)m_eventTimer;
		}
		if (!((m_eventTimer <= 0f) | forceEnd))
		{
			return;
		}
		TimerState eventTimerState = m_eventTimerState;
		StopTimer();
		switch (eventTimerState)
		{
		case TimerState.TRACK_KART_SELECTION:
			if (IsMasterClient)
			{
				GoToRace();
			}
			break;
		case TimerState.END_OF_RACE:
			if (IsMasterClient)
			{
				GoToResults();
			}
			break;
		case TimerState.RESULTS:
			DispatchEvent(Event.MUST_EXIT_RESULTS);
			break;
		case TimerState.PODIUM:
			m_eventRelay.Dispatch(Event.MUST_EXIT_PODIUM);
			break;
		}
	}

	private void HandleSlowPlayers()
	{
		if (!IsMasterClient || !WaitingSynchronization || (m_currentSynchroPoint != SynchroPoint.RESULTS_RECEIVED && m_currentSynchroPoint != SynchroPoint.READY_TO_INSTANTIATE_DRIVERS && m_currentSynchroPoint != SynchroPoint.BONUS_EFFECTS_LOADED))
		{
			return;
		}
		_ = (int)m_synchroPointWaitTimer;
		m_synchroPointWaitTimer -= Time.deltaTime;
		_ = (int)m_synchroPointWaitTimer;
		if (!(m_synchroPointWaitTimer <= 0f))
		{
			return;
		}
		List<int> list = new List<int>();
		foreach (Player value in m_players.Values)
		{
			if (value.SynchroPoint != m_currentSynchroPoint)
			{
				list.Add(value.RoomUserId);
			}
		}
		foreach (int item in list)
		{
			KickPlayer(item);
		}
		ResetSynchroPointTimer();
	}

	private void ResetSynchroPointTimer()
	{
		m_synchroPointWaitTimer = m_maxWaitTimeAtSynchroPoint;
	}

	private void CountVotes(out int championshipIndex, out int trackIndex)
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (Player value in m_players.Values)
		{
			if (value.TrackVote != 255)
			{
				if (dictionary.ContainsKey(value.TrackVote))
				{
					dictionary[value.TrackVote]++;
				}
				else
				{
					dictionary.Add(value.TrackVote, 1);
				}
			}
		}
		int num = 0;
		int num2 = 255;
		foreach (KeyValuePair<int, int> item in dictionary)
		{
			if (num < item.Value || (num == item.Value && Random.Range(0, 2) == 0))
			{
				num = item.Value;
				num2 = item.Key;
			}
		}
		if (num2 == 255)
		{
			num2 = m_currentRoom.MenuTracks.Length - 1;
		}
		GkUtils.GetChampionshipAndTrackFromTrackId(m_currentRoom.MenuTracks[num2], out championshipIndex, out trackIndex);
	}

	private void ResetVotes()
	{
		foreach (Player value in m_players.Values)
		{
			value.TrackVote = 255;
		}
	}

	private void CheckEndSynchronization()
	{
		if (!IsMasterClient || m_currentSynchroPoint == SynchroPoint.NONE)
		{
			return;
		}
		int num = 0;
		foreach (KeyValuePair<int, Player> player in m_players)
		{
			if (player.Value.SynchroPoint == m_currentSynchroPoint)
			{
				num++;
			}
		}
		if (num == m_players.Count)
		{
			m_subNetMgr.EndSynchronization();
		}
	}

	private void DispatchEvent(Event evt)
	{
		m_eventRelay.Dispatch(evt);
	}

	private void SetState(ConnectionState state)
	{
		State = state;
		if (state == ConnectionState.DISCONNECTED && m_subNetMgr != null)
		{
			IGkNet subNetMgr = m_subNetMgr;
			((Behaviour)((subNetMgr is MonoBehaviour) ? subNetMgr : null)).enabled = false;
			m_subNetMgr = null;
		}
		if (State <= ConnectionState.CONNECTED_TO_MASTER_SERVER)
		{
			IsMasterClient = false;
		}
		if (State < ConnectionState.IN_ROOM)
		{
			WaitingSynchronization = false;
			m_currentSynchroPoint = SynchroPoint.NONE;
			LocalPlayerRoomId = 0;
			m_currentRoom = null;
			m_buildConfigs.Clear();
			m_players.Clear();
		}
		m_connectionStateChangedRelay.Dispatch(state);
	}

	private Color GetEnteredPlayerColor()
	{
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		for (int i = 0; i < UIColors.OnlinePlayers.Length; i++)
		{
			flag = true;
			foreach (Player value in m_players.Values)
			{
				if (value.Color == UIColors.OnlinePlayers[i])
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				return UIColors.OnlinePlayers[i];
			}
		}
		return Color.white;
	}

	private void InitLocalPlayerFriendList(bool sendEvent)
	{
		if ((Object)(object)Aube.Singleton<FriendManager>.Instance != (Object)null)
		{
			Action<bool> callback = (sendEvent ? new Action<bool>(OnFriendManagerFriendListUpdated) : null);
			Aube.Singleton<FriendManager>.Instance.InitFriendList(Singleton<GameConfigurator>.Instance.GetPlayerConfig().PlayerId, callback);
		}
	}

	private void OnFriendManagerFriendListUpdated(bool success)
	{
		if (success)
		{
			m_subNetMgr.FindFriends();
		}
	}

	private bool IsFriend(string onlineId)
	{
		if ((Object)(object)Aube.Singleton<FriendManager>.Instance != (Object)null && !string.IsNullOrEmpty(onlineId))
		{
			string[] friendsIDList = Aube.Singleton<FriendManager>.Instance.GetFriendsIDList();
			if (friendsIDList != null)
			{
				string[] array = friendsIDList;
				foreach (string text in array)
				{
					if (onlineId == text)
					{
						return true;
					}
				}
			}
		}
		return false;
	}
}
