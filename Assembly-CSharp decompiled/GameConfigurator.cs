using System;
using System.Collections.Generic;
using UnityEngine;

public class GameConfigurator : Singleton<GameConfigurator>
{
	public const int MAX_NB_PLAYERS = 8;

	public const int MAX_NB_TRACKS_PER_CHAMPIONSHIP = 4;

	public const int MAX_LOCAL_PLAYERS = 4;

	private Difficulty m_eDifficulty;

	private PlayerConfigPrefabs m_pPlayerConfigPrefabs;

	private PlayerConfig[] m_pPlayerConfigs;

	private int m_iNbLocalPlayers = 1;

	private string _startScene = "MenuRoot";

	private AISettings _aiSettings;

	private GameSettings _gameSettings;

	private E_GameModeType _gameModeType;

	private ChampionShipData _championShipData;

	private PriceConfig m_pPriceConfig;

	private ChampionshipPass m_pChampionshipPass;

	private EMenus m_eMenuToLaunch;

	public RankingManager RankingManager;

	public bool m_bMobilePlatform;

	public Dictionary<int, PlayerData> PlayerDataList = new Dictionary<int, PlayerData>();

	public string ChartBoostAppID = "YOUR_APP_ID";

	public string ChartBoostAppSignature = "YOUR_APP_SIGNATURE";

	public string FacebookAppID = "YOUR_FACEBOOK_ID";

	public bool UseFlurry;

	private bool m_bShowDisconnectionPopup;

	public GraphicsSettings GraphicsSettings { get; set; }

	public GameSettings GameSettings
	{
		get
		{
			return _gameSettings;
		}
		set
		{
			_gameSettings = value;
		}
	}

	public string StartScene
	{
		get
		{
			return _startScene;
		}
		set
		{
			_startScene = value;
		}
	}

	public PlayerConfigPrefabs PlayerConfigPrefabs => m_pPlayerConfigPrefabs;

	public Difficulty Difficulty
	{
		get
		{
			return m_eDifficulty;
		}
		set
		{
			m_eDifficulty = value;
		}
	}

	public int NbLocalPlayers
	{
		get
		{
			return m_iNbLocalPlayers;
		}
		set
		{
			m_iNbLocalPlayers = value;
		}
	}

	public AISettings AISettings
	{
		get
		{
			return _aiSettings;
		}
		set
		{
			_aiSettings = value;
		}
	}

	public ChampionShipData ChampionShipData => _championShipData;

	public E_GameModeType GameModeType
	{
		get
		{
			return _gameModeType;
		}
		set
		{
			_gameModeType = value;
		}
	}

	public bool IsNetworkGame { get; set; }

	public int CurrentTrackIndex { get; set; }

	public PriceConfig PriceConfig => m_pPriceConfig;

	public ChampionshipPass ChampionshipPass
	{
		get
		{
			return m_pChampionshipPass;
		}
		set
		{
			m_pChampionshipPass = value;
		}
	}

	public EMenus MenuToLaunch
	{
		get
		{
			return m_eMenuToLaunch;
		}
		set
		{
			m_eMenuToLaunch = value;
		}
	}

	public bool ShowDisconnectionPopup
	{
		get
		{
			return m_bShowDisconnectionPopup;
		}
		set
		{
			m_bShowDisconnectionPopup = value;
		}
	}

	public void Init()
	{
		if (Singleton<GameSaveManager>.Instance.GetIsPremium())
		{
			m_eDifficulty = Difficulty.NORMAL;
		}
		else
		{
			m_eDifficulty = Difficulty.EASY;
		}
		m_pChampionshipPass = null;
		GameObject val = GameObject.Find("EntryPoint");
		m_pPlayerConfigPrefabs = val.GetComponent<PlayerConfigPrefabs>();
		m_pPlayerConfigs = val.GetComponentsInChildren<PlayerConfig>();
		PlayerConfig[] pPlayerConfigs = m_pPlayerConfigs;
		for (int i = 0; i < pPlayerConfigs.Length; i++)
		{
			pPlayerConfigs[i].Init();
		}
		m_iNbLocalPlayers = 1;
		m_pPriceConfig = val.GetComponent<PriceConfig>();
		m_eMenuToLaunch = EMenus.MENU_WELCOME;
		RankingManager = new RankingManager();
	}

	public static TrackId ToTrackEnum(string value, TrackId defaultValue = TrackId.NONE)
	{
		if (string.IsNullOrEmpty(value))
		{
			return defaultValue;
		}
		if (!Enum.TryParse<TrackId>(value, ignoreCase: true, out var result))
		{
			return defaultValue;
		}
		return result;
	}

	public void ResetChampionShip()
	{
		if (_gameModeType == E_GameModeType.CHAMPIONSHIP)
		{
			CurrentTrackIndex = 0;
		}
		RankingManager.Reset();
		PlayerDataList.Clear();
	}

	public void SetChampionshipData(bool _WithPass, int index)
	{
		foreach (ChampionShipData championShipData2 in PlayerGameEntities.ChampionShipDataList)
		{
			if (championShipData2 is ChampionShipData)
			{
				ChampionShipData championShipData = championShipData2;
				if (championShipData.Index == index)
				{
					SetChampionshipData(championShipData, _WithPass);
					break;
				}
			}
		}
	}

	public void SetChampionshipData(ChampionShipData _Data, bool _WithPass)
	{
		_championShipData = _Data;
		_championShipData.Localize();
		if (_WithPass)
		{
			m_pChampionshipPass = new ChampionshipPass();
			m_pChampionshipPass.State = EChampionshipPassState.Selected;
			m_pChampionshipPass.ChampionshipSelectionned = _Data;
			m_pChampionshipPass.Difficulty = m_eDifficulty;
		}
	}

	public void RestartChampionShipRace()
	{
		RankingManager.RestartRace();
	}

	public PlayerConfig GetPlayerConfig(int iLocalPlayerIndex = 0)
	{
		return m_pPlayerConfigs[iLocalPlayerIndex];
	}

	public int GetNumPlayerConfig()
	{
		return Mathf.Min(m_pPlayerConfigs.Length, 4);
	}
}
