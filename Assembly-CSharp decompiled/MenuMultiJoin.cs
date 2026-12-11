using System.Collections.Generic;
using Aube;
using UnityEngine;

public class MenuMultiJoin : AbstractMenu
{
	public GameObject m_oScrollPanel;

	public GameObject m_oButtonServerTemplate;

	public float m_fAutoRefreshDelay = 3f;

	public GameObject NoGame;

	private string sServerName;

	private E_GameModeType m_gameModeType;

	private int serverId = -1;

	public GameObject ScrollAndSort;

	private GameObject m_oGrid;

	private ServerSort m_eSort;

	private LobbyFilter m_eFilter;

	private string m_sNameFilter;

	public UITexturePattern LANFilterTP;

	public UITexturePattern NameFilterTP;

	private bool m_bReverseSort;

	private Dictionary<int, BtnServer> m_oButtonServerList = new Dictionary<int, BtnServer>();

	public float m_fTimerConnection;

	private float m_fSpeedScroll;

	private float m_fTimeScroll = 0.3f;

	public string NameFilter
	{
		get
		{
			return m_sNameFilter;
		}
		set
		{
			m_sNameFilter = value;
			GameFilter = LobbyFilter.Player;
		}
	}

	public LobbyFilter GameFilter
	{
		get
		{
			return m_eFilter;
		}
		set
		{
			if (m_eFilter != value)
			{
				LANFilterTP.ChangeTexture((value == LobbyFilter.LAN) ? 1 : 0);
				NameFilterTP.ChangeTexture((value == LobbyFilter.Player) ? 1 : 0);
				m_eFilter = value;
			}
		}
	}

	public override void Awake()
	{
		base.Awake();
		m_oGrid = ((Component)m_oScrollPanel.transform.GetChild(0)).gameObject;
		m_eSort = ServerSort.Name;
	}

	public override void OnEnter()
	{
		base.OnEnter();
		if ((Object)(object)ScrollAndSort != (Object)null)
		{
			ScrollAndSort.SetActive(false);
		}
		serverId = -1;
		m_eSort = ServerSort.Name;
		UpdateRoomList();
	}

	public override void OnExit()
	{
		RemoveAllRoomButtons();
		base.OnExit();
	}

	public override void Update()
	{
		float deltaTime = Time.deltaTime;
		m_fTimeScroll -= deltaTime;
		if ((Object)(object)m_oScrollPanel != (Object)null && m_fSpeedScroll != 0f && m_fTimeScroll < 0f)
		{
			m_fTimeScroll = 0.1f;
			UIDraggablePanel component = m_oScrollPanel.GetComponent<UIDraggablePanel>();
			if (Object.op_Implicit((Object)(object)component))
			{
				component.Scroll(m_fSpeedScroll);
			}
		}
	}

	private void UpdateRoomList()
	{
		RemoveAllRoomButtons();
		if (GkNetMgr.Instance.RoomsList == null)
		{
			return;
		}
		int num = 0;
		foreach (GkNetMgr.Room rooms in GkNetMgr.Instance.RoomsList)
		{
			if (rooms.IsOpen)
			{
				AddRoomButton(num++, rooms.Id, rooms.NbPlayers, rooms.GameModeType, rooms.Platform);
			}
		}
	}

	private void RemoveAllRoomButtons()
	{
		foreach (KeyValuePair<int, BtnServer> oButtonServer in m_oButtonServerList)
		{
			Object.Destroy((Object)(object)((Component)oButtonServer.Value).gameObject);
		}
		m_oButtonServerList.Clear();
		if (Object.op_Implicit((Object)(object)NoGame) && !NoGame.activeSelf)
		{
			NoGame.SetActive(true);
		}
	}

	public void AddRoomButton(int iId, string sServerName, int iNbPlayers, E_GameModeType gameModeType, OSPlatform platform)
	{
		if (!Object.op_Implicit((Object)(object)m_oScrollPanel))
		{
			return;
		}
		GameObject val = Object.Instantiate<GameObject>(m_oButtonServerTemplate);
		if (!Object.op_Implicit((Object)(object)val))
		{
			return;
		}
		val.transform.parent = m_oGrid.transform;
		BtnServer component = val.GetComponent<BtnServer>();
		if (!Object.op_Implicit((Object)(object)component))
		{
			Log.Error("BtnServer component is missing on " + ((Object)m_oButtonServerTemplate).name);
			return;
		}
		m_oButtonServerList.Add(iId, component);
		component.Init(iId, sServerName, iNbPlayers, gameModeType, ((Component)this).gameObject, m_oScrollPanel, platform);
		SortServer(m_eSort, bButton: false);
		if ((Object)(object)ScrollAndSort != (Object)null && !ScrollAndSort.activeSelf)
		{
			ScrollAndSort.SetActive(true);
		}
		if (Object.op_Implicit((Object)(object)NoGame) && NoGame.activeSelf)
		{
			NoGame.SetActive(false);
		}
	}

	public void OnButtonUpDown(int iStep)
	{
		m_fSpeedScroll = (float)iStep * 0.1f;
	}

	public void OnButtonBack()
	{
		m_pMenuEntryPoint.SetState(EMenus.MENU_NONE);
		m_pMenuEntryPoint.SetStateMenu(EMenus.MENU_MULTI);
		GkNetMgr.Instance.Disconnect();
		MenuManager.OrderPreviousMenu(PAGE.GAMETYPE_MENU);
	}

	public void OnServer(int iId)
	{
		if (m_oButtonServerList.TryGetValue(iId, out var value) && Object.op_Implicit((Object)(object)value) && serverId == -1)
		{
			if (value.GetPlayerCount() >= GkNetMgr.Instance.MaxPlayers)
			{
				m_pMenuEntryPoint.ShowPopup(EPopUps.POPUP_DIALOG, "MENU_POPUP_FULL", bSound: false);
				return;
			}
			m_pMenuEntryPoint.StartLoadingPopup();
			sServerName = value.GetServerName();
			m_gameModeType = value.GetGameType();
			serverId = iId;
			GkNetMgr.Instance.JoinRoom(GkNetMgr.Instance.RoomsList[serverId]);
		}
	}

	public void OnConnectedToServer()
	{
		m_pMenuEntryPoint.StopLoadingPopup();
		(m_pMenuEntryPoint.MenuRefList[7] as MenuMultiWaitingRoom).Init(EMenus.MENU_MULTI_JOIN, sServerName, m_gameModeType);
		ActSwapMenu(EMenus.MENU_MULTI_PLAYERS_LIST);
		Singleton<GameConfigurator>.Instance.GameModeType = m_gameModeType;
	}

	public void OnSortOS()
	{
		SortServer(ServerSort.OS, bButton: true);
	}

	public void OnSortName()
	{
		SortServer(ServerSort.Name, bButton: true);
	}

	public void OnSortPlayers()
	{
		SortServer(ServerSort.Player, bButton: true);
	}

	public void SortServer(ServerSort eSort, bool bButton)
	{
		List<BtnServer> list = new List<BtnServer>();
		foreach (BtnServer value in m_oButtonServerList.Values)
		{
			list.Add(value);
		}
		switch (eSort)
		{
		case ServerSort.Name:
			list.Sort(SortByName);
			break;
		case ServerSort.OS:
			list.Sort(SortByOS);
			break;
		default:
			list.Sort(SortByPlayer);
			break;
		}
		if (bButton && eSort == m_eSort)
		{
			if (!m_bReverseSort)
			{
				m_bReverseSort = true;
				list.Reverse();
			}
			else
			{
				m_bReverseSort = false;
			}
		}
		m_eSort = eSort;
		for (int i = 0; i < list.Count; i++)
		{
			list[i].SetName(i);
		}
		m_oGrid.SendMessage("Reposition");
	}

	private static int SortByName(BtnServer o1, BtnServer o2)
	{
		return o1.GetServerName().CompareTo(o2.GetServerName());
	}

	private static int SortByOS(BtnServer o1, BtnServer o2)
	{
		if (o1.GetOSPlatform() == GkUtils.GetOSPlatform())
		{
			return -1;
		}
		return o1.GetOSPlatform().CompareTo(o2.GetOSPlatform());
	}

	private static int SortByPlayer(BtnServer o1, BtnServer o2)
	{
		return o1.GetPlayerCount().CompareTo(o2.GetPlayerCount());
	}

	public void OnNameFilter()
	{
		if (GameFilter == LobbyFilter.Player)
		{
			GameFilter = LobbyFilter.None;
		}
		else
		{
			((PopupInput)m_pMenuEntryPoint.ShowPopup(EPopUps.POPUP_INPUT, bSound: false)).Show("MENU_GAME_NAME", _PlayerPseudo: false);
		}
	}

	public void OnLanFilter()
	{
		if (GameFilter == LobbyFilter.LAN)
		{
			GameFilter = LobbyFilter.None;
		}
		else
		{
			GameFilter = LobbyFilter.LAN;
		}
	}

	protected override void OnNetworkEvent(GkNetMgr.Event evt)
	{
		switch (evt)
		{
		case GkNetMgr.Event.CONNECTION_LOST:
			m_pMenuEntryPoint.StopLoadingPopup();
			ActSwapMenu(EMenus.MENU_WELCOME);
			m_pMenuEntryPoint.ShowPopup(EPopUps.POPUP_DIALOG, "MENU_POPUP_ERROR_FAIL_CONNECTION", bSound: false);
			break;
		case GkNetMgr.Event.ROOM_LIST_UPDATED:
			UpdateRoomList();
			break;
		case GkNetMgr.Event.ROOM_ENTRY_FAILED:
			m_pMenuEntryPoint.ShowPopup(EPopUps.POPUP_DIALOG, "MENU_POPUP_SERVER_CONNECTION_ERROR", bSound: false);
			serverId = -1;
			break;
		case GkNetMgr.Event.ROOM_JOINED:
			OnConnectedToServer();
			break;
		}
	}
}
