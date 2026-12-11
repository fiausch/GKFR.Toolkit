using System;
using Aube;
using Rewired;
using UnityEngine;

public class KartPreviewBuilder : MonoBehaviour
{
	[Serializable]
	public class VoiceList : EnumArray<ECharacter, AudioSource>
	{
	}

	[Header("Passive rotation")]
	[SerializeField]
	private float m_passiveRotationSpeed = 30f;

	[SerializeField]
	private float m_passiveRotationInertia = 0.3f;

	[Header("Stick rotation (controlled my the player)")]
	[SerializeField]
	private string m_stickRotationAxis = "Horizontal3";

	[SerializeField]
	private float m_stickRotationSpeed = 150f;

	private float m_rotationalVelocity;

	private Player m_player;

	private bool m_isStickRotating;

	private GameObject m_kartPreview;

	private GameObject m_characterPreview;

	private GameObject m_hatPreview;

	private GameObject m_kartCustomPreview;

	private ECharacter m_characterEnum;

	private ECharacter m_kartEnum;

	private string m_kartCustomName;

	private string m_hatName;

	private Animator m_characterAnimator;

	private int m_succesAnim;

	[SerializeField]
	private VoiceList m_voiceList = new VoiceList();

	public VoiceList SelectionVoices => m_voiceList;

	public void Init(int playerId)
	{
		DestroyKartPreview();
		m_kartEnum = ECharacter.NONE;
		m_kartCustomName = "";
		m_hatName = "";
		m_kartEnum = ECharacter.NONE;
		m_succesAnim = Animator.StringToHash("End_Of_Race.Victory");
		m_player = ReInput.players.GetPlayer(playerId);
	}

	public void DestroyKartPreview()
	{
		if (Object.op_Implicit((Object)(object)m_kartPreview))
		{
			Object.Destroy((Object)(object)m_kartPreview);
			m_kartPreview = null;
		}
		if (Object.op_Implicit((Object)(object)m_kartCustomPreview))
		{
			Object.Destroy((Object)(object)m_kartCustomPreview);
			m_kartCustomPreview = null;
		}
		if (Object.op_Implicit((Object)(object)m_characterPreview))
		{
			Object.Destroy((Object)(object)m_characterPreview);
			m_characterPreview = null;
		}
		if (Object.op_Implicit((Object)(object)m_hatPreview))
		{
			Object.Destroy((Object)(object)m_hatPreview);
			m_hatPreview = null;
		}
		m_player = null;
	}

	public void Build(ECharacter eCharacter, ECharacter eKart, string sCustomName, string sHatName)
	{
		//IL_0249: Unknown result type (might be due to invalid IL or missing references)
		//IL_025e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0273: Unknown result type (might be due to invalid IL or missing references)
		//IL_0288: Unknown result type (might be due to invalid IL or missing references)
		//IL_029d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_038a: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_046d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0482: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fd: Unknown result type (might be due to invalid IL or missing references)
		PlayerConfigPrefabs playerConfigPrefabs = Singleton<GameConfigurator>.Instance.PlayerConfigPrefabs;
		if (Object.op_Implicit((Object)(object)m_kartPreview) && m_kartEnum != eKart)
		{
			Object.Destroy((Object)(object)m_kartPreview);
			m_kartPreview = null;
		}
		if (!Object.op_Implicit((Object)(object)m_kartPreview))
		{
			m_kartPreview = Object.Instantiate<GameObject>(PlayerGameEntities.GetKartObject(playerConfigPrefabs.KartPrefab[(int)eKart]));
			ForceLod0(m_kartPreview);
		}
		m_kartEnum = eKart;
		if (Object.op_Implicit((Object)(object)m_characterPreview) && m_characterEnum != eCharacter)
		{
			Object.Destroy((Object)(object)m_characterPreview);
			m_characterPreview = null;
		}
		if (!Object.op_Implicit((Object)(object)m_characterPreview))
		{
			m_characterPreview = Object.Instantiate<GameObject>(PlayerGameEntities.GetCharacterObject(playerConfigPrefabs.CharacterPrefab[(int)eCharacter]));
			ForceLod0(m_characterPreview);
			if (Object.op_Implicit((Object)(object)SelectionVoices[(int)eCharacter]))
			{
				SelectionVoices[(int)eCharacter].Play();
			}
			if (Object.op_Implicit((Object)(object)m_characterPreview))
			{
				m_characterAnimator = m_characterPreview.GetComponent<CharacterCarac>().CharacterAnimator;
				if (Object.op_Implicit((Object)(object)m_characterAnimator))
				{
					m_characterAnimator.SetBool("Victory", true);
				}
			}
		}
		m_characterEnum = eCharacter;
		if (Object.op_Implicit((Object)(object)m_kartCustomPreview) && m_kartCustomName != sCustomName)
		{
			Object.Destroy((Object)(object)m_kartCustomPreview);
			m_kartCustomPreview = null;
		}
		if (!Object.op_Implicit((Object)(object)m_kartCustomPreview))
		{
			m_kartCustomPreview = Object.Instantiate<GameObject>(PlayerGameEntities.GetKartCustomObject(sCustomName));
			ForceLod0(m_kartCustomPreview);
		}
		m_kartCustomName = sCustomName;
		if (Object.op_Implicit((Object)(object)m_hatPreview) && m_hatName != sHatName)
		{
			Object.Destroy((Object)(object)m_hatPreview);
			m_hatPreview = null;
		}
		if (!Object.op_Implicit((Object)(object)m_hatPreview))
		{
			m_hatPreview = Object.Instantiate<GameObject>(PlayerGameEntities.GetHatObject(sHatName));
			ForceLod0(m_hatPreview);
		}
		m_hatName = sHatName;
		m_hatPreview.transform.parent = null;
		m_characterPreview.transform.parent = null;
		m_kartPreview.transform.parent = null;
		m_kartCustomPreview.transform.parent = null;
		m_kartPreview.transform.localPosition = Vector3.zero;
		m_kartPreview.transform.localRotation = Quaternion.identity;
		m_characterPreview.transform.localPosition = Vector3.zero;
		m_characterPreview.transform.localRotation = Quaternion.identity;
		m_hatPreview.transform.localPosition = Vector3.zero;
		m_hatPreview.transform.localScale = Vector3.one;
		m_kartCustomPreview.transform.localPosition = Vector3.zero;
		m_kartCustomPreview.transform.localRotation = Quaternion.identity;
		Transform child = m_characterPreview.transform.GetChild(0);
		if (Object.op_Implicit((Object)(object)((Component)child).GetComponent<CharacterBonesData>()))
		{
			m_hatPreview.transform.parent = ((Component)child).GetComponent<CharacterBonesData>().HeadBone;
		}
		else
		{
			m_hatPreview.transform.parent = ((Component)child).transform.Find("b_cat Attachment/b_cat Root/b_cat Pelvis/b_cat Spine/b_cat Neck/b_cat Head");
			if ((Object)(object)m_hatPreview.transform.parent == (Object)null)
			{
				m_hatPreview.transform.parent = m_hatPreview.transform.Find("b_cat Attachment/b_cat Root/b_cat Pelvis/b_cat Spine/b_cat Neck/b_cat Head");
			}
		}
		m_hatPreview.transform.localPosition = Vector3.zero;
		m_hatPreview.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
		BonusCustom component = m_hatPreview.GetComponent<BonusCustom>();
		if (Object.op_Implicit((Object)(object)component))
		{
			Template template = component.GetTemplate(eCharacter);
			if (template != null)
			{
				m_hatPreview.transform.localPosition = template.Position;
				m_hatPreview.transform.localScale = template.Scale;
			}
		}
		m_characterPreview.transform.parent = m_kartPreview.transform.Find("Kart(Clone)/b_kart_root/b_kart_body");
		m_kartCustomPreview.transform.parent = m_characterPreview.transform.parent;
		m_kartPreview.transform.parent = ((Component)this).transform;
		m_kartPreview.transform.localPosition = Vector3.zero;
		m_kartPreview.transform.localRotation = Quaternion.identity;
		LodRemote component2 = m_kartPreview.GetComponent<LodRemote>();
		if (Object.op_Implicit((Object)(object)component2))
		{
			component2.m_pLodGroupReceiver[0] = m_characterPreview.GetComponent<LODGroup>();
			component2.m_pLodGroupReceiver[1] = m_hatPreview.GetComponent<LODGroup>();
			component2.m_pLodGroupReceiver[2] = m_kartCustomPreview.GetComponent<LODGroup>();
		}
		m_rotationalVelocity = m_passiveRotationSpeed;
	}

	public void Update()
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		if (m_player != null)
		{
			UpdateStickRotate();
		}
		if (m_isStickRotating)
		{
			return;
		}
		float deltaTime = Time.deltaTime;
		if (!(deltaTime > 0f))
		{
			return;
		}
		m_rotationalVelocity = Tricks.ComputeInertia(m_rotationalVelocity, m_passiveRotationSpeed, m_passiveRotationInertia, deltaTime);
		((Component)this).transform.Rotate(new Vector3(0f, m_rotationalVelocity * deltaTime, 0f));
		if (Object.op_Implicit((Object)(object)m_characterAnimator))
		{
			AnimatorStateInfo currentAnimatorStateInfo = m_characterAnimator.GetCurrentAnimatorStateInfo(0);
			if (currentAnimatorStateInfo.fullPathHash == m_succesAnim)
			{
				m_characterAnimator.SetBool("Victory", false);
			}
		}
	}

	private void ForceLod0(GameObject pObj)
	{
		if (Object.op_Implicit((Object)(object)pObj))
		{
			LODGroup component = pObj.GetComponent<LODGroup>();
			if (Object.op_Implicit((Object)(object)component) && component.enabled)
			{
				component.ForceLOD(0);
			}
		}
	}

	private void UpdateStickRotate()
	{
		float axis = m_player.GetAxis(m_stickRotationAxis);
		m_isStickRotating = axis != 0f;
		float num = (0f - m_stickRotationSpeed * axis) * Time.deltaTime;
		((Component)this).transform.Rotate(0f, num, 0f);
	}
}
