using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Aube;
using Aube.Relays;
using Photon.Pun;
using UnityEngine;

public class Driver : MonoBehaviour, IGkNetRpc
{
	private class StoredCollision : PoolManager.IObject
	{
		public int DriverId1 { get; set; }

		public int DriverId2 { get; set; }

		public float NetworkTime { get; set; }

		public float FixedTime { get; set; }

		public bool WasDetectedLocally { get; set; }

		public bool HasGottenLocalAndRemoteSync { get; set; }

		public void Reset()
		{
		}

		public override string ToString()
		{
			return string.Format("DriverId2 {0}, DriverId2 {1}, NetworkTime {2}, FixedTime {3}, WasDetectedLocally {4}, HasGottenLocalAndRemoteSync {5}", new object[6] { DriverId1, DriverId2, NetworkTime, FixedTime, WasDetectedLocally, HasGottenLocalAndRemoteSync });
		}
	}

	private class CollisionData : PoolManager.IObject
	{
		public int DriverId1 { get; set; }

		public int DriverId2 { get; set; }

		public Vector3 RelativeVelocity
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

		public Vector3 ContactPoint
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

		public float FixedTime { get; set; }

		public void Reset()
		{
		}

		public override string ToString()
		{
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			return string.Format("Driver1 {0}, Driver2 {1}, RelativeVelocity {2}, ContactPoint {3}, FixedTime {4}", new object[5] { DriverId1, DriverId2, RelativeVelocity, ContactPoint, FixedTime });
		}
	}

	private const float MAX_COLLISIONS_STORAGE_TIME = 0.3f;

	[SerializeField]
	private CollisionAttack m_CollisionAttack;

	[SerializeField]
	private CollisionSameStrength m_CollisionSameStrength;

	[SerializeField]
	private float m_landingCollisionMinStrength = 20f;

	[SerializeField]
	private float m_blinkingInvulnerabilityDuration = 1f;

	private int m_localId = -1;

	private Relay<Driver> m_collisionsBetweenDriversRelay = new Relay<Driver>();

	private VibrationManager m_vibrationManager;

	private string m_pseudo;

	private Color m_pseudoColor;

	private int m_vehicleLayer;

	private int m_wallLayer;

	private int m_wheelLayer;

	private int m_wheelNoCollLayer;

	private int m_vehicleNoCollLayer;

	private bool m_activeControl = true;

	[SerializeField]
	private LayerMask m_roadMask;

	private bool m_invulnerable;

	private Coroutine m_blinkingInvulnerability;

	private static List<StoredCollision> s_storedCollisions = new List<StoredCollision>();

	private Rigidbody m_collider;

	private Nullable m_lastFramePosition;

	private int m_underFloorAcc;

	private RaycastHit m_goingUnderHit;

	private bool m_respawningOver;

	public int Id { get; set; }

	public int LocalHumanId { get; set; }

	public int LocalId
	{
		get
		{
			if (m_localId == -1)
			{
				m_localId = Singleton<GameManager>.Instance.GameMode.GetLocalDriverIndexFromDriverId(Id);
			}
			return m_localId;
		}
	}

	public Kart Kart { get; set; }

	public VibrationManager VibrationManager
	{
		get
		{
			return m_vibrationManager;
		}
		set
		{
			m_vibrationManager = value;
		}
	}

	public MenuHDPlayerRaceHUD Hud { get; set; }

	public bool IsAi { get; set; }

	public bool IsHuman
	{
		get
		{
			return !IsAi;
		}
		set
		{
			IsAi = !value;
		}
	}

	public bool IsLocal { get; set; }

	public bool IsRemote
	{
		get
		{
			return !IsLocal;
		}
		set
		{
			IsLocal = !value;
		}
	}

	public E_AILevel AiLevel { get; set; }

	public bool IsInvulnerable => m_invulnerable;

	public bool IsControlActive => m_activeControl;

	public RcController RcController { get; private set; }

	public void RegisterCollisionsBetweenKarts(Action<Driver> callback, bool register)
	{
		m_collisionsBetweenDriversRelay.RegisterListener(callback, register);
	}

	private void Start()
	{
		m_collider = ((Component)this).GetComponent<Rigidbody>();
	}

	private void FixedUpdate()
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		if (!IsHuman || Singleton<GameManager>.Instance.GameMode.GameState != E_GameState.Race)
		{
			return;
		}
		if (Kart.IsRespawning || !m_lastFramePosition.HasValue)
		{
			m_underFloorAcc = 0;
			m_lastFramePosition = ((Component)this).transform.position;
			m_respawningOver = true;
			return;
		}
		if (m_respawningOver)
		{
			m_lastFramePosition = ((Component)this).transform.position;
			m_respawningOver = false;
		}
		if (Physics.Raycast(new Ray(m_lastFramePosition.Value + Vector3.up * 0.1f, ((Component)this).transform.position - m_lastFramePosition.Value + Vector3.up * 0.1f), ref m_goingUnderHit, Vector3.Distance(((Component)m_collider).transform.position, m_lastFramePosition.Value), (1 << LayerMask.NameToLayer("ColMainTarmac")) | (1 << LayerMask.NameToLayer("ColMainDirt")) | (1 << LayerMask.NameToLayer("ColGrass")) | (1 << LayerMask.NameToLayer("ColMud")) | (1 << LayerMask.NameToLayer("ColDirt")) | (1 << LayerMask.NameToLayer("ColSnow")) | (1 << LayerMask.NameToLayer("ColWood"))))
		{
			if (++m_underFloorAcc > 20)
			{
				((Component)this).transform.position = m_goingUnderHit.point;
				((Component)this).GetComponent<Rigidbody>().velocity = new Vector3(((Component)this).GetComponent<Rigidbody>().velocity.x, 0f, ((Component)this).GetComponent<Rigidbody>().velocity.z);
			}
		}
		else
		{
			if (m_underFloorAcc != 0)
			{
				m_underFloorAcc = 0;
			}
			m_lastFramePosition = ((Component)this).transform.position;
		}
	}

	public void SetControlActive(bool value)
	{
		m_activeControl = value;
		Kart.GetVehiclePhysic().SetControlActive(value);
		Kart.GetBonusMgr().SetBonusUseActive(value);
	}

	public void SetInvulnerabilityActive(bool value)
	{
		EnableCollision(!value);
	}

	public void ActivateBlinkingInvulnerability()
	{
		if (!m_invulnerable)
		{
			SetInvulnerabilityActive(value: true);
		}
		Kart.FxMgr.SetBlinkingFXActive(value: true);
		if (m_blinkingInvulnerability != null)
		{
			((MonoBehaviour)this).StopCoroutine(m_blinkingInvulnerability);
		}
		m_blinkingInvulnerability = ((MonoBehaviour)this).StartCoroutine(BlinkingInvulnerabilityTimer());
	}

	public void StopBlinkingInvulnerability()
	{
		if (m_blinkingInvulnerability != null)
		{
			((MonoBehaviour)this).StopCoroutine(m_blinkingInvulnerability);
			Kart.FxMgr.SetBlinkingFXActive(value: false);
			SetInvulnerabilityActive(value: false);
			m_blinkingInvulnerability = null;
		}
	}

	public static void ClearStoredCollisions()
	{
		foreach (StoredCollision s_storedCollision in s_storedCollisions)
		{
			PoolManager.Release(s_storedCollision);
		}
		s_storedCollisions.Clear();
	}

	public bool OnRpc(byte rpcId, object[] p)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		if (rpcId == GkNetRpc.GetRpcId("RPCCollisionEnter"))
		{
			RPCCollisionEnter((Vector3)p[0], (int)p[1], (int)p[2], (Vector3)p[3], (float)p[4]);
		}
		else if (rpcId == GkNetRpc.GetRpcId("DoDriftLanding"))
		{
			DoDriftLanding((float)p[0], (float)p[1]);
		}
		else if (rpcId == GkNetRpc.GetRpcId("DoDriftStartDescending"))
		{
			DoDriftStartDescending((float)p[0], (float)p[1], (float)p[2]);
		}
		else if (rpcId == GkNetRpc.GetRpcId("DoDriftJump"))
		{
			DoDriftJump();
		}
		else if (rpcId == GkNetRpc.GetRpcId("DoDriftInTheAir"))
		{
			DoDriftInTheAir((float)p[0], (float)p[1]);
		}
		else if (rpcId == GkNetRpc.GetRpcId("StopKartFx"))
		{
			StopKartFx((byte)p[0]);
		}
		else
		{
			if (rpcId != GkNetRpc.GetRpcId("PlayKartFx"))
			{
				return false;
			}
			PlayKartFx((byte)p[0]);
		}
		return true;
	}

	private void Awake()
	{
		m_vehicleLayer = LayerMask.NameToLayer("Vehicle");
		m_vehicleNoCollLayer = LayerMask.NameToLayer("VehicleNoColl");
		m_wheelLayer = LayerMask.NameToLayer("Wheel");
		m_wheelNoCollLayer = LayerMask.NameToLayer("WheelNoColl");
		m_wallLayer = LayerMask.NameToLayer("ColWall");
		RcController = ((Component)this).GetComponent<RcController>();
	}

	private void OnDestroy()
	{
		if (m_blinkingInvulnerability != null)
		{
			((MonoBehaviour)this).StopCoroutine(m_blinkingInvulnerability);
		}
	}

	private void ApplyImpulseToOther(Rigidbody other_body, Vector3 direction)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		other_body.AddForce(direction, (ForceMode)2);
	}

	private void EnableCollision(bool value)
	{
		m_invulnerable = !value;
		if (value)
		{
			((Component)this).gameObject.layer = m_vehicleLayer;
			Kart.GetVehiclePhysic().SetWheelsLayer(m_wheelLayer);
		}
		else
		{
			((Component)this).gameObject.layer = m_vehicleNoCollLayer;
			Kart.GetVehiclePhysic().SetWheelsLayer(m_wheelNoCollLayer);
		}
	}

	private void StopVehicle()
	{
		Kart.GetVehiclePhysic().EnableVelocityDamping(m_CollisionAttack.m_StopForceFactor, m_CollisionAttack.m_StopDuration);
	}

	private bool IsInCollision()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		float num = 2f * Kart.GetVehiclePhysic().radius;
		float num2 = num * num;
		Vector3 position = Kart.GetVehiclePhysic().GetVehicleBodyTransform().position;
		foreach (Driver value in Singleton<GameManager>.Instance.GameMode.Drivers.Values)
		{
			if ((Object)(object)value != (Object)(object)this)
			{
				Vector3 val = value.Kart.GetVehiclePhysic().GetVehicleBodyTransform().position - position;
				if (val.sqrMagnitude <= num2)
				{
					return true;
				}
			}
		}
		return false;
	}

	private float CalcRelativeLateralVelocity(Rigidbody a, Rigidbody b)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		Vector3 val = ((Component)a).transform.position - ((Component)b).transform.position;
		val.Normalize();
		return Vector3.Dot(a.velocity, val) - Vector3.Dot(b.velocity, val);
	}

	private void ApplyCollisionAttack(Driver attacker, Driver victim, Vector3 relativeVelocity, bool victimSpin, bool victimSalto, bool areSameStrength)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0224: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		RcVehiclePhysic vehiclePhysic = attacker.Kart.GetVehiclePhysic();
		Rigidbody vehicleBody = vehiclePhysic.GetVehicleBody();
		RcVehiclePhysic vehiclePhysic2 = victim.Kart.GetVehiclePhysic();
		Rigidbody vehicleBody2 = vehiclePhysic2.GetVehicleBody();
		bool flag = true;
		bool flag2 = true;
		Vector3 val = ((Component)vehicleBody).transform.InverseTransformPoint(((Component)vehicleBody2).transform.position);
		if (!(Mathf.Abs(val.y) < 0.5f))
		{
			return;
		}
		float num = 0f - m_CollisionAttack.m_SpinSpeed;
		float num2 = 0f;
		float num3 = 57.29578f * Mathf.Atan2(val.z, val.x);
		Transform transform = ((Component)vehicleBody).transform;
		Vector3 direction;
		if (num3 > 45f && num3 < 135f)
		{
			float magnitude = relativeVelocity.magnitude;
			if (areSameStrength)
			{
				float num4 = m_CollisionSameStrength.m_ForwardImpulse;
				if (m_CollisionSameStrength.m_ForwardImpulseSpeedFactor > 0f)
				{
					num4 *= m_CollisionSameStrength.m_ForwardImpulseSpeedFactor * magnitude;
				}
				direction = transform.forward * num4;
			}
			else
			{
				float num5 = m_CollisionAttack.m_ForwardImpulse;
				if (m_CollisionAttack.m_ForwardImpulseSpeedFactor > 0f)
				{
					num5 *= m_CollisionAttack.m_ForwardImpulseSpeedFactor * magnitude;
				}
				direction = transform.forward * num5;
			}
			flag2 = false;
		}
		else if (num3 > -45f && num3 < 45f)
		{
			if (areSameStrength)
			{
				num2 = CalcRelativeLateralVelocity(vehicleBody, vehicleBody2);
				if (num2 < 1f)
				{
					return;
				}
			}
			direction = transform.right * m_CollisionAttack.m_LateralImpulse;
		}
		else if (num3 > -135f && num3 < -45f)
		{
			if (areSameStrength)
			{
				return;
			}
			flag = false;
			direction = -transform.forward * m_CollisionAttack.m_ForwardImpulse;
			vehiclePhysic.m_DebugRelSpd = 0f;
		}
		else
		{
			if (areSameStrength)
			{
				num2 = CalcRelativeLateralVelocity(vehicleBody, vehicleBody2);
				if (num2 > -1f)
				{
					return;
				}
			}
			direction = -transform.right * m_CollisionAttack.m_LateralImpulse;
			num = 0f - num;
		}
		if (flag)
		{
			ApplyImpulseToOther(vehicleBody2, direction);
		}
		if (flag2)
		{
			Vector3 velocity = vehicleBody2.velocity;
			float magnitude2 = velocity.magnitude;
			if (magnitude2 <= m_CollisionAttack.m_SlowDown)
			{
				victim.StopVehicle();
			}
			else
			{
				vehicleBody2.velocity = velocity * ((magnitude2 - m_CollisionAttack.m_SlowDown) / magnitude2);
			}
		}
		if (victimSpin)
		{
			if (flag2)
			{
				victim.StopVehicle();
			}
			victim.Kart.GetBonusMgr().GetBonusEffectMgr().ActivateBonusEffect(EBonusEffect.BONUSEFFECT_SPIN);
		}
		if (victimSalto)
		{
			if (flag2)
			{
				victim.StopVehicle();
			}
			victim.Kart.GetBonusMgr().GetBonusEffectMgr().ActivateBonusEffect(EBonusEffect.BONUSEFFECT_SPIN);
		}
		vehiclePhysic.EnableYawDamping(m_CollisionAttack.m_YawDamping, m_CollisionAttack.m_YawDampingDuration);
		vehiclePhysic2.EnableYawDamping(m_CollisionAttack.m_YawDamping, m_CollisionAttack.m_YawDampingDuration);
		vehiclePhysic.m_DebugRelSpd = num2;
	}

	private void OnCollisionEnter(Collision collision)
	{
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)collision.gameObject == (Object)null || !Kart.IsEnabled() || !((Behaviour)this).isActiveAndEnabled)
		{
			return;
		}
		RcKinematicPhysic rcKinematicPhysic = (RcKinematicPhysic)Kart.GetVehiclePhysic();
		int layer = collision.gameObject.layer;
		Driver component = collision.gameObject.GetComponent<Driver>();
		if (IsRemote && ((Object)(object)component == (Object)null || component.IsRemote))
		{
			return;
		}
		if (((1 << layer) & rcKinematicPhysic.DeathMaskValue) != 0)
		{
			rcKinematicPhysic.SetTouchedKillCol(layer, collision.collider);
			return;
		}
		if (LayerMask.op_Implicit(m_roadMask) == (LayerMask.op_Implicit(m_roadMask) | (1 << layer)))
		{
			float y = collision.relativeVelocity.y;
			if (y > m_landingCollisionMinStrength)
			{
				VibrationManager.Play(VibrationManager.Vibration.LANDING);
				Vector3 val = Vector3.zero;
				for (int i = 0; i < collision.contactCount; i++)
				{
					val += collision.contacts[i].point;
				}
				val /= (float)collision.contactCount;
				Kart.FxMgr.PlayKartFxAtPos(eKartFx.Impact, val, sendToOtherClients: true);
				if ((Object)(object)Kart.CameraShaker != (Object)null)
				{
					Kart.CameraShaker.Shake(CameraShaker.SHAKE_TYPE.LANDING, Vector3.up * y);
				}
			}
		}
		if ((layer == m_vehicleLayer || layer == m_wallLayer) && (!((Object)(object)component != (Object)null) || FindStoredNetworkCollision(Id, component.Id, wasDetectedLocally: false) == null))
		{
			CollisionData collisionData = PoolManager.Acquire<CollisionData>();
			ContactPoint contact = collision.GetContact(0);
			collisionData.ContactPoint = contact.point;
			collisionData.DriverId1 = Id;
			collisionData.DriverId2 = (((Object)(object)component != (Object)null) ? component.Id : (-1));
			collisionData.RelativeVelocity = collision.relativeVelocity;
			collisionData.FixedTime = Time.fixedTime;
			if (GkNetMgr.Instance.IsConnected)
			{
				GkNetMgr.Instance.RpcLessImportant((MonoBehaviour)(object)this, "RPCCollisionEnter", (RpcTarget)1, 2, collisionData.ContactPoint, collisionData.DriverId1, collisionData.DriverId2, collisionData.RelativeVelocity, collisionData.FixedTime);
			}
			StoreCollision(collisionData.DriverId1, collisionData.DriverId2, (float)GkNetMgr.Instance.GetNetworkTime(), collisionData.FixedTime, wasDetectedLocally: true);
			ProcessCollision(collisionData);
		}
	}

	[PunRPC]
	private void RPCCollisionEnter(Vector3 point, int driverId1, int driverId2, Vector3 relativeVelocity, float fixedTime)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		if (driverId2 < 0 || FindStoredNetworkCollision(driverId1, driverId2, wasDetectedLocally: true) == null)
		{
			CollisionData collisionData = PoolManager.Acquire<CollisionData>();
			collisionData.ContactPoint = point;
			collisionData.DriverId1 = driverId1;
			collisionData.DriverId2 = driverId2;
			collisionData.RelativeVelocity = relativeVelocity;
			collisionData.FixedTime = fixedTime;
			StoreCollision(collisionData.DriverId1, collisionData.DriverId2, (float)GkNetMgr.Instance.GetNetworkTime(), fixedTime, wasDetectedLocally: false);
			ProcessCollision(collisionData);
		}
	}

	private void ProcessCollision(CollisionData colData)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		RemoveOldStoredCollisions();
		Vector3 relativeVelocity = colData.RelativeVelocity;
		if (relativeVelocity.magnitude > 2f)
		{
			if (FindStoredFixedTimeCollision(colData.DriverId1, colData.DriverId2, colData.FixedTime) == null)
			{
				Kart.FxMgr.PlayKartFxAtPos(eKartFx.Impact, colData.ContactPoint, sendToOtherClients: false);
				Kart.KartSound.PlayCollisionSound(colData.DriverId2 >= 0, sendToOtherClients: false);
			}
			VibrationManager.Play(VibrationManager.Vibration.COLLISION);
			Kart.CameraShaker?.Shake(CameraShaker.SHAKE_TYPE.COLLISION, colData.RelativeVelocity);
		}
		if (colData.DriverId2 >= 0)
		{
			Driver driver = Singleton<GameManager>.Instance.GameMode.Drivers[colData.DriverId2];
			Kart.GetVehiclePhysic().m_AddedMotorTorque = 1E-06f;
			driver.Kart.GetVehiclePhysic().m_AddedMotorTorque = 1E-06f;
			m_collisionsBetweenDriversRelay.Dispatch(driver);
			bool victimSpin = false;
			bool victimSalto = false;
			bool areSameStrength = false;
			if (driver.Kart.HasPerfume())
			{
				if (!Kart.HasPerfume())
				{
					return;
				}
				areSameStrength = true;
			}
			else if (Kart.HasPerfume())
			{
				victimSpin = true;
			}
			else if (driver.Kart.HasAttackBoost())
			{
				if (!Kart.HasAttackBoost())
				{
					return;
				}
				areSameStrength = true;
			}
			else if (Kart.HasAttackBoost())
			{
				victimSpin = true;
			}
			else
			{
				areSameStrength = true;
			}
			ApplyCollisionAttack(this, driver, colData.RelativeVelocity, victimSpin, victimSalto, areSameStrength);
		}
		PoolManager.Release(colData);
	}

	private void OnCollisionStay(Collision collision)
	{
		if (!((Object)(object)collision.gameObject == (Object)null) && Kart.IsEnabled() && ((Behaviour)this).isActiveAndEnabled && !IsRemote)
		{
			RcKinematicPhysic rcKinematicPhysic = (RcKinematicPhysic)Kart.GetVehiclePhysic();
			int layer = collision.gameObject.layer;
			if (((1 << layer) & rcKinematicPhysic.DeathMaskValue) != 0)
			{
				rcKinematicPhysic.SetTouchedKillCol(layer, collision.collider);
			}
			else if (layer == m_vehicleLayer)
			{
				Kart.GetVehiclePhysic().m_AddedMotorTorque = 1E-06f;
				collision.gameObject.GetComponent<Driver>().Kart.GetVehiclePhysic().m_AddedMotorTorque = 1E-06f;
			}
		}
	}

	private void StoreCollision(int driverId1, int driverId2, float networkTime, float fixedTime, bool wasDetectedLocally)
	{
		StoredCollision storedCollision = PoolManager.Acquire<StoredCollision>();
		storedCollision.DriverId1 = driverId1;
		storedCollision.DriverId2 = driverId2;
		storedCollision.NetworkTime = networkTime;
		storedCollision.FixedTime = fixedTime;
		storedCollision.WasDetectedLocally = wasDetectedLocally;
		storedCollision.HasGottenLocalAndRemoteSync = false;
		s_storedCollisions.Add(storedCollision);
	}

	private void RemoveOldStoredCollisions()
	{
		for (int i = 0; i < s_storedCollisions.Count; i++)
		{
			StoredCollision storedCollision = s_storedCollisions[i];
			if ((double)storedCollision.NetworkTime < GkNetMgr.Instance.GetNetworkTime() - 0.30000001192092896)
			{
				s_storedCollisions.RemoveAt(i);
				PoolManager.Release(storedCollision);
				i--;
			}
		}
	}

	private static StoredCollision FindStoredNetworkCollision(int driverId1, int driverId2, bool wasDetectedLocally)
	{
		for (int i = 0; i < s_storedCollisions.Count; i++)
		{
			StoredCollision storedCollision = s_storedCollisions[i];
			if (storedCollision.DriverId1 == driverId1 && storedCollision.DriverId2 == driverId2 && System.Math.Abs((double)storedCollision.NetworkTime - GkNetMgr.Instance.GetNetworkTime()) < 0.30000001192092896 && storedCollision.WasDetectedLocally == wasDetectedLocally && !storedCollision.HasGottenLocalAndRemoteSync)
			{
				storedCollision.HasGottenLocalAndRemoteSync = true;
				return storedCollision;
			}
		}
		return null;
	}

	private static StoredCollision FindStoredFixedTimeCollision(int driverId1, int driverId2, float fixedTime)
	{
		for (int i = 0; i < s_storedCollisions.Count; i++)
		{
			StoredCollision storedCollision = s_storedCollisions[i];
			if (storedCollision.DriverId1 == driverId2 && storedCollision.DriverId2 == driverId1 && storedCollision.FixedTime == fixedTime)
			{
				return storedCollision;
			}
		}
		return null;
	}

	private IEnumerator BlinkingInvulnerabilityTimer()
	{
		float elapsedTime = 0f;
		while (elapsedTime < m_blinkingInvulnerabilityDuration)
		{
			elapsedTime += Time.deltaTime;
			yield return null;
		}
		while (IsInCollision())
		{
			yield return null;
		}
		Kart.FxMgr.SetBlinkingFXActive(value: false);
		SetInvulnerabilityActive(value: false);
		m_blinkingInvulnerability = null;
	}

	[PunRPC]
	private void DoDriftJump()
	{
		Kart.DriftJump();
	}

	[PunRPC]
	private void DoDriftInTheAir(float steering, float driftTriggerThreshold)
	{
		Kart.DriftInTheAir(steering, driftTriggerThreshold);
	}

	[PunRPC]
	private void DoDriftStartDescending(float driftInputHeld, float steering, float driftTriggerThreshold)
	{
		Kart.DriftStartDescending(driftInputHeld, steering, driftTriggerThreshold);
	}

	[PunRPC]
	private void DoDriftLanding(float steering, float driftTriggerThreshold)
	{
		Kart.DriftLanding(steering, driftTriggerThreshold);
	}

	[PunRPC]
	private void PlayKartFx(byte fx)
	{
		Kart.FxMgr.PlayKartFx((eKartFx)fx, sendToOtherClients: false);
	}

	[PunRPC]
	private void StopKartFx(byte fx)
	{
		Kart.FxMgr.StopKartFx((eKartFx)fx, sendToOtherClients: false);
	}
}
