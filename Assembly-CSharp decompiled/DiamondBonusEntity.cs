using System;
using Photon.Pun;
using UnityEngine;

public class DiamondBonusEntity : BonusEntity
{
	public enum E_STATE
	{
		NONE,
		LAUNCH,
		ATTACHED,
		IDLE,
		EXPLODE,
		END
	}

	private Vector3 m_initialSpeed = Vector3.zero;

	private float m_initialTime;

	private float m_currentAngle;

	private Vector3 m_currentDir;

	private float m_currentSpeedFactor;

	private float m_timerNoCollision;

	private Kart m_kart;

	private E_STATE m_diamondState;

	private int m_kartJumpNumber;

	private int m_jumpCounter;

	private float m_maxLifeTimer = 5f;

	private float m_lifeTimeTimer;

	private float m_maxLifeTimeOnGround;

	private float m_maxLifeTimeAttached;

	private Rigidbody m_rigidBody;

	private Collider m_explosionCollider;

	private Animation m_explosionAnimation;

	private bool m_victorySound;

	private float m_colliderDiameter;

	private float m_lifeTimerExplosion;

	private float m_lifeTimerBackDiamond;

	private bool m_ignoreCollision;

	[SerializeField]
	private float m_angularVelocity = 2f;

	[SerializeField]
	private float m_angle = 15f;

	[SerializeField]
	private float m_range = 30f;

	[SerializeField]
	private float m_projectileSpeedFactor = 4f;

	[SerializeField]
	private float m_minDistance = 0.3f;

	[SerializeField]
	private float m_timerNoCollisionMax = 1f;

	[SerializeField]
	private float m_maxLifeTimeBackDiamond = 5f;

	[SerializeField]
	private LayerMask m_layerVehicle = LayerMask.op_Implicit(0);

	[SerializeField]
	private LayerMask m_layerRoad = LayerMask.op_Implicit(0);

	[SerializeField]
	private LayerMask m_layerBonus = LayerMask.op_Implicit(0);

	[SerializeField]
	private LayerMask m_layerWall = LayerMask.op_Implicit(0);

	[SerializeField]
	private int m_jumpNumber = 4;

	[SerializeField]
	private float m_maxLifeTimeBeforeExplodeOnKart = 5f;

	[SerializeField]
	private float m_coefSlowdownOnKart = 1.3f;

	[SerializeField]
	private float m_coefSlowdown = 1.3f;

	[SerializeField]
	private ParticleSystem m_particleIdleEffect;

	[SerializeField]
	private GameObject m_explosionAnimationGO;

	[SerializeField]
	private AudioSource m_soundLaunch;

	[SerializeField]
	private AudioSource m_soundExplode;

	[SerializeField]
	private AudioSource m_soundGlued;

	[SerializeField]
	private AudioSource m_soundUnglued;

	[SerializeField]
	private AudioSource m_soundLand;

	[SerializeField]
	private AudioSource m_soundCountdown;

	public float MinDistance => m_minDistance;

	public float LifeTime => m_lifeTimerBackDiamond;

	public override void Launch(int launcherDriverId, bool behind, Vector3 direction, Vector3 deltaPos)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Unknown result type (might be due to invalid IL or missing references)
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		//IL_022d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_024c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0266: Unknown result type (might be due to invalid IL or missing references)
		//IL_0270: Unknown result type (might be due to invalid IL or missing references)
		//IL_027b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0282: Unknown result type (might be due to invalid IL or missing references)
		//IL_0292: Unknown result type (might be due to invalid IL or missing references)
		base.Launch(launcherDriverId, behind, direction, deltaPos);
		if (GkNetMgr.Instance.IsConnected)
		{
			GkNetMgr.Instance.EnablePositionSynchro((MonoBehaviour)(object)this, enable: true);
			GkNetMgr.Instance.RegisterRoomPlayersListener(OnNetworkPlayersChange, register: true);
		}
		m_rigidBody.isKinematic = true;
		m_behind = behind;
		m_lifeTimeTimer = 0f;
		m_lifeTimerBackDiamond = 0f;
		m_lifeTimerExplosion = 0f;
		if (!m_particleIdleEffect.isPlaying)
		{
			m_particleIdleEffect.Play();
		}
		m_transform.position = Launcher.Transform.position + Launcher.Transform.up * 0.2f + deltaPos + new Vector3(0f, 0.54f, 0f);
		m_collider.enabled = true;
		m_explosionCollider.enabled = false;
		SetIgnoreCollision(ignore: true);
		m_timerNoCollision = 0f;
		m_jumpCounter = 0;
		m_currentDir = Vector3.zero;
		m_currentSpeedFactor = m_projectileSpeedFactor;
		m_diamondState = E_STATE.LAUNCH;
		m_maxLifeTimeOnGround = m_maxLifeTimeBackDiamond;
		m_maxLifeTimeAttached = m_maxLifeTimeBeforeExplodeOnKart;
		float num = m_launcher.GetBonusMgr().GetBonusValue(BonusCategory.DIAMOND, EBonusCustomEffect.DURATION) / 100f;
		if (num < 0f)
		{
			m_maxLifeTimeOnGround = m_maxLifeTimeBackDiamond * (1f + num);
			m_maxLifeTimeAttached = m_maxLifeTimeBeforeExplodeOnKart * (1f + num);
		}
		if (m_behind)
		{
			Vector3 dir = -LaunchHorizontalDirection + ((Component)Launcher).transform.up;
			CalculateInitialSpeed(dir, 7.5f, 0.08f);
			Animator component = ((Component)m_particleIdleEffect).gameObject.GetComponent<Animator>();
			component.speed = component.GetCurrentAnimatorClipInfo(0)[0].clip.length / m_maxLifeTimeOnGround;
			component.Play("FX_A_KlopmanCharg_00", -1, 0f);
		}
		else
		{
			Vector3 dir2 = LaunchHorizontalDirection + ((Component)Launcher).transform.up;
			CalculateInitialSpeed(dir2, m_angle, m_range);
		}
		Vector3 val = new Vector3(((Component)Launcher).transform.forward.x, 0f, ((Component)Launcher).transform.forward.z);
		m_rigidBody.angularVelocity = val * m_angularVelocity;
		m_rigidBody.velocity = Vector3.zero;
		if (Object.op_Implicit((Object)(object)m_soundLaunch) && Object.op_Implicit((Object)(object)m_soundCountdown))
		{
			m_soundLaunch.Play();
			m_soundCountdown.Stop();
			m_soundCountdown.Play();
		}
		m_victorySound = false;
	}

	public void CalculateInitialSpeed(Vector3 dir, float angle, float range)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		m_currentAngle = angle;
		m_initialTime = Time.time;
		dir.Normalize();
		float num = (0f - range) * Physics.gravity.y;
		float num2 = Mathf.Abs(2f * Mathf.Cos(angle * ((float)Math.PI / 180f)) * Mathf.Sin(angle * ((float)Math.PI / 180f)));
		m_initialSpeed = Mathf.Sqrt(num / num2) * dir;
	}

	public void FixedUpdate()
	{
		if (m_diamondState == E_STATE.LAUNCH && GkNetMgr.Instance.IsGameObjectMine(((Component)this).gameObject))
		{
			float fixedDeltaTime = Time.fixedDeltaTime;
			if (m_behind)
			{
				PerformLaunch(5f, fixedDeltaTime);
			}
			else
			{
				PerformLaunch(m_currentSpeedFactor, fixedDeltaTime);
			}
		}
	}

	public void AttachToTarget(Kart kart)
	{
		if (GkNetMgr.Instance.IsConnected)
		{
			GkNetMgr.Instance.Rpc((MonoBehaviour)(object)this, "DoAttachToTarget", (RpcTarget)0, kart.DriverId);
		}
		else
		{
			DoAttachToTarget(kart.DriverId);
		}
	}

	[PunRPC]
	public void DoAttachToTarget(int driverId)
	{
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		if (!((Object)(object)m_kart != (Object)null) || m_kart.Driver.Id != driverId)
		{
			if (GkNetMgr.Instance.IsConnected)
			{
				GkNetMgr.Instance.EnablePositionSynchro((MonoBehaviour)(object)this, enable: false);
				GkNetMgr.Instance.TransferOwnership(((Component)this).gameObject, driverId);
			}
			m_rigidBody.isKinematic = true;
			if ((Object)(object)m_kart != (Object)null)
			{
				SetIgnoreCollision(ignore: true);
				m_timerNoCollision = 0f;
				m_kart.HasDiamondAttached = false;
				UnregisterEvents();
			}
			m_kart = Singleton<GameManager>.Instance.GameMode.GetKart(driverId);
			m_kart.KartSound.PlayVoice(KartSound.EVoices.Bad);
			m_kart.HasDiamondAttached = true;
			RegisterEvents();
			m_lifeTimerExplosion = 0f;
			m_diamondState = E_STATE.ATTACHED;
			m_collider.enabled = false;
			if (Object.op_Implicit((Object)(object)m_soundGlued))
			{
				m_soundGlued.Play();
			}
			m_soundCountdown.Stop();
			m_soundCountdown.Play();
			KartCarac componentInChildren = ((Component)m_kart.Driver).GetComponentInChildren<KartCarac>();
			if ((Object)(object)componentInChildren != (Object)null)
			{
				Transform anchorDiamondBonus = componentInChildren.AnchorDiamondBonus;
				((Component)this).transform.SetParent(anchorDiamondBonus);
				((Component)this).transform.localPosition = Vector3.zero;
				m_kartJumpNumber = m_jumpNumber;
				((Component)this).transform.rotation = Quaternion.identity;
				m_jumpCounter = 0;
			}
			if (!m_particleIdleEffect.isPlaying)
			{
				m_particleIdleEffect.Play();
			}
			float num = m_kart.GetBonusMgr().GetBonusValue(BonusCategory.DIAMOND, EBonusCustomEffect.DURATION) / 100f;
			if (num > 0f)
			{
				m_maxLifeTimeAttached += m_maxLifeTimeBeforeExplodeOnKart * num;
			}
			Animator component = ((Component)m_particleIdleEffect).gameObject.GetComponent<Animator>();
			component.speed = component.GetCurrentAnimatorClipInfo(0)[0].clip.length / m_maxLifeTimeAttached;
			component.Play("FX_A_KlopmanCharg_00", -1, 0f);
		}
	}

	[PunRPC]
	public void DropDiamondBehind()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		UnregisterEvents();
		m_kart.HasDiamondAttached = false;
		((Component)this).transform.Rotate(new Vector3(-354f, 0f, 0f));
		if ((Object)(object)((Component)this).transform.parent != (Object)null)
		{
			((Component)this).transform.parent = null;
		}
		Launch(m_kart.DriverId, behind: true, Vector3.zero, Vector3.zero);
		if (Object.op_Implicit((Object)(object)m_soundUnglued))
		{
			m_soundUnglued.Play();
		}
		m_kart = null;
	}

	private void LoseDiamond()
	{
		if ((Object)(object)m_kart != (Object)null)
		{
			if (GkNetMgr.Instance.IsDisconnected)
			{
				DropDiamondBehind();
			}
			else if (GkNetMgr.Instance.IsGameObjectMine(((Component)this).gameObject))
			{
				GkNetMgr.Instance.Rpc((MonoBehaviour)(object)this, "DropDiamondBehind", (RpcTarget)0);
			}
		}
	}

	private void NetExplode(bool slowDownKart)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		if (GkNetMgr.Instance.IsDisconnected)
		{
			Explode(slowDownKart);
		}
		else if (GkNetMgr.Instance.IsGameObjectMine(((Component)this).gameObject))
		{
			GkNetMgr.Instance.Rpc((MonoBehaviour)(object)this, "RpcExplode", (RpcTarget)0, slowDownKart, ((Component)this).transform.position);
		}
	}

	[PunRPC]
	private void RpcExplode(bool slowDownKart, Vector3 position)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		((Component)this).transform.position = position;
		Explode(slowDownKart);
	}

	private void Explode(bool slowDownKart)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		if (slowDownKart)
		{
			ImpulseAndSlowDownKart(m_kart, m_coefSlowdownOnKart);
		}
		if (m_diamondState == E_STATE.EXPLODE)
		{
			return;
		}
		PlayImpactParticles(GKResourcesManager.GKResources.DIAMOND_EXPLOSION, ((Component)this).transform.position);
		m_collider.enabled = false;
		m_explosionCollider.enabled = true;
		m_explosionAnimation.Play();
		m_diamondState = E_STATE.EXPLODE;
		if ((Object)(object)m_kart != (Object)null)
		{
			if (!m_kart.GetBonusMgr().GetBonusEffectMgr().GetBonusEffect(EBonusEffect.BONUSEFFECT_UPSIDE_DOWN)
				.Activated)
			{
				m_kart.GetBonusMgr().GetBonusEffectMgr().GetBonusEffect(EBonusEffect.BONUSEFFECT_UPSIDE_DOWN)
					.BonusEffectDirection = EBonusEffectDirection.BACK;
				m_kart.GetBonusMgr().GetBonusEffectMgr().ActivateBonusEffect(EBonusEffect.BONUSEFFECT_UPSIDE_DOWN);
				PlayVictorySound(m_kart);
			}
			m_kart.HasDiamondAttached = false;
			UnregisterEvents();
			m_kart = null;
		}
		if (Object.op_Implicit((Object)(object)m_soundExplode) && Object.op_Implicit((Object)(object)m_soundCountdown))
		{
			m_soundExplode.Play();
			m_soundCountdown.Stop();
		}
	}

	public void PlayVictorySound(Kart pKart)
	{
		if ((Object)(object)pKart != (Object)(object)m_launcher && !m_victorySound)
		{
			m_victorySound = true;
			m_launcher.KartSound.PlayVoice(KartSound.EVoices.Good);
			m_launcher.Anim.LaunchSuccessAnim(pLaunch: true);
		}
	}

	private void DetachFromTarget()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)((Component)this).transform.parent != (Object)null)
		{
			((Component)this).transform.parent = null;
		}
		((Component)this).transform.localPosition = Vector3.zero;
	}

	public void CollideRoad(Vector3 hit)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		if (GkNetMgr.Instance.IsConnected)
		{
			GkNetMgr.Instance.Rpc((MonoBehaviour)(object)this, "DoCollideRoad", (RpcTarget)0, hit);
		}
		else
		{
			DoCollideRoad(hit);
		}
	}

	[PunRPC]
	public void DoCollideRoad(Vector3 hit)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		m_diamondState = E_STATE.IDLE;
		m_timerNoCollision = 0f;
		m_rigidBody.angularVelocity = Vector3.zero;
		((Component)this).transform.position = new Vector3(hit.x, hit.y + 0.5f, hit.z);
		if (Object.op_Implicit((Object)(object)m_soundLand))
		{
			m_soundLand.Play();
		}
	}

	public override bool OnRpc(byte rpcId, object[] p)
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		if (rpcId == GkNetRpc.GetRpcId("DoSetIgnoreCollision"))
		{
			DoSetIgnoreCollision((bool)p[0]);
		}
		else if (rpcId == GkNetRpc.GetRpcId("DoAttachToTarget"))
		{
			DoAttachToTarget((int)p[0]);
		}
		else if (rpcId == GkNetRpc.GetRpcId("DropDiamondBehind"))
		{
			DropDiamondBehind();
		}
		else if (rpcId == GkNetRpc.GetRpcId("RpcExplode"))
		{
			RpcExplode((bool)p[0], (Vector3)p[1]);
		}
		else
		{
			if (rpcId != GkNetRpc.GetRpcId("DoCollideRoad"))
			{
				return base.OnRpc(rpcId, p);
			}
			DoCollideRoad((Vector3)p[0]);
		}
		return true;
	}

	protected override void Awake()
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		base.Awake();
		m_rigidBody = ((Component)this).GetComponent<Rigidbody>();
		m_explosionCollider = m_explosionAnimationGO.GetComponent<Collider>();
		m_explosionAnimation = m_explosionAnimationGO.GetComponent<Animation>();
		m_colliderDiameter = ((SphereCollider)((Component)this).GetComponent<Collider>()).radius * 2f;
	}

	protected void Update()
	{
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		float deltaTime = Time.deltaTime;
		if (m_diamondState == E_STATE.EXPLODE && !m_explosionAnimation.isPlaying)
		{
			m_explosionCollider.enabled = false;
			m_diamondState = E_STATE.END;
		}
		else if (m_diamondState == E_STATE.END)
		{
			DetachFromTarget();
			NetDestroy();
		}
		else if (m_diamondState == E_STATE.IDLE)
		{
			UpdateTimerNoCollision();
			m_lifeTimerBackDiamond += deltaTime;
			if (m_lifeTimerBackDiamond > m_maxLifeTimeOnGround && !m_explosionAnimation.isPlaying)
			{
				NetExplode(slowDownKart: false);
			}
		}
		if (m_diamondState != E_STATE.EXPLODE && m_diamondState != E_STATE.END && !m_behind)
		{
			m_lifeTimeTimer += deltaTime;
			if (m_lifeTimeTimer > m_maxLifeTimer && !m_explosionAnimation.isPlaying)
			{
				NetExplode(slowDownKart: false);
			}
		}
		if (m_diamondState == E_STATE.ATTACHED)
		{
			UpdateTimerNoCollision();
			m_lifeTimerExplosion += deltaTime;
			((Component)this).transform.Rotate(Vector3.up * Time.deltaTime * 90f);
			if (m_lifeTimerExplosion > m_maxLifeTimeAttached && !m_explosionAnimation.isPlaying)
			{
				NetExplode(slowDownKart: true);
			}
		}
		if ((Object)(object)m_kart != (Object)null && m_jumpCounter >= m_kartJumpNumber)
		{
			LoseDiamond();
		}
	}

	protected override void DoDestroy()
	{
		GkNetMgr.Instance.RegisterRoomPlayersListener(OnNetworkPlayersChange, register: false);
		base.DoDestroy();
	}

	private void OnNetworkPlayersChange(int driverId, bool entered)
	{
		if (!entered && driverId == GkNetMgr.Instance.GetOwnerDriverId(((Component)this).gameObject))
		{
			GkNetMgr.Instance.TransferOwnership(((Component)this).gameObject, GkNetMgr.Instance.MasterClientRoomId);
			m_ignoreCollision = false;
		}
	}

	private void UpdateTimerNoCollision()
	{
		if (GkNetMgr.Instance.IsGameObjectMine(((Component)this).gameObject) && m_timerNoCollision < m_timerNoCollisionMax)
		{
			m_timerNoCollision += Time.deltaTime;
			if (m_timerNoCollision > m_timerNoCollisionMax)
			{
				SetIgnoreCollision(ignore: false);
			}
		}
	}

	private void SetIgnoreCollision(bool ignore)
	{
		if (GkNetMgr.Instance.IsDisconnected)
		{
			DoSetIgnoreCollision(ignore);
		}
		else if (GkNetMgr.Instance.IsGameObjectMine(((Component)this).gameObject))
		{
			GkNetMgr.Instance.Rpc((MonoBehaviour)(object)this, "DoSetIgnoreCollision", (RpcTarget)0, ignore);
		}
	}

	[PunRPC]
	private void DoSetIgnoreCollision(bool ignore)
	{
		m_ignoreCollision = ignore;
	}

	private void ImpulseAndSlowDownKart(Kart kart, float coefSlowDown)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		RcKinematicPhysic rcKinematicPhysic = (RcKinematicPhysic)kart.GetVehiclePhysic();
		Vector3 impulse = new Vector3(0f, 0f, (0f - rcKinematicPhysic.GetLocalVelocity().z) * coefSlowDown);
		rcKinematicPhysic.SwitchToInertiaMode(1f, impulse, rcKinematicPhysic.m_fJumpImpulse, allowAirControl: false, cumulative: false);
	}

	protected override void OnTriggerEnter(Collider other)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		if (((Component)this).gameObject.activeSelf)
		{
			Kart componentInChildren = ((Component)other).gameObject.GetComponentInChildren<Kart>();
			if (Object.op_Implicit((Object)(object)componentInChildren) && componentInChildren.Driver.IsLocal && m_behind && m_diamondState == E_STATE.IDLE)
			{
				DoOnTriggerEnter(((Component)other).gameObject, ((Component)other).gameObject.layer, ((Component)this).transform.position);
			}
			else
			{
				base.OnTriggerEnter(other);
			}
		}
	}

	protected override void DoOnTriggerEnter(GameObject other, int otherLayer, Vector3 bonusPosition)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		int num = 1 << otherLayer;
		if ((Object)(object)other != (Object)null && (num & LayerMask.op_Implicit(m_layerBonus)) != 0)
		{
			BonusEntity componentInChildren = other.GetComponentInChildren<BonusEntity>();
			if (componentInChildren is DiamondBonusEntity && m_diamondState != E_STATE.END)
			{
				((DiamondBonusEntity)componentInChildren).Explode(slowDownKart: false);
				Explode(slowDownKart: false);
			}
			else if ((Object)(object)componentInChildren != (Object)null)
			{
				componentInChildren.NetDestroy();
			}
		}
		if (m_diamondState != E_STATE.EXPLODE && m_diamondState != E_STATE.END)
		{
			if ((num & LayerMask.op_Implicit(m_layerVehicle)) != 0 && !m_ignoreCollision)
			{
				CheckAttachToTarget(other.GetComponentInChildren<Kart>());
			}
			else
			{
				if (m_diamondState == E_STATE.IDLE || m_diamondState == E_STATE.ATTACHED)
				{
					return;
				}
				if ((num & LayerMask.op_Implicit(m_layerWall)) != 0)
				{
					((Component)this).transform.position = bonusPosition;
					Explode(slowDownKart: false);
				}
				else if ((num & LayerMask.op_Implicit(m_layerRoad)) != 0)
				{
					RaycastHit val = default;
					if (!m_behind)
					{
						((Component)this).transform.position = bonusPosition;
						Explode(slowDownKart: false);
					}
					else if (GkNetMgr.Instance.IsGameObjectMine(((Component)this).gameObject) && Physics.Raycast(new Ray(((Component)this).transform.position, Vector3.down), ref val, 5f, LayerMask.op_Implicit(m_layerRoad)))
					{
						CollideRoad(val.point);
					}
				}
			}
		}
		else if (m_diamondState == E_STATE.EXPLODE && m_explosionAnimation.isPlaying && (num & LayerMask.op_Implicit(m_layerVehicle)) != 0)
		{
			Kart componentInChildren2 = other.GetComponentInChildren<Kart>();
			if (Object.op_Implicit((Object)(object)componentInChildren2) && !componentInChildren2.GetBonusMgr().GetBonusEffectMgr().GetBonusEffect(EBonusEffect.BONUSEFFECT_UPSIDE_DOWN)
				.Activated && !((ParfumeBonusEffect)componentInChildren2.GetBonusMgr().GetBonusEffectMgr().GetBonusEffect(EBonusEffect.BONUSEFFECT_ATTRACTED)).Activated && !componentInChildren2.Driver.IsInvulnerable)
			{
				ImpulseAndSlowDownKart(componentInChildren2, m_coefSlowdown);
				componentInChildren2.GetBonusMgr().GetBonusEffectMgr().GetBonusEffect(EBonusEffect.BONUSEFFECT_UPSIDE_DOWN)
					.BonusEffectDirection = EBonusEffectDirection.BACK;
				componentInChildren2.GetBonusMgr().GetBonusEffectMgr().ActivateBonusEffect(EBonusEffect.BONUSEFFECT_UPSIDE_DOWN);
				PlayVictorySound(componentInChildren2);
			}
		}
	}

	private void OnKartCollision(Driver otherDriver)
	{
		if (GkNetMgr.Instance.IsGameObjectMine(((Component)this).gameObject) && m_diamondState != E_STATE.EXPLODE && m_diamondState != E_STATE.END && !m_ignoreCollision)
		{
			CheckAttachToTarget(((Component)otherDriver).GetComponentInChildren<Kart>());
		}
	}

	private void CheckAttachToTarget(Kart kart)
	{
		if ((((Object)(object)m_kart != (Object)null && m_kart.Driver.IsLocal) || kart.Driver.IsLocal) && !kart.HasDiamondAttached && !((ParfumeBonusEffect)kart.GetBonusMgr().GetBonusEffectMgr().GetBonusEffect(EBonusEffect.BONUSEFFECT_ATTRACTED)).Activated && !kart.Driver.IsInvulnerable)
		{
			AttachToTarget(kart);
		}
	}

	private void PerformLaunch(float pSpeedFactor, float vDeltaTime)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		float num = Time.time - m_initialTime;
		float num2 = m_initialSpeed.x * Mathf.Cos(m_currentAngle * ((float)Math.PI / 180f));
		float num3 = m_initialSpeed.y * Mathf.Sin(m_currentAngle * ((float)Math.PI / 180f)) + Physics.gravity.y * num * num / 2f;
		float num4 = m_initialSpeed.z * Mathf.Cos(m_currentAngle * ((float)Math.PI / 180f));
		m_currentDir = new Vector3(num2, num3, num4) * vDeltaTime * pSpeedFactor;
		float magnitude = m_currentDir.magnitude;
		RaycastHit val = default;
		if (magnitude > m_colliderDiameter && Physics.Raycast(((Component)this).transform.position, m_currentDir, ref val, magnitude, ~LayerMask.op_Implicit(m_layerRoad)))
		{
			m_currentDir = m_currentDir.normalized * val.distance;
		}
		Transform transform = ((Component)this).transform;
		transform.position += m_currentDir;
	}

	private void RegisterEvents()
	{
		Kart kart = m_kart;
		kart.OnJump = (Action)Delegate.Combine(kart.OnJump, new Action(KartJumped));
		Kart kart2 = m_kart;
		kart2.OnMagicEffect = (Action<Kart>)Delegate.Combine(kart2.OnMagicEffect, new Action<Kart>(KartBeSwaped));
		Kart kart3 = m_kart;
		kart3.OnSpringJump = (Action)Delegate.Combine(kart3.OnSpringJump, new Action(LoseDiamond));
		KartBonusMgr bonusMgr = m_kart.GetBonusMgr();
		bonusMgr.OnLaunchBonus = (Action<BonusCategory, bool>)Delegate.Combine(bonusMgr.OnLaunchBonus, new Action<BonusCategory, bool>(OnBonusLaunchedByKart));
		Kart kart4 = m_kart;
		kart4.OnBoost = (Action)Delegate.Combine(kart4.OnBoost, new Action(LoseDiamond));
		Kart kart5 = m_kart;
		kart5.OnRespawn = (Action)Delegate.Combine(kart5.OnRespawn, new Action(LoseDiamond));
		m_kart.Driver.RegisterCollisionsBetweenKarts(OnKartCollision, register: true);
	}

	private void UnregisterEvents()
	{
		Kart kart = m_kart;
		kart.OnJump = (Action)Delegate.Remove(kart.OnJump, new Action(KartJumped));
		Kart kart2 = m_kart;
		kart2.OnMagicEffect = (Action<Kart>)Delegate.Remove(kart2.OnMagicEffect, new Action<Kart>(KartBeSwaped));
		Kart kart3 = m_kart;
		kart3.OnSpringJump = (Action)Delegate.Remove(kart3.OnSpringJump, new Action(LoseDiamond));
		KartBonusMgr bonusMgr = m_kart.GetBonusMgr();
		bonusMgr.OnLaunchBonus = (Action<BonusCategory, bool>)Delegate.Remove(bonusMgr.OnLaunchBonus, new Action<BonusCategory, bool>(OnBonusLaunchedByKart));
		Kart kart4 = m_kart;
		kart4.OnBoost = (Action)Delegate.Remove(kart4.OnBoost, new Action(LoseDiamond));
		Kart kart5 = m_kart;
		kart5.OnRespawn = (Action)Delegate.Remove(kart5.OnRespawn, new Action(LoseDiamond));
		m_kart.Driver.RegisterCollisionsBetweenKarts(OnKartCollision, register: false);
	}

	private void OnBonusLaunchedByKart(BonusCategory item, bool behind)
	{
		if (item == BonusCategory.LASAGNA || (item == BonusCategory.SPRING && !behind) || item == BonusCategory.PARFUME)
		{
			LoseDiamond();
		}
	}

	private void KartBeSwaped(Kart otherKart)
	{
		LoseDiamond();
	}

	private void KartJumped()
	{
		m_jumpCounter++;
	}

	public DiamondBonusEntity()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
	}
}
