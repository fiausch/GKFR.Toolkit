using UnityEngine;

public class SingleMenuHDContainer : MenuHDContainer
{
	public override void Init()
	{
		base.Init();
		if ((Object)(object)m_mainMenu == (Object)null)
		{
			m_mainMenu = ((Component)this).GetComponent<AbstractMenuHD>();
		}
		InitMainMenu();
	}

	public override void Enter(bool previous)
	{
		Show(value: true);
		m_mainMenu.Enter(previous && UseLastSelections);
	}

	public override void Exit()
	{
		m_mainMenu.Exit();
		Show(value: false);
	}

	public override void OnSubmitAction(int playerId)
	{
		m_mainMenu.OnSubmitAction();
	}

	public override void OnCancelAction(int playerId)
	{
		m_mainMenu.OnCancelAction();
	}

	public override void OnSecondaryAction(int playerId)
	{
		m_mainMenu.OnSecondaryAction();
	}

	public override void OnTertiaryAction(int playerId)
	{
		m_mainMenu.OnTertiaryAction();
	}

	public override void OnPauseAction(int playerId)
	{
		m_mainMenu.OnPauseAction();
	}

	public override void OnPopupAction(int playerId)
	{
		m_mainMenu.OnPopupAction();
	}

	protected override void OnAskNextMenu(PAGE nextPage, AbstractMenuHD askingMenu)
	{
		MenuManager.OrderNextMenu(nextPage);
	}

	protected override void OnAskPreviousMenu(AbstractMenuHD askingMenu)
	{
		MenuManager.OrderPreviousMenu(m_previousPage);
	}
}
