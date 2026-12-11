using System;
using System.Collections.Generic;
using Aube;
using UnityEngine;

public class RaceGameState : GameState
{
	private int m_iNbLocalPlayersInRace;

	private RcRace m_pRace;

	private float m_endRaceSplitScreenCountdownTimer;

	public void Awake()
	{
		GameObject val = GameObject.Find("Race");
		if ((Object)(object)val != (Object)null)
		{
			m_pRace = val.GetComponent<RcRace>();
		}
	}

	public override void Enter()
	{
		foreach (Driver value in m_pGameMode.Drivers.Values)
		{
			Kart kart = value.Kart;
			kart.SetLocked(_locked: false);
			kart.StartRace();
		}
		m_pRace.StartRace();
		m_iNbLocalPlayersInRace = 0;
		foreach (Driver value2 in m_pGameMode.Drivers.Values)
		{
			Kart kart2 = value2.Kart;
			if (kart2.m_eControlType == RcVehicle.ControlType.Human)
			{
				kart2.OnRaceEnded = (Action<RcVehicle>)Delegate.Combine(kart2.OnRaceEnded, new Action<RcVehicle>(OnLocalHumanDriverRaceEnded));
				kart2.Hud?.Radar.OnEnterRaceGameState();
				m_iNbLocalPlayersInRace++;
			}
		}
		m_endRaceSplitScreenCountdownTimer = 0f;
		if (GkNetMgr.Instance.IsConnected)
		{
			GkNetMgr.Instance.RegisterEventListener(OnNetworkEvent, register: true);
			foreach (Driver value3 in m_pGameMode.Drivers.Values)
			{
				if (value3.IsHuman && value3.IsRemote && !GkNetMgr.Instance.Players.ContainsKey(value3.Id))
				{
					OnRoomPlayersChanged(value3.Id, enteredRoom: false);
				}
			}
			GkNetMgr.Instance.RegisterRoomPlayersListener(OnRoomPlayersChanged, register: true);
		}
		Singleton<GameManager>.Instance.GameMode.MainMusic.Play();
	}

	public override void Exit()
	{
		GkNetMgr.Instance.RegisterEventListener(OnNetworkEvent, register: false);
		GkNetMgr.Instance.RegisterRoomPlayersListener(OnRoomPlayersChanged, register: false);
		foreach (Driver value in GameMode.Drivers.Values)
		{
			((Component)value).GetComponentInChildren<RcHumanController>()?.OnVehicleRaceEnded(value.Kart);
		}
	}

	public override void Update()
	{
		if (m_endRaceSplitScreenCountdownTimer > 0f && GameMode.GameState != E_GameState.Result && GameMode.GameState != E_GameState.Podium)
		{
			m_endRaceSplitScreenCountdownTimer -= Time.deltaTime;
			for (int i = 0; i < Singleton<GameConfigurator>.Instance.NbLocalPlayers; i++)
			{
				HUDInGameHD.PlayersHUD_split[i].SplitscreenEndRaceTimer(m_endRaceSplitScreenCountdownTimer);
			}
			if (m_endRaceSplitScreenCountdownTimer <= 0f)
			{
				GoToEndRace();
			}
		}
	}

	protected void OnLocalHumanDriverRaceEnded(RcVehicle pVehicle)
	{
		if (GameMode.GameState == E_GameState.Result || GameMode.GameState == E_GameState.Podium)
		{
			return;
		}
		if (GkNetMgr.Instance.IsConnected)
		{
			GoToEndRace();
		}
		else if (--m_iNbLocalPlayersInRace == 0)
		{
			for (int i = 0; i < Singleton<GameConfigurator>.Instance.NbLocalPlayers; i++)
			{
				HUDInGameHD.PlayersHUD_split[i].SplitscreenEndRaceTimer(0f);
			}
			GoToEndRace();
		}
		else
		{
			(pVehicle as Kart).Driver.Hud.EnterFinishRace();
			StartEndOfSplitScreenRaceCountdown();
		}
		((Component)pVehicle.AttachedCamera).GetComponent<CameraBase>().SwitchCamera(ECamState.End, ECamState.TransCut);
		Singleton<GameManager>.Instance.GameMode.MainMusic.Stop();
	}

	private void GoToEndRace()
	{
		GameMode.SetGameState(E_GameState.End);
	}

	private void StartEndOfSplitScreenRaceCountdown()
	{
		if (m_endRaceSplitScreenCountdownTimer == 0f)
		{
			m_endRaceSplitScreenCountdownTimer = m_pRace.GetEndOfSplitScreenRaceTimeout();
		}
	}

	private void OnNetworkEvent(GkNetMgr.Event evt)
	{
		switch (evt)
		{
		case GkNetMgr.Event.MUST_GO_TO_RESULTS:
			GameMode.SetGameState(E_GameState.Result);
			break;
		case GkNetMgr.Event.MASTER_CLIENT_SWITCHED:
			TransferAisAndBonusesToNewMasterClient();
			break;
		}
	}

	private void OnRoomPlayersChanged(int disconnectedDriverId, bool enteredRoom)
	{
		if (enteredRoom)
		{
			Log.Error("A new player entered the room during a race. This shouldn't be possible. Ignoring.");
			return;
		}
		ChangeDriverIntoAi(disconnectedDriverId);
		GiveControlOfAiToMasterClient(disconnectedDriverId);
	}

	private void ChangeDriverIntoAi(int driverId)
	{
		Driver driver = Singleton<GameManager>.Instance.GameMode.Drivers[driverId];
		if (!driver.IsAi)
		{
			driver.IsAi = true;
			driver.AiLevel = E_AILevel.AVERAGE;
			Singleton<GameConfigurator>.Instance.RankingManager.GetScoreData(driver.Id).IsAI = true;
			((InGameGameMode)GameMode).OnPlayerDisconnected(driver.Kart);
		}
	}

	private void GiveControlOfAiToMasterClient(int driverId)
	{
		Driver driver = Singleton<GameManager>.Instance.GameMode.Drivers[driverId];
		if (driver.IsAi)
		{
			GkNetMgr.Instance.TransferOwnership(((Component)driver).gameObject, GkNetMgr.Instance.MasterClientRoomId);
			if (GkNetMgr.Instance.IsMasterClient)
			{
				driver.IsLocal = true;
				Kart kart = driver.Kart;
				kart.SetControlType(RcVehicle.ControlType.AI);
				kart.SetAutoPilot(_bIsAutoPilot: true);
				kart.GetVehiclePhysic().InitNetworkPhysics();
				RcVirtualController componentInChildren = ((Component)driver).GetComponentInChildren<RcVirtualController>();
				componentInChildren.SetDrivingEnabled(_enabled: true);
				((InGameGameMode)GameMode).AIManager.AIs[componentInChildren.AIIndex].Level = driver.AiLevel;
			}
		}
	}

	private void TransferAisAndBonusesToNewMasterClient()
	{
		foreach (Driver value in Singleton<GameManager>.Instance.GameMode.Drivers.Values)
		{
			if (value.IsAi)
			{
				GiveControlOfAiToMasterClient(value.Id);
			}
		}
		foreach (List<BonusEntity> value2 in Singleton<BonusMgr>.Instance.LaunchedBonuses.Values)
		{
			foreach (BonusEntity item in value2)
			{
				GkNetMgr.Instance.TransferOwnership(((Component)item).gameObject, GkNetMgr.Instance.MasterClientRoomId);
			}
		}
	}
}
