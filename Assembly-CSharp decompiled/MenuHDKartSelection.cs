using System;
using Aube;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MenuHDKartSelection : AbstractMenuHD
{
	public enum KARTSELECT_TYPE
	{
		CHARACTER,
		KART,
		HAT,
		CUSTOM
	}

	public struct KartSelectionCarac
	{
		public CharacterCarac character;

		public KartCarac kart;

		public BonusCustom hat;

		public KartCustom custom;
	}

	[Header("Kart selection navigation")]
	[Tooltip("Top part of the kart selection menu")]
	[SerializeField]
	protected KartSelectionNavigation m_navigation;

	[Header("Kart selection infos")]
	[Tooltip("Bottom part of the kart selection menu")]
	[SerializeField]
	protected KartSelectionInfos m_infos;

	[Header("Garage Unlock infos")]
	[Tooltip("Right part, only for garage with info to unlock current item")]
	[SerializeField]
	protected KartSelectionUnlockInfos m_unlockInfos;

	[Header("Network")]
	[SerializeField]
	private TimerDisplay m_networkTimerDisplay;

	[Header("Other")]
	[SerializeField]
	protected InfoBox m_infoBox;

	[SerializeField]
	protected Image m_readyImage;

	[SerializeField]
	protected TextMeshProUGUI m_readyLabel;

	[SerializeField]
	protected CommonMenuHeaderInfos m_header;

	[SerializeField]
	protected InputBarButton m_readyButton;

	[SerializeField]
	protected InputBarButton m_showGamerCardButton;

	[SerializeField]
	protected InputBarButton m_showPlayerInvitButton;

	[SerializeField]
	protected GameObject m_backButton;

	protected bool m_canPressStartRaceButton = true;

	protected bool m_ready;

	public static bool Garage { get; set; }

	public KartSelectionMenuHDContainer Container { get; set; }

	public bool Ready => m_ready;

	public override void Init(int playerId, Camera cam)
	{
		base.Init(playerId, cam);
		m_navigation.PlayerId = playerId;
		m_navigation.InitButtons();
		m_navigation.InitNavigation(GetSelectableNavigation);
		m_backButton.SetActive(playerId == 0);
	}

	public override void Enter(bool useLastSelection)
	{
		base.Enter(useLastSelection);
		((Component)((Component)m_readyButton).transform.parent).gameObject.SetActive(!Garage);
		((TMP_Text)m_readyLabel).text = Localization.instance.Get("MENU_SHOP_READY");
		((Component)m_showPlayerInvitButton).gameObject.SetActive(false);
		((Component)m_showGamerCardButton).gameObject.SetActive(false);
		m_infoBox.Reset();
		m_header?.InitHeaderInfos();
		KartSelectionNavigation navigation = m_navigation;
		navigation.ChangeSelectedItem = (KartSelectionNavigation.ChangeItemEvent)Delegate.Combine(navigation.ChangeSelectedItem, new KartSelectionNavigation.ChangeItemEvent(OnChangeSelectedItem));
		m_navigation.Enter();
		m_infos.Enter();
		m_unlockInfos.Enter();
		SetStartRaceButtonActive(value: true);
		m_networkTimerDisplay.StopNetworkDisplay();
		EnterNetwork();
	}

	public override void Exit()
	{
		base.Exit();
		UpdatePlayerConfig();
		GkNetMgr.Instance.RegisterSynchronizationEndedListener(OnEndSynchronization, register: false);
		m_networkTimerDisplay.StopNetworkDisplay();
		m_infos.Exit();
		m_unlockInfos.Exit();
		m_navigation.Exit();
		KartSelectionNavigation navigation = m_navigation;
		navigation.ChangeSelectedItem = (KartSelectionNavigation.ChangeItemEvent)Delegate.Remove(navigation.ChangeSelectedItem, new KartSelectionNavigation.ChangeItemEvent(OnChangeSelectedItem));
		SetReadyState(value: false);
		Garage = false;
		MenuManager.ShowPage(PAGE.MULTIPLAYER_ROOM, state: false);
	}

	public override void OnCancelAction()
	{
		if (GkNetMgr.Instance.IsConnected)
		{
			UpdatePlayerConfig();
		}
		AskPreviousMenu(this);
	}

	public override void OnSubmitAction()
	{
		if (Garage)
		{
			return;
		}
		if (GkNetMgr.Instance.IsDisconnected)
		{
			if (!Ready)
			{
				PressStartRaceButton();
			}
			else
			{
				AskStartRace();
			}
		}
		else
		{
			PressStartRaceButton();
		}
	}

	public void SetReadyState(bool value)
	{
		m_ready = value;
		string localizationKey = (m_ready ? "MENU_INPUTBAR_CANCEL" : "MENU_INPUTBAR_VALIDATE");
		m_readyButton.ChangeText(localizationKey);
		GkEventSystem.Current.LockMoveInput(PlayerId, m_ready);
		((Component)m_readyImage).gameObject.SetActive(m_ready);
	}

	public void DontShowReadyImage()
	{
		((Component)m_readyImage).gameObject.SetActive(false);
	}

	public void PressStartRaceButton()
	{
		if (m_canPressStartRaceButton)
		{
			UpdatePlayerConfig();
			if (GkNetMgr.Instance.IsConnected)
			{
				SetStartRaceButtonActive(value: false);
				m_infoBox.SetText(Localization.instance.Get("NETWORK_WAITING_CLIENTS"));
				GkNetMgr.Instance.StartSynchronization(GkNetMgr.SynchroPoint.READY_TO_GO);
			}
			else
			{
				CheckForAchievements();
				AskStartRace();
			}
		}
	}

	protected void OnChangeSelectedItem(KartSelectionItem item, KartSelectionCarac caracs)
	{
		Container.OnChangeSelectedItem(PlayerId, caracs);
		m_infos.UpdateInfos(item, caracs);
		m_unlockInfos.OnChangeSelectedItem(item);
	}

	protected void SetStartRaceButtonActive(bool value)
	{
		m_canPressStartRaceButton = value;
		if (value)
		{
			m_readyButton.ShowNormal();
		}
		else
		{
			m_readyButton.ShowDisabled();
		}
	}

	protected void EnterNetwork()
	{
		if (GkNetMgr.Instance.IsConnected)
		{
			MenuManager.ShowPage(PAGE.MULTIPLAYER_ROOM, state: true);
			GkNetMgr.Instance.RegisterSynchronizationEndedListener(OnEndSynchronization, register: true);
			m_networkTimerDisplay.StartNetworkDisplay();
			UpdateStartRaceButtonForNetwork();
		}
	}

	protected void AskStartRace()
	{
		AskNextMenu(PAGE.NONE, this);
	}

	protected void UpdatePlayerConfig()
	{
		PlayerConfig playerConfig = Singleton<GameConfigurator>.Instance.GetPlayerConfig(PlayerId);
		playerConfig.Character = m_navigation.GetSelectedCarac<CharacterCarac>(KARTSELECT_TYPE.CHARACTER).Owner;
		playerConfig.Kart = m_navigation.GetSelectedCarac<KartCarac>(KARTSELECT_TYPE.KART).Owner;
		playerConfig.m_oHat = m_navigation.GetSelectedCarac<BonusCustom>(KARTSELECT_TYPE.HAT);
		playerConfig.m_oKartCustom = m_navigation.GetSelectedCarac<KartCustom>(KARTSELECT_TYPE.CUSTOM);
		if (Singleton<GameConfigurator>.Instance.NbLocalPlayers == 1)
		{
			Singleton<GameSaveManager>.Instance.SetPlayerConfig(playerConfig.Character, playerConfig.Kart, ((Object)playerConfig.m_oKartCustom).name, ((Object)playerConfig.m_oHat).name, save: true);
		}
	}

	protected void CheckForAchievements()
	{
		PlayerConfig playerConfig = Singleton<GameConfigurator>.Instance.GetPlayerConfig(PlayerId);
		if (GkUtils.IsPerfectCombination(m_navigation.GetSelectedCarac<CharacterCarac>(KARTSELECT_TYPE.CHARACTER), m_navigation.GetSelectedCarac<KartCarac>(KARTSELECT_TYPE.KART), playerConfig.m_oHat, playerConfig.m_oKartCustom))
		{
			Aube.Singleton<GkAchievementChecker>.Instance.CheckUnlock(AllAchievements.ACHIEVEMENT08);
			Singleton<GameSaveManager>.Instance.SetCombinationUsed((int)playerConfig.m_oKartCustom.Owner, value: true, save: true);
			if (Aube.Singleton<GkAchievementChecker>.Instance.CheckUnlock(AllAchievements.ACHIEVEMENT04))
			{
				Singleton<GameSaveManager>.Instance.Save();
			}
		}
	}

	protected void OnEndSynchronization(GkNetMgr.SynchroPoint point)
	{
		if (point == GkNetMgr.SynchroPoint.READY_TO_GO && GkNetMgr.Instance.Players.Count > 1)
		{
			GkNetMgr.Instance.StopTimer();
			if (GkNetMgr.Instance.IsMasterClient)
			{
				GkNetMgr.Instance.GoToRace();
			}
		}
	}

	protected override void OnNetworkEvent(GkNetMgr.Event evt)
	{
		switch (evt)
		{
		case GkNetMgr.Event.CONNECTION_LOST:
		case GkNetMgr.Event.CONNECTION_SUCCEEDED:
			GkNetMgr.Instance.HandleDisconnectOrKick(evt, isInMenu: true);
			break;
		case GkNetMgr.Event.MUST_GO_TO_RACE:
			UpdatePlayerConfig();
			GkNetMgr.Instance.CancelSynchronization();
			GameManager.StartFirstRace();
			break;
		case GkNetMgr.Event.OTHER_PLAYER_ENTERED_ROOM:
		case GkNetMgr.Event.OTHER_PLAYER_LEFT_ROOM:
			UpdateStartRaceButtonForNetwork();
			break;
		}
	}

	private void UpdateStartRaceButtonForNetwork()
	{
		SetStartRaceButtonActive(GkNetMgr.Instance.Players[GkNetMgr.Instance.LocalPlayerRoomId].SynchroPoint != GkNetMgr.SynchroPoint.READY_TO_GO && GkNetMgr.Instance.Players.Count > 1);
	}
}
