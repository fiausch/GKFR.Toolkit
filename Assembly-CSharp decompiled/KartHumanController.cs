using UnityEngine;

public class KartHumanController : RcHumanController
{
	public float Influence;

	private int m_iLogJump;

	private bool m_BoostStartPressFailed;

	private CameraBase m_camBase;

	private bool m_rearViewActive;

	public int LogJump => m_iLogJump;

	public override void Start()
	{
		base.Start();
	}

	public new void Update()
	{
		base.Update();
		if (GetVehicle().GetControlType() == RcVehicle.ControlType.Human && Time.timeScale != 0f && !GetVehicle().IsAutoPilot())
		{
			GetKart().IsLocked();
			if (Singleton<InputManager>.Instance.GetAction(m_iInputIndex, EAction.LaunchBonus) == 1f)
			{
				GetKart().GetBonusMgr().ActivateBonus(behind: false);
			}
			else if (Singleton<InputManager>.Instance.GetAction(m_iInputIndex, EAction.DropBonus) == 1f)
			{
				GetKart().GetBonusMgr().ActivateBonus(behind: true);
			}
			if ((Object)(object)m_camBase == (Object)null)
			{
				Camera attachedCamera = GetKart().AttachedCamera;
				m_camBase = ((attachedCamera != null) ? ((Component)attachedCamera).GetComponent<CameraBase>() : null);
			}
			UpdateRearView();
			if (((InGameGameMode)Singleton<GameManager>.Instance.GameMode).HasRaceStarted)
			{
				float action = Singleton<InputManager>.Instance.GetAction(m_iInputIndex, EAction.Steer);
				float action2 = Singleton<InputManager>.Instance.GetAction(m_iInputIndex, EAction.DriftJump);
				float action3 = Singleton<InputManager>.Instance.GetAction(m_iInputIndex, EAction.Drift);
				GetKart().UpdateDriftJump(action, action2, action3, m_fDriftTriggerThreshold);
				GetKart().isDriftHold = action3 == 1f;
			}
		}
	}

	private void UpdateRearView()
	{
		if (!((Object)(object)m_camBase == (Object)null) && (m_camBase.CurrentState == ECamState.Follow || m_camBase.CurrentState == ECamState.Rear))
		{
			bool flag = Singleton<InputManager>.Instance.GetAction(m_iInputIndex, EAction.RearView) == 1f;
			if (flag && !m_rearViewActive)
			{
				m_camBase.SwitchCamera(ECamState.Rear, ECamState.TransCut);
				m_rearViewActive = true;
			}
			else if (!flag && m_rearViewActive)
			{
				m_camBase.SwitchCamera(ECamState.Follow, ECamState.TransCut);
				m_rearViewActive = false;
			}
		}
	}

	public void UpdateBoostStart(float startCountdown)
	{
		Kart kart = GetKart();
		Kart.BoostType boostType = Kart.BoostType.NONE;
		if (startCountdown < kart.BoostStart_StartTime && startCountdown > kart.BoostStart_EndTime)
		{
			boostType = ((!(startCountdown < kart.BoostStart_MidTime)) ? Kart.BoostType.REGULAR : Kart.BoostType.SUPER);
		}
		float num = Accelerate();
		if (num > 0f && kart.BoostStartType == Kart.BoostType.NONE)
		{
			if (boostType != Kart.BoostType.NONE && !m_BoostStartPressFailed)
			{
				kart.BoostStartType = boostType;
			}
			else
			{
				m_BoostStartPressFailed = true;
			}
		}
		else if (num <= 0f)
		{
			kart.BoostStartType = Kart.BoostType.NONE;
			m_BoostStartPressFailed = false;
		}
	}

	public override void Turn(float _Steer)
	{
		base.Turn(_Steer + Influence);
	}

	public Kart GetKart()
	{
		return (Kart)m_pVehicle;
	}
}
