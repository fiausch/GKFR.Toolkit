using UnityEngine;

public class BoostBonusEffect : BonusEffect
{
	[HideInInspector]
	[SerializeField]
	public float SpeedUp;

	[HideInInspector]
	[SerializeField]
	public float Acceleration;

	public int boostLevel = 1;

	public BoostBonusEffect()
	{
		SpeedUp = 0f;
		Acceleration = 0f;
		InertiaVehicle = false;
		m_bStoppedByAnim = false;
	}

	public override void OnDestroy()
	{
	}

	public override void Start()
	{
		base.Start();
	}

	public override void Update()
	{
		base.Update();
	}

	public override void DoActivate()
	{
		base.DoActivate();
		Kart target = m_pBonusEffectMgr.Target;
		float boostDelay = EffectDuration + m_pBonusEffectMgr.Target.GetBonusMgr().GetBonusValue(BonusCategory.LASAGNA, EBonusCustomEffect.DURATION) * EffectDuration / 100f;
		target.Boost(SpeedUp, boostDelay, Acceleration, boostLevel, bWithEffect: true, sendToOtherClients: false);
		target.KartSound.PlayVoice(KartSound.EVoices.Good);
		if (target.OnBoost != null)
		{
			target.OnBoost();
		}
	}
}
