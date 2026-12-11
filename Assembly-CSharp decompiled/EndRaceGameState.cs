using Aube;
using UnityEngine;

public class EndRaceGameState : GameState
{
	public override void Enter()
	{
		for (int i = 0; i < Singleton<GameConfigurator>.Instance.NbLocalPlayers; i++)
		{
			Singleton<GameManager>.Instance.GameMode.GetLocalHumanDriver(i).Hud.EnterFinishRace();
		}
		HUDInGameHD.CommonHUD.EnterFinishRace();
		if (GkNetMgr.Instance.IsDisconnected)
		{
			HUDInGameHD.CommonHUD.RegisterToResultsButtonPressed(GoToResults, register: true);
		}
		HUDInGameHD.CommonHUD.WaitForOtherPlayers = GkNetMgr.Instance.IsConnected;
		GkNetMgr.Instance.RegisterEventListener(OnNetworkEvent, register: true);
		GkNetMgr.Instance.RegisterRoomPlayersListener(OnRoomPlayersChanged, register: true);
	}

	public override void Exit()
	{
		for (int i = 0; i < Singleton<GameConfigurator>.Instance.NbLocalPlayers; i++)
		{
			Singleton<GameManager>.Instance.GameMode.GetLocalHumanDriver(i).Hud.ExitFinishRace();
		}
		HUDInGameHD.CommonHUD.RegisterToResultsButtonPressed(GoToResults, register: false);
		GkNetMgr.Instance.RegisterEventListener(OnNetworkEvent, register: false);
		GkNetMgr.Instance.RegisterRoomPlayersListener(OnRoomPlayersChanged, register: false);
	}

	public void GoToResults()
	{
		GameMode.SetGameState(E_GameState.Result);
	}

	public override void Update()
	{
		if (!Singleton<GameManager>.Instance.SoundManager.SoundsList[3].isPlaying && !Singleton<GameManager>.Instance.SoundManager.SoundsList[4].isPlaying)
		{
			Singleton<GameManager>.Instance.SoundManager.SetMusic(ERaceMusicLoops.InterRace);
			Singleton<GameManager>.Instance.SoundManager.PlayMusic();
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

	private void OnNetworkEvent(GkNetMgr.Event evt)
	{
		if (evt == GkNetMgr.Event.MUST_GO_TO_RESULTS)
		{
			GoToResults();
		}
	}
}
