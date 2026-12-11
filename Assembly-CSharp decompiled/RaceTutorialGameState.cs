using UnityEngine;

public class RaceTutorialGameState : GameState
{
	private float Timer = 1f;

	private float m_fStartTime;

	private RcRace m_pRace;

	public void Awake()
	{
		m_fStartTime = Time.time;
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
			if (!Object.op_Implicit((Object)(object)kart))
			{
				continue;
			}
			if (kart.GetControlType() == RcVehicle.ControlType.Human)
			{
				Camera attachedCamera = kart.AttachedCamera;
				if (attachedCamera != null)
				{
					((Component)attachedCamera).GetComponent<CameraBase>().SwitchCamera(ECamState.Respawn, ECamState.TransCut);
				}
				kart.Hud?.StartRace();
			}
			kart.KartSound?.StartVoices();
		}
		foreach (Driver value2 in m_pGameMode.Drivers.Values)
		{
			Kart kart2 = value2.Kart;
			if ((Object)(object)kart2 != (Object)null)
			{
				kart2.StartRace();
			}
		}
		if ((Object)(object)m_pRace != (Object)null)
		{
			m_pRace.StartRace();
		}
		Singleton<GameManager>.Instance.GameMode.MainMusic.Play();
	}

	public override void Exit()
	{
	}

	public override void Update()
	{
		switch (((InGameGameMode)m_pGameMode).VehiclesPlacementState)
		{
		case EVehiclePlacementState.Init:
			((InGameGameMode)m_pGameMode).SetLocalPlayersReadyToRace();
			break;
		case EVehiclePlacementState.ReadyToStart:
			((Component)Camera.main).GetComponent<CameraBase>().SwitchCamera(ECamState.Follow, ECamState.TransCut);
			break;
		}
		if (!((TutorialGameMode)m_pGameMode).Launched && Timer < Time.time - m_fStartTime)
		{
			((TutorialGameMode)m_pGameMode).FirstPanel();
		}
	}
}
