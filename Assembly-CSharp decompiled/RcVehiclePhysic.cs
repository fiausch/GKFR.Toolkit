using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public abstract class RcVehiclePhysic : MonoBehaviour
{
	public Difficulty Difficulty;

	public float[] m_MaxMotorTorque = new float[3];

	public Brakes m_Brakes;

	public Steering m_Steering;

	public Chassis m_Chassis;

	public RcSuspensions m_Suspensions;

	public List<RcAxleInfo> m_Axles;

	public List<RcWheel> m_Wheels;

	public RcTiresInfo m_Tires;

	public RcAerialControl m_Aerial;

	public Speeds[] m_Speeds = new Speeds[3];

	public DriftConfig m_Drift;

	public DrivingHelps m_Helps;

	private Vector3 m_LocalVelocity;

	private Vector3 m_LocalAngularVelocity;

	protected float front_wheel_z = 1f;

	protected float back_wheel_z;

	protected float m_fFrontToRearWheel = 1f;

	protected float m_DriftFactorCommand;

	protected float m_DriftFactor;

	protected float m_Beta;

	protected int m_NbWheelsGrounded;

	protected float m_WheelLocalHeight;

	protected StatsModifiers statsModifiers;

	protected float modifiedTorque;

	protected float modifiedSpeed;

	private float m_MotorTorque;

	private float m_SteeringAngle;

	private float m_Brake;

	private float m_HandBrake;

	private bool m_SpeedLimiterEnable;

	private float m_SpeedLimiterMS;

	private float m_PowerLimiterFactor;

	private float m_SurfaceSpeedLimiterMS;

	private float m_SteeringAngleHighSpeedKPHInv;

	private float m_MotorTorqueNorm;

	private float m_BrakeNorm;

	private float m_HandBrakeNorm;

	private float m_SteeringAngleNorm;

	private float m_MotorTorqueBoost = 1f;

	private const int MAX_VEHICLE_COLLISION_LISTENER = 8;

	protected RcVehicle m_pVehicle;

	protected Rigidbody m_pVehicleRigidBody;

	protected int m_iGroundSurface;

	protected Vector3 m_fGroundNormal = Vector3.up;

	protected int m_iNbWheels;

	protected float m_OONbWheels;

	protected float m_fWVelocity;

	protected bool m_bTouchedDeath;

	protected RcCollisionListener[] m_pCollisionListeners = new RcCollisionListener[8];

	protected float m_fDeathDelay = 1.5f;

	private bool m_bEnabled;

	private bool m_disableControl;

	public float m_VelocityDamping;

	private float m_VelocityDampingTimer;

	public float m_YawDamping = 0.1f;

	private float m_YawDampingTimer;

	public Vector3 BoxColliderSize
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

	public float ModifiedSpeed => modifiedSpeed;

	public float m_AddedMotorTorque { get; set; }

	public bool IsSpeedLimitedBySurface { get; set; }

	public float m_DebugRelSpd { get; set; }

	public float radius { get; set; }

	public float FDeathDelay => m_fDeathDelay;

	public bool BTouchedDeath => m_bTouchedDeath;

	public void SetControlActive(bool value)
	{
		m_disableControl = !value;
	}

	public bool IsControlDisabled()
	{
		return m_disableControl;
	}

	public void EnableYawDamping(float damping, float duration)
	{
		m_YawDamping = damping;
		m_YawDampingTimer = duration;
	}

	public void EnableVelocityDamping(float damping, float duration)
	{
		m_VelocityDamping = damping;
		m_VelocityDampingTimer = duration;
	}

	public bool IsDampingVelocity()
	{
		return m_VelocityDampingTimer > 0f;
	}

	public bool IsGrounded()
	{
		return m_NbWheelsGrounded > 0;
	}

	public bool IsFlying()
	{
		return m_NbWheelsGrounded == 0;
	}

	public bool IsAllWheelsGrounded()
	{
		return m_NbWheelsGrounded == m_iNbWheels;
	}

	public bool IsDrifting()
	{
		return m_DriftFactor != 0f;
	}

	public void SetWheel(int index, RcWheel wheel)
	{
		m_Wheels[index] = wheel;
	}

	public RcWheel GetWheel(int index)
	{
		return m_Wheels[index];
	}

	public WheelCollider GetWheelCollider(int index)
	{
		return m_Wheels[index].Collider;
	}

	public Vector3 GetLocalVelocity()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return m_LocalVelocity;
	}

	public float GetLocalSpeed()
	{
		return m_LocalVelocity.z;
	}

	public float GetLocalSpeedKPH()
	{
		return RcUtils.MsToKph(m_LocalVelocity.z);
	}

	public float GetWheelsRPM()
	{
		float num = 0f;
		foreach (RcWheel wheel in m_Wheels)
		{
			num += wheel.GetRpm();
		}
		return num * m_OONbWheels;
	}

	public void SetWheelsLayer(int layer)
	{
		foreach (RcWheel wheel in m_Wheels)
		{
			wheel.SetWheelsLayer(layer);
		}
	}

	public void SetWheelsIgnoreCollider(Collider collider, bool ignore)
	{
		foreach (RcWheel wheel in m_Wheels)
		{
			Physics.IgnoreCollision((Collider)(object)wheel.Collider, collider, ignore);
		}
	}

	public float GetWheelSpeedMS()
	{
		if (m_Wheels != null)
		{
			float num = 0f;
			foreach (RcWheel wheel in m_Wheels)
			{
				num += wheel.GetLinearVelocity();
			}
			return num * m_OONbWheels;
		}
		return 0f;
	}

	public void SetWheelSpeedMS(float speed_ms)
	{
		foreach (RcWheel wheel in m_Wheels)
		{
			wheel.SetLinearVelocity(speed_ms);
		}
	}

	public void SetSpeedLimiter(float speed_ms)
	{
		m_SpeedLimiterMS = speed_ms;
	}

	public void EnableSpeedLimiter(bool value)
	{
		m_SpeedLimiterEnable = value;
	}

	public void SetPowerLimiterFactor(float factor)
	{
		m_PowerLimiterFactor = 1f - factor;
	}

	public void SetSurfaceSpeedLimiter(float speed_ms)
	{
		m_SurfaceSpeedLimiterMS = speed_ms;
	}

	public void ImpulseWheelAndBody(Vector3 force)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		float num = (m_WheelLocalHeight - m_Suspensions.m_RestCompression) * m_Suspensions.m_CompressionJumpFactor;
		num = Mathf.Clamp(num, 0f, 1f);
		Vector3 val = (1f + num) * force;
		m_pVehicleRigidBody.AddRelativeForce(val, (ForceMode)1);
	}

	public Vector3 GetPosition()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		return ((Component)m_pVehicleRigidBody).transform.position;
	}

	public void SetPosition(Vector3 pos)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		((Component)m_pVehicleRigidBody).transform.position = pos;
	}

	public Quaternion GetRotation()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		return ((Component)m_pVehicleRigidBody).transform.rotation;
	}

	public void SetRotation(Quaternion q)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		((Component)m_pVehicleRigidBody).transform.rotation = q;
	}

	public void ResetTouchedDeath()
	{
		m_bTouchedDeath = false;
	}

	public void Enable(bool val)
	{
		m_bEnabled = val;
	}

	public bool IsEnabled()
	{
		return m_bEnabled;
	}

	public float CalcWheelSlip(RcWheel wheel)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		float num = wheel.GetRpm() * wheel.GetRadius() * ((float)Math.PI / 30f);
		Vector3 relativePointVelocity = m_pVehicleRigidBody.GetRelativePointVelocity(wheel.GetLocalPos());
		float z = ((Component)m_pVehicleRigidBody).transform.InverseTransformVector(relativePointVelocity).z;
		float num2 = 0f;
		if (num >= 0f)
		{
			return (num - z) / Mathf.Max(0.001f, Mathf.Max(num, z));
		}
		return (num - z) / Mathf.Min(-0.001f, Mathf.Min(num, z));
	}

	public int GetNbWheels()
	{
		return m_iNbWheels;
	}

	private void SetCenterOfMass()
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		Vector3 centerOfMass = default;
		centerOfMass.x = 0f;
		centerOfMass.y = m_Chassis.m_COG_Height;
		centerOfMass.z = back_wheel_z + m_Chassis.m_COG_FrontRear_Perc * (front_wheel_z - back_wheel_z) / 100f;
		m_pVehicleRigidBody.centerOfMass = centerOfMass;
	}

	public void SetInertiaTensor()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		Vector3 inertiaTensor = m_Chassis.m_InertiaTensor;
		float num = Math.Abs(m_DriftFactor);
		inertiaTensor.y = Mathf.Lerp(m_Chassis.m_InertiaTensor.y, m_Drift.m_YawInertia, num);
		m_pVehicleRigidBody.inertiaTensor = inertiaTensor * m_pVehicleRigidBody.mass;
	}

	public void SetTireParams()
	{
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		foreach (RcWheel wheel in m_Wheels)
		{
			WheelCollider collider = wheel.Collider;
			if (wheel.IsInFront())
			{
				WheelFrictionCurve val = collider.forwardFriction;
				val.asymptoteSlip = m_Tires.frontTiresForward.asymptoteSlip;
				val.asymptoteValue = m_Tires.frontTiresForward.asymptoteValue;
				val.extremumSlip = m_Tires.frontTiresForward.extremumSlip;
				val.extremumValue = m_Tires.frontTiresForward.extremumValue;
				val.stiffness = m_Tires.frontTiresForward.stiffness;
				collider.forwardFriction = val;
				val = collider.sidewaysFriction;
				val.asymptoteSlip = m_Tires.frontTiresSideways.asymptoteSlip;
				val.asymptoteValue = m_Tires.frontTiresSideways.asymptoteValue;
				val.extremumSlip = m_Tires.frontTiresSideways.extremumSlip;
				val.extremumValue = m_Tires.frontTiresSideways.extremumValue;
				val.stiffness = m_Tires.frontTiresSideways.stiffness;
				collider.sidewaysFriction = val;
			}
			else
			{
				WheelFrictionCurve val2 = collider.forwardFriction;
				val2.asymptoteSlip = m_Tires.backTiresForward.asymptoteSlip;
				val2.asymptoteValue = m_Tires.backTiresForward.asymptoteValue;
				val2.extremumSlip = m_Tires.backTiresForward.extremumSlip;
				val2.extremumValue = m_Tires.backTiresForward.extremumValue;
				val2.stiffness = m_Tires.backTiresForward.stiffness;
				collider.forwardFriction = val2;
				val2 = collider.sidewaysFriction;
				val2.asymptoteSlip = m_Tires.backTiresSideways.asymptoteSlip;
				val2.asymptoteValue = m_Tires.backTiresSideways.asymptoteValue;
				val2.extremumSlip = m_Tires.backTiresSideways.extremumSlip;
				val2.extremumValue = m_Tires.backTiresSideways.extremumValue;
				val2.stiffness = m_Tires.backTiresSideways.stiffness;
				collider.sidewaysFriction = val2;
			}
		}
	}

	public void SetDriftFactor(float factor)
	{
		m_DriftFactorCommand = factor;
		if (m_Chassis.m_ForceDriftMode)
		{
			m_DriftFactorCommand = 1f;
		}
	}

	public void UpdateDriftFactor()
	{
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		m_DriftFactor = m_DriftFactorCommand;
		float num = Math.Abs(m_DriftFactor);
		float num2 = 1f / (1f + num * m_Drift.m_DriftToTireStiffness);
		if (m_Wheels == null)
		{
			return;
		}
		foreach (RcWheel wheel in m_Wheels)
		{
			WheelCollider collider = wheel.Collider;
			if (wheel.IsInFront())
			{
				WheelFrictionCurve sidewaysFriction = collider.sidewaysFriction;
				sidewaysFriction.stiffness = m_Tires.frontTiresSideways.stiffness * num2;
				collider.sidewaysFriction = sidewaysFriction;
			}
			else
			{
				WheelFrictionCurve sidewaysFriction2 = collider.sidewaysFriction;
				sidewaysFriction2.stiffness = m_Tires.backTiresSideways.stiffness * num2;
				collider.sidewaysFriction = sidewaysFriction2;
			}
		}
	}

	public float GetDriftFactor()
	{
		return m_DriftFactor;
	}

	private void SetSuspensionsParams()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		foreach (RcWheel wheel in m_Wheels)
		{
			WheelCollider collider = wheel.Collider;
			JointSpring suspensionSpring = collider.suspensionSpring;
			float num = m_Chassis.m_COG_FrontRear_Perc * 0.01f;
			if (((Component)collider).transform.localPosition.z < 0f)
			{
				num = 1f - num;
			}
			suspensionSpring.spring = m_pVehicleRigidBody.mass * num * m_Suspensions.m_Springs;
			suspensionSpring.damper = m_pVehicleRigidBody.mass * num * m_Suspensions.m_Dampers;
			collider.suspensionSpring = suspensionSpring;
			float num2 = m_pVehicleRigidBody.centerOfMass.y - ((Component)collider).transform.localPosition.y + collider.radius;
			collider.forceAppPointDistance = num2 + m_Suspensions.m_ForceShift;
			collider.suspensionDistance = m_Suspensions.m_MaxDist;
		}
	}

	public void InitRefs()
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		m_pVehicleRigidBody = ((Component)((Component)this).transform.parent).GetComponentInChildren<Rigidbody>();
		m_pVehicle = ((Component)((Component)this).transform.parent).GetComponentInChildren<RcVehicle>();
		BoxCollider componentInChildren = ((Component)((Component)this).transform.parent).GetComponentInChildren<BoxCollider>();
		if ((Object)(object)componentInChildren != (Object)null)
		{
			BoxColliderSize = componentInChildren.size;
			return;
		}
		float num = 1f;
		SphereCollider componentInChildren2 = ((Component)((Component)this).transform.parent).GetComponentInChildren<SphereCollider>();
		if ((Object)(object)componentInChildren2 != (Object)null)
		{
			num = componentInChildren2.radius * 2f;
		}
		BoxColliderSize = new Vector3(num, num, num);
	}

	public float CalcABSFactor(RcWheel wheel)
	{
		float num = CalcWheelSlip(wheel);
		float num2 = 1f;
		if (num <= m_Helps.m_ABSSlipThreshold && GetLocalSpeedKPH() <= m_Helps.m_ABSSpeedThresholdKPH)
		{
			num2 = 1f + num * m_Helps.m_ABSFactor;
			if (num2 < 0f)
			{
				num2 = 0f;
			}
		}
		return num2;
	}

	public void UpdateAxle(RcAxleInfo axle)
	{
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		RcWheel leftWheel = axle.GetLeftWheel();
		WheelCollider collider = leftWheel.Collider;
		RcWheel rightWheel = axle.GetRightWheel();
		WheelCollider collider2 = rightWheel.Collider;
		if (axle.m_HasSteering)
		{
			collider.steerAngle = m_SteeringAngle;
			collider2.steerAngle = m_SteeringAngle;
		}
		float num = 0f;
		float num2 = 0f;
		if (axle.m_HasMotor)
		{
			num = m_MotorTorque;
			num2 = m_MotorTorque;
		}
		collider.motorTorque = num + m_AddedMotorTorque;
		collider2.motorTorque = num2 + m_AddedMotorTorque;
		float num3 = 0f;
		if (axle.m_HasHandBrake)
		{
			axle.GetLeftWheel().HandBrake = m_HandBrake;
			axle.GetRightWheel().HandBrake = m_HandBrake;
			num3 = m_HandBrake;
		}
		float brake = m_Brake;
		brake = ((!leftWheel.IsInFront()) ? (brake * ((100f - m_Brakes.m_FrontRearRepart) * 0.01f)) : (brake * (m_Brakes.m_FrontRearRepart * 0.01f)));
		if (collider.isGrounded)
		{
			collider.brakeTorque = CalcABSFactor(leftWheel) * brake + num3;
		}
		else
		{
			collider.brakeTorque = 0f;
		}
		if (collider2.isGrounded)
		{
			collider2.brakeTorque = CalcABSFactor(rightWheel) * brake + num3;
		}
		else
		{
			collider2.brakeTorque = 0f;
		}
		leftWheel.UpdateWorldPose();
		rightWheel.UpdateWorldPose();
		axle.WorldPosition = (rightWheel.WorldPosition + leftWheel.WorldPosition) * 0.5f;
		if (axle.antiRollBar > 0f)
		{
			Vector3 val = rightWheel.WorldPosition - leftWheel.WorldPosition;
			float num4 = Vector3.Dot(((Component)this).transform.up, val);
			m_pVehicleRigidBody.AddRelativeTorque(0f, 0f, num4 * axle.antiRollBar);
		}
	}

	public virtual void Init()
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		statsModifiers = ((Component)this).GetComponent<StatsModifiers>();
		InitNetworkPhysics();
		m_pVehicleRigidBody.useGravity = true;
		radius = 0.7f;
		BoxCollider componentInChildren = ((Component)((Component)this).transform.parent).GetComponentInChildren<BoxCollider>();
		if ((Object)(object)componentInChildren != (Object)null)
		{
			Vector3 size = componentInChildren.size;
			radius = size.magnitude * 0.5f;
		}
		front_wheel_z = 1f;
		back_wheel_z = 0f;
		m_iNbWheels = 0;
		foreach (RcWheel wheel in m_Wheels)
		{
			if (wheel.IsInFront())
			{
				if (m_Axles.Count > 0)
				{
					if (wheel.IsOnLeft())
					{
						m_Axles[0].SetLeftWheel(wheel);
					}
					else
					{
						m_Axles[0].SetRightWheel(wheel);
					}
				}
				front_wheel_z = wheel.GetLocalPos().z;
			}
			else
			{
				if (m_Axles.Count > 1)
				{
					if (wheel.IsOnLeft())
					{
						m_Axles[1].SetLeftWheel(wheel);
					}
					else
					{
						m_Axles[1].SetRightWheel(wheel);
					}
				}
				back_wheel_z = wheel.GetLocalPos().z;
			}
			m_iNbWheels++;
		}
		m_fFrontToRearWheel = front_wheel_z - back_wheel_z;
		m_OONbWheels = 1f / (float)Math.Max(1, m_iNbWheels);
		SetCenterOfMass();
		SetInertiaTensor();
		SetSuspensionsParams();
		SetTireParams();
		m_Steering.SetAngleHighSpeedKPHInv(1f / m_Steering.m_AngleHighSpeedKPH);
	}

	public void InitNetworkPhysics()
	{
		if (statsModifiers.Driver.IsRemote)
		{
			if (GamePreferences.NetKinematicRemoteVehicles.Value)
			{
				m_pVehicleRigidBody.isKinematic = true;
				m_pVehicleRigidBody.constraints = (RigidbodyConstraints)0;
			}
			else
			{
				m_pVehicleRigidBody.isKinematic = false;
				m_pVehicleRigidBody.constraints = (RigidbodyConstraints)126;
			}
		}
		else
		{
			m_pVehicleRigidBody.isKinematic = false;
			m_pVehicleRigidBody.constraints = (RigidbodyConstraints)0;
		}
	}

	public virtual void Stop()
	{
		for (int i = 0; i < 8; i++)
		{
			m_pCollisionListeners[i] = null;
		}
	}

	public void SetPowerBoost(float boost)
	{
		m_MotorTorqueBoost = boost;
	}

	public bool IsBoosting()
	{
		return m_MotorTorqueBoost > 1f;
	}

	public void SetMotorTorque(float torque)
	{
		m_MotorTorqueNorm = torque;
	}

	public void SetBrake(float brake)
	{
		m_BrakeNorm = brake;
	}

	public void SetHandBrake(float hand_brake)
	{
		m_HandBrakeNorm = hand_brake;
	}

	public void SetSteeringAngle(float angle)
	{
		m_SteeringAngleNorm = angle;
	}

	public float GetSteeringAngle()
	{
		return m_SteeringAngleNorm;
	}

	public float GetSteeringAngleRad()
	{
		return m_SteeringAngle;
	}

	private float CalcConstrainedSteering(float constrain)
	{
		float steeringAngleNorm = m_SteeringAngleNorm;
		if (steeringAngleNorm < 0f)
		{
			return Mathf.Lerp(-1f, constrain, 1f + steeringAngleNorm);
		}
		return Mathf.Lerp(constrain, 1f, steeringAngleNorm);
	}

	public float CalcPhysicalSteeringAngle()
	{
		if (IsFlying())
		{
			return 0f;
		}
		if (m_DriftFactor > 0.95f)
		{
			return (0f - m_Steering.ModifiedMaxDriftAngle) * CalcConstrainedSteering(0f - m_Drift.m_ConstrainOffset);
		}
		if (m_DriftFactor < -0.95f)
		{
			return (0f - m_Steering.ModifiedMaxDriftAngle) * CalcConstrainedSteering(m_Drift.m_ConstrainOffset);
		}
		float num = Mathf.Clamp(GetLocalSpeedKPH() * m_Steering.GetAngleHighSpeedKPHInv(), 0f, 1f);
		return (0f - Mathf.Lerp(m_Steering.ModifiedMaxAngleLowSpeed, m_Steering.ModifiedMaxAngleHighSpeed, num)) * m_SteeringAngleNorm;
	}

	private void UpdateAerialControl()
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		if (!IsGrounded())
		{
			float num = m_Aerial.CalcSpeedFactor(m_LocalVelocity.z * m_LocalVelocity.z);
			float num2 = Mathf.Clamp(m_Beta * (4f / (float)Math.PI), -1f, 1f);
			Vector3 val = -m_LocalAngularVelocity * m_Aerial.m_RotDamping;
			val.x += ((Component)this).transform.forward.y * m_Aerial.m_RotSpring;
			float num3 = m_MotorTorqueNorm - m_BrakeNorm;
			val.x += num3 * m_Aerial.m_RollCmdGain;
			val.y -= m_SteeringAngleNorm * m_Aerial.m_YawCmdGain;
			val.y += num2 * m_Aerial.m_YawStabGain;
			val.z += (0f - ((Component)this).transform.right.y) * m_Aerial.m_RotSpring;
			val.z += m_SteeringAngleNorm * m_Aerial.m_RollCmdGain;
			Vector3 right = ((Component)this).transform.right;
			right.y = 0f;
			Vector3 val2 = -right * m_SteeringAngleNorm * m_Aerial.ModifiedLateralCmdGain;
			val2.y += num3 * m_Aerial.m_VerticalCmdGain;
			Vector3 velocity = m_pVehicleRigidBody.velocity;
			velocity.y = 0f;
			m_pVehicleRigidBody.AddForce(val2 * num - m_BrakeNorm * m_Aerial.m_BrakeCmdGain * velocity, (ForceMode)5);
			m_pVehicleRigidBody.AddRelativeTorque(val * num);
		}
	}

	private void UpdateChassis()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		Vector3 val = Vector3.zero;
		Vector3 val2 = Vector3.zero;
		Vector3 up = ((Component)m_pVehicleRigidBody).transform.up;
		foreach (RcAxleInfo axle in m_Axles)
		{
			UpdateAxle(axle);
			if (axle.IsInFront())
			{
				val = axle.WorldPosition;
			}
			else
			{
				val2 = axle.WorldPosition;
			}
		}
		m_AddedMotorTorque = 0f;
		if (m_Suspensions.m_AntiPitchBar > 0f)
		{
			Vector3 val3 = val - val2;
			float num = Vector3.Dot(up, val3);
			m_pVehicleRigidBody.AddRelativeTorque((0f - num) * m_Suspensions.m_AntiPitchBar, 0f, 0f);
		}
		Vector3 val4 = (val + val2) * 0.5f;
		m_WheelLocalHeight = ((Component)m_pVehicleRigidBody).transform.InverseTransformPoint(val4).y;
	}

	private void UpdateDriftConstrain()
	{
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		if (!IsGrounded() || !IsAllWheelsGrounded() || m_DriftFactor == 0f || m_Drift.m_ConstrainGain == 0f)
		{
			return;
		}
		float num = m_Drift.m_ConstrainMinAngleDeg * ((float)Math.PI / 180f);
		float num2 = 0f;
		float num3 = 0f;
		if (m_DriftFactor > 0.9f)
		{
			num2 = m_Beta + num;
			if (num2 < 0f)
			{
				num2 = 0f;
			}
			if (m_LocalAngularVelocity.y < 0f)
			{
				num3 = m_LocalAngularVelocity.y;
			}
		}
		else if (m_DriftFactor < -0.9f)
		{
			num2 = m_Beta - num;
			if (num2 > 0f)
			{
				num2 = 0f;
			}
			if (m_LocalAngularVelocity.y > 0f)
			{
				num3 = m_LocalAngularVelocity.y;
			}
		}
		if (num2 != 0f)
		{
			Vector3 val = (num2 * m_Drift.m_ConstrainGain - num3 * m_Drift.m_ConstrainDamping) * ((Component)m_pVehicleRigidBody).transform.up;
			m_pVehicleRigidBody.AddRelativeTorque(val);
		}
	}

	public virtual void FixedUpdate()
	{
		//IL_027e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0283: Unknown result type (might be due to invalid IL or missing references)
		//IL_0288: Unknown result type (might be due to invalid IL or missing references)
		//IL_029f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		//IL_021b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		//IL_024d: Unknown result type (might be due to invalid IL or missing references)
		//IL_024f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Unknown result type (might be due to invalid IL or missing references)
		//IL_0256: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02eb: Unknown result type (might be due to invalid IL or missing references)
		if (!IsEnabled() || m_pVehicle.IsLocked())
		{
			if (!m_pVehicleRigidBody.IsSleeping())
			{
				m_pVehicleRigidBody.Sleep();
			}
			m_pVehicleRigidBody.constraints = (RigidbodyConstraints)126;
			{
				foreach (RcWheel wheel in m_Wheels)
				{
					Rigidbody attachedRigidbody = ((Collider)wheel.Collider).attachedRigidbody;
					if (!attachedRigidbody.IsSleeping())
					{
						attachedRigidbody.Sleep();
					}
					attachedRigidbody.constraints = (RigidbodyConstraints)126;
				}
				return;
			}
		}
		if (m_pVehicleRigidBody.IsSleeping())
		{
			m_pVehicleRigidBody.WakeUp();
		}
		m_pVehicleRigidBody.constraints = (RigidbodyConstraints)0;
		foreach (RcWheel wheel2 in m_Wheels)
		{
			Rigidbody attachedRigidbody2 = ((Collider)wheel2.Collider).attachedRigidbody;
			if (attachedRigidbody2.IsSleeping())
			{
				attachedRigidbody2.WakeUp();
			}
			attachedRigidbody2.constraints = (RigidbodyConstraints)0;
		}
		if (GamePreferences.PhysicsDebug.Value)
		{
			SetCenterOfMass();
			SetTireParams();
			SetSuspensionsParams();
			Transform transform = ((Component)m_pVehicleRigidBody).transform;
			Vector3 position = transform.position;
			Vector3 val = transform.TransformPoint(m_pVehicleRigidBody.centerOfMass);
			Vector3 val2 = transform.TransformDirection(Vector3.left);
			Vector3 val3 = transform.TransformDirection(Vector3.forward);
			Vector3 val4 = transform.TransformDirection(Vector3.up);
			Debug.DrawLine(position - val2 * 0.1f, position + val2 * 0.1f, Color.red, Time.deltaTime, false);
			Debug.DrawLine(position - val3 * 0.1f, position + val3 * 0.1f, Color.red, Time.deltaTime, false);
			Debug.DrawLine(position - val4 * 0.1f, position + val4 * 0.1f, Color.red, Time.deltaTime, false);
			Debug.DrawLine(val, val + val2, Color.red, Time.deltaTime, false);
			Debug.DrawLine(val, val + val3, Color.green, Time.deltaTime, false);
			Debug.DrawLine(val, val + val4, Color.blue, Time.deltaTime, false);
		}
		SetInertiaTensor();
		m_LocalVelocity = ((Component)m_pVehicleRigidBody).transform.InverseTransformDirection(m_pVehicleRigidBody.velocity);
		m_LocalAngularVelocity = ((Component)m_pVehicleRigidBody).transform.InverseTransformDirection(m_pVehicleRigidBody.angularVelocity);
		if (m_VelocityDampingTimer > 0f)
		{
			float num = Mathf.Min(m_VelocityDampingTimer, 1f);
			m_pVehicleRigidBody.AddRelativeForce(-m_LocalVelocity * m_VelocityDamping * num);
			m_VelocityDampingTimer -= Time.fixedDeltaTime;
		}
		if (m_YawDampingTimer > 0f)
		{
			float num2 = Mathf.Min(m_YawDampingTimer, 1f);
			m_pVehicleRigidBody.AddRelativeTorque(0f, (0f - m_LocalAngularVelocity.y) * Mathf.Lerp(0f, m_YawDamping, num2), 0f);
			m_YawDampingTimer -= Time.fixedDeltaTime;
		}
		if (m_disableControl)
		{
			m_MotorTorqueBoost = 0f;
			m_SteeringAngleNorm = 0f;
			m_MotorTorqueNorm = 0f;
			m_BrakeNorm = 0f;
			m_HandBrakeNorm = 0f;
		}
		float num3 = m_SpeedLimiterMS;
		if (num3 > m_SurfaceSpeedLimiterMS)
		{
			num3 = m_SurfaceSpeedLimiterMS;
		}
		if (m_SpeedLimiterEnable && IsGrounded() && GetLocalSpeed() > 0f && GetLocalSpeed() > num3)
		{
			m_MotorTorqueNorm = 0f;
			m_BrakeNorm += GetLocalSpeed() - num3;
			if (m_BrakeNorm > 1f)
			{
				m_BrakeNorm = 1f;
			}
		}
		float num4 = Mathf.Clamp(GetLocalSpeedKPH() / m_Brakes.m_BrakeHighSpeedKPH, 0f, 1f);
		float num5 = m_Brakes.m_ReverseBrakeTorque;
		if (num4 > 0f)
		{
			num5 = Mathf.Lerp(m_Brakes.m_LowSpeedBrakeTorque, m_Brakes.m_HighSpeedBrakeTorque, num4);
		}
		m_Brake = num5 * m_BrakeNorm;
		m_HandBrake = num5 * m_HandBrakeNorm;
		m_SteeringAngle = CalcPhysicalSteeringAngle();
		m_Beta = Mathf.Atan2(m_LocalVelocity.x, m_LocalVelocity.z);
		float num6 = 0f;
		if (m_DriftFactor != 0f)
		{
			num6 = Mathf.Abs(m_Drift.m_BoostFactor * m_DriftFactor * m_Beta);
		}
		if (IsBoosting() && m_BrakeNorm <= 0.01f)
		{
			m_MotorTorqueNorm = 1f;
		}
		m_MotorTorque = modifiedTorque * (m_MotorTorqueBoost + num6) * m_MotorTorqueNorm * m_PowerLimiterFactor;
		if (m_LocalVelocity.z < 0f)
		{
			float num7 = RcUtils.KphToMs(m_Speeds[(int)Difficulty].m_MaxReverseSpeedKPH - 5f);
			if (m_LocalVelocity.z < 0f - num7 && m_MotorTorque < 0f)
			{
				float num8 = (num7 - m_LocalVelocity.z) * modifiedTorque * 0.25f;
				m_MotorTorque += num8;
				if (m_MotorTorque > 0f)
				{
					m_MotorTorque = 0f;
				}
			}
		}
		else if (!IsBoosting())
		{
			float num9 = RcUtils.KphToMs(modifiedSpeed - 5f) * (1f - m_pVehicle.GetHandicap());
			if (m_LocalVelocity.z > num9 && m_MotorTorque > 0f)
			{
				float num8 = (m_LocalVelocity.z - num9) * modifiedTorque * 0.25f;
				m_MotorTorque -= num8;
				if (m_MotorTorque < 0f)
				{
					m_MotorTorque = 0f;
				}
			}
		}
		UpdateDriftFactor();
		UpdateDriftConstrain();
		UpdateChassis();
		UpdateAerialControl();
	}

	public virtual void Update()
	{
		m_fWVelocity = m_pVehicle.GetLocalSpeed() * (1f - m_pVehicle.GetHandicap());
	}

	public void AddCollisionListener(RcCollisionListener _Listener)
	{
		for (int i = 0; i < 8; i++)
		{
			if (m_pCollisionListeners[i] == null)
			{
				m_pCollisionListeners[i] = _Listener;
				break;
			}
		}
	}

	public void RemoveCollisionListener(RcCollisionListener _Listener)
	{
		for (int i = 0; i < 8; i++)
		{
			if (m_pCollisionListeners[i] == _Listener)
			{
				m_pCollisionListeners[i] = null;
				break;
			}
		}
	}

	public virtual void FireOnCollision(CollisionData collisionInfos)
	{
		for (int i = 0; i < 8; i++)
		{
			if (m_pCollisionListeners[i] != null)
			{
				m_pCollisionListeners[i].OnCollision(collisionInfos);
			}
		}
	}

	public virtual float GetDriftRatio()
	{
		return 0f;
	}

	public bool HasVehicleBody()
	{
		return (Object)(object)m_pVehicleRigidBody != (Object)null;
	}

	public Rigidbody GetVehicleBody()
	{
		return m_pVehicleRigidBody;
	}

	public Transform GetVehicleBodyTransform()
	{
		if ((Object)(object)m_pVehicleRigidBody != (Object)null)
		{
			return ((Component)m_pVehicleRigidBody).transform;
		}
		return ((Component)this).transform;
	}

	private GameObject GetVehicleNode()
	{
		return ((Component)this).gameObject;
	}

	public RcVehicle GetVehicle()
	{
		return m_pVehicle;
	}

	public int GetGroundSurface()
	{
		return m_iGroundSurface;
	}

	public abstract Vector3 GetLinearVelocity();

	public abstract Vector3 ForecastPosition(float dtSec);

	public abstract void SetGripFactor(float _factor);

	public abstract float GetGripFactor();

	public abstract float GetWheelSpeed();

	public float GetFrontToRearWheelLength()
	{
		return m_fFrontToRearWheel;
	}

	public void Teleport(Vector3 vTeleportPos, Quaternion qTeleportOrientation)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		Teleport(vTeleportPos, qTeleportOrientation, Vector3.zero);
	}

	public void Teleport(Vector3 vTeleportPos, Quaternion qTeleportOrientation, Vector3 linearVelocity)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		Teleport(vTeleportPos, qTeleportOrientation, linearVelocity, Vector3.zero);
	}

	public abstract void Teleport(Vector3 vTeleportPos, Quaternion qTeleportOrientation, Vector3 linearVelocity, Vector3 angularVelocity);

	public abstract void NetMove(Vector3 vTeleportPos, Quaternion qTeleportOrientation, Vector3 linearVelocity, Vector3 angularVelocity);

	public abstract void Reset();

	public abstract Vector3 GetAngularVelocity();

	public abstract void SetLinearVelocity(Vector3 velocity);

	public abstract void SetAngularVelocity(Vector3 velocity);

	protected RcVehiclePhysic()
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
	}
}
