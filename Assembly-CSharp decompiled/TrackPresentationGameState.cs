using UnityEngine;

public class TrackPresentationGameState : GameState
{
	private const int TIME_LIMIT = 3;

	private const int DISPLAY_TIMER_LIMIT = 10;

	private float m_elapsedTime;

	private float m_buildConfigsTimer;

	private bool m_receivedAllNeededConfigs;

	private bool m_haveAllDriversBeenBuilt;

	private bool m_areLocalBonusEffectsLoaded;

	private bool m_areAllBonusEffectsLoaded;

	public override void Enter()
	{
		InitCamera();
		MenuManager.OrderNextMenu(PAGE.TRACK_PRESENTATION);
		Singleton<GameManager>.Instance.GameMode.MainMusic.Stop();
		Singleton<GameManager>.Instance.SoundManager.PlayMusic(ERaceMusicLoops.TrackPresentation);
		if (GkNetMgr.Instance.IsConnected)
		{
			m_haveAllDriversBeenBuilt = false;
			m_buildConfigsTimer = GkNetMgr.Instance.MaxWaitTimeAtSynchroPoint;
			foreach (Driver value in m_pGameMode.Drivers.Values)
			{
				if (value.IsHuman && value.IsRemote && !GkNetMgr.Instance.Players.ContainsKey(value.Id))
				{
					OnRoomPlayersChanged(value.Id, enteredRoom: false);
				}
			}
			GkNetMgr.Instance.RegisterRoomPlayersListener(OnRoomPlayersChanged, register: true);
			GkNetMgr.Instance.RegisterSynchronizationEndedListener(OnSynchronizationEnded, register: true);
			GkNetMgr.Instance.StartSynchronization(GkNetMgr.SynchroPoint.REACHED_TRACK_PRESENTATION);
			MenuManager.ShowPage(PAGE.MULTIPLAYER_ROOM, state: true);
		}
		else
		{
			m_haveAllDriversBeenBuilt = true;
			GameMode.StartScene();
			HUDInGameHD.TrackPresentation.RegisterStartRaceButtonClick(SwitchToCarPresentation, register: true);
		}
		ShowStartRaceButton(value: false);
	}

	public override void Exit()
	{
		HUDInGameHD.TrackPresentation.RegisterStartRaceButtonClick(SwitchToCarPresentation, register: false);
		GkNetMgr.Instance.RegisterSynchronizationEndedListener(OnSynchronizationEnded, register: false);
		GkNetMgr.Instance.RegisterRoomPlayersListener(OnRoomPlayersChanged, register: false);
		MenuManager.ShowPage(PAGE.MULTIPLAYER_ROOM, state: false);
	}

	public override void Update()
	{
		if (GkNetMgr.Instance.IsConnected && !m_receivedAllNeededConfigs)
		{
			GkNetMgr.Player value;
			if (GkNetMgr.Instance.IsMasterClient)
			{
				int nbLocalAisToCreate = (GameMode as InGameGameMode).NbLocalAisToCreate;
				int receivedBuildConfigsCount = GkNetMgr.Instance.GetReceivedBuildConfigsCount();
				if (Singleton<GameConfigurator>.Instance.NbLocalPlayers + nbLocalAisToCreate + receivedBuildConfigsCount == 8)
				{
					m_receivedAllNeededConfigs = true;
					GkNetMgr.Instance.CancelSynchronization();
					GkNetMgr.Instance.StartSynchronization(GkNetMgr.SynchroPoint.READY_TO_INSTANTIATE_DRIVERS);
				}
				else
				{
					m_buildConfigsTimer -= Time.deltaTime;
					if (m_buildConfigsTimer <= 0f)
					{
						GkNetMgr.Instance.KickPlayersThatHaveNotSentTheirBuildConfig();
						m_buildConfigsTimer = GkNetMgr.Instance.MaxWaitTimeAtSynchroPoint;
					}
				}
			}
			else if (GkNetMgr.Instance.Players.TryGetValue(GkNetMgr.Instance.MasterClientRoomId, out value) && value.SynchroPoint == GkNetMgr.SynchroPoint.READY_TO_INSTANTIATE_DRIVERS)
			{
				m_receivedAllNeededConfigs = true;
				GkNetMgr.Instance.CancelSynchronization();
				GkNetMgr.Instance.StartSynchronization(GkNetMgr.SynchroPoint.READY_TO_INSTANTIATE_DRIVERS);
			}
		}
		if (m_haveAllDriversBeenBuilt && !m_areLocalBonusEffectsLoaded)
		{
			bool areLocalBonusEffectsLoaded = true;
			foreach (Driver value2 in GameMode.Drivers.Values)
			{
				if (value2.IsLocal && !value2.Kart.GetBonusMgr().GetBonusEffectMgr().AreEffectsLoaded)
				{
					areLocalBonusEffectsLoaded = false;
					break;
				}
			}
			m_areLocalBonusEffectsLoaded = areLocalBonusEffectsLoaded;
			if (m_areLocalBonusEffectsLoaded)
			{
				if (GkNetMgr.Instance.IsDisconnected)
				{
					ShowStartRaceButton(value: true);
				}
				else
				{
					GkNetMgr.Instance.StartSynchronization(GkNetMgr.SynchroPoint.BONUS_EFFECTS_LOADED);
				}
			}
		}
		if (GkNetMgr.Instance.IsConnected && m_areAllBonusEffectsLoaded)
		{
			UpdateMultiplayerTimer();
		}
	}

	private void InitCamera()
	{
		CameraBase component = ((Component)Singleton<GameManager>.Instance.GameMode.GetLocalHumanDriver(0).Kart.AttachedCamera).GetComponent<CameraBase>();
		component.SwitchCamera(ECamState.Path, ECamState.TransCut);
		component.RegisterTransitionFinishedOnce(OnCameraTransitionFinished);
	}

	private void OnCameraTransitionFinished(ECamState state)
	{
		if (state == ECamState.Path)
		{
			LoadingManager.MustWait(mustWait: false);
		}
	}

	private void OnSynchronizationEnded(GkNetMgr.SynchroPoint point)
	{
		switch (point)
		{
		case GkNetMgr.SynchroPoint.READY_TO_INSTANTIATE_DRIVERS:
			GkNetMgr.Instance.InstantiateNewSceneGameObjects();
			GameMode.StartScene();
			m_haveAllDriversBeenBuilt = true;
			break;
		case GkNetMgr.SynchroPoint.BONUS_EFFECTS_LOADED:
			m_areAllBonusEffectsLoaded = true;
			break;
		case GkNetMgr.SynchroPoint.REACHED_TRACK_PRESENTATION:
			break;
		}
	}

	private void OnRoomPlayersChanged(int disconnectedPlayerId, bool enteredRoom)
	{
		if (enteredRoom || m_receivedAllNeededConfigs)
		{
			return;
		}
		GkNetMgr.Instance.DeleteDriverConfigsFromDriverId(disconnectedPlayerId);
		if (!GkNetMgr.Instance.IsMasterClient)
		{
			return;
		}
		int nbLocalAisToCreate = (GameMode as InGameGameMode).NbLocalAisToCreate;
		int num = 0;
		foreach (Driver value in GameMode.Drivers.Values)
		{
			if (value.IsAi)
			{
				num++;
			}
		}
		nbLocalAisToCreate -= num;
		while (nbLocalAisToCreate-- != 0)
		{
			(GameMode as InGameGameMode).CreateLocalAiDriver();
		}
	}

	private void UpdateMultiplayerTimer()
	{
		m_elapsedTime += Time.deltaTime;
		if (m_elapsedTime > -7f)
		{
			HUDInGameHD.TrackPresentation.SetTimer(3 - (int)m_elapsedTime);
			if (m_elapsedTime >= 3f)
			{
				SwitchToCarPresentation();
			}
		}
	}

	private void SwitchToCarPresentation()
	{
		GameMode.SetGameState(E_GameState.CarPresentation);
	}

	private void ShowStartRaceButton(bool value)
	{
		HUDInGameHD.TrackPresentation.ShowStartRaceButton(value);
	}
}
