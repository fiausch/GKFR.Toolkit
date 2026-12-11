using System.Collections.Generic;
using UnityEngine;

public class MenuMultiWaitingRoom : AbstractMenu
{
	private EMenus m_eFromMenu;

	private Dictionary<int, string> m_oPlayerList = new Dictionary<int, string>();

	private Dictionary<int, OSPlatform> m_oPlayerPlatform = new Dictionary<int, OSPlatform>();

	private static int m_iNbPlayers = 8;

	public UILabel[] m_oPlayerLabel = new UILabel[m_iNbPlayers];

	public UITexturePattern m_oGameTypeIcon;

	public UILabel m_oNbPlayersLabel;

	public GameObject m_oNextButton;

	public GameObject m_oGreyButton;

	public UILabel ServerName;

	public AudioSource PlayerConnectedSound;

	public AudioSource PlayerDisconnectedSound;

	public UITexturePattern IconType;

	public List<UISlicedSprite> PlayerBackground;

	public List<UITexturePattern> PlayerPlatform;

	public UILabel SelectingTrackLabel;

	private int m_iLastNbPeers;

	private bool m_bInitCalled;

	public void Init(EMenus eFromMenu, string sServerName, E_GameModeType gameModeType)
	{
		m_bInitCalled = true;
		m_oPlayerList.Clear();
		m_oPlayerPlatform.Clear();
		m_eFromMenu = eFromMenu;
		if (Object.op_Implicit((Object)(object)m_oGameTypeIcon))
		{
			m_oGameTypeIcon.ChangeTexture((gameModeType != E_GameModeType.SINGLE) ? 1 : 0);
		}
		if (Object.op_Implicit((Object)(object)m_oNextButton))
		{
			m_oNextButton.SetActive(false);
		}
		if (Object.op_Implicit((Object)(object)m_oGreyButton))
		{
			m_oGreyButton.SetActive(GkNetMgr.Instance.IsMasterClient);
		}
		if (Object.op_Implicit((Object)(object)ServerName))
		{
			ServerName.text = sServerName;
		}
		InitMasterClientDependantThings();
	}

	private void InitMasterClientDependantThings()
	{
		IconType.ChangeTexture(GkNetMgr.Instance.IsMasterClient ? 1 : 0);
	}

	public override void Update()
	{
	}

	public void OnRoomPlayersChanged(int player, bool joined)
	{
		(joined ? PlayerConnectedSound : PlayerDisconnectedSound).Play();
		UpdatePlayers();
	}

	private void UpdatePlayers()
	{
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		if (GkNetMgr.Instance.Players.Count < 2)
		{
			m_oNextButton.SetActive(false);
			m_oGreyButton.SetActive(GkNetMgr.Instance.IsMasterClient);
		}
		else
		{
			m_oNextButton.SetActive(GkNetMgr.Instance.IsMasterClient);
			m_oGreyButton.SetActive(false);
		}
		int i = 0;
		foreach (KeyValuePair<int, GkNetMgr.Player> player in GkNetMgr.Instance.Players)
		{
			if (i < m_iNbPlayers)
			{
				if (Object.op_Implicit((Object)(object)m_oPlayerLabel[i]))
				{
					m_oPlayerLabel[i].text = player.Value.NickName;
				}
				if (Object.op_Implicit((Object)(object)PlayerBackground[i]))
				{
					PlayerBackground[i].color = player.Value.Color;
					((Component)PlayerBackground[i]).gameObject.SetActive(true);
				}
				if (Object.op_Implicit((Object)(object)PlayerPlatform[i]))
				{
					if (player.Value.Platform == OSPlatform.None)
					{
						((Component)PlayerPlatform[i]).gameObject.SetActive(false);
					}
					else
					{
						PlayerPlatform[i].ChangeTexture((int)player.Value.Platform);
						((Component)PlayerPlatform[i]).gameObject.SetActive(true);
					}
				}
			}
			i++;
		}
		for (; i < m_iNbPlayers; i++)
		{
			if (Object.op_Implicit((Object)(object)m_oPlayerLabel[i]))
			{
				m_oPlayerLabel[i].text = "";
			}
			if (Object.op_Implicit((Object)(object)PlayerBackground[i]))
			{
				((Component)PlayerBackground[i]).gameObject.SetActive(false);
			}
			if (Object.op_Implicit((Object)(object)PlayerPlatform[i]))
			{
				((Component)PlayerPlatform[i]).gameObject.SetActive(false);
			}
		}
		if (Object.op_Implicit((Object)(object)m_oNbPlayersLabel))
		{
			m_oNbPlayersLabel.text = $"{GkNetMgr.Instance.Players.Count} / {m_iNbPlayers} " + Localization.instance.Get("MENU_PLAYERS");
		}
		if ((Object)(object)SelectingTrackLabel != (Object)null && GkNetMgr.Instance.IsMasterClient)
		{
			if (GkNetMgr.Instance.Players.Count == m_iNbPlayers)
			{
				((Component)SelectingTrackLabel).gameObject.SetActive(false);
			}
			else
			{
				((Component)SelectingTrackLabel).gameObject.SetActive(true);
			}
		}
	}

	public override void OnEnter()
	{
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		base.OnEnter();
		if ((Object)(object)SelectingTrackLabel != (Object)null)
		{
			if (GkNetMgr.Instance.IsMasterClient)
			{
				SelectingTrackLabel.text = Localization.instance.Get("NETWORK_WAITING_CLIENTS");
			}
			else
			{
				SelectingTrackLabel.text = Localization.instance.Get("NETWORK_WAITING_SERVER");
			}
		}
		for (int i = 1; i < PlayerBackground.Count; i++)
		{
			((Component)PlayerBackground[i]).gameObject.SetActive(false);
		}
		for (int j = 0; j < PlayerPlatform.Count; j++)
		{
			((Component)PlayerPlatform[j]).gameObject.SetActive(false);
		}
		for (int k = 0; k < m_oPlayerLabel.Length; k++)
		{
			m_oPlayerLabel[k].text = "";
		}
		PlayerBackground[0].color = Singleton<GameConfigurator>.Instance.GetPlayerConfig().PlayerColor;
		((Component)PlayerBackground[0]).gameObject.SetActive(true);
		if (!m_bInitCalled)
		{
			_ = GkNetMgr.Instance.IsMasterClient;
		}
		UpdatePlayers();
		GkNetMgr.Instance.RegisterRoomPlayersListener(OnRoomPlayersChanged, register: true);
		if (GkNetMgr.Instance.IsMasterClient)
		{
			GkNetMgr.Instance.OpenRoomToNewPlayers(open: true);
		}
	}

	public override void OnExit()
	{
		base.OnExit();
		m_oPlayerList.Clear();
		m_bInitCalled = false;
		GkNetMgr.Instance.RegisterRoomPlayersListener(OnRoomPlayersChanged, register: false);
	}

	public void OnBackButton()
	{
		ActSwapMenu(m_eFromMenu);
		GkNetMgr.Instance.LeaveRoom(null);
	}

	public void OnNextButton()
	{
		GkNetMgr.Instance.OpenRoomToNewPlayers(open: false);
		ActSwapMenu(EMenus.MENU_NONE);
		MenuManager.OrderNextMenu(PAGE.TRACKSELECTION_MENU);
	}

	public void NotifySelectingTrack()
	{
		if ((Object)(object)SelectingTrackLabel != (Object)null)
		{
			SelectingTrackLabel.text = Localization.instance.Get("NETWORK_WAITING_SERVER_CONFIG");
		}
	}

	protected override void OnNetworkEvent(GkNetMgr.Event evt)
	{
		switch (evt)
		{
		case GkNetMgr.Event.CONNECTION_LOST:
			ActSwapMenu(EMenus.MENU_WELCOME);
			m_pMenuEntryPoint.ShowPopup(EPopUps.POPUP_DIALOG, "MENU_POPUP_ERROR_NO_CONNECTION", bSound: false);
			break;
		case GkNetMgr.Event.MASTER_CLIENT_SWITCHED:
			InitMasterClientDependantThings();
			break;
		}
	}
}
