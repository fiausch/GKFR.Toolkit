using System;
using UnityEngine;

public class HUDMenuHDContainer : SplitMenuHDContainer
{
	protected bool m_inPause;

	public void SelectHUD()
	{
		PAGE hUDPage;
		if (m_playersMenus.Count == 1)
		{
			hUDPage = PAGE.RACE_HUD_SOLO;
		}
		else
		{
			hUDPage = ((m_playersMenus.Count != 2) ? PAGE.RACE_HUD_SPLIT_MULTI : PAGE.RACE_HUD_SPLIT_DUO);
		}
		HUDInGameHD.HUDPage = hUDPage;
		HUDInGameHD.RaceHUD = this;
		HUDInGameHD.CommonHUD = (MenuHDCommonRaceHUD)m_mainMenu;
		for (int i = 0; i < m_playersMenus.Count; i++)
		{
			HUDInGameHD.PlayersHUD_split[i] = (MenuHDPlayerRaceHUD)m_playersMenus[i];
		}
		NbPlayers = Singleton<GameConfigurator>.Instance.NbLocalPlayers;
	}

	public void ExitRace()
	{
		if (m_inPause)
		{
			Show(value: true);
			m_inPause = false;
			Show(value: false);
		}
	}

	public override void Init()
	{
		if (m_playersMenus.Count == 1)
		{
			HUDInGameHD.SoloHUDContainer = this;
		}
		else if (m_playersMenus.Count == 2)
		{
			HUDInGameHD.DuoHUDContainer = this;
		}
		else
		{
			HUDInGameHD.MultiHUDContainer = this;
		}
		base.Init();
		AbstractMenuHD mainMenu = m_mainMenu;
		mainMenu.AskNextMenu = (AbstractMenuHD.AskNext)Delegate.Combine(mainMenu.AskNextMenu, new AbstractMenuHD.AskNext(OnAskNextMenu));
		AbstractMenuHD mainMenu2 = m_mainMenu;
		mainMenu2.AskPreviousMenu = (AbstractMenuHD.AskPrevious)Delegate.Combine(mainMenu2.AskPreviousMenu, new AbstractMenuHD.AskPrevious(OnAskPreviousMenu));
	}

	public override void Enter(bool previous)
	{
		base.Enter(previous);
		m_inPause = false;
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

	public override void Show(bool value)
	{
		if (!m_inPause)
		{
			base.Show(value);
			return;
		}
		((Behaviour)m_mainMenu.MenuCanvas).enabled = value;
		for (int i = 0; i < NbPlayers; i++)
		{
			((Behaviour)m_playersMenus[i].MenuCanvas).enabled = value;
		}
	}

	protected override void OnAskNextMenu(PAGE nextPage, AbstractMenuHD askingMenu)
	{
		m_inPause = nextPage == PAGE.PAUSE;
		MenuManager.OrderNextMenu(nextPage);
	}

	protected override void OnAskPreviousMenu(AbstractMenuHD askingMenu)
	{
		MenuManager.OrderPreviousMenu(m_previousPage);
	}
}
