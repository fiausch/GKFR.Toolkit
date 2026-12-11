using Aube;
using UnityEngine;

public class PodiumGameState : GameState
{
	public Camera m_Camera;

	private GameObject m_pPodium;

	private float m_fFadeTimer = -1f;

	public override void Enter()
	{
		MenuManager.OrderNextMenu(PAGE.GRAND_PRIX_CONGRATS);
		HUDInGameHD.GrandPrixCongrats.RegisterNextPressed(ShowEndRaceChoice, register: true);
		foreach (Driver value in m_pGameMode.Drivers.Values)
		{
			value.Kart.Hud?.HUDFade.ForceIn();
			if (Object.op_Implicit((Object)(object)value.Kart.AttachedCamera))
			{
				((Behaviour)((Component)value.Kart.AttachedCamera).GetComponent<AudioListener>()).enabled = false;
			}
			Kart kart = value.Kart;
			if (Object.op_Implicit((Object)(object)Singleton<GameManager>.Instance.SoundManager) && Object.op_Implicit((Object)(object)kart))
			{
				KartSound kartSound = kart.KartSound;
				if (Object.op_Implicit((Object)(object)kartSound))
				{
					kartSound.PauseSounds(_Pause: true);
				}
			}
		}
		m_fFadeTimer = 0f;
		if ((Object)(object)m_pGameMode.MainMusic != (Object)null && m_pGameMode.MainMusic.isPlaying)
		{
			m_pGameMode.MainMusic.Stop();
		}
		Singleton<GameManager>.Instance.SoundManager.StopMusic();
		BonusEntity[] array = (BonusEntity[])(object)Object.FindObjectsOfType(typeof(BonusEntity));
		for (int i = 0; i < array.Length; i++)
		{
			((Component)array[i]).gameObject.SetActive(false);
		}
		GameObject val = GameObject.Find("Podium");
		if ((Object)(object)val == (Object)null)
		{
			Log.Error("No Podium object! Track: " + Singleton<GameConfigurator>.Instance.StartScene);
		}
		m_pPodium = ((Component)val.transform.GetChild(0)).gameObject;
		m_pPodium.SetActive(true);
		PlaceKartsOnPodium();
		if ((Object)(object)m_Camera == (Object)null)
		{
			m_Camera = ((Component)m_pPodium.transform.Find("CameraPodium")).GetComponent<Camera>();
		}
		GkNetMgr.Instance.StartTimer(GkNetMgr.TimerState.PODIUM);
		GkNetMgr.Instance.RegisterEventListener(OnNetworkEvent, register: true);
	}

	private void PlaceKartsOnPodium()
	{
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		PlayMusic(_Victory: true);
		PodiumSpots component = m_pPodium.GetComponent<PodiumSpots>();
		for (int i = 0; i < Singleton<GameConfigurator>.Instance.RankingManager.RaceScoreCount(); i++)
		{
			ChampionShipScoreData championshipScoreData = Singleton<GameConfigurator>.Instance.RankingManager.GetChampionshipScoreData(i);
			GameObject driver = m_pGameMode.GetDriver(championshipScoreData.DriverId);
			Kart kart = m_pGameMode.GetKart(championshipScoreData.DriverId);
			if ((Object)(object)driver != (Object)null && (Object)(object)kart != (Object)null)
			{
				KartAnim componentInChildren = driver.GetComponentInChildren<KartAnim>();
				kart.CancelDrift();
				componentInChildren.isInPodium = true;
				kart.GetBonusMgr().GetBonusEffectMgr().Reset();
				kart.GetBonusMgr().GetBonusEffectMgr().Dispose();
				kart.FxMgr.StopAllFX();
				((Behaviour)driver.GetComponentInChildren<RcNetworkController>()).enabled = false;
				kart.GetVehiclePhysic().Enable(val: false);
				kart.SetLocked(_locked: true);
				driver.GetComponentInChildren<RcVirtualController>().SetDrivingEnabled(_enabled: false);
				driver.SetActive(true);
				driver.GetComponent<Rigidbody>().constraints = (RigidbodyConstraints)126;
				GameObject val = component.Spots[i];
				driver.transform.position = val.transform.position;
				driver.transform.rotation = val.transform.rotation;
				componentInChildren.ForceStopBonusAnimAll();
				if (i < 3)
				{
					componentInChildren.LaunchDefeatAnim(pLaunch: false);
					componentInChildren.LaunchVictoryAnim(pLaunch: true);
				}
				else
				{
					componentInChildren.LaunchDefeatAnim(pLaunch: true);
					componentInChildren.LaunchVictoryAnim(pLaunch: false);
				}
				kart.FxMgr.Stop();
			}
		}
	}

	public override void Exit()
	{
		m_fFadeTimer = -1f;
		foreach (Driver value in m_pGameMode.Drivers.Values)
		{
			value.Kart.Hud?.HUDFade.RemoveFade();
		}
		Singleton<GameManager>.Instance.SoundManager.StopMusic();
		GkNetMgr.Instance.RegisterEventListener(OnNetworkEvent, register: false);
	}

	public override void Update()
	{
		if (!(m_fFadeTimer >= 0f))
		{
			return;
		}
		m_fFadeTimer += Time.deltaTime;
		if (!(m_fFadeTimer > 0.5f))
		{
			return;
		}
		foreach (Driver value in m_pGameMode.Drivers.Values)
		{
			value.Kart.Hud?.HUDFade.ForceIn();
			value.StopBlinkingInvulnerability();
		}
		m_fFadeTimer = -1f;
	}

	public void PlayMusic(bool _Victory)
	{
		if (_Victory)
		{
			Singleton<GameManager>.Instance.SoundManager.PlayMusic(ERaceMusicLoops.PodiumVictory);
		}
		else
		{
			Singleton<GameManager>.Instance.SoundManager.PlayMusic(ERaceMusicLoops.PodiumDefeat);
		}
	}

	private void ShowEndRaceChoice()
	{
		HUDInGameHD.GrandPrixCongrats.RegisterNextPressed(ShowEndRaceChoice, register: false);
		MenuManager.OrderNextMenu(PAGE.PAUSE);
	}

	private void OnNetworkEvent(GkNetMgr.Event evt)
	{
		switch (evt)
		{
		case GkNetMgr.Event.MUST_EXIT_PODIUM:
			MenuManager.GoToMenuFromRace(PAGE.TRACKSELECTION_MENU);
			break;
		case GkNetMgr.Event.MASTER_CLIENT_SWITCHED:
			GkNetMgr.Instance.StopTimer();
			MenuManager.GoToMenuFromRace(PAGE.TRACKSELECTION_MENU);
			break;
		}
	}
}
