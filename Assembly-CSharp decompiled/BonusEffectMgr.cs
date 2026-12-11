using System.Collections;
using AssetBundles;
using Aube;
using Photon.Pun;
using UnityEngine;

public class BonusEffectMgr
{
	private const string BONUS_EFFECT_BUNDLE = "bonuseffect";

	private const string BONUS_EFFECT_BOOST_NAME = "BoostBonusEffect";

	private const string BONUS_EFFECT_SUPERBOOST_NAME = "SuperBoostBonusEffect";

	private const string BONUS_EFFECT_UPSIDEDOWN_NAME = "UpsideDownBonusEffect";

	private const string BONUS_EFFECT_SPIN_NAME = "SpinBonusEffect";

	private const string BONUS_EFFECT_JUMP_NAME = "JumpBonusEffect";

	private const string BONUS_EFFECT_NAP_NAME = "NapBonusEffect";

	private const string BONUS_EFFECT_MAGIC_NAME = "MagicBonusEffect";

	private const string BONUS_EFFECT_LEVITATE_NAME = "LevitateBonusEffect";

	private const string BONUS_EFFECT_PERFUME_NAME = "ParfumeBonusEffect";

	private BonusEffect[] m_pEffect = new BonusEffect[9];

	private int m_effectsToLoad;

	public Kart Target { get; set; }

	public bool AreEffectsLoaded => m_effectsToLoad == 0;

	public BonusEffectMgr(Kart _Target)
	{
		Target = _Target;
		for (int i = 0; i < 9; i++)
		{
			m_pEffect[i] = null;
		}
	}

	public void InstantiateBonusEffects()
	{
		((MonoBehaviour)Aube.Singleton<EntryPoint>.Instance).StartCoroutine(InstantiateEffect(EBonusEffect.BONUSEFFECT_BOOST, "BoostBonusEffect"));
		((MonoBehaviour)Aube.Singleton<EntryPoint>.Instance).StartCoroutine(InstantiateEffect(EBonusEffect.BONUSEFFECT_UPSIDE_DOWN, "UpsideDownBonusEffect"));
		((MonoBehaviour)Aube.Singleton<EntryPoint>.Instance).StartCoroutine(InstantiateEffect(EBonusEffect.BONUSEFFECT_SLEPT, "NapBonusEffect"));
		((MonoBehaviour)Aube.Singleton<EntryPoint>.Instance).StartCoroutine(InstantiateEffect(EBonusEffect.BONUSEFFECT_ATTRACTED, "ParfumeBonusEffect"));
		((MonoBehaviour)Aube.Singleton<EntryPoint>.Instance).StartCoroutine(InstantiateEffect(EBonusEffect.BONUSEFFECT_TELEPORTED, "MagicBonusEffect"));
		((MonoBehaviour)Aube.Singleton<EntryPoint>.Instance).StartCoroutine(InstantiateEffect(EBonusEffect.BONUSEFFECT_LEVITATE, "LevitateBonusEffect"));
		((MonoBehaviour)Aube.Singleton<EntryPoint>.Instance).StartCoroutine(InstantiateEffect(EBonusEffect.BONUSEFFECT_JUMP, "JumpBonusEffect"));
		((MonoBehaviour)Aube.Singleton<EntryPoint>.Instance).StartCoroutine(InstantiateEffect(EBonusEffect.BONUSEFFECT_SUPERBOOST, "SuperBoostBonusEffect"));
		((MonoBehaviour)Aube.Singleton<EntryPoint>.Instance).StartCoroutine(InstantiateEffect(EBonusEffect.BONUSEFFECT_SPIN, "SpinBonusEffect"));
	}

	public void AllocateViewIds()
	{
		for (int i = 0; i < 9; i++)
		{
			int num = GkNetMgr.Instance.AllocateViewId(((Component)m_pEffect[i]).gameObject);
			GkNetMgr.Instance.Rpc((MonoBehaviour)(object)Target.BonusMgr, "AssignViewId", (RpcTarget)1, (byte)i, num, GkNetMgr.Instance.LocalPlayerRoomId);
		}
	}

	public void AssignViewId(EBonusEffect bonusEffect, int viewId, int ownerDriverId)
	{
		GkNetMgr.Instance.AssignViewId(((Component)m_pEffect[(int)bonusEffect]).gameObject, viewId, ownerDriverId);
	}

	public void Dispose()
	{
		for (int i = 0; i < m_pEffect.Length; i++)
		{
			if ((Object)(object)m_pEffect[i] != (Object)null)
			{
				Object.Destroy((Object)(object)((Component)m_pEffect[i]).gameObject);
			}
		}
	}

	public void Reset()
	{
		for (int i = 0; i < 9; i++)
		{
			if ((Object)(object)m_pEffect[i] != (Object)null && m_pEffect[i].Activated)
			{
				m_pEffect[i].Deactivate();
			}
		}
	}

	public void ActivateBonusEffect(EBonusEffect _BonusEffect)
	{
		if (m_pEffect[(int)_BonusEffect].CanActivate())
		{
			m_pEffect[(int)_BonusEffect].Activate();
		}
	}

	public BonusEffect GetBonusEffect(EBonusEffect _BonusEffect)
	{
		if (_BonusEffect != EBonusEffect.BONUSEFFECT_COUNT && (Object)(object)m_pEffect[(int)_BonusEffect] != (Object)null)
		{
			return m_pEffect[(int)_BonusEffect];
		}
		return null;
	}

	private IEnumerator InstantiateEffect(EBonusEffect bonusType, string bonusName)
	{
		m_effectsToLoad++;
		AssetBundleLoadAssetOperation operation = AssetBundleManager.LoadAssetAsync("bonuseffect", bonusName, typeof(GameObject));
		yield return operation;
		BonusEffect component = operation.GetAsset<GameObject>().GetComponent<BonusEffect>();
		if ((Object)(object)component != (Object)null)
		{
			m_pEffect[(int)bonusType] = Object.Instantiate<BonusEffect>(component);
			m_pEffect[(int)bonusType].BonusEffectMgr = this;
		}
		m_effectsToLoad--;
	}
}
