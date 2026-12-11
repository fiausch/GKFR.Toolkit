using System;
using Aube;
using UnityEngine;

public abstract class MenuHDContainer : UIPageBase
{
	protected static PlayerSelection[] s_tmpSelections = new PlayerSelection[4];

	protected static Camera s_mainCamera;

	protected static Camera[] s_cameras;

	[SerializeField]
	protected bool m_useLastSelections = true;

	[SerializeField]
	protected AbstractMenuHD m_mainMenu;

	protected PAGE m_previousPage;

	public PAGE PreviousPage
	{
		get
		{
			return m_previousPage;
		}
		set
		{
			m_previousPage = value;
		}
	}

	public bool UseLastSelections => m_useLastSelections;

	public static void SetCameras(Camera mainCamera, Camera[] cameras)
	{
		s_mainCamera = mainCamera;
		s_cameras = cameras;
	}

	public abstract void Enter(bool previous = false);

	public abstract void Exit();

	public abstract void OnSubmitAction(int playerId);

	public abstract void OnCancelAction(int playerId);

	public abstract void OnSecondaryAction(int playerId);

	public abstract void OnTertiaryAction(int playerId);

	public abstract void OnPauseAction(int playerId);

	public abstract void OnPopupAction(int playerId);

	public virtual void Init()
	{
		RegisterStateListener(OnPageStateChange, register: true);
		Show(value: false);
	}

	protected virtual void OnDestroy()
	{
		RegisterStateListener(OnPageStateChange, register: false);
	}

	protected virtual void OnPageStateChange(UIPageBase page)
	{
	}

	protected abstract void OnAskNextMenu(PAGE nextPage, AbstractMenuHD askingMenu);

	protected abstract void OnAskPreviousMenu(AbstractMenuHD askingMenu);

	protected void InitMainMenu()
	{
		m_mainMenu.Init(0, s_mainCamera);
		AbstractMenuHD mainMenu = m_mainMenu;
		mainMenu.AskNextMenu = (AbstractMenuHD.AskNext)Delegate.Combine(mainMenu.AskNextMenu, new AbstractMenuHD.AskNext(OnAskNextMenu));
		AbstractMenuHD mainMenu2 = m_mainMenu;
		mainMenu2.AskPreviousMenu = (AbstractMenuHD.AskPrevious)Delegate.Combine(mainMenu2.AskPreviousMenu, new AbstractMenuHD.AskPrevious(OnAskPreviousMenu));
	}
}
