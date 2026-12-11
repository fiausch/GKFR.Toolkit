using System;
using Aube;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuHDPause : AbstractMenuHD
{
	private enum BUTTON
	{
		RESUME,
		RESTART,
		CHANGE_TRACK,
		CHANGE_CHARACTER,
		TUTORIAL,
		OPTIONS,
		NEXT_RACE,
		QUIT
	}

	[Serializable]
	private class ButtonsArray : EnumArray<BUTTON, Button>
	{
	}

	[Serializable]
	private class ButtonsTextsArray : EnumArray<BUTTON, TextMeshProUGUI>
	{
	}

	[SerializeField]
	private TextMeshProUGUI m_pauseLabel;

	[SerializeField]
	private ButtonsArray m_buttons;

	[SerializeField]
	private ButtonsTextsArray m_buttonsLabels;

	[SerializeField]
	private Image m_garfieldPause;

	[SerializeField]
	private Image m_garfieldNext;

	[SerializeField]
	private InputBarButton m_backButton;

	[SerializeField]
	private CommonMenuHeaderInfos m_header;

	public void OnSubmitResume()
	{
		if (GkNetMgr.Instance.IsDisconnected)
		{
			Unpause();
		}
		Singleton<GameManager>.Instance.SoundManager.PlaySound(ERaceSounds.Pause);
		AskPreviousMenu(this);
	}

	public void OnSubmitRestart()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		HUDInGameHD.RaceHUD.ExitRace();
		Unpause();
		Singleton<GameConfigurator>.Instance.RankingManager.RestartRace();
		Scene activeScene = SceneManager.GetActiveScene();
		LoadingManager.LoadLevel(activeScene.name.Split(new char[1] { '_' })[0], mustWait: true);
		MenuManager.OrderPreviousMenu(PAGE.NONE);
	}

	public void OnSubmitChangeTrack()
	{
		HUDInGameHD.RaceHUD.ExitRace();
		Unpause();
		MenuManager.GoToMenuFromRace(PAGE.TRACKSELECTION_MENU);
	}

	public void OnSubmitChangeCharacter()
	{
		HUDInGameHD.RaceHUD.ExitRace();
		Unpause();
		MenuManager.GoToMenuFromRace(MenuManager.GetCurrentKartSelection());
	}

	public void OnSubmitOptions()
	{
		AskNextMenu(PAGE.OPTIONS, this);
	}

	public void OnSubmitTutorial()
	{
		AskNextMenu(PAGE.TUTORIAL, this);
	}

	public void OnSubmitNextRace()
	{
		AskNextMenu(PAGE.NONE, this);
		GameManager.StartNextChampionshipRace();
	}

	public void OnSubmitQuit()
	{
		HUDInGameHD.RaceHUD.ExitRace();
		Unpause();
		GkNetMgr.Instance.Disconnect();
		if (Singleton<GameConfigurator>.Instance.NbLocalPlayers == 1)
		{
			MenuManager.GoToMenuFromRace(PAGE.MAIN_MENU);
		}
		else
		{
			MenuManager.GoToMenuFromRace(PAGE.GAMEMODE_MENU);
		}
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
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Expected Obj, but got Unknown
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Expected Obj, but got Unknown
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Expected Obj, but got Unknown
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Expected Obj, but got Unknown
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		base.Init(playerId, cam);
		((UnityEvent)m_buttons[0].onClick).AddListener((UnityAction)OnSubmitResume);
		((UnityEvent)m_buttons[1].onClick).AddListener((UnityAction)OnSubmitRestart);
		((UnityEvent)m_buttons[2].onClick).AddListener((UnityAction)OnSubmitChangeTrack);
		((UnityEvent)m_buttons[3].onClick).AddListener((UnityAction)OnSubmitChangeCharacter);
		((UnityEvent)m_buttons[5].onClick).AddListener((UnityAction)OnSubmitOptions);
		((UnityEvent)m_buttons[4].onClick).AddListener((UnityAction)OnSubmitTutorial);
		((UnityEvent)m_buttons[6].onClick).AddListener((UnityAction)OnSubmitNextRace);
		((UnityEvent)m_buttons[7].onClick).AddListener((UnityAction)OnSubmitQuit);
		for (int i = 0; i < m_buttons.Length; i++)
		{
			((Selectable)m_buttons[i]).navigation = GetSelectableNavigation<Button>(m_buttons.RawArray, i);
		}
		InitCycleNavigation();
	}

	public override void Enter(bool useLastSelection)
	{
		base.Enter(useLastSelection);
		for (int i = 0; i < Singleton<GameConfigurator>.Instance.NbLocalPlayers; i++)
		{
			Singleton<InputManager>.Instance.SetPlayerInputsEnabled(i, enabled: false);
		}
		for (int j = 0; j < m_buttons.Length; j++)
		{
			((Component)m_buttons[j]).gameObject.SetActive(false);
		}
		m_header?.InitHeaderInfos();
		SetLocalizationTexts();
		switch (((Object)(object)Singleton<GameManager>.Instance.GameMode != (Object)null) ? Singleton<GameManager>.Instance.GameMode.GameState : E_GameState.Race)
		{
		case E_GameState.Result:
			ResultsEnter();
			break;
		case E_GameState.Podium:
			PodiumEnter();
			break;
		default:
			DefaultEnter();
			break;
		}
		if (!useLastSelection)
		{
			Selectable[] rawArray = (Selectable[])(object)m_buttons.RawArray;
			EnterDefaultSelection(rawArray, null);
		}
		else
		{
			SelectButtonOnEnter(null, useLastSelection: true);
		}
	}

	public override void OnPauseAction()
	{
		if (((Component)m_buttons[0]).gameObject.activeInHierarchy)
		{
			OnSubmitResume();
		}
	}

	public override void OnCancelAction()
	{
		if (((Component)m_buttons[0]).gameObject.activeInHierarchy)
		{
			OnSubmitResume();
		}
	}

	private void InitCycleNavigation()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		Navigation navigation = ((Selectable)m_buttons[0]).navigation;
		navigation.selectOnUp = (Selectable)(object)m_buttons[7];
		((Selectable)m_buttons[0]).navigation = navigation;
		navigation = ((Selectable)m_buttons[7]).navigation;
		navigation.selectOnDown = (Selectable)(object)m_buttons[0];
		((Selectable)m_buttons[7]).navigation = navigation;
	}

	private void DefaultEnter()
	{
		bool flag = !Singleton<GameConfigurator>.Instance.IsNetworkGame;
		if (flag)
		{
			Pause();
		}
		((Component)m_garfieldNext).gameObject.SetActive(false);
		((Component)m_garfieldPause).gameObject.SetActive(true);
		((Component)m_backButton).gameObject.SetActive(true);
		((Component)m_buttons[0]).gameObject.SetActive(true);
		((Component)m_buttons[4]).gameObject.SetActive(true);
		((Component)m_buttons[5]).gameObject.SetActive(true);
		((Component)m_buttons[7]).gameObject.SetActive(true);
		if ((Singleton<GameConfigurator>.Instance.GameModeType != E_GameModeType.CHAMPIONSHIP) & flag)
		{
			((Component)m_buttons[1]).gameObject.SetActive(true);
			((Component)m_buttons[2]).gameObject.SetActive(true);
			((Component)m_buttons[3]).gameObject.SetActive(true);
		}
	}

	private void ResultsEnter()
	{
		Unpause();
		E_GameModeType gameModeType = Singleton<GameConfigurator>.Instance.GameModeType;
		if (gameModeType == E_GameModeType.CHAMPIONSHIP && Singleton<GameConfigurator>.Instance.CurrentTrackIndex == 3)
		{
			OnSubmitNextRace();
			return;
		}
		((Component)m_garfieldNext).gameObject.SetActive(true);
		((Component)m_garfieldPause).gameObject.SetActive(false);
		((Component)m_backButton).gameObject.SetActive(false);
		if (gameModeType == E_GameModeType.CHAMPIONSHIP)
		{
			((Component)m_buttons[6]).gameObject.SetActive(true);
			((Component)m_buttons[7]).gameObject.SetActive(true);
			return;
		}
		bool isDisconnected = GkNetMgr.Instance.IsDisconnected;
		((Component)m_buttons[1]).gameObject.SetActive(isDisconnected);
		((Component)m_buttons[2]).gameObject.SetActive(true);
		((Component)m_buttons[3]).gameObject.SetActive(isDisconnected);
		((Component)m_buttons[7]).gameObject.SetActive(true);
	}

	private void PodiumEnter()
	{
		Unpause();
		((Component)m_garfieldNext).gameObject.SetActive(true);
		((Component)m_garfieldPause).gameObject.SetActive(false);
		((Component)m_backButton).gameObject.SetActive(false);
		((Component)m_buttons[2]).gameObject.SetActive(true);
		((Component)m_buttons[7]).gameObject.SetActive(true);
		((TMP_Text)m_buttonsLabels[2]).text = Localization.instance.Get("HUD_PAUSE_NEXT_GRAND_PRIX");
	}

	private void Pause()
	{
		TimeManager.Pause();
		((Component)((TMP_Text)m_pauseLabel).transform.parent).gameObject.SetActive(true);
		foreach (Driver value in Singleton<GameManager>.Instance.GameMode.Drivers.Values)
		{
			Kart kart = value.Kart;
			if (Object.op_Implicit((Object)(object)Singleton<GameManager>.Instance.SoundManager) && Object.op_Implicit((Object)(object)kart))
			{
				KartSound kartSound = kart.KartSound;
				if (Object.op_Implicit((Object)(object)kartSound))
				{
					kartSound.PauseSounds(_Pause: true);
				}
			}
		}
	}

	private void Unpause()
	{
		TimeManager.Unpause();
		((Component)((TMP_Text)m_pauseLabel).transform.parent).gameObject.SetActive(false);
		if ((((Object)(object)Singleton<GameManager>.Instance.GameMode != (Object)null) ? Singleton<GameManager>.Instance.GameMode.GameState : E_GameState.Race) == E_GameState.Podium)
		{
			return;
		}
		foreach (Driver value in Singleton<GameManager>.Instance.GameMode.Drivers.Values)
		{
			Kart kart = value.Kart;
			if (Object.op_Implicit((Object)(object)Singleton<GameManager>.Instance.SoundManager) && Object.op_Implicit((Object)(object)kart))
			{
				KartSound kartSound = kart.KartSound;
				if (Object.op_Implicit((Object)(object)kartSound))
				{
					kartSound.PauseSounds(_Pause: false);
				}
			}
		}
	}

	private void SetLocalizationTexts()
	{
		Localization instance = Localization.instance;
		if (!((Object)(object)instance == (Object)null))
		{
			((TMP_Text)m_pauseLabel).text = instance.Get("MENU_TUTO_PAUSE");
			((TMP_Text)m_buttonsLabels[0]).text = instance.Get("HUD_PAUSE_RESUME");
			((TMP_Text)m_buttonsLabels[1]).text = instance.Get("HUD_QUITCHAMPIONSHIP_RECOMMENCER");
			((TMP_Text)m_buttonsLabels[2]).text = instance.Get("HUD_QUITRACE_CHANGECIRCUIT");
			((TMP_Text)m_buttonsLabels[3]).text = instance.Get("HUD_QUITRACE_CHANGEPERSONAGE");
			((TMP_Text)m_buttonsLabels[4]).text = instance.Get("MENU_BT_TUTO");
			((TMP_Text)m_buttonsLabels[5]).text = instance.Get("HUD_PAUSE_OPTIONS");
			((TMP_Text)m_buttonsLabels[6]).text = instance.Get("HUD_QUITCHAMPIONSHIP_CIRCUITSUIVANT");
			((TMP_Text)m_buttonsLabels[7]).text = instance.Get("HUD_PAUSE_QUIT");
		}
	}
}
