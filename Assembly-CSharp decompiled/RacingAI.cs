using System;
using System.Runtime.CompilerServices;
using UnityEngine;

[Serializable]
public class RacingAI
{
	public const int COLLISION_HISTORY_SIZE = 5;

	public const float RAIL_TRANSITION_SPEED_MS = 10f;

	private const float SAMPLING = 200f;

	private RcVirtualController _virtualController;

	protected Vector3 _previousRailPoint = Vector3.zero;

	private RcFastPath _idealPath;

	protected float _drivePriority;

	protected PathPosition _pathPosition = PathPosition.UNDEFINED_POSITION;

	protected bool _catchMode;

	protected bool _railTransition;

	public PidController _pidController;

	private E_AIMode _mode;

	protected E_AIMode _previousMode;

	protected float _jamTime;

	protected float _antiJamTime;

	protected float _bigJamTime;

	protected float _antiBigJamTime = 5f;

	protected float _reverseTime;

	protected float _antiReverseTime;

	protected Vector3 _capturedPos = Vector3.zero;

	protected float _captureTime;

	protected float _jamSpeed = 3f;

	protected float _collCheck = 0.5f;

	protected float _bigJamSpeed = 3f;

	protected float _bigJameCheck = 3f;

	protected float _antiJamStart = 0.5f;

	protected float _antiBigJamStart = 15f;

	protected float _antiReverseStart = 1.5f;

	public float _antiJamDelay = 1.5f;

	protected float _antiJamReload = 2.2f;

	protected float _antiBigJamReload;

	protected float _reverseDot = 85f;

	protected float _stopAntiReverseDot = 75f;

	protected float _antiReverseDelay = 1.5f;

	protected float _antiReverseReload = 2.2f;

	protected float _startModeDelay = 2f;

	protected float _startModeTime;

	protected float _closeDistance;

	protected float _farDistance;

	protected float _closeDynamic;

	protected float _closeStatic;

	protected float _farDynamic;

	protected float _farStatic;

	public float _minForecastDist = 10f;

	protected bool _debugInfoOn = true;

	protected bool _forcePathRecomputing;

	protected bool _mobilePathTarget;

	protected float m_SpeedLimiter;

	protected float m_fSlowDown;

	protected float m_fWantedSpeed;

	public float m_fLateralDistToPath;

	public float m_CenterToPathDist;

	public TargetPointinfo m_TargetInfo = new TargetPointinfo();

	protected E_AILevel _level;

	private float m_forecast_time;

	public float LateralDistToCenter => m_fLateralDistToPath + m_CenterToPathDist;

	public float LateralShift { get; set; }

	public E_AILevel Level
	{
		get
		{
			return _level;
		}
		set
		{
			_level = value;
		}
	}

	public PidController PidController => _pidController;

	public PathPosition PathPosition
	{
		get
		{
			return _pathPosition;
		}
		set
		{
			_pathPosition = value;
		}
	}

	public int CurrentPathIndex => _pathPosition.index;

	public Vector3 CurrentTangent
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public Vector3 CurrentBinormal
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public Vector3 ProjectionOnPath
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public float ClosestSegmentRatio => _pathPosition.ratio;

	public E_AIMode Mode
	{
		get
		{
			return _mode;
		}
		set
		{
			_mode = value;
		}
	}

	public E_AIMode PreviousMode => _previousMode;

	public bool IsRailTransition
	{
		get
		{
			return _railTransition;
		}
		set
		{
			_railTransition = value;
		}
	}

	public float DrivePriority
	{
		get
		{
			return _drivePriority;
		}
		set
		{
			_drivePriority = value;
		}
	}

	public float AntiJamRemainingTime => _antiJamTime;

	public float AntiReverseRemainingTime => _antiReverseTime;

	public float AntiBigJamRemainingTime => _antiBigJamTime;

	public float StartModeTime => _startModeTime;

	public float StartModeDelay => _startModeDelay;

	public RcVehicle Vehicle => _virtualController.GetVehicle();

	public RcFastPath IdealPath
	{
		set
		{
			_idealPath = value;
		}
	}

	public RcVirtualController VirtualController
	{
		get
		{
			return _virtualController;
		}
		set
		{
			_virtualController = value;
		}
	}

	public float Steer => _virtualController.GetSteer();

	public float SpeedBehaviour => _virtualController.GetSpeedBehaviour();

	public RcFastPath CurrentPath => _idealPath;

	~RacingAI()
	{
		Term();
	}

	public virtual void Update()
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		if (Vehicle.GetControlType() == RcVehicle.ControlType.Net)
		{
			return;
		}
		if (!Vehicle.IsLocked())
		{
			_captureTime += Time.deltaTime;
			if (_captureTime > _bigJameCheck)
			{
				Vector3 val = Vehicle.GetPosition() - _capturedPos;
				float num = _bigJamSpeed * _bigJameCheck * _bigJamSpeed * _bigJameCheck;
				if (val.sqrMagnitude < num && Vehicle.GetMaxSpeed() > _bigJamSpeed)
				{
					_bigJamTime += _bigJameCheck;
				}
				else
				{
					_bigJamTime = 0f;
				}
				_captureTime = 0f;
				_capturedPos = Vehicle.GetPosition();
			}
			if (_mode == E_AIMode.DRIVEN_MODE)
			{
				bool flag = true;
				if (_jamTime < 0f || (flag && Mathf.Abs(Vehicle.GetRealSpeedMs()) < _jamSpeed && Vehicle.GetMaxSpeed() > _jamSpeed))
				{
					_jamTime += Time.deltaTime;
				}
				else
				{
					_jamTime = 0f;
				}
			}
			if (_pathPosition.index != -1 && _idealPath != null)
			{
				Vector3 targetPoint = GetTargetPoint();
				PathPosition pathPosition = _pathPosition;
				_idealPath.UpdatePathPosition(ref pathPosition, targetPoint, 3, 0, _2D: false, _idealPath.IsLooping());
				Vector3 segment = _idealPath.GetSegment(pathPosition.index);
				float num2 = Vector3.Dot(segment.normalized, Vehicle.GetCameraAt()) * 57.29578f;
				if (num2 < _reverseDot * ((float)Math.PI / 180f))
				{
					_reverseTime += Time.deltaTime;
				}
				else
				{
					_reverseTime = 0f;
				}
				if (num2 > _stopAntiReverseDot * ((float)Math.PI / 180f))
				{
					_antiReverseTime = 0f;
				}
			}
		}
		if (_bigJamTime >= _antiBigJamStart)
		{
			StartAntiBigJam();
		}
		if (_jamTime > _antiJamStart)
		{
			StartAntiJam();
		}
		if (_reverseTime >= _antiReverseStart)
		{
			StartAntiReverse();
		}
		if (_antiJamTime > 0f)
		{
			_antiJamTime -= Time.deltaTime;
		}
		if (_antiBigJamTime > 0f)
		{
			_antiBigJamTime -= Time.deltaTime;
		}
		if (_antiReverseTime > 0f)
		{
			_antiReverseTime -= Time.deltaTime;
		}
		if (_mode == E_AIMode.START_MODE && _startModeTime > 0f)
		{
			_startModeTime -= Time.deltaTime;
		}
	}

	public virtual void Init()
	{
		_forcePathRecomputing = true;
		_pidController = new PidController();
		RcVehicle vehicle = Vehicle;
		vehicle.OnAutoPilotChanged = (Action)Delegate.Combine(vehicle.OnAutoPilotChanged, new Action(EventRaised));
		RcVehicle vehicle2 = Vehicle;
		vehicle2.OnTeleported = (Action)Delegate.Combine(vehicle2.OnTeleported, new Action(Reset));
		LateralShift = 0f;
	}

	private void EventRaised()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		_pathPosition = PathPosition.UNDEFINED_POSITION;
		_railTransition = false;
		_catchMode = false;
		_mode = E_AIMode.IDLE_MODE;
		_previousMode = E_AIMode.IDLE_MODE;
		_previousRailPoint = Vector3.zero;
		_drivePriority = 0f;
		_jamTime = 0f;
		_antiJamTime = 0f;
		_forcePathRecomputing = true;
	}

	public bool MustRecomputePath()
	{
		return true;
	}

	public void StartStartMode()
	{
		_startModeTime = _startModeDelay;
	}

	public virtual void StartAntiJam()
	{
		_antiJamTime = _antiJamDelay;
		_jamTime = 0f - _antiJamReload;
	}

	public void StartAntiBigJam()
	{
		Vehicle.ForceRespawn();
		_bigJamTime = 0f - _antiBigJamReload;
	}

	public void StartAntiReverse()
	{
		_antiReverseTime = _antiReverseDelay;
		_reverseTime = 0f - _antiReverseReload;
	}

	public void SetForcePathRecomputing(bool pForce)
	{
		_forcePathRecomputing = pForce;
	}

	public void ForcePathRecomputing()
	{
		_forcePathRecomputing = true;
	}

	public void SetDriveParameters(float pWantedSteer, float pSpeedBehaviour)
	{
		_virtualController.setDriveParameters(pWantedSteer, pSpeedBehaviour);
	}

	public void Reset()
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		_pathPosition = PathPosition.UNDEFINED_POSITION;
		_railTransition = false;
		_catchMode = false;
		_forcePathRecomputing = true;
		_mode = E_AIMode.IDLE_MODE;
		_previousMode = E_AIMode.IDLE_MODE;
		_previousRailPoint = Vector3.zero;
		_drivePriority = 0f;
		_jamTime = 0f;
		_reverseTime = 0f;
		_antiJamTime = 0f;
		LateralShift = 0f;
	}

	public void Term()
	{
		RcVehicle vehicle = Vehicle;
		vehicle.OnStateChanged = (Action)Delegate.Remove(vehicle.OnStateChanged, new Action(EventRaised));
		RcVehicle vehicle2 = Vehicle;
		vehicle2.OnAutoPilotChanged = (Action)Delegate.Remove(vehicle2.OnAutoPilotChanged, new Action(EventRaised));
	}

	public float CalcDistanceToTarget(float dist)
	{
		if (dist < _minForecastDist)
		{
			dist = _minForecastDist;
		}
		float closestSegmentRatio = ClosestSegmentRatio;
		if (closestSegmentRatio > 0f)
		{
			float segmentLength = CurrentPath.GetSegmentLength(CurrentPathIndex);
			dist += segmentLength * closestSegmentRatio;
		}
		return dist;
	}

	public Vector3 GetTargetPoint()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		int posAtDist = CurrentPath.GetPosAtDist(CurrentPathIndex, CalcDistanceToTarget(Vehicle.GetLocalSpeed() * m_forecast_time), out var position, out var ratio, use_spline: true);
		Vector3 val = Vector3.Slerp(CurrentPath.GetBiNormal(posAtDist), CurrentPath.GetBiNormal(CurrentPath.NextIndex(posAtDist)), ratio);
		return position + val * LateralShift;
	}

	public float CalcWantedSpeed(AIDriveSettings ai_settings, ref float slow_down, float turn_angle, float max_speed)
	{
		RcFastValuePath rcFastValuePath = (RcFastValuePath)CurrentPath;
		slow_down += Mathf.Abs(turn_angle) * ai_settings.m_AngleSpeedFactor;
		float num = (RcUtils.KphToMs(Vehicle.GetVehiclePhysic().ModifiedSpeed) + ai_settings.m_WantedSpeedAdd) * max_speed - slow_down;
		if (rcFastValuePath.PathType == E_PathType.AVERAGE)
		{
			num *= ai_settings.m_AveragePathSpeedFactor;
		}
		else if (rcFastValuePath.PathType == E_PathType.BAD)
		{
			num *= ai_settings.m_BadPathSpeedFactor;
		}
		if (num < 10f)
		{
			num = 10f;
		}
		return num;
	}

	public void UpdatePositionInfo()
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentPathIndex != -1)
		{
			float ratio = PathPosition.ratio;
			CurrentPath.GetRawPos(PathPosition.index, ratio, out var outPos, use_spline: true);
			int num = CurrentPath.NextIndex(CurrentPathIndex);
			ProjectionOnPath = outPos;
			CurrentTangent = Vector3.Slerp(CurrentPath.GetTangent(CurrentPathIndex), CurrentPath.GetTangent(num), ratio);
			CurrentBinormal = Vector3.Slerp(CurrentPath.GetBiNormal(CurrentPathIndex), CurrentPath.GetBiNormal(num), ratio);
			m_fLateralDistToPath = Vector3.Dot(Vehicle.GetPosition() - outPos, CurrentBinormal);
		}
	}

	public void UpdateTargetInfo()
	{
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		int posAtDist = CurrentPath.GetPosAtDist(CurrentPathIndex, CalcDistanceToTarget(Vehicle.GetLocalSpeed() * m_forecast_time), out var position, out var ratio, use_spline: true);
		int num = CurrentPath.NextIndex(posAtDist);
		m_TargetInfo.m_Angle = Mathf.Lerp(CurrentPath.GetAngle(posAtDist), CurrentPath.GetAngle(num), ratio);
		m_TargetInfo.m_MaxSpeed = Mathf.Lerp(CurrentPath.GetMaxSpeedFactor(posAtDist), CurrentPath.GetMaxSpeedFactor(num), ratio);
		m_TargetInfo.m_LeftWidth = Mathf.Lerp(CurrentPath.GetLeftWidth(posAtDist), CurrentPath.GetLeftWidth(num), ratio);
		m_TargetInfo.m_RightWidth = Mathf.Lerp(CurrentPath.GetRightWidth(posAtDist), CurrentPath.GetRightWidth(num), ratio);
		m_TargetInfo.m_Binormal = Vector3.Slerp(CurrentPath.GetBiNormal(posAtDist), CurrentPath.GetBiNormal(num), ratio);
		m_TargetInfo.m_Pos = position + m_TargetInfo.m_Binormal * LateralShift;
	}

	public void DrawAvoidanceDebugLine(Vector3 a, Vector3 b, Color color)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		if (GamePreferences.AI_Debug.Value)
		{
			Debug.DrawLine(a, b, color);
		}
	}

	public void UpdateAvoidance(RacingAI[] pAis, int nb_ais, AIDriveSettings ai_settings)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0307: Unknown result type (might be due to invalid IL or missing references)
		//IL_0314: Unknown result type (might be due to invalid IL or missing references)
		//IL_0321: Unknown result type (might be due to invalid IL or missing references)
		//IL_032d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0332: Unknown result type (might be due to invalid IL or missing references)
		//IL_0336: Unknown result type (might be due to invalid IL or missing references)
		//IL_033b: Unknown result type (might be due to invalid IL or missing references)
		//IL_033d: Unknown result type (might be due to invalid IL or missing references)
		//IL_034a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0357: Unknown result type (might be due to invalid IL or missing references)
		//IL_0363: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0503: Unknown result type (might be due to invalid IL or missing references)
		//IL_0505: Unknown result type (might be due to invalid IL or missing references)
		//IL_0507: Unknown result type (might be due to invalid IL or missing references)
		//IL_0509: Unknown result type (might be due to invalid IL or missing references)
		//IL_050b: Unknown result type (might be due to invalid IL or missing references)
		//IL_050f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0511: Unknown result type (might be due to invalid IL or missing references)
		//IL_0516: Unknown result type (might be due to invalid IL or missing references)
		//IL_0519: Unknown result type (might be due to invalid IL or missing references)
		//IL_051b: Unknown result type (might be due to invalid IL or missing references)
		//IL_051d: Unknown result type (might be due to invalid IL or missing references)
		//IL_052c: Unknown result type (might be due to invalid IL or missing references)
		//IL_052f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0549: Unknown result type (might be due to invalid IL or missing references)
		//IL_054e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0553: Unknown result type (might be due to invalid IL or missing references)
		//IL_0556: Unknown result type (might be due to invalid IL or missing references)
		//IL_0558: Unknown result type (might be due to invalid IL or missing references)
		//IL_058b: Unknown result type (might be due to invalid IL or missing references)
		//IL_058d: Unknown result type (might be due to invalid IL or missing references)
		//IL_058f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0599: Unknown result type (might be due to invalid IL or missing references)
		//IL_059c: Unknown result type (might be due to invalid IL or missing references)
		//IL_059e: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_05cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_05de: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0600: Unknown result type (might be due to invalid IL or missing references)
		//IL_0565: Unknown result type (might be due to invalid IL or missing references)
		//IL_055e: Unknown result type (might be due to invalid IL or missing references)
		//IL_056f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0571: Unknown result type (might be due to invalid IL or missing references)
		//IL_0573: Unknown result type (might be due to invalid IL or missing references)
		//IL_0575: Unknown result type (might be due to invalid IL or missing references)
		//IL_0577: Unknown result type (might be due to invalid IL or missing references)
		//IL_057c: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentPathIndex == -1)
		{
			return;
		}
		RcVehiclePhysic vehiclePhysic = Vehicle.GetVehiclePhysic();
		float leftWidth = m_TargetInfo.m_LeftWidth;
		float rightWidth = m_TargetInfo.m_RightWidth;
		float num = leftWidth + rightWidth;
		float num2 = vehiclePhysic.BoxColliderSize.x * 0.5f;
		float num3 = 1f / Mathf.Max(0.1f, num2);
		float obstacleMaxDetectDist = ai_settings.m_ObstacleMaxDetectDist;
		float num4 = 1f / Mathf.Max(0.1f, obstacleMaxDetectDist);
		float num5 = 10f / Mathf.Max(0.1f, num);
		int num6 = (int)Mathf.Round(num * num3);
		int num7 = num6 - 1;
		float[] array = new float[num6];
		float num8 = 0f - leftWidth;
		for (int i = 0; i < num6; i++)
		{
			float num9 = Mathf.Abs(num8);
			if (m_TargetInfo.m_Angle * num8 < 0f)
			{
				num9 *= Mathf.Max(1f, m_TargetInfo.m_Angle * 0.1f);
			}
			num9 += Mathf.Abs(num8 - m_fLateralDistToPath);
			array[i] = num9 * num5;
			num8 += num2;
		}
		array[0] += 10f;
		array[num6 - 1] += 10f;
		bool flag = false;
		float num10 = (0f - vehiclePhysic.BoxColliderSize.z) * 2f;
		Vector3 position = Vehicle.GetPosition();
		Vector3 linearVelocity = vehiclePhysic.GetLinearVelocity();
		Vector3 val = ((vehiclePhysic.GetLocalSpeed() < 1f) ? ((Component)vehiclePhysic).transform.forward : linearVelocity.normalized);
		m_SpeedLimiter = 1000f;
		AIObstacle[] array2 = new AIObstacle[8];
		int num11 = 0;
		for (int j = 0; j < nb_ais; j++)
		{
			RacingAI racingAI = pAis[j];
			if (racingAI == this)
			{
				continue;
			}
			RcVehiclePhysic vehiclePhysic2 = racingAI.Vehicle.GetVehiclePhysic();
			float num12 = Vector3.Dot(racingAI.Vehicle.GetPosition() - position, val);
			if (num10 < num12 && num12 < obstacleMaxDetectDist)
			{
				float num13 = Vector3.Dot(linearVelocity - vehiclePhysic2.GetLinearVelocity(), val);
				if (!(num13 < -5f))
				{
					flag = true;
					AIObstacle aIObstacle = new AIObstacle();
					aIObstacle.m_Pos = racingAI.Vehicle.GetPosition();
					aIObstacle.m_Width = vehiclePhysic2.radius;
					aIObstacle.m_DistForward = num12;
					aIObstacle.m_ForwardSpeedDiff = num13;
					array2[num11++] = aIObstacle;
				}
			}
		}
		for (int k = 0; k < num11; k++)
		{
			AIObstacle aIObstacle2 = array2[k];
			float num14 = (obstacleMaxDetectDist - aIObstacle2.m_DistForward) * num4;
			PathPosition pathPosition = new PathPosition(PathPosition.index, PathPosition.ratio, 1000000f);
			CurrentPath.UpdatePosition(ref pathPosition, aIObstacle2.m_Pos, CurrentPathIndex, CurrentPath.NextIndex(CurrentPathIndex, 5), _loopSearch: true);
			int index = pathPosition.index;
			int num15 = CurrentPath.NextIndex(pathPosition.index);
			Vector3 val2 = RcUtils.CalcSplinePoint(CurrentPath.GetControlPointPos(index), CurrentPath.GetPostTangent(index), CurrentPath.GetPreTangent(num15), CurrentPath.GetControlPointPos(num15), pathPosition.ratio);
			float num16 = Vector3.Dot(aIObstacle2.m_Pos - val2, Vector3.Slerp(CurrentPath.GetBiNormal(index), CurrentPath.GetBiNormal(num15), pathPosition.ratio));
			float num17 = ai_settings.m_ObstacleCost * num14 * aIObstacle2.m_ForwardSpeedDiff;
			float num18 = vehiclePhysic.radius + aIObstacle2.m_Width;
			float num19 = Mathf.Abs(num16 - m_fLateralDistToPath);
			if (!(num19 < num18 * 4f))
			{
				continue;
			}
			index = (int)Mathf.Round((leftWidth + num16) * num3);
			int num20 = 4 * (int)(aIObstacle2.m_Width * num3) + 1;
			for (int l = index - num20; l <= index + num20; l++)
			{
				if (l >= 0 && l <= num7)
				{
					array[l] += num17;
				}
			}
			if (num19 < num18 && aIObstacle2.m_DistForward > 0f && aIObstacle2.m_DistForward < vehiclePhysic.GetLocalSpeed() * m_forecast_time + num18)
			{
				m_SpeedLimiter = Mathf.Clamp(vehiclePhysic.GetLocalSpeed() - aIObstacle2.m_ForwardSpeedDiff * num14 - 5f, -1f, m_SpeedLimiter);
			}
		}
		if (flag)
		{
			float num21 = 1000000f;
			int num22 = -1;
			for (int m = 0; m < num6; m++)
			{
				if (array[m] < num21)
				{
					num22 = m;
					num21 = array[m];
				}
			}
			if (num22 >= 0)
			{
				LateralShift = (float)num22 * num2 - leftWidth;
			}
			if (GamePreferences.AI_Debug.Value)
			{
				Vector3 binormal = m_TargetInfo.m_Binormal;
				Vector3 val3 = m_TargetInfo.m_Pos - leftWidth * m_TargetInfo.m_Binormal;
				Vector3 b = val3 + num * binormal;
				Vector3 val4 = val3;
				Vector3 a = val3;
				Vector3 val5 = num2 * binormal;
				DrawAvoidanceDebugLine(val3, b, Color.cyan);
				for (int n = 0; n < num6; n++)
				{
					Vector3 val6 = val4 + CurrentTangent * Mathf.Min(array[n] * 0.1f, 10f);
					DrawAvoidanceDebugLine(a, val6, (n == 0) ? Color.cyan : Color.yellow);
					a = val6;
					val4 += val5;
				}
				DrawAvoidanceDebugLine(a, b, Color.cyan);
				Vector3 val7 = val3 + leftWidth * binormal;
				DrawAvoidanceDebugLine(val7 - CurrentTangent, val7 + CurrentTangent, Color.white);
				Vector3 val8 = val3 + (float)num22 * num2 * binormal;
				DrawAvoidanceDebugLine(val8 - CurrentTangent, val8 + CurrentTangent, Color.cyan);
			}
		}
		else
		{
			LateralShift *= 0.9f;
		}
	}

	public void ComputeControls(AIDriveSettings ai_settings, ref float steering, ref float speedCommand)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		_ = (RcFastValuePath)CurrentPath;
		Vector3 position = Vehicle.GetPosition();
		Transform transform = ((Component)Vehicle.GetVehiclePhysic()).transform;
		float localSpeed = Vehicle.GetLocalSpeed();
		m_forecast_time = ai_settings.m_ForecastTime;
		Vector3 val = m_TargetInfo.m_Pos - position;
		val.Normalize();
		steering = (0f - ai_settings.m_AimSteerFactor) * Vector3.Dot(val, transform.right);
		if (localSpeed < 0f)
		{
			steering = 0f - steering;
		}
		if (Mode == E_AIMode.START_MODE)
		{
			steering *= RcUtils.LinearInterpolation(StartModeDelay, 0f, 0f, 1f, StartModeTime, clamp: true);
		}
		if (Vehicle.IsBoosting() && m_TargetInfo.m_MaxSpeed == 1f)
		{
			speedCommand = 1f;
			return;
		}
		m_fSlowDown = 0f;
		if (m_fLateralDistToPath * m_TargetInfo.m_Angle < 0f)
		{
			m_fSlowDown = Mathf.Abs(m_fLateralDistToPath) * ai_settings.m_LateralSpeedFactor;
		}
		m_fWantedSpeed = CalcWantedSpeed(ai_settings, ref m_fSlowDown, m_TargetInfo.m_Angle, m_TargetInfo.m_MaxSpeed);
		if (m_fWantedSpeed > m_SpeedLimiter)
		{
			m_fWantedSpeed = m_SpeedLimiter;
		}
		if (localSpeed < m_fWantedSpeed)
		{
			speedCommand = 1f;
		}
		else if (localSpeed > m_fWantedSpeed + 10f)
		{
			speedCommand = -1f;
		}
		else
		{
			speedCommand = (localSpeed - m_fWantedSpeed) * 0.1f;
		}
	}

	public virtual void DebugDrawGizmos()
	{
	}

	public virtual void DebugDraw(AIPathHandler _pathModule)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_0271: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0309: Unknown result type (might be due to invalid IL or missing references)
		//IL_034d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0388: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0401: Unknown result type (might be due to invalid IL or missing references)
		//IL_0442: Unknown result type (might be due to invalid IL or missing references)
		int num = 70;
		int num2 = 15;
		GUI.contentColor = new Color(200f, 200f, 200f);
		GUI.Label(new Rect(300f, (float)num, 200f, 20f), "Mode : " + _mode);
		num += num2;
		GUI.Label(new Rect(300f, (float)num, 500f, 20f), $"AI : {Level.ToString()} ; PATH : {((Object)((RcFastValuePath)CurrentPath).CreationObject).name}");
		num += num2;
		GUI.Label(new Rect(300f, (float)num, 200f, 20f), "Steer : " + $"{_virtualController.GetSteer(),1:F2} \n");
		num += num2;
		GUI.Label(new Rect(300f, (float)num, 200f, 20f), "Acc/Brake : " + $"{_virtualController.GetSpeedBehaviour(),1:F2} \n");
		num += num2;
		GUI.Label(new Rect(300f, (float)num, 200f, 20f), "LateralPos: " + $"{m_fLateralDistToPath + m_CenterToPathDist,1:F2} \n");
		num += num2;
		GUI.Label(new Rect(300f, (float)num, 200f, 20f), "LateralDist: " + $"{m_fLateralDistToPath,1:F2} \n");
		num += num2;
		GUI.Label(new Rect(300f, (float)num, 200f, 20f), "LateralShift: " + $"{LateralShift,1:F2} \n");
		num += num2;
		GUI.Label(new Rect(300f, (float)num, 200f, 20f), "TargetAngle: " + $"{m_TargetInfo.m_Angle,1:F0} \n");
		num += num2;
		GUI.Label(new Rect(300f, (float)num, 200f, 20f), "SlowDown : " + $"{RcUtils.MsToKph(m_fSlowDown),1:F0} \n");
		num += num2;
		GUI.Label(new Rect(300f, (float)num, 200f, 20f), "SpeedLimiter : " + ((m_SpeedLimiter >= 1000f) ? "--" : $"{RcUtils.MsToKph(m_SpeedLimiter),1:F2} \n"));
		num += num2;
		GUI.Label(new Rect(300f, (float)num, 200f, 20f), "WantedSpeed : " + $"{RcUtils.MsToKph(m_fWantedSpeed),1:F2} \n");
		num += num2;
		num += 5;
		if (GUI.Button(new Rect(300f, (float)num, 80f, 20f), "Respawn"))
		{
			Vehicle.Respawn();
		}
		num += num2 + 5;
		RcFastValuePath rcFastValuePath = (RcFastValuePath)CurrentPath;
		int pathIndex = _pathModule.GetPathIndex(rcFastValuePath);
		if (GUI.Button(new Rect(300f, (float)num, 40f, 20f), "Bad"))
		{
			IdealPath = _pathModule.GetPath(E_PathType.BAD, 0);
			PathPosition = PathPosition.UNDEFINED_POSITION;
		}
		if (GUI.Button(new Rect(350f, (float)num, 40f, 20f), "Avg"))
		{
			IdealPath = _pathModule.GetPath(E_PathType.AVERAGE, 0);
			PathPosition = PathPosition.UNDEFINED_POSITION;
		}
		if (GUI.Button(new Rect(400f, (float)num, 50f, 20f), "Good"))
		{
			IdealPath = _pathModule.GetPath(E_PathType.GOOD, 0);
			PathPosition = PathPosition.UNDEFINED_POSITION;
		}
		num += num2 + 5;
		if (GUI.Button(new Rect(300f, (float)num, 40f, 20f), "T-"))
		{
			IdealPath = _pathModule.GetPath(rcFastValuePath.PathType, pathIndex - 1);
			PathPosition = PathPosition.UNDEFINED_POSITION;
		}
		if (GUI.Button(new Rect(350f, (float)num, 40f, 20f), "T+"))
		{
			IdealPath = _pathModule.GetPath(rcFastValuePath.PathType, pathIndex + 1);
			PathPosition = PathPosition.UNDEFINED_POSITION;
		}
		num += num2;
	}

	public RacingAI()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
	}
}
