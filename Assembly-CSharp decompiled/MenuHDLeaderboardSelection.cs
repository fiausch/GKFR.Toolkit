using System;
using Aube;
using Aube.Relays;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class MenuHDLeaderboardSelection : AbstractMenuHD
{
	private enum BUTTON
	{
		TIME_TRIAL,
		RANKING
	}

	[Serializable]
	private class ButtonsArray : EnumArray<BUTTON, BetterButton>
	{
	}

	[Serializable]
	private class ButtonTextsArray : EnumArray<BUTTON, TextMeshProUGUI>
	{
	}

	protected MenuEntryPoint m_menuEntryPoint;

	[SerializeField]
	private Image m_playerRankIcon;

	[SerializeField]
	private Image m_playerRankLeftLaurel;

	[SerializeField]
	private Image m_playerRankRightLaurel;

	[SerializeField]
	private ButtonsArray m_buttons;

	[SerializeField]
	private TextMeshProUGUI m_textInfos;

	[SerializeField]
	private ButtonTextsArray m_buttonsLabels;

	private Relay m_closePopUpRelay = new Relay();

	public void OnSubmitTimeTrial()
	{
		AskNextMenu(PAGE.LEADERBOARD_TIME_TRIAL, this);
	}

	public void OnSubmitRanking()
	{
		if (Singleton<GameConfigurator>.Instance.GetPlayerConfig().MultiplayerRankScore == 0)
		{
			PopupManager.OpenPopup(Localization.instance.Get("POPUP_ERROR_LEADERBOARD_RANKING"), PopupHD.POPUP_TYPE.INFORMATION, PopupHD.POPUP_PRIORITY.NORMAL);
		}
		else
		{
			AskNextMenu(PAGE.LEADERBOARD_RANKING, this);
		}
	}

	public void OnSelectTimeTrial()
	{
		UpdateDescription("MENU_LEADERBOARD_TIME_TRIAL_WORLD_RANKING");
	}

	public void OnSelectRanking()
	{
		UpdateDescription("MENU_LEADERBOARD_TIME_TRIAL_WORLD_RANKING");
	}

	public void Awake()
	{
		m_menuEntryPoint = Aube.Singleton<MenuEntryPoint>.Instance;
	}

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
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		base.Init(playerId, cam);
		((UnityEvent)((Button)m_buttons[0]).onClick).AddListener((UnityAction)OnSubmitTimeTrial);
		((UnityEvent)((Button)m_buttons[1]).onClick).AddListener((UnityAction)OnSubmitRanking);
		((UnityEvent)m_buttons[0].SelectAction).AddListener((UnityAction)OnSelectTimeTrial);
		((UnityEvent)m_buttons[1].SelectAction).AddListener((UnityAction)OnSelectRanking);
		for (int i = 0; i < m_buttons.Length; i++)
		{
			((Selectable)m_buttons[i]).navigation = GetSelectableNavigation<BetterButton>(m_buttons.RawArray, i);
		}
	}

	public override void Enter(bool useLastSelection)
	{
		base.Enter(useLastSelection);
		RefreshRankIcon();
		SetLocalizationTexts();
		SelectButtonOnEnter((Selectable)(object)m_buttons[0], useLastSelection);
	}

	private void RefreshRankIcon()
	{
		if (Singleton<GameConfigurator>.Instance.GetPlayerConfig().MultiplayerRankScore == 0)
		{
			((Component)m_playerRankIcon).gameObject.SetActive(false);
			((Component)m_playerRankLeftLaurel).gameObject.SetActive(false);
			((Component)m_playerRankRightLaurel).gameObject.SetActive(false);
			PopupManager.OpenPopup(Localization.Localize("POPUP_CONNECTING"), PopupHD.POPUP_TYPE.LOADING, PopupHD.POPUP_PRIORITY.NORMAL, m_closePopUpRelay);
			GkLeaderboardManager.GetMultiplayerRank(RefreshRankIconPostPoned);
			return;
		}
		bool active = GkLeaderboardManager.MultiplayerRankScore.GetRacesFinished(Singleton<GameConfigurator>.Instance.GetPlayerConfig().MultiplayerRankScore) >= 10;
		((Component)m_playerRankIcon).gameObject.SetActive(active);
		((Component)m_playerRankLeftLaurel).gameObject.SetActive(active);
		((Component)m_playerRankRightLaurel).gameObject.SetActive(active);
		if (GkLeaderboardManager.MultiplayerRankScore.GetRacesFinished(Singleton<GameConfigurator>.Instance.GetPlayerConfig().MultiplayerRankScore) >= 10)
		{
			int associatedIconIndex = GkLeaderboardManager.MultiplayerRankScore.GetAssociatedIconIndex(Singleton<GameConfigurator>.Instance.GetPlayerConfig().MultiplayerRankScore);
			m_playerRankIcon.sprite = UISprites.MultiplayerRank[associatedIconIndex];
			m_playerRankLeftLaurel.sprite = UISprites.MultiplayerLaurel[associatedIconIndex / 3];
			m_playerRankRightLaurel.sprite = UISprites.MultiplayerLaurel[associatedIconIndex / 3];
		}
	}

	private void RefreshRankIconPostPoned(int rank, bool isSuccess)
	{
		m_closePopUpRelay.Dispatch();
		if (isSuccess)
		{
			Singleton<GameConfigurator>.Instance.GetPlayerConfig().MultiplayerRankScore = rank;
			RefreshRankIcon();
			return;
		}
		AskPreviousMenu(this);
		((Component)m_playerRankIcon).gameObject.SetActive(false);
		((Component)m_playerRankLeftLaurel).gameObject.SetActive(false);
		((Component)m_playerRankRightLaurel).gameObject.SetActive(false);
	}

	public override void OnCancelAction()
	{
		AskPreviousMenu(this);
	}

	public void UpdateDescription(string keyGameMode)
	{
		((TMP_Text)m_textInfos).text = Localization.instance.Get(keyGameMode);
	}

	private void SetLocalizationTexts()
	{
		Localization instance = Localization.instance;
		if (!((Object)(object)instance == (Object)null))
		{
			((TMP_Text)m_buttonsLabels[0]).text = instance.Get("MENU_LEADERBOARD_SELECTION_TIME_TRIAL");
			((TMP_Text)m_buttonsLabels[1]).text = instance.Get("MENU_LEADERBOARD_SELECTION_RANKING");
		}
	}
}
