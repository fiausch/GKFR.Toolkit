using Photon.Pun;
using UnityEngine;
using UnityEngine.Serialization;

public class UFO : MonoBehaviour
{
	[SerializeField]
	private ParticleSystem m_fxGreenParticles;

	[SerializeField]
	private ParticleSystem m_fxRedParticles;

	[SerializeField]
	private float m_zScaleBoxCollider = 3.5f;

	[SerializeField]
	[FormerlySerializedAs("ApparitionParticle")]
	private GameObject m_apparitionParticlePrefab;

	private BoxCollider m_pCollider;

	private ParticleSystem[] m_pRayParticles = new ParticleSystem[2];

	private GameObject m_apparitionParticleGameObject;

	private Vector3 m_InitialBoxCenter = Vector3.zero;

	private Vector3 m_InitialPos = Vector3.zero;

	private Vector3 m_finalPosition = Vector3.zero;

	private float m_Speed;

	private Vector3 m_Direction = Vector3.zero;

	private float m_fScale = 1f;

	private UFOBonusEntity m_pParent;

	private string m_iUfoIndex;

	private int m_iLayerVehicle;

	private Kart m_pTarget;

	private float m_Timer;

	private bool m_bLeaveIsPlaying;

	public Animation m_pAnimator;

	public AudioSource SoundGood;

	public AudioSource SoundBad;

	public AudioSource SoundDisappear;

	public bool GoodRay;

	public float LevitateOffset;

	public UFOBonusEntity Parent => m_pParent;

	public int Id { get; set; }

	public UFO()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < m_pRayParticles.Length; i++)
		{
			m_pRayParticles[i] = null;
		}
	}

	public void Awake()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		m_pParent = ((Component)((Component)this).gameObject.transform.parent).GetComponent<UFOBonusEntity>();
		m_pCollider = ((Component)this).GetComponent<BoxCollider>();
		m_InitialPos = ((Component)this).transform.localPosition;
		m_pRayParticles[0] = m_fxGreenParticles;
		m_pRayParticles[1] = m_fxRedParticles;
		m_apparitionParticleGameObject = Object.Instantiate<GameObject>(m_apparitionParticlePrefab);
		m_apparitionParticleGameObject.transform.parent = ((Component)m_pParent).transform;
		m_InitialBoxCenter = m_pCollider.center;
		m_iLayerVehicle = 1 << LayerMask.NameToLayer("Vehicle");
		string name = ((Object)((Component)this).gameObject).name;
		m_iUfoIndex = name.Substring(name.Length - 1, 1);
	}

	public void ChangeUfoParticles(UFOBonusEntity.UFO_STATE state)
	{
		if (state == UFOBonusEntity.UFO_STATE.GOOD)
		{
			((Component)m_pRayParticles[0]).gameObject.SetActive(true);
			((Component)m_pRayParticles[1]).gameObject.SetActive(false);
		}
		else
		{
			((Component)m_pRayParticles[0]).gameObject.SetActive(false);
			((Component)m_pRayParticles[1]).gameObject.SetActive(true);
		}
	}

	public void Launch(Vector3 finalPosition, float timeToReachDestination, float Dist)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		RaycastHit val = default;
		if (Physics.Raycast(finalPosition, -((Component)this).transform.up, ref val, 25f, LayerMask.op_Implicit(m_pParent.GroundCol)))
		{
			Debug.DrawLine(finalPosition, val.point, Color.blue, 500f);
			if (val.distance < m_pParent.UfoHeight)
			{
				finalPosition.y += m_pParent.UfoHeight - val.distance;
			}
			else
			{
				finalPosition.y -= val.distance - m_pParent.UfoHeight;
			}
		}
		m_finalPosition = finalPosition;
		Vector3 val2 = m_finalPosition - ((Component)this).transform.position;
		float magnitude = val2.magnitude;
		m_Speed = magnitude / timeToReachDestination;
		val2 = m_finalPosition - ((Component)this).transform.position;
		m_Direction = val2.normalized;
		m_fScale = Dist;
		if (Object.op_Implicit((Object)(object)m_pAnimator))
		{
			m_pAnimator.Play("UFO_Run" + m_iUfoIndex);
		}
	}

	public void MoveToTarget(Kart _Target, float _Timer)
	{
		m_pTarget = _Target;
		m_Timer = _Timer;
	}

	public void Reset()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		((Component)this).transform.localPosition = m_InitialPos;
		GoodRay = false;
		m_pTarget = null;
		DeactivateComponents();
		m_bLeaveIsPlaying = false;
		((Component)this).gameObject.SetActive(false);
	}

	public void DeactivateComponents()
	{
		DeactivateCollider();
		DeactivateParticle();
	}

	public void DeactivateCollider()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		m_pCollider.center = m_InitialBoxCenter;
		((Collider)m_pCollider).enabled = false;
	}

	public void DeactivateParticle()
	{
		for (int i = 0; i < m_pRayParticles.Length; i++)
		{
			m_pRayParticles[i].Stop();
			((Component)m_pRayParticles[i]).gameObject.SetActive(false);
		}
	}

	public void InPlace(bool _ActiveComponents)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		((Component)this).transform.position = m_finalPosition;
		if (_ActiveComponents)
		{
			BoxCollider pCollider = m_pCollider;
			pCollider.center -= Vector3.up * (m_pParent.UfoHeight + 2f) / 2f;
			Vector3 size = m_pCollider.size;
			size.x = m_fScale;
			size.y = m_pParent.UfoHeight + 2f;
			size.z = m_zScaleBoxCollider;
			m_pCollider.size = size;
			((Collider)m_pCollider).enabled = true;
			if (Object.op_Implicit((Object)(object)m_pAnimator))
			{
				m_pAnimator.Play("UFO_Launch");
			}
			for (int i = 0; i < m_pRayParticles.Length; i++)
			{
				((Component)m_pRayParticles[i]).gameObject.SetActive(true);
				MainModule main = m_pRayParticles[i].main;
				MinMaxCurve startSize = main.startSize;
				startSize.constant = m_fScale * 2f;
				m_pRayParticles[i].Play();
			}
			((Component)m_pRayParticles[0]).gameObject.SetActive(false);
		}
	}

	public void Move(float _deltaTime)
	{
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)m_pTarget != (Object)null)
		{
			m_Timer -= _deltaTime;
			m_finalPosition = m_pTarget.GetPosition() + Vector3.up * m_pParent.UfoHeight;
			Vector3 val = m_finalPosition - ((Component)this).transform.position;
			float magnitude = val.magnitude;
			m_Speed = magnitude / m_Timer;
			val = m_finalPosition - ((Component)this).transform.position;
			m_Direction = val.normalized;
		}
		Transform transform = ((Component)this).transform;
		transform.position += m_Direction * m_Speed * _deltaTime;
	}

	public virtual void OnTriggerEnter(Collider other)
	{
		if (GkNetMgr.Instance.IsMasterClient)
		{
			int viewId = GkNetMgr.Instance.GetViewId(((Component)other).gameObject);
			if (viewId != 0)
			{
				GkNetMgr.Instance.Rpc((MonoBehaviour)(object)m_pParent, "OnObjectEnteredUfoTrigger", (RpcTarget)0, viewId, Id);
			}
		}
		else if (GkNetMgr.Instance.IsDisconnected)
		{
			DoOnTriggerEnter(((Component)other).gameObject);
		}
	}

	public void DoOnTriggerEnter(GameObject other)
	{
		if (!((Collider)m_pCollider).enabled || ((1 << other.layer) & m_iLayerVehicle) == 0)
		{
			return;
		}
		Kart componentInChildren = other.GetComponentInChildren<Kart>();
		if (!((Object)(object)componentInChildren != (Object)null) || !((Object)(object)m_pParent != (Object)null) || !((Object)(object)componentInChildren == (Object)(object)(Singleton<GameManager>.Instance.GameMode as InGameGameMode).Race.GetRankedVehicle(0).GetVehicle()))
		{
			return;
		}
		if (componentInChildren.OnUfoCatchMe != null)
		{
			componentInChildren.OnUfoCatchMe(componentInChildren);
		}
		if (!((ParfumeBonusEffect)componentInChildren.GetBonusMgr().GetBonusEffectMgr().GetBonusEffect(EBonusEffect.BONUSEFFECT_ATTRACTED)).Activated && !componentInChildren.Driver.IsInvulnerable)
		{
			if (!GoodRay)
			{
				m_pParent.MatchToTarget(this, componentInChildren);
				(componentInChildren.GetBonusMgr().GetBonusEffectMgr().GetBonusEffect(EBonusEffect.BONUSEFFECT_LEVITATE) as LevitateBonusEffect).Owner = this;
				componentInChildren.GetBonusMgr().GetBonusEffectMgr().ActivateBonusEffect(EBonusEffect.BONUSEFFECT_LEVITATE);
				DeactivateCollider();
				if (Object.op_Implicit((Object)(object)m_pAnimator))
				{
					m_pAnimator.Play("UFO_Suck");
				}
				if (Object.op_Implicit((Object)(object)SoundBad))
				{
					SoundBad.Play();
				}
				componentInChildren.KartSound.PlayVoice(KartSound.EVoices.Bad);
				if (Object.op_Implicit((Object)(object)m_pParent) && Object.op_Implicit((Object)(object)m_pParent.Launcher) && (Object)(object)m_pParent.Launcher != (Object)(object)componentInChildren)
				{
					m_pParent.Launcher.KartSound.PlayVoice(KartSound.EVoices.Good);
					m_pParent.Launcher.Anim.LaunchSuccessAnim(pLaunch: true);
				}
			}
			else
			{
				m_pParent.RemoveUFO(all: true);
				if (Object.op_Implicit((Object)(object)SoundGood))
				{
					SoundGood.Play();
				}
				if (Object.op_Implicit((Object)(object)m_pParent) && Object.op_Implicit((Object)(object)m_pParent.Launcher))
				{
					m_pParent.Launcher.KartSound.PlayVoice(KartSound.EVoices.Bad);
				}
				componentInChildren.KartSound.PlayVoice(KartSound.EVoices.Good);
				componentInChildren.Anim.LaunchSuccessAnim(pLaunch: true);
			}
		}
		else
		{
			m_pParent.RemoveUFO(all: true);
			if (Object.op_Implicit((Object)(object)SoundGood))
			{
				SoundGood.Play();
			}
			if (Object.op_Implicit((Object)(object)m_pParent) && Object.op_Implicit((Object)(object)m_pParent.Launcher))
			{
				m_pParent.Launcher.KartSound.PlayVoice(KartSound.EVoices.Bad);
			}
			componentInChildren.KartSound.PlayVoice(KartSound.EVoices.Good);
			componentInChildren.Anim.LaunchSuccessAnim(pLaunch: true);
		}
	}

	public Vector3 GetPosition()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return ((Component)this).transform.position;
	}

	public void PlayLeaveAnim()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		m_apparitionParticleGameObject.transform.position = ((Component)this).transform.position;
		m_apparitionParticleGameObject.GetComponent<ParticleSystem>().Play();
		DeactivateComponents();
		if (Object.op_Implicit((Object)(object)m_pAnimator))
		{
			m_pAnimator.Play("UFO_Leave");
		}
		m_bLeaveIsPlaying = true;
		if (Object.op_Implicit((Object)(object)SoundDisappear) && Object.op_Implicit((Object)(object)SoundBad))
		{
			SoundDisappear.Play();
			SoundBad.Stop();
		}
	}

	public void Leave()
	{
		m_bLeaveIsPlaying = false;
		((Component)this).gameObject.SetActive(false);
	}

	public bool AnimLeaveIsPlaying()
	{
		return m_bLeaveIsPlaying;
	}

	public void Appear()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		((Component)this).gameObject.SetActive(true);
		m_apparitionParticleGameObject.transform.position = ((Component)this).transform.position;
		m_apparitionParticleGameObject.GetComponent<ParticleSystem>().Play();
	}

	public void Idle()
	{
		if (Object.op_Implicit((Object)(object)m_pAnimator))
		{
			m_pAnimator.Play("UFO_Idle" + m_iUfoIndex);
		}
	}

	public void RemoveUFO(bool _All)
	{
		m_pParent.RemoveUFO(_All);
	}
}
