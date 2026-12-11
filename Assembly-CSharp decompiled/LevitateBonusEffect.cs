using UnityEngine;

public class LevitateBonusEffect : BonusEffect
{
	private UFO m_owner;

	private bool m_stopLevitate;

	private bool m_finalStateLevitate;

	private float m_timer;

	private float m_maxTimer;

	private float m_minTimer = 0.5f;

	public UFO Owner
	{
		set
		{
			m_owner = value;
		}
	}

	public LevitateBonusEffect()
	{
		m_owner = null;
	}

	public override void Start()
	{
		m_iAnimParameter = Animator.StringToHash("Ufo");
		m_iAnimState = Animator.StringToHash("Base Layer.Ufo");
		m_bStoppedByAnim = false;
		base.Start();
	}

	public override void Update()
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		base.Update();
		if (!Activated)
		{
			return;
		}
		Kart target = m_pBonusEffectMgr.Target;
		RcKinematicPhysic rcKinematicPhysic = (RcKinematicPhysic)target.GetVehiclePhysic();
		Rigidbody vehicleBody = rcKinematicPhysic.GetVehicleBody();
		if (m_owner.Parent.GetState() == BonusEntity.BONUS_STATE.BONUS_ONGROUND && !m_stopLevitate)
		{
			if (target.Driver.IsLocal)
			{
				rcKinematicPhysic.SetLinearVelocity(new Vector3(0f, 11f, 0f));
			}
			m_finalStateLevitate = true;
			m_stopLevitate = true;
		}
		if (!m_finalStateLevitate || !target.Driver.IsLocal)
		{
			return;
		}
		m_timer += Time.deltaTime;
		if (m_timer >= m_minTimer && m_timer <= m_maxTimer)
		{
			if (!vehicleBody.isKinematic)
			{
				vehicleBody.isKinematic = true;
			}
		}
		else if (vehicleBody.isKinematic)
		{
			vehicleBody.isKinematic = false;
		}
	}

	public override void SetDuration()
	{
		m_fCurrentDuration = EffectDuration + m_owner.Parent.BonusDuration * EffectDuration / 100f;
		m_maxTimer = m_fCurrentDuration - 1f;
	}

	public override void DoActivate()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		m_finalStateLevitate = false;
		m_timer = 0f;
		Kart target = m_pBonusEffectMgr.Target;
		((RcKinematicPhysic)target.GetVehiclePhysic()).SetLinearVelocity(new Vector3(0f, 0f, 0f));
		base.DoActivate();
		m_stopLevitate = false;
		target.CancelDrift();
		target.Driver.SetControlActive(value: false);
		target.Driver.SetInvulnerabilityActive(value: true);
		target.KartSound.PlaySound(15, sendToOtherClients: false);
		target.Driver.VibrationManager.Play(VibrationManager.Vibration.UFO);
	}

	public override void Deactivate()
	{
		base.Deactivate();
		Kart target = m_pBonusEffectMgr.Target;
		target.Driver.SetControlActive(value: true);
		target.Driver.ActivateBlinkingInvulnerability();
		if ((Object)(object)m_owner != (Object)null)
		{
			m_owner.RemoveUFO(_All: false);
		}
		target.KartSound.StopSound(15);
		target.Driver.VibrationManager.Stop(VibrationManager.Vibration.UFO);
	}
}
