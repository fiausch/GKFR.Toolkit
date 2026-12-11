using System;
using Aube;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MenuHDMain : AbstractMenuHD
{
	[Serializable]
	private class ButtonsArray : EnumArray<BUTTON, Button>
	{
	}

	[Serializable]
	private class ButtonTextsArray : EnumArray<BUTTON, TextMeshProUGUI>
	{
	}

	private enum BUTTON
	{
		PLAY,
		GARAGE,
		RANKING,
		GALLERY,
		TUTORIAL,
		OPTIONS,
		CREDITS,
		QUIT
	}

	[SerializeField]
	private ButtonsArray m_buttons;

	[SerializeField]
	private ButtonTextsArray m_buttonsLabels;

	public void OnSubmitPlay()
	{
		AskNextMenu(PAGE.GAMETYPE_MENU, this);
	}

	public void OnSubmitGarage()
	{
		MenuHDKartSelection.Garage = true;
		AskNextMenu(PAGE.KART_SELECTION_SOLO, this);
	}

	public void OnSubmitRanking()
	{
		AskNextMenu(PAGE.LEADERBOARD_SELECTION, this);
	}

	public void OnSubmitGallery()
	{
		AskNextMenu(PAGE.GALLERY, this);
	}

	public void OnSubmitTutorial()
	{
		AskNextMenu(PAGE.TUTORIAL, this);
	}

	public void OnSubmitOptions()
	{
		AskNextMenu(PAGE.OPTIONS, this);
	}

	public void OnSubmitCredits()
	{
		AskNextMenu(PAGE.CREDITS, this);
	}

	public void OnSubmitQuit()
	{
		Application.Quit();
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
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		base.Init(playerId, cam);
		((UnityEvent)m_buttons[0].onClick).AddListener((UnityAction)OnSubmitPlay);
		((UnityEvent)m_buttons[1].onClick).AddListener((UnityAction)OnSubmitGarage);
		((UnityEvent)m_buttons[2].onClick).AddListener((UnityAction)OnSubmitRanking);
		((UnityEvent)m_buttons[3].onClick).AddListener((UnityAction)OnSubmitGallery);
		((UnityEvent)m_buttons[4].onClick).AddListener((UnityAction)OnSubmitTutorial);
		((UnityEvent)m_buttons[5].onClick).AddListener((UnityAction)OnSubmitOptions);
		((UnityEvent)m_buttons[6].onClick).AddListener((UnityAction)OnSubmitCredits);
		((UnityEvent)m_buttons[7].onClick).AddListener((UnityAction)OnSubmitQuit);
		for (int i = 0; i < m_buttons.Length; i++)
		{
			((Selectable)m_buttons[i]).navigation = GetSelectableNavigation<Button>(m_buttons.RawArray, i);
		}
		Navigation navigation = ((Selectable)m_buttons[0]).navigation;
		navigation.selectOnUp = (Selectable)(object)m_buttons[7];
		((Selectable)m_buttons[0]).navigation = navigation;
		Navigation navigation2 = ((Selectable)m_buttons[7]).navigation;
		navigation2.selectOnDown = (Selectable)(object)m_buttons[0];
		((Selectable)m_buttons[7]).navigation = navigation2;
	}

	private void OnCloseNewsPopup(PopupHD.CLOSE_REASON reason)
	{
		if (reason == PopupHD.CLOSE_REASON.VALIDATE)
		{
			Singleton<GameSaveManager>.Instance.SetNewsPopupShown(value: true, pSave: true);
		}
	}

	public override void Enter(bool useLastSelection)
	{
		base.Enter(useLastSelection);
		GkInputModule instance = GkInputModule.Instance;
		instance.SecondaryAction = (GkInputModule.ActionEvent)Delegate.Combine(instance.SecondaryAction, new GkInputModule.ActionEvent(OnSecondary));
		Singleton<GameConfigurator>.Instance.NbLocalPlayers = 1;
		InputManager.ResetPlayerInput();
		if ((Object)(object)Aube.Singleton<ControllerManager>.Instance != (Object)null)
		{
			Aube.Singleton<ControllerManager>.Instance.EnableSingleModeForSwitchApplet = true;
		}
		SelectButtonOnEnter((Selectable)(object)m_buttons[0], useLastSelection);
		SetLocalizationTexts();
		if (!Singleton<GameSaveManager>.Instance.GetNewsPopupShown())
		{
			PopupManager.OpenPopup(Localization.instance.Get("POPUP_WELCOME_UNSKIPABLE_RANKING_ONLINE_CONTENT"), PopupHD.POPUP_TYPE.NEWS_LOCK_VALIDATE, PopupHD.POPUP_PRIORITY.NORMAL, null, OnCloseNewsPopup, 5f, Localization.instance.Get("POPUP_WELCOME_UNSKIPABLE_TITLE"));
		}
	}

	public override void Exit()
	{
		base.Exit();
		GkInputModule instance = GkInputModule.Instance;
		instance.SecondaryAction = (GkInputModule.ActionEvent)Delegate.Remove(instance.SecondaryAction, new GkInputModule.ActionEvent(OnSecondary));
	}

	private void SetLocalizationTexts()
	{
		Localization instance = Localization.instance;
		if (!((Object)(object)instance == (Object)null))
		{
			((TMP_Text)m_buttonsLabels[0]).text = instance.Get("MENU_MAIN_PLAY");
			((TMP_Text)m_buttonsLabels[1]).text = instance.Get("MENU_MAIN_GARAGE");
			((TMP_Text)m_buttonsLabels[2]).text = instance.Get("MENU_MAIN_RANKING");
			((TMP_Text)m_buttonsLabels[3]).text = instance.Get("MENU_MAIN_GALLERY");
			((TMP_Text)m_buttonsLabels[4]).text = instance.Get("MENU_MAIN_TUTO");
			((TMP_Text)m_buttonsLabels[5]).text = instance.Get("MENU_MAIN_OPTIONS");
			((TMP_Text)m_buttonsLabels[6]).text = instance.Get("MENU_MAIN_CREDITS");
			((TMP_Text)m_buttonsLabels[7]).text = instance.Get("MENU_MAIN_QUIT");
		}
	}

	private void OnSecondary(int playerId, BaseEventData eventData)
	{
		_ = MenuManager.CurrentPage;
		_ = 10;
	}
}
