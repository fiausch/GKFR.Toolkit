using UnityEngine;

public class MenuSplitScreen : AbstractMenu
{
	public int nameLengthLimit = 8;

	public UIInput Input;

	public override void Awake()
	{
		base.Awake();
	}

	public override void OnEnter()
	{
		base.OnEnter();
		if ((Object)(object)Input != (Object)null)
		{
			Input.text = "";
			Input.defaultText = "";
			Input.maxChars = nameLengthLimit;
			Input.selected = false;
		}
	}

	public override void OnExit()
	{
		base.OnExit();
	}

	public void OnButtonPlayer2()
	{
		Singleton<GameConfigurator>.Instance.NbLocalPlayers = 2;
		ActSwapMenu(EMenus.MENU_SOLO);
	}

	public void OnButtonPlayer3()
	{
		Singleton<GameConfigurator>.Instance.NbLocalPlayers = 3;
		ActSwapMenu(EMenus.MENU_SOLO);
	}

	public void OnButtonPlayer4()
	{
		Singleton<GameConfigurator>.Instance.NbLocalPlayers = 4;
		ActSwapMenu(EMenus.MENU_SOLO);
	}

	public override void ActSwapMenu(EMenus NextMenu)
	{
		base.ActSwapMenu(NextMenu);
	}
}
