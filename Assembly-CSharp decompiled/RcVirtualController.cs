using UnityEngine;

public class RcVirtualController : RcController
{
	protected float m_fSpeedBehaviour;

	protected float m_fWantedSteer;

	public int AIIndex;

	public bool m_ForceAI;

	private bool m_LastForceAI;

	public bool m_NoPathChange;

	public E_AILevel m_AIDebugLevel = E_AILevel.GOOD;

	public override float GetSteer()
	{
		return m_fWantedSteer;
	}

	public override float GetSpeedBehaviour()
	{
		return m_fSpeedBehaviour;
	}

	public void setDriveParameters(float _wantedSteer, float _speedBehaviour)
	{
		m_fSpeedBehaviour = _speedBehaviour;
		m_fWantedSteer = Mathf.Clamp(_wantedSteer, -1f, 1f);
	}

	public RcVirtualController()
	{
		m_fSpeedBehaviour = 0f;
		m_fWantedSteer = 0f;
	}

	public void Update()
	{
		if (m_ForceAI != m_LastForceAI)
		{
			RcHumanController componentInChildren = ((Component)((Component)this).transform.parent).GetComponentInChildren<RcHumanController>();
			if (Object.op_Implicit((Object)(object)componentInChildren))
			{
				componentInChildren.SetAutopilotEnabled(m_ForceAI);
			}
			m_LastForceAI = m_ForceAI;
		}
		if (m_ForceAI && Application.isPlaying)
		{
			RacingAIManager aIManager = ((InGameGameMode)Singleton<GameManager>.Instance.GameMode).AIManager;
			if (aIManager != null)
			{
				aIManager.AIs[AIIndex].Level = m_AIDebugLevel;
			}
		}
		if (!GetVehicle().IsAutoPilot() || GetVehicle().GetControlType() == RcVehicle.ControlType.Net || !m_bDrivingEnabled)
		{
			return;
		}
		Turn();
		m_fSpeedBehaviour = Mathf.Clamp(m_fSpeedBehaviour, 0f - GamePreferences.AI_ForceAIMaxAccel.Value, GamePreferences.AI_ForceAIMaxAccel.Value);
		if (GetVehicle().GetLocalSpeed() >= 0f)
		{
			if (m_fSpeedBehaviour > 0f)
			{
				GetVehicle().Accelerate(m_fSpeedBehaviour);
				GetVehicle().Brake(0f);
			}
			else if (m_fSpeedBehaviour < 0f)
			{
				GetVehicle().Accelerate(0f);
				GetVehicle().Brake(0f - m_fSpeedBehaviour);
			}
			else
			{
				GetVehicle().Decelerate();
			}
		}
		else if (m_fSpeedBehaviour > 0f)
		{
			if (GetVehicle().GetLocalSpeed() <= -3f)
			{
				GetVehicle().Accelerate(0f);
				GetVehicle().Brake(m_fSpeedBehaviour);
			}
			else
			{
				GetVehicle().Accelerate(m_fSpeedBehaviour);
				GetVehicle().Brake(0f);
			}
		}
		else if (m_fSpeedBehaviour < 0f)
		{
			GetVehicle().Accelerate(m_fSpeedBehaviour);
			GetVehicle().Brake(0f);
		}
		else
		{
			GetVehicle().Decelerate();
		}
	}

	public virtual void Turn()
	{
		GetVehicle().Turn(m_fWantedSteer, _noInput: false);
	}

	public override void Reset()
	{
		m_fSpeedBehaviour = 0f;
		m_fWantedSteer = 0f;
	}

	public override void SetDrivingEnabled(bool _enabled)
	{
		base.SetDrivingEnabled(_enabled);
		if (Object.op_Implicit((Object)(object)GetVehicle()))
		{
			GetVehicle().SetAutoPilot(_enabled);
		}
	}
}
