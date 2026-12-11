public class KartBonus
{
	public static Tuple<BonusCategory, bool>[] BonusBehind = new Tuple<BonusCategory, bool>[9]
	{
		new Tuple<BonusCategory, bool>(BonusCategory.PIE, pItem2: true),
		new Tuple<BonusCategory, bool>(BonusCategory.AUTOLOCK_PIE, pItem2: true),
		new Tuple<BonusCategory, bool>(BonusCategory.SPRING, pItem2: true),
		new Tuple<BonusCategory, bool>(BonusCategory.LASAGNA, pItem2: false),
		new Tuple<BonusCategory, bool>(BonusCategory.DIAMOND, pItem2: true),
		new Tuple<BonusCategory, bool>(BonusCategory.UFO, pItem2: false),
		new Tuple<BonusCategory, bool>(BonusCategory.NAP, pItem2: false),
		new Tuple<BonusCategory, bool>(BonusCategory.PARFUME, pItem2: false),
		new Tuple<BonusCategory, bool>(BonusCategory.MAGIC, pItem2: false)
	};

	public BonusCategory m_eItem;

	public int m_iQuantity;

	public BonusAnimation m_pSprite;

	public void Reset()
	{
		if (m_eItem == BonusCategory.UFO)
		{
			Singleton<BonusMgr>.Instance.IsUfoInUse = false;
		}
		m_eItem = BonusCategory.NONE;
		m_iQuantity = 0;
		m_pSprite = null;
	}

	public void Affect(KartBonus kb)
	{
		m_eItem = kb.m_eItem;
		m_iQuantity = kb.m_iQuantity;
		m_pSprite = kb.m_pSprite;
	}

	public static bool IsBehind(BonusCategory _Item)
	{
		Tuple<BonusCategory, bool>[] bonusBehind = BonusBehind;
		foreach (Tuple<BonusCategory, bool> tuple in bonusBehind)
		{
			if (tuple.Item1 == _Item)
			{
				return tuple.Item2;
			}
		}
		return false;
	}
}
