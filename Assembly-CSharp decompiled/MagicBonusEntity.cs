using UnityEngine;

public class MagicBonusEntity : BonusEntity
{
	protected float m_currentSpeed;

	private GameObject m_attackEffect;

	private GameObject m_impactEffect;

	private GameObject m_secondImpactEffect;

	private GameObject m_wallImpactEffect;

	private Kart m_secondKart;

	protected Rigidbody m_rigidBody;

	private Vector3 m_velocity;

	private bool m_ignoreCol;

	[SerializeField]
	private float m_speed = 200f;

	[SerializeField]
	private float m_gravityForward = 100f;

	[SerializeField]
	private AudioSource m_soundLaunched;

	[SerializeField]
	private AudioSource m_soundTouchPlayer;

	[SerializeField]
	private AudioSource m_soundTouchWall;

	[SerializeField]
	private AudioSource m_soundTravel;

	[SerializeField]
	private LayerMask m_vehicleLayer = LayerMask.op_Implicit(0);

	[SerializeField]
	private LayerMask m_colLayer = LayerMask.op_Implicit(0);

	private int m_layerBonus;

	public float Speed => m_speed;

	public override void Launch(int launcherDriverId, bool behind, Vector3 direction, Vector3 deltaPos)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		base.Launch(launcherDriverId, behind, direction, deltaPos);
		m_velocity = Vector3.zero;
		SetActive(true);
		KartCarac componentInChildren = Singleton<GameManager>.Instance.GameMode.GetDriver(launcherDriverId).GetComponentInChildren<KartCarac>();
		m_transform.position = componentInChildren.AnchorPieBonus.position + deltaPos;
		m_transform.forward = direction;
		if (Object.op_Implicit((Object)(object)m_soundLaunched) && Object.op_Implicit((Object)(object)m_soundTravel))
		{
			m_soundLaunched.Play();
			m_soundTravel.Play();
		}
	}

	public void DeactivateGameObject()
	{
		if (m_ignoreCol)
		{
			if (m_collider.enabled && ((Component)((Component)m_launcher).transform.parent).GetComponent<Collider>().enabled)
			{
				Physics.IgnoreCollision(m_collider, ((Component)((Component)m_launcher).transform.parent).GetComponent<Collider>(), false);
			}
			m_ignoreCol = false;
		}
		NetDestroy();
	}

	public override void SetActive(bool pActive)
	{
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		if (!pActive)
		{
			if (m_ignoreCol && ((Component)m_collider).gameObject.activeSelf && ((Component)((Component)((Component)m_launcher).transform.parent).GetComponent<Collider>()).gameObject.activeSelf)
			{
				Physics.IgnoreCollision(m_collider, ((Component)((Component)m_launcher).transform.parent).GetComponent<Collider>(), false);
				m_ignoreCol = false;
			}
			NetDestroy();
			return;
		}
		ComputeBaseSpeed();
		m_velocity = LaunchHorizontalDirection * m_currentSpeed;
		m_rigidBody.velocity = m_velocity;
		m_ignoreCol = true;
		if (((Component)m_collider).gameObject.activeSelf && ((Component)((Component)((Component)m_launcher).transform.parent).GetComponent<Collider>()).gameObject.activeSelf)
		{
			Physics.IgnoreCollision(m_collider, ((Component)((Component)m_launcher).transform.parent).GetComponent<Collider>(), true);
		}
	}

	public void OnCollisionEnter(Collision collision)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		if (GkNetMgr.Instance.IsGameObjectMine(((Component)this).gameObject) && ((1 << collision.gameObject.layer) & LayerMask.op_Implicit(m_colLayer)) != 0)
		{
			PerformCollision(collision);
		}
	}

	public void PerformCollision(Collision collision)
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

	public void ActivateBonusEffect()
	{
		MagicBonusEffect magicBonusEffect = (MagicBonusEffect)Launcher.GetBonusMgr().GetBonusEffectMgr().GetBonusEffect(EBonusEffect.BONUSEFFECT_TELEPORTED);
		magicBonusEffect.FirstKart = Launcher;
		magicBonusEffect.SecondKart = m_secondKart;
		Launcher.GetBonusMgr().GetBonusEffectMgr().ActivateBonusEffect(EBonusEffect.BONUSEFFECT_TELEPORTED);
	}

	public void ComputeBaseSpeed()
	{
		float num = RcUtils.KphToMs(m_speed);
		m_currentSpeed = num + m_launcher.GetBonusMgr().GetBonusValue(BonusCategory.MAGIC, EBonusCustomEffect.SPEED) * num / 100f;
	}

	protected override void Awake()
	{
		base.Awake();
		m_layerBonus = 1 << LayerMask.NameToLayer("Bonus");
		m_rigidBody = ((Component)this).GetComponent<Rigidbody>();
		m_currentSpeed = 0f;
	}

	protected virtual void FixedUpdate()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		if (GkNetMgr.Instance.IsGameObjectMine(((Component)this).gameObject) && m_rigidBody.velocity.z != 0f)
		{
			Vector3 velocity = m_velocity;
			velocity.y = m_rigidBody.velocity.y;
			m_rigidBody.velocity = velocity;
			Rigidbody rigidBody = m_rigidBody;
			float currentSpeed = m_currentSpeed;
			Vector3 velocity2 = m_rigidBody.velocity;
			rigidBody.velocity = currentSpeed * velocity2.normalized;
			m_rigidBody.AddForce(new Vector3(0f, 0f - m_gravityForward, 0f), (ForceMode)1);
		}
	}

	protected override void DoOnTriggerEnter(GameObject other, int otherlayer, Vector3 bonusPosition)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		int num = 1 << otherlayer;
		if ((num & LayerMask.op_Implicit(m_vehicleLayer)) != 0)
		{
			m_secondKart = other.GetComponentInChildren<Kart>();
			if ((Object)(object)m_secondKart != (Object)null)
			{
				if (!((ParfumeBonusEffect)m_secondKart.GetBonusMgr().GetBonusEffectMgr().GetBonusEffect(EBonusEffect.BONUSEFFECT_ATTRACTED)).Activated && !m_secondKart.Driver.IsInvulnerable)
				{
					ActivateBonusEffect();
				}
				PlayImpactParticles(GKResourcesManager.GKResources.MAGIC_TP_IMPACT, ((Component)Launcher).transform.position);
				PlayImpactParticles(GKResourcesManager.GKResources.MAGIC_TP_IMPACT, ((Component)m_secondKart).transform.position);
				if (Object.op_Implicit((Object)(object)m_soundTouchPlayer) && Object.op_Implicit((Object)(object)m_soundTravel))
				{
					m_soundTouchPlayer.Play();
					m_soundTravel.Stop();
				}
				SetActive(false);
			}
		}
		else if ((num & m_layerBonus) != 0)
		{
			PlayImpactParticles(GKResourcesManager.GKResources.MAGIC_TP_IMPACT_FAILED, ((Component)this).transform.position);
			if (Object.op_Implicit((Object)(object)m_soundTouchWall) && Object.op_Implicit((Object)(object)m_soundTravel))
			{
				m_soundTouchWall.Play();
				m_soundTravel.Stop();
			}
			BonusEntity bonusEntity = ((other != null) ? other.GetComponentInChildren<BonusEntity>() : null);
			if ((Object)(object)bonusEntity != (Object)null)
			{
				bonusEntity.NetDestroy();
			}
			SetActive(false);
		}
		else if ((num & LayerMask.op_Implicit(m_colLayer)) != 0)
		{
			PlayImpactParticles(GKResourcesManager.GKResources.MAGIC_TP_IMPACT_FAILED, ((Component)this).transform.position);
			if (Object.op_Implicit((Object)(object)m_soundTouchWall) && Object.op_Implicit((Object)(object)m_soundTravel))
			{
				m_soundTouchWall.Play();
				m_soundTravel.Stop();
			}
			SetActive(false);
		}
	}

	protected override void DoDestroy()
	{
		if (Object.op_Implicit((Object)(object)m_soundTouchWall) && Object.op_Implicit((Object)(object)m_soundTravel))
		{
			m_soundTouchWall.Play();
			m_soundTravel.Stop();
		}
		base.DoDestroy();
	}

	public MagicBonusEntity()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
	}
}
