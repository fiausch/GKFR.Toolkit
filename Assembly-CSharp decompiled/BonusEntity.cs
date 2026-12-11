using System.Runtime.CompilerServices;
using Aube;
using Photon.Pun;
using UnityEngine;

public class BonusEntity : MonoBehaviour, IGkNetRpc
{
	public enum BONUS_STATE
	{
		BONUS_NONE,
		BONUS_LAUNCHREQUEST,
		BONUS_LAUNCHED,
		BONUS_ANIMLAUNCHED,
		BONUS_ONGROUND,
		BONUS_TRIGGERED,
		BONUS_DESTROYED
	}

	protected Collider m_collider;

	protected Kart m_launcher;

	protected BONUS_STATE m_state;

	protected Transform m_transform;

	protected bool m_behind;

	private int m_animParameterBehind;

	private int m_animParameterFront;

	private int m_animStateBehind;

	private int m_animStateFront;

	private Renderer m_currentRenderer;

	public Kart Launcher
	{
		get
		{
			return m_launcher;
		}
		set
		{
			m_launcher = value;
		}
	}

	protected Vector3 LaunchHorizontalDirection
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		private set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public BONUS_STATE GetState()
	{
		return m_state;
	}

	public Vector3 GetPosition()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return m_transform.position;
	}

	public Vector2 GetFlatPosition()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		return new Vector2(m_transform.position.x, m_transform.position.z);
	}

	public bool IsStatic()
	{
		return m_behind;
	}

	public virtual void SetActive(bool active)
	{
		if (Object.op_Implicit((Object)(object)m_currentRenderer))
		{
			m_currentRenderer.enabled = active;
		}
		if (Object.op_Implicit((Object)(object)m_collider))
		{
			m_collider.enabled = active;
		}
	}

	public virtual void Launch(int launcherDriverId, bool behind, Vector3 direction, Vector3 deltaPos)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		m_state = BONUS_STATE.BONUS_LAUNCHREQUEST;
		m_behind = behind;
		Launcher = Singleton<GameManager>.Instance.GameMode.GetKart(launcherDriverId);
		LaunchHorizontalDirection = direction;
		m_launcher.Anim.LaunchBonusAnimOnCharacter(m_behind ? m_animParameterBehind : m_animParameterFront, m_behind ? m_animStateBehind : m_animStateFront, pCanStop: true);
	}

	protected virtual void DoDestroy()
	{
		m_state = BONUS_STATE.BONUS_DESTROYED;
		Singleton<BonusMgr>.Instance.ReleaseBonus(this);
	}

	public void NetDestroy(bool anyClientCanDestroy = false)
	{
		if (((Component)this).gameObject.activeSelf)
		{
			if (GkNetMgr.Instance.IsDisconnected)
			{
				DoDestroy();
			}
			else if (anyClientCanDestroy || GkNetMgr.Instance.IsGameObjectMine(((Component)this).gameObject))
			{
				GkNetMgr.Instance.Rpc((MonoBehaviour)(object)this, "RPCDestroy", (RpcTarget)0);
			}
		}
	}

	public virtual bool OnRpc(byte rpcId, object[] p)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		if (rpcId == GkNetRpc.GetRpcId("RPCDestroy"))
		{
			RPCDestroy();
		}
		else if (rpcId == GkNetRpc.GetRpcId("RPCTriggerEnter"))
		{
			RPCTriggerEnter((int)p[0], (Vector3)p[1]);
		}
		else
		{
			if (rpcId != GkNetRpc.GetRpcId("RPCLayerTriggerEnter"))
			{
				return false;
			}
			RPCLayerTriggerEnter((int)p[0], (Vector3)p[1]);
		}
		return true;
	}

	protected virtual void Awake()
	{
		m_currentRenderer = ((Component)this).GetComponentInChildren<Renderer>();
		m_collider = ((Component)this).GetComponent<Collider>();
		m_transform = ((Component)this).transform;
		m_animParameterBehind = Animator.StringToHash("Projectile_LaunchBack");
		m_animParameterFront = Animator.StringToHash("Projectile_LaunchFront");
		m_animStateBehind = Animator.StringToHash("Projectile_Launch.Projectile_LaunchBack");
		m_animStateFront = Animator.StringToHash("Projectile_Launch.Projectile_LaunchFront");
	}

	protected virtual void OnTriggerEnter(Collider other)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		if (!((Component)this).gameObject.activeSelf)
		{
			return;
		}
		int viewId = GkNetMgr.Instance.GetViewId(((Component)this).gameObject);
		if (GkNetMgr.Instance.IsDisconnected || viewId == 0)
		{
			DoOnTriggerEnter(((Component)other).gameObject, ((Component)other).gameObject.layer, ((Component)this).transform.position);
		}
		else if (GkNetMgr.Instance.IsGameObjectMine(((Component)this).gameObject))
		{
			int viewId2 = GkNetMgr.Instance.GetViewId(((Component)other).gameObject);
			if (viewId2 != 0)
			{
				GkNetMgr.Instance.Rpc((MonoBehaviour)(object)this, "RPCTriggerEnter", (RpcTarget)0, viewId2, ((Component)this).transform.position);
			}
			else
			{
				GkNetMgr.Instance.Rpc((MonoBehaviour)(object)this, "RPCLayerTriggerEnter", (RpcTarget)0, ((Component)other).gameObject.layer, ((Component)this).transform.position);
			}
		}
	}

	protected virtual void DoOnTriggerEnter(GameObject other, int otherlayer, Vector3 bonusPosition)
	{
	}

	protected virtual void PlayImpactParticles(GKResourcesManager.GKResources particleType, Vector3 position)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		ParticleSystem val = Aube.Singleton<GKResourcesManager>.Instance.AcquireFXResource(particleType);
		((Component)val).gameObject.transform.position = position;
		val.Play();
	}

	[PunRPC]
	protected void RPCDestroy()
	{
		DoDestroy();
	}

	[PunRPC]
	protected void RPCTriggerEnter(int viewId, Vector3 bonusPosition)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		GameObject gameObject = GkNetMgr.Instance.GetGameObject(viewId);
		if ((Object)(object)gameObject != (Object)null)
		{
			DoOnTriggerEnter(gameObject, gameObject.layer, bonusPosition);
		}
		else
		{
			Log.Warning("Got a bonus collision with an unknown view Id: " + viewId);
		}
	}

	[PunRPC]
	protected void RPCLayerTriggerEnter(int layer, Vector3 bonusPosition)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		DoOnTriggerEnter(null, layer, bonusPosition);
	}
}
