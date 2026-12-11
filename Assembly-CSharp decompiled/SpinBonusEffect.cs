using System;
using UnityEngine;

public class SpinBonusEffect : BonusEffect
{
	public static Action<Driver> OnLaunch;

	public SpinBonusEffect()
	{
		m_iAnimParameter = Animator.StringToHash("Slide");
		m_iAnimState = Animator.StringToHash("Base Layer.Slide");
	}

	public override void Start()
	{
		m_bStoppedByAnim = false;
		base.Start();
	}

	public override void Update()
	{
		base.Update();
	}

	public override bool CanActivate()
	{
		if (Activated || m_pBonusEffectMgr.GetBonusEffect(EBonusEffect.BONUSEFFECT_UPSIDE_DOWN).Activated || m_pBonusEffectMgr.GetBonusEffect(EBonusEffect.BONUSEFFECT_JUMP).Activated || m_pBonusEffectMgr.GetBonusEffect(EBonusEffect.BONUSEFFECT_LEVITATE).Activated)
		{
			return false;
		}
		return true;
	}

	public override void DoActivate()
	{
		base.DoActivate();
		Kart target = m_pBonusEffectMgr.Target;
		target.Anim.LaunchBonusAnimOnCharacter(m_iAnimParameter, m_iAnimState, pCanStop: false);
		target.CancelDrift();
		target.KartSound.PlaySound(12, sendToOtherClients: false);
		target.KartSound.PlayVoice(KartSound.EVoices.Bad);
		target.Driver.VibrationManager.Play(VibrationManager.Vibration.COLLISION);
		target.CameraShaker?.Shake(CameraShaker.SHAKE_TYPE.BONUS);
		if (OnLaunch != null)
		{
			OnLaunch(target.Driver);
		}
		target.Driver.SetControlActive(value: false);
		target.Driver.SetInvulnerabilityActive(value: true);
	}

	public override void Deactivate()
	{
		base.Deactivate();
		Driver driver = m_pBonusEffectMgr.Target.Driver;
		driver.SetControlActive(value: true);
		driver.ActivateBlinkingInvulnerability();
	}
}
