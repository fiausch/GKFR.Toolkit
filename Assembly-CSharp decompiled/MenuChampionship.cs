using System.Collections.Generic;
using UnityEngine;

public class MenuChampionship : AbstractMenu
{
	public List<GameObject> ChampionshipData = new List<GameObject>();

	public GameObject DifficultyButton50;

	public GameObject DifficultyButton100;

	public GameObject DifficultyButton150;

	private List<ChampionShipData> ChampionshipDataComp = new List<ChampionShipData>();

	private bool m_bNeedToInit;

	public List<ChampionshipButton> Championship = new List<ChampionshipButton>();

	public int Price;

	public override void OnEnter()
	{
		base.OnEnter();
		m_bNeedToInit = true;
		ChampionshipDataComp.Clear();
		foreach (GameObject championshipDatum in ChampionshipData)
		{
			ChampionshipDataComp.Add(championshipDatum.GetComponent<ChampionShipData>());
		}
	}

	public void LateUpdate()
	{
		if (!m_bNeedToInit)
		{
			return;
		}
		m_bNeedToInit = false;
		foreach (ChampionshipButton item in Championship)
		{
			((Component)item.Reward).gameObject.SetActive(false);
		}
		if (Singleton<GameConfigurator>.Instance.GameModeType == E_GameModeType.TIME_TRIAL)
		{
			if (Object.op_Implicit((Object)(object)DifficultyButton50))
			{
				DifficultyButton50.SetActive(false);
			}
			if (Object.op_Implicit((Object)(object)DifficultyButton100))
			{
				DifficultyButton100.SetActive(false);
			}
			if (Object.op_Implicit((Object)(object)DifficultyButton150))
			{
				DifficultyButton150.GetComponentInChildren<UICheckbox>().isChecked = true;
			}
			Singleton<GameConfigurator>.Instance.Difficulty = Difficulty.HARD;
		}
		else
		{
			if (Object.op_Implicit((Object)(object)DifficultyButton50))
			{
				DifficultyButton50.SetActive(true);
			}
			if (Object.op_Implicit((Object)(object)DifficultyButton100))
			{
				DifficultyButton100.SetActive(true);
			}
			if (Singleton<GameConfigurator>.Instance != null)
			{
				switch (Singleton<GameConfigurator>.Instance.Difficulty)
				{
				case Difficulty.EASY:
					if (Object.op_Implicit((Object)(object)DifficultyButton50))
					{
						DifficultyButton50.GetComponentInChildren<UICheckbox>().isChecked = true;
					}
					break;
				case Difficulty.NORMAL:
					if (Object.op_Implicit((Object)(object)DifficultyButton100))
					{
						DifficultyButton100.GetComponentInChildren<UICheckbox>().isChecked = true;
					}
					break;
				case Difficulty.HARD:
					if (Object.op_Implicit((Object)(object)DifficultyButton150))
					{
						DifficultyButton150.GetComponentInChildren<UICheckbox>().isChecked = true;
					}
					break;
				}
			}
			else
			{
				if (Object.op_Implicit((Object)(object)DifficultyButton100))
				{
					DifficultyButton100.GetComponentInChildren<UICheckbox>().isChecked = true;
				}
				Singleton<GameConfigurator>.Instance.Difficulty = Difficulty.NORMAL;
			}
		}
		RefreshChampionship();
	}

	public void RefreshChampionship()
	{
		int num = 0;
		if (!Singleton<GameSaveManager>.Instance.GetIsPremium())
		{
			return;
		}
		foreach (ChampionshipButton item in Championship)
		{
			if (Singleton<GameConfigurator>.Instance.GameModeType == E_GameModeType.CHAMPIONSHIP)
			{
				int rank = Singleton<GameSaveManager>.Instance.GetRank(((Object)ChampionshipData[num]).name, Singleton<GameConfigurator>.Instance.Difficulty);
				if (rank >= 0 && rank < 3)
				{
					((Component)item.Reward).gameObject.SetActive(true);
					item.Reward.ChangeTexture(rank);
				}
				else
				{
					((Component)item.Reward).gameObject.SetActive(false);
				}
			}
			UnlockableItemSate unlockableItemSate;
			if (Singleton<GameConfigurator>.Instance.GameModeType != E_GameModeType.TIME_TRIAL)
			{
				unlockableItemSate = ((Singleton<GameConfigurator>.Instance.ChampionshipPass == null || !((Object)(object)Singleton<GameConfigurator>.Instance.ChampionshipPass.ChampionshipSelectionned == (Object)(object)ChampionshipDataComp[num]) || Singleton<GameConfigurator>.Instance.ChampionshipPass.State == EChampionshipPassState.None || Singleton<GameConfigurator>.Instance.ChampionshipPass.Difficulty != Singleton<GameConfigurator>.Instance.Difficulty) ? Singleton<GameSaveManager>.Instance.GetChampionShipState(((Object)ChampionshipData[num]).name, Singleton<GameConfigurator>.Instance.Difficulty) : UnlockableItemSate.UNLOCKED);
			}
			else if (Singleton<GameConfigurator>.Instance.ChampionshipPass != null && (Object)(object)Singleton<GameConfigurator>.Instance.ChampionshipPass.ChampionshipSelectionned == (Object)(object)ChampionshipDataComp[num] && Singleton<GameConfigurator>.Instance.ChampionshipPass.State != EChampionshipPassState.None)
			{
				unlockableItemSate = UnlockableItemSate.UNLOCKED;
			}
			else
			{
				UnlockableItemSate championShipState = Singleton<GameSaveManager>.Instance.GetChampionShipState(((Object)ChampionshipData[num]).name, Difficulty.EASY);
				UnlockableItemSate championShipState2 = Singleton<GameSaveManager>.Instance.GetChampionShipState(((Object)ChampionshipData[num]).name, Difficulty.NORMAL);
				UnlockableItemSate championShipState3 = Singleton<GameSaveManager>.Instance.GetChampionShipState(((Object)ChampionshipData[num]).name, Difficulty.HARD);
				unlockableItemSate = ((championShipState2 > championShipState3) ? championShipState2 : championShipState3);
				unlockableItemSate = ((championShipState > unlockableItemSate) ? championShipState : unlockableItemSate);
			}
			switch (unlockableItemSate)
			{
			case UnlockableItemSate.NEWUNLOCKED:
			case UnlockableItemSate.UNLOCKED:
				item.ButtonChampionship.gameObject.SetActive(true);
				item.ButtonPass.gameObject.SetActive(false);
				((Collider)item.Collider).enabled = true;
				if (Object.op_Implicit((Object)(object)item.Hidden))
				{
					item.Hidden.SetActive(false);
				}
				break;
			case UnlockableItemSate.NEWLOCKED:
			case UnlockableItemSate.LOCKED:
				item.ButtonChampionship.gameObject.SetActive(true);
				item.ButtonPass.gameObject.SetActive(true);
				item.ButtonPassLabel.text = string.Format(Localization.instance.Get("MENU_BT_PASS"), Price);
				((Collider)item.Collider).enabled = false;
				if (Object.op_Implicit((Object)(object)item.Hidden))
				{
					item.Hidden.SetActive(false);
				}
				break;
			default:
				item.ButtonChampionship.gameObject.SetActive(false);
				item.ButtonPass.gameObject.SetActive(false);
				if (Object.op_Implicit((Object)(object)item.Hidden))
				{
					item.Hidden.SetActive(true);
				}
				break;
			}
			num++;
		}
	}

	public void OnSelectChampionship(int iId)
	{
		Singleton<GameConfigurator>.Instance.SetChampionshipData(ChampionshipDataComp[iId], _WithPass: false);
		Singleton<GameConfigurator>.Instance.CurrentTrackIndex = 0;
		ActSwapMenu(EMenus.MENU_SELECT_TRACK);
	}

	public void OnSelectRandomChampionship()
	{
		OnSelectChampionship(Random.Range(0, AvailableChampionships()));
		if (Singleton<GameConfigurator>.Instance.GameModeType != E_GameModeType.CHAMPIONSHIP)
		{
			Singleton<GameConfigurator>.Instance.CurrentTrackIndex = Random.Range(0, 4);
		}
	}

	public void OnSelectDifficulty(int iDifficulty)
	{
		switch (iDifficulty)
		{
		case 0:
			Singleton<GameConfigurator>.Instance.Difficulty = Difficulty.EASY;
			break;
		case 1:
			Singleton<GameConfigurator>.Instance.Difficulty = Difficulty.NORMAL;
			break;
		case 2:
			Singleton<GameConfigurator>.Instance.Difficulty = Difficulty.HARD;
			break;
		}
		RefreshChampionship();
	}

	public int AvailableChampionships()
	{
		int num = 0;
		foreach (ChampionShipData item in ChampionshipDataComp)
		{
			if (Singleton<GameSaveManager>.Instance.GetChampionShipState(((Object)item).name, Singleton<GameConfigurator>.Instance.Difficulty) == UnlockableItemSate.NEWUNLOCKED || Singleton<GameSaveManager>.Instance.GetChampionShipState(((Object)item).name, Singleton<GameConfigurator>.Instance.Difficulty) == UnlockableItemSate.UNLOCKED)
			{
				num++;
			}
		}
		return num;
	}

	public void OnPass(int iId)
	{
		m_pMenuEntryPoint.ShowPurchasePopup(string.Format(Localization.instance.Get("MENU_POPUP_BUY_ITEM_CONFIRMATION_CHAMPIONSHIP"), Price), Price, PurchaseItem, null, iId);
	}

	public void PurchaseItem(object oParam)
	{
		Singleton<GameConfigurator>.Instance.SetChampionshipData(ChampionshipDataComp[(int)oParam], _WithPass: true);
		ActSwapMenu(EMenus.MENU_SELECT_TRACK);
	}

	public void OnShop()
	{
		m_pMenuEntryPoint.SetState(EMenus.MENU_SELECT_KART, 1);
	}

	public void OnBack()
	{
		m_pMenuEntryPoint.SetState(EMenus.MENU_NONE);
		MenuManager.OrderPreviousMenu(PAGE.GAMEMODE_MENU);
	}

	public void OnUnlock()
	{
		GkUtils.UnlockAll();
		RefreshChampionship();
	}
}
