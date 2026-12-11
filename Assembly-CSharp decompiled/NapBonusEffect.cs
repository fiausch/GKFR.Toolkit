using UnityEngine;

public class NapBonusEffect : BonusEffect
{
	[HideInInspector]
	[SerializeField]
	public float SlowDownFactor = 50f;

	[HideInInspector]
	[SerializeField]
	public float DecelerationSpeed = 0.5f;

	[HideInInspector]
	[SerializeField]
	public float InertiaFactor = 0.5f;

	[SerializeField]
	private GameObject m_startEffectParticlePrefab;

	[SerializeField]
	private AudioSource m_wakeUpSound;

	public GameObject AttackEffect;

	private GameObject _attackEffect;

	private GameObject m_startEffectInstance;

	public AudioSource Music;

	private Kart m_pLauncher;

	public Vector3 NapOffset;

	public Kart Launcher
	{
		set
		{
			m_pLauncher = value;
		}
	}

	public override void Start()
	{
		m_iAnimParameter = Animator.StringToHash("NapAttack_Impact");
		m_iAnimState = Animator.StringToHash("NapAttack.NapAttack_Loop");
		InertiaVehicle = false;
		m_bStoppedByAnim = false;
		_attackEffect = Object.Instantiate<GameObject>(AttackEffect);
		m_startEffectInstance = Object.Instantiate<GameObject>(m_startEffectParticlePrefab);
		base.Start();
	}

	public override void OnDestroy()
	{
		if ((Object)(object)_attackEffect != (Object)null)
		{
			Object.Destroy((Object)(object)_attackEffect);
		}
	}

	public override void Update()
	{
		base.Update();
	}

	public override void SetDuration()
	{
		float num = m_pLauncher.GetBonusMgr().GetBonusValue(BonusCategory.NAP, EBonusCustomEffect.DURATION) / 100f * EffectDuration;
		float num2 = m_pBonusEffectMgr.Target.GetBonusMgr().GetBonusValue(BonusCategory.NAP, EBonusCustomEffect.DURATION) / 100f * EffectDuration;
		m_fCurrentDuration = EffectDuration + Mathf.Max(num, 0f) + Mathf.Min(num2, 0f);
	}

	public override void DoActivate()
	{
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		base.DoActivate();
		Kart target = m_pBonusEffectMgr.Target;
		target.CancelDrift();
		target.Driver.SetControlActive(value: false);
		target.Driver.SetInvulnerabilityActive(value: true);
		if (target.GetControlType() == RcVehicle.ControlType.Human)
		{
			target.Hud.NapAttack.FadeIn();
		}
		m_startEffectInstance.transform.SetParent(((Component)target).transform);
		m_startEffectInstance.transform.position = ((Component)target).transform.position;
		m_startEffectInstance.GetComponent<ParticleSystem>().Play();
		float inertiaFactor = InertiaFactor;
		target.SlowDown(SlowDownFactor, m_fCurrentDuration, DecelerationSpeed);
		target.StartSleepMode(inertiaFactor, m_fCurrentDuration);
		target.Anim.LaunchBonusAnimOnCharacter(m_iAnimParameter, m_iAnimState, pCanStop: false);
		target.Anim.CanQueueAnim = false;
		target.KartSound.CanSpeak = false;
		target.KartSound.PlaySound(13, sendToOtherClients: false);
		target.KartSound.PlayVoice(KartSound.EVoices.Snore);
		_attackEffect.transform.position = target.Transform.position;
		_attackEffect.transform.parent = target.Transform;
		_attackEffect.transform.localPosition = target.Transform.rotation * NapOffset;
		_attackEffect.GetComponent<ParticleSystem>().Play();
		if (target.GetControlType() == RcVehicle.ControlType.Human)
		{
			Music.Play();
			Singleton<GameManager>.Instance.GameMode.MainMusic.volume = 0.3f;
		}
	}

	public override void Deactivate()
	{
		base.Deactivate();
		Kart target = m_pBonusEffectMgr.Target;
		target.KartSound.CanSpeak = true;
		target.Anim.CanQueueAnim = true;
		if ((Object)(object)_attackEffect != (Object)null)
		{
			_attackEffect.GetComponent<ParticleSystem>().Stop();
		}
		target.KartSound.StopSound(13);
		if (target.GetControlType() == RcVehicle.ControlType.Human)
		{
			Music.Stop();
			Singleton<GameManager>.Instance.GameMode.MainMusic.volume = 0.8f;
			m_wakeUpSound.Play();
		}
		target.Anim.StopBonusAnimOnCharacter(Animator.StringToHash("NapAttack_Out"), m_iAnimState, pCanStop: true);
		target.KartSound.StopVoice();
		target.KartSound.PlayVoice(KartSound.EVoices.Awake);
		target.Driver.SetControlActive(value: true);
		target.Driver.ActivateBlinkingInvulnerability();
	}
}
