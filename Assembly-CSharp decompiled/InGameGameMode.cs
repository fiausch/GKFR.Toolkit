using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using AssetBundles;
using Photon.Pun;
using UnityEngine;

public abstract class InGameGameMode : GameMode, IGkNetRpc
{
	public EVehiclePlacementState VehiclesPlacementState;

	protected GkAIManager _aiManager;

	protected Dictionary<int, Transform> StartPositions = new Dictionary<int, Transform>();

	protected bool m_hasRaceStarted;

	protected ChanceDispatcher _chanceDispatcher;

	private GameObject _start;

	private GameObject m_aiPaths;

	private const string BUNDLE_AI_NAME = "aiconfig";

	private const string PATHS_PART_NAME = "Paths";

	private int m_aiCreated;

	public bool HasRaceStarted => m_hasRaceStarted;

	public GkAIManager AIManager => _aiManager;

	public RcRace Race { get; private set; }

	public int NbLocalAisToCreate
	{
		get
		{
			if (GkNetMgr.Instance.IsMasterClient)
			{
				return 8 - GkNetMgr.Instance.Players.Count;
			}
			return 8 - Singleton<GameConfigurator>.Instance.NbLocalPlayers;
		}
	}

	public virtual void Start()
	{
		if (Singleton<GameConfigurator>.Instance.NbLocalPlayers <= 1)
		{
			return;
		}
		GameObject[] array = GameObject.FindGameObjectsWithTag("DisableOnSplitScreen");
		for (int i = 0; i < array.Length; i++)
		{
			array[i].SetActive(false);
		}
		GraphicsSettings graphicsSettings = Singleton<GameConfigurator>.Instance.GraphicsSettings;
		Renderer[] array2 = Object.FindObjectsOfType<Renderer>();
		for (int j = 0; j < array2.Length; j++)
		{
			Shader value = null;
			if (graphicsSettings.SplitShader.TryGetValue(array2[j].material.shader, out value))
			{
				array2[j].material.shader = value;
			}
		}
	}

	public override void InstantiateHud(Driver driver)
	{
		if (Singleton<GameConfigurator>.Instance.NbLocalPlayers == 1)
		{
			HUDInGameHD.SoloHUDContainer.SelectHUD();
		}
		else if (Singleton<GameConfigurator>.Instance.NbLocalPlayers == 2)
		{
			HUDInGameHD.DuoHUDContainer.SelectHUD();
		}
		else
		{
			HUDInGameHD.MultiHUDContainer.SelectHUD();
		}
		driver.Hud = HUDInGameHD.PlayersHUD_split[driver.LocalId];
		driver.Hud.Driver = driver;
		Kart kart = driver.Kart;
		MenuHDPlayerRaceHUD hud = kart.Hud;
		kart.HUDBonus = hud.Bonus;
		hud.HUDFade.ResetFade();
		hud.HUDFade.SetKart(kart);
	}

	public override void Awake()
	{
		base.Awake();
		Race = GameObject.Find("Race").GetComponent<RcRace>();
		_aiManager = new GkAIManager();
		_chanceDispatcher = new ChanceDispatcher();
		m_gameStates[0] = ((Component)this).gameObject.AddComponent<TrackPresentationGameState>();
		m_gameStates[0].GameMode = this;
		((Behaviour)m_gameStates[0]).enabled = false;
		m_gameStates[1] = ((Component)this).gameObject.AddComponent<CarPresentationGameState>();
		m_gameStates[1].GameMode = this;
		((Behaviour)m_gameStates[1]).enabled = false;
		m_gameStates[2] = ((Component)this).gameObject.AddComponent<StartGameState>();
		m_gameStates[2].GameMode = this;
		((Behaviour)m_gameStates[2]).enabled = false;
		m_gameStates[3] = ((Component)this).gameObject.AddComponent<RaceGameState>();
		m_gameStates[3].GameMode = this;
		((Behaviour)m_gameStates[3]).enabled = false;
		m_gameStates[4] = ((Component)this).gameObject.AddComponent<EndRaceGameState>();
		m_gameStates[4].GameMode = this;
		((Behaviour)m_gameStates[4]).enabled = false;
		m_gameStates[5] = ((Component)this).gameObject.AddComponent<ResultGameState>();
		m_gameStates[5].GameMode = this;
		((Behaviour)m_gameStates[5]).enabled = false;
	}

	public override void SetGameState(E_GameState newState)
	{
		base.SetGameState(newState);
		if (newState == E_GameState.Race)
		{
			m_hasRaceStarted = true;
		}
		else
		{
			_ = 5;
		}
	}

	public override void Dispose()
	{
		Object.Destroy((Object)(object)m_aiPaths);
		base.Dispose();
	}

	public virtual void Update()
	{
		if (m_hasRaceStarted)
		{
			_aiManager.Update();
		}
	}

	public override void StartScene()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		GkNetMgr.Instance.BuildDriversFromStoredConfig();
		SubscribeRaceEnd();
		((MonoBehaviour)this).StartCoroutine(CreateAIPaths());
		ChooseVehiclesRankForStartLine();
		ComputePlayerAdvantages();
		new GameObject
		{
			name = "Respawn Checker"
		}.AddComponent(typeof(RcRespawnChecker));
		Race.InitCatchUp();
		((Component)Race).gameObject.SetActive(true);
		Singleton<BonusMgr>.Instance.StartScene();
	}

	public override void CreatePlayers()
	{
		for (int i = 0; i < Singleton<GameConfigurator>.Instance.NbLocalPlayers; i++)
		{
			CreateLocalHumanDriver();
		}
		if (GkNetMgr.Instance.IsDisconnectedOrMasterClient)
		{
			int nbLocalAisToCreate = NbLocalAisToCreate;
			m_aiCreated = 0;
			for (int j = 0; j < nbLocalAisToCreate; j++)
			{
				CreateLocalAiDriver();
				m_aiCreated++;
			}
		}
	}

	public void CreateLocalAiDriver()
	{
		int num = -1;
		bool flag = true;
		int availableDriverId = GetAvailableDriverId(forAI: true);
		E_AILevel availableAiLevel = GetAvailableAiLevel();
		if (!CreateDriverForNextChampionshipRace(availableDriverId, num, flag, availableAiLevel))
		{
			_chanceDispatcher.DispatchAI(availableDriverId, availableAiLevel, out var vPerso, out var vKart, out var vHat, out var vKartCusto);
			CreatePlayer(vPerso, vKart, ((Object)vKartCusto).name, ((Object)vHat).name, 0, availableDriverId, num, lockk: true, flag, availableAiLevel);
		}
	}

	public virtual void ChooseVehiclesRankForStartLine()
	{
	}

	public abstract void ComputeVehiclesPositionsOnStartLineBasedOnRank();

	protected void SubscribeRaceEnd()
	{
		foreach (Driver value in m_drivers.Values)
		{
			if (value.IsHuman && value.IsLocal)
			{
				Kart kart = value.Kart;
				kart.OnRaceEnded = (Action<RcVehicle>)Delegate.Combine(kart.OnRaceEnded, new Action<RcVehicle>(OnLocalHumanDriverRaceEnded));
			}
			else
			{
				Kart kart2 = value.Kart;
				kart2.OnRaceEnded = (Action<RcVehicle>)Delegate.Combine(kart2.OnRaceEnded, new Action<RcVehicle>(OnIaNetDriverRaceEnded));
			}
		}
	}

	protected virtual void OnIaNetDriverRaceEnded(RcVehicle pVehicle)
	{
		PlayFinishAnimsAndSounds(pVehicle);
		int rank = pVehicle.RaceStats.GetRank();
		int iScore = Singleton<GameConfigurator>.Instance.GameSettings.ChampionShipScores[rank];
		DoSetDriverScore(pVehicle.GetVehicleId(), iScore);
		if (((Kart)pVehicle).Driver.IsHuman && GkNetMgr.Instance.IsMasterClient)
		{
			GkNetMgr.Instance.StartTimer(GkNetMgr.TimerState.END_OF_RACE);
		}
	}

	protected virtual void OnLocalHumanDriverRaceEnded(RcVehicle pVehicle)
	{
		int rank = pVehicle.RaceStats.GetRank();
		int iScore = Singleton<GameConfigurator>.Instance.GameSettings.ChampionShipScores[rank];
		DoSetDriverScore(pVehicle.GetVehicleId(), iScore);
		if (GkNetMgr.Instance.IsMasterClient)
		{
			GkNetMgr.Instance.StartTimer(GkNetMgr.TimerState.END_OF_RACE);
		}
	}

	protected void PlayFinishAnimsAndSounds(RcVehicle pVehicle)
	{
		int rank = pVehicle.RaceStats.GetRank();
		Kart kart = (Kart)pVehicle;
		if (rank == 0)
		{
			kart.KartSound.PlayVoice(KartSound.EVoices.Selection);
			kart.Anim.LaunchVictoryAnim(pLaunch: true);
		}
		else if (rank > 2)
		{
			kart.KartSound.PlayVoice(KartSound.EVoices.Bad);
			kart.Anim.LaunchDefeatAnim(pLaunch: true);
		}
		else
		{
			kart.KartSound.PlayVoice(KartSound.EVoices.Good);
			kart.Anim.LaunchSuccessAnim(pLaunch: true);
		}
	}

	public void OnPlayerDisconnected(Kart kart)
	{
		kart.OnRaceEnded = (Action<RcVehicle>)Delegate.Remove(kart.OnRaceEnded, new Action<RcVehicle>(OnLocalHumanDriverRaceEnded));
		kart.OnRaceEnded = (Action<RcVehicle>)Delegate.Combine(kart.OnRaceEnded, new Action<RcVehicle>(OnIaNetDriverRaceEnded));
	}

	public virtual void AddPlayerData(PlayerData pPlayerData)
	{
		Singleton<GameConfigurator>.Instance.PlayerDataList[pPlayerData.DriverId] = pPlayerData;
	}

	public void PlayEndOfRaceSound(bool bSuccess)
	{
		if (Object.op_Implicit((Object)(object)Singleton<GameManager>.Instance.SoundManager))
		{
			Singleton<GameManager>.Instance.SoundManager.PlaySound(bSuccess ? ERaceSounds.FinishGood : ERaceSounds.FinishBad);
		}
	}

	public void SetLocalPlayersReadyToRace()
	{
		VehiclesPlacementState = EVehiclePlacementState.ReadyPresentation;
	}

	public bool OnRpc(byte rpcId, object[] p)
	{
		if (rpcId == GkNetRpc.GetRpcId("DoSetInitialPlayerRank"))
		{
			DoSetInitialPlayerRank((int)p[0], (int)p[1]);
		}
		else if (rpcId == GkNetRpc.GetRpcId("DoComputePlayersRank"))
		{
			DoComputePlayersRank((bool)p[0], (bool)p[1]);
		}
		else if (rpcId == GkNetRpc.GetRpcId("DoRestartRanking"))
		{
			DoRestartRanking();
		}
		else
		{
			if (rpcId != GkNetRpc.GetRpcId("DoSetDriverScore"))
			{
				return false;
			}
			DoSetDriverScore((int)p[0], (int)p[1]);
		}
		return true;
	}

	public void SetInitialPlayerRank(int driverId, int iRank)
	{
		if (GkNetMgr.Instance.IsConnected)
		{
			GkNetMgr.Instance.Rpc((MonoBehaviour)(object)this, "DoSetInitialPlayerRank", (RpcTarget)0, driverId, iRank);
		}
		else
		{
			DoSetInitialPlayerRank(driverId, iRank);
		}
	}

	[PunRPC]
	public void DoSetInitialPlayerRank(int driverId, int iRank)
	{
		Singleton<GameConfigurator>.Instance.RankingManager.SetInitialRank(driverId, iRank);
	}

	public void ComputePlayersRank(bool bChampionship, bool compareScoreAndNotPosition)
	{
		if (GkNetMgr.Instance.IsConnected)
		{
			GkNetMgr.Instance.Rpc((MonoBehaviour)(object)this, "DoComputePlayersRank", (RpcTarget)0, bChampionship, compareScoreAndNotPosition);
		}
		else
		{
			DoComputePlayersRank(bChampionship, compareScoreAndNotPosition);
		}
	}

	[PunRPC]
	public void DoComputePlayersRank(bool bChampionship, bool compareScoreAndNotPosition)
	{
		Singleton<GameConfigurator>.Instance.RankingManager.ComputePositions(bChampionship, compareScoreAndNotPosition);
	}

	public void SetupDriversAndPortalsForRaceStart()
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		ComputeVehiclesPositionsOnStartLineBasedOnRank();
		foreach (Driver value in m_drivers.Values)
		{
			((Component)value).gameObject.SetActive(true);
			Kart kart = value.Kart;
			RcKinematicPhysic rcKinematicPhysic = (RcKinematicPhysic)kart.GetVehiclePhysic();
			rcKinematicPhysic.Init();
			rcKinematicPhysic.Teleport(StartPositions[value.Id].position, StartPositions[value.Id].rotation);
			kart.Enable(enable: true);
		}
		Driver.ClearStoredCollisions();
		Singleton<BonusMgr>.Instance.AllocateBonusEffectsViewIds();
		RcPortalTrigger[] array = Object.FindObjectsOfType<RcPortalTrigger>();
		for (int i = 0; i < array.Length; i++)
		{
			((Behaviour)array[i]).enabled = true;
		}
	}

	public void RestartRanking()
	{
		if (GkNetMgr.Instance.IsConnected)
		{
			GkNetMgr.Instance.Rpc((MonoBehaviour)(object)this, "DoRestartRanking", (RpcTarget)0);
		}
		else
		{
			DoRestartRanking();
		}
	}

	[PunRPC]
	public void DoRestartRanking()
	{
		Singleton<GameConfigurator>.Instance.RankingManager.RestartRace();
	}

	public void SetDriverScore(int driverId, int iScore)
	{
		if (GkNetMgr.Instance.IsConnected)
		{
			GkNetMgr.Instance.Rpc((MonoBehaviour)(object)this, "DoSetDriverScore", (RpcTarget)0, driverId, iScore);
		}
		else
		{
			DoSetDriverScore(driverId, iScore);
		}
	}

	[PunRPC]
	public void DoSetDriverScore(int driverId, int iScore)
	{
		Singleton<GameConfigurator>.Instance.RankingManager.SetDriverScore(driverId, iScore);
	}

	public virtual void FillResults()
	{
		for (int i = 0; i < Singleton<GameConfigurator>.Instance.NbLocalPlayers; i++)
		{
			Singleton<GameManager>.Instance.GameMode.GetLocalHumanDriver(i).Hud.EndRace();
		}
	}

	public virtual void UpdateScores()
	{
	}

	private IEnumerator CreateAIPaths()
	{
		string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(Singleton<GameConfigurator>.Instance.StartScene);
		AssetBundleLoadAssetOperation request = AssetBundleManager.LoadAssetAsync("aiconfig", "Paths" + fileNameWithoutExtension, typeof(GameObject));
		yield return request;
		if (request != null)
		{
			m_aiPaths = Object.Instantiate<GameObject>(request.GetAsset<GameObject>());
		}
	}

	private int GetAvailableDriverId(bool forAI = false)
	{
		int num = -1;
		if (forAI && GkNetMgr.Instance.IsConnected)
		{
			int num2 = 0;
			foreach (PlayerData value in Singleton<GameConfigurator>.Instance.PlayerDataList.Values)
			{
				if (!value.IsConnected)
				{
					num2++;
					if (m_aiCreated < num2)
					{
						num = value.DriverId;
						break;
					}
				}
			}
			if (num != -1)
			{
				return num;
			}
		}
		for (num = (GkNetMgr.Instance.IsConnected ? 1 : 0); GkNetMgr.Instance.Players.ContainsKey(num) || Drivers.ContainsKey(num); num++)
		{
		}
		return num;
	}

	private E_AILevel GetAvailableAiLevel()
	{
		int num = 2;
		int num2 = 3;
		foreach (Driver value in Drivers.Values)
		{
			if (value.IsAi)
			{
				if (value.AiLevel == E_AILevel.GOOD)
				{
					num--;
				}
				else if (value.AiLevel == E_AILevel.AVERAGE)
				{
					num2--;
				}
			}
		}
		if (num > 0)
		{
			return E_AILevel.GOOD;
		}
		if (num2 > 0)
		{
			return E_AILevel.AVERAGE;
		}
		return E_AILevel.BAD;
	}

	private bool CreateDriverForNextChampionshipRace(int driverId, int localHumanDriverId, bool isAi, E_AILevel aiLevel)
	{
		if (Singleton<GameConfigurator>.Instance.PlayerDataList.ContainsKey(driverId))
		{
			PlayerData playerData = Singleton<GameConfigurator>.Instance.PlayerDataList[driverId];
			CreatePlayer(playerData.Character, playerData.Kart, playerData.Custom, playerData.Hat, playerData.NbStars, driverId, localHumanDriverId, lockk: true, isAi, aiLevel);
			return true;
		}
		return false;
	}

	private void CreateLocalHumanDriver()
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		E_AILevel aiLevel = E_AILevel.GOOD;
		int num;
		int num2;
		if (GkNetMgr.Instance.IsConnected)
		{
			num = GkNetMgr.Instance.LocalPlayerRoomId;
			num2 = 0;
		}
		else
		{
			num = GetAvailableDriverId();
			num2 = num;
		}
		if (!CreateDriverForNextChampionshipRace(num, num2, flag, aiLevel))
		{
			PlayerConfig playerConfig = Singleton<GameConfigurator>.Instance.GetPlayerConfig(num2);
			playerConfig.PlayerColor = UIColors.GetPlayerColor(num2);
			GameObject hatObject = PlayerGameEntities.GetHatObject(((Object)playerConfig.m_oHat).name);
			GameObject kartCustomObject = PlayerGameEntities.GetKartCustomObject(((Object)playerConfig.m_oKartCustom).name);
			_chanceDispatcher.AddPlayerData(playerConfig.Character, playerConfig.Kart, kartCustomObject, hatObject, playerConfig.NbStars, num, playerConfig);
			CreatePlayer(playerConfig.Character, playerConfig.Kart, ((Object)kartCustomObject).name, ((Object)hatObject).name, playerConfig.NbStars, num, num2, lockk: true, flag, aiLevel);
		}
	}
}
