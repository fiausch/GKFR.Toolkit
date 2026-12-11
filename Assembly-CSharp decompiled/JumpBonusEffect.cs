using UnityEngine;

public class JumpBonusEffect : BonusEffect
{
	[HideInInspector]
	[SerializeField]
	public float JumpHeight;

	[HideInInspector]
	[SerializeField]
	public float JumpForward;

	private bool m_bBackwardJump;

	private bool m_wasBackwardJump;

	public float RepulseJump = 20f;

	public bool BackwardJump
	{
		set
		{
			m_bBackwardJump = value;
		}
	}

	public JumpBonusEffect()
	{
		InertiaVehicle = false;
		m_bStoppedByAnim = false;
		BackwardJump = false;
		m_iAnimState = Animator.StringToHash("UpsideDown.UpsideDown_Front");
		m_iAnimParameter = Animator.StringToHash("UpsideDown_Front");
	}

	public override bool CanActivate()
	{
		if (m_pBonusEffectMgr.GetBonusEffect(EBonusEffect.BONUSEFFECT_LEVITATE).Activated)
		{
			return false;
		}
		return true;
	}

	public override void DoActivate()
	{
		base.DoActivate();
		Kart target = m_pBonusEffectMgr.Target;
		float num = JumpForward;
		if (m_bBackwardJump)
		{
			num += RepulseJump * target.GetLocalSpeed() / target.GetMaxSpeed();
		}
		float bonusCustomEffectPercent = m_pBonusEffectMgr.Target.GetBonusMgr().GetBonusValue(BonusCategory.SPRING, EBonusCustomEffect.HEIGHT) / 100f;
		if (target.SpringJump(JumpHeight, num, m_bBackwardJump, bonusCustomEffectPercent))
		{
			target.FxMgr.PlayKartFx(eKartFx.Jump, sendToOtherClients: false);
		}
		target.KartSound.PlaySound(16, sendToOtherClients: false);
		target.KartSound.PlayVoice(KartSound.EVoices.Good);
		target.Driver.VibrationManager.Play(VibrationManager.Vibration.COLLISION);
		if (m_bBackwardJump)
		{
			target.Anim.LaunchBonusAnimAll(m_iAnimParameter, m_iAnimState, pCanStop: false);
			target.Driver.SetControlActive(value: false);
			target.Driver.SetInvulnerabilityActive(value: true);
		}
		m_wasBackwardJump = m_bBackwardJump;
		m_bBackwardJump = false;
	}

	public override void Deactivate()
	{
		base.Deactivate();
		if (m_wasBackwardJump)
		{
			Driver driver = m_pBonusEffectMgr.Target.Driver;
			driver.SetControlActive(value: true);
			driver.ActivateBlinkingInvulnerability();
		}
	}
}
