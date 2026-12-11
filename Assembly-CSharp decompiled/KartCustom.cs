using UnityEngine;

public class KartCustom : DrivingCarac, IBonusItem
{
	public KART_CUSTOM_NAME CustomName;

	public ERarity Rarity;

	public ECharacter Character;

	public UnlockableItemSate State;

	[SerializeField]
	private Renderer m_renderer;

	public int IName => (int)CustomName;

	public ECharacter ICharacter => Character;

	public ERarity IRarity => Rarity;

	public override Renderer CaracRenderer => m_renderer;

	public override void Start()
	{
		base.Start();
	}

	public bool IsCommon()
	{
		return !IsDefault();
	}

	public bool IsDefault()
	{
		return Character != ECharacter.NONE;
	}

	public ECharacter GetOwner()
	{
		if (!IsDefault())
		{
			return Owner;
		}
		return ECharacter.NONE;
	}

	public static int Compare(KartCustom oItem1, KartCustom oItem2)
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
						num = IconCarac.CompareName(oItem1, oItem2);
					}
				}
			}
		}
		return num;
	}

	private static int CompareRarity(KartCustom oItem1, KartCustom oItem2)
	{
		return oItem1.Rarity - oItem2.Rarity;
	}

	private static int CompareState(KartCustom oItem1, KartCustom oItem2)
	{
		GameSaveManager instance = Singleton<GameSaveManager>.Instance;
		return IconCarac.SuppressNewState(instance.GetCustomState(((Object)oItem2).name)) - IconCarac.SuppressNewState(instance.GetCustomState(((Object)oItem1).name));
	}

	private static int CompareStateHidden(KartCustom oItem1, KartCustom oItem2)
	{
		GameSaveManager instance = Singleton<GameSaveManager>.Instance;
		bool flag = instance.GetCustomState(((Object)oItem2).name) == UnlockableItemSate.HIDDEN;
		if (instance.GetCustomState(((Object)oItem1).name) == UnlockableItemSate.HIDDEN)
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
}
