using System;
using Aube;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class MenuHDGameMode : AbstractMenuHD
{
	private enum BUTTON
	{
		SINGLERACE,
		CHAMPIONSHIP,
		TIMETRIAL
	}

	[Serializable]
	private class ButtonsArray : EnumArray<BUTTON, BetterButton>
	{
	}

	[Serializable]
	private class TabsArray : EnumArray<Difficulty, BetterToggle>
	{
	}

	[Serializable]
	private class ButtonTextsArray : EnumArray<BUTTON, TextMeshProUGUI>
	{
	}

	[Serializable]
	private class TabTextsArray : EnumArray<Difficulty, TextMeshProUGUI>
	{
	}

	protected MenuEntryPoint m_menuEntryPoint;

	private Difficulty m_savedDifficulty;

	private bool m_useSavedDifficulty;

	[SerializeField]
	private ButtonsArray m_buttons;

	[SerializeField]
	private TabsArray m_tabs;

	[SerializeField]
	private TextMeshProUGUI m_textInfos;

	[SerializeField]
	private CommonMenuHeaderInfos m_header;

	[SerializeField]
	private ButtonTextsArray m_buttonsLabels;

	[SerializeField]
	private TabTextsArray m_tabsLabels;

	private string m_currentGameModeDesc;

	private string m_currentDifficultyDesc;

	public void OnSubmitSingleRace()
	{
		Singleton<GameConfigurator>.Instance.GameModeType = E_GameModeType.SINGLE;
		AskNextMenu(PAGE.TRACKSELECTION_MENU, this);
	}

	public void OnSubmitChampionShip()
	{
		Singleton<GameConfigurator>.Instance.GameModeType = E_GameModeType.CHAMPIONSHIP;
		AskNextMenu(PAGE.TRACKSELECTION_MENU, this);
	}

	public void OnSubmitTimeTrial()
	{
		Singleton<GameConfigurator>.Instance.GameModeType = E_GameModeType.TIME_TRIAL;
		Singleton<GameConfigurator>.Instance.Difficulty = Difficulty.HARD;
		AskNextMenu(PAGE.TRACKSELECTION_MENU, this);
	}

	public void OnSelectSingleRaceButton()
	{
		for (int i = 0; i < m_tabs.Length; i++)
		{
			((Selectable)m_tabs[i]).interactable = true;
		}
		m_currentGameModeDesc = "MENU_BT_SINGLERACE";
		UpdateDescription(m_currentGameModeDesc, m_currentDifficultyDesc);
	}

	public void OnSelectChampionShipButton()
	{
		for (int i = 0; i < m_tabs.Length; i++)
		{
			((Selectable)m_tabs[i]).interactable = true;
		}
		if (m_useSavedDifficulty)
		{
			GkEventSystem.Current.SelectTab((Toggle)(object)m_tabs[(int)m_savedDifficulty]);
			m_useSavedDifficulty = false;
		}
		m_currentGameModeDesc = "MENU_BT_CHAMPIONAT";
		UpdateDescription(m_currentGameModeDesc, m_currentDifficultyDesc);
	}

	public void OnSelectTimeTrialButton()
	{
		m_savedDifficulty = Singleton<GameConfigurator>.Instance.Difficulty;
		m_useSavedDifficulty = true;
		for (int i = 0; i < m_tabs.Length; i++)
		{
			if ((Object)(object)m_tabs[i] == (Object)(object)m_tabs[2])
			{
				GkEventSystem.Current.SelectTab((Toggle)(object)m_tabs[i]);
			}
			else
			{
				((Selectable)m_tabs[i]).interactable = false;
			}
		}
		m_currentGameModeDesc = "MENU_TIME_TRIAL";
		UpdateDescription(m_currentGameModeDesc, m_currentDifficultyDesc);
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
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Expected Obj, but got Unknown
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Expected Obj, but got Unknown
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		base.Init(playerId, cam);
		((UnityEvent)((Button)m_buttons[0]).onClick).AddListener((UnityAction)OnSubmitSingleRace);
		((UnityEvent)((Button)m_buttons[1]).onClick).AddListener((UnityAction)OnSubmitChampionShip);
		((UnityEvent)((Button)m_buttons[2]).onClick).AddListener((UnityAction)OnSubmitTimeTrial);
		((UnityEvent)m_buttons[0].SelectAction).AddListener((UnityAction)OnSelectSingleRaceButton);
		((UnityEvent)m_buttons[1].SelectAction).AddListener((UnityAction)OnSelectChampionShipButton);
		((UnityEvent)m_buttons[2].SelectAction).AddListener((UnityAction)OnSelectTimeTrialButton);
		for (int i = 0; i < m_buttons.Length; i++)
		{
			((Selectable)m_buttons[i]).navigation = GetSelectableNavigation<BetterButton>(m_buttons.RawArray, i);
		}
	}

	public override void Enter(bool useLastSelection)
	{
		base.Enter(useLastSelection);
		m_header.InitHeaderInfos(CommonMenuHeaderInfos.MENU_DEPTH.GAMETYPE);
		if (Singleton<GameConfigurator>.Instance.NbLocalPlayers > 1)
		{
			((Selectable)m_buttons[2]).interactable = false;
		}
		else
		{
			((Selectable)m_buttons[2]).interactable = true;
		}
		SetLocalizationTexts();
		SelectButtonOnEnter((Selectable)(object)m_buttons[0], useLastSelection);
		SelectTabOnEnter((Toggle)(object)m_tabs[0], useLastSelection);
	}

	public override void OnCancelAction()
	{
		if (Singleton<GameConfigurator>.Instance.NbLocalPlayers > 1)
		{
			Singleton<GameConfigurator>.Instance.NbLocalPlayers = 1;
			Singleton<InputManager>.Instance.SetPreviousState(0);
		}
		AskPreviousMenu(this);
	}

	public void SetDifficultyEasy()
	{
		Singleton<GameConfigurator>.Instance.Difficulty = Difficulty.EASY;
		m_currentDifficultyDesc = "MENU_DIFFICULTY_EASY";
		UpdateDescription(m_currentGameModeDesc, m_currentDifficultyDesc);
	}

	public void SetDifficultyNormal()
	{
		Singleton<GameConfigurator>.Instance.Difficulty = Difficulty.NORMAL;
		m_currentDifficultyDesc = "MENU_DIFFICULTY_NORMAL";
		UpdateDescription(m_currentGameModeDesc, m_currentDifficultyDesc);
	}

	public void SetDifficultyHard()
	{
		Singleton<GameConfigurator>.Instance.Difficulty = Difficulty.HARD;
		m_currentDifficultyDesc = "MENU_DIFFICULTY_HARD";
		UpdateDescription(m_currentGameModeDesc, m_currentDifficultyDesc);
	}

	public void UpdateDescription(string keyGameMode, string keyDifficulty)
	{
		((TMP_Text)m_textInfos).text = Localization.instance.Get(keyGameMode + keyDifficulty);
	}

	private void SetLocalizationTexts()
	{
		Localization instance = Localization.instance;
		if (!((Object)(object)instance == (Object)null))
		{
			((TMP_Text)m_buttonsLabels[0]).text = instance.Get("MENU_SINGLE_RACE");
			((TMP_Text)m_buttonsLabels[1]).text = instance.Get("MENU_CHAMPIONSHIP");
			((TMP_Text)m_buttonsLabels[2]).text = instance.Get("MENU_TIME_TRIAL");
			((TMP_Text)m_tabsLabels[0]).text = instance.Get("MENU_DIFFICULTY_EASY");
			((TMP_Text)m_tabsLabels[1]).text = instance.Get("MENU_DIFFICULTY_NORMAL");
			((TMP_Text)m_tabsLabels[2]).text = instance.Get("MENU_DIFFICULTY_HARD");
		}
	}
}
