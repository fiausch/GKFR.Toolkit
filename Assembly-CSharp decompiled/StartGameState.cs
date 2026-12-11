using UnityEngine;

public class StartGameState : GameState
{
	private float m_startTimer = 1f;

	private int m_startCounter = 4;

	public double TimeToStartCountdown { get; set; }

	public override void Enter()
	{
		HUDInGameHD.CommonHUD.StartRace();
		MenuManager.OrderNextMenu(HUDInGameHD.HUDPage);
		StartCountdown();
		for (int i = 0; i < Singleton<GameConfigurator>.Instance.NbLocalPlayers; i++)
		{
			Kart kart = Singleton<GameManager>.Instance.GameMode.GetLocalHumanDriver(i).Kart;
			CameraBase component = ((Component)kart.AttachedCamera).GetComponent<CameraBase>();
			((Component)component).gameObject.SetActive(true);
			component.SetViewportSize(i);
			if (component.CurrentState != ECamState.Follow)
			{
				component.SwitchCamera(ECamState.Follow, ECamState.TransCut);
			}
			kart.Hud?.StartRace();
		}
		foreach (Driver value in m_pGameMode.Drivers.Values)
		{
			KartSound kartSound = value.Kart.KartSound;
			if ((Object)(object)kartSound != (Object)null)
			{
				kartSound.StartVoices();
			}
		}
		Singleton<GameManager>.Instance.GameMode.GetLocalHumanDriver(0).Hud.Countdown.OnFinishCountdown.AddListener(StartRaceGameState);
	}

	public override void Exit()
	{
		Singleton<GameManager>.Instance.GameMode.GetLocalHumanDriver(0).Hud.Countdown.OnFinishCountdown.RemoveListener(StartRaceGameState);
	}

	public void StartCountdown()
	{
		m_startTimer = (float)(TimeToStartCountdown - GkNetMgr.Instance.GetNetworkTime());
		m_startCounter = 4;
		if (m_startTimer <= 0f)
		{
			m_startTimer++;
			m_startCounter--;
		}
		if (m_startTimer <= 0f)
		{
			m_startTimer = 0.01f;
		}
	}

	public override void Update()
	{
		float deltaTime = Time.deltaTime;
		if (m_startCounter <= 0)
		{
			return;
		}
		m_startTimer -= deltaTime;
		UpdateStartBoostTime();
		if (m_startTimer <= 0f)
		{
			m_startTimer++;
			m_startCounter--;
			for (int i = 0; i < Singleton<GameConfigurator>.Instance.NbLocalPlayers; i++)
			{
				Singleton<GameManager>.Instance.GameMode.GetLocalHumanDriver(i).Kart?.Hud?.Countdown?.SetCountdown(m_startCounter);
			}
		}
	}

	private void UpdateStartBoostTime()
	{
		for (int i = 0; i < Singleton<GameConfigurator>.Instance.NbLocalPlayers; i++)
		{
			Kart kart = Singleton<GameManager>.Instance.GameMode.GetLocalHumanDriver(i).Kart;
			float realTimer = kart.Hud.Countdown.RealTimer;
			((Component)((Component)kart).transform.parent).GetComponentInChildren<KartHumanController>()?.UpdateBoostStart(realTimer);
		}
	}

	private void StartRaceGameState()
	{
		GameMode.SetGameState(E_GameState.Race);
	}
}
