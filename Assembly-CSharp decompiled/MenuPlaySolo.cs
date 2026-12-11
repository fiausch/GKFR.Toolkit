using UnityEngine;

public class MenuPlaySolo : AbstractMenu
{
	public UIInput Input;

	private bool isEntered;

	public override void OnEnter()
	{
		isEntered = true;
		base.OnEnter();
		if ((Object)(object)Input != (Object)null)
		{
			Input.text = "";
			Input.defaultText = "";
			Input.maxChars = 8;
			Input.selected = false;
		}
		_ = GamePreferences.Multiplayer.Value;
		UIPanel[] componentsInChildren = ((Component)this).GetComponentsInChildren<UIPanel>(true);
		foreach (UIPanel uIPanel in componentsInChildren)
		{
			if (((Object)uIPanel).name == "PanelTimeTrial")
			{
				((Component)uIPanel).gameObject.SetActive(Singleton<GameConfigurator>.Instance.NbLocalPlayers > 1);
				break;
			}
		}
	}

	public override void OnExit()
	{
		if (isEntered)
		{
			OnSubmit();
		}
		base.OnExit();
	}

	public void OnButtonSingleRace()
	{
		OnSubmit();
		ActSwapMenu(EMenus.MENU_CHAMPIONSHIP);
		Singleton<GameConfigurator>.Instance.GameModeType = E_GameModeType.SINGLE;
	}

	public void OnButtonChampionship()
	{
		OnSubmit();
		ActSwapMenu(EMenus.MENU_CHAMPIONSHIP);
		Singleton<GameConfigurator>.Instance.GameModeType = E_GameModeType.CHAMPIONSHIP;
	}

	public void OnButtonTimeTrial()
	{
		OnSubmit();
		ActSwapMenu(EMenus.MENU_CHAMPIONSHIP);
		Singleton<GameConfigurator>.Instance.GameModeType = E_GameModeType.TIME_TRIAL;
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

	public override void ActSwapMenu(EMenus NextMenu)
	{
		if (!Singleton<GameSaveManager>.Instance.GetIsPremium() && NextMenu == EMenus.MENU_MULTI)
		{
			base.ActSwapMenu(EMenus.MENU_WELCOME);
		}
		else
		{
			base.ActSwapMenu(NextMenu);
		}
	}
}
