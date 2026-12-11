using Aube;

public class ResultGameState : GameState
{
	public override void Enter()
	{
		if (GkNetMgr.Instance.IsDisconnectedOrMasterClient)
		{
			((InGameGameMode)m_pGameMode).UpdateScores();
		}
		if (GkNetMgr.Instance.IsConnected)
		{
			GkNetMgr.Instance.RegisterSynchronizationEndedListener(OnNetworkSynchro, register: true);
			GkNetMgr.Instance.StartSynchronization(GkNetMgr.SynchroPoint.RESULTS_RECEIVED);
		}
		else
		{
			ShowResults();
			Aube.Singleton<GkAchievementChecker>.Instance.CheckUnlock(AllAchievements.ACHIEVEMENT14);
		}
	}

	public override void Exit()
	{
		GkNetMgr.Instance.RegisterSynchronizationEndedListener(OnNetworkSynchro, register: false);
	}

	public override void Update()
	{
		if (!Singleton<GameManager>.Instance.SoundManager.SoundsList[3].isPlaying && !Singleton<GameManager>.Instance.SoundManager.SoundsList[4].isPlaying)
		{
			Singleton<GameManager>.Instance.SoundManager.PlayMusic(ERaceMusicLoops.InterRace);
		}
	}

	private void ShowResults()
	{
		((InGameGameMode)m_pGameMode).FillResults();
		if (MenuManager.CurrentPage == PAGE.PAUSE)
		{
			HUDInGameHD.RaceHUD.ExitRace();
		}
		if (Singleton<GameConfigurator>.Instance.GameModeType != E_GameModeType.TIME_TRIAL)
		{
			MenuManager.OrderNextMenu(PAGE.RACE_RESULTS);
		}
		else
		{
			MenuManager.OrderNextMenu(PAGE.TIME_TRIAL_RESULTS);
		}
	}

	private void OnNetworkSynchro(GkNetMgr.SynchroPoint point)
	{
		if (point == GkNetMgr.SynchroPoint.RESULTS_RECEIVED)
		{
			GkNetMgr.Instance.RegisterSynchronizationEndedListener(OnNetworkSynchro, register: false);
			ShowResults();
		}
	}
}
