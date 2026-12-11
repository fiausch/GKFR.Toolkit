using System;
using Aube;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class KartSelectionHatBonus : MonoBehaviour
{
	[Serializable]
	private class RarityImages : EnumArray<ERarity, Image>
	{
	}

	[Serializable]
	private class RarityTexts : EnumArray<ERarity, TextMeshProUGUI>
	{
	}

	[SerializeField]
	private TextMeshProUGUI m_bonusDescription;

	[SerializeField]
	private RarityImages m_rarityImages;

	[SerializeField]
	private RarityTexts m_rarityTexts;

	[Header("Bonus item image")]
	[SerializeField]
	private GameObject m_itemImageRoot;

	[SerializeField]
	private Image m_itemImage;

	public void OnChangeSelectedItem(KartSelectionItem item, MenuHDKartSelection.KartSelectionCarac selectionCaracs)
	{
		BonusCustom bonusCustom = item.IconCarac as BonusCustom;
		bool flag = (Object)(object)bonusCustom != (Object)null && !bonusCustom.IsDefault();
		((Component)this).gameObject.SetActive(flag);
		m_itemImageRoot.SetActive(flag);
		if (flag)
		{
			UpdateBonusInfos(bonusCustom, selectionCaracs);
		}
	}

	private void UpdateBonusInfos(BonusCustom hat, MenuHDKartSelection.KartSelectionCarac caracs)
	{
		PlayerGameEntities.HatGroup hatGroup = PlayerGameEntities.HatGroups[(int)hat.HatName];
		((TMP_Text)m_bonusDescription).text = GetBonusDescription(hat.Category, hat.Effect);
		m_itemImage.sprite = GetBonusSprite(hat.Category);
		int rarityValue = GkUtils.GetRarityValue(hat.Rarity);
		for (int i = 0; i < m_rarityImages.Length; i++)
		{
			((Component)m_rarityImages[i]).gameObject.SetActive(MenuHDKartSelection.Garage || rarityValue == i);
			BonusCustom hat2 = hatGroup[GkUtils.GetRarityEnum(i)];
			float hatBonusValue = GkUtils.GetHatBonusValue(caracs.character, caracs.kart, hat2, caracs.custom);
			string text = ((hatBonusValue > 0f) ? "+" : "");
			text += hatBonusValue;
			if (hat.Effect != EBonusCustomEffect.QUANTITY && hat.Effect != EBonusCustomEffect.STICK)
			{
				text += "%";
			}
			((TMP_Text)m_rarityTexts[i]).text = text;
		}
	}

	private string GetBonusDescription(BonusCategory category, EBonusCustomEffect effect)
	{
		Localization instance = Localization.instance;
		switch (effect)
		{
		case EBonusCustomEffect.QUANTITY:
			return instance.Get("MENU_KART_SELECTION_HAT_BONUS_QUANTITY");
		case EBonusCustomEffect.HEIGHT:
			return instance.Get("MENU_KART_SELECTION_HAT_BONUS_HEIGHT");
		case EBonusCustomEffect.SPEED:
			return instance.Get("MENU_KART_SELECTION_HAT_BONUS_SPEED");
		case EBonusCustomEffect.DURATION:
			if (category == BonusCategory.LASAGNA || category == BonusCategory.PARFUME)
			{
				return instance.Get("MENU_KART_SELECTION_HAT_BONUS_DURATION_BONUS");
			}
			return instance.Get("MENU_KART_SELECTION_HAT_BONUS_DURATION_ATTACK");
		default:
			return "UNKNOWN_EFFECT";
		}
	}

	private Sprite GetBonusSprite(BonusCategory category)
	{
		return category switch
		{
			BonusCategory.LASAGNA => UISprites.TutoBonusIcons[0], 
			BonusCategory.PARFUME => UISprites.TutoBonusIcons[1], 
			BonusCategory.SPRING => UISprites.TutoBonusIcons[2], 
			BonusCategory.PIE => UISprites.TutoBonusIcons[4], 
			BonusCategory.AUTOLOCK_PIE => UISprites.TutoBonusIcons[6], 
			BonusCategory.DIAMOND => UISprites.TutoBonusIcons[9], 
			BonusCategory.NAP => UISprites.TutoBonusIcons[10], 
			BonusCategory.UFO => UISprites.TutoBonusIcons[11], 
			BonusCategory.MAGIC => UISprites.TutoBonusIcons[7], 
			_ => (Sprite)null, 
		};
	}
}
