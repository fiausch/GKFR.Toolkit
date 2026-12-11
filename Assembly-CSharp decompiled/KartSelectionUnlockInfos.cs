using System;
using Aube;
using Aube.Relays;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class KartSelectionUnlockInfos : MonoBehaviour
{
	public enum RARITY
	{
		BRONZE,
		SILVER,
		GOLD
	}

	[Serializable]
	private class RarityTabAnims : EnumArray<RARITY, Animator>
	{
	}

	[Serializable]
	private class RarityImages : EnumArray<RARITY, Image>
	{
	}

	[Serializable]
	private class RaritySprites : EnumArray<RARITY, Sprite>
	{
	}

	private const string TAB_ON = "SelectionTabs_on";

	private const int NB_RARITY = 3;

	[SerializeField]
	private TextMeshProUGUI m_unlockTitle;

	[SerializeField]
	private Image m_unlockIcon;

	[SerializeField]
	private Sprite m_lockSprite;

	[Header("Rarity infos")]
	[SerializeField]
	private Image m_rarityBannerImage;

	[SerializeField]
	private TextMeshProUGUI m_rarityTitle;

	[Header("Unlock infos")]
	[SerializeField]
	private TextMeshProUGUI m_raceOrGrandPrixToUnlock;

	[SerializeField]
	private TextMeshProUGUI m_gameMode1ToUnlock;

	[SerializeField]
	private TextMeshProUGUI m_goal1ToUnlock;

	[SerializeField]
	private TextMeshProUGUI m_orSeparator;

	[SerializeField]
	private TextMeshProUGUI m_gameMode2ToUnlock;

	[SerializeField]
	private TextMeshProUGUI m_goal2ToUnlock;

	[Header("Tabs")]
	[SerializeField]
	private RarityTabAnims m_rarityTabAnims;

	[SerializeField]
	private RarityImages m_rarityIcons;

	[SerializeField]
	private RaritySprites m_hatRaritySprites;

	[SerializeField]
	private RaritySprites m_customRaritySprites;

	private KartSelectionItem m_currentItem;

	private RARITY m_selectedHatRarity;

	private RARITY m_selectedCustomRarity;

	private HAT_NAME m_currentHat;

	private KART_CUSTOM_NAME m_currentCustom;

	private Relay m_onChangeRarityRelay = new Relay();

	public RARITY SelectedCustomRarity => m_selectedCustomRarity;

	public void OnChangeSelectedItem(KartSelectionItem item)
	{
		if (!MenuHDKartSelection.Garage)
		{
			return;
		}
		KartSelectionItem currentItem = m_currentItem;
		m_currentItem = item;
		if (m_currentItem.Type == MenuHDKartSelection.KARTSELECT_TYPE.HAT)
		{
			m_currentHat = ((BonusCustom)item.IconCarac).HatName;
		}
		else if (m_currentItem.Type == MenuHDKartSelection.KARTSELECT_TYPE.CUSTOM)
		{
			m_currentCustom = ((KartCustom)item.IconCarac).CustomName;
		}
		bool flag = HasUnlockInfos();
		((Component)this).gameObject.SetActive(flag);
		if (!flag)
		{
			return;
		}
		if (m_currentItem.Type == MenuHDKartSelection.KARTSELECT_TYPE.HAT)
		{
			ChangeRarityIcons(m_hatRaritySprites);
		}
		else if (m_currentItem.Type == MenuHDKartSelection.KARTSELECT_TYPE.CUSTOM)
		{
			ChangeRarityIcons(m_customRaritySprites);
		}
		if ((Object)(object)currentItem != (Object)null && currentItem.Type != m_currentItem.Type)
		{
			if (m_currentItem.Type == MenuHDKartSelection.KARTSELECT_TYPE.HAT)
			{
				ChangeRarity(m_selectedHatRarity);
			}
			else if (m_currentItem.Type == MenuHDKartSelection.KARTSELECT_TYPE.CUSTOM)
			{
				ChangeRarity(m_selectedCustomRarity);
			}
		}
		else if (m_currentItem.Type == MenuHDKartSelection.KARTSELECT_TYPE.HAT)
		{
			UpdateUnlockInfos(m_selectedHatRarity);
		}
		else if (m_currentItem.Type == MenuHDKartSelection.KARTSELECT_TYPE.CUSTOM)
		{
			UpdateUnlockInfos(m_selectedCustomRarity);
		}
		SetUnlockIcon(m_currentItem);
	}

	public void Enter()
	{
		((Component)this).gameObject.SetActive(false);
		if (MenuHDKartSelection.Garage)
		{
			((TMP_Text)m_unlockTitle).text = Localization.instance.Get("MENU_KARTSELECT_UNLOCK_INFOS_TITLE");
			GkInputModule instance = GkInputModule.Instance;
			instance.PrimaryMove = (GkInputModule.MoveEvent)Delegate.Combine(instance.PrimaryMove, new GkInputModule.MoveEvent(OnPrimaryMove));
		}
	}

	public void Exit()
	{
		if (MenuHDKartSelection.Garage)
		{
			GkInputModule instance = GkInputModule.Instance;
			instance.PrimaryMove = (GkInputModule.MoveEvent)Delegate.Remove(instance.PrimaryMove, new GkInputModule.MoveEvent(OnPrimaryMove));
		}
	}

	public void RegisterOnChangeRelay(Action callback, bool register)
	{
		m_onChangeRarityRelay.RegisterListener(callback, register);
	}

	private void OnEnable()
	{
		if ((Object)(object)m_currentItem != (Object)null)
		{
			int a_index = (int)((m_currentItem.Type == MenuHDKartSelection.KARTSELECT_TYPE.HAT) ? m_selectedHatRarity : m_selectedCustomRarity);
			m_rarityTabAnims[a_index].SetBool("SelectionTabs_on", true);
		}
	}

	private void OnPrimaryMove(int playerId, AxisEventData axisEventData)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Invalid comparison between Unknown and I4
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Invalid comparison between Unknown and I4
		if (playerId != 0 || !((Component)this).gameObject.activeSelf)
		{
			return;
		}
		MoveDirection moveDir = axisEventData.moveDir;
		if ((int)moveDir != 1)
		{
			if ((int)moveDir == 3)
			{
				ChangeRarity(-1);
			}
		}
		else
		{
			ChangeRarity(1);
		}
	}

	private void ChangeRarity(RARITY newRarity)
	{
		if (m_currentItem.Type == MenuHDKartSelection.KARTSELECT_TYPE.HAT)
		{
			ChangeRarity(newRarity - m_selectedHatRarity);
		}
		else
		{
			ChangeRarity(newRarity - m_selectedCustomRarity);
		}
	}

	private void ChangeRarity(int offset)
	{
		if (m_currentItem.Type == MenuHDKartSelection.KARTSELECT_TYPE.HAT)
		{
			ChangeSelectedRarity(ref m_selectedHatRarity, offset);
			UpdateUnlockInfos(m_selectedHatRarity);
		}
		else
		{
			ChangeSelectedRarity(ref m_selectedCustomRarity, offset);
			UpdateUnlockInfos(m_selectedCustomRarity);
		}
		SetUnlockIcon(m_currentItem);
		m_onChangeRarityRelay.Dispatch();
	}

	private void ChangeSelectedRarity(ref RARITY currentRarity, int offset)
	{
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		foreach (RARITY value in Enum.GetValues(typeof(RARITY)))
		{
			m_rarityTabAnims[(int)value].SetBool("SelectionTabs_on", false);
		}
		currentRarity = GetNewRarity(currentRarity, offset);
		m_rarityTabAnims[(int)currentRarity].SetBool("SelectionTabs_on", true);
		((TMP_Text)m_rarityTitle).text = GetTimeTrialMedalName(currentRarity);
		((Graphic)m_rarityBannerImage).color = GetBannerColor(currentRarity);
	}

	private RARITY GetNewRarity(RARITY currentRarity, int offset)
	{
		int num = (int)(currentRarity + offset);
		if (num < 0)
		{
			num += 3;
		}
		return (RARITY)(num % 3);
	}

	private void UpdateUnlockInfos(RARITY currentRarity)
	{
		UpdateUnlockTextsLocalization(currentRarity);
		UpdateUnlockTextsStates();
	}

	private bool HasUnlockInfos()
	{
		if (m_currentItem.Type == MenuHDKartSelection.KARTSELECT_TYPE.HAT || m_currentItem.Type == MenuHDKartSelection.KARTSELECT_TYPE.CUSTOM)
		{
			return !((IBonusItem)m_currentItem.IconCarac).IsDefault();
		}
		return false;
	}

	private RewardManager.HatRewards FindHatRewards(HAT_NAME hatName)
	{
		for (int i = 0; i < RewardManager.HatsRewards.Count; i++)
		{
			if (RewardManager.HatsRewards[i].HatName == hatName)
			{
				return RewardManager.HatsRewards[i];
			}
		}
		return default;
	}

	private RewardManager.CustomRewards FindCustomRewards(KART_CUSTOM_NAME customName)
	{
		for (int i = 0; i < RewardManager.RewardsCustom.Count; i++)
		{
			for (int j = 0; j < RewardManager.RewardsCustom[i].CustomName.Count; j++)
			{
				if (RewardManager.RewardsCustom[i].CustomName[j] == customName)
				{
					return RewardManager.RewardsCustom[i];
				}
			}
		}
		return default;
	}

	private void UpdateUnlockTextsLocalization(RARITY currentRarity)
	{
		Localization instance = Localization.instance;
		if (m_currentItem.Type == MenuHDKartSelection.KARTSELECT_TYPE.HAT)
		{
			RewardManager.HatRewards hatRewards = FindHatRewards(m_currentHat);
			((TMP_Text)m_raceOrGrandPrixToUnlock).text = instance.Get("TRACK_NAME_" + hatRewards.Track);
			((TMP_Text)m_gameMode1ToUnlock).text = instance.Get("GAMEMODE_TIME_TRIAL");
			((TMP_Text)m_goal1ToUnlock).text = string.Format(instance.Get("MENU_GARAGE_UNLOCK_TIME_TRIAL"), GetTimeTrialMedalName(currentRarity));
			((TMP_Text)m_orSeparator).text = instance.Get("MENU_GARAGE_UNLOCK_OR");
			((TMP_Text)m_gameMode2ToUnlock).text = instance.Get("GAMEMODE_SINGLE_RACE");
			((TMP_Text)m_goal2ToUnlock).text = string.Format(instance.Get("MENU_GARAGE_UNLOCK_SINGLE_RACE"), GetDifficultyName(currentRarity));
		}
		else if (m_currentItem.Type == MenuHDKartSelection.KARTSELECT_TYPE.CUSTOM)
		{
			RewardManager.CustomRewards customRewards = FindCustomRewards(m_currentCustom);
			string text = Localization.instance.Get("CHAMPIONSHIP_NAME_" + (customRewards.Cup + 1));
			((TMP_Text)m_raceOrGrandPrixToUnlock).text = text;
			((TMP_Text)m_gameMode1ToUnlock).text = instance.Get("GAMEMODE_GRAND_PRIX");
			((TMP_Text)m_goal1ToUnlock).text = string.Format(instance.Get("MENU_GARAGE_UNLOCK_GRAND_PRIX"), GetDifficultyName(currentRarity));
		}
	}

	private void UpdateUnlockTextsStates()
	{
		bool active = m_currentItem.Type == MenuHDKartSelection.KARTSELECT_TYPE.HAT;
		((Component)m_orSeparator).gameObject.SetActive(active);
		((Component)m_gameMode2ToUnlock).gameObject.SetActive(active);
		((Component)m_goal2ToUnlock).gameObject.SetActive(active);
	}

	private string GetTimeTrialMedalName(RARITY rarity)
	{
		return rarity switch
		{
			RARITY.BRONZE => Localization.instance.Get("HUD_ENDTIMETRIAL_MEDAL1"), 
			RARITY.SILVER => Localization.instance.Get("HUD_ENDTIMETRIAL_MEDAL2"), 
			RARITY.GOLD => Localization.instance.Get("HUD_ENDTIMETRIAL_MEDAL3"), 
			_ => "", 
		};
	}

	private string GetDifficultyName(RARITY rarity)
	{
		return rarity switch
		{
			RARITY.BRONZE => Localization.instance.Get("MENU_DIFFICULTY_EASY"), 
			RARITY.SILVER => Localization.instance.Get("MENU_DIFFICULTY_NORMAL"), 
			RARITY.GOLD => Localization.instance.Get("MENU_DIFFICULTY_HARD"), 
			_ => "", 
		};
	}

	private Color GetBannerColor(RARITY rarity)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		return rarity switch
		{
			RARITY.BRONZE => UIColors.Bronze, 
			RARITY.SILVER => UIColors.Silver, 
			RARITY.GOLD => UIColors.Gold, 
			_ => Color.white, 
		};
	}

	private void ChangeRarityIcons(RaritySprites sprites)
	{
		foreach (RARITY value in Enum.GetValues(typeof(RARITY)))
		{
			m_rarityIcons[(int)value].sprite = sprites[(int)value];
		}
	}

	private void SetUnlockIcon(KartSelectionItem item)
	{
		RARITY rARITY;
		UnlockableItemSate unlockableItemSate;
		if (item.Type == MenuHDKartSelection.KARTSELECT_TYPE.HAT)
		{
			rARITY = m_selectedHatRarity;
			BonusCustom bonusCustom = PlayerGameEntities.HatGroups[(int)((BonusCustom)item.IconCarac).HatName][GkUtils.GetRarityEnum((int)rARITY)];
			unlockableItemSate = Singleton<GameSaveManager>.Instance.GetHatState(((Object)bonusCustom).name);
		}
		else
		{
			rARITY = m_selectedCustomRarity;
			KartCustom kartCustom = PlayerGameEntities.CustomGroups[(int)((KartCustom)item.IconCarac).CustomName][GkUtils.GetRarityEnum((int)rARITY)];
			unlockableItemSate = Singleton<GameSaveManager>.Instance.GetCustomState(((Object)kartCustom).name);
		}
		if (unlockableItemSate == UnlockableItemSate.HIDDEN || unlockableItemSate == UnlockableItemSate.LOCKED || unlockableItemSate == UnlockableItemSate.NEWLOCKED)
		{
			m_unlockIcon.sprite = m_lockSprite;
			return;
		}
		RaritySprites raritySprites = ((item.Type == MenuHDKartSelection.KARTSELECT_TYPE.HAT) ? m_hatRaritySprites : m_customRaritySprites);
		m_unlockIcon.sprite = raritySprites[(int)rARITY];
	}
}
