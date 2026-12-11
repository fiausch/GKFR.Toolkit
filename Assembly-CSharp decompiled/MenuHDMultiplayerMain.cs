using System;
using Aube;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class MenuHDMultiplayerMain : AbstractMenuHD
{
	private enum BUTTON
	{
		JOIN_GAME,
		JOIN_FRIEND,
		CREATE_GAME
	}

	[Serializable]
	private class ButtonsArray : EnumArray<BUTTON, BetterButton>
	{
	}

	[Serializable]
	private class ButtonTextsArray : EnumArray<BUTTON, TextMeshProUGUI>
	{
	}

	[SerializeField]
	private CommonMenuHeaderInfos m_header;

	[SerializeField]
	private TextMeshProUGUI m_titleLabel;

	[SerializeField]
	private ButtonsArray m_buttons;

	[SerializeField]
	private ButtonTextsArray m_buttonTexts;

	[SerializeField]
	private InfoBox m_infoBox;

	[SerializeField]
	private MenuHDPlayerRank m_playerRank;

	private bool m_isLocalSwitchNetwork;

	public override void Init(int playerId, Camera cam)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Expected Obj, but got Unknown
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Expected Obj, but got Unknown
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Expected Obj, but got Unknown
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Expected Obj, but got Unknown
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Expected Obj, but got Unknown
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		base.Init(playerId, cam);
		((UnityEvent)m_buttons[0].SelectAction).AddListener((UnityAction)OnSelectJoinGame);
		((UnityEvent)m_buttons[1].SelectAction).AddListener((UnityAction)OnSelectJoinFriend);
		((UnityEvent)m_buttons[2].SelectAction).AddListener((UnityAction)OnSelectCreateGame);
		((UnityEvent)((Button)m_buttons[0]).onClick).AddListener((UnityAction)OnSubmitJoinGame);
		((UnityEvent)((Button)m_buttons[1]).onClick).AddListener((UnityAction)OnSubmitJoinFriend);
		((UnityEvent)((Button)m_buttons[2]).onClick).AddListener((UnityAction)OnSubmitCreateGame);
		for (int i = 0; i < m_buttons.Length; i++)
		{
			((Selectable)m_buttons[i]).navigation = GetSelectableNavigation<BetterButton>(m_buttons.RawArray, i);
		}
	}

	public override void Enter(bool useLastSelection)
	{
		base.Enter(useLastSelection);
		m_isLocalSwitchNetwork = GkNetMgr.Instance.Network == GkNetMgr.NetworkType.NINTENDO_SWITCH_LOCAL_WIRELESS;
		m_header.InitHeaderInfos(CommonMenuHeaderInfos.MENU_DEPTH.GAMETYPE);
		Localization instance = Localization.instance;
		((TMP_Text)m_buttonTexts[0]).text = instance.Get("MENU_REJOINDRE_PARTIE");
		((TMP_Text)m_buttonTexts[1]).text = instance.Get("MENU_MULTIPLAYER_JOIN_FRIEND");
		((TMP_Text)m_buttonTexts[2]).text = instance.Get("MENU_MULTIPLAYER_CREATE");
		((TMP_Text)m_titleLabel).text = (m_isLocalSwitchNetwork ? instance.Get("MENU_GAMETYPE_LOCAL_MUTLIPLAYER") : instance.Get("MENU_GAMETYPE_ONLINE"));
		((Component)m_buttons[1]).gameObject.SetActive(!m_isLocalSwitchNetwork);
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

	public override void OnCancelAction()
	{
		GkNetMgr.Instance.Disconnect();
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
		if (evt == GkNetMgr.Event.CONNECTION_LOST)
		{
			MenuManager.ShowPage(PAGE.MULTIPLAYER_ROOM, state: false);
			PopupManager.OpenPopup(Localization.instance.Get("MENU_POPUP_ERROR_FAIL_CONNECTION"), PopupHD.POPUP_TYPE.ERROR, PopupHD.POPUP_PRIORITY.NETWORK);
			MenuManager.OrderPreviousMenu(PAGE.GAMETYPE_MENU);
		}
	}

	private void OnSelectJoinGame()
	{
		string key = (m_isLocalSwitchNetwork ? "JOIN_GAME_LOCAL_INFO" : "JOIN_GAME_INFO");
		m_infoBox.SetText(Localization.instance.Get(key));
	}

	private void OnSelectJoinFriend()
	{
		m_infoBox.SetText(Localization.instance.Get("JOIN_FRIEND_INFO"));
	}

	private void OnSelectCreateGame()
	{
		m_infoBox.SetText(Localization.instance.Get("CREATE_GAME_INFO"));
	}

	private void OnSubmitJoinGame()
	{
		if (m_isLocalSwitchNetwork)
		{
			AskNextMenu(PAGE.MULTIPLAYER_GAMELIST, this);
			return;
		}
		MenuHDMultiplayerGameMode.Creating = false;
		AskNextMenu(PAGE.MULTIPLAYER_GAMEMODE, this);
	}

	private void OnSubmitJoinFriend()
	{
		AskNextMenu(PAGE.MULTIPLAYER_GAMELIST, this);
	}

	private void OnSubmitCreateGame()
	{
		MenuHDMultiplayerGameMode.Creating = true;
		AskNextMenu(PAGE.MULTIPLAYER_GAMEMODE, this);
	}
}
