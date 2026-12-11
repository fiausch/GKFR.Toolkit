using System;
using System.Collections;
using System.Collections.Generic;
using Aube;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class KartSelectionNavigation : MonoBehaviour
{
	public delegate void ChangeItemEvent(KartSelectionItem item, MenuHDKartSelection.KartSelectionCarac caracs);

	public delegate Navigation GetNavigation(Selectable[] selectables, int i);

	private enum UNLOCKED_RARITY
	{
		NONE = 0,
		BASE = 1,
		RARE = 2,
		UNIQUE = 4
	}

	[Serializable]
	private class TabArray : EnumArray<MenuHDKartSelection.KARTSELECT_TYPE, Toggle>
	{
	}

	[Serializable]
	private class ListContainerArray : EnumArray<MenuHDKartSelection.KARTSELECT_TYPE, Transform>
	{
	}

	[Serializable]
	private class CharacterOrderArray : EnumArray<ECharacter, int>
	{
	}

	private delegate UnlockableItemSate GetBonusItemState(string name);

	private const int DEFAULT_ACTIVE_INDEX = 0;

	private const int SPECIFIC_ACTIVE_INDEX = 1;

	private const int ITEM_WINDOW_SOLO_WIDTH = 3;

	private const int ITEM_WINDOW_DUO_WIDTH = 1;

	private const int ITEM_WINDOW_MULTI_WIDTH = 3;

	[SerializeField]
	private GameObject m_buttonPrefab;

	[Header("Navigation elements")]
	[SerializeField]
	private TabArray m_tabs;

	[SerializeField]
	private ListContainerArray m_listContainers;

	[SerializeField]
	private ScrollRect m_scrollRect;

	[Header("Items' orders")]
	[Tooltip("Start at 1, the left-most item. Warning: wrong numbers may lead to errors.")]
	[SerializeField]
	private CharacterOrderArray m_characterOrder = new CharacterOrderArray();

	private EnumArray<MenuHDKartSelection.KARTSELECT_TYPE, KartSelectionItem[]> m_items = new EnumArray<MenuHDKartSelection.KARTSELECT_TYPE, KartSelectionItem[]>();

	private EnumArray<MenuHDKartSelection.KARTSELECT_TYPE, KartSelectionItem> m_selectedItems = new EnumArray<MenuHDKartSelection.KARTSELECT_TYPE, KartSelectionItem>();

	private EnumArray<MenuHDKartSelection.KARTSELECT_TYPE, List<KartSelectionItem>> m_activeItems = new EnumArray<MenuHDKartSelection.KARTSELECT_TYPE, List<KartSelectionItem>>();

	private int m_centeredItemIndex = -1;

	private int m_currentWindowWidth = 3;

	private Dictionary<int, UNLOCKED_RARITY> m_hatNameBestUnlockedRarity;

	public ChangeItemEvent ChangeSelectedItem { get; set; }

	public int PlayerId { get; set; } = -1;

	public void InitButtons()
	{
		InstantiateItemsForType(PlayerGameEntities.CharacterList, MenuHDKartSelection.KARTSELECT_TYPE.CHARACTER);
		InstantiateItemsForType(PlayerGameEntities.KartList, MenuHDKartSelection.KARTSELECT_TYPE.KART);
		InstantiateItemsForType(PlayerGameEntities.HatList, MenuHDKartSelection.KARTSELECT_TYPE.HAT);
		InstantiateItemsForType(PlayerGameEntities.KartCustomList, MenuHDKartSelection.KARTSELECT_TYPE.CUSTOM);
		InitButtonsOrder();
		InitNonCommonItems();
	}

	public void InitNavigation(GetNavigation getNavigation)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		Toggle[] rawArray = m_tabs.RawArray;
		for (int i = 0; i < m_tabs.RawArray.Length; i++)
		{
			Toggle obj = rawArray[i];
			Selectable[] selectables = (Selectable[])(object)rawArray;
			((Selectable)obj).navigation = getNavigation(selectables, i);
		}
		InitButtonsNavigation(MenuHDKartSelection.KARTSELECT_TYPE.CHARACTER, getNavigation);
		InitButtonsNavigation(MenuHDKartSelection.KARTSELECT_TYPE.KART, getNavigation);
		InitButtonsNavigation(MenuHDKartSelection.KARTSELECT_TYPE.HAT, getNavigation);
		InitButtonsNavigation(MenuHDKartSelection.KARTSELECT_TYPE.CUSTOM, getNavigation);
	}

	public void Enter()
	{
		if (Singleton<GameConfigurator>.Instance.NbLocalPlayers == 1)
		{
			m_currentWindowWidth = 3;
		}
		else if (Singleton<GameConfigurator>.Instance.NbLocalPlayers == 2)
		{
			m_currentWindowWidth = 1;
		}
		else
		{
			m_currentWindowWidth = 3;
		}
		((UnityEvent<bool>)(object)m_tabs[0].onValueChanged).AddListener((UnityAction<bool>)OnSelectCharacterTab);
		((UnityEvent<bool>)(object)m_tabs[1].onValueChanged).AddListener((UnityAction<bool>)OnSelectKartTab);
		((UnityEvent<bool>)(object)m_tabs[2].onValueChanged).AddListener((UnityAction<bool>)OnSelectHatTab);
		((UnityEvent<bool>)(object)m_tabs[3].onValueChanged).AddListener((UnityAction<bool>)OnSelectCustomTab);
		UpdateUnlockedItems(MenuHDKartSelection.KARTSELECT_TYPE.HAT, PlayerGameEntities.HatList, Singleton<GameSaveManager>.Instance.GetHatState);
		UpdateUnlockedItems(MenuHDKartSelection.KARTSELECT_TYPE.CUSTOM, PlayerGameEntities.KartCustomList, Singleton<GameSaveManager>.Instance.GetCustomState);
		InitActiveItems();
		InitSelection();
		GkEventSystem.Current.SelectTab(m_tabs[0], PlayerId);
		((MonoBehaviour)this).StartCoroutine(DelayedFirstEnter(MenuHDKartSelection.KARTSELECT_TYPE.CHARACTER));
	}

	public void Exit()
	{
		((UnityEvent<bool>)(object)m_tabs[0].onValueChanged).RemoveListener((UnityAction<bool>)OnSelectCharacterTab);
		((UnityEvent<bool>)(object)m_tabs[1].onValueChanged).RemoveListener((UnityAction<bool>)OnSelectCharacterTab);
		((UnityEvent<bool>)(object)m_tabs[2].onValueChanged).RemoveListener((UnityAction<bool>)OnSelectCharacterTab);
		((UnityEvent<bool>)(object)m_tabs[3].onValueChanged).RemoveListener((UnityAction<bool>)OnSelectCharacterTab);
	}

	public void OnChangeSelectedItem(KartSelectionItem item)
	{
		m_selectedItems[(int)item.Type] = item;
		if (item.Type == MenuHDKartSelection.KARTSELECT_TYPE.CHARACTER)
		{
			ECharacter owner = ((CharacterCarac)item.IconCarac).Owner;
			UpdateDefaultHat(owner);
			UpdateSpecificHat(owner);
		}
		else if (item.Type == MenuHDKartSelection.KARTSELECT_TYPE.KART)
		{
			UpdateDefaultCustom(((KartCarac)item.IconCarac).Owner);
		}
		UpdateScrollRect(item, item.Type);
		ChangeSelectedItem(item, GetKartSelectionCarac());
	}

	public MenuHDKartSelection.KartSelectionCarac GetKartSelectionCarac()
	{
		return new MenuHDKartSelection.KartSelectionCarac
		{
			character = GetSelectedCarac<CharacterCarac>(MenuHDKartSelection.KARTSELECT_TYPE.CHARACTER),
			kart = GetSelectedCarac<KartCarac>(MenuHDKartSelection.KARTSELECT_TYPE.KART),
			hat = GetSelectedCarac<BonusCustom>(MenuHDKartSelection.KARTSELECT_TYPE.HAT),
			custom = GetSelectedCarac<KartCustom>(MenuHDKartSelection.KARTSELECT_TYPE.CUSTOM)
		};
	}

	public T GetSelectedCarac<T>(MenuHDKartSelection.KARTSELECT_TYPE type) where T : IconCarac
	{
		KartSelectionItem kartSelectionItem = m_selectedItems[(int)type];
		if ((Object)(object)kartSelectionItem != (Object)null)
		{
			return (T)kartSelectionItem.IconCarac;
		}
		return null;
	}

	private void InstantiateItemsForType<T>(List<T> list, MenuHDKartSelection.KARTSELECT_TYPE type) where T : IconCarac
	{
		KartSelectionItem[] array = (m_items[(int)type] = new KartSelectionItem[list.Count]);
		KartSelectionItem[] array3 = array;
		for (int i = 0; i < list.Count; i++)
		{
			array3[i] = Object.Instantiate<GameObject>(m_buttonPrefab, m_listContainers[(int)type]).GetComponent<KartSelectionItem>();
			array3[i].Init(this, type, list[i]);
		}
	}

	private void InitButtonsOrder()
	{
		m_items[0].SortQuick(CompareCharacters);
		m_items[1].SortQuick(CompareCharacters);
		for (int i = 0; i < m_items[0].Length; i++)
		{
			((Component)m_items[0][i]).transform.SetSiblingIndex(i);
			((Component)m_items[1][i]).transform.SetSiblingIndex(i);
		}
		m_items[2].SortQuick(CompareHats);
		for (int j = 0; j < m_items[2].Length; j++)
		{
			((Component)m_items[2][j]).transform.SetSiblingIndex(j);
		}
		m_items[3].SortQuick(CompareCustoms);
		for (int k = 0; k < m_items[3].Length; k++)
		{
			((Component)m_items[3][k]).transform.SetSiblingIndex(k);
		}
	}

	private int CompareCharacters(KartSelectionItem item1, KartSelectionItem item2)
	{
		ECharacter owner = ((DrivingCarac)item1.IconCarac).Owner;
		ECharacter owner2 = ((DrivingCarac)item2.IconCarac).Owner;
		return m_characterOrder[(int)owner] - m_characterOrder[(int)owner2];
	}

	private int CompareHats(KartSelectionItem item1, KartSelectionItem item2)
	{
		BonusCustom bonusCustom = (BonusCustom)item1.IconCarac;
		BonusCustom bonusCustom2 = (BonusCustom)item2.IconCarac;
		if (bonusCustom.IsDefault() == bonusCustom2.IsDefault())
		{
			if (bonusCustom.IsCommon() == bonusCustom2.IsCommon())
			{
				return m_characterOrder[(int)bonusCustom.Character] - m_characterOrder[(int)bonusCustom2.Character];
			}
			if (!bonusCustom.IsCommon())
			{
				return -1;
			}
			return 1;
		}
		if (bonusCustom.IsDefault())
		{
			return -1;
		}
		return 1;
	}

	private int CompareCustoms(KartSelectionItem item1, KartSelectionItem item2)
	{
		KartCustom kartCustom = (KartCustom)item1.IconCarac;
		KartCustom kartCustom2 = (KartCustom)item2.IconCarac;
		if (kartCustom.IsDefault() == kartCustom2.IsDefault())
		{
			return m_characterOrder[(int)kartCustom.Owner] - m_characterOrder[(int)kartCustom2.Owner];
		}
		if (kartCustom.IsDefault())
		{
			return -1;
		}
		return 1;
	}

	private void InitButtonsNavigation(MenuHDKartSelection.KARTSELECT_TYPE type, GetNavigation getNavigation)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		Selectable[] array = new Selectable[m_items[(int)type].Length];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = (Selectable)(object)m_items[(int)type][i].Button;
		}
		for (int j = 0; j < array.Length; j++)
		{
			array[j].navigation = getNavigation(array, j);
		}
	}

	private void UpdateUnlockedItems<T>(MenuHDKartSelection.KARTSELECT_TYPE type, List<T> bonusItemList, GetBonusItemState getUnlockableState) where T : IconCarac, IBonusItem
	{
		Dictionary<int, UNLOCKED_RARITY> bestUnlockedRarities = GetBestUnlockedRarities(bonusItemList, getUnlockableState);
		if (type == MenuHDKartSelection.KARTSELECT_TYPE.HAT)
		{
			m_hatNameBestUnlockedRarity = bestUnlockedRarities;
		}
		KartSelectionItem[] array = m_items[(int)type];
		for (int i = 0; i < array.Length; i++)
		{
			T val = (T)array[i].IconCarac;
			if (val.IsDefault())
			{
				continue;
			}
			array[i].Rarity = val.IRarity;
			if (bestUnlockedRarities[val.IName] == UNLOCKED_RARITY.NONE)
			{
				if (val.IsCommon())
				{
					array[i].Show(array[i].Rarity == ERarity.Base);
				}
				array[i].ShowRarity(value: false, array[i].Rarity);
				array[i].SetLock(value: true);
			}
			else
			{
				if (val.IsCommon())
				{
					array[i].Show(bestUnlockedRarities[val.IName] == (UNLOCKED_RARITY)array[i].Rarity);
				}
				array[i].ShowRarity(value: true, array[i].Rarity);
				array[i].SetLock(value: false);
			}
		}
	}

	private void InitNonCommonItems()
	{
		KartSelectionItem[] array = m_items[2];
		bool flag = true;
		bool flag2 = true;
		for (int i = 0; i < array.Length; i++)
		{
			BonusCustom bonusCustom = (BonusCustom)array[i].IconCarac;
			if (bonusCustom.IsCommon())
			{
				break;
			}
			array[i].Show(value: false);
			if (bonusCustom.IsDefault())
			{
				array[i].ShowRarity(value: false, array[i].Rarity);
				if (flag)
				{
					array[i].Show(value: true);
					flag = false;
				}
			}
			else if (flag2)
			{
				array[i].Show(value: true);
				flag2 = false;
			}
		}
		array = m_items[3];
		flag = true;
		for (int j = 0; j < array.Length && ((KartCustom)array[j].IconCarac).IsDefault(); j++)
		{
			array[j].Show(value: false);
			if (flag)
			{
				array[j].Show(value: true);
				flag = false;
			}
			array[j].ShowRarity(value: false, array[j].Rarity);
		}
	}

	private void InitSelection()
	{
		m_selectedItems[0] = GetFirstUnlockedItem(MenuHDKartSelection.KARTSELECT_TYPE.CHARACTER);
		m_selectedItems[1] = GetFirstUnlockedItem(MenuHDKartSelection.KARTSELECT_TYPE.KART);
		m_selectedItems[2] = GetFirstUnlockedItem(MenuHDKartSelection.KARTSELECT_TYPE.HAT);
		m_selectedItems[3] = GetFirstUnlockedItem(MenuHDKartSelection.KARTSELECT_TYPE.CUSTOM);
		if (Singleton<GameConfigurator>.Instance.NbLocalPlayers == 1)
		{
			InitSinglePlayerSelection();
		}
		else
		{
			InitMultiPlayerSelection();
		}
	}

	private void InitSinglePlayerSelection()
	{
		Singleton<GameSaveManager>.Instance.GetPlayerConfig(out var character, out var kart, out var custom, out var hat);
		InitPlayerSelection(character, kart, custom, hat);
	}

	private void InitMultiPlayerSelection()
	{
		PlayerConfig playerConfig = Singleton<GameConfigurator>.Instance.GetPlayerConfig(PlayerId);
		InitPlayerSelection(playerConfig.Character, playerConfig.Kart, ((Object)playerConfig.m_oKartCustom).name, ((Object)playerConfig.m_oHat).name);
	}

	private void InitPlayerSelection(ECharacter character, ECharacter kart, string customName, string hatName)
	{
		KartSelectionItem kartSelectionItem = FindItemByCharacter(character, MenuHDKartSelection.KARTSELECT_TYPE.CHARACTER);
		if ((Object)(object)kartSelectionItem != (Object)null && !kartSelectionItem.Locked)
		{
			m_selectedItems[0] = kartSelectionItem;
		}
		kartSelectionItem = FindItemByCharacter(kart, MenuHDKartSelection.KARTSELECT_TYPE.KART);
		if ((Object)(object)kartSelectionItem != (Object)null && !kartSelectionItem.Locked)
		{
			m_selectedItems[1] = kartSelectionItem;
		}
		kartSelectionItem = FindItemByName(customName, MenuHDKartSelection.KARTSELECT_TYPE.CUSTOM);
		if ((Object)(object)kartSelectionItem != (Object)null && !kartSelectionItem.Locked)
		{
			kartSelectionItem = FindBestItemByIName<KartCustom>(kartSelectionItem, MenuHDKartSelection.KARTSELECT_TYPE.CUSTOM);
			if ((Object)(object)kartSelectionItem != (Object)null && !kartSelectionItem.Locked)
			{
				m_selectedItems[3] = kartSelectionItem;
			}
		}
		UpdateSpecificHat(character);
		kartSelectionItem = FindItemByName(hatName, MenuHDKartSelection.KARTSELECT_TYPE.HAT);
		if ((Object)(object)kartSelectionItem != (Object)null && !kartSelectionItem.Locked)
		{
			kartSelectionItem = FindBestItemByIName<BonusCustom>(kartSelectionItem, MenuHDKartSelection.KARTSELECT_TYPE.HAT);
			if ((Object)(object)kartSelectionItem != (Object)null && !kartSelectionItem.Locked)
			{
				m_selectedItems[2] = kartSelectionItem;
			}
		}
	}

	private KartSelectionItem FindItemByCharacter(ECharacter character, MenuHDKartSelection.KARTSELECT_TYPE type)
	{
		KartSelectionItem[] array = m_items[(int)type];
		for (int i = 0; i < array.Length; i++)
		{
			if (character == ((DrivingCarac)array[i].IconCarac).Owner)
			{
				return m_selectedItems[(int)type] = array[i];
			}
		}
		return null;
	}

	private KartSelectionItem FindItemByName(string name, MenuHDKartSelection.KARTSELECT_TYPE type)
	{
		KartSelectionItem[] array = m_items[(int)type];
		for (int i = 0; i < array.Length; i++)
		{
			if (name == ((Object)array[i].IconCarac).name)
			{
				return array[i];
			}
		}
		return null;
	}

	private void InitActiveItems()
	{
		InitActiveItemsForType(MenuHDKartSelection.KARTSELECT_TYPE.CHARACTER);
		InitActiveItemsForType(MenuHDKartSelection.KARTSELECT_TYPE.KART);
		InitActiveItemsForType(MenuHDKartSelection.KARTSELECT_TYPE.HAT);
		InitActiveItemsForType(MenuHDKartSelection.KARTSELECT_TYPE.CUSTOM);
	}

	private void InitActiveItemsForType(MenuHDKartSelection.KARTSELECT_TYPE type)
	{
		KartSelectionItem[] array = m_items[(int)type];
		List<KartSelectionItem> list = (m_activeItems[(int)type] = new List<KartSelectionItem>());
		List<KartSelectionItem> list3 = list;
		int num = 0;
		for (int i = 0; i < array.Length; i++)
		{
			if (((Component)array[i]).gameObject.activeSelf)
			{
				list3.Add(array[i]);
				list3[num].ActiveIndex = num;
				num++;
			}
		}
	}

	private KartSelectionItem FindBestItemByIName<T>(KartSelectionItem item, MenuHDKartSelection.KARTSELECT_TYPE type) where T : IconCarac, IBonusItem
	{
		T val = (T)item.IconCarac;
		if (val.IsDefault())
		{
			return item;
		}
		KartSelectionItem[] array = m_items[(int)type];
		for (int i = 0; i < array.Length; i++)
		{
			if (val.IName == ((T)array[i].IconCarac).IName && ((Component)array[i]).gameObject.activeSelf && !array[i].Locked)
			{
				return array[i];
			}
		}
		return null;
	}

	private Dictionary<int, UNLOCKED_RARITY> GetBestUnlockedRarities<T>(List<T> itemList, GetBonusItemState getUnlockableState) where T : IconCarac, IBonusItem
	{
		Dictionary<int, UNLOCKED_RARITY> dictionary = new Dictionary<int, UNLOCKED_RARITY>();
		for (int i = 0; i < itemList.Count; i++)
		{
			if (!dictionary.ContainsKey(itemList[i].IName))
			{
				dictionary.Add(itemList[i].IName, UNLOCKED_RARITY.NONE);
			}
		}
		for (int j = 0; j < itemList.Count; j++)
		{
			UnlockableItemSate unlockableItemSate = getUnlockableState(((Object)itemList[j]).name);
			if (unlockableItemSate == UnlockableItemSate.NEWUNLOCKED || unlockableItemSate == UnlockableItemSate.UNLOCKED)
			{
				int iRarity = (int)itemList[j].IRarity;
				if (iRarity > (int)dictionary[itemList[j].IName])
				{
					dictionary[itemList[j].IName] = (UNLOCKED_RARITY)iRarity;
				}
			}
		}
		return dictionary;
	}

	private IEnumerator DelayedFirstEnter(MenuHDKartSelection.KARTSELECT_TYPE type)
	{
		((Component)m_scrollRect.content).gameObject.SetActive(false);
		yield return null;
		((Component)m_scrollRect.content).gameObject.SetActive(true);
		UpdateScrollRect(m_selectedItems[(int)type], type);
		GkEventSystem.Current.SelectButton((Selectable)(object)m_selectedItems[(int)type].Button, PlayerId);
	}

	private void UpdateScrollRect(KartSelectionItem item, MenuHDKartSelection.KARTSELECT_TYPE type)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		m_centeredItemIndex = ScrollRectExtensions.GetNewCenteredIndex(item.ActiveIndex, m_centeredItemIndex, m_currentWindowWidth);
		Vector2 localPosition = Vector2.op_Implicit(((Transform)((Component)m_activeItems[(int)type][m_centeredItemIndex]).GetComponent<RectTransform>()).localPosition);
		((Transform)m_scrollRect.content).localPosition = Vector2.op_Implicit(m_scrollRect.GetSnapToPositionToBringChildIntoView(localPosition));
	}

	private void UpdateDefaultHat(ECharacter currentCharacter)
	{
		KartSelectionItem[] array = m_items[2];
		for (int i = 0; i < array.Length; i++)
		{
			BonusCustom bonusCustom = (BonusCustom)array[i].IconCarac;
			if (!bonusCustom.IsDefault())
			{
				continue;
			}
			array[i].Show(value: false);
			if (bonusCustom.Character == currentCharacter)
			{
				array[i].Show(value: true);
				array[i].ActiveIndex = 0;
				m_activeItems[2][0] = array[i];
				if (((BonusCustom)m_selectedItems[2].IconCarac).IsDefault())
				{
					m_selectedItems[2] = array[i];
				}
			}
		}
	}

	private void UpdateSpecificHat(ECharacter currentCharacter)
	{
		KartSelectionItem[] array = m_items[2];
		for (int i = 0; i < array.Length; i++)
		{
			BonusCustom bonusCustom = (BonusCustom)array[i].IconCarac;
			if (!bonusCustom.IsSpecific())
			{
				continue;
			}
			array[i].Show(value: false);
			int num = (int)m_hatNameBestUnlockedRarity[(int)bonusCustom.HatName];
			bool flag = bonusCustom.Rarity == (ERarity)num || (num == 0 && array[i].Locked && bonusCustom.Rarity == ERarity.Base);
			if (!((bonusCustom.Character == currentCharacter) & flag))
			{
				continue;
			}
			array[i].Show(value: true);
			array[i].ActiveIndex = 1;
			m_activeItems[2][1] = array[i];
			if (((BonusCustom)m_selectedItems[2].IconCarac).IsSpecific())
			{
				if (!array[i].Locked)
				{
					m_selectedItems[2] = array[i];
				}
				else
				{
					m_selectedItems[2] = m_activeItems[2][0];
				}
			}
		}
	}

	private void UpdateDefaultCustom(ECharacter currentKart)
	{
		KartSelectionItem[] array = m_items[3];
		for (int i = 0; i < array.Length; i++)
		{
			KartCustom kartCustom = (KartCustom)array[i].IconCarac;
			if (!kartCustom.IsDefault())
			{
				continue;
			}
			array[i].Show(value: false);
			if (kartCustom.Character == currentKart)
			{
				array[i].Show(value: true);
				array[i].ActiveIndex = 0;
				m_activeItems[3][0] = array[i];
				if (((KartCustom)m_selectedItems[3].IconCarac).IsDefault())
				{
					m_selectedItems[3] = array[i];
				}
			}
		}
	}

	private void OnSelectTab(bool value, MenuHDKartSelection.KARTSELECT_TYPE type)
	{
		GameObject gameObject = ((Component)m_listContainers[(int)type]).gameObject;
		gameObject.SetActive(value);
		if (value)
		{
			Canvas.ForceUpdateCanvases();
			UpdateCenteredItemIndex(gameObject, type);
			GkEventSystem.Current.SelectButton((Selectable)(object)m_selectedItems[(int)type].Button, PlayerId);
		}
	}

	private void OnSelectCharacterTab(bool value)
	{
		OnSelectTab(value, MenuHDKartSelection.KARTSELECT_TYPE.CHARACTER);
	}

	private void OnSelectKartTab(bool value)
	{
		OnSelectTab(value, MenuHDKartSelection.KARTSELECT_TYPE.KART);
	}

	private void OnSelectHatTab(bool value)
	{
		OnSelectTab(value, MenuHDKartSelection.KARTSELECT_TYPE.HAT);
	}

	private void OnSelectCustomTab(bool value)
	{
		OnSelectTab(value, MenuHDKartSelection.KARTSELECT_TYPE.CUSTOM);
	}

	private KartSelectionItem GetFirstUnlockedItem(MenuHDKartSelection.KARTSELECT_TYPE type)
	{
		List<KartSelectionItem> list = m_activeItems[(int)type];
		for (int i = 0; i < list.Count; i++)
		{
			if (!list[i].Locked)
			{
				return list[i];
			}
		}
		return null;
	}

	private void UpdateCenteredItemIndex(GameObject content, MenuHDKartSelection.KARTSELECT_TYPE type)
	{
		m_scrollRect.content = content.GetComponent<RectTransform>();
		int currentWindowWidth = m_currentWindowWidth;
		int num = m_activeItems[(int)type].Count - 1 - m_currentWindowWidth;
		m_centeredItemIndex = Mathf.Clamp(m_centeredItemIndex, currentWindowWidth, num);
	}
}
