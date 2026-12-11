using UnityEngine;

public class ParfumeBonusEffect : BonusEffect
{
	[HideInInspector]
	[SerializeField]
	public float SpeedUp;

	[HideInInspector]
	[SerializeField]
	public float Acceleration;

	private int m_layerBonus;

	private Transform m_transform;

	private GameObject m_usedEffect;

	private Collider m_collider;

	[SerializeField]
	private GameObject m_usedEffectPrefab;

	[SerializeField]
	private AudioSource m_activateParfumeSound;

	[SerializeField]
	private AudioSource m_goodParfumeSound;

	public override void Start()
	{
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		base.Start();
		m_layerBonus = 1 << LayerMask.NameToLayer("Bonus");
		InertiaVehicle = false;
		m_bStoppedByAnim = false;
		m_collider = ((Component)this).GetComponent<Collider>();
		m_transform = ((Component)this).transform;
		m_collider.enabled = false;
		KartBonesData componentInChildren = ((Component)((Component)m_pBonusEffectMgr.Target).transform.parent).GetComponentInChildren<KartBonesData>();
		m_usedEffect = Object.Instantiate<GameObject>(m_usedEffectPrefab);
		m_usedEffect.transform.parent = componentInChildren.Root;
		m_usedEffect.transform.localPosition = Vector3.zero;
	}

	public override void OnDestroy()
	{
		if ((Object)(object)m_usedEffect != (Object)null)
		{
			Object.Destroy((Object)(object)m_usedEffect);
		}
	}

	public override void Update()
	{
		base.Update();
	}

	public override void SetDuration()
	{
		m_fCurrentDuration = EffectDuration + m_pBonusEffectMgr.Target.GetBonusMgr().GetBonusValue(BonusCategory.PARFUME, EBonusCustomEffect.DURATION) * EffectDuration / 100f;
	}

	public override void DoActivate()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		base.DoActivate();
		Kart target = m_pBonusEffectMgr.Target;
		m_transform.parent = target.Transform;
		m_transform.localPosition = Vector3.zero;
		m_collider.enabled = true;
		m_usedEffect.GetComponent<ParticleSystem>().Play();
		NapBonusEffect napBonusEffect = (NapBonusEffect)target.BonusMgr.GetBonusEffectMgr().GetBonusEffect(EBonusEffect.BONUSEFFECT_SLEPT);
		if (Object.op_Implicit((Object)(object)napBonusEffect) && napBonusEffect.Activated)
		{
			napBonusEffect.Deactivate();
		}
		if (target.GetControlType() == RcVehicle.ControlType.Human)
		{
			ParticleSystem componentInChildren = ((Component)target.AttachedCamera).GetComponentInChildren<ParticleSystem>();
			if (Object.op_Implicit((Object)(object)componentInChildren))
			{
				componentInChildren.Play();
			}
		}
		float speedUpMs = SpeedUp + m_pBonusEffectMgr.Target.GetBonusMgr().GetBonusValue(BonusCategory.PARFUME, EBonusCustomEffect.REPULSE) * SpeedUp / 100f;
		float boostDelay = EffectDuration + m_pBonusEffectMgr.Target.GetBonusMgr().GetBonusValue(BonusCategory.PARFUME, EBonusCustomEffect.REPULSE) * EffectDuration / 100f;
		target.FxMgr.StopBoostFx(sendToOtherClients: false);
		target.FxMgr.PlayPerfumePipesFx(sendToOtherClients: false);
		target.Boost(speedUpMs, boostDelay, Acceleration, 0, bWithEffect: false, sendToOtherClients: false);
		target.KartSound.PlayVoice(KartSound.EVoices.Good);
		if (target.OnBoost != null)
		{
			target.OnBoost();
		}
		target.Anim.LaunchSuccessAnim(pLaunch: true);
		m_activateParfumeSound.Play();
		m_goodParfumeSound.Play();
	}

	public override void Deactivate()
	{
		base.Deactivate();
		m_transform.parent = null;
		m_collider.enabled = false;
		m_usedEffect.GetComponent<ParticleSystem>().Stop();
		m_usedEffect.GetComponent<ParticleSystem>().Clear();
		m_goodParfumeSound.Stop();
		Kart target = m_pBonusEffectMgr.Target;
		target.FxMgr.StopPerfumePipesFx(sendToOtherClients: false);
		if (target.IsBoosting())
		{
			target.FxMgr.PlayBoostFx(sendToOtherClients: false);
		}
		else if (target.GetControlType() == RcVehicle.ControlType.Human)
		{
			ParticleSystem componentInChildren = ((Component)target.AttachedCamera).GetComponentInChildren<ParticleSystem>();
			if (Object.op_Implicit((Object)(object)componentInChildren))
			{
				componentInChildren.Stop();
			}
		}
	}

	public void OnTriggerEnter(Collider other)
	{
		if (GkNetMgr.Instance.IsDisconnectedOrMasterClient && Activated && ((1 << ((Component)other).gameObject.layer) & m_layerBonus) != 0 && Object.op_Implicit((Object)(object)((Component)other).GetComponent<BonusEntity>()))
		{
			((Component)other).GetComponent<BonusEntity>().NetDestroy();
		}
	}
}
