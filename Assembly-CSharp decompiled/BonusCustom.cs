using System.Collections.Generic;
using UnityEngine;

public class BonusCustom : IconCarac, IBonusItem
{
	public HAT_NAME HatName;

	public BonusCategory Category;

	public EBonusCustomEffect Effect;

	public float Value;

	public ECharacter Character;

	public float MegaValue;

	public ERarity Rarity;

	public ECharacter Owner;

	public List<Template> Transforms = new List<Template>();

	public UnlockableItemSate State;

	public int NbSlots;

	public int IName => (int)HatName;

	public ECharacter ICharacter => Character;

	public ERarity IRarity => Rarity;

	public Template GetTemplate(ECharacter pCharacter)
	{
		foreach (Template transform in Transforms)
		{
			if (transform.Character == pCharacter)
			{
				return transform;
			}
		}
		return null;
	}

	public bool IsSpecific()
	{
		if (!IsCommon())
		{
			return !IsDefault();
		}
		return false;
	}

	public bool IsCommon()
	{
		if (!IsDefault())
		{
			return Character != Owner;
		}
		return false;
	}

	public bool IsDefault()
	{
		return Category == BonusCategory.NONE;
	}

	public ECharacter GetOwner()
	{
		if (!IsDefault())
		{
			return Character;
		}
		return ECharacter.NONE;
	}

	public static int Compare(BonusCustom oItem1, BonusCustom oItem2)
	{
		int num = IconCarac.CompareNameDefault(oItem1, oItem2);
		if (num == 0)
		{
			num = CompareStateHidden(oItem1, oItem2);
			if (num == 0)
			{
				num = CompareRarity(oItem1, oItem2);
				if (num == 0)
				{
					num = CompareState(oItem1, oItem2);
					if (num == 0)
					{
						num = CompareUnique(oItem1, oItem2);
						if (num == 0)
						{
							num = IconCarac.CompareName(oItem1, oItem2);
						}
					}
				}
			}
		}
		return num;
	}

	private static int CompareRarity(BonusCustom oItem1, BonusCustom oItem2)
	{
		return oItem1.Rarity - oItem2.Rarity;
	}

	private static int CompareUnique(BonusCustom oItem1, BonusCustom oItem2)
	{
		bool flag = oItem2.Owner != ECharacter.NONE;
		if (oItem1.Owner != ECharacter.NONE)
		{
			if (flag)
			{
				return 0;
			}
			return -1;
		}
		if (flag)
		{
			return 1;
		}
		return 0;
	}

	private static int CompareState(BonusCustom oItem1, BonusCustom oItem2)
	{
		GameSaveManager instance = Singleton<GameSaveManager>.Instance;
		return IconCarac.SuppressNewState(instance.GetHatState(((Object)oItem2).name)) - IconCarac.SuppressNewState(instance.GetHatState(((Object)oItem1).name));
	}

	private static int CompareStateHidden(BonusCustom oItem1, BonusCustom oItem2)
	{
		GameSaveManager instance = Singleton<GameSaveManager>.Instance;
		bool flag = instance.GetHatState(((Object)oItem2).name) == UnlockableItemSate.HIDDEN;
		if (instance.GetHatState(((Object)oItem1).name) == UnlockableItemSate.HIDDEN)
		{
			if (flag)
			{
				return 0;
			}
			return 1;
		}
		if (flag)
		{
			return -1;
		}
		return 0;
	}

	private void Awake()
	{
		CaracRenderer = ((Component)((Component)this).transform.GetChild(0)).GetComponent<Renderer>();
	}
}
