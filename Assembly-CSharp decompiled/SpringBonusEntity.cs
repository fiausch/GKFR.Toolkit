using Photon.Pun;
using UnityEngine;

public class SpringBonusEntity : BonusEffectEntity
{
	private const float TIME_WITHOUT_COLLISION = 1f;

	private float m_timerNoCollision;

	private Rigidbody m_rigidbody;

	private bool m_ignoreCollision;

	private bool m_hasHitRoad;

	[SerializeField]
	private LayerMask m_roadLayer = LayerMask.op_Implicit(0);

	[SerializeField]
	private AudioSource m_soundDropped;

	public override void Launch(int launcherDriverId, bool behind, Vector3 direction, Vector3 deltaPos)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		m_behind = behind;
		m_rigidbody.isKinematic = !GkNetMgr.Instance.IsGameObjectMine(((Component)this).gameObject);
		m_rigidbody.velocity = Vector3.zero;
		m_hasHitRoad = false;
		GkNetMgr.Instance.RegisterRoomPlayersListener(OnNetworkPlayersChange, register: true);
		base.Launch(launcherDriverId, behind, direction, deltaPos);
		SetActive(active: true);
		m_transform.position = ((Component)Launcher).transform.position + ((Component)Launcher).transform.rotation * new Vector3(0f, 1f, -1.5f);
		SetIgnoreCollision(ignore: true);
		m_timerNoCollision = 0f;
		if (Object.op_Implicit((Object)(object)m_soundDropped))
		{
			m_soundDropped.Play();
		}
	}

	public override bool OnRpc(byte rpcId, object[] p)
	{
		if (rpcId == GkNetRpc.GetRpcId("DoSetIgnoreCollision"))
		{
			DoSetIgnoreCollision((bool)p[0]);
			return true;
		}
		return base.OnRpc(rpcId, p);
	}

	protected override void Awake()
	{
		base.Awake();
		m_rigidbody = ((Component)this).GetComponent<Rigidbody>();
	}

	private void OnNetworkPlayersChange(int driverId, bool entered)
	{
		if (!entered && driverId == GkNetMgr.Instance.GetOwnerDriverId(((Component)this).gameObject))
		{
			GkNetMgr.Instance.TransferOwnership(((Component)this).gameObject, GkNetMgr.Instance.MasterClientRoomId);
			if (!m_hasHitRoad && GkNetMgr.Instance.IsGameObjectMine(((Component)this).gameObject))
			{
				m_rigidbody.isKinematic = false;
			}
		}
	}

	private void SetIgnoreCollision(bool ignore)
	{
		DoSetIgnoreCollision(ignore);
	}

	[PunRPC]
	private void DoSetIgnoreCollision(bool ignore)
	{
		m_ignoreCollision = ignore;
	}

	protected virtual void Update()
	{
		if (m_timerNoCollision <= 1f)
		{
			m_timerNoCollision += Time.deltaTime;
			if (m_timerNoCollision > 1f)
			{
				SetIgnoreCollision(ignore: false);
			}
		}
	}

	protected override void DoDestroy()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		GkNetMgr.Instance.RegisterRoomPlayersListener(OnNetworkPlayersChange, register: false);
		PlayImpactParticles(GKResourcesManager.GKResources.SPRING_USED, ((Component)this).transform.position);
		SetActive(active: false);
		base.DoDestroy();
	}

	protected override void OnTriggerEnter(Collider other)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		DoOnTriggerEnter(((Component)other).gameObject, ((Component)other).gameObject.layer, ((Component)this).transform.position);
	}

	protected override void DoOnTriggerEnter(GameObject other, int otherlayer, Vector3 bonusPosition)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		base.DoOnTriggerEnter(other, otherlayer, bonusPosition);
		RaycastHit val = default;
		if (((1 << otherlayer) & LayerMask.op_Implicit(m_roadLayer)) != 0 && Physics.Raycast(new Ray(m_transform.position, Vector3.down), ref val, 5f, LayerMask.op_Implicit(m_roadLayer)))
		{
			m_transform.position = new Vector3(val.point.x, val.point.y, val.point.z);
			Quaternion val2 = default;
			val2 = Quaternion.FromToRotation(m_transform.rotation * Vector3.up, val.normal);
			m_transform.rotation = val2;
			m_rigidbody.isKinematic = true;
			m_hasHitRoad = true;
		}
	}

	protected override void OnGoodLayerCollision(GameObject other)
	{
		if (!m_ignoreCollision)
		{
			Kart componentInChildren = other.GetComponentInChildren<Kart>();
			if (Object.op_Implicit((Object)(object)componentInChildren) && !((ParfumeBonusEffect)componentInChildren.GetBonusMgr().GetBonusEffectMgr().GetBonusEffect(EBonusEffect.BONUSEFFECT_ATTRACTED)).Activated && !componentInChildren.Driver.IsInvulnerable)
			{
				componentInChildren.IsSpringTrap = true;
				((JumpBonusEffect)componentInChildren.GetBonusMgr().GetBonusEffectMgr().GetBonusEffect(BonusEffect)).BackwardJump = true;
				base.OnGoodLayerCollision(other);
			}
			NetDestroy(anyClientCanDestroy: true);
		}
	}

	public SpringBonusEntity()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
	}
}
