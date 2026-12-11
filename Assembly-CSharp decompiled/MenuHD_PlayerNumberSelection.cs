using System;
using Aube;
using Rewired;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class MenuHD_PlayerNumberSelection : AbstractMenuHD
{
	private enum BUTTON
	{
		TWOPLAYERS,
		THREEPLAYERS,
		FOURPLAYERS
	}

	[Serializable]
	private class ButtonsArray : EnumArray<BUTTON, BetterButton>
	{
	}

	[Serializable]
	private class ButtonsTextsArray : EnumArray<BUTTON, TextMeshProUGUI>
	{
	}

	protected MenuEntryPoint m_menuEntryPoint;

	[SerializeField]
	private ButtonsArray m_buttons;

	[SerializeField]
	private ButtonsTextsArray m_buttonsLabels;

	[SerializeField]
	private TextMeshProUGUI m_textTitle;

	[SerializeField]
	private TextMeshProUGUI m_textInfos;

	[SerializeField]
	private CommonMenuHeaderInfos m_header;

	public void OnSubmitTwoPlayers()
	{
		Singleton<GameConfigurator>.Instance.NbLocalPlayers = 2;
		FixControllerAssignation();
		NextMenu();
	}

	public void OnSubmitThreePlayers()
	{
		Singleton<GameConfigurator>.Instance.NbLocalPlayers = 3;
		FixControllerAssignation();
		NextMenu();
	}

	public void OnSubmitFourPlayers()
	{
		Singleton<GameConfigurator>.Instance.NbLocalPlayers = 4;
		FixControllerAssignation();
		NextMenu();
	}

	private void FixControllerAssignation()
	{
		ReInput.controllers.AutoAssignJoysticks();
		if (ReInput.players.GetPlayer(0).controllers.hasKeyboard)
		{
			return;
		}
		for (int i = 1; i < Singleton<GameConfigurator>.Instance.NbLocalPlayers; i++)
		{
			if (ReInput.players.GetPlayer(i).controllers.joystickCount == 0)
			{
				ReInput.players.GetPlayer(i).controllers.hasKeyboard = true;
				break;
			}
		}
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
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		base.Init(playerId, cam);
		((UnityEvent)((Button)m_buttons[0]).onClick).AddListener((UnityAction)OnSubmitTwoPlayers);
		((UnityEvent)((Button)m_buttons[1]).onClick).AddListener((UnityAction)OnSubmitThreePlayers);
		((UnityEvent)((Button)m_buttons[2]).onClick).AddListener((UnityAction)OnSubmitFourPlayers);
		for (int i = 0; i < m_buttons.Length; i++)
		{
			((Selectable)m_buttons[i]).navigation = GetSelectableNavigation<BetterButton>(m_buttons.RawArray, i);
		}
	}

	public override void Enter(bool useLastSelection)
	{
		base.Enter(useLastSelection);
		m_header.InitHeaderInfos(CommonMenuHeaderInfos.MENU_DEPTH.GAMETYPE);
		SelectButtonOnEnter((Selectable)(object)m_buttons[0], useLastSelection);
		SetLocalizationTexts();
	}

	public override void OnCancelAction()
	{
		InputManager.ResetPlayerInput();
		AskPreviousMenu(this);
	}

	private void ClosePopupChooseUser(PopupHD.CLOSE_REASON closeReason)
	{
	}

	private void NextMenu()
	{
		AskNextMenu(PAGE.GAMEMODE_MENU, this);
	}

	private void SetLocalizationTexts()
	{
		Localization instance = Localization.instance;
		if (!((Object)(object)instance == (Object)null))
		{
			((TMP_Text)m_buttonsLabels[0]).text = "2 " + instance.Get("MENU_PLAYERS");
			((TMP_Text)m_buttonsLabels[1]).text = "3 " + instance.Get("MENU_PLAYERS");
			((TMP_Text)m_buttonsLabels[2]).text = "4 " + instance.Get("MENU_PLAYERS");
			((TMP_Text)m_textTitle).text = instance.Get("MENU_PLAYERNUMBERSELECTION_TITLE");
			((TMP_Text)m_textInfos).text = instance.Get("MENU_PLAYERNUMBERSELECTION_INFO");
		}
	}
}
