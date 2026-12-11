using System;
using System.Collections;
using Aube;
using Aube.Relays;
using UnityEngine;
using UnityEngine.EventSystems;

public class MenuManager : UIManagerBase<PAGE, MenuArray>
{
	[Header("Menus & UI")]
	[SerializeField]
	[Tooltip("Main camera used to display UI. Take the whole screen.")]
	private Camera m_mainCamera;

	[SerializeField]
	[Tooltip("Other cameras used to display UI in splitscreen. Take only a portion of the screen.")]
	private Camera[] m_cameras;

	[SerializeField]
	private PAGE m_currentPage = PAGE.MAIN_MENU;

	[Header("Other")]
	[SerializeField]
	private Camera m_backgroundCamera;

	[Header("Popups")]
	[SerializeField]
	private PopupManager m_popupManager;

	private GkInputModule m_inputModule;

	private GkEventSystem m_eventSystem;

	private static Relay<PAGE> s_nextMenuRelay = new Relay<PAGE>();

	private static Relay<PAGE> s_previousMenuRelay = new Relay<PAGE>();

	private static Relay<PAGE> s_changeMenuRelay = new Relay<PAGE>();

	private static PAGE s_pageToOpen = PAGE.NONE;

	public static PAGE CurrentPage => Instance.m_currentPage;

	private new static MenuManager Instance => (MenuManager)Aube.Singleton<UIManagerBase<PAGE, MenuArray>>.Instance;

	private MenuHDContainer CurrentMenu { get; set; }

	public static void OrderNextMenu(PAGE nextPage)
	{
		Instance.NextMenu(nextPage);
	}

	public static void OrderPreviousMenu(PAGE previousPage)
	{
		Instance.PreviousMenu(previousPage);
	}

	public static void RegisterOnNextMenu(Action<PAGE> callback, bool value)
	{
		s_nextMenuRelay.RegisterListener(callback, value);
	}

	public static void RegisterOnPreviousMenu(Action<PAGE> callback, bool value)
	{
		s_previousMenuRelay.RegisterListener(callback, value);
	}

	public static void RegisterOnChangeMenu(Action<PAGE> callback, bool value)
	{
		s_changeMenuRelay.RegisterListener(callback, value);
	}

	public static bool IsHUD()
	{
		if (CurrentPage != PAGE.RACE_HUD_SOLO && CurrentPage != PAGE.RACE_HUD_SPLIT_DUO)
		{
			return CurrentPage == PAGE.RACE_HUD_SPLIT_MULTI;
		}
		return true;
	}

	public static PAGE GetCurrentKartSelection()
	{
		return Singleton<GameConfigurator>.Instance.NbLocalPlayers switch
		{
			1 => PAGE.KART_SELECTION_SOLO, 
			2 => PAGE.KART_SELECTION_SPLIT_DUO, 
			_ => PAGE.KART_SELECTION_SPLIT_MULTI, 
		};
	}

	public static void ShowPage(PAGE page, bool state)
	{
		MenuHDContainer page2 = Instance.GetPage<MenuHDContainer>(page);
		if (state)
		{
			page2.Enter();
		}
		else
		{
			page2.Exit();
		}
	}

	public static void ShowSplitCamera(int playerId, bool show)
	{
		Camera val = Instance.m_cameras[playerId];
		if (show && !((Component)val).gameObject.activeSelf)
		{
			((Component)val).gameObject.SetActive(true);
		}
		else if (!show && ((Component)val).gameObject.activeSelf)
		{
			((Component)val).gameObject.SetActive(false);
		}
	}

	public static void GoToMenuFromRace(PAGE page, string sceneToLoad = "MenuRoot")
	{
		s_pageToOpen = page;
		LoadingManager.LoadLevel(sceneToLoad, mustWait: false, OnStartLoading, OnStopLoading);
	}

	private static void OnStartLoading()
	{
		OrderPreviousMenu(PAGE.NONE);
	}

	private static void OnStopLoading()
	{
		OrderPreviousMenu(s_pageToOpen);
	}

	private void NextMenu(PAGE nextPage)
	{
		PAGE currentPage = m_currentPage;
		CurrentMenu.Exit();
		ChangeMenu(nextPage);
		CurrentMenu.Enter();
		CurrentMenu.PreviousPage = currentPage;
		s_nextMenuRelay.Dispatch(nextPage);
	}

	private void PreviousMenu(PAGE previousPage)
	{
		CurrentMenu.Exit();
		ChangeMenu(previousPage);
		CurrentMenu.Enter(previous: true);
		s_previousMenuRelay.Dispatch(previousPage);
	}

	protected override void Awake()
	{
		base.Awake();
		MenuHDContainer.SetCameras(m_mainCamera, m_cameras);
		((MonoBehaviour)this).StartCoroutine(LoadAllPages());
	}

	private IEnumerator LoadAllPages()
	{
		int i = 0;
		while (i < Count)
		{
			PAGE page = (PAGE)i;
			yield return ((MonoBehaviour)this).StartCoroutine(Load(page));
			MenuHDContainer page2 = GetPage<MenuHDContainer>(page);
			if (!((Object)(object)page2 == (Object)null))
			{
				((Component)page2).gameObject.SetActive(true);
				page2.Init();
			}
			int num = i + 1;
			i = num;
		}
		ChangeMenu(m_currentPage);
		CurrentMenu.Enter();
	}

	private void Start()
	{
		m_inputModule = GkInputModule.Instance;
		GkInputModule inputModule = m_inputModule;
		inputModule.SubmitAction = (GkInputModule.ActionEvent)Delegate.Combine(inputModule.SubmitAction, new GkInputModule.ActionEvent(OnSubmitAction));
		GkInputModule inputModule2 = m_inputModule;
		inputModule2.CancelAction = (GkInputModule.ActionEvent)Delegate.Combine(inputModule2.CancelAction, new GkInputModule.ActionEvent(OnCancelAction));
		GkInputModule inputModule3 = m_inputModule;
		inputModule3.SecondaryAction = (GkInputModule.ActionEvent)Delegate.Combine(inputModule3.SecondaryAction, new GkInputModule.ActionEvent(OnSecondaryAction));
		GkInputModule inputModule4 = m_inputModule;
		inputModule4.TertiaryAction = (GkInputModule.ActionEvent)Delegate.Combine(inputModule4.TertiaryAction, new GkInputModule.ActionEvent(OnTertiaryAction));
		GkInputModule inputModule5 = m_inputModule;
		inputModule5.PauseAction = (GkInputModule.ActionEvent)Delegate.Combine(inputModule5.PauseAction, new GkInputModule.ActionEvent(OnPauseAction));
		GkInputModule inputModule6 = m_inputModule;
		inputModule6.PopupAction = (GkInputModule.ActionEvent)Delegate.Combine(inputModule6.PopupAction, new GkInputModule.ActionEvent(OnPopupAction));
		m_eventSystem = GkEventSystem.Current;
	}

	private void ChangeMenu(PAGE page)
	{
		m_currentPage = page;
		CurrentMenu = GetPage<MenuHDContainer>(m_currentPage);
		m_eventSystem.DeselectAll();
		m_inputModule.ResetInputs();
		UpdateBackgroundCamera(page);
		s_changeMenuRelay.Dispatch(page);
	}

	private void OnSubmitAction(int playerId, BaseEventData eventData)
	{
		if (!((AbstractEventData)eventData).used)
		{
			if (m_popupManager.PopupActive)
			{
				m_popupManager.OnSubmitAction(playerId);
			}
			else
			{
				CurrentMenu?.OnSubmitAction(playerId);
			}
		}
	}

	private void OnCancelAction(int playerId, BaseEventData eventData)
	{
		if (!((AbstractEventData)eventData).used)
		{
			if (m_popupManager.PopupActive)
			{
				m_popupManager.OnCancelAction(playerId);
			}
			else
			{
				CurrentMenu?.OnCancelAction(playerId);
			}
		}
	}

	private void OnSecondaryAction(int playerId, BaseEventData eventData)
	{
		if (!((AbstractEventData)eventData).used)
		{
			if (m_popupManager.PopupActive)
			{
				m_popupManager.OnSecondaryAction(playerId);
			}
			else
			{
				CurrentMenu?.OnSecondaryAction(playerId);
			}
		}
	}

	private void OnTertiaryAction(int playerId, BaseEventData eventData)
	{
		if (!((AbstractEventData)eventData).used)
		{
			if (m_popupManager.PopupActive)
			{
				m_popupManager.OnTertiaryAction(playerId);
			}
			else
			{
				CurrentMenu?.OnTertiaryAction(playerId);
			}
		}
	}

	private void OnPauseAction(int playerId, BaseEventData eventData)
	{
		if (!((AbstractEventData)eventData).used)
		{
			if (m_popupManager.PopupActive)
			{
				m_popupManager.OnPauseAction(playerId);
			}
			else
			{
				CurrentMenu?.OnPauseAction(playerId);
			}
		}
	}

	private void OnPopupAction(int playerId, BaseEventData eventData)
	{
		if (!((AbstractEventData)eventData).used)
		{
			if (m_popupManager.PopupActive)
			{
				m_popupManager.OnPopupAction(playerId);
			}
			else
			{
				CurrentMenu?.OnPopupAction(playerId);
			}
		}
	}

	private void UpdateBackgroundCamera(PAGE page)
	{
		bool flag = page == PAGE.KART_SELECTION_SOLO || page == PAGE.KART_SELECTION_SPLIT_DUO || page == PAGE.KART_SELECTION_SPLIT_MULTI;
		bool flag2 = Singleton<GameManager>.Instance.GameMode is InGameGameMode;
		bool flag3 = page == PAGE.NONE;
		((Component)m_backgroundCamera).gameObject.SetActive(!flag && !flag2 && !flag3);
	}
}
