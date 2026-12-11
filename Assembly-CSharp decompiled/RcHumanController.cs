using System;
using UnityEngine;

public class RcHumanController : RcController
{
	protected int m_iInputIndex;

	protected bool m_bMirrorMode;

	protected bool m_bPreviousOnGround;

	private RcVirtualController m_pAutopilotController;

	protected float m_fTakeOffSteer;

	protected Gyroscope m_pGyroscope;

	protected bool m_bAccelerometer;

	public float DegreeThresholdGyroMin = 15f;

	public float DegreeThresholdGyroMax = 35f;

	private float RadianThreshold;

	private float m_fLastGyroValue;

	public float ProcessNoise = 0.1f;

	public float SensorNoise = 0.05f;

	public float EstimatedError = 0.1f;

	public float KalmanFilterGain = 0.5f;

	private int m_iLogBrake;

	private bool m_bLogBrake;

	public float m_fDriftTriggerThreshold = 0.5f;

	protected float m_steering;

	protected float m_acceleration;

	public int LogBrake => m_iLogBrake;

	public override float GetSteer()
	{
		return 0f - Steer();
	}

	public override float GetSpeedBehaviour()
	{
		return Accelerate();
	}

	public void SetMirrorMode(bool _mirror)
	{
		m_bMirrorMode = _mirror;
	}

	public RcVirtualController GetAutopilot()
	{
		return m_pAutopilotController;
	}

	public virtual void Start()
	{
		m_pAutopilotController = ((Component)((Component)this).transform.parent).GetComponentInChildren<RcVirtualController>();
		if ((Object)(object)m_pAutopilotController != (Object)null)
		{
			m_pAutopilotController.SetDrivingEnabled(m_pVehicle.GetControlType() == RcVehicle.ControlType.AI);
		}
		RcVehicle pVehicle = m_pVehicle;
		pVehicle.OnRaceEnded = (Action<RcVehicle>)Delegate.Combine(pVehicle.OnRaceEnded, new Action<RcVehicle>(OnVehicleRaceEnded));
		if (SystemInfo.supportsGyroscope)
		{
			m_pGyroscope = Input.gyro;
			m_pGyroscope.enabled = true;
			RadianThreshold = (float)Math.PI * DegreeThresholdGyroMax / 180f;
			m_fLastGyroValue = 0f;
		}
		else if (SystemInfo.supportsAccelerometer)
		{
			m_bAccelerometer = true;
		}
	}

	public virtual void Stop()
	{
		RcVehicle pVehicle = m_pVehicle;
		pVehicle.OnRaceEnded = (Action<RcVehicle>)Delegate.Remove(pVehicle.OnRaceEnded, new Action<RcVehicle>(OnVehicleRaceEnded));
	}

	public override void Reset()
	{
		base.Reset();
		if (Object.op_Implicit((Object)(object)m_pAutopilotController))
		{
			m_pAutopilotController.Reset();
		}
	}

	public virtual void FixedUpdate()
	{
		if (GetVehicle().GetControlType() != RcVehicle.ControlType.Human || GetVehicle().IsAutoPilot())
		{
			return;
		}
		bool flag = GetVehicle().IsOnGround();
		if (m_bDrivingEnabled)
		{
			float num = Accelerate();
			float num2 = Steer();
			if (!flag && m_bPreviousOnGround)
			{
				m_fTakeOffSteer = num2;
			}
			num2 = ((!(num2 > 0f)) ? ((0f - num2) * num2) : (num2 * num2));
			if (GetVehicle().GetLocalSpeed() > 0.1f)
			{
				if (num > 0.1f)
				{
					GetVehicle().Accelerate(num);
					GetVehicle().Brake(0f);
					if (LogManager.Instance != null)
					{
						m_bLogBrake = false;
					}
				}
				else if (num < -0.1f)
				{
					GetVehicle().Accelerate(0f);
					GetVehicle().Brake(0f - num);
					if (LogManager.Instance != null && !m_bLogBrake)
					{
						m_iLogBrake++;
						m_bLogBrake = true;
					}
				}
				else
				{
					GetVehicle().Decelerate();
				}
			}
			else if (GetVehicle().GetLocalSpeed() < -0.1f)
			{
				if (num > 0.1f)
				{
					GetVehicle().Accelerate(0f);
					GetVehicle().Brake(num);
					if (LogManager.Instance != null && !m_bLogBrake)
					{
						m_iLogBrake++;
						m_bLogBrake = true;
					}
				}
				else if (num < -0.1f)
				{
					GetVehicle().Accelerate(num);
					GetVehicle().Brake(0f);
					if (LogManager.Instance != null)
					{
						m_bLogBrake = false;
					}
				}
				else
				{
					GetVehicle().Decelerate();
				}
			}
			else
			{
				GetVehicle().Accelerate(num);
				GetVehicle().Brake(0f);
				if (LogManager.Instance != null)
				{
					m_bLogBrake = false;
				}
			}
			Turn(num2);
			if (Singleton<InputManager>.Instance.GetAction(m_iInputIndex, EAction.Respawn) == 1f)
			{
				GetVehicle().ForceRespawn();
			}
		}
		m_bPreviousOnGround = flag;
	}

	public virtual void Update()
	{
		bool flag = GetVehicle().IsOnGround();
		m_acceleration = 0f;
		m_steering = 0f;
		if (flag)
		{
			m_acceleration = Accelerate();
		}
		m_steering = Steer();
		if (!flag && m_bPreviousOnGround)
		{
			m_fTakeOffSteer = m_steering;
		}
		if (m_steering > 0f)
		{
			m_steering *= m_steering;
		}
		else
		{
			m_steering = (0f - m_steering) * m_steering;
		}
	}

	public virtual void Turn(float _Steer)
	{
		GetVehicle().Turn(0f - _Steer, 0f == _Steer);
	}

	public void SetAutopilotEnabled(bool _enabled)
	{
		SetDrivingEnabled(!_enabled);
		if (Object.op_Implicit((Object)(object)m_pAutopilotController))
		{
			m_pAutopilotController.SetDrivingEnabled(_enabled);
			if (_enabled)
			{
				((Kart)m_pVehicle).Driver.VibrationManager.StopAll();
			}
		}
	}

	public override void SetVehicle(RcVehicle _pVehicle)
	{
		base.SetVehicle(_pVehicle);
		if (Object.op_Implicit((Object)(object)m_pAutopilotController))
		{
			m_pAutopilotController.SetVehicle(_pVehicle);
		}
	}

	public float Accelerate()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Invalid comparison between Unknown and I4
		if ((int)Application.platform == 11 || (int)Application.platform == 8)
		{
			float action = Singleton<InputManager>.Instance.GetAction(m_iInputIndex, EAction.Accelerate);
			if (action != -1f)
			{
				return 1f;
			}
			return action;
		}
		return Singleton<InputManager>.Instance.GetAction(m_iInputIndex, EAction.Accelerate);
	}

	public float Steer()
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		float num = 0f;
		if (m_pGyroscope != null && Singleton<GameOptionManager>.Instance.GetInputType() == E_InputType.Gyroscopic)
		{
			float gyroSensibility = Singleton<GameOptionManager>.Instance.GetGyroSensibility();
			float num2 = DegreeThresholdGyroMin + (1f - gyroSensibility) * (DegreeThresholdGyroMax - DegreeThresholdGyroMin);
			RadianThreshold = (float)Math.PI * num2 / 180f;
			Quaternion attitude = m_pGyroscope.attitude;
			float num3 = Mathf.Asin(2f * (attitude.x * attitude.z - attitude.w * attitude.y));
			if (m_fLastGyroValue == 0f)
			{
				m_fLastGyroValue = num3;
			}
			float fLastGyroValue = m_fLastGyroValue;
			EstimatedError += ProcessNoise;
			KalmanFilterGain = EstimatedError / (EstimatedError + SensorNoise);
			fLastGyroValue += KalmanFilterGain * (num3 - fLastGyroValue);
			EstimatedError = (1f - KalmanFilterGain) * EstimatedError;
			m_fLastGyroValue = fLastGyroValue;
			fLastGyroValue = Mathf.Clamp(fLastGyroValue, 0f - RadianThreshold, RadianThreshold) / RadianThreshold;
			num = 0f - fLastGyroValue;
		}
		else if (Singleton<GameOptionManager>.Instance.GetInputType() == E_InputType.Gyroscopic && m_bAccelerometer)
		{
			float num4 = 2f * Mathf.Max(0.3f, Singleton<GameOptionManager>.Instance.GetGyroSensibility());
			num = Input.acceleration.x * num4;
		}
		else
		{
			num = Singleton<InputManager>.Instance.GetAction(m_iInputIndex, EAction.Steer);
		}
		if (m_bMirrorMode)
		{
			return 0f - num;
		}
		if (Singleton<GameConfigurator>.Instance.GameModeType == E_GameModeType.TUTORIAL)
		{
			(Singleton<GameManager>.Instance.GameMode as TutorialGameMode).Direction(num);
		}
		return num;
	}

	public void SetInputIndex(int _inputIndex)
	{
		m_iInputIndex = _inputIndex;
	}

	public void OnVehicleRaceEnded(RcVehicle pVehicle)
	{
		if (GetVehicle().GetControlType() == RcVehicle.ControlType.Human)
		{
			SetAutopilotEnabled(_enabled: true);
		}
	}
}
