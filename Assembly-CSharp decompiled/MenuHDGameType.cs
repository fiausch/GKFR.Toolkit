using System;
using System.Collections.Generic;
using Aube;
using Aube.Relays;
using Rewired;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class MenuHDGameType : AbstractMenuHD
{
	private enum BUTTON
	{
		SOLO,
		SPLITSCREEN,
		MULTIPLAYER,
		LOCALMULTIPLAYER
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
	private ButtonsArray m_buttons;

	[SerializeField]
	private ButtonTextsArray m_buttonsLabels;

	[SerializeField]
	private TextMeshProUGUI m_textTitle;

	[SerializeField]
	private TextMeshProUGUI m_textInfos;

	[SerializeField]
	private InputBar m_inputBar_Right;

	[Header("Create Header")]
	[SerializeField]
	private TextMeshProUGUI m_selectorLabel;

	[SerializeField]
	private ValueSelector m_multiplayerRegionSelector;

	private Relay m_closeConnectionPopupRelay = new Relay();

	private List<string> m_selectorRegionTexts = new List<string>(3);

	private List<string> m_selectorRegionID = new List<string>(3);

	private int m_currentBestRegionIndex;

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
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Expected Obj, but got Unknown
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Expected Obj, but got Unknown
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		base.Init(playerId, cam);
		((UnityEvent)((Button)m_buttons[0]).onClick).AddListener((UnityAction)OnSubmitSolo);
		((UnityEvent)((Button)m_buttons[1]).onClick).AddListener((UnityAction)OnSubmitSplitScreen);
		((UnityEvent)((Button)m_buttons[2]).onClick).AddListener((UnityAction)OnSubmitMultiplayer);
		((UnityEvent)((Button)m_buttons[3]).onClick).AddListener((UnityAction)OnSubmitLocalMultiplayer);
		((UnityEvent)m_buttons[0].SelectAction).AddListener((UnityAction)OnSelectSolo);
		((UnityEvent)m_buttons[1].SelectAction).AddListener((UnityAction)OnSelectSplitScreen);
		((UnityEvent)m_buttons[2].SelectAction).AddListener((UnityAction)OnSelectMultiplayer);
		((UnityEvent)m_buttons[3].SelectAction).AddListener((UnityAction)OnSelectLocalMultiplayer);
		((Component)m_buttons[2]).gameObject.SetActive(GamePreferences.Multiplayer.Value);
		for (int i = 0; i < m_buttons.Length; i++)
		{
			((Selectable)m_buttons[i]).navigation = GetSelectableNavigation<BetterButton>(m_buttons.RawArray, i);
		}
		m_selectorRegionID.Add("eu");
		m_selectorRegionID.Add("us");
		m_selectorRegionID.Add("asia");
		m_selectorRegionTexts.Add("Europe");
		m_selectorRegionTexts.Add("America");
		m_selectorRegionTexts.Add("Asia");
		m_multiplayerRegionSelector.Init(PlayerId, m_selectorRegionTexts);
	}

	public override void Enter(bool useLastSelection)
	{
		((Component)m_buttons[3]).gameObject.SetActive(false);
		((Component)m_buttons[2]).gameObject.SetActive(true);
		base.Enter(useLastSelection);
		if ((Object)(object)Aube.Singleton<ControllerManager>.Instance != (Object)null)
		{
			Aube.Singleton<ControllerManager>.Instance.EnableSingleModeForSwitchApplet = true;
		}
		SetLocalizationTexts();
		SelectButtonOnEnter((Selectable)(object)m_buttons[0], useLastSelection);
		m_currentBestRegionIndex = 0;
		if (Aube.Singleton<EntryPoint>.Instance.BestRegionPhoton == "us")
		{
			m_currentBestRegionIndex = 1;
		}
		else if (Aube.Singleton<EntryPoint>.Instance.BestRegionPhoton == "asia")
		{
			m_currentBestRegionIndex = 2;
		}
		m_multiplayerRegionSelector.Value = m_currentBestRegionIndex;
		m_multiplayerRegionSelector.SetFrozenStatus(b: false);
		m_inputBar_Right.SetOfflineElemenentsState(value: false);
	}

	public void GetMultiplayerRankCallBack(int rank, bool isSuccess)
	{
		if (isSuccess)
		{
			Singleton<GameConfigurator>.Instance.GetPlayerConfig().MultiplayerRankScore = rank;
			return;
		}
		Singleton<GameConfigurator>.Instance.GetPlayerConfig().MultiplayerRankScore = 0;
		Log.Warning("Couldn't reach leaderboard during startup");
	}

	public override void Exit()
	{
		base.Exit();
		m_multiplayerRegionSelector.Exit();
	}

	public void CancelInvitation()
	{
		((Selectable)m_buttons[2]).Select();
	}

	public override void OnCancelAction()
	{
		AskPreviousMenu(this);
	}

	protected override void OnNetworkEvent(GkNetMgr.Event evt)
	{
		switch (evt)
		{
		case GkNetMgr.Event.CONNECTION_SUCCEEDED:
			m_closeConnectionPopupRelay.Dispatch();
			AskNextMenu(PAGE.MULTIPLAYER_MAIN, this);
			break;
		case GkNetMgr.Event.CONNECTION_FAILED_ERROR_ALREADY_SHOWN:
			m_closeConnectionPopupRelay.Dispatch();
			break;
		case GkNetMgr.Event.CONNECTION_FAILED:
			m_closeConnectionPopupRelay.Dispatch();
			PopupManager.OpenPopup(Localization.instance.Get("MENU_POPUP_ERROR_FAIL_CONNECTION"), PopupHD.POPUP_TYPE.ERROR, PopupHD.POPUP_PRIORITY.NETWORK);
			break;
		}
	}

	private void OnSubmitSolo()
	{
		Singleton<GameConfigurator>.Instance.NbLocalPlayers = 1;
		Singleton<GameConfigurator>.Instance.IsNetworkGame = false;
		AskNextMenu(PAGE.GAMEMODE_MENU, this);
	}

	private void OnSubmitSplitScreen()
	{
		Singleton<GameConfigurator>.Instance.NbLocalPlayers = 2;
		Singleton<GameConfigurator>.Instance.IsNetworkGame = false;
		ReInput.players.GetPlayer(0).controllers.excludeFromControllerAutoAssignment = true;
		Controller lastActiveController = ReInput.players.GetPlayer(0).controllers.GetLastActiveController();
		ReInput.players.GetPlayer(0).controllers.ClearAllControllers();
		ReInput.players.GetPlayer(0).controllers.AddController(lastActiveController, false);
		AskNextMenu(PAGE.PLAYER_NUMBER_SELECTION_MENU, this);
	}

	private void OnSubmitMultiplayer()
	{
		ConfigureMultiplayer();
	}

	private void ConfigureMultiplayer()
	{
		if (GkNetMgr.Instance.IsDisconnected)
		{
			Singleton<GameConfigurator>.Instance.NbLocalPlayers = 1;
			Singleton<GameConfigurator>.Instance.IsNetworkGame = true;
			m_multiplayerRegionSelector.SetFrozenStatus(b: true);
			if (m_multiplayerRegionSelector.Value != m_currentBestRegionIndex)
			{
				PopupManager.OpenPopup(Localization.instance.Get("POPUP_WARNING_NOT_SELECTING_BEST_REGION"), PopupHD.POPUP_TYPE.INFORMATION, PopupHD.POPUP_PRIORITY.NORMAL, null, OnPopupRegionClosed);
			}
			else
			{
				OnPopupRegionClosed(PopupHD.CLOSE_REASON.VALIDATE);
			}
		}
	}

	private void PostPonedOnSubmitMultiplayer(int rank, bool isSuccess)
	{
		if (!isSuccess)
		{
			m_closeConnectionPopupRelay.Dispatch();
			PopupManager.OpenPopup(Localization.instance.Get("POPUP_ERROR_LEADERBOARD_RANKING"), PopupHD.POPUP_TYPE.INFORMATION, PopupHD.POPUP_PRIORITY.NORMAL);
		}
		else
		{
			Singleton<GameConfigurator>.Instance.GetPlayerConfig().MultiplayerRankScore = rank;
			connectToPhoton();
		}
	}

	private void OnPopupRegionClosed(PopupHD.CLOSE_REASON closeReason)
	{
		PopupManager.OpenPopup(Localization.instance.Get("POPUP_CONNECTING"), PopupHD.POPUP_TYPE.LOADING, PopupHD.POPUP_PRIORITY.NETWORK, m_closeConnectionPopupRelay);
		if (Singleton<GameConfigurator>.Instance.GetPlayerConfig().MultiplayerRankScore == 0)
		{
			GkLeaderboardManager.GetMultiplayerRank(PostPonedOnSubmitMultiplayer);
		}
		else
		{
			connectToPhoton();
		}
	}

	private void connectToPhoton()
	{
		PhotonPun2NetworkMgr.ForcedRegion = m_selectorRegionID[m_multiplayerRegionSelector.Value];
		GkNetMgr.Instance.Connect(GkNetMgr.NetworkType.PHOTON_CLOUD);
	}

	private void OnSubmitLocalMultiplayer()
	{
		if (GkNetMgr.Instance.IsDisconnected)
		{
			Singleton<GameConfigurator>.Instance.NbLocalPlayers = 1;
			Singleton<GameConfigurator>.Instance.IsNetworkGame = true;
			PopupManager.OpenPopup(Localization.instance.Get("POPUP_CONNECTING"), PopupHD.POPUP_TYPE.LOADING, PopupHD.POPUP_PRIORITY.NETWORK, m_closeConnectionPopupRelay);
			GkNetMgr.Instance.Connect(GkNetMgr.NetworkType.NINTENDO_SWITCH_LOCAL_WIRELESS);
		}
	}

	private void OnSelectSolo()
	{
		((TMP_Text)m_textInfos).text = Localization.instance.Get("MENU_GAMETYPE_SOLO_INFO");
		((Component)((Component)m_multiplayerRegionSelector).transform.parent).gameObject.SetActive(false);
		m_multiplayerRegionSelector.Exit();
	}

	private void OnSelectSplitScreen()
	{
		((TMP_Text)m_textInfos).text = Localization.instance.Get("MENU_GAMETYPE_SPLITSCREEN_INFO");
		((Component)((Component)m_multiplayerRegionSelector).transform.parent).gameObject.SetActive(false);
		m_multiplayerRegionSelector.Exit();
	}

	private void OnSelectMultiplayer()
	{
		((TMP_Text)m_textInfos).text = Localization.instance.Get("MENU_GAMETYPE_ONLINE_INFO");
		((Component)((Component)m_multiplayerRegionSelector).transform.parent).gameObject.SetActive(true);
		m_multiplayerRegionSelector.Enter();
	}

	private void OnSelectLocalMultiplayer()
	{
		((TMP_Text)m_textInfos).text = Localization.instance.Get("MENU_GAMETYPE_LOCAL_MUTLIPLAYER_INFO");
		((Component)((Component)m_multiplayerRegionSelector).transform.parent).gameObject.SetActive(false);
		m_multiplayerRegionSelector.Exit();
	}

	private void SetLocalizationTexts()
	{
		Localization instance = Localization.instance;
		if (!((Object)(object)instance == (Object)null))
		{
			((TMP_Text)m_buttonsLabels[0]).text = instance.Get("MENU_GAMETYPE_SOLO");
			((TMP_Text)m_buttonsLabels[1]).text = instance.Get("MENU_GAMETYPE_SPLITSCREEN");
			((TMP_Text)m_buttonsLabels[2]).text = instance.Get("MENU_GAMETYPE_ONLINE");
			((TMP_Text)m_buttonsLabels[3]).text = instance.Get("MENU_GAMETYPE_LOCAL_MUTLIPLAYER");
			((TMP_Text)m_selectorLabel).text = instance.Get("MENU_GAMETYPE_REGION_SELECTION");
			((TMP_Text)m_textTitle).text = instance.Get("MENU_GAMETYPE_TITLE");
		}
	}
}
