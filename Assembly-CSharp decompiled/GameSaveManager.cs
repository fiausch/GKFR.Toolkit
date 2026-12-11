using System;
using System.Collections.Generic;
using System.IO;
using Aube;
using UnityEngine;

public class GameSaveManager : BaseSaveManager<GameSaveManager>
{
	private const string SAVE = "progession";

	private const string COINS = "coins";

	private const string COINS_COLLECTED = "col_coins";

	private const string PUZZLE_PIECE = "pp_";

	private const string COMBINATION = "comb_";

	private const string COMIC_STRIP = "ct_";

	private const string TIME_TRIAL = "tt_";

	private const string TIME_TRIAL_INFO = "tf_";

	private const string TIME_TRIAL_MEDAL = "tm_";

	private const string TIME_TRIAL_BEST_LAP = "tb_";

	private const string HAT = "ht_";

	private const string CUSTOM = "cm_";

	private const string CHAMPION_SHIP_RECORDS = "cr_";

	private const string CHARACTER = "ch_";

	private const string KART = "kt_";

	private const string CHAMPION_SHIP = "cs_";

	private const string CHALLENGE = "chal";

	private const string PSEUDO = "PSEUDO";

	private const string CONFIG = "CONFIG";

	private const string SHOWTUTO = "SHOWTUTO";

	private const string FIRSTTIME = "FIRSTTIME";

	private const string ASKRATING = "ASKRATING";

	private const string ASKSHARING = "ASKSHARING";

	private const string ISPREMIUM = "ISPREMIUM";

	private const string ACHIEVEMENT = "ach_";

	private const string ACHIEVEMENT_PROGRESSION = "_progression";

	private const string ACHIEVEMENT_UNLOCK = "_unlock";

	private const string NEWS = "popup_news_";

	private int m_coins;

	private int m_collectedCoins;

	private bool m_newsPopupShown;

	private Dictionary<string, UnlockableItemSate> m_comicStrips;

	private Dictionary<string, bool> m_puzzlePieces;

	private Dictionary<string, bool> m_combinations;

	private Dictionary<string, int> m_timeTrialRecords;

	private Dictionary<string, int> m_timeTrialBestTimes;

	private Dictionary<string, E_TimeTrialMedal> m_timeTrialMedals;

	private Dictionary<string, string> m_timeTrialInfos;

	private Dictionary<string, Tuple<bool, int>> m_achievements;

	private Dictionary<string, UnlockableItemSate> m_hats;

	private Dictionary<string, UnlockableItemSate> m_customs;

	private Dictionary<string, int> m_championShipsRecords;

	private Dictionary<string, UnlockableItemSate> m_characters;

	private Dictionary<string, UnlockableItemSate> m_karts;

	private Dictionary<string, UnlockableItemSate> m_championsShips;

	private string m_challenge;

	private string m_pseudo;

	private string m_playerConfig;

	private bool m_showTuto;

	private bool m_firstTime;

	private int m_askRating;

	private bool m_askSharing;

	private bool m_isPremium;

	private Action m_initCallback;

	public Dictionary<string, int> ChampionShipsRecords => m_championShipsRecords;

	public Dictionary<string, UnlockableItemSate> Characters
	{
		get
		{
			return m_characters;
		}
		set
		{
			m_characters = value;
		}
	}

	public Dictionary<string, UnlockableItemSate> Karts
	{
		get
		{
			return m_karts;
		}
		set
		{
			m_karts = value;
		}
	}

	public Dictionary<string, UnlockableItemSate> Customs
	{
		get
		{
			return m_customs;
		}
		set
		{
			m_customs = value;
		}
	}

	public Dictionary<string, UnlockableItemSate> Hats
	{
		get
		{
			return m_hats;
		}
		set
		{
			m_hats = value;
		}
	}

	public Dictionary<string, UnlockableItemSate> ComicStrips
	{
		get
		{
			return m_comicStrips;
		}
		set
		{
			m_comicStrips = value;
		}
	}

	public Dictionary<string, UnlockableItemSate> ChampionsShips => m_championsShips;

	public Dictionary<string, bool> PuzzlePieces => m_puzzlePieces;

	public Dictionary<string, bool> Combinations => m_combinations;

	public Dictionary<string, int> TimeTrialRecords => m_timeTrialRecords;

	public Dictionary<string, int> TimeTrialBestTimes => m_timeTrialBestTimes;

	public Dictionary<string, E_TimeTrialMedal> TimeTrialMedals => m_timeTrialMedals;

	public Dictionary<string, string> TimeTrialInfos => m_timeTrialInfos;

	public Dictionary<string, Tuple<bool, int>> AchievementsStatus => m_achievements;

	public void Init(Action initCallback)
	{
		m_saveName = "progession";
		m_initCallback = initCallback;
		GameSave.Initialize(OnSaveManagerInit);
	}

	public override void Save()
	{
		base.Save();
	}

	private void OnSaveManagerInit(bool isInit)
	{
		LoadForGameSaveSettings();
		CheckEasyChampionShipStar(checkNew: false);
		CheckNormalChampionShipStar(checkNew: false);
		CheckHardChampionShipStar(checkNew: false);
		CheckTimeTrialStar(checkNew: false);
		CheckEndStar(checkNew: false);
		m_initCallback();
	}

	public string GetBestLapKeyName(string value)
	{
		return value.Replace("tt_", "tb_");
	}

	public string GetMedalKeyName(string value)
	{
		return value.Replace("tt_", "tm_");
	}

	public string GetChampionShipKey(string value)
	{
		return value.Replace("cr_", "cs_");
	}

	public void LoadForGameSaveSettings()
	{
		Load(null);
	}

	public override void Load(Action<GameSave> callback)
	{
		m_coins = 0;
		m_collectedCoins = 0;
		m_comicStrips = new Dictionary<string, UnlockableItemSate>();
		m_puzzlePieces = new Dictionary<string, bool>();
		m_combinations = new Dictionary<string, bool>();
		m_timeTrialRecords = new Dictionary<string, int>();
		m_hats = new Dictionary<string, UnlockableItemSate>();
		m_customs = new Dictionary<string, UnlockableItemSate>();
		m_championShipsRecords = new Dictionary<string, int>();
		m_characters = new Dictionary<string, UnlockableItemSate>();
		m_karts = new Dictionary<string, UnlockableItemSate>();
		m_championsShips = new Dictionary<string, UnlockableItemSate>();
		m_timeTrialInfos = new Dictionary<string, string>();
		m_achievements = new Dictionary<string, Tuple<bool, int>>();
		m_timeTrialMedals = new Dictionary<string, E_TimeTrialMedal>();
		m_timeTrialBestTimes = new Dictionary<string, int>();
		m_challenge = "";
		m_newsPopupShown = false;
		base.Load(callback);
	}

	public void SetPseudo(string pseudo, bool save)
	{
		m_pseudo = pseudo;
		m_gameSave?.SetString("PSEUDO", m_pseudo);
		if (save)
		{
			Save();
		}
	}

	public string GetPseudo()
	{
		if (m_pseudo.Equals(""))
		{
			return Localization.instance.Get("MENU_PLAYER");
		}
		return m_pseudo;
	}

	public void SetPlayerConfig(ECharacter character, ECharacter kart, string custom, string hat, bool save)
	{
		string playerConfig = string.Format("{0};{1};{2};{3}", new object[4] { character, kart, custom, hat });
		m_playerConfig = playerConfig;
		m_gameSave?.SetString("CONFIG", m_playerConfig);
		if (save)
		{
			Save();
		}
	}

	public void GetPlayerConfig(out ECharacter character, out ECharacter kart, out string custom, out string hat)
	{
		string[] array = m_playerConfig.Split(new char[1] { ';' });
		character = (ECharacter)Enum.Parse(typeof(ECharacter), array[0]);
		kart = (ECharacter)Enum.Parse(typeof(ECharacter), array[1]);
		custom = array[2];
		hat = array[3];
	}

	public void GetChallengeInfos(out string dateTime, out E_GameModeType gameModeType, out EChallengeFirstObjective firstObjective, out ECharacter characterToBeat, out EChallengeSingleRaceObjective singleRaceObj, out EChallengeChampionshipObjective championShipObj, out E_TimeTrialMedal medal, out ECharacter imposedCharacter, out ECharacter imposedKart, out string championShipData, out int track, out EChallengeState state, out bool isMonday, out Difficulty difficulty, out string reward, out E_RewardType rewardType, out ERarity rarity)
	{
		string[] array = m_challenge.Split(new char[1] { ';' });
		dateTime = array[0];
		gameModeType = (E_GameModeType)Enum.Parse(typeof(E_GameModeType), array[1]);
		firstObjective = (EChallengeFirstObjective)Enum.Parse(typeof(EChallengeFirstObjective), array[2]);
		characterToBeat = (ECharacter)Enum.Parse(typeof(ECharacter), array[3]);
		singleRaceObj = (EChallengeSingleRaceObjective)Enum.Parse(typeof(EChallengeSingleRaceObjective), array[4]);
		championShipObj = (EChallengeChampionshipObjective)Enum.Parse(typeof(EChallengeChampionshipObjective), array[5]);
		medal = (E_TimeTrialMedal)Enum.Parse(typeof(E_TimeTrialMedal), array[6]);
		imposedCharacter = (ECharacter)Enum.Parse(typeof(ECharacter), array[7]);
		imposedKart = (ECharacter)Enum.Parse(typeof(ECharacter), array[8]);
		championShipData = array[9];
		track = int.Parse(array[10]);
		state = (EChallengeState)Enum.Parse(typeof(EChallengeState), array[11]);
		isMonday = bool.Parse(array[12]);
		difficulty = (Difficulty)Enum.Parse(typeof(Difficulty), array[13]);
		reward = array[14];
		rewardType = (E_RewardType)Enum.Parse(typeof(E_RewardType), array[15]);
		rarity = (ERarity)Enum.Parse(typeof(ERarity), array[16]);
	}

	public void SetChallengeInfos(E_GameModeType gameModeType, EChallengeFirstObjective firstObjective, ECharacter characterToBeat, EChallengeSingleRaceObjective singleRaceObj, EChallengeChampionshipObjective championShipObj, E_TimeTrialMedal medal, ECharacter imposedCharacter, ECharacter imposedKart, string championShipData, int track, EChallengeState state, bool isMonday, Difficulty difficulty, string reward, E_RewardType rewardType, ERarity rarity, bool save)
	{
		m_challenge = string.Format("{0};{1};{2};{3};{4};{5};{6};{7};{8};{9};{10};{11};{12};{13};{14};{15};{16}", new object[17]
		{
			"03052019",
			gameModeType.ToString(),
			firstObjective.ToString(),
			characterToBeat.ToString(),
			singleRaceObj.ToString(),
			championShipObj.ToString(),
			medal.ToString(),
			imposedCharacter.ToString(),
			imposedKart.ToString(),
			championShipData.ToString(),
			track.ToString(),
			state.ToString(),
			isMonday.ToString(),
			difficulty.ToString(),
			reward,
			rewardType.ToString(),
			rarity
		});
		m_gameSave?.SetString("chal", m_challenge);
		if (save)
		{
			Save();
		}
	}

	public bool GetShowTutorial()
	{
		return m_showTuto;
	}

	public void SetShowTutorial(bool showTuto, bool save)
	{
		m_showTuto = showTuto;
		m_gameSave?.SetBool("SHOWTUTO", m_showTuto);
		if (save)
		{
			Save();
		}
	}

	public bool GetFirstTime()
	{
		return m_firstTime;
	}

	public void SetFirstTime(bool firstTime, bool save)
	{
		m_firstTime = firstTime;
		m_gameSave?.SetBool("FIRSTTIME", m_firstTime);
		if (save)
		{
			Save();
		}
	}

	public int GetAskRating()
	{
		return m_askRating;
	}

	public void SetAskRating(int askRating, bool save)
	{
		m_askRating = askRating;
		m_gameSave?.SetInt("ASKRATING", m_askRating);
		if (save)
		{
			Save();
		}
	}

	public void AddAskRating(bool save)
	{
		if (m_askRating != -1 && m_askRating < 11)
		{
			m_askRating++;
			m_gameSave?.SetInt("ASKRATING", m_askRating);
			if (save)
			{
				Save();
			}
		}
	}

	public bool GetAskSharing()
	{
		return m_askSharing;
	}

	public void SetAskSharing(bool askSharing, bool save)
	{
		m_askSharing = askSharing;
		m_gameSave?.SetBool("ASKSHARING", m_askSharing);
		if (save)
		{
			Save();
		}
	}

	public bool GetIsPremium()
	{
		return m_isPremium;
	}

	public void SetPremium(bool isPremium, bool save)
	{
		m_isPremium = isPremium;
		m_gameSave?.SetBool("ISPREMIUM", m_isPremium);
		if (save)
		{
			Save();
		}
	}

	public int GetCoins()
	{
		return m_coins;
	}

	public void SetNewsPopupShown(bool value, bool pSave)
	{
		m_newsPopupShown = value;
		m_gameSave?.SetBool("popup_news_", m_newsPopupShown);
		if (pSave)
		{
			Save();
		}
	}

	public bool GetNewsPopupShown()
	{
		return m_newsPopupShown;
	}

	public int GetCollectedCoins()
	{
		return m_collectedCoins;
	}

	public void SetCollectedCoins(int value, bool save)
	{
		m_collectedCoins = value;
		m_gameSave?.SetInt("col_coins", m_collectedCoins);
		if (save)
		{
			Save();
		}
	}

	public void SetCoins(int value, bool save)
	{
		m_coins = value;
		m_gameSave?.SetInt("coins", m_coins);
		if (save)
		{
			Save();
		}
	}

	public void EarnCoins(int value, bool collectCoins, bool save)
	{
		if (collectCoins)
		{
			m_collectedCoins += value;
			m_gameSave?.SetInt("col_coins", m_collectedCoins);
		}
		SetCoins(value, save);
	}

	public void SpendCoins(int value, bool save)
	{
		SetCoins(-value, save);
	}

	public void GetTimeTrialRecord(string track, ref int time)
	{
		time = m_timeTrialRecords["tt_" + track];
	}

	public void GetTimeTrialRecord(string track, ref string time)
	{
		int time2 = 0;
		GetTimeTrialRecord(track, ref time2);
		time = TimeSpan.FromMilliseconds((double)time2).FormatRaceTime();
	}

	public void GetTimeTrialInfos(string track, ref ECharacter character, ref ECharacter kart, ref string custom, ref string hat)
	{
		string[] array = m_timeTrialInfos["tf_" + track].Split(new char[1] { ';' });
		character = (ECharacter)Enum.Parse(typeof(ECharacter), array[0]);
		kart = (ECharacter)Enum.Parse(typeof(ECharacter), array[1]);
		custom = array[2];
		hat = array[3];
	}

	public void GetTimeTrial(string track, ref string time, ref ECharacter character, ref ECharacter kart, ref string custom, ref string hat)
	{
		GetTimeTrialRecord(track, ref time);
		GetTimeTrialInfos(track, ref character, ref kart, ref custom, ref hat);
	}

	public void GetTimeTrial(string track, ref int time, ref ECharacter character, ref ECharacter kart, ref string custom, ref string hat)
	{
		GetTimeTrialRecord(track, ref time);
		GetTimeTrialInfos(track, ref character, ref kart, ref custom, ref hat);
	}

	public void SetTimeTrialRecord(string track, int time)
	{
		string key = "tt_" + track;
		m_timeTrialRecords[key] = time;
		m_gameSave?.SetInt(key, time);
	}

	public void SetTimeTrialInfos(string track, ECharacter character, ECharacter kart, string custom, string hat)
	{
		string key = "tf_" + track;
		string value = string.Format("{0};{1};{2};{3}", new object[4] { character, kart, custom, hat });
		m_timeTrialInfos[key] = value;
		m_gameSave?.SetString(key, value);
	}

	public void SetTimeTrial(string track, int time, ECharacter character, ECharacter kart, string custom, string hat, bool save)
	{
		SetTimeTrialRecord(track, time);
		SetTimeTrialInfos(track, character, kart, custom, hat);
		if (save)
		{
			Save();
		}
	}

	public E_TimeTrialMedal GetMedal(string track, bool isChallenge)
	{
		if (isChallenge && Singleton<ChallengeManager>.Instance.IsActive && Singleton<ChallengeManager>.Instance.GameMode == E_GameModeType.TIME_TRIAL)
		{
			return Singleton<ChallengeManager>.Instance.MedalImposed - 1;
		}
		string key = "tm_" + track;
		return m_timeTrialMedals[key];
	}

	public void SetMedal(string track, E_TimeTrialMedal medal, bool save, bool checkTimeTrialStar)
	{
		string key = "tm_" + track;
		m_timeTrialMedals[key] = medal;
		m_gameSave?.SetInt(key, (int)medal);
		if (save)
		{
			Save();
		}
		if (checkTimeTrialStar && medal == E_TimeTrialMedal.Platinium && !Singleton<GameConfigurator>.Instance.GetPlayerConfig().HasTimeTrialStar)
		{
			CheckTimeTrialStar(checkNew: true);
		}
	}

	public void GetTimeTrialBestTime(string track, ref int time)
	{
		time = m_timeTrialBestTimes["tb_" + track];
	}

	public void GetTimeTrialBestTime(string track, ref string time)
	{
		int time2 = 0;
		GetTimeTrialBestTime(track, ref time2);
		time = TimeSpan.FromMilliseconds((double)time2).FormatRaceTime();
	}

	public void SetTimeTrialBestTime(string track, int time)
	{
		string key = "tb_" + track;
		m_timeTrialBestTimes[key] = time;
		m_gameSave?.SetInt(key, time);
	}

	public bool IsPuzzlePieceUnlocked(string piece)
	{
		return m_puzzlePieces["pp_" + piece];
	}

	public void UnlockPuzzlePiece(string piece, bool save)
	{
		SetBoolPuzzlePiece(piece, value: true, save);
	}

	public void SetBoolPuzzlePiece(string piece, bool value, bool save)
	{
		string key = "pp_" + piece;
		m_puzzlePieces[key] = value;
		m_gameSave?.SetBool(key, value);
		if (save)
		{
			Save();
		}
	}

	public bool IsCombinationAlreadyUsed(int i)
	{
		return m_combinations["comb_" + i];
	}

	public void SetCombinationUsed(int i, bool value, bool save)
	{
		string key = "comb_" + i;
		m_combinations[key] = value;
		m_gameSave?.SetBool(key, value);
		if (save)
		{
			Save();
		}
	}

	public UnlockableItemSate GetComicStripState(string comicStrip)
	{
		if (GamePreferences.UnlockAll.Value)
		{
			return UnlockableItemSate.UNLOCKED;
		}
		return m_comicStrips["ct_" + comicStrip];
	}

	public void SetComicStripState(string comicStrip, UnlockableItemSate state, bool save)
	{
		string key = "ct_" + comicStrip;
		m_comicStrips[key] = state;
		m_gameSave?.SetInt(key, (int)state);
		if (save)
		{
			Save();
		}
	}

	public UnlockableItemSate GetHatState(string hat)
	{
		if (GamePreferences.UnlockAll.Value)
		{
			return UnlockableItemSate.UNLOCKED;
		}
		return m_hats["ht_" + hat];
	}

	public void SetHatState(string hat, UnlockableItemSate state, bool save)
	{
		string key = "ht_" + hat;
		m_hats[key] = state;
		m_gameSave?.SetInt(key, (int)state);
		if (save)
		{
			Save();
		}
	}

	public List<string> GetAvailableHats(ERarity rarity, bool includeDefault)
	{
		List<string> hats = GkUtils.GetHats(rarity, includeDefault);
		List<string> list = new List<string>();
		foreach (string item in hats)
		{
			if (GetHatState(item) != UnlockableItemSate.HIDDEN)
			{
				list.Add(item);
			}
		}
		return list;
	}

	public List<string> GetUnlockedHats(ERarity rarity, bool includeDefault)
	{
		List<string> hats = GkUtils.GetHats(rarity, includeDefault);
		List<string> list = new List<string>();
		foreach (string item in hats)
		{
			if (GetHatState(item) >= UnlockableItemSate.NEWUNLOCKED)
			{
				list.Add(item);
			}
		}
		return list;
	}

	public List<string> GetDefaultsAvailableHats()
	{
		List<string> hats = GkUtils.GetHats(pIncludeDefault: true);
		List<string> list = new List<string>();
		foreach (string item in hats)
		{
			if (GetHatState(item) != UnlockableItemSate.HIDDEN)
			{
				list.Add(item);
			}
		}
		return list;
	}

	public UnlockableItemSate GetCustomState(string custom)
	{
		if (GamePreferences.UnlockAll.Value)
		{
			return UnlockableItemSate.UNLOCKED;
		}
		return m_customs["cm_" + custom];
	}

	public void SetCustomState(string custom, UnlockableItemSate state, bool save)
	{
		string key = "cm_" + custom;
		m_customs[key] = state;
		m_gameSave?.SetInt(key, (int)state);
		if (save)
		{
			Save();
		}
	}

	public List<string> GetAvailableCustoms(ERarity rarity, bool includeDefault)
	{
		List<string> customs = GkUtils.GetCustoms(rarity, includeDefault);
		List<string> list = new List<string>();
		foreach (string item in customs)
		{
			if (GetCustomState(item) != UnlockableItemSate.HIDDEN)
			{
				list.Add(item);
			}
		}
		return list;
	}

	public List<string> GetUnlockedCustoms(ERarity rarity, bool includeDefault)
	{
		List<string> customs = GkUtils.GetCustoms(rarity, includeDefault);
		List<string> list = new List<string>();
		foreach (string item in customs)
		{
			if (GetCustomState(item) >= UnlockableItemSate.NEWUNLOCKED)
			{
				list.Add(item);
			}
		}
		return list;
	}

	public List<string> GetDefaultsAvailableCustoms()
	{
		List<string> customs = GkUtils.GetCustoms(includeDefault: true);
		List<string> list = new List<string>();
		foreach (string item in customs)
		{
			if (GetCustomState(item) != UnlockableItemSate.HIDDEN)
			{
				list.Add(item);
			}
		}
		return list;
	}

	public UnlockableItemSate GetCharacterState(ECharacter character)
	{
		if (GamePreferences.UnlockAll.Value)
		{
			return UnlockableItemSate.UNLOCKED;
		}
		return m_characters["ch_" + character];
	}

	public void SetCharacterState(ECharacter character, UnlockableItemSate state, bool save)
	{
		string key = "ch_" + character;
		m_characters[key] = state;
		m_gameSave?.SetInt(key, (int)state);
		if (save)
		{
			Save();
		}
	}

	public UnlockableItemSate GetKartState(ECharacter kart)
	{
		if (GamePreferences.UnlockAll.Value)
		{
			return UnlockableItemSate.UNLOCKED;
		}
		return m_karts["kt_" + kart];
	}

	public void SetKartState(ECharacter kart, UnlockableItemSate state, bool save)
	{
		string key = "kt_" + kart;
		m_karts[key] = state;
		m_gameSave?.SetInt(key, (int)state);
		if (save)
		{
			Save();
		}
	}

	public List<ECharacter> GetAvailableKarts()
	{
		List<ECharacter> karts = GkUtils.GetKarts();
		List<ECharacter> list = new List<ECharacter>();
		foreach (ECharacter item in karts)
		{
			if (GetKartState(item) == UnlockableItemSate.LOCKED)
			{
				list.Add(item);
			}
		}
		return list;
	}

	public List<string> GetAvailableRewardKarts()
	{
		List<string> list = new List<string>();
		string[] names = Enum.GetNames(typeof(ECharacter));
		foreach (string item in names)
		{
			list.Add(item);
		}
		return list;
	}

	public string DifficultyToString(Difficulty difficulty)
	{
		return difficulty switch
		{
			Difficulty.EASY => "_Easy", 
			Difficulty.NORMAL => "_Normal", 
			Difficulty.HARD => "_Hard", 
			_ => "_Normal", 
		};
	}

	public int GetRank(string championShip, Difficulty difficulty)
	{
		return m_championShipsRecords["cr_" + championShip + DifficultyToString(difficulty)];
	}

	public void SetRank(string championShip, int rank, Difficulty difficulty, bool save)
	{
		string text = DifficultyToString(difficulty);
		string key = "cr_" + championShip + text;
		m_championShipsRecords[key] = rank;
		m_gameSave?.SetInt(key, rank);
		if (save)
		{
			Save();
		}
		if (Application.isPlaying && rank == 0)
		{
			PlayerConfig playerConfig = Singleton<GameConfigurator>.Instance.GetPlayerConfig();
			if (difficulty == Difficulty.EASY && !playerConfig.HasEasyChampionShipStar)
			{
				CheckEasyChampionShipStar(checkNew: true);
			}
			else if (difficulty == Difficulty.NORMAL && !playerConfig.HasNormalChampionShipStar)
			{
				CheckNormalChampionShipStar(checkNew: true);
			}
			else if (difficulty == Difficulty.HARD && !playerConfig.HasHardChampionShipStar)
			{
				CheckHardChampionShipStar(checkNew: true);
			}
		}
	}

	public UnlockableItemSate GetChampionShipState(string championShip, Difficulty difficulty)
	{
		if (GamePreferences.UnlockAll.Value)
		{
			return UnlockableItemSate.UNLOCKED;
		}
		string text = DifficultyToString(difficulty);
		string key = "cs_" + championShip + text;
		return m_championsShips[key];
	}

	public void SetChampionShipState(string championShip, Difficulty difficulty, UnlockableItemSate state, bool save)
	{
		string text = DifficultyToString(difficulty);
		string key = "cs_" + championShip + text;
		m_championsShips[key] = state;
		m_gameSave?.SetInt(key, (int)state);
		if (save)
		{
			Save();
		}
	}

	public bool GetAchievementUnlock(AllAchievements achievement)
	{
		string key = "ach_" + achievement;
		return m_achievements[key].Item1;
	}

	public int GetAchievementProgression(AllAchievements achievement)
	{
		string key = "ach_" + achievement;
		return m_achievements[key].Item2;
	}

	public void SetAchievementUnlock(AllAchievements achievement, bool unlock, bool save)
	{
		string text = "ach_" + achievement;
		m_achievements[text].Item1 = unlock;
		m_gameSave?.SetBool(text + "_unlock", unlock);
		if (save)
		{
			Save();
		}
	}

	public void SetAchievementProgression(AllAchievements achievement, int progression, bool save)
	{
		string text = "ach_" + achievement;
		m_achievements[text].Item2 = progression;
		m_gameSave?.SetInt(text + "_progression", progression);
		if (save)
		{
			Save();
		}
	}

	public void SetAchievementUnlockAndProgression(AllAchievements achievement, bool unlocked, int progression, bool save)
	{
		SetAchievementUnlock(achievement, unlocked, save);
		SetAchievementProgression(achievement, progression, save);
	}

	public void CheckEasyChampionShipStar(bool checkNew)
	{
		bool flag = CheckChampionShipStar("_Easy");
		if ((checkNew && !Singleton<GameConfigurator>.Instance.GetPlayerConfig().HasEasyChampionShipStar) & flag)
		{
			Singleton<RewardManager>.Instance.WinEasyChampionShipStar();
		}
		Singleton<GameConfigurator>.Instance.GetPlayerConfig().HasEasyChampionShipStar = flag;
	}

	public void CheckNormalChampionShipStar(bool checkNew)
	{
		bool flag = CheckChampionShipStar("_Normal");
		if ((checkNew && !Singleton<GameConfigurator>.Instance.GetPlayerConfig().HasNormalChampionShipStar) & flag)
		{
			Singleton<RewardManager>.Instance.WinNormalChampionShipStar();
		}
		Singleton<GameConfigurator>.Instance.GetPlayerConfig().HasNormalChampionShipStar = flag;
	}

	public void CheckHardChampionShipStar(bool checkNew)
	{
		bool flag = CheckChampionShipStar("_Hard");
		if ((checkNew && !Singleton<GameConfigurator>.Instance.GetPlayerConfig().HasHardChampionShipStar) & flag)
		{
			Singleton<RewardManager>.Instance.WinHardChampionShipStar();
		}
		Singleton<GameConfigurator>.Instance.GetPlayerConfig().HasHardChampionShipStar = flag;
	}

	public void CheckTimeTrialStar(bool checkNew)
	{
		int num = 0;
		foreach (KeyValuePair<string, E_TimeTrialMedal> timeTrialMedal in m_timeTrialMedals)
		{
			if (timeTrialMedal.Value == E_TimeTrialMedal.Platinium)
			{
				num++;
			}
		}
		bool flag = num == 16;
		if ((checkNew && !Singleton<GameConfigurator>.Instance.GetPlayerConfig().HasTimeTrialStar) & flag)
		{
			Singleton<RewardManager>.Instance.WinTimeTrialStar();
		}
		Singleton<GameConfigurator>.Instance.GetPlayerConfig().HasTimeTrialStar = flag;
	}

	public void CheckEndStar(bool checkNew)
	{
		PlayerConfig playerConfig = Singleton<GameConfigurator>.Instance.GetPlayerConfig();
		bool flag = playerConfig.HasEasyChampionShipStar && playerConfig.HasNormalChampionShipStar && playerConfig.HasHardChampionShipStar && playerConfig.HasTimeTrialStar;
		if (flag)
		{
			foreach (KeyValuePair<string, bool> puzzlePiece in m_puzzlePieces)
			{
				flag = flag && puzzlePiece.Value;
			}
			foreach (KeyValuePair<string, UnlockableItemSate> hat in m_hats)
			{
				flag = flag && (hat.Value == UnlockableItemSate.NEWUNLOCKED || hat.Value == UnlockableItemSate.UNLOCKED);
			}
			foreach (KeyValuePair<string, UnlockableItemSate> custom in m_customs)
			{
				flag = flag && (custom.Value == UnlockableItemSate.NEWUNLOCKED || custom.Value == UnlockableItemSate.UNLOCKED);
			}
			foreach (KeyValuePair<string, UnlockableItemSate> kart in m_karts)
			{
				flag = flag && (kart.Value == UnlockableItemSate.NEWUNLOCKED || kart.Value == UnlockableItemSate.UNLOCKED);
			}
		}
		if ((checkNew && !playerConfig.HasEndStar) & flag)
		{
			Singleton<RewardManager>.Instance.WinEndStar();
		}
		playerConfig.HasEndStar = flag;
	}

	public void Reset()
	{
		File.Delete(m_gameSave.FilePath);
	}

	public void SaveUnlockedField(string key, int value)
	{
		m_gameSave?.SetInt(key, value);
	}

	protected override void LoadCallback(GameSave gameSave, Action<GameSave> loadCallback)
	{
		m_gameSave = gameSave;
		PlayerGameEntities.Init(OnInitPlayerGameEntitiesCallback);
		m_newsPopupShown = m_gameSave != null && m_gameSave.GetBool("popup_news_");
		SetNewsPopupShown(m_newsPopupShown, pSave: false);
		base.LoadCallback(gameSave, loadCallback);
	}

	private void OnInitPlayerGameEntitiesCallback()
	{
		m_pseudo = ((m_gameSave != null) ? m_gameSave.GetString("PSEUDO", "") : "");
		string text = string.Format("{0};{1};{2};{3}", new object[4]
		{
			ECharacter.GARFIELD,
			ECharacter.GARFIELD,
			"KGC_Default",
			"G_DefaultHat"
		});
		m_playerConfig = ((m_gameSave != null) ? m_gameSave.GetString("CONFIG", text) : text);
		m_showTuto = m_gameSave != null && m_gameSave.GetBool("SHOWTUTO", defaultValue: false);
		m_firstTime = m_gameSave == null || m_gameSave.GetBool("FIRSTTIME", defaultValue: true);
		m_askRating = ((m_gameSave != null) ? m_gameSave.GetInt("ASKRATING", 0) : 0);
		m_isPremium = m_gameSave == null || m_gameSave.GetBool("ISPREMIUM", defaultValue: true);
		m_askSharing = m_gameSave == null || m_gameSave.GetBool("ASKSHARING", defaultValue: true);
		m_coins = ((m_gameSave != null) ? m_gameSave.GetInt("coins", 400) : 400);
		m_collectedCoins = ((m_gameSave != null) ? m_gameSave.GetInt("col_coins", 0) : 0);
		string[] tracks = PlayerGameEntities.TrackList.Tracks;
		foreach (string text2 in tracks)
		{
			string text3 = "ct_" + text2;
			int value = ((m_gameSave != null) ? m_gameSave.GetInt(text3, 0) : 0);
			if (!m_comicStrips.ContainsKey(text3))
			{
				m_comicStrips.Add(text3, (UnlockableItemSate)value);
			}
			else
			{
				Log.Error("Already contains comic strips key : " + text3);
			}
			for (int j = 0; j < 3; j++)
			{
				string text4 = "pp_" + text2 + "_" + j;
				bool value2 = m_gameSave != null && m_gameSave.GetBool(text4, defaultValue: false);
				if (!m_puzzlePieces.ContainsKey(text4))
				{
					m_puzzlePieces.Add(text4, value2);
				}
				else
				{
					Log.Error("Already contains puzzle piece key : " + text4);
				}
			}
			string text5 = "tt_" + text2;
			int value3 = ((m_gameSave != null) ? m_gameSave.GetInt(text5, -1) : (-1));
			if (!m_timeTrialRecords.ContainsKey(text5))
			{
				m_timeTrialRecords.Add(text5, value3);
			}
			else
			{
				Log.Error("Already contains time trials records key : " + text5);
			}
			string text6 = text5.Replace("tt_", "tf_");
			string text7 = string.Format("{0};{1};{2};{3}", new object[4]
			{
				ECharacter.NONE,
				ECharacter.NONE,
				"None",
				"None"
			});
			string value4 = ((m_gameSave != null) ? m_gameSave.GetString(text6, text7) : text7);
			if (!m_timeTrialInfos.ContainsKey(text6))
			{
				m_timeTrialInfos.Add(text6, value4);
			}
			else
			{
				Log.Error("Already contains time trials infos key : " + text6);
			}
			string text8 = text5.Replace("tt_", "tb_");
			int value5 = ((m_gameSave != null) ? m_gameSave.GetInt(text8, -1) : (-1));
			if (!m_timeTrialBestTimes.ContainsKey(text8))
			{
				m_timeTrialBestTimes.Add(text8, value5);
			}
			else
			{
				Log.Error("Already contains time trials records key : " + text8);
			}
			string key = text5.Replace("tt_", "tm_");
			int value6 = ((m_gameSave != null) ? m_gameSave.GetInt(key, 0) : 0);
			m_timeTrialMedals.Add(key, (E_TimeTrialMedal)value6);
		}
		foreach (BonusCustom hat in PlayerGameEntities.HatList)
		{
			string text9 = "ht_" + ((Object)hat).name;
			int value7 = ((m_gameSave != null) ? m_gameSave.GetInt(text9, (int)hat.State) : ((int)hat.State));
			if (!m_hats.ContainsKey(text9))
			{
				m_hats.Add(text9, (UnlockableItemSate)value7);
			}
			else
			{
				Log.Error("Already contains hats key : " + text9);
			}
		}
		foreach (KartCustom kartCustom in PlayerGameEntities.KartCustomList)
		{
			string text10 = "cm_" + ((Object)kartCustom).name;
			int value8 = ((m_gameSave != null) ? m_gameSave.GetInt(text10, (int)kartCustom.State) : ((int)kartCustom.State));
			if (!m_customs.ContainsKey(text10))
			{
				m_customs.Add(text10, (UnlockableItemSate)value8);
			}
			else
			{
				Log.Error("Already contains customs key : " + text10);
			}
		}
		for (int k = 0; k < 8; k++)
		{
			string text11 = "comb_" + k;
			bool value9 = m_gameSave != null && m_gameSave.GetBool(text11, defaultValue: false);
			if (!m_combinations.ContainsKey(text11))
			{
				m_combinations.Add(text11, value9);
			}
			else
			{
				Log.Error("Already contains combination key : " + text11);
			}
		}
		List<ChampionShipData> championShipDataList = PlayerGameEntities.ChampionShipDataList;
		string name = ((Object)championShipDataList[0]).name;
		foreach (ChampionShipData item in championShipDataList)
		{
			string text12 = "cr_" + ((Object)item).name;
			string text13 = text12 + "_Easy";
			int value10 = ((m_gameSave != null) ? m_gameSave.GetInt(text13, -1) : (-1));
			if (!m_championShipsRecords.ContainsKey(text13))
			{
				m_championShipsRecords.Add(text13, value10);
			}
			else
			{
				Log.Error("Already contains easy champion ship records key : " + text13);
			}
			string key2 = text12 + "_Normal";
			int value11 = ((m_gameSave != null) ? m_gameSave.GetInt(key2, -1) : (-1));
			if (!m_championShipsRecords.ContainsKey(key2))
			{
				m_championShipsRecords.Add(key2, value11);
			}
			else
			{
				Log.Error("Already contains normal champion ship records key : " + text12);
			}
			string text14 = text12 + "_Hard";
			int value12 = ((m_gameSave != null) ? m_gameSave.GetInt(text14, -1) : (-1));
			if (!m_championShipsRecords.ContainsKey(text14))
			{
				m_championShipsRecords.Add(text14, value12);
			}
			else
			{
				Log.Error("Already contains hard champion ship records key : " + text14);
			}
			string text15 = "cs_" + ((Object)item).name;
			string text16 = text15 + "_Easy";
			int value13 = ((m_gameSave != null) ? m_gameSave.GetInt(text16, (int)item.EasyState) : ((int)item.EasyState));
			if (!m_championsShips.ContainsKey(text16))
			{
				m_championsShips.Add(text16, (UnlockableItemSate)value13);
			}
			else
			{
				Log.Error("Already contains easy champion ship key : " + text16);
			}
			string text17 = text15 + "_Normal";
			int value14 = ((m_gameSave != null) ? m_gameSave.GetInt(text17, (int)item.NormalState) : ((int)item.NormalState));
			if (!m_championsShips.ContainsKey(text17))
			{
				m_championsShips.Add(text17, (UnlockableItemSate)value14);
			}
			else
			{
				Log.Error("Already contains normal champion ship key : " + text17);
			}
			string text18 = text15 + "_Hard";
			int value15 = ((m_gameSave != null) ? m_gameSave.GetInt(text18, (int)item.HardState) : ((int)item.HardState));
			if (!m_championsShips.ContainsKey(text18))
			{
				m_championsShips.Add(text18, (UnlockableItemSate)value15);
			}
			else
			{
				Log.Error("Already contains hard champion ship key : " + text18);
			}
		}
		for (int l = 0; l < PlayerGameEntities.CharacterList.Count; l++)
		{
			CharacterCarac characterCarac = PlayerGameEntities.CharacterList[l];
			string text19 = characterCarac.Owner.ToString();
			string text20 = "ch_" + text19;
			int value16 = ((m_gameSave != null) ? m_gameSave.GetInt(text20, (int)characterCarac.State) : ((int)characterCarac.State));
			if (!m_characters.ContainsKey(text20))
			{
				m_characters.Add(text20, (UnlockableItemSate)value16);
			}
			else
			{
				Log.Error("Already contains character key : " + text20);
			}
		}
		for (int m = 0; m < PlayerGameEntities.KartList.Count; m++)
		{
			KartCarac kartCarac = PlayerGameEntities.KartList[m];
			string text21 = kartCarac.Owner.ToString();
			string text22 = "kt_" + text21;
			int value17 = ((m_gameSave != null) ? m_gameSave.GetInt(text22, (int)kartCarac.State) : ((int)kartCarac.State));
			if (!m_karts.ContainsKey(text22))
			{
				m_karts.Add(text22, (UnlockableItemSate)value17);
			}
			else
			{
				Log.Error("Already contains kart key : " + text22);
			}
		}
		string text23 = string.Format("{0};{1};{2};{3};{4};{5};{6};{7};{8};{9};{10};{11};{12};{13};{14};{15};{16}", new object[17]
		{
			new DateTime(2000, 1, 1).ToString("ddMMyyyy"),
			E_GameModeType.SINGLE.ToString(),
			EChallengeFirstObjective.FinishAtPosX.ToString(),
			ECharacter.NONE.ToString(),
			EChallengeSingleRaceObjective.EarnXCoins.ToString(),
			EChallengeChampionshipObjective.EarnXCoins.ToString(),
			E_TimeTrialMedal.None.ToString(),
			ECharacter.NONE.ToString(),
			ECharacter.NONE.ToString(),
			name,
			0.ToString(),
			EChallengeState.NotPlayed,
			true.ToString(),
			Difficulty.NORMAL,
			"",
			E_RewardType.Custom,
			ERarity.Base
		});
		m_challenge = ((m_gameSave != null) ? m_gameSave.GetString("chal", text23) : text23);
		for (int n = 0; n < Enum.GetValues(typeof(AllAchievements)).Length; n++)
		{
			AllAchievements allAchievements = (AllAchievements)n;
			string text24 = "ach_" + allAchievements;
			bool pItem = m_gameSave != null && m_gameSave.GetBool(text24 + "_unlock", defaultValue: false);
			int pItem2 = ((m_gameSave != null) ? m_gameSave.GetInt(text24 + "_progression", 0) : 0);
			if (!m_achievements.ContainsKey(text24))
			{
				m_achievements.Add(text24, new Tuple<bool, int>(pItem, pItem2));
			}
			else
			{
				Log.Error("Already contains achievement : " + text24);
			}
		}
	}

	private bool CheckChampionShipStar(string difficulty)
	{
		int num = 0;
		foreach (KeyValuePair<string, int> championShipsRecord in m_championShipsRecords)
		{
			if (championShipsRecord.Key.EndsWith(difficulty) && championShipsRecord.Value == 0)
			{
				num++;
			}
		}
		return num == 4;
	}
}
