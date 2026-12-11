using System;
using System.Collections.Generic;
using UnityEngine;

public class RcKinematicPhysic : RcVehiclePhysic
{
	[Serializable]
	public class SurfaceResponse
	{
		public LayerMask layers;

		public float maxSpeedKph;

		public bool kills;

		public float deathDelay;
	}

	public float m_fJumpImpulse = 100f;

	[SerializeField]
	private float m_springTrapImpulse = 20f;

	[SerializeField]
	private Vector3 m_springTrapimpulseVec = new Vector3(0f, 15f, 1.3f);

	[SerializeField]
	private float m_springImpulse = 20f;

	public ForceMode m_ForceMode;

	protected Vector3 m_vImpulse = Vector3.zero;

	protected LayerMask m_DeathMask;

	public Transform m_pVehicleMesh;

	public Transform m_pBodyMesh;

	public List<SurfaceResponse> m_vSurfaceResponses = new List<SurfaceResponse>();

	public int DeathMaskValue => m_DeathMask.value;

	public float SpringTrapImpulse => m_springTrapImpulse;

	public Vector3 SpringTrapImpulseVec
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return m_springTrapimpulseVec;
		}
	}

	public float SpringImpulse => m_springImpulse;

	public void Awake()
	{
		InitRefs();
		foreach (SurfaceResponse vSurfaceResponse in m_vSurfaceResponses)
		{
			if (vSurfaceResponse.kills)
			{
				ref LayerMask deathMask = ref m_DeathMask;
				deathMask.value |= vSurfaceResponse.layers.value;
			}
		}
	}

	public bool IsLocked()
	{
		if ((Object)(object)m_pVehicle != (Object)null)
		{
			return m_pVehicle.IsLocked();
		}
		return false;
	}

	public void SwitchToInertiaMode(float duration, Vector3 impulse, float jumpImpulse, bool allowAirControl, bool cumulative)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		if (!cumulative)
		{
			m_vImpulse = impulse;
		}
		else
		{
			m_vImpulse += impulse;
		}
		ImpulseWheelAndBody(impulse * jumpImpulse);
	}

	public void SwitchToInertiaMode(float duration, Vector3 impulse, bool allowAirControl, bool cumulative, Vector3 CustomDamping)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		SwitchToInertiaMode(duration, impulse, m_fJumpImpulse, allowAirControl, cumulative);
	}

	public override Vector3 GetLinearVelocity()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return m_pVehicleRigidBody.velocity;
	}

	public override Vector3 ForecastPosition(float dtSec)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		return GetPosition() + dtSec * GetLinearVelocity();
	}

	public override void SetGripFactor(float _factor)
	{
	}

	public override float GetGripFactor()
	{
		return 1f;
	}

	public override float GetWheelSpeed()
	{
		return m_fWVelocity;
	}

	public override void Teleport(Vector3 vTeleportPos, Quaternion qTeleportOrientation, Vector3 linearVelocity, Vector3 angularVelocity)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		SetPosition(vTeleportPos);
		SetOrientation(qTeleportOrientation);
		Reset();
		m_pVehicleRigidBody.velocity = linearVelocity;
		m_pVehicleRigidBody.angularVelocity = angularVelocity;
		for (int i = 0; i < m_iNbWheels; i++)
		{
			GetWheel(i).Reset();
		}
		UpdateWheelGroundState();
	}

	public override void NetMove(Vector3 vTeleportPos, Quaternion qTeleportOrientation, Vector3 linearVelocity, Vector3 angularVelocity)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		if (vTeleportPos != GetPosition())
		{
			SetPosition(vTeleportPos);
		}
		SetOrientation(qTeleportOrientation);
	}

	public override void Reset()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		m_iGroundSurface = 0;
		m_fGroundNormal = Vector3.up;
		m_vImpulse = Vector3.zero;
		for (int i = 0; i < m_iNbWheels; i++)
		{
			GetWheel(i).Reset();
		}
		if ((Object)(object)m_pVehicleRigidBody != (Object)null)
		{
			m_pVehicleRigidBody.angularVelocity = Vector3.zero;
			m_pVehicleRigidBody.velocity = Vector3.zero;
		}
	}

	public override void Update()
	{
		base.Update();
	}

	public void RepositionWheel(RcWheel wheel)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		Vector3 val = ((Component)m_pVehicleRigidBody).transform.InverseTransformPoint(wheel.WorldPosition);
		wheel.Mesh.position = ((Component)m_pBodyMesh).transform.TransformPoint(val);
		Quaternion val2 = Quaternion.Inverse(((Component)m_pVehicleRigidBody).transform.rotation) * wheel.WorldRotation;
		wheel.Mesh.rotation = ((Component)m_pBodyMesh).transform.rotation * val2;
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		if (!IsEnabled())
		{
			return;
		}
		UpdateWheelGroundState();
		if (IsLocked())
		{
			return;
		}
		foreach (RcWheel wheel in m_Wheels)
		{
			RepositionWheel(wheel);
		}
	}

	protected void UpdateWheelGroundState()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		m_NbWheelsGrounded = 0;
		m_iGroundSurface = 0;
		m_fGroundNormal = Vector3.zero;
		WheelHit val = default;
		for (int i = 0; i < m_iNbWheels; i++)
		{
			RcWheel wheel = GetWheel(i);
			WheelCollider collider = wheel.Collider;
			if (!((Object)(object)collider != (Object)null))
			{
				continue;
			}
			if (collider.isGrounded)
			{
				m_NbWheelsGrounded++;
				collider.GetGroundHit(ref val);
				int layer = ((Component)val.collider).gameObject.layer;
				if (((1 << layer) & m_DeathMask.value) != 0)
				{
					SetTouchedKillCol(layer, val.collider);
				}
				if (layer > m_iGroundSurface)
				{
					m_iGroundSurface = layer;
				}
				wheel.GroundSurface = layer;
				wheel.GroundNormal = val.normal;
				m_fGroundNormal += val.normal;
			}
			else
			{
				wheel.GroundSurface = 0;
			}
		}
		float num = 1000f;
		if (IsGrounded())
		{
			foreach (SurfaceResponse vSurfaceResponse in m_vSurfaceResponses)
			{
				if (((1 << m_iGroundSurface) & vSurfaceResponse.layers.value) != 0)
				{
					num = Mathf.Min(num, vSurfaceResponse.maxSpeedKph);
				}
			}
		}
		SetSurfaceSpeedLimiter(RcUtils.KphToMs(num));
		IsSpeedLimitedBySurface = num < 300f;
		if (IsGrounded())
		{
			m_fGroundNormal.Normalize();
		}
		else
		{
			m_fGroundNormal = Vector3.up;
		}
	}

	protected void SetOrientation(Quaternion newOrientation)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		SetRotation(newOrientation);
	}

	public void SetTouchedKillCol(int layer, Collider killCollider)
	{
		if (m_bTouchedDeath || !((Object)(object)m_pVehicle.ColliderToIgnore == (Object)null))
		{
			return;
		}
		m_bTouchedDeath = true;
		m_pVehicle.ColliderToIgnore = killCollider;
		m_pVehicle.IgnoreCollision(ignore: true);
		m_pVehicle.SetVelocity();
		foreach (SurfaceResponse vSurfaceResponse in m_vSurfaceResponses)
		{
			if ((vSurfaceResponse.layers.value & (1 << layer)) != 0)
			{
				m_fDeathDelay = vSurfaceResponse.deathDelay;
				break;
			}
		}
	}

	public override float GetDriftRatio()
	{
		return 0.5f * Mathf.Abs(m_pVehicle.GetArcadeDriftFactor());
	}

	public override Vector3 GetAngularVelocity()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return m_pVehicleRigidBody.angularVelocity;
	}

	public override void SetLinearVelocity(Vector3 velocity)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		m_pVehicleRigidBody.velocity = velocity;
	}

	public override void SetAngularVelocity(Vector3 velocity)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		m_pVehicleRigidBody.angularVelocity = velocity;
	}

	public RcKinematicPhysic()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
	}
}
