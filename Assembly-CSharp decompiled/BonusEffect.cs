using UnityEngine;

public class BonusEffect : MonoBehaviour
{
	public bool Activated;

	[HideInInspector]
	[SerializeField]
	public float EffectDuration;

	protected float m_fCurrentDuration;

	protected BonusEffectMgr m_pBonusEffectMgr;

	protected bool InertiaVehicle;

	protected int m_iAnimParameter;

	protected int m_iAnimState;

	protected bool m_bStoppedByAnim;

	public AnimationClip m_Animation;

	protected EBonusEffectDirection m_eEffectDirection;

	public Vector3 ImpulseForce;

	public Vector3 InertiaDamping = Vector3.one;

	public BonusEffectMgr BonusEffectMgr
	{
		get
		{
			return m_pBonusEffectMgr;
		}
		set
		{
			m_pBonusEffectMgr = value;
		}
	}

	public EBonusEffectDirection BonusEffectDirection
	{
		get
		{
			return m_eEffectDirection;
		}
		set
		{
			m_eEffectDirection = value;
		}
	}

	public BonusEffect()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		Activated = false;
		m_fCurrentDuration = 0f;
		EffectDuration = 0f;
		m_pBonusEffectMgr = null;
		InertiaVehicle = true;
		m_iAnimParameter = -1;
		m_iAnimState = -1;
		m_bStoppedByAnim = true;
		m_eEffectDirection = EBonusEffectDirection.LEFT;
	}

	public virtual void Start()
	{
		Activated = false;
		if (m_bStoppedByAnim && (Object)(object)m_Animation != (Object)null)
		{
			EffectDuration = m_Animation.length;
		}
	}

	public virtual void OnDestroy()
	{
	}

	public virtual void Update()
	{
		if (Activated && EffectDuration > 0f && m_fCurrentDuration > 0f)
		{
			m_fCurrentDuration -= Time.deltaTime;
			if (m_fCurrentDuration < 0f)
			{
				Deactivate();
			}
		}
	}

	public virtual void SetDuration()
	{
		m_fCurrentDuration = EffectDuration;
	}

	public virtual bool CanActivate()
	{
		return true;
	}

	public void Activate()
	{
		DoActivate();
	}

	public virtual void DoActivate()
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		Activated = true;
		SetDuration();
		if (InertiaVehicle)
		{
			Kart target = m_pBonusEffectMgr.Target;
			RcKinematicPhysic rcKinematicPhysic = (RcKinematicPhysic)target.GetVehiclePhysic();
			if (m_iAnimParameter != -1)
			{
				target.Anim.LaunchBonusAnimAll(m_iAnimParameter, m_iAnimState, m_bStoppedByAnim);
			}
			if (InertiaDamping != Vector3.one)
			{
				rcKinematicPhysic.SwitchToInertiaMode(impulse: new Vector3(ImpulseForce.x, ImpulseForce.y, ImpulseForce.z * (0f - rcKinematicPhysic.GetLocalVelocity().z)), duration: m_fCurrentDuration, allowAirControl: false, cumulative: true, CustomDamping: InertiaDamping);
				return;
			}
			rcKinematicPhysic.SwitchToInertiaMode(m_fCurrentDuration, ImpulseForce, rcKinematicPhysic.m_fJumpImpulse, allowAirControl: false, cumulative: true);
		}
	}

	public virtual void Deactivate()
	{
		Activated = false;
	}
}
