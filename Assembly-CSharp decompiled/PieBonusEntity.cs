using Aube.Relays;
using Photon.Pun;
using UnityEngine;

public class PieBonusEntity : BonusEntity
{
	protected static int s_lastId = 0;

	protected float m_currentSpeed;

	protected Vector3 m_direction = Vector3.zero;

	protected Rigidbody m_rigidBody;

	protected int m_id;

	protected float m_trailTimer;

	protected int m_layerMaskVehicle;

	protected int m_layerMaskBonus;

	protected LayerMask m_layerMaskIgnoreRaycast;

	[SerializeField]
	protected AudioSource m_soundTravel;

	private bool m_isOnGround;

	private float m_timerNoPhysic;

	private float m_timerSecure;

	private Vector3 m_velocity = new Vector3(0f, 0f, 0f);

	[SerializeField]
	private float m_speedForward;

	[SerializeField]
	private float m_speedBackward;

	[SerializeField]
	private Mesh m_state0;

	[SerializeField]
	private Mesh m_state1;

	[SerializeField]
	private Material m_matState0;

	[SerializeField]
	private Material m_matState1;

	[SerializeField]
	private float m_gravityForward;

	[SerializeField]
	private float m_gravityBackward;

	[SerializeField]
	private float m_timeNoPhysic = 0.5f;

	[SerializeField]
	private Animation m_anim;

	[SerializeField]
	private ParticleSystem m_trailParticle;

	[SerializeField]
	private AudioSource m_soundLaunch;

	[SerializeField]
	private LayerMask m_layerStick = LayerMask.op_Implicit(0);

	[SerializeField]
	private MeshFilter m_meshFilter;

	[SerializeField]
	private MeshRenderer m_meshRenderer;

	[SerializeField]
	private Collider m_physicCollider;

	public static Relay<PieBonusEntity> OnLaunchRelay { get; } = new Relay<PieBonusEntity>();

	public static Relay<PieBonusEntity> OnDestroyRelay { get; } = new Relay<PieBonusEntity>();

	public int Id => m_id;

	public bool IsBehind => m_behind;

	public static void ResetLastId()
	{
		s_lastId = 0;
	}

	public Vector2 GetFlatVelocity()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		return new Vector2(m_velocity.x, m_velocity.z);
	}

	public float GetMsSpeed()
	{
		return RcUtils.KphToMs(m_speedForward);
	}

	public override void Launch(int launcherDriverId, bool behind, Vector3 direction, Vector3 deltaPos)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		base.Launch(launcherDriverId, behind, direction, deltaPos);
		InitPie(behind, launcherDriverId, direction, deltaPos);
		IgnoreCollisionsWithLauncher(ignoreCollisions: true);
		OnLaunchRelay.Dispatch(this);
	}

	public virtual bool IsOnGround()
	{
		return m_isOnGround;
	}

	public virtual void StickOnGround(Vector3 normal)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		if (GkNetMgr.Instance.IsConnected)
		{
			GkNetMgr.Instance.Rpc((MonoBehaviour)(object)this, "OnStickOnGround", (RpcTarget)0, normal);
		}
		else
		{
			DoStickOnGround(normal);
		}
	}

	private EBonusEffectDirection CheckImpactDirection(GameObject otherObject)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		Vector3 val = otherObject.transform.InverseTransformPoint(m_transform.position);
		if (val.z > 0f)
		{
			if (val.z > Mathf.Abs(val.x))
			{
				return EBonusEffectDirection.FRONT;
			}
			if (val.x > 0f)
			{
				return EBonusEffectDirection.RIGHT;
			}
			return EBonusEffectDirection.LEFT;
		}
		if (val.z < Mathf.Abs(val.x))
		{
			return EBonusEffectDirection.BACK;
		}
		if (val.x > 0f)
		{
			return EBonusEffectDirection.RIGHT;
		}
		return EBonusEffectDirection.LEFT;
	}

	public void ComputeBaseSpeed()
	{
		float num = RcUtils.KphToMs(m_speedForward);
		m_currentSpeed = num + m_launcher.GetBonusMgr().GetBonusValue(BonusCategory.PIE, EBonusCustomEffect.SPEED) * num / 100f;
	}

	public override bool OnRpc(byte rpcId, object[] p)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		if (rpcId == GkNetRpc.GetRpcId("OnStickOnGround"))
		{
			OnStickOnGround((Vector3)p[0]);
		}
		else
		{
			if (rpcId != GkNetRpc.GetRpcId("RPCActivateBonusEffect"))
			{
				return base.OnRpc(rpcId, p);
			}
			RPCActivateBonusEffect((int)p[0]);
		}
		return true;
	}

	protected override void Awake()
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		base.Awake();
		m_layerMaskVehicle = LayerMask.GetMask(new string[2] { "Vehicle", "VehicleNoColl" });
		m_layerMaskBonus = LayerMask.GetMask(new string[1] { "Bonus" });
		m_layerMaskIgnoreRaycast = LayerMask.op_Implicit(LayerMask.GetMask(new string[1] { "Ignore Raycast" }));
		m_rigidBody = ((Component)this).GetComponent<Rigidbody>();
	}

	protected virtual void FixedUpdate()
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		if (GkNetMgr.Instance.IsGameObjectMine(((Component)this).gameObject))
		{
			if (m_behind)
			{
				m_rigidBody.AddForce(new Vector3(0f, 0f - m_gravityBackward, 0f), (ForceMode)1);
			}
			else if (m_rigidBody.velocity.z != 0f)
			{
				Vector3 velocity = m_velocity;
				velocity.y = m_rigidBody.velocity.y;
				m_rigidBody.velocity = m_currentSpeed * velocity.normalized;
				m_rigidBody.AddForce(new Vector3(0f, 0f - m_gravityForward, 0f), (ForceMode)1);
			}
		}
	}

	protected virtual void Update()
	{
		switch (m_state)
		{
		case BONUS_STATE.BONUS_LAUNCHREQUEST:
			m_state = BONUS_STATE.BONUS_LAUNCHED;
			break;
		case BONUS_STATE.BONUS_LAUNCHED:
			if (m_behind)
			{
				m_state = BONUS_STATE.BONUS_ANIMLAUNCHED;
			}
			break;
		case BONUS_STATE.BONUS_ANIMLAUNCHED:
			if (m_behind && IsOnGround())
			{
				m_state = BONUS_STATE.BONUS_ONGROUND;
			}
			break;
		}
		float deltaTime = Time.deltaTime;
		if (m_timerNoPhysic < m_timeNoPhysic)
		{
			m_timerNoPhysic += deltaTime;
			if (m_timerNoPhysic >= m_timeNoPhysic && (Object)(object)m_launcher != (Object)null)
			{
				IgnoreCollisionsWithLauncher(ignoreCollisions: false);
			}
		}
		if (m_state == BONUS_STATE.BONUS_ANIMLAUNCHED && m_behind)
		{
			m_timerSecure += deltaTime;
			if (m_timerSecure > 5f)
			{
				NetDestroy();
			}
		}
		if (Object.op_Implicit((Object)(object)m_trailParticle) && !m_trailParticle.isPlaying && m_state == BONUS_STATE.BONUS_LAUNCHED && !m_behind)
		{
			m_trailTimer += deltaTime;
			if (m_trailTimer > 0.05f)
			{
				m_trailTimer = 0f;
				m_trailParticle.Clear();
				m_trailParticle.Play();
			}
		}
	}

	protected void OnCollisionStay(Collision collision)
	{
		if (GkNetMgr.Instance.IsGameObjectMine(((Component)this).gameObject) && !m_behind)
		{
			PerformCollision(collision);
		}
	}

	protected virtual void DoStickOnGround(Vector3 normal)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		m_physicCollider.enabled = false;
		m_transform.rotation = Quaternion.identity;
		Vector3 val = m_transform.right;
		Vector3 up = m_transform.up;
		Vector3 val2 = m_transform.forward;
		up = normal;
		val = Vector3.Cross(up, val2);
		val.Normalize();
		val2 = Vector3.Cross(val, up);
		val2.Normalize();
		m_transform.right = val;
		m_transform.up = up;
		m_transform.forward = val2;
		m_meshFilter.mesh = m_state1;
		((Renderer)m_meshRenderer).material = m_matState1;
		m_isOnGround = true;
		m_rigidBody.isKinematic = true;
		PlayImpactParticles(GKResourcesManager.GKResources.PIE_IMPACT, m_transform.position);
	}

	protected virtual void OnCollisionEnter(Collision collision)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		if (GkNetMgr.Instance.IsGameObjectMine(((Component)this).gameObject))
		{
			int num = 1 << collision.gameObject.layer;
			if (!m_behind)
			{
				PerformCollision(collision);
			}
			else if (m_state < BONUS_STATE.BONUS_ONGROUND && (num & LayerMask.op_Implicit(m_layerStick)) != 0)
			{
				StickOnGround(collision.contacts[0].normal);
			}
		}
	}

	protected override void DoDestroy()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		PlayImpactParticles(GKResourcesManager.GKResources.PIE_IMPACT, m_transform.position);
		if (Object.op_Implicit((Object)(object)m_trailParticle))
		{
			m_trailParticle.Stop();
		}
		OnDestroyRelay.Dispatch(this);
		IgnoreCollisionsWithLauncher(ignoreCollisions: false);
		base.DoDestroy();
	}

	[PunRPC]
	protected void RPCActivateBonusEffect(int driverId)
	{
		ActivateBonusEffect(Singleton<GameManager>.Instance.GameMode.GetKart(driverId));
	}

	protected virtual void ActivateBonusEffect(Kart kart)
	{
		if (!m_behind)
		{
			EBonusEffectDirection eBonusEffectDirection = CheckImpactDirection(((Component)kart).gameObject);
			switch (eBonusEffectDirection)
			{
			case EBonusEffectDirection.LEFT:
				kart.GetBonusMgr().GetBonusEffectMgr().ActivateBonusEffect(EBonusEffect.BONUSEFFECT_SPIN);
				break;
			case EBonusEffectDirection.RIGHT:
				kart.GetBonusMgr().GetBonusEffectMgr().ActivateBonusEffect(EBonusEffect.BONUSEFFECT_SPIN);
				break;
			default:
				kart.GetBonusMgr().GetBonusEffectMgr().GetBonusEffect(EBonusEffect.BONUSEFFECT_UPSIDE_DOWN)
					.BonusEffectDirection = eBonusEffectDirection;
				kart.GetBonusMgr().GetBonusEffectMgr().ActivateBonusEffect(EBonusEffect.BONUSEFFECT_UPSIDE_DOWN);
				break;
			}
		}
		else
		{
			kart.GetBonusMgr().GetBonusEffectMgr().ActivateBonusEffect(EBonusEffect.BONUSEFFECT_SPIN);
		}
		if ((Object)(object)kart != (Object)(object)m_launcher)
		{
			m_launcher.KartSound.PlayVoice(KartSound.EVoices.Good);
			m_launcher.Anim.LaunchSuccessAnim(pLaunch: true);
		}
	}

	protected override void OnTriggerEnter(Collider other)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		Kart componentInChildren = ((Component)other).GetComponentInChildren<Kart>();
		if (m_behind && (Object)(object)componentInChildren != (Object)null && componentInChildren.Driver.IsLocal)
		{
			DoOnTriggerEnter(((Component)other).gameObject, ((Component)other).gameObject.layer, ((Component)this).transform.position);
		}
		else
		{
			base.OnTriggerEnter(other);
		}
	}

	protected override void DoOnTriggerEnter(GameObject other, int otherlayer, Vector3 bonusPosition)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		PerformBonusReaction(other, otherlayer, bonusPosition);
	}

	protected virtual void PerformBonusCollision(BonusEntity bonus)
	{
		if ((Object)(object)bonus != (Object)null)
		{
			m_state = BONUS_STATE.BONUS_TRIGGERED;
			bonus.NetDestroy();
			NetDestroy();
		}
		else
		{
			NetDestroy();
		}
	}

	[PunRPC]
	protected void OnStickOnGround(Vector3 normal)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		DoStickOnGround(normal);
	}

	private void InitPie(bool behind, int driverId, Vector3 direction, Vector3 deltaPos)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		m_behind = behind;
		m_isOnGround = false;
		m_meshFilter.mesh = m_state0;
		((Renderer)m_meshRenderer).material = m_matState0;
		m_physicCollider.enabled = true;
		m_timerNoPhysic = 0f;
		m_timerSecure = 0f;
		m_transform.rotation = Quaternion.identity;
		m_rigidBody.isKinematic = !GkNetMgr.Instance.IsGameObjectMine(((Component)this).gameObject);
		m_rigidBody.velocity = Vector3.zero;
		if (m_behind)
		{
			Vector3 position = ((Component)Launcher).transform.position;
			Quaternion rotation = ((Component)Launcher).transform.rotation;
			m_transform.position = position + rotation * new Vector3(0f, 1f, -0.5f);
			float num = RcUtils.KphToMs(m_speedBackward);
			Rigidbody rigidBody = m_rigidBody;
			Vector3 val = -m_launcher.Transform.parent.forward + m_launcher.Transform.parent.up;
			rigidBody.AddForce(val.normalized * num, (ForceMode)2);
		}
		else
		{
			KartCarac componentInChildren = Singleton<GameManager>.Instance.GameMode.GetDriver(driverId).GetComponentInChildren<KartCarac>();
			m_transform.position = componentInChildren.AnchorPieBonus.position + deltaPos;
			ComputeBaseSpeed();
			m_velocity = LaunchHorizontalDirection * m_currentSpeed;
			m_rigidBody.velocity = m_velocity;
		}
		if (Object.op_Implicit((Object)(object)m_soundLaunch) && Object.op_Implicit((Object)(object)m_soundTravel))
		{
			m_soundLaunch.Play();
			if (!behind)
			{
				m_soundTravel.Play();
			}
		}
		if (Object.op_Implicit((Object)(object)m_anim) && !behind)
		{
			m_anim.Play("PieRun");
		}
		else if (Object.op_Implicit((Object)(object)m_anim))
		{
			m_anim.Stop();
		}
		if (Object.op_Implicit((Object)(object)m_trailParticle))
		{
			m_trailParticle.Stop();
			m_trailParticle.Clear();
		}
		m_id = s_lastId++;
	}

	private void IgnoreCollisionsWithLauncher(bool ignoreCollisions)
	{
		Physics.IgnoreCollision(m_collider, ((Component)((Component)m_launcher).transform.parent).GetComponent<Collider>(), ignoreCollisions);
	}

	private void PerformCollision(Collision collision)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)collision.collider != (Object)null && collision.collider.isTrigger)
		{
			return;
		}
		for (int i = 0; i < collision.contacts.Length; i++)
		{
			ContactPoint val = collision.contacts[i];
			if (val.normal.y < 0.5f)
			{
				NetDestroy();
				break;
			}
		}
	}

	private void PerformBonusReaction(GameObject other, int otherlayer, Vector3 bonusPosition)
	{
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		int num = 1 << otherlayer;
		if ((num & m_layerMaskVehicle) != 0)
		{
			if (!((Object)(object)other != (Object)null) || m_state < BONUS_STATE.BONUS_LAUNCHREQUEST)
			{
				return;
			}
			Kart componentInChildren = other.GetComponentInChildren<Kart>();
			if ((Object)(object)componentInChildren != (Object)null)
			{
				m_state = BONUS_STATE.BONUS_TRIGGERED;
				if (!((ParfumeBonusEffect)componentInChildren.GetBonusMgr().GetBonusEffectMgr().GetBonusEffect(EBonusEffect.BONUSEFFECT_ATTRACTED)).Activated && !componentInChildren.Driver.IsInvulnerable)
				{
					if (GkNetMgr.Instance.IsConnected && m_behind && componentInChildren.Driver.IsLocal)
					{
						GkNetMgr.Instance.Rpc((MonoBehaviour)(object)this, "RPCActivateBonusEffect", (RpcTarget)0, componentInChildren.GetVehicleId());
					}
					else
					{
						ActivateBonusEffect(componentInChildren);
					}
				}
			}
			((Component)this).transform.position = bonusPosition;
			NetDestroy(anyClientCanDestroy: true);
		}
		else if ((num & m_layerMaskBonus) != 0 && (Object)(object)other != (Object)null)
		{
			BonusEntity componentInChildren2 = other.GetComponentInChildren<BonusEntity>();
			if (m_state >= BONUS_STATE.BONUS_LAUNCHREQUEST)
			{
				PerformBonusCollision(componentInChildren2);
			}
		}
	}

	public PieBonusEntity()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
	}
}
