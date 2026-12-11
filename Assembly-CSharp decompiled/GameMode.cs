using System;
using System.Collections.Generic;
using UnityEngine;

public abstract class GameMode : MonoBehaviour
{
	protected Dictionary<int, Driver> m_drivers = new Dictionary<int, Driver>();

	protected GameState[] m_gameStates;

	protected GameState m_currentGameState;

	protected E_GameState m_currentGameStateId;

	protected bool m_bReadyToStart;

	private AudioSource m_pMainMusic;

	private const string PLAYER_SETTINGS_BUNDLE_NAME = "settings";

	private const string PLAYER_PREFAB_NAME = "Player";

	public E_GameState GameState => m_currentGameStateId;

	public AudioSource MainMusic => m_pMainMusic;

	public int DriversCount => m_drivers.Count;

	public Dictionary<int, Driver> Drivers => m_drivers;

	public virtual void SetGameState(E_GameState newStateId)
	{
		ExitCurrentGameState();
		EnterGameState(newStateId);
	}

	public virtual void Dispose()
	{
		ExitCurrentGameState();
		Singleton<BonusMgr>.Instance.Reset();
		foreach (Driver value in m_drivers.Values)
		{
			if ((Object)(object)value != (Object)null)
			{
				Object.Destroy((Object)(object)((Component)value).gameObject);
			}
		}
		for (int i = 0; i < m_gameStates.Length; i++)
		{
			if ((Object)(object)m_gameStates[i] != (Object)null)
			{
				Object.Destroy((Object)(object)m_gameStates[i]);
			}
		}
	}

	public virtual void Awake()
	{
		m_bReadyToStart = false;
		m_gameStates = new GameState[Enum.GetValues(typeof(E_GameState)).Length];
		GameObject val = GameObject.Find(Singleton<GameConfigurator>.Instance.StartScene + "LD");
		if (Object.op_Implicit((Object)(object)val))
		{
			m_pMainMusic = val.GetComponent<AudioSource>();
			if (Object.op_Implicit((Object)(object)m_pMainMusic))
			{
				m_pMainMusic.ignoreListenerPause = true;
			}
		}
		Singleton<RewardManager>.Instance.RaceCoins = 0;
	}

	public abstract void StartScene();

	public abstract void CreatePlayers();

	public void CreatePlayer(ECharacter _Character, ECharacter _Kart, string customName, string hatName, int nbStars, int driverId, int localHumanId, bool lockk, bool isAI, E_AILevel aiLevel)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected Obj, but got Unknown
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		GameObject val = null;
		val = ((!GkNetMgr.Instance.IsDisconnected) ? ((Component)GkNetMgr.Instance.InstantiateDriver(driverId, Vector3.zero, Quaternion.identity)).gameObject : ((GameObject)Object.Instantiate(PlayerGameEntities.PlayerObject, Vector3.zero, Quaternion.identity)));
		Driver component = val.GetComponent<Driver>();
		component.Id = driverId;
		Singleton<GameManager>.Instance.GameMode.AddDriver(component);
		val.SetActive(false);
		PlayerBuilder componentInChildren = val.GetComponentInChildren<PlayerBuilder>();
		int iLocalPlayerIndex = ((!isAI) ? localHumanId : 0);
		PlayerConfig playerConfig = Singleton<GameConfigurator>.Instance.GetPlayerConfig(iLocalPlayerIndex);
		if (GkNetMgr.Instance.IsDisconnected)
		{
			componentInChildren.Build(color: new Vector3(playerConfig.PlayerColor.r, playerConfig.PlayerColor.g, playerConfig.PlayerColor.b), characterIndex: (int)_Character, kartIndex: (int)_Kart, customName: customName, hatName: hatName, nbStars: nbStars, driverId: driverId, localHumanId: localHumanId, lockk: lockk, isAi: isAI, isLocal: true, aiLevel: aiLevel, nickname: playerConfig.PlayerHandle.Nickname, playerOnlineId: "");
		}
		else
		{
			Color val2 = ((!GkNetMgr.Instance.Players.ContainsKey(driverId)) ? playerConfig.PlayerColor : GkNetMgr.Instance.Players[driverId].Color);
			Vector3 color = new Vector3(val2.r, val2.g, val2.b);
			GkNetMgr.Instance.BuildDriver((int)_Character, (int)_Kart, customName, hatName, nbStars, driverId, localHumanId, lockk, isAI, isLocal: true, aiLevel, playerConfig.PlayerHandle.Nickname, color, (GkNetMgr.Instance.Network == GkNetMgr.NetworkType.PHOTON_CLOUD) ? playerConfig.PlayerHandle.GetOnlineId() : "", isAI ? 65535 : GkNetMgr.Instance.Players[driverId].MultiplayerRankScore);
		}
		val.GetComponentInChildren<Kart>().Enable(enable: false);
		KartSound componentInChildren2 = val.GetComponentInChildren<KartSound>();
		if (Object.op_Implicit((Object)(object)componentInChildren2))
		{
			componentInChildren2.Character = _Character;
		}
	}

	public GameObject GetDriver(int driverId)
	{
		return ((Component)m_drivers[driverId]).gameObject;
	}

	public Kart GetKart(int driverId)
	{
		return m_drivers[driverId].Kart;
	}

	public MenuHDPlayerRaceHUD GetPlayerHud(int driverId)
	{
		if (!m_drivers.ContainsKey(driverId))
		{
			return null;
		}
		return m_drivers[driverId].Hud;
	}

	public Driver GetLocalHumanDriver(int player)
	{
		foreach (Driver value in m_drivers.Values)
		{
			if (value.LocalHumanId == player)
			{
				return value;
			}
		}
		return null;
	}

	public int GetLocalDriverIndexFromDriverId(int driverId)
	{
		int num = 0;
		foreach (Driver value in m_drivers.Values)
		{
			if (value.Id == driverId)
			{
				return num;
			}
			num++;
		}
		return -1;
	}

	public Kart GetKart(ECharacter _Character, bool bOnlyAI)
	{
		foreach (Driver value in m_drivers.Values)
		{
			bool flag = false;
			flag = value.Kart.GetControlType() != RcVehicle.ControlType.Human;
			CharacterCarac componentInChildren = ((Component)value).GetComponentInChildren<CharacterCarac>();
			if (((bOnlyAI & flag) || !bOnlyAI) && Object.op_Implicit((Object)(object)componentInChildren) && componentInChildren.Owner == _Character)
			{
				return value.Kart;
			}
		}
		return null;
	}

	public void AddDriver(Driver driver)
	{
		m_drivers.Add(driver.Id, driver);
	}

	public void ComputePlayerAdvantages()
	{
		foreach (Driver value in m_drivers.Values)
		{
			KartArcadeGearBox kartArcadeGearBox = (KartArcadeGearBox)value.Kart.GetGearBox();
			if (Object.op_Implicit((Object)(object)kartArcadeGearBox))
			{
				kartArcadeGearBox.StartScene();
			}
			PlayerCarac componentInChildren = ((Component)value).GetComponentInChildren<PlayerCarac>();
			if (Object.op_Implicit((Object)(object)componentInChildren))
			{
				componentInChildren.StartScene();
			}
		}
	}

	public void FailedChallenge()
	{
		if (m_currentGameStateId == E_GameState.Race)
		{
			Driver localHumanDriver = GetLocalHumanDriver(0);
			RcHumanController componentInChildren = ((Component)localHumanDriver).GetComponentInChildren<RcHumanController>();
			if (Object.op_Implicit((Object)(object)componentInChildren))
			{
				componentInChildren.SetAutopilotEnabled(_enabled: true);
			}
			GetPlayerHud(localHumanDriver.Id)?.ShowFailedChallenge();
		}
	}

	public virtual void InstantiateHud(Driver driver)
	{
	}

	private void EnterGameState(E_GameState newStateId)
	{
		m_currentGameStateId = newStateId;
		m_currentGameState = m_gameStates[(int)m_currentGameStateId];
		((Behaviour)m_currentGameState).enabled = true;
		m_currentGameState.Enter();
	}

	private void ExitCurrentGameState()
	{
		if ((Object)(object)m_currentGameState != (Object)null)
		{
			m_currentGameState.Exit();
			((Behaviour)m_currentGameState).enabled = false;
			m_currentGameState = null;
		}
	}
}
