using UnityEngine;

public class KartAnim : MonoBehaviour
{
	public Transform m_pKartAnimatorOwner;

	public Transform m_pCharacterAnimatorOwner;

	public Vector3 m_vMaxWheelSqueeze = Vector3.one;

	public bool isInPodium;

	private Kart m_pKart;

	private Animator m_pCharacterAnimator;

	private GkAnimController _kartAnimController;

	private GkAnimController _characterAnimController;

	private float steeringFactor;

	private float steeringMassFactor;

	private float accelerationMassFactor;

	private int m_iSuccesAnim;

	private bool m_bCanQueueAnim = true;

	private AnimHandler m_AnimHandler;

	public bool CanQueueAnim
	{
		get
		{
			return m_bCanQueueAnim;
		}
		set
		{
			m_bCanQueueAnim = value;
		}
	}

	public Animator CharacterAnimator
	{
		get
		{
			return m_pCharacterAnimator;
		}
		set
		{
			m_pCharacterAnimator = value;
		}
	}

	public GkAnimController KartAnimator
	{
		get
		{
			return _kartAnimController;
		}
		set
		{
			_kartAnimController = value;
		}
	}

	public AnimHandler AnimHandler => m_AnimHandler;

	public void Init()
	{
		m_pKart = ((Component)((Component)this).transform.parent).GetComponentInChildren<Kart>();
		_kartAnimController = new GkAnimController(((Component)m_pKartAnimatorOwner).GetComponent<Animator>());
		m_AnimHandler = ((Component)m_pKartAnimatorOwner).GetComponent<AnimHandler>();
		if ((Object)(object)m_pCharacterAnimator == (Object)null)
		{
			_characterAnimController = new GkAnimController(((Component)m_pCharacterAnimatorOwner).GetComponentInChildren<Animator>());
		}
		else
		{
			_characterAnimController = new GkAnimController(m_pCharacterAnimator);
		}
		m_iSuccesAnim = Animator.StringToHash("Base Layer.Succes_1");
	}

	public void LaunchJumpAnim(bool pLaunch)
	{
		if (m_bCanQueueAnim)
		{
			_kartAnimController.Animator.SetTrigger("Jump");
		}
	}

	public void LaunchDefeatAnim(bool pLaunch)
	{
		if (m_bCanQueueAnim)
		{
			_characterAnimController.Animator.SetBool("Defeat", pLaunch);
		}
	}

	public void LaunchVictoryAnim(bool pLaunch)
	{
		if (m_bCanQueueAnim)
		{
			_characterAnimController.Animator.SetBool("Victory", pLaunch);
		}
	}

	public void LaunchSuccessAnim(bool pLaunch)
	{
		if (m_bCanQueueAnim)
		{
			_characterAnimController.Animator.SetBool("Projectile_Succes", pLaunch);
		}
	}

	public void Update()
	{
		//IL_028f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0294: Unknown result type (might be due to invalid IL or missing references)
		if (isInPodium)
		{
			_kartAnimController.Animator.SetFloat("Speed", 0f);
			_kartAnimController.Animator.SetFloat("Direction", 0f);
			_kartAnimController.Animator.SetFloat("Acceleration", 0f);
			_kartAnimController.Animator.SetBool("Boost", false);
			_characterAnimController.Animator.SetFloat("Speed", 0f);
			_characterAnimController.Animator.SetBool("Boost", false);
			_characterAnimController.Animator.SetFloat("Direction", 0f);
			return;
		}
		float deltaTime = Time.deltaTime;
		float v = RcUtils.LinearInterpolation(-20f, -1f, 20f, 0.5f, m_pKart.GetWheelAccelMSS(), clamp: true);
		SteeringAnim(deltaTime);
		if (m_pKart.IsBoosting())
		{
			v = 1f;
		}
		float v2 = 0.5f * (1f + Mathf.Abs(m_pKart.GetArcadeDriftFactor())) * RcUtils.LinearInterpolation(-10f, -1f, 10f, 1f, Mathf.Abs(m_pKart.GetLocalSpeed()) * Mathf.Abs(m_pKart.GetLocalSpeed()) * m_pKart.GetSteeringAngle(), clamp: true);
		RcUtils.COMPUTE_INERTIA(ref steeringMassFactor, v2, 0.995f, deltaTime * 1000f);
		RcUtils.COMPUTE_INERTIA(ref accelerationMassFactor, v, 0.995f, deltaTime * 1000f);
		_kartAnimController.Animator.SetFloat("Speed", Mathf.Abs(m_pKart.GetLocalSpeed()));
		_kartAnimController.Animator.SetFloat("Direction", steeringMassFactor);
		_kartAnimController.Animator.SetFloat("Acceleration", 0f - accelerationMassFactor);
		_kartAnimController.Animator.SetBool("Boost", m_pKart.IsBoosting());
		_characterAnimController.Animator.SetFloat("Speed", m_pKart.GetLocalSpeed());
		_characterAnimController.Animator.SetBool("Boost", m_pKart.IsBoosting());
		_characterAnimController.Animator.SetFloat("Direction", 0f - steeringFactor);
		_kartAnimController.Update();
		_characterAnimController.Update();
		AnimatorStateInfo currentAnimatorStateInfo = _characterAnimController.Animator.GetCurrentAnimatorStateInfo(0);
		if (currentAnimatorStateInfo.fullPathHash == m_iSuccesAnim)
		{
			LaunchSuccessAnim(pLaunch: false);
		}
	}

	public void SteeringAnim(float dt)
	{
		if (dt != 0f)
		{
			float v = m_pKart.GetSteeringFactor();
			steeringFactor = Tricks.ComputeInertia(steeringFactor, v, 200f, dt * 1000f);
		}
	}

	public void LaunchBonusAnim(int pAnimParameter, int pAnimState, bool pCanStop, bool pOnKart, bool pOnCharacter)
	{
		if (pOnKart)
		{
			_kartAnimController.Play(pAnimParameter, pAnimState, pCanStop);
		}
		if (pOnCharacter)
		{
			_characterAnimController.Play(pAnimParameter, pAnimState, pCanStop);
		}
	}

	public void LaunchBonusAnimAll(int pAnimParameter, int pAnimState, bool pCanStop)
	{
		LaunchBonusAnim(pAnimParameter, pAnimState, pCanStop, pOnKart: true, pOnCharacter: true);
	}

	public void ForceStopBonusAnimAll()
	{
		_kartAnimController.StopAll();
		_characterAnimController.StopAll();
	}

	public void LaunchBonusAnimOnKart(int pAnimParameter, int pAnimState, bool pCanStop)
	{
		LaunchBonusAnim(pAnimParameter, pAnimState, pCanStop, pOnKart: true, pOnCharacter: false);
	}

	public void LaunchBonusAnimOnCharacter(int pAnimParameter, int pAnimState, bool pCanStop)
	{
		LaunchBonusAnim(pAnimParameter, pAnimState, pCanStop, pOnKart: false, pOnCharacter: true);
	}

	public void StopBonusAnimOnCharacter(int pAnimParameter, int pAnimState, bool pCanStop)
	{
		LaunchBonusAnim(pAnimParameter, pAnimState, pCanStop, pOnKart: false, pOnCharacter: true);
	}

	public KartAnim()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
	}
}
