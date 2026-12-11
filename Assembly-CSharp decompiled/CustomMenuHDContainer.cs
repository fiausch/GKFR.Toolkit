using System;
using UnityEngine;

public class CustomMenuHDContainer : MenuHDContainer
{
	[SerializeField]
	[Tooltip("0 = main camera, 1 = player1 camera, 2 = player2 camera, etc.")]
	protected int playerCameraId;

	public override void Init()
	{
		base.Init();
		if ((Object)(object)m_mainMenu == (Object)null)
		{
			m_mainMenu = ((Component)this).GetComponent<AbstractMenuHD>();
		}
		m_mainMenu.Init(0, GetCurrentCamera());
		AbstractMenuHD mainMenu = m_mainMenu;
		mainMenu.AskNextMenu = (AbstractMenuHD.AskNext)Delegate.Combine(mainMenu.AskNextMenu, new AbstractMenuHD.AskNext(OnAskNextMenu));
		AbstractMenuHD mainMenu2 = m_mainMenu;
		mainMenu2.AskPreviousMenu = (AbstractMenuHD.AskPrevious)Delegate.Combine(mainMenu2.AskPreviousMenu, new AbstractMenuHD.AskPrevious(OnAskPreviousMenu));
	}

	public override void Enter(bool previous)
	{
		((Component)GetCurrentCamera()).gameObject.SetActive(true);
		Show(value: true);
		m_mainMenu.Enter(previous && UseLastSelections);
	}

	public override void Exit()
	{
		m_mainMenu.Exit();
		Show(value: false);
		((Component)GetCurrentCamera()).gameObject.SetActive(false);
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

	private Camera GetCurrentCamera()
	{
		if (playerCameraId == 0)
		{
			return MenuHDContainer.s_mainCamera;
		}
		return MenuHDContainer.s_cameras[playerCameraId - 1];
	}
}
