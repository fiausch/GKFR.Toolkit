using UnityEngine;

public class MenuHDMultiplayerRoom : AbstractMenuHD
{
	[SerializeField]
	private RectTransform m_playersRoot;

	[SerializeField]
	private RectTransform m_rootTrackSelection;

	[SerializeField]
	private RectTransform m_rootKartSelection;

	[SerializeField]
	private MultiplayerRoomPlayer m_playerPrefab;

	[SerializeField]
	private MenuHDPlayerRank m_playerRank;

	private MultiplayerRoomPlayer[] m_players = new MultiplayerRoomPlayer[8];

	private bool m_needToInitializePlayers;

	protected override bool RegisterNetworkEvents { get; }

	private bool IsMenuActive => ((Component)this).gameObject.activeInHierarchy;

	public override void Init(int playerId, Camera cam)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		base.Init(playerId, cam);
		for (int i = 0; i < m_players.Length; i++)
		{
			m_players[i] = Object.Instantiate<MultiplayerRoomPlayer>(m_playerPrefab, (Transform)(object)m_playersRoot);
			m_players[i].Index = i;
			m_players[i].SetBackgroundColor(Color.black);
			SetPlayerAsAi(m_players[i]);
		}
		MenuManager.RegisterOnChangeMenu(OnChangeMenu, value: true);
		GkNetMgr.Instance.RegisterEventListener(OnNetworkEvent, register: true);
	}

	public override void Enter(bool useLastSelection)
	{
		GkNetMgr.Instance.RegisterRoomPlayersListener(OnRoomEvent, register: true);
		if (m_needToInitializePlayers)
		{
			InitializePlayers();
		}
		if (GkNetMgr.Instance.Network == GkNetMgr.NetworkType.PHOTON_CLOUD)
		{
			((Component)m_playerRank).gameObject.SetActive(true);
			m_playerRank.Initialize();
		}
		else
		{
			((Component)m_playerRank).gameObject.SetActive(false);
		}
	}

	public override void Exit()
	{
		GkNetMgr.Instance.RegisterRoomPlayersListener(OnRoomEvent, register: false);
		((Component)this).gameObject.SetActive(false);
	}

	protected override void OnNetworkEvent(GkNetMgr.Event evt)
	{
		switch (evt)
		{
		case GkNetMgr.Event.ROOM_JOINED:
			if (IsMenuActive)
			{
				InitializePlayers();
			}
			else
			{
				m_needToInitializePlayers = true;
			}
			break;
		case GkNetMgr.Event.OTHER_PLAYER_ENTERED_ROOM:
		case GkNetMgr.Event.OTHER_PLAYER_LEFT_ROOM:
			if (!IsMenuActive)
			{
				m_needToInitializePlayers = true;
			}
			break;
		case GkNetMgr.Event.MUST_EXIT_RESULTS:
			RefreshPlayersMultiplayerRankScore();
			break;
		}
	}

	private void InitializePlayers()
	{
		m_needToInitializePlayers = false;
		bool isConnected = GkNetMgr.Instance.IsConnected;
		((Component)this).gameObject.SetActive(isConnected);
		if (!isConnected)
		{
			return;
		}
		for (int i = 0; i < m_players.Length; i++)
		{
			SetPlayerAsAi(m_players[i]);
		}
		foreach (GkNetMgr.Player value in GkNetMgr.Instance.Players.Values)
		{
			AddNetPlayer(value);
		}
	}

	private void OnRoomEvent(int playerId, bool isEntering)
	{
		if (isEntering)
		{
			AddNetPlayer(GkNetMgr.Instance.Players[playerId]);
		}
		else
		{
			RemoveNetPlayer(playerId);
		}
	}

	private MultiplayerRoomPlayer FindFirstPlayerWithRoomUserId(int roomUserId)
	{
		for (int i = 0; i < m_players.Length; i++)
		{
			if (m_players[i].RoomUserId == roomUserId)
			{
				return m_players[i];
			}
		}
		return null;
	}

	private void AddNetPlayer(GkNetMgr.Player netPlayer)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		MultiplayerRoomPlayer multiplayerRoomPlayer = FindFirstPlayerWithRoomUserId(-1);
		multiplayerRoomPlayer.Player = netPlayer;
		multiplayerRoomPlayer.RoomUserId = netPlayer.RoomUserId;
		multiplayerRoomPlayer.PlayerUniqueId = netPlayer.OnlineId;
		multiplayerRoomPlayer.SetNickname(netPlayer.NickName);
		multiplayerRoomPlayer.SetBackgroundColor(netPlayer.Color);
		multiplayerRoomPlayer.SetMultiplayerRankIconEnable(GkNetMgr.Instance.Network != GkNetMgr.NetworkType.NINTENDO_SWITCH_LOCAL_WIRELESS);
	}

	private void RemoveNetPlayer(int roomUserId)
	{
		MultiplayerRoomPlayer playerAsAi = FindFirstPlayerWithRoomUserId(roomUserId);
		SetPlayerAsAi(playerAsAi);
	}

	private void SetPlayerAsAi(MultiplayerRoomPlayer player)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		player.Player = null;
		player.RoomUserId = -1;
		player.SetNickname(Localization.instance.Get("MENU_AI") + " " + (player.Index + 1));
		player.SetBackgroundColor(Color.black);
		player.SetMultiplayerRankIconEnable(enable: false);
	}

	private void OnChangeMenu(PAGE page)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		if (page == PAGE.TRACKSELECTION_MENU)
		{
			((Transform)m_playersRoot).SetParent((Transform)(object)m_rootTrackSelection);
		}
		else
		{
			((Transform)m_playersRoot).SetParent((Transform)(object)m_rootKartSelection);
		}
		m_playersRoot.offsetMax = Vector2.zero;
		m_playersRoot.offsetMin = Vector2.zero;
	}

	public void RefreshPlayersMultiplayerRankScore()
	{
		MultiplayerRoomPlayer[] players = m_players;
		foreach (MultiplayerRoomPlayer multiplayerRoomPlayer in players)
		{
			if ((Object)(object)multiplayerRoomPlayer != (Object)null && multiplayerRoomPlayer.Player != null && !string.IsNullOrEmpty(multiplayerRoomPlayer.PlayerUniqueId))
			{
				multiplayerRoomPlayer.SetMultiplayerRankIconEnable(!string.IsNullOrEmpty(multiplayerRoomPlayer.Player.OnlineId));
			}
		}
	}
}
