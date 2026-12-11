using UnityEngine;

public class GameManager : Singleton<GameManager>
{
	private GameMode m_pGameMode;

	public static readonly E_GameModeType FirstRealGameMode = E_GameModeType.SINGLE;

	public static readonly E_GameModeType LastRealGameMode = E_GameModeType.TIME_TRIAL;

	public GameMode GameMode
	{
		get
		{
			return m_pGameMode;
		}
		private set
		{
			m_pGameMode = value;
		}
	}

	public GameObject GameModeObject { get; private set; }

	public SoundManager SoundManager { get; set; }

	public GameManager()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected Obj, but got Unknown
		m_pGameMode = null;
		GameModeObject = new GameObject("Game Mode");
		Object.DontDestroyOnLoad((Object)(object)GameModeObject);
	}

	public void Reset()
	{
		if ((Object)(object)m_pGameMode != (Object)null)
		{
			m_pGameMode.Dispose();
			Object.Destroy((Object)(object)m_pGameMode);
			m_pGameMode = null;
			GkNetMgr.Instance.RefreshViewComponents(GameModeObject);
		}
	}

	public void LaunchGameMode()
	{
		switch (Singleton<GameConfigurator>.Instance.GameModeType)
		{
		case E_GameModeType.DEBUG:
			m_pGameMode = (GameMode)(object)GameModeObject.AddComponent(typeof(DebugGameMode));
			break;
		case E_GameModeType.DEBUG_AI:
			m_pGameMode = (GameMode)(object)GameModeObject.AddComponent(typeof(DebugAiGameMode));
			break;
		case E_GameModeType.SINGLE:
			m_pGameMode = (GameMode)(object)GameModeObject.AddComponent(typeof(SingleRaceGameMode));
			break;
		case E_GameModeType.CHAMPIONSHIP:
			m_pGameMode = (GameMode)(object)GameModeObject.AddComponent(typeof(ChampionShipGameMode));
			break;
		case E_GameModeType.TIME_TRIAL:
			m_pGameMode = (GameMode)(object)GameModeObject.AddComponent(typeof(TimeTrialGameMode));
			break;
		case E_GameModeType.TUTORIAL:
			m_pGameMode = (GameMode)(object)GameModeObject.AddComponent(typeof(TutorialGameMode));
			break;
		}
		GkNetMgr.Instance.RefreshViewComponents(GameModeObject);
	}

	public static void StartFirstRace()
	{
		Singleton<GameConfigurator>.Instance.ResetChampionShip();
		LoadingManager.LoadLevel(Singleton<GameConfigurator>.Instance.StartScene, mustWait: true, NextMenuNone);
	}

	public static void StartNextChampionshipRace()
	{
		Singleton<GameConfigurator>.Instance.CurrentTrackIndex++;
		if (Singleton<GameConfigurator>.Instance.CurrentTrackIndex < Singleton<GameConfigurator>.Instance.ChampionShipData.Tracks.Length)
		{
			Singleton<GameConfigurator>.Instance.RankingManager.ResetRace();
			Singleton<GameManager>.Instance.Reset();
			Singleton<GameConfigurator>.Instance.StartScene = Singleton<GameConfigurator>.Instance.ChampionShipData.Tracks[Singleton<GameConfigurator>.Instance.CurrentTrackIndex];
			Object.Destroy((Object)(object)GameObject.Find("Root"));
			LoadingManager.LoadLevel(Singleton<GameConfigurator>.Instance.StartScene, mustWait: true);
			MenuManager.OrderNextMenu(PAGE.NONE);
		}
		else
		{
			Singleton<GameManager>.Instance.GameMode.SetGameState(E_GameState.Podium);
		}
	}

	private static void NextMenuNone()
	{
		MenuManager.OrderNextMenu(PAGE.NONE);
	}
}
