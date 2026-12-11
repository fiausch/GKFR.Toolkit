using System;
using System.Collections.Generic;
using Aube;
using UnityEngine;
using UnityEngine.Serialization;

public class BoxBonusEntity : BonusEntity
{
	public float LostDistance = 200f;

	public List<BonusCategory> DoNotGiveToLostPlayers = new List<BonusCategory>();

	public List<BonusCategory> MoreToLostPlayers = new List<BonusCategory>();

	[HideInInspector]
	[SerializeField]
	public int[] TwoBonusChance = new int[8];

	[HideInInspector]
	[SerializeField]
	public int[] ThreeBonusChance = new int[8];

	[HideInInspector]
	[SerializeField]
	public int[] BonusRatio = new int[8 * Enum.GetValues(typeof(BonusCategory)).Length];

	[HideInInspector]
	[SerializeField]
	public int[] BonusRatioAI = new int[8 * Enum.GetValues(typeof(BonusCategory)).Length];

	public GameObject ParticleEffect;

	protected RcRace m_pRace;

	[SerializeField]
	[Range(0f, 30f)]
	private float m_reactivationDelay;

	[SerializeField]
	[FormerlySerializedAs("layer")]
	private LayerMask m_layersToCollideWith = LayerMask.op_Implicit(0);

	private GameObject m_particleEffect;

	private float m_timeBeforeReactivation;

	public BoxBonusEntity()
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		m_reactivationDelay = 1f;
		m_timeBeforeReactivation = 0f;
		m_pRace = null;
	}

	protected override void Awake()
	{
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		if (Singleton<GameConfigurator>.Instance.GameModeType == E_GameModeType.TIME_TRIAL)
		{
			Object.Destroy((Object)(object)((Component)this).gameObject);
			return;
		}
		base.Awake();
		((Component)this).GetComponentInChildren<Renderer>().enabled = true;
		m_collider.enabled = true;
		m_pRace = Object.FindObjectOfType(typeof(RcRace)) as RcRace;
		m_particleEffect = Object.Instantiate<GameObject>(ParticleEffect);
		m_particleEffect.transform.parent = ((Component)this).transform;
		m_particleEffect.transform.localPosition = Vector3.zero;
	}

	protected virtual void Start()
	{
		((Component)this).GetComponentInChildren<Animation>()["BoxBonusEntityStand"].normalizedTime = (float)Singleton<RandomManager>.Instance.NextDouble();
	}

	public override void SetActive(bool active)
	{
		base.SetActive(active);
		m_timeBeforeReactivation = (active ? 0f : m_reactivationDelay);
	}

	protected virtual void Update()
	{
		if (m_reactivationDelay > 0f && m_timeBeforeReactivation > 0f)
		{
			m_timeBeforeReactivation -= Time.deltaTime;
			if (m_timeBeforeReactivation <= 0f)
			{
				SetActive(active: true);
			}
		}
		if (!GamePreferences.BonusAlwaysAvailable.Value || !((Object)(object)Singleton<GameManager>.Instance.GameMode != (Object)null))
		{
			return;
		}
		foreach (Driver value in Singleton<GameManager>.Instance.GameMode.Drivers.Values)
		{
			GiveRandomItemToKart(value.Kart);
		}
	}

	protected override void OnTriggerEnter(Collider other)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		if (((1 << ((Component)other).gameObject.layer) & LayerMask.op_Implicit(m_layersToCollideWith)) == 0)
		{
			return;
		}
		Kart componentInChildren = ((Component)other).gameObject.GetComponentInChildren<Kart>();
		if (Object.op_Implicit((Object)(object)componentInChildren))
		{
			if (componentInChildren.Driver.IsLocal)
			{
				componentInChildren.Driver.VibrationManager.Play(VibrationManager.Vibration.BOXPICKUP);
				PlayParticlesAndHideBonus();
			}
			base.OnTriggerEnter(other);
		}
	}

	protected override void DoOnTriggerEnter(GameObject other, int otherlayer, Vector3 bonusPosition)
	{
		if (!((Object)(object)other != (Object)null))
		{
			return;
		}
		Kart componentInChildren = other.GetComponentInChildren<Kart>();
		if (Object.op_Implicit((Object)(object)componentInChildren))
		{
			if (GkNetMgr.Instance.IsDisconnectedOrMasterClient && componentInChildren.GetBonusMgr().CanGetItem())
			{
				GiveRandomItemToKart(componentInChildren);
			}
			if (componentInChildren.Driver.IsRemote)
			{
				PlayParticlesAndHideBonus();
			}
		}
	}

	private void PlayParticlesAndHideBonus()
	{
		m_particleEffect.GetComponent<ParticleSystem>().Play();
		if (m_reactivationDelay > 0f)
		{
			SetActive(active: false);
		}
	}

	private void GiveRandomItemToKart(Kart pKart)
	{
		int rank = pKart.RaceStats.GetRank();
		if (rank >= 8)
		{
			Log.Error("No good rank " + rank);
		}
		bool flag = pKart.GetControlType() == RcVehicle.ControlType.AI;
		int iQuantity = 1;
		if (!flag)
		{
			int num = Random.Range(0, 101);
			if (num < ThreeBonusChance[rank])
			{
				iQuantity = 3;
			}
			else if (num < ThreeBonusChance[rank] + TwoBonusChance[rank])
			{
				iQuantity = 2;
			}
		}
		int[] array = ((!flag) ? BonusRatio : BonusRatioAI);
		int num2 = rank * (Enum.GetValues(typeof(BonusCategory)).Length - 1);
		int num3 = Random.Range(1, 101);
		int num4 = 0;
		for (int i = 0; i < Enum.GetValues(typeof(BonusCategory)).Length - 1; i++)
		{
			num4 += array[num2 + i];
			if (num3 > num4)
			{
				continue;
			}
			switch ((BonusCategory)i)
			{
			case BonusCategory.NONE:
				pKart.GetBonusMgr().SetItem(BonusCategory.PIE, iQuantity);
				return;
			case BonusCategory.PIE:
				pKart.GetBonusMgr().SetItem(BonusCategory.AUTOLOCK_PIE, iQuantity);
				return;
			case BonusCategory.AUTOLOCK_PIE:
				pKart.GetBonusMgr().SetItem(BonusCategory.SPRING, iQuantity);
				return;
			case BonusCategory.SPRING:
				pKart.GetBonusMgr().SetItem(BonusCategory.LASAGNA, iQuantity);
				return;
			case BonusCategory.LASAGNA:
				pKart.GetBonusMgr().SetItem(BonusCategory.DIAMOND, 0);
				return;
			case BonusCategory.DIAMOND:
				if (!Singleton<BonusMgr>.Instance.IsUfoInUse)
				{
					pKart.GetBonusMgr().SetItem(BonusCategory.UFO, 0);
				}
				else
				{
					pKart.GetBonusMgr().SetItem(BonusCategory.PARFUME, 0);
				}
				return;
			case BonusCategory.NAP:
				pKart.GetBonusMgr().SetItem(BonusCategory.PARFUME, 0);
				return;
			case BonusCategory.UFO:
				pKart.GetBonusMgr().SetItem(BonusCategory.NAP, 0);
				return;
			case BonusCategory.PARFUME:
				pKart.GetBonusMgr().SetItem(BonusCategory.MAGIC, iQuantity);
				return;
			}
		}
	}
}
