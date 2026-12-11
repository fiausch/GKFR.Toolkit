using UnityEngine;
using UnityEngine.Serialization;

public class IconCarac : MonoBehaviour
{
	[SerializeField]
	[FormerlySerializedAs("m_TitleTextId")]
	protected string m_titleTextId;

	[SerializeField]
	[FormerlySerializedAs("m_InfoTextId")]
	protected string m_infoTextId;

	[SerializeField]
	[FormerlySerializedAs("m_sSpriteName")]
	protected string m_spriteName;

	[SerializeField]
	protected Sprite m_sprite;

	public string TitleTextId => m_titleTextId;

	public string InfoTextId => m_infoTextId;

	public Sprite SpriteIcon => m_sprite;

	public virtual Renderer CaracRenderer { get; protected set; }

	public string SpriteName
	{
		get
		{
			return m_spriteName;
		}
		set
		{
			if (string.IsNullOrEmpty(value))
			{
				if (!string.IsNullOrEmpty(m_spriteName))
				{
					m_spriteName = "";
				}
			}
			else if (m_spriteName != value)
			{
				m_spriteName = value;
			}
		}
	}

	public static int CompareNameDefault(IconCarac oItem1, IconCarac oItem2)
	{
		bool flag = ((Object)oItem2).name.Contains("_Def");
		if (((Object)oItem1).name.Contains("_Def"))
		{
			if (flag)
			{
				return CompareName(oItem1, oItem2);
			}
			return -1;
		}
		if (flag)
		{
			return 1;
		}
		return 0;
	}

	public static int CompareName(IconCarac oItem1, IconCarac oItem2)
	{
		return ((Object)oItem1).name.CompareTo(((Object)oItem2).name);
	}

	public static UnlockableItemSate SuppressNewState(UnlockableItemSate eState)
	{
		return eState switch
		{
			UnlockableItemSate.NEWLOCKED => UnlockableItemSate.LOCKED, 
			UnlockableItemSate.NEWUNLOCKED => UnlockableItemSate.UNLOCKED, 
			_ => eState, 
		};
	}
}
