using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class KartSelectionItem : MonoBehaviour
{
	[SerializeField]
	private Image m_itemImage;

	[SerializeField]
	private Image m_rarityImage;

	[SerializeField]
	private Image m_characterImage;

	private KartSelectionNavigation m_navigation;

	private MenuHDKartSelection.KARTSELECT_TYPE m_type;

	private Animator m_anim;

	public int ActiveIndex { get; set; } = -1;

	public MenuHDKartSelection.KARTSELECT_TYPE Type => m_type;

	public BetterButton Button { get; private set; }

	public Image ItemImage => m_itemImage;

	public Image RarityImage => m_rarityImage;

	public IconCarac IconCarac { get; private set; }

	public ERarity Rarity { get; set; } = ERarity.Base;

	public bool Locked { get; private set; }

	public void Init(KartSelectionNavigation navigation, MenuHDKartSelection.KARTSELECT_TYPE type, IconCarac iconCarac)
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected Obj, but got Unknown
		m_navigation = navigation;
		m_type = type;
		IconCarac = iconCarac;
		ItemImage.sprite = iconCarac.SpriteIcon;
		Button = ((Component)this).GetComponent<BetterButton>();
		m_anim = ((Component)this).GetComponent<Animator>();
		InitSpecificHat();
		((UnityEvent)Button.SelectAction).AddListener((UnityAction)OnSelectItem);
	}

	public void SetLock(bool value)
	{
		Locked = value;
		((Selectable)Button).interactable = MenuHDKartSelection.Garage || !value;
	}

	public void Show(bool value)
	{
		((Component)this).gameObject.SetActive(value);
	}

	public void ShowRarity(bool value, ERarity rarity)
	{
		if (m_type == MenuHDKartSelection.KARTSELECT_TYPE.HAT)
		{
			m_rarityImage.sprite = UISprites.HatRarityIcons[GkUtils.GetRarityValue(rarity)];
		}
		else if (m_type == MenuHDKartSelection.KARTSELECT_TYPE.CUSTOM)
		{
			m_rarityImage.sprite = UISprites.CustomRarityIcons[GkUtils.GetRarityValue(rarity)];
		}
		((Component)m_rarityImage).gameObject.SetActive(value);
	}

	private void OnEnable()
	{
		m_anim.SetBool("Locked", Locked);
	}

	private void OnSelectItem()
	{
		m_navigation.OnChangeSelectedItem(this);
	}

	private void InitSpecificHat()
	{
		if (m_type == MenuHDKartSelection.KARTSELECT_TYPE.HAT)
		{
			BonusCustom bonusCustom = (BonusCustom)IconCarac;
			if (bonusCustom.IsSpecific())
			{
				((Component)m_characterImage).gameObject.SetActive(true);
				m_characterImage.sprite = UISprites.CharactersFaces[(int)bonusCustom.Character];
			}
		}
	}
}
