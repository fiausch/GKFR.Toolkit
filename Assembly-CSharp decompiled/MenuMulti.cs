using UnityEngine;

public class MenuMulti : AbstractMenu
{
	public int nameLengthLimit = 8;

	public UIInput Input;

	[SerializeField]
	private GameObject m_SplitButton;

	public override void Awake()
	{
		base.Awake();
	}

	public override void OnEnter()
	{
		base.OnEnter();
		if (GamePreferences.AnumanVersion.Value)
		{
			m_SplitButton.SetActive(false);
		}
		if ((Object)(object)Input != (Object)null)
		{
			Input.text = "";
			Input.defaultText = "";
			Input.maxChars = 8;
			Input.selected = false;
		}
	}

	public override void OnExit()
	{
		OnSubmit();
		base.OnExit();
	}

	public void OnButtonLocal()
	{
		Singleton<GameConfigurator>.Instance.NbLocalPlayers = 1;
		ActSwapMenu(EMenus.MENU_SOLO);
	}

	public void OnButtonOnLine()
	{
		Singleton<GameConfigurator>.Instance.NbLocalPlayers = 1;
		m_pMenuEntryPoint.StartLoadingPopup();
	}

	public void OnButtonSplit()
	{
		Singleton<GameConfigurator>.Instance.NbLocalPlayers = 2;
		ActSwapMenu(EMenus.MENU_SPLITSCREEN);
	}

	public void SwapToMulti()
	{
		OnSubmit();
		ActSwapMenu(EMenus.MENU_MULTI_JOIN);
	}

	private void OnSubmit()
	{
		if ((Object)(object)Input != (Object)null)
		{
			string text = NGUITools.StripSymbols(Input.text).Trim();
			if (!string.IsNullOrEmpty(text) && text != "")
			{
				Singleton<GameSaveManager>.Instance.SetPseudo(text, save: true);
				Input.defaultText = text;
			}
			Input.selected = false;
		}
	}

	public override void Update()
	{
		_ = m_pMenuEntryPoint.PopupState;
		_ = 5;
	}

	public override void ActSwapMenu(EMenus NextMenu)
	{
		if (NextMenu == EMenus.MENU_WELCOME)
		{
			m_pMenuEntryPoint.SetState(EMenus.MENU_NONE);
			MenuManager.OrderPreviousMenu(PAGE.MAIN_MENU);
		}
		else
		{
			base.ActSwapMenu(NextMenu);
		}
	}

	protected override void OnNetworkEvent(GkNetMgr.Event evt)
	{
		switch (evt)
		{
		case GkNetMgr.Event.CONNECTION_SUCCEEDED:
			m_pMenuEntryPoint.StopLoadingPopup();
			SwapToMulti();
			break;
		case GkNetMgr.Event.CONNECTION_FAILED:
			m_pMenuEntryPoint.StopLoadingPopup();
			m_pMenuEntryPoint.ShowPopup(EPopUps.POPUP_DIALOG, "MENU_POPUP_ERROR_FAIL_CONNECTION", bSound: false);
			break;
		}
	}
}
