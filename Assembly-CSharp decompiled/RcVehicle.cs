using System;
using UnityEngine;

public class RcVehicle : MonoBehaviour
{
	public enum eVehicleState
	{
		S_IS_LOCKED,
		S_IS_AUTOPILOT,
		S_IS_TELEPORTING,
		S_IS_FALLING,
		S_IS_RUNNING,
		S_IS_DISABLED,
		STATE_COUNT
	}

	public enum RcInputs
	{
		ACTION_RACE_ACCELERATE = 100,
		ACTION_RACE_BREAK,
		ACTION_RACE_LEAN_LEFT,
		ACTION_RACE_LEAN_RIGHT,
		ACTION_RACE_LEAN,
		ACTION_RACE_TOGGLE_VIEW,
		ACTION_RACE_REAR_VIEW,
		ACTION_RACE_RESPAWN,
		ACTION_RACE_BOOST,
		ACTION_RACE_SKID,
		ACTION_RACE_LOOK_BACK,
		ACTION_RACE_HAND_BRAKE,
		ACTION_RACE_GEAR_SHIFT_UP,
		ACTION_RACE_GEAR_SHIFT_DOWN,
		ACTION_RACE_TOGGLE_AUTOPILOT
	}

	public enum ControlType
	{
		Human,
		AI,
		Net
	}

	public enum DriftStyle
	{
		Handbrake,
		Ridge_Racer
	}

	private const float DEFAULT_RESPAWN_DELAY = 1.5f;

	public Action OnTeleported;

	public Action OnStateChanged;

	public Action OnAutoPilotChanged;

	public Action OnRaceStated;

	public Action<RcVehicle> OnRaceEnded;

	public Action<int, int> OnLapEnded;

	public Action OnCount;

	public float m_fUsualHandicap;

	public float m_fDriftMinSpeedKph;

	public Vector3 m_vCameraOffset;

	public ControlType m_eControlType;

	public DriftStyle m_eDriftStyle;

	protected Vector3 m_vRespawnPosition;

	protected Quaternion m_qRespawnOrientation;

	protected bool m_bRaceEnded;

	protected bool[] m_vehicleState = new bool[6];

	protected float m_fTempHandicap;

	protected int m_iInvulnerableStartTimeMs;

	protected float m_fFallTimer;

	protected float m_fMoveFactor;

	protected float m_fSteeringFactor;

	protected bool m_bNoSteeringInput;

	protected float m_fWheelAccelMSS;

	protected float m_fWheelSpeedMS;

	protected float m_fSteeringAngleRad;

	protected eVehicleState m_ePrevState;

	protected RcVehiclePhysic m_pVehiclePhysic;

	protected int m_iVehicleId;

	protected float m_fDriftFactor;

	protected bool m_bFearsVehicleCollisions;

	protected RcVehicleCarac m_pVehicleCarac;

	protected RcGearBox m_pGearBox;

	protected int m_iPlayerNumber;

	protected RcVehicleRaceStats m_pRaceStats;

	protected Transform m_pTransform;

	protected float m_fRespawnDelay = 1.5f;

	protected AudioListener m_pAudioListener;

	protected int m_iSecureTeleport;

	protected Camera m_pAttachedCamera;

	public Action OnKilled;

	public Action OnRespawn;

	private Vector3 m_lastVelocity = Vector3.zero;

	private Vector3 m_lastAngularVelocity = Vector3.zero;

	private Rigidbody m_rigidbody;

	private Material m_kartMat;

	public float StuckDuration { get; set; }

	public Collider ColliderToIgnore { get; set; }

	public bool IsRespawning { get; set; }

	public Transform Transform
	{
		get
		{
			return m_pTransform;
		}
		set
		{
			m_pTransform = value;
		}
	}

	public Camera AttachedCamera
	{
		get
		{
			return m_pAttachedCamera;
		}
		set
		{
			m_pAttachedCamera = value;
		}
	}

	public CameraShaker CameraShaker { get; set; }

	public AudioListener AudioListener => m_pAudioListener;

	public RcVehicleRaceStats RaceStats
	{
		get
		{
			return m_pRaceStats;
		}
		set
		{
			m_pRaceStats = value;
		}
	}

	public Vector3 GetLocalVelocity()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)m_pVehiclePhysic != (Object)null)
		{
			return m_pVehiclePhysic.GetLocalVelocity();
		}
		return Vector3.zero;
	}

	public float GetLocalSpeed()
	{
		if ((Object)(object)m_pVehiclePhysic != (Object)null)
		{
			return m_pVehiclePhysic.GetLocalSpeed();
		}
		return 0f;
	}

	public virtual void SetArcadeDriftFactor(float factor)
	{
		if ((Object)(object)m_pVehiclePhysic != (Object)null)
		{
			m_pVehiclePhysic.SetDriftFactor(factor);
		}
	}

	public void Turn(float _steering, bool _noInput)
	{
		m_fSteeringFactor = Mathf.Clamp(_steering, -1f, 1f);
		m_bNoSteeringInput = _noInput;
		if (Object.op_Implicit((Object)(object)m_pVehiclePhysic))
		{
			m_pVehiclePhysic.SetSteeringAngle(m_fSteeringFactor);
		}
	}

	public bool IsLocked()
	{
		return m_vehicleState[0];
	}

	public bool IsAutoPilot()
	{
		return m_vehicleState[1];
	}

	public float GetWheelSpeedMS()
	{
		if ((Object)(object)m_pVehiclePhysic != (Object)null)
		{
			return m_pVehiclePhysic.GetWheelSpeedMS();
		}
		return 0f;
	}

	public float GetWheelAccelMSS()
	{
		return m_fWheelAccelMSS;
	}

	public float GetSpeedKPH()
	{
		return RcUtils.MsToKph(GetLocalSpeed());
	}

	public float GetMotorSpeedMS()
	{
		return GetWheelSpeedMS();
	}

	public float GetTempHandicap()
	{
		return m_fTempHandicap;
	}

	public float GetHandicap()
	{
		return Mathf.Min(0.99f, m_fUsualHandicap + m_fTempHandicap);
	}

	public float GetSteeringFactor()
	{
		return m_pVehiclePhysic.GetSteeringAngle();
	}

	public float GetSteeringAngle()
	{
		return m_pVehiclePhysic.GetSteeringAngleRad();
	}

	public float GetMoveFactor()
	{
		return m_fMoveFactor;
	}

	public int GetVehicleId()
	{
		return m_iVehicleId;
	}

	public float GetArcadeDriftFactor()
	{
		if ((Object)(object)m_pVehiclePhysic != (Object)null)
		{
			return m_pVehiclePhysic.GetDriftFactor();
		}
		return 0f;
	}

	public bool IsRaceEnded()
	{
		return m_bRaceEnded;
	}

	public float GetUsualHandicap()
	{
		return m_fUsualHandicap;
	}

	public Vector3 GetRespawnPos()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return m_vRespawnPosition;
	}

	public RcVehiclePhysic GetVehiclePhysic()
	{
		return m_pVehiclePhysic;
	}

	public Vector3 GetPosition()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return m_pVehiclePhysic.GetPosition();
	}

	public void SetPosition(Vector3 pos)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		m_pVehiclePhysic.SetPosition(pos);
		m_pTransform.position = pos;
	}

	public float GetDrift()
	{
		return m_fDriftFactor;
	}

	public bool IsFearingVehicleCollisions()
	{
		return m_bFearsVehicleCollisions;
	}

	public Vector3 GetCameraOffset()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return m_vCameraOffset;
	}

	public int GetPlayerNumber()
	{
		return m_iPlayerNumber;
	}

	public virtual bool IsBoosting()
	{
		return false;
	}

	public virtual float GetSkidMarksDetail()
	{
		return 1f;
	}

	public ControlType GetControlType()
	{
		return m_eControlType;
	}

	public DriftStyle GetDriftStyle()
	{
		return m_eDriftStyle;
	}

	public RcVehicleCarac GetCarac()
	{
		return m_pVehicleCarac;
	}

	public RcGearBox GetGearBox()
	{
		return m_pGearBox;
	}

	public void SetLocked(bool _locked)
	{
		m_vehicleState[0] = _locked;
	}

	public void SetTeleport(bool _bTeleport)
	{
		m_vehicleState[2] = _bTeleport;
		if (!_bTeleport)
		{
			m_iSecureTeleport = 0;
		}
	}

	public void SetRespawnOrientation(Quaternion _orient)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		m_qRespawnOrientation = _orient;
	}

	public void SetRespawnPos(Vector3 pos)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		m_vRespawnPosition = pos;
	}

	public void SetUsualHandicap(float _handicap)
	{
		m_fUsualHandicap = _handicap;
	}

	public void SetTempHandicap(float _handicap)
	{
		m_fTempHandicap = _handicap;
	}

	public void SetWheelSpeedMS(float _speed)
	{
		m_fWheelSpeedMS = _speed;
		m_pVehiclePhysic.SetWheelSpeedMS(_speed);
	}

	public void SetWheelAccelMSS(float _accel)
	{
		m_fWheelAccelMSS = _accel;
	}

	public void SetVehicleId(int _Num)
	{
		m_iVehicleId = _Num;
	}

	public void SetFearsVehicleCollisions(bool fears)
	{
		m_bFearsVehicleCollisions = fears;
	}

	public void SetDriftStyle(DriftStyle eStyle)
	{
		m_eDriftStyle = eStyle;
	}

	public RcVehicle()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		m_fDriftMinSpeedKph = 10f;
		m_vCameraOffset = Vector3.zero;
		m_bFearsVehicleCollisions = true;
		m_iPlayerNumber = -1;
		m_pVehicleCarac = null;
		m_pGearBox = null;
		m_pRaceStats = null;
		m_eControlType = ControlType.AI;
		m_eDriftStyle = DriftStyle.Handbrake;
		m_iVehicleId = 0;
		m_fFallTimer = 0f;
		m_ePrevState = eVehicleState.STATE_COUNT;
		for (int i = 0; i < 6; i++)
		{
			m_vehicleState[i] = false;
		}
		m_vehicleState[1] = true;
		m_bRaceEnded = false;
		m_fSteeringFactor = 0f;
		m_bNoSteeringInput = false;
		m_qRespawnOrientation = Quaternion.identity;
		m_vRespawnPosition = Vector3.zero;
		m_iInvulnerableStartTimeMs = 0;
		m_fUsualHandicap = 0f;
		m_fTempHandicap = 0f;
		m_fMoveFactor = 0f;
		m_fWheelAccelMSS = 0f;
		m_fWheelSpeedMS = 0f;
		m_fSteeringAngleRad = 0f;
		m_pVehiclePhysic = null;
		m_vehicleState[2] = false;
		m_fDriftFactor = 0f;
		m_iSecureTeleport = 0;
	}

	public virtual void Awake()
	{
		m_pVehicleCarac = ((Component)((Component)this).transform.parent).GetComponentInChildren<RcVehicleCarac>();
		m_pGearBox = ((Component)((Component)this).transform.parent).GetComponentInChildren<RcGearBox>();
		m_pVehiclePhysic = ((Component)((Component)this).transform.parent).GetComponentInChildren<RcVehiclePhysic>();
		m_pAudioListener = ((Component)((Component)this).transform.parent).GetComponentInChildren<AudioListener>();
		m_pTransform = ((Component)this).transform;
		m_rigidbody = ((Component)((Component)this).transform.parent).GetComponent<Rigidbody>();
	}

	public virtual void Start()
	{
		RegisterInputs();
		SetState(eVehicleState.S_IS_RUNNING, _Active: true);
		_ = ((RcKinematicPhysic)m_pVehiclePhysic).DeathMaskValue;
		m_kartMat = ((Renderer)((Component)((Component)((Component)this).GetComponent<KartKinematicPhysic>().m_pVehicleMesh).GetComponent<KartCarac>().CaracRenderer).GetComponent<SkinnedMeshRenderer>()).material;
	}

	public virtual void FixedUpdate()
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		if (m_vehicleState[5] || Time.fixedDeltaTime <= 0f)
		{
			return;
		}
		if (m_vehicleState[4])
		{
			ManageRunState();
		}
		if (m_vehicleState[3])
		{
			ManageFallState();
		}
		if (GetState(eVehicleState.S_IS_TELEPORTING))
		{
			m_iSecureTeleport++;
			if (m_iSecureTeleport > 2)
			{
				m_vehicleState[2] = false;
				m_iSecureTeleport = 0;
			}
		}
		m_lastVelocity = m_rigidbody.velocity;
		m_lastAngularVelocity = m_rigidbody.angularVelocity;
	}

	public void Enable(bool enable)
	{
		m_pVehiclePhysic.Enable(enable);
		SetState(eVehicleState.S_IS_DISABLED, !enable);
	}

	public bool IsEnabled()
	{
		return m_pVehiclePhysic.IsEnabled();
	}

	public void InitPosition()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		Vector3 val = new Vector3(0f, 0f, 1000f);
		Quaternion identity = Quaternion.identity;
		val = m_pTransform.position;
		identity = m_pTransform.rotation;
		val.y += 2f;
		m_pTransform.position = val;
		Teleport(val, identity);
	}

	public void Reset()
	{
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)m_pVehiclePhysic != (Object)null)
		{
			m_pVehiclePhysic.Reset();
		}
		m_fFallTimer = 0f;
		m_ePrevState = eVehicleState.STATE_COUNT;
		for (int i = 0; i < 1; i++)
		{
			m_vehicleState[i] = false;
		}
		for (int j = 2; j < 6; j++)
		{
			m_vehicleState[j] = false;
		}
		m_bRaceEnded = false;
		m_fSteeringFactor = 0f;
		m_bNoSteeringInput = false;
		m_fWheelSpeedMS = 0f;
		m_fWheelAccelMSS = 0f;
		m_fSteeringAngleRad = 0f;
		m_qRespawnOrientation = Quaternion.identity;
		m_vRespawnPosition = Vector3.zero;
	}

	public virtual float GetMaxSpeed()
	{
		if (m_pVehiclePhysic.IsControlDisabled() || m_pVehiclePhysic.IsDampingVelocity())
		{
			return 0f;
		}
		return m_pGearBox.GetMaxSpeed();
	}

	public virtual void ComputeWheelSpeed()
	{
		m_fWheelSpeedMS = m_pVehiclePhysic.GetWheelSpeedMS();
	}

	public float SteeringRadiusToAngle(float _radius)
	{
		return Mathf.Atan(m_pVehiclePhysic.GetFrontToRearWheelLength() / _radius);
	}

	public virtual void Respawn()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		if (OnRespawn != null)
		{
			OnRespawn();
		}
		IgnoreCollision(ignore: false);
		Vector3 val = m_qRespawnOrientation * Vector3.up * 2f;
		Vector3 val2 = m_vRespawnPosition + val;
		Quaternion val3 = m_qRespawnOrientation;
		if (m_qRespawnOrientation == Quaternion.identity)
		{
			val3 = m_pTransform.rotation;
		}
		Teleport(val2, val3);
		m_fWheelAccelMSS = 0f;
		m_fWheelSpeedMS = 0f;
		if (m_eControlType == ControlType.Human)
		{
			((Component)AttachedCamera).GetComponent<CamStateRespawn>().Setup(val2, val3);
			((Component)AttachedCamera).GetComponent<CameraBase>().SwitchCamera(ECamState.Respawn, ECamState.TransCut);
		}
	}

	public void Accelerate()
	{
		Accelerate(1f);
		Brake(0f);
	}

	public void Accelerate(float _accelerationPrc)
	{
		m_fMoveFactor = _accelerationPrc;
		m_pVehiclePhysic.SetMotorTorque(_accelerationPrc);
	}

	public void Decelerate()
	{
		m_fMoveFactor = 0f;
		Accelerate(0f);
		Brake(0f);
	}

	public void Brake()
	{
		Brake(1f);
	}

	public void Brake(float _brakingPrc)
	{
		if (_brakingPrc != 0f)
		{
			m_kartMat.SetInt("_EmissivePower", 50);
			m_fMoveFactor = 0f - _brakingPrc;
		}
		else
		{
			m_kartMat.SetInt("_EmissivePower", 0);
		}
		m_pVehiclePhysic.SetBrake(_brakingPrc);
	}

	public void ForceRespawn()
	{
		if (!GetState(eVehicleState.S_IS_FALLING) && !GetState(eVehicleState.S_IS_LOCKED))
		{
			m_ePrevState = eVehicleState.S_IS_FALLING;
			SetState(eVehicleState.S_IS_RUNNING, _Active: true);
		}
	}

	public void Teleport(Vector3 _TeleportPos, Quaternion _TeleportOrientation)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		Teleport(_TeleportPos, _TeleportOrientation, Vector3.zero);
	}

	public void Teleport(Vector3 _TeleportPos, Quaternion _TeleportOrientation, Vector3 linearVelocity)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		SetTeleport(_bTeleport: true);
		m_fSteeringAngleRad = 0f;
		if (Object.op_Implicit((Object)(object)m_pVehiclePhysic))
		{
			m_pVehiclePhysic.Teleport(_TeleportPos, _TeleportOrientation, linearVelocity);
		}
		if (OnTeleported != null)
		{
			OnTeleported();
		}
	}

	public void SetAutoPilot(bool _bIsAutoPilot)
	{
		m_vehicleState[1] = _bIsAutoPilot;
		if (OnAutoPilotChanged != null)
		{
			OnAutoPilotChanged();
		}
	}

	public void SetState(eVehicleState _State, bool _Active)
	{
		switch (_State)
		{
		case eVehicleState.S_IS_RUNNING:
			if (_Active)
			{
				OnStartRunState();
				if (m_ePrevState < eVehicleState.STATE_COUNT)
				{
					SetState(m_ePrevState, _Active: false);
				}
				m_ePrevState = _State;
			}
			else
			{
				OnEndRunState();
			}
			break;
		case eVehicleState.S_IS_FALLING:
			if (_Active)
			{
				OnStartFallState();
				if (m_ePrevState < eVehicleState.STATE_COUNT)
				{
					SetState(m_ePrevState, _Active: false);
				}
				m_ePrevState = _State;
			}
			else
			{
				OnEndFallState();
			}
			break;
		}
		m_vehicleState[(int)_State] = _Active;
		if (OnStateChanged != null)
		{
			OnStateChanged();
		}
	}

	public bool GetState(eVehicleState _State)
	{
		return m_vehicleState[(int)_State];
	}

	public void OnStartFallState()
	{
		m_fFallTimer = m_fRespawnDelay;
	}

	public bool IsFallFinished()
	{
		return m_fFallTimer <= 0f;
	}

	public void ManageFallState()
	{
		if (m_fFallTimer > 0f)
		{
			m_fFallTimer -= Time.fixedDeltaTime;
			if (IsFallFinished())
			{
				m_fFallTimer = 0f;
				EndOfRespawn();
			}
		}
	}

	public void EndOfRespawn()
	{
		SetState(eVehicleState.S_IS_RUNNING, _Active: true);
		if (Object.op_Implicit((Object)(object)m_pVehiclePhysic))
		{
			m_pVehiclePhysic.ResetTouchedDeath();
		}
	}

	public void OnEndFallState()
	{
		m_fFallTimer = 0f;
		Respawn();
	}

	public void OnStartRunState()
	{
	}

	public virtual void ManageRunState()
	{
		float num = Time.deltaTime * 1000f * 0.001f;
		float wheelSpeedMS = GetWheelSpeedMS();
		ComputeWheelSpeed();
		m_fWheelAccelMSS = (GetWheelSpeedMS() - wheelSpeedMS) / num;
	}

	public void OnEndRunState()
	{
	}

	public int GetGroundSurface()
	{
		return m_pVehiclePhysic.GetGroundSurface();
	}

	public Vector3 ForecastPosition(float dtSec)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		if (Object.op_Implicit((Object)(object)m_pVehiclePhysic))
		{
			return m_pVehiclePhysic.ForecastPosition(dtSec);
		}
		return m_pTransform.position;
	}

	public float GetRealSpeedMs()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		if (!((Object)(object)m_pVehiclePhysic != (Object)null))
		{
			return 0f;
		}
		Vector3 linearVelocity = m_pVehiclePhysic.GetLinearVelocity();
		return linearVelocity.magnitude;
	}

	public float GetMinSpeed()
	{
		return m_pGearBox.GetBackwardMaxSpeed();
	}

	public Vector3 GetCameraTargetPoint()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		Vector3 val = Vector3.zero;
		int nbWheels = m_pVehiclePhysic.GetNbWheels();
		for (int i = 0; i < nbWheels; i++)
		{
			val += m_pVehiclePhysic.GetWheel(i).GetWorldPos();
		}
		return val / (float)nbWheels;
	}

	public int GetNbWheels()
	{
		if (Object.op_Implicit((Object)(object)m_pVehiclePhysic))
		{
			return m_pVehiclePhysic.GetNbWheels();
		}
		return 0;
	}

	public int GetWheelSurface(int _wheelIndex)
	{
		return m_pVehiclePhysic.GetWheel(_wheelIndex).GroundSurface;
	}

	public void ForceResetWheelSurface()
	{
		for (int i = 0; i < m_pVehiclePhysic.GetNbWheels(); i++)
		{
			m_pVehiclePhysic.GetWheel(i).GroundSurface = 0;
		}
	}

	public bool IsOnGround(int _wheelIndex)
	{
		return m_pVehiclePhysic.GetWheel(_wheelIndex).isGrounded();
	}

	public bool IsOnGround()
	{
		return m_pVehiclePhysic.IsGrounded();
	}

	public bool IsAllWheelsOnGround()
	{
		return m_pVehiclePhysic.IsAllWheelsGrounded();
	}

	public Vector3 GetCameraAt()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)GetVehiclePhysic() != (Object)null)
		{
			return GetVehiclePhysic().GetVehicleBodyTransform().rotation * Vector3.forward;
		}
		return Vector3.forward;
	}

	public Vector3 GetCameraUp()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)GetVehiclePhysic() != (Object)null)
		{
			return GetVehiclePhysic().GetVehicleBodyTransform().rotation * Vector3.up;
		}
		return Vector3.up;
	}

	public float GetDriftRatio()
	{
		if (Object.op_Implicit((Object)(object)m_pVehiclePhysic) && IsOnGround())
		{
			return m_pVehiclePhysic.GetDriftRatio();
		}
		return 0f;
	}

	public void SetDrift(float _factor)
	{
		m_fDriftFactor = _factor;
	}

	public void AddCollisionListener(RcCollisionListener pListener)
	{
		if (Object.op_Implicit((Object)(object)GetVehiclePhysic()))
		{
			GetVehiclePhysic().AddCollisionListener(pListener);
		}
	}

	public void RemoveCollisionListener(RcCollisionListener pListener)
	{
		if (Object.op_Implicit((Object)(object)GetVehiclePhysic()))
		{
			GetVehiclePhysic().RemoveCollisionListener(pListener);
		}
	}

	public void RegisterInputs()
	{
	}

	public Quaternion GetOrientation()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return m_pTransform.rotation;
	}

	public void SetControlType(ControlType eType)
	{
		if (m_eControlType != eType)
		{
			if (eType == ControlType.Human)
			{
				SetAutoPilot(_bIsAutoPilot: false);
			}
			m_eControlType = eType;
		}
		if (Object.op_Implicit((Object)(object)m_pAudioListener))
		{
			((Behaviour)m_pAudioListener).enabled = m_eControlType == ControlType.Human;
		}
	}

	public float GetTimeToStop()
	{
		if (Object.op_Implicit((Object)(object)m_pVehicleCarac))
		{
			return m_pVehicleCarac.GetTimeToStop(GetLocalSpeed());
		}
		return 0f;
	}

	public void SetVelocity()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		m_rigidbody.velocity = m_lastVelocity;
		m_rigidbody.angularVelocity = m_lastAngularVelocity;
	}

	public void IgnoreCollision(bool ignore)
	{
		IsRespawning = ignore;
		if ((Object)(object)ColliderToIgnore != (Object)null)
		{
			Physics.IgnoreCollision(((Component)((Component)m_pVehiclePhysic).transform.parent).GetComponent<Collider>(), ColliderToIgnore, ignore);
			m_pVehiclePhysic.SetWheelsIgnoreCollider(ColliderToIgnore, ignore);
			if (!ignore)
			{
				ColliderToIgnore = null;
			}
		}
	}

	public void SetRaceEnded(bool _raceEnded)
	{
		m_bRaceEnded = _raceEnded;
	}

	public void Kill(float respawnDelay)
	{
		m_fRespawnDelay = respawnDelay;
		SetState(eVehicleState.S_IS_FALLING, _Active: true);
		if (OnKilled != null)
		{
			OnKilled();
		}
	}
}
