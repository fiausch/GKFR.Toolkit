using UnityEngine;

public class PlayerCustom : MonoBehaviour
{
	private BonusCustom m_pBonusCustom;

	private KartCustom m_pKartCustom;

	private PlayerCarac m_pPlayerCarac;

	public KartCustom KartCustom
	{
		get
		{
			return m_pKartCustom;
		}
		set
		{
			m_pKartCustom = value;
		}
	}

	public BonusCustom BonusCustom
	{
		get
		{
			return m_pBonusCustom;
		}
		set
		{
			m_pBonusCustom = value;
		}
	}

	public void Awake()
	{
		m_pBonusCustom = null;
		m_pKartCustom = null;
		m_pPlayerCarac = null;
	}

	public void Start()
	{
		m_pPlayerCarac = ((Component)((Component)this).transform.parent.Find("Tunning")).GetComponent<PlayerCarac>();
	}

	public float GetBonusValue(BonusCategory bonus, EBonusCustomEffect effect)
	{
		if ((Object)(object)m_pBonusCustom != (Object)null && bonus == m_pBonusCustom.Category && effect == m_pBonusCustom.Effect && (Object)(object)m_pPlayerCarac != (Object)null && (Object)(object)m_pPlayerCarac.CharacterCarac != (Object)null)
		{
			return GkUtils.GetHatBonusValue(m_pPlayerCarac.CharacterCarac, m_pPlayerCarac.KartCarac, m_pBonusCustom, m_pKartCustom);
		}
		return 0f;
	}
}
