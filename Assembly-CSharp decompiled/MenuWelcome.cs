using Aube;
using UnityEngine;

public class MenuWelcome : AbstractMenu
{
	public UISprite ChallengeType;

	public UITexturePattern ChallengeState;

	public GameObject[] Stars = new GameObject[5];

	public float MenuMusicFadeInDuration = 0.2f;

	public float MenuMusicDelay = -0.2f;

	public GameObject ButtonPlay;

	public GameObject ButtonQuit;

	public GameObject ButtonSharing;

	public GameObject ButtonMoreApps;

	public GameObject ButtonPayWall;

	public GameObject ButtonChallenge;

	public GameObject ButtonProgression;

	public GameObject ButtonShop;

	public GameObject ButtonTuto;

	public GameObject HighlightTutorialPanel;

	private EMenus m_eOnHighlightTutorialExit = EMenus.MENU_WELCOME;

	public override void Awake()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Invalid comparison between Unknown and I4
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Invalid comparison between Unknown and I4
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Invalid comparison between Unknown and I4
		base.Awake();
		if (Object.op_Implicit((Object)(object)ButtonQuit))
		{
			if ((int)Application.platform == 2 || (int)Application.platform == 1 || (int)Application.platform == 13)
			{
				ButtonQuit.SetActive(true);
			}
			else
			{
				ButtonQuit.SetActive(false);
			}
		}
		MenuMusicDelay += m_pMenuEntryPoint.IntroMusic.clip.length - (float)(m_pMenuEntryPoint.IntroMusic.timeSamples / m_pMenuEntryPoint.IntroMusic.clip.frequency);
	}

	public override void Start()
	{
		base.Start();
		if (Singleton<GameConfigurator>.Instance.ShowDisconnectionPopup)
		{
			ShowDisconnectionPopup();
		}
		else if (Aube.Singleton<EntryPoint>.Instance.DisplayHighlightTutorial)
		{
			HighlightTutorial();
		}
		else if (Aube.Singleton<EntryPoint>.Instance.AskForRating)
		{
			OnAskForRating();
		}
		else if (Aube.Singleton<EntryPoint>.Instance.ShowInterstitial)
		{
			ShowInterstitial();
		}
	}

	public override void OnEnter()
	{
		base.OnEnter();
		if (Singleton<ChallengeManager>.Instance.AlreadyPlayed)
		{
			((Component)ChallengeState).gameObject.SetActive(true);
			ChallengeState.ChangeTexture((!Singleton<ChallengeManager>.Instance.Success) ? 1 : 0);
		}
		else
		{
			((Component)ChallengeState).gameObject.SetActive(false);
		}
		Singleton<ChallengeManager>.Instance.DeActivate();
		if ((Object)(object)ChallengeType != (Object)null)
		{
			if (Singleton<ChallengeManager>.Instance.IsMonday)
			{
				ChallengeType.spriteName = "icon_chalenge_monday";
			}
			else
			{
				ChallengeType.spriteName = "icon_chalenge_day";
			}
		}
		int num = Singleton<GameConfigurator>.Instance.GetPlayerConfig().NbStars - 1;
		for (int i = 0; i < Stars.Length; i++)
		{
			if (Object.op_Implicit((Object)(object)Stars[i]))
			{
				Stars[i].SetActive(i <= num);
			}
		}
		ButtonSharing.SetActive(false);
		ButtonMoreApps.SetActive(false);
		if (Singleton<GameSaveManager>.Instance.GetIsPremium())
		{
			ButtonPayWall.SetActive(false);
		}
	}

	public override void OnExit()
	{
		base.OnExit();
		if (!m_pMenuEntryPoint.MenuMusic.isPlaying)
		{
			m_pMenuEntryPoint.StartFadingInMenuMusic(MenuMusicFadeInDuration);
		}
	}

	public override void Update()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)Application.platform == 11 && Input.GetKeyDown((KeyCode)27))
		{
			OnQuit();
		}
		if (!m_pMenuEntryPoint.MenuMusic.isPlaying)
		{
			MenuMusicDelay -= Time.deltaTime;
			if (MenuMusicDelay <= 0f)
			{
				m_pMenuEntryPoint.StartFadingInMenuMusic(MenuMusicFadeInDuration);
			}
		}
		if (Object.op_Implicit((Object)(object)HighlightTutorialPanel) && HighlightTutorialPanel.activeSelf && Input.anyKeyDown)
		{
			OnHighlightTutorialExit();
		}
		if (ButtonSharing.activeSelf && !Singleton<GameSaveManager>.Instance.GetAskSharing())
		{
			ButtonSharing.SetActive(false);
		}
	}

	public void OnShop()
	{
		m_pMenuEntryPoint.SetState(EMenus.MENU_SELECT_KART, 1);
	}

	public override void PlayMusic()
	{
		if (!m_pMenuEntryPoint.MenuMusic.isPlaying)
		{
			m_pMenuEntryPoint.PlayIntroMusic();
		}
	}

	public void OnQuit()
	{
		Application.Quit();
	}

	public void OnPlay(object param = null)
	{
		if (Singleton<GameSaveManager>.Instance.GetFirstTime())
		{
			PopupInput popupInput = (PopupInput)m_pMenuEntryPoint.ShowPopup(EPopUps.POPUP_INPUT, bSound: false);
			if (Object.op_Implicit((Object)(object)popupInput))
			{
				popupInput.Show("MENU_PLAYER_NAME", _PlayerPseudo: true);
			}
		}
		else if (Singleton<GameSaveManager>.Instance.GetIsPremium())
		{
			ActSwapMenu(EMenus.MENU_MULTI);
		}
		else
		{
			ActSwapMenu(EMenus.MENU_SOLO);
		}
	}

	public void OnChallenge(object param = null)
	{
		if (Singleton<GameSaveManager>.Instance.GetFirstTime())
		{
			Popup2Choices popup2Choices = (Popup2Choices)m_pMenuEntryPoint.ShowPopup(EPopUps.POPUP_DIALOG_2CHOICES, bSound: false);
			if (Object.op_Implicit((Object)(object)popup2Choices))
			{
				popup2Choices.Show("MENU_POPUP_FIRSTTIME", HighlightTutorial, LaunchIGTutorial, EMenus.MENU_CHALLENGE);
			}
		}
		else
		{
			ActSwapMenu(EMenus.MENU_CHALLENGE);
		}
	}

	public void HighlightTutorial(object param = null)
	{
		if (!Object.op_Implicit((Object)(object)HighlightTutorialPanel))
		{
			if (param != null)
			{
				ActSwapMenu((EMenus)param);
			}
			return;
		}
		HighlightTutorialPanel.SetActive(true);
		Aube.Singleton<EntryPoint>.Instance.DisplayHighlightTutorial = false;
		if (param != null)
		{
			m_eOnHighlightTutorialExit = (EMenus)param;
		}
		else
		{
			m_eOnHighlightTutorialExit = EMenus.MENU_WELCOME;
		}
	}

	public void OnHighlightTutorialExit()
	{
		HighlightTutorialPanel.SetActive(false);
		if (m_eOnHighlightTutorialExit != EMenus.MENU_WELCOME)
		{
			m_eOnHighlightTutorialExit = EMenus.MENU_WELCOME;
		}
	}

	public void LaunchIGTutorial(object param = null)
	{
		Singleton<GameSaveManager>.Instance.SetShowTutorial(showTuto: false, save: true);
		Aube.Singleton<EntryPoint>.Instance.DisplayHighlightTutorial = true;
		Singleton<GameConfigurator>.Instance.GameModeType = E_GameModeType.TUTORIAL;
		Singleton<GameConfigurator>.Instance.StartScene = Singleton<GameConfigurator>.Instance.ChampionShipData.Tracks[0];
		Singleton<GameConfigurator>.Instance.CurrentTrackIndex = 0;
		LoadLevel(Singleton<GameConfigurator>.Instance.StartScene);
	}

	public void OnAskForRating()
	{
		Popup3Choices popup3Choices = (Popup3Choices)m_pMenuEntryPoint.ShowPopup(EPopUps.POPUP_DIALOG_3CHOICES, bSound: false);
		if (Object.op_Implicit((Object)(object)popup3Choices))
		{
			popup3Choices.Show("MENU_POPUP_RATING", OnNeverRate, OnRate, OnRemindRatingLater, null, "MENU_POPUP_NEVER_RATE", "MENU_POPUP_RATE_LATER", "MENU_POPUP_RATE");
		}
		Aube.Singleton<EntryPoint>.Instance.AskForRating = false;
	}

	public void OnNeverRate(object param)
	{
		Singleton<GameSaveManager>.Instance.SetAskRating(-1, save: true);
	}

	public void OnRemindRatingLater(object param)
	{
	}

	public void OnRate(object param)
	{
		Singleton<GameSaveManager>.Instance.SetAskRating(-1, save: true);
	}

	public void OnAskForSharing()
	{
		Popup2Choices popup2Choices = (Popup2Choices)m_pMenuEntryPoint.ShowPopup(EPopUps.POPUP_FACEBOOK, bSound: false);
		if (Object.op_Implicit((Object)(object)popup2Choices))
		{
			popup2Choices.Show(null, NoShare, YesShare, null, null, null);
		}
		Aube.Singleton<EntryPoint>.Instance.AskForSharing = false;
	}

	public void NoShare(object param)
	{
	}

	public void YesShare(object param)
	{
		Aube.Singleton<EntryPoint>.Instance.DoSharing();
	}

	public void ShowInterstitial()
	{
	}

	public void OnMoreApps()
	{
	}

	public override void ActSwapMenu(EMenus NextMenu)
	{
		base.ActSwapMenu(NextMenu);
	}

	public override void OnPopupQuit()
	{
		base.OnPopupQuit();
		if (m_pMenuEntryPoint.PopupState == EPopUps.POPUP_INPUT)
		{
			Singleton<GameSaveManager>.Instance.SetFirstTime(firstTime: false, save: true);
			Popup2Choices popup2Choices = (Popup2Choices)m_pMenuEntryPoint.ShowPopup(EPopUps.POPUP_DIALOG_2CHOICES, bSound: false);
			if (Object.op_Implicit((Object)(object)popup2Choices))
			{
				popup2Choices.Show("MENU_POPUP_FIRSTTIME", HighlightTutorial, LaunchIGTutorial, EMenus.MENU_SOLO);
			}
		}
	}

	public void ShowDisconnectionPopup()
	{
	}
}
