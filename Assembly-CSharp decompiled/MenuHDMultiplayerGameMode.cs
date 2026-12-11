using System;
using System.Collections.Generic;
using Aube;
using Aube.Relays;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class MenuHDMultiplayerGameMode : AbstractMenuHD
{
	private enum BUTTON
	{
		SINGLE_RACE,
		GRAND_PRIX
	}

	[Serializable]
	private class ButtonArray : EnumArray<BUTTON, BetterButton>
	{
	}

	[Serializable]
	private class ButtonTextArray : EnumArray<BUTTON, TextMeshProUGUI>
	{
	}

	[Header("UI stuff")]
	[SerializeField]
	private ButtonArray m_buttons;

	[SerializeField]
	private ButtonTextArray m_buttonTexts;

	[SerializeField]
	private InfoBox m_infoBox;

	[Header("Join Header")]
	[SerializeField]
	private GameObject m_joinHeader;

	[SerializeField]
	private TextMeshProUGUI m_joinHeaderLabel;

	[Header("Create Header")]
	[SerializeField]
	private GameObject m_createHeader;

	[SerializeField]
	private TextMeshProUGUI m_createHeaderLabel;

	[SerializeField]
	[Tooltip("[ONLY WHEN CREATING A ROOM] Value selector to select the number of private slots of the room.")]
	private ValueSelector m_selector;

	[Header("Create specific gameobjects")]
	[SerializeField]
	[Tooltip("Enable when in create game, disable when in join game")]
	private GameObject[] m_createPlusSprites;

	[Header("Others")]
	[SerializeField]
	private MenuHDPlayerRank m_playerRank;

	private E_GameModeType m_chosenGameMode = E_GameModeType.SINGLE;

	private Relay m_closePopupRelay = new Relay();

	private bool m_isLocalSwitchNetwork;

	private List<GkNetMgr.Room> m_availableRooms = new List<GkNetMgr.Room>();

	private GkNetMgr.Room m_currentPhotonRoom;

	public static bool Creating { get; set; }

	public override void Enter(bool useLastSelection)
	{
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Expected Obj, but got Unknown
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Expected Obj, but got Unknown
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Expected Obj, but got Unknown
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Expected Obj, but got Unknown
		base.Enter(useLastSelection);
		int maxPlayers = GkNetMgr.Instance.MaxPlayers;
		List<string> list = new List<string>(maxPlayers);
		for (int i = 0; i < maxPlayers; i++)
		{
			list.Add(i.ToString());
		}
		m_selector.Init(PlayerId, list);
		m_isLocalSwitchNetwork = GkNetMgr.Instance.Network == GkNetMgr.NetworkType.NINTENDO_SWITCH_LOCAL_WIRELESS;
		EnterJoinOrCreate();
		((TMP_Text)m_buttonTexts[0]).text = Localization.instance.Get("MENU_SINGLE_RACE");
		((TMP_Text)m_buttonTexts[1]).text = Localization.instance.Get("MENU_CHAMPIONSHIP");
		((UnityEvent)m_buttons[0].SelectAction).AddListener((UnityAction)OnSelectSingleRace);
		((UnityEvent)m_buttons[1].SelectAction).AddListener((UnityAction)OnSelectGrandPrix);
		((UnityEvent)((Button)m_buttons[0]).onClick).AddListener((UnityAction)OnSubmitSingleRace);
		((UnityEvent)((Button)m_buttons[1]).onClick).AddListener((UnityAction)OnSubmitGrandPrix);
		SelectButtonOnEnter((Selectable)(object)m_buttons[0], useLastSelection);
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
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected Obj, but got Unknown
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Expected Obj, but got Unknown
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Expected Obj, but got Unknown
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Expected Obj, but got Unknown
		base.Exit();
		((UnityEvent)m_buttons[0].SelectAction).RemoveListener((UnityAction)OnSelectSingleRace);
		((UnityEvent)m_buttons[1].SelectAction).RemoveListener((UnityAction)OnSelectGrandPrix);
		((UnityEvent)((Button)m_buttons[0]).onClick).RemoveListener((UnityAction)OnSubmitSingleRace);
		((UnityEvent)((Button)m_buttons[1]).onClick).RemoveListener((UnityAction)OnSubmitGrandPrix);
		if (Creating && !m_isLocalSwitchNetwork)
		{
			m_selector.Exit();
		}
	}

	public override void OnCancelAction()
	{
		AskPreviousMenu(this);
	}

	public override void OnPopupAction()
	{
		if (GkNetMgr.Instance.IsConnected)
		{
			PopupManager.OpenPopup("", PopupHD.POPUP_TYPE.HACK_RANKING, PopupHD.POPUP_PRIORITY.NORMAL, null, OnCloseNewsPopupPage1);
		}
	}

	private void OnCloseNewsPopupPage1(PopupHD.CLOSE_REASON reason)
	{
		if (reason == PopupHD.CLOSE_REASON.VALIDATE)
		{
			PopupManager.OpenPopup("", PopupHD.POPUP_TYPE.HACK_RANKING, PopupHD.POPUP_PRIORITY.NORMAL, null, OnCloseNewsPopupPage2, 1f);
		}
	}

	private void OnCloseNewsPopupPage2(PopupHD.CLOSE_REASON reason)
	{
		if (reason == PopupHD.CLOSE_REASON.VALIDATE)
		{
			PopupManager.OpenPopup("", PopupHD.POPUP_TYPE.HACK_RANKING, PopupHD.POPUP_PRIORITY.NORMAL, null, null, 2f);
		}
	}

	protected override void OnNetworkEvent(GkNetMgr.Event evt)
	{
		switch (evt)
		{
		case GkNetMgr.Event.CONNECTION_LOST:
			m_closePopupRelay.Dispatch();
			PhotonPun2NetworkMgr.IsJoiningOrCreatingRoom = false;
			PopupManager.OpenPopup(Localization.instance.Get("MENU_POPUP_ERROR_FAIL_CONNECTION"), PopupHD.POPUP_TYPE.ERROR, PopupHD.POPUP_PRIORITY.NETWORK);
			MenuManager.OrderPreviousMenu(PAGE.GAMETYPE_MENU);
			break;
		case GkNetMgr.Event.ROOM_JOINED:
			GkNetMgr.Instance.ClearRoomList();
			m_closePopupRelay.Dispatch();
			PhotonPun2NetworkMgr.IsJoiningOrCreatingRoom = false;
			Singleton<GameConfigurator>.Instance.GameModeType = m_chosenGameMode;
			AskNextMenu(PAGE.TRACKSELECTION_MENU, this);
			break;
		case GkNetMgr.Event.ROOM_CREATION_FAILED:
			m_closePopupRelay.Dispatch();
			PhotonPun2NetworkMgr.IsJoiningOrCreatingRoom = false;
			PopupManager.OpenPopup(Localization.instance.Get("MENU_POPUP_ERROR_INIT_SERVER"), PopupHD.POPUP_TYPE.ERROR, PopupHD.POPUP_PRIORITY.NETWORK);
			break;
		case GkNetMgr.Event.ROOM_ENTRY_FAILED:
			m_closePopupRelay.Dispatch();
			PhotonPun2NetworkMgr.IsJoiningOrCreatingRoom = false;
			PopupManager.OpenPopup(Localization.instance.Get("MENU_POPUP_SERVER_CONNECTION_ERROR"), PopupHD.POPUP_TYPE.ERROR, PopupHD.POPUP_PRIORITY.NETWORK);
			GkNetMgr.Instance.removeRoom(m_currentPhotonRoom);
			m_currentPhotonRoom = null;
			break;
		}
	}

	private void EnterJoinOrCreate()
	{
		if (m_isLocalSwitchNetwork)
		{
			m_joinHeader.SetActive(true);
			m_createHeader.SetActive(false);
			((TMP_Text)m_joinHeaderLabel).text = (Creating ? Localization.instance.Get("MULTIPLAYER_CREATE_TITLE") : Localization.instance.Get("MULTIPLAYER_JOIN_TITLE"));
		}
		else
		{
			if (Creating)
			{
				m_selector.Enter();
			}
			m_joinHeader.SetActive(!Creating);
			((TMP_Text)m_joinHeaderLabel).text = Localization.instance.Get("MULTIPLAYER_JOIN_TITLE");
			m_createHeader.SetActive(Creating);
			((TMP_Text)m_createHeaderLabel).text = Localization.instance.Get("MULTIPLAYER_NB_PRIVATE_SLOTS");
		}
		for (int i = 0; i < m_createPlusSprites.Length; i++)
		{
			m_createPlusSprites[i].SetActive(Creating);
		}
	}

	private void OnSelectSingleRace()
	{
		if (Creating)
		{
			string key = (m_isLocalSwitchNetwork ? "CREATE_SINGLE_RACE_LOCAL_INFO" : "CREATE_SINGLE_RACE_INFO");
			m_infoBox.SetText(Localization.instance.Get(key));
		}
		else
		{
			m_infoBox.SetText(Localization.instance.Get("JOIN_SINGLE_RACE_INFO"));
		}
	}

	private void OnSelectGrandPrix()
	{
		if (Creating)
		{
			string key = (m_isLocalSwitchNetwork ? "CREATE_GRAND_PRIX_LOCAL_INFO" : "CREATE_GRAND_PRIX_INFO");
			m_infoBox.SetText(Localization.instance.Get(key));
		}
		else
		{
			m_infoBox.SetText(Localization.instance.Get("JOIN_GRAND_PRIX_INFO"));
		}
	}

	private void OnSubmitSingleRace()
	{
		m_chosenGameMode = E_GameModeType.SINGLE;
		if (Creating)
		{
			CreateRoom();
		}
		else
		{
			JoinOrCreateRoom();
		}
	}

	private void OnSubmitGrandPrix()
	{
		m_chosenGameMode = E_GameModeType.CHAMPIONSHIP;
		if (Creating)
		{
			CreateRoom();
		}
		else
		{
			JoinOrCreateRoom();
		}
	}

	private void CreateRoom()
	{
		PopupManager.OpenPopup(Localization.instance.Get("NETWORK_WAITING_SERVER"), PopupHD.POPUP_TYPE.LOADING, PopupHD.POPUP_PRIORITY.NETWORK, m_closePopupRelay);
		GkNetMgr.Instance.CreateRoom(m_chosenGameMode, m_selector.Value);
	}

	private void JoinOrCreateRoom()
	{
		PopupManager.OpenPopup(Localization.instance.Get("MENU_POPUP_CONNECTION_PROGRESS"), PopupHD.POPUP_TYPE.LOADING, PopupHD.POPUP_PRIORITY.NETWORK, m_closePopupRelay);
		List<GkNetMgr.Room> roomsList = GkNetMgr.Instance.RoomsList;
		int num = 0;
		for (int i = 0; i < roomsList.Count; i++)
		{
			if (roomsList[i].IsJoinable(checkFriendship: false) && m_chosenGameMode == roomsList[i].GameModeType)
			{
				m_availableRooms.Add(roomsList[i]);
				num += roomsList[i].NbPlayers;
			}
		}
		if (num == 0)
		{
			m_closePopupRelay.Dispatch();
			CreateRoom();
			return;
		}
		int num2 = Singleton<RandomManager>.Instance.Next(num - 1);
		for (int j = 0; j < m_availableRooms.Count; j++)
		{
			num2 -= m_availableRooms[j].NbPlayers;
			if (num2 < 0)
			{
				m_currentPhotonRoom = m_availableRooms[j];
				GkNetMgr.Instance.JoinRoom(m_availableRooms[j]);
				break;
			}
		}
		m_availableRooms.Clear();
	}
}
