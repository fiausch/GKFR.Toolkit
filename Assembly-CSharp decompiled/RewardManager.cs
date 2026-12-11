using System;
using System.Collections.Generic;
using Aube;
using UnityEngine;

public class RewardManager : Singleton<RewardManager>
{
	[Serializable]
	public struct HatRewards
	{
		public E_GameModeType GamemodeType;

		public HAT_NAME HatName;

		public TrackId Track;

		public void Init(E_GameModeType gameModeType, HAT_NAME hatName, TrackId track)
		{
			GamemodeType = gameModeType;
			HatName = hatName;
			Track = track;
		}
	}

	[Serializable]
	public struct CustomRewards
	{
		public List<KART_CUSTOM_NAME> CustomName;

		public int Cup;

		public void Init(List<KART_CUSTOM_NAME> customName, int cup)
		{
			CustomName = customName;
			Cup = cup;
		}
	}

	private int _raceCoins;

	private List<string> _puzzlePieces;

	public List<string> _comicStrips;

	private List<string> _lockedCustoms;

	private List<Tuple<string, ERarity>> _unlockedCustoms;

	private List<KartCustom> m_unlockedCustom = new List<KartCustom>();

	private List<string> _lockedHats;

	private List<Tuple<string, ERarity>> _unlockedHats;

	private BonusCustom m_unlockedHat;

	private List<string> _characters;

	private List<string> _karts;

	private List<Tuple<string, Difficulty>> _lockedChampionShips;

	private List<Tuple<string, Difficulty>> _unlockedChampionShips;

	private Tuple<int, string> _timeTrial;

	private int m_playerRank = -1;

	private E_TimeTrialMedal _medal;

	private Tuple<string, ERarity, E_RewardType> _tradedReward;

	private bool _wonTimeTrialStar;

	private bool _wonEasyChampionShipStar;

	private bool _wonNormalChampionShipStar;

	private bool _wonHardChampionShipStar;

	private bool _wonEndStar;

	private E_RewardType m_eFirstRewardToGive;

	private const int HAT_NAME_WITHOUT_DEFAULT = 8;

	private const int NB_CUSTOM_REWARD_PER_CUP = 2;

	private const int NB_FIRST_PLACE_TO_HAVE = 4;

	public static List<HatRewards> HatsRewards = new List<HatRewards>();

	public static List<CustomRewards> RewardsCustom = new List<CustomRewards>();

	public Action<int> OnEarnCoins;

	public int PlayerRank
	{
		get
		{
			return m_playerRank;
		}
		set
		{
			m_playerRank = value;
		}
	}

	public E_TimeTrialMedal Medal
	{
		get
		{
			return _medal;
		}
		set
		{
			_medal = value;
		}
	}

	public int RaceCoins
	{
		get
		{
			return _raceCoins;
		}
		set
		{
			_raceCoins = value;
		}
	}

	public void InitHatRewards()
	{
		for (int i = 0; i < 16; i++)
		{
			HatRewards item = default;
			item.Init(E_GameModeType.SINGLE, (HAT_NAME)(i + 8), (TrackId)i);
			HatsRewards.Add(item);
		}
		for (int j = 0; j < 16; j++)
		{
			HatRewards item2 = default;
			item2.Init(E_GameModeType.TIME_TRIAL, (HAT_NAME)(j + 8), (TrackId)j);
			HatsRewards.Add(item2);
		}
	}

	public void InitCustomRewards()
	{
		for (int i = 0; i < 4; i++)
		{
			CustomRewards item = default;
			List<KART_CUSTOM_NAME> list = new List<KART_CUSTOM_NAME>();
			for (int j = 0; j < 2; j++)
			{
				list.Add((KART_CUSTOM_NAME)(i * 2 + j + 8));
			}
			item.Init(list, i);
			RewardsCustom.Add(item);
		}
	}

	public bool EarnReward(string track, int rank = 0, E_TimeTrialMedal medal = E_TimeTrialMedal.None, float diffTime = 0f, int nbFirstPlace = 0, int cup = 0)
	{
		TrackId raceIndex = GameConfigurator.ToTrackEnum(track);
		ERarity eRarity = ERarity.Base;
		bool result = false;
		switch (Singleton<GameConfigurator>.Instance.GameModeType)
		{
		case E_GameModeType.SINGLE:
			if (rank == 0)
			{
				eRarity = GetItemRarityByDifficulty();
				result = GetItem(raceIndex, eRarity, E_GameModeType.SINGLE);
			}
			break;
		case E_GameModeType.TIME_TRIAL:
		{
			if (medal == E_TimeTrialMedal.None)
			{
				break;
			}
			E_TimeTrialMedal medal2 = Singleton<GameSaveManager>.Instance.GetMedal(track, isChallenge: false);
			if (medal != medal2 || (medal == E_TimeTrialMedal.Platinium && diffTime > 0f))
			{
				eRarity = GetTimeTrialItemRarity(medal);
				result = GetItem(raceIndex, eRarity, E_GameModeType.TIME_TRIAL);
				if (medal != medal2)
				{
					SetTimeTrialRank((int)medal);
				}
			}
			break;
		}
		case E_GameModeType.CHAMPIONSHIP:
			if (m_playerRank == 0 && nbFirstPlace == 4)
			{
				eRarity = GetItemRarityByDifficulty();
				result = GetItem(raceIndex, eRarity, E_GameModeType.CHAMPIONSHIP, cup);
			}
			break;
		}
		return result;
	}

	public void Reset()
	{
		_raceCoins = 0;
		_puzzlePieces = new List<string>();
		_comicStrips = new List<string>();
		_unlockedHats = new List<Tuple<string, ERarity>>();
		_unlockedCustoms = new List<Tuple<string, ERarity>>();
		_lockedCustoms = new List<string>();
		_lockedHats = new List<string>();
		_characters = new List<string>();
		_karts = new List<string>();
		_lockedChampionShips = new List<Tuple<string, Difficulty>>();
		_unlockedChampionShips = new List<Tuple<string, Difficulty>>();
		_timeTrial = new Tuple<int, string>(-1, "");
		_tradedReward = null;
		_wonTimeTrialStar = false;
		_wonEasyChampionShipStar = false;
		_wonNormalChampionShipStar = false;
		_wonHardChampionShipStar = false;
		_wonEndStar = false;
		m_eFirstRewardToGive = E_RewardType.Custom;
	}

	public void UnlockPuzzlePiece(int pIndex)
	{
		string item = Singleton<GameConfigurator>.Instance.StartScene + "_" + pIndex;
		_puzzlePieces.Add(item);
	}

	public void CanUnlockPuzzlePieces(bool pCanUnlock)
	{
		if (!pCanUnlock)
		{
			_puzzlePieces.Clear();
		}
		if (_puzzlePieces.Count <= 0)
		{
			return;
		}
		string startScene = Singleton<GameConfigurator>.Instance.StartScene;
		for (int i = 0; i < 3; i++)
		{
			string text = startScene + "_" + i;
			bool flag = _puzzlePieces.Contains(text);
			if (!flag)
			{
				flag = Singleton<GameSaveManager>.Instance.IsPuzzlePieceUnlocked(text);
			}
			if (!flag)
			{
				return;
			}
		}
		_comicStrips.Add(startScene);
	}

	public void ShowHat(string pHat)
	{
		_lockedHats.Add(pHat);
	}

	public void UnlockHat(string pHat, ERarity pRarity)
	{
		_unlockedHats.Add(new Tuple<string, ERarity>(pHat, pRarity));
	}

	public bool StockedUnlockedHat(BonusCustom hat, bool display, bool save)
	{
		if (display)
		{
			m_unlockedHat = hat;
		}
		Singleton<GameSaveManager>.Instance.SetHatState(((Object)hat).name, UnlockableItemSate.NEWUNLOCKED, save);
		Aube.Singleton<GkAchievementChecker>.Instance.CheckUnlock(AllAchievements.ACHIEVEMENT13);
		Aube.Singleton<GkAchievementChecker>.Instance.CheckUnlock(AllAchievements.ACHIEVEMENT05);
		Aube.Singleton<GkAchievementChecker>.Instance.CheckUnlock(AllAchievements.ACHIEVEMENT01);
		return true;
	}

	public bool StockedUnlockedCustom(KartCustom kartCustom, bool display, bool save)
	{
		if (display)
		{
			m_unlockedCustom.Add(kartCustom);
		}
		Singleton<GameSaveManager>.Instance.SetCustomState(((Object)kartCustom).name, UnlockableItemSate.NEWUNLOCKED, save);
		Aube.Singleton<GkAchievementChecker>.Instance.CheckUnlock(AllAchievements.ACHIEVEMENT11);
		Aube.Singleton<GkAchievementChecker>.Instance.CheckUnlock(AllAchievements.ACHIEVEMENT07);
		Aube.Singleton<GkAchievementChecker>.Instance.CheckUnlock(AllAchievements.ACHIEVEMENT02);
		return true;
	}

	public void ShowCustom(string pCustom)
	{
		_lockedCustoms.Add(pCustom);
	}

	public void UnlockCustom(string pCustom, ERarity pRarity)
	{
		_unlockedCustoms.Add(new Tuple<string, ERarity>(pCustom, pRarity));
	}

	public void UnlockCharacter(ECharacter pCharacter)
	{
		_characters.Add(pCharacter.ToString());
	}

	public void UnlockKart(ECharacter pKart)
	{
		_karts.Add(pKart.ToString());
	}

	public void ShowChampionShip(string pChampionShip, Difficulty pDifficulty)
	{
		_lockedChampionShips.Add(new Tuple<string, Difficulty>(pChampionShip, pDifficulty));
	}

	public void UnlockChampionShip(string pChampionShip, Difficulty pDifficulty)
	{
		_unlockedChampionShips.Add(new Tuple<string, Difficulty>(pChampionShip, pDifficulty));
	}

	public bool ContainsShownChampionShip(string pChampionShip, Difficulty pDifficulty)
	{
		return _lockedChampionShips.Contains(new Tuple<string, Difficulty>(pChampionShip, pDifficulty));
	}

	public void SetTimeTrialRank(int pRank)
	{
		_timeTrial = new Tuple<int, string>(pRank, Singleton<GameConfigurator>.Instance.StartScene);
	}

	public EMenus GetState()
	{
		if (_tradedReward != null)
		{
			if (_tradedReward.Item3 == E_RewardType.Custom)
			{
				UnlockableItemSate customState = Singleton<GameSaveManager>.Instance.GetCustomState(_tradedReward.Item1);
				if (customState == UnlockableItemSate.NEWUNLOCKED || customState == UnlockableItemSate.UNLOCKED)
				{
					return EMenus.MENU_REWARDS_CUSTOMS_DUPLICATE;
				}
				return EMenus.MENU_REWARDS_CUSTOMS_UNLOCKED;
			}
			if (_tradedReward.Item3 == E_RewardType.Hat)
			{
				UnlockableItemSate hatState = Singleton<GameSaveManager>.Instance.GetHatState(_tradedReward.Item1);
				if (hatState == UnlockableItemSate.NEWUNLOCKED || hatState == UnlockableItemSate.UNLOCKED)
				{
					return EMenus.MENU_REWARDS_HATS_DUPLICATE;
				}
				return EMenus.MENU_REWARDS_HATS_UNLOCKED;
			}
			return Singleton<GameConfigurator>.Instance.MenuToLaunch;
		}
		if (_timeTrial.Item1 >= 0)
		{
			return EMenus.MENU_REWARDS_TIME_TRIAL;
		}
		if (m_eFirstRewardToGive == E_RewardType.Custom && _unlockedCustoms.Count > 0)
		{
			UnlockableItemSate customState2 = Singleton<GameSaveManager>.Instance.GetCustomState(_unlockedCustoms[0].Item1);
			if (customState2 == UnlockableItemSate.NEWUNLOCKED || customState2 == UnlockableItemSate.UNLOCKED)
			{
				return EMenus.MENU_REWARDS_CUSTOMS_DUPLICATE;
			}
			return EMenus.MENU_REWARDS_CUSTOMS_UNLOCKED;
		}
		if (m_eFirstRewardToGive == E_RewardType.Hat && _unlockedHats.Count > 0)
		{
			UnlockableItemSate hatState2 = Singleton<GameSaveManager>.Instance.GetHatState(_unlockedHats[0].Item1);
			if (hatState2 == UnlockableItemSate.NEWUNLOCKED || hatState2 == UnlockableItemSate.UNLOCKED)
			{
				return EMenus.MENU_REWARDS_HATS_DUPLICATE;
			}
			return EMenus.MENU_REWARDS_HATS_UNLOCKED;
		}
		if (m_eFirstRewardToGive == E_RewardType.Kart && _karts.Count > 0)
		{
			return EMenus.MENU_REWARDS_KART;
		}
		if (_characters.Count > 0)
		{
			return EMenus.MENU_REWARDS_CHARACTER;
		}
		if (m_eFirstRewardToGive != E_RewardType.Custom && _unlockedCustoms.Count > 0)
		{
			UnlockableItemSate customState3 = Singleton<GameSaveManager>.Instance.GetCustomState(_unlockedCustoms[0].Item1);
			if (customState3 == UnlockableItemSate.NEWUNLOCKED || customState3 == UnlockableItemSate.UNLOCKED)
			{
				return EMenus.MENU_REWARDS_CUSTOMS_DUPLICATE;
			}
			return EMenus.MENU_REWARDS_CUSTOMS_UNLOCKED;
		}
		if (m_eFirstRewardToGive != E_RewardType.Hat && _unlockedHats.Count > 0)
		{
			UnlockableItemSate hatState3 = Singleton<GameSaveManager>.Instance.GetHatState(_unlockedHats[0].Item1);
			if (hatState3 == UnlockableItemSate.NEWUNLOCKED || hatState3 == UnlockableItemSate.UNLOCKED)
			{
				return EMenus.MENU_REWARDS_HATS_DUPLICATE;
			}
			return EMenus.MENU_REWARDS_HATS_UNLOCKED;
		}
		if (_lockedCustoms.Count > 0)
		{
			return EMenus.MENU_REWARDS_CUSTOMS_SHOWN;
		}
		if (_lockedHats.Count > 0)
		{
			return EMenus.MENU_REWARDS_HATS_SHOWN;
		}
		if (_comicStrips.Count > 0)
		{
			return EMenus.MENU_REWARDS_COMIC_STRIPS;
		}
		if (_lockedChampionShips.Count > 0)
		{
			return EMenus.MENU_REWARDS_CHAMPION_SHIP_SHOWN;
		}
		if (_unlockedChampionShips.Count > 0)
		{
			return EMenus.MENU_REWARDS_CHAMPION_SHIP_UNLOCKED;
		}
		if (_wonEasyChampionShipStar || _wonNormalChampionShipStar || _wonHardChampionShipStar || _wonTimeTrialStar || _wonEndStar)
		{
			return EMenus.MENU_REWARDS_STAR;
		}
		Singleton<GameSaveManager>.Instance.Save();
		Reset();
		return Singleton<GameConfigurator>.Instance.MenuToLaunch;
	}

	public E_Star PopStar()
	{
		if (_wonEasyChampionShipStar)
		{
			_wonEasyChampionShipStar = false;
			return E_Star.ChEasy;
		}
		if (_wonHardChampionShipStar)
		{
			_wonHardChampionShipStar = false;
			return E_Star.ChHard;
		}
		if (_wonTimeTrialStar)
		{
			_wonTimeTrialStar = false;
			return E_Star.TimeTrial;
		}
		if (_wonNormalChampionShipStar)
		{
			_wonNormalChampionShipStar = false;
			return E_Star.ChNormal;
		}
		if (_wonEndStar)
		{
			_wonEndStar = false;
			return E_Star.End;
		}
		return E_Star.None;
	}

	public string PopComicStrip()
	{
		return PopItem(ref _comicStrips);
	}

	public Tuple<string, ERarity> PopUnlockedCustom()
	{
		if (_tradedReward == null)
		{
			return PopItem(ref _unlockedCustoms);
		}
		Tuple<string, ERarity> result = new Tuple<string, ERarity>(_tradedReward.Item1, _tradedReward.Item2);
		_tradedReward = null;
		return result;
	}

	public Tuple<string, ERarity> PopUnlockedHat()
	{
		if (_tradedReward == null)
		{
			return PopItem(ref _unlockedHats);
		}
		Tuple<string, ERarity> result = new Tuple<string, ERarity>(_tradedReward.Item1, _tradedReward.Item2);
		_tradedReward = null;
		return result;
	}

	public ECharacter PopCharacter()
	{
		string value = PopItem(ref _characters);
		return (ECharacter)Enum.Parse(typeof(ECharacter), value);
	}

	public ECharacter PopKart()
	{
		string value = PopItem(ref _karts);
		return (ECharacter)Enum.Parse(typeof(ECharacter), value);
	}

	public Tuple<string, Difficulty> PopLockedChampionShip()
	{
		return PopItem(ref _lockedChampionShips);
	}

	public Tuple<string, Difficulty> PopUnlockedChampionShip()
	{
		return PopItem(ref _unlockedChampionShips);
	}

	public string[] PopLockedCustoms()
	{
		string[] array = new string[_lockedCustoms.Count];
		_lockedCustoms.CopyTo(array);
		_lockedCustoms.Clear();
		return array;
	}

	public string[] PopLockedHats()
	{
		string[] array = new string[_lockedHats.Count];
		_lockedHats.CopyTo(array);
		_lockedHats.Clear();
		return array;
	}

	private string PopItem(ref List<string> rpItemList)
	{
		string result = rpItemList[0];
		rpItemList.RemoveAt(0);
		return result;
	}

	private Tuple<string, ERarity> PopItem(ref List<Tuple<string, ERarity>> rpItemList)
	{
		Tuple<string, ERarity> result = rpItemList[0];
		rpItemList.RemoveAt(0);
		return result;
	}

	private Tuple<string, Difficulty> PopItem(ref List<Tuple<string, Difficulty>> rpItemList)
	{
		Tuple<string, Difficulty> result = rpItemList[0];
		rpItemList.RemoveAt(0);
		return result;
	}

	public Tuple<int, string> PopTimeTrial()
	{
		Tuple<int, string> timeTrial = _timeTrial;
		_timeTrial = new Tuple<int, string>(-1, "");
		return timeTrial;
	}

	private void UnlockRandomItem(string pReward, E_RewardType pRewardType, ERarity pRarity)
	{
		switch (pRewardType)
		{
		case E_RewardType.Custom:
			UnlockCustom(pReward, pRarity);
			break;
		case E_RewardType.Hat:
			UnlockHat(pReward, pRarity);
			break;
		}
	}

	private void GetRandomItem(ERarity pRarity, ref string rpReward, ref E_RewardType rpRewardType)
	{
		List<string> availableHats = Singleton<GameSaveManager>.Instance.GetAvailableHats(pRarity, includeDefault: false);
		List<string> availableCustoms = Singleton<GameSaveManager>.Instance.GetAvailableCustoms(pRarity, includeDefault: false);
		int num = availableHats.Count + availableCustoms.Count;
		int num2 = Singleton<RandomManager>.Instance.Next(0, num - 1);
		if (num2 >= 0 && num2 < availableHats.Count)
		{
			rpReward = availableHats[num2];
			rpRewardType = E_RewardType.Hat;
		}
		else if (num2 >= availableHats.Count)
		{
			int index = num2 - availableHats.Count;
			rpReward = availableCustoms[index];
			rpRewardType = E_RewardType.Custom;
		}
	}

	private bool GetItem(TrackId raceIndex, ERarity rarity, E_GameModeType gameModeType, int cup = 0)
	{
		_ = PlayerGameEntities.HatList;
		bool display = true;
		bool result = false;
		UnlockableItemSate hatState = Singleton<GameSaveManager>.Instance.GetHatState(((Object)PlayerGameEntities.HatGroups[(int)HatsRewards[(int)raceIndex].HatName][rarity]).name);
		switch (gameModeType)
		{
		case E_GameModeType.SINGLE:
			if (hatState != UnlockableItemSate.NEWUNLOCKED && hatState != UnlockableItemSate.UNLOCKED)
			{
				result = true;
				if (rarity > ERarity.Rare)
				{
					StockedUnlockedHat(PlayerGameEntities.HatGroups[(int)HatsRewards[(int)raceIndex].HatName][ERarity.Unique], display, save: false);
					display = false;
				}
				if (rarity > ERarity.Base)
				{
					StockedUnlockedHat(PlayerGameEntities.HatGroups[(int)HatsRewards[(int)raceIndex].HatName][ERarity.Rare], display, save: false);
					display = false;
				}
				StockedUnlockedHat(PlayerGameEntities.HatGroups[(int)HatsRewards[(int)raceIndex].HatName][ERarity.Base], display, save: false);
				if (m_unlockedHat.Owner != ECharacter.NONE)
				{
					Aube.Singleton<GkAchievementChecker>.Instance.CheckUnlock(AllAchievements.ACHIEVEMENT10);
				}
			}
			break;
		case E_GameModeType.TIME_TRIAL:
			if (hatState != UnlockableItemSate.NEWUNLOCKED && hatState != UnlockableItemSate.UNLOCKED)
			{
				result = true;
				if (rarity > ERarity.Rare)
				{
					StockedUnlockedHat(PlayerGameEntities.HatGroups[(int)HatsRewards[(int)(raceIndex + 16)].HatName][ERarity.Unique], display, save: false);
					display = false;
				}
				if (rarity > ERarity.Base)
				{
					StockedUnlockedHat(PlayerGameEntities.HatGroups[(int)HatsRewards[(int)(raceIndex + 16)].HatName][ERarity.Rare], display, save: false);
					display = false;
				}
				StockedUnlockedHat(PlayerGameEntities.HatGroups[(int)HatsRewards[(int)(raceIndex + 16)].HatName][ERarity.Base], display, save: false);
				if (m_unlockedHat.Owner != ECharacter.NONE)
				{
					Aube.Singleton<GkAchievementChecker>.Instance.CheckUnlock(AllAchievements.ACHIEVEMENT10);
				}
			}
			break;
		case E_GameModeType.CHAMPIONSHIP:
		{
			_ = PlayerGameEntities.KartCustomList;
			for (int i = 0; i < 2; i++)
			{
				display = true;
				if (Singleton<GameSaveManager>.Instance.GetCustomState(((Object)PlayerGameEntities.CustomGroups[(int)RewardsCustom[cup].CustomName[i]][rarity]).name) != UnlockableItemSate.NEWUNLOCKED && hatState != UnlockableItemSate.UNLOCKED)
				{
					result = true;
					if (rarity > ERarity.Rare)
					{
						StockedUnlockedCustom(PlayerGameEntities.CustomGroups[(int)RewardsCustom[cup].CustomName[i]][ERarity.Unique], display, save: false);
						display = false;
					}
					if (rarity > ERarity.Base)
					{
						StockedUnlockedCustom(PlayerGameEntities.CustomGroups[(int)RewardsCustom[cup].CustomName[i]][ERarity.Rare], display, save: false);
						display = false;
					}
					StockedUnlockedCustom(PlayerGameEntities.CustomGroups[(int)RewardsCustom[cup].CustomName[i]][ERarity.Base], display, save: false);
				}
			}
			break;
		}
		}
		return result;
	}

	public void EndChallenge(bool pSuccess, string pReward, E_RewardType pRewardType, ERarity pRarity)
	{
		if (pSuccess)
		{
			switch (pRewardType)
			{
			case E_RewardType.Custom:
				UnlockCustom(pReward, pRarity);
				m_eFirstRewardToGive = E_RewardType.Custom;
				break;
			case E_RewardType.Hat:
				UnlockHat(pReward, pRarity);
				m_eFirstRewardToGive = E_RewardType.Hat;
				break;
			case E_RewardType.Kart:
				UnlockKart((ECharacter)Enum.Parse(typeof(ECharacter), pReward));
				m_eFirstRewardToGive = E_RewardType.Kart;
				break;
			}
		}
	}

	public bool EndChampionShip(int pFinalRank, int pNbFirstPlace, bool save)
	{
		string name = ((Object)Singleton<GameConfigurator>.Instance.ChampionShipData).name;
		Difficulty difficulty = Singleton<GameConfigurator>.Instance.Difficulty;
		bool result = false;
		int rank = Singleton<GameSaveManager>.Instance.GetRank(name, difficulty);
		if (rank == -1 || pFinalRank < rank)
		{
			result = true;
			Singleton<GameSaveManager>.Instance.SetRank(name, pFinalRank, difficulty, save);
		}
		return result;
	}

	public void GetChallengeReward(bool pIsMonday, ref string rpReward, ref E_RewardType rpRewardType, ref ERarity rpRarity)
	{
		rpRarity = ERarity.Unique;
		bool flag = !pIsMonday;
		if (!pIsMonday)
		{
			rpRarity = GetChallengeItemRarity();
		}
		else
		{
			List<ECharacter> availableKarts = Singleton<GameSaveManager>.Instance.GetAvailableKarts();
			if (availableKarts.Count > 0)
			{
				int index = Singleton<RandomManager>.Instance.Next(0, availableKarts.Count - 1);
				rpReward = availableKarts[index].ToString();
				rpRewardType = E_RewardType.Kart;
			}
			else
			{
				flag = true;
			}
		}
		if (flag)
		{
			GetRandomItem(rpRarity, ref rpReward, ref rpRewardType);
		}
	}

	public void TradeReward(ERarity pRarity)
	{
		string rpReward = "";
		E_RewardType rpRewardType = E_RewardType.Custom;
		GetRandomItem(pRarity, ref rpReward, ref rpRewardType);
		_tradedReward = new Tuple<string, ERarity, E_RewardType>(rpReward, pRarity, rpRewardType);
	}

	public ERarity GetChallengeItemRarity()
	{
		if (Singleton<RandomManager>.Instance.Next(0, 99) < 65)
		{
			return ERarity.Base;
		}
		return ERarity.Rare;
	}

	public ERarity GetTimeTrialItemRarity(E_TimeTrialMedal pMedal)
	{
		return pMedal switch
		{
			E_TimeTrialMedal.Bronze => ERarity.Base, 
			E_TimeTrialMedal.Silver => ERarity.Rare, 
			E_TimeTrialMedal.Gold => ERarity.Unique, 
			E_TimeTrialMedal.Platinium => ERarity.Unique, 
			_ => ERarity.Base, 
		};
	}

	public ERarity GetItemRarityByDifficulty()
	{
		ERarity result = ERarity.Base;
		switch (Singleton<GameConfigurator>.Instance.Difficulty)
		{
		case Difficulty.EASY:
			result = ERarity.Base;
			break;
		case Difficulty.NORMAL:
			result = ERarity.Rare;
			break;
		case Difficulty.HARD:
			result = ERarity.Unique;
			break;
		}
		return result;
	}

	public void WinEasyChampionShipStar()
	{
		_wonEasyChampionShipStar = true;
	}

	public void WinNormalChampionShipStar()
	{
		_wonNormalChampionShipStar = true;
	}

	public void WinHardChampionShipStar()
	{
		_wonHardChampionShipStar = true;
	}

	public void WinTimeTrialStar()
	{
		_wonTimeTrialStar = true;
	}

	public void WinEndStar()
	{
		_wonEndStar = true;
	}

	public void GiveSharingReward()
	{
		ERarity pRarity = ERarity.Base;
		string rpReward = "";
		E_RewardType rpRewardType = E_RewardType.Custom;
		GetRandomItem(pRarity, ref rpReward, ref rpRewardType);
		UnlockRandomItem(rpReward, rpRewardType, pRarity);
	}

	public bool NextRewardToShow(out MenuHDRewards.RewardUIElement reward)
	{
		if (HasNewMedal())
		{
			E_TimeTrialMedal item = (E_TimeTrialMedal)PopTimeTrial().Item1;
			reward = GetMedalRewardUIElement(item);
		}
		else if (HasNewHat())
		{
			reward = GetAccessoryRewardUIElement(((Object)m_unlockedHat).name, E_RewardType.Hat);
			m_unlockedHat = null;
		}
		else
		{
			if (!HasNewCustom())
			{
				reward = default;
				return false;
			}
			reward = GetAccessoryRewardUIElement(((Object)m_unlockedCustom[0]).name, E_RewardType.Custom);
			m_unlockedCustom.RemoveAt(0);
		}
		return true;
	}

	private bool HasNewMedal()
	{
		return _timeTrial.Item1 > 0;
	}

	private bool HasNewHat()
	{
		m_eFirstRewardToGive = E_RewardType.Hat;
		if ((Object)(object)m_unlockedHat != (Object)null)
		{
			UnlockableItemSate hatState = Singleton<GameSaveManager>.Instance.GetHatState(((Object)m_unlockedHat).name);
			if (hatState != UnlockableItemSate.LOCKED)
			{
				return hatState != UnlockableItemSate.NEWLOCKED;
			}
			return false;
		}
		return false;
	}

	private bool HasNewCustom()
	{
		m_eFirstRewardToGive = E_RewardType.Custom;
		if (m_unlockedCustom.Count > 0)
		{
			UnlockableItemSate customState = Singleton<GameSaveManager>.Instance.GetCustomState(((Object)m_unlockedCustom[0]).name);
			if (customState != UnlockableItemSate.LOCKED)
			{
				return customState != UnlockableItemSate.NEWLOCKED;
			}
			return false;
		}
		return false;
	}

	private MenuHDRewards.RewardUIElement GetMedalRewardUIElement(E_TimeTrialMedal medal)
	{
		Localization instance = Localization.instance;
		MenuHDRewards.RewardUIElement result = new MenuHDRewards.RewardUIElement
		{
			sprite = UISprites.MedalIcons[(int)medal]
		};
		result.name = instance.Get("MENU_REWARDS_MEDAL" + (int)medal);
		if (medal == E_TimeTrialMedal.Platinium)
		{
			result.description = instance.Get("MENU_REWARDS_TIME_TRIAL_NEXT_RECORD");
		}
		else
		{
			result.description = string.Format(instance.Get("MENU_REWARDS_TIME_TRIAL_NEXT_MEDAL"), instance.Get("MENU_REWARDS_MEDAL" + (int)(medal + 1)));
		}
		result.congratsMessage = instance.Get("MENU_REWARDS_TIME_TRIAL_MEDAL_CONGRATS");
		return result;
	}

	private MenuHDRewards.RewardUIElement GetAccessoryRewardUIElement(string name, E_RewardType type)
	{
		IconCarac iconCarac = null;
		Sprite raritySprite = null;
		string congratsMessage = null;
		switch (type)
		{
		case E_RewardType.Hat:
		{
			congratsMessage = Localization.instance.Get("MENU_REWARD_HAT_CONGRATS");
			List<BonusCustom> hatList = PlayerGameEntities.HatList;
			for (int j = 0; j < hatList.Count; j++)
			{
				if (((Object)hatList[j]).name == name)
				{
					iconCarac = hatList[j];
					raritySprite = UISprites.HatRarityIcons[GkUtils.GetRarityValue(hatList[j].Rarity)];
					break;
				}
			}
			break;
		}
		case E_RewardType.Custom:
		{
			congratsMessage = Localization.instance.Get("MENU_REWARD_CUSTOM_CONGRATS");
			List<KartCustom> kartCustomList = PlayerGameEntities.KartCustomList;
			for (int i = 0; i < kartCustomList.Count; i++)
			{
				if (((Object)kartCustomList[i]).name == name)
				{
					iconCarac = kartCustomList[i];
					raritySprite = UISprites.CustomRarityIcons[GkUtils.GetRarityValue(kartCustomList[i].Rarity)];
					break;
				}
			}
			break;
		}
		}
		MenuHDRewards.RewardUIElement result = default;
		if ((Object)(object)iconCarac != (Object)null)
		{
			result.name = Localization.instance.Get(iconCarac.TitleTextId);
			result.description = Localization.instance.Get(iconCarac.InfoTextId);
			result.congratsMessage = congratsMessage;
			result.sprite = iconCarac.SpriteIcon;
			result.raritySprite = raritySprite;
		}
		return result;
	}

	private MenuHDRewards.RewardUIElement GetGrandPrixRewardInfos(string name, Difficulty difficulty)
	{
		Localization instance = Localization.instance;
		MenuHDRewards.RewardUIElement result = default;
		char c = name[name.Length - 1];
		result.name = instance.Get("CHAMPIONSHIP_NAME_" + c);
		result.description = string.Format(instance.Get("MENU_REWARDS_NOUVEAU_CHAMPIONNAT_DEBLOQUE"), instance.Get("MENU_DIFFICULTY_" + difficulty.ToString().ToUpper()));
		int.TryParse(c.ToString(), out var result2);
		result.sprite = UISprites.GrandPrixIcons[result2 - 1];
		return result;
	}
}
