using System;
using UnityEngine;

public class KartSelectionMenuHDContainer : SplitMenuHDContainer
{
	[SerializeField]
	protected GameObject m_previewCameraPrefab;

	[SerializeField]
	protected GameObject m_previewBuilderPrefab;

	protected Camera[] m_previewCameras;

	protected KartPreviewBuilder[] m_previewBuilders;

	protected bool m_startingRace;

	public override void Init()
	{
		base.Init();
		m_previewCameras = new Camera[m_playersMenus.Count];
		m_previewBuilders = new KartPreviewBuilder[m_playersMenus.Count];
		for (int i = 0; i < m_previewCameras.Length; i++)
		{
			int playerLayer = GetPlayerLayer(i);
			m_previewCameras[i] = Object.Instantiate<GameObject>(m_previewCameraPrefab, ((Component)this).transform).GetComponent<Camera>();
			m_previewCameras[i].cullingMask = 1 << playerLayer;
			((Behaviour)m_previewCameras[i]).enabled = true;
			((Component)m_previewCameras[i]).gameObject.SetActive(false);
			m_previewBuilders[i] = Object.Instantiate<GameObject>(m_previewBuilderPrefab, ((Component)this).transform).GetComponent<KartPreviewBuilder>();
			((Component)m_previewBuilders[i]).gameObject.SetLayerInHierarchy(playerLayer);
			((Component)m_previewBuilders[i]).gameObject.SetActive(false);
			MenuHDKartSelection menuHDKartSelection = (MenuHDKartSelection)m_playersMenus[i];
			((Component)menuHDKartSelection).gameObject.SetLayerInHierarchy(playerLayer);
			menuHDKartSelection.Container = this;
		}
		UpdateCameras(m_previewCameras.Length, m_previewCameras);
		for (int j = 0; j < m_playersMenus.Count; j++)
		{
			AbstractMenuHD abstractMenuHD = m_playersMenus[j];
			abstractMenuHD.AskNextMenu = (AbstractMenuHD.AskNext)Delegate.Combine(abstractMenuHD.AskNextMenu, new AbstractMenuHD.AskNext(OnAskNextMenu));
			AbstractMenuHD abstractMenuHD2 = m_playersMenus[j];
			abstractMenuHD2.AskPreviousMenu = (AbstractMenuHD.AskPrevious)Delegate.Combine(abstractMenuHD2.AskPreviousMenu, new AbstractMenuHD.AskPrevious(OnAskPreviousMenu));
		}
	}

	public override void Enter(bool previous)
	{
		m_startingRace = false;
		NbPlayers = Singleton<GameConfigurator>.Instance.NbLocalPlayers;
		GkInputModule.Instance.NbLocalPlayers = NbPlayers;
		for (int i = 0; i < NbPlayers; i++)
		{
			((Component)m_previewBuilders[i]).gameObject.SetActive(true);
			m_previewBuilders[i].Init(i);
			((Component)m_previewCameras[i]).gameObject.SetActive(true);
		}
		base.Enter(previous);
		for (int j = 0; j < NbPlayers; j++)
		{
			((Component)m_previewCameras[j]).GetComponent<Animator>().SetBool("Garage", MenuHDKartSelection.Garage);
		}
	}

	public override void Exit()
	{
		base.Exit();
		for (int i = 0; i < NbPlayers; i++)
		{
			((Component)m_previewCameras[i]).gameObject.SetActive(false);
			m_previewBuilders[i].DestroyKartPreview();
			((Component)m_previewBuilders[i]).gameObject.SetActive(false);
		}
		GkInputModule.Instance.NbLocalPlayers = 1;
	}

	public override void OnSubmitAction(int playerId)
	{
		if (playerId < NbPlayers)
		{
			m_playersMenus[playerId].OnSubmitAction();
		}
	}

	public override void OnCancelAction(int playerId)
	{
		if (playerId < NbPlayers)
		{
			m_playersMenus[playerId].OnCancelAction();
		}
	}

	public override void OnSecondaryAction(int playerId)
	{
		if (playerId < NbPlayers)
		{
			m_playersMenus[playerId].OnSecondaryAction();
		}
	}

	public override void OnTertiaryAction(int playerId)
	{
		if (playerId < NbPlayers)
		{
			m_playersMenus[playerId].OnTertiaryAction();
		}
	}

	public override void OnPauseAction(int playerId)
	{
		if (playerId < NbPlayers)
		{
			m_playersMenus[playerId].OnPauseAction();
		}
	}

	public override void OnPopupAction(int playerId)
	{
		if (playerId < NbPlayers && GkNetMgr.Instance.IsConnected)
		{
			PopupManager.OpenPopup("", PopupHD.POPUP_TYPE.HACK_RANKING, PopupHD.POPUP_PRIORITY.NORMAL, null, OnCloseNewsPopupPage1);
		}
	}

	private void OnCloseNewsPopupPage1(PopupHD.CLOSE_REASON reason)
	{
		if (reason == PopupHD.CLOSE_REASON.VALIDATE)
		{
			PopupManager.OpenPopup("", PopupHD.POPUP_TYPE.HACK_RANKING, PopupHD.POPUP_PRIORITY.NORMAL, null, OnCloseNewsPopupPage2, 1f);
		}
	}

	private void OnCloseNewsPopupPage2(PopupHD.CLOSE_REASON reason)
	{
		if (reason == PopupHD.CLOSE_REASON.VALIDATE)
		{
			PopupManager.OpenPopup("", PopupHD.POPUP_TYPE.HACK_RANKING, PopupHD.POPUP_PRIORITY.NORMAL, null, null, 2f);
		}
	}

	public void OnChangeSelectedItem(int playerId, MenuHDKartSelection.KartSelectionCarac caracs)
	{
		m_previewBuilders[playerId].Build(caracs.character.Owner, caracs.kart.Owner, ((Object)caracs.custom).name, ((Object)caracs.hat).name);
		((Component)m_previewBuilders[playerId]).gameObject.SetLayerInHierarchy(GetPlayerLayer(playerId));
	}

	public void SetAllPlayersReady()
	{
		for (int i = 0; i < NbPlayers; i++)
		{
			((MenuHDKartSelection)m_playersMenus[i]).PressStartRaceButton();
		}
	}

	protected int GetPlayerLayer(int playerId)
	{
		return LayerMask.NameToLayer("Player" + (playerId + 1));
	}

	protected override void OnAskNextMenu(PAGE nextPage, AbstractMenuHD askingMenu)
	{
		if (askingMenu.PlayerId >= NbPlayers)
		{
			return;
		}
		MenuHDKartSelection menuHDKartSelection = (MenuHDKartSelection)askingMenu;
		if (menuHDKartSelection.Ready)
		{
			menuHDKartSelection.SetReadyState(value: false);
			return;
		}
		menuHDKartSelection.SetReadyState(value: true);
		if (AreAllPlayersReady() && !m_startingRace)
		{
			m_startingRace = true;
			menuHDKartSelection.DontShowReadyImage();
			GameManager.StartFirstRace();
		}
	}

	protected override void OnAskPreviousMenu(AbstractMenuHD askingMenu)
	{
		if (askingMenu.PlayerId < NbPlayers && askingMenu.PlayerId == 0)
		{
			MenuManager.OrderPreviousMenu(m_previousPage);
		}
	}

	protected bool AreAllPlayersReady()
	{
		for (int i = 0; i < NbPlayers; i++)
		{
			if (!((MenuHDKartSelection)m_playersMenus[i]).Ready)
			{
				return false;
			}
		}
		return true;
	}
}
