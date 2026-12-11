using System;
using System.Collections.Generic;
using UnityEngine;

public class ChallengeManager : Singleton<ChallengeManager>
{
	public const int FinishPosNoMonday = 2;

	public const int FinishPosMonday = 1;

	public const int FinishPosForAllMonday = 1;

	public const int FinishPosForAllNoMonday = 2;

	public const int EarnCoinsNoMonday = 5;

	public const int EarnCoinsMonday = 10;

	public const float TimerToShowFailedScreen = 2f;

	private bool m_bIsMonday;

	private EChallengeChampionshipObjective m_eChampionshipObjective;

	private EChallengeFirstObjective m_eFirstObjective;

	private EChallengeSingleRaceObjective m_eSingleRaceObjective;

	private E_GameModeType m_eGameMode;

	private ECharacter m_eCharacterToBeat;

	private ECharacter m_eCharacterImposed;

	private ECharacter m_eKartImposed;

	private BonusCustom m_pHatImposed;

	private KartCustom m_pCustoImposed;

	private int m_iPosToFinish;

	private int m_iPosToFinishForAll;

	private int m_iCoinsToEarn;

	private bool m_bIsChallengeActive;

	private int m_iTrackImposed;

	private ChampionShipData m_pChampionshipImposed;

	private E_TimeTrialMedal m_eMedalImposed;

	private EChallengeState m_eState;

	private float m_iTimer;

	private string m_sReward;

	private E_RewardType m_eRewardType;

	private Difficulty m_eDifficulty;

	private ERarity m_eRarity;

	private bool m_bForceInit;

	private bool m_bSuccesFirstObjective;

	private bool m_bSuccesSecondObjective;

	private bool m_bCurrentFailed;

	public bool IsMonday => m_bIsMonday;

	public bool IsActive => m_bIsChallengeActive;

	public E_GameModeType GameMode => m_eGameMode;

	public bool Success => m_eState == EChallengeState.Succeeded;

	public ChampionShipData ChampionshipData => m_pChampionshipImposed;

	public Difficulty Difficulty => m_eDifficulty;

	public string Reward => m_sReward;

	public E_RewardType RewardType => m_eRewardType;

	public ERarity RewardRarity => m_eRarity;

	public int TrackIndex => m_iTrackImposed;

	public bool SuccessFirstObjective => m_bSuccesFirstObjective;

	public bool SuccessSecondObjective => m_bSuccesSecondObjective;

	public E_TimeTrialMedal MedalImposed => m_eMedalImposed;

	public bool AlreadyPlayed => m_eState != EChallengeState.NotPlayed;

	public bool CurrentSuccess => !m_bCurrentFailed;

	public void ForceInit(bool _Monday)
	{
		m_bForceInit = true;
		Init();
	}

	public void Init()
	{
		string text = DateTime.Today.ToString("ddMMyyyy");
		bool flag = false;
		Singleton<GameSaveManager>.Instance.GetChallengeInfos(out var dateTime, out m_eGameMode, out m_eFirstObjective, out m_eCharacterToBeat, out m_eSingleRaceObjective, out m_eChampionshipObjective, out m_eMedalImposed, out m_eCharacterImposed, out m_eKartImposed, out var championShipData, out m_iTrackImposed, out m_eState, out m_bIsMonday, out m_eDifficulty, out m_sReward, out m_eRewardType, out m_eRarity);
		if (dateTime != text || m_bForceInit)
		{
			flag = true;
			m_bForceInit = false;
		}
		if (flag)
		{
			m_bIsMonday = false;
			m_eGameMode = (E_GameModeType)Singleton<RandomManager>.Instance.Next((int)GameManager.FirstRealGameMode, (int)GameManager.LastRealGameMode);
			m_eDifficulty = ((!m_bIsMonday) ? Difficulty.NORMAL : Difficulty.HARD);
			Singleton<RewardManager>.Instance.GetChallengeReward(m_bIsMonday, ref m_sReward, ref m_eRewardType, ref m_eRarity);
		}
		if (m_eGameMode != E_GameModeType.TIME_TRIAL)
		{
			if (flag)
			{
				m_eFirstObjective = (EChallengeFirstObjective)Random.Range(0, Enum.GetValues(typeof(EChallengeFirstObjective)).Length);
			}
			if (m_eFirstObjective == EChallengeFirstObjective.FinishAtPosX)
			{
				m_iPosToFinish = (m_bIsMonday ? 1 : 2);
			}
			else if (m_eFirstObjective == EChallengeFirstObjective.FinishBeforeX && flag)
			{
				m_eCharacterToBeat = (ECharacter)Random.Range(0, Enum.GetValues(typeof(ECharacter)).Length - 1);
			}
			if (m_eGameMode == E_GameModeType.SINGLE)
			{
				if (flag)
				{
					m_eSingleRaceObjective = (EChallengeSingleRaceObjective)Random.Range(0, Enum.GetValues(typeof(EChallengeSingleRaceObjective)).Length);
				}
			}
			else if (m_eGameMode == E_GameModeType.CHAMPIONSHIP && flag)
			{
				m_eChampionshipObjective = (EChallengeChampionshipObjective)Random.Range(0, Enum.GetValues(typeof(EChallengeChampionshipObjective)).Length);
			}
			if ((m_eGameMode == E_GameModeType.SINGLE && m_eSingleRaceObjective == EChallengeSingleRaceObjective.EarnXCoins) || (m_eGameMode == E_GameModeType.CHAMPIONSHIP && m_eChampionshipObjective == EChallengeChampionshipObjective.EarnXCoins))
			{
				m_iCoinsToEarn = (m_bIsMonday ? 10 : 5);
			}
			else if (m_eChampionshipObjective == EChallengeChampionshipObjective.FinishAllAtPosX)
			{
				m_iPosToFinishForAll = (m_bIsMonday ? 1 : 2);
			}
		}
		else if (m_bIsMonday)
		{
			m_eMedalImposed = E_TimeTrialMedal.Gold;
		}
		else if (flag)
		{
			m_eMedalImposed = (E_TimeTrialMedal)Random.Range(1, Enum.GetValues(typeof(E_TimeTrialMedal)).Length - 1);
		}
		if (m_bIsMonday || (m_eGameMode != E_GameModeType.TIME_TRIAL && m_eFirstObjective == EChallengeFirstObjective.FinishBeforeX))
		{
			if (flag)
			{
				if (m_eGameMode != E_GameModeType.TIME_TRIAL && m_eFirstObjective == EChallengeFirstObjective.FinishBeforeX)
				{
					ChooseOppositeCharacter();
				}
				else
				{
					m_eCharacterImposed = (ECharacter)Random.Range(0, Enum.GetValues(typeof(ECharacter)).Length - 1);
				}
				m_eKartImposed = (ECharacter)Random.Range(0, Enum.GetValues(typeof(ECharacter)).Length - 1);
			}
			foreach (KartCustom kartCustom in PlayerGameEntities.KartCustomList)
			{
				if (((Object)kartCustom).name.Contains("_Def") && kartCustom.Character == m_eKartImposed)
				{
					m_pCustoImposed = kartCustom;
					break;
				}
			}
			foreach (BonusCustom hat in PlayerGameEntities.HatList)
			{
				if (((Object)hat).name.Contains("_Def") && hat.Character == m_eCharacterImposed)
				{
					m_pHatImposed = hat;
					break;
				}
			}
		}
		if (flag)
		{
			m_pChampionshipImposed = null;
			int num = 0;
			while ((Object)(object)m_pChampionshipImposed == (Object)null)
			{
				num++;
				List<ChampionShipData> championShipDataList = PlayerGameEntities.ChampionShipDataList;
				int index = Random.Range(0, championShipDataList.Count);
				if (championShipDataList[index] == null)
				{
					continue;
				}
				ChampionShipData championShipData2 = championShipDataList[index];
				if ((m_eDifficulty == Difficulty.NORMAL && (championShipData2.NormalState == UnlockableItemSate.NEWUNLOCKED || championShipData2.NormalState == UnlockableItemSate.UNLOCKED)) || (m_eDifficulty == Difficulty.HARD && (championShipData2.HardState == UnlockableItemSate.NEWUNLOCKED || championShipData2.HardState == UnlockableItemSate.UNLOCKED)))
				{
					m_pChampionshipImposed = championShipDataList[index];
					if (m_eGameMode != E_GameModeType.CHAMPIONSHIP)
					{
						m_iTrackImposed = Random.Range(0, m_pChampionshipImposed.Tracks.Length);
					}
					else
					{
						m_iTrackImposed = 0;
					}
				}
				if (num >= 20)
				{
					m_pChampionshipImposed = championShipDataList[0];
					if (m_eGameMode != E_GameModeType.CHAMPIONSHIP)
					{
						m_iTrackImposed = Random.Range(0, m_pChampionshipImposed.Tracks.Length);
					}
					else
					{
						m_iTrackImposed = 0;
					}
				}
			}
		}
		else
		{
			foreach (ChampionShipData championShipData3 in PlayerGameEntities.ChampionShipDataList)
			{
				if (((Object)championShipData3).name == championShipData)
				{
					m_pChampionshipImposed = championShipData3;
					break;
				}
			}
		}
		m_pChampionshipImposed.Localize();
		if (flag)
		{
			m_eState = EChallengeState.NotPlayed;
			Singleton<GameSaveManager>.Instance.SetChallengeInfos(m_eGameMode, m_eFirstObjective, m_eCharacterToBeat, m_eSingleRaceObjective, m_eChampionshipObjective, m_eMedalImposed, m_eCharacterImposed, m_eKartImposed, ((Object)m_pChampionshipImposed).name, m_iTrackImposed, m_eState, m_bIsMonday, m_eDifficulty, m_sReward, m_eRewardType, m_eRarity, save: true);
		}
		m_iTimer = 0f;
	}

	public void SetTried()
	{
		if (m_eState == EChallengeState.NotPlayed)
		{
			m_eState = EChallengeState.Failed;
		}
	}

	public void Launch()
	{
		m_bIsChallengeActive = true;
		m_bCurrentFailed = false;
		m_iTimer = 0f;
		m_bSuccesFirstObjective = false;
		m_bSuccesSecondObjective = false;
		if ((m_bIsMonday && m_eGameMode != E_GameModeType.TIME_TRIAL) || (m_eGameMode != E_GameModeType.TIME_TRIAL && m_eFirstObjective == EChallengeFirstObjective.FinishBeforeX))
		{
			PlayerConfig playerConfig = Singleton<GameConfigurator>.Instance.GetPlayerConfig();
			playerConfig.Character = m_eCharacterImposed;
			playerConfig.Kart = m_eKartImposed;
			playerConfig.m_oHat = m_pHatImposed;
			playerConfig.m_oKartCustom = m_pCustoImposed;
		}
		Singleton<GameConfigurator>.Instance.StartScene = m_pChampionshipImposed.Tracks[m_iTrackImposed];
		Singleton<GameConfigurator>.Instance.CurrentTrackIndex = m_iTrackImposed;
		Singleton<GameConfigurator>.Instance.SetChampionshipData(m_pChampionshipImposed, _WithPass: false);
		Singleton<GameConfigurator>.Instance.GameModeType = m_eGameMode;
		Singleton<GameConfigurator>.Instance.Difficulty = m_eDifficulty;
		Singleton<GameSaveManager>.Instance.SetChallengeInfos(m_eGameMode, m_eFirstObjective, m_eCharacterToBeat, m_eSingleRaceObjective, m_eChampionshipObjective, m_eMedalImposed, m_eCharacterImposed, m_eKartImposed, ((Object)m_pChampionshipImposed).name, m_iTrackImposed, m_eState, m_bIsMonday, m_eDifficulty, m_sReward, m_eRewardType, m_eRarity, save: true);
		if ((m_bIsMonday && m_eGameMode != E_GameModeType.TIME_TRIAL) || (m_eGameMode != E_GameModeType.TIME_TRIAL && m_eFirstObjective == EChallengeFirstObjective.FinishBeforeX))
		{
			GameObject.Find("MenuEntryPoint").GetComponent<MenuEntryPoint>().SetState(EMenus.MENU_NONE);
			LoadingManager.LoadLevel(Singleton<GameConfigurator>.Instance.StartScene);
		}
		else
		{
			GameObject.Find("MenuEntryPoint").GetComponent<MenuEntryPoint>().SetState(EMenus.MENU_SELECT_KART, 2);
		}
	}

	public void DeActivate()
	{
		m_bIsChallengeActive = false;
	}

	public void Update()
	{
		if (!m_bCurrentFailed || !(m_iTimer >= 0f))
		{
			return;
		}
		m_iTimer += Time.deltaTime;
		if (m_iTimer >= 2f)
		{
			if ((Object)(object)Singleton<GameManager>.Instance.GameMode != (Object)null)
			{
				Singleton<GameManager>.Instance.GameMode.FailedChallenge();
			}
			m_iTimer = -1f;
		}
	}

	public void CheckSuccess()
	{
		if (m_bCurrentFailed)
		{
			return;
		}
		if (m_eGameMode == E_GameModeType.TIME_TRIAL)
		{
			if (Singleton<GameManager>.Instance.GameMode is TimeTrialGameMode)
			{
				if (!TimeTrialGameMode.BeatTime(m_eMedalImposed))
				{
					ImmediateFailed();
					m_bSuccesFirstObjective = false;
					return;
				}
				m_bSuccesFirstObjective = true;
			}
		}
		else
		{
			m_bSuccesFirstObjective = true;
			m_bSuccesSecondObjective = true;
			bool flag = false;
			int num = -1;
			Kart kart = Singleton<GameManager>.Instance.GameMode.GetLocalHumanDriver(0).Kart;
			if ((Object)(object)kart != (Object)null)
			{
				num = kart.RaceStats.GetRank();
			}
			if (m_eGameMode == E_GameModeType.SINGLE || Singleton<GameConfigurator>.Instance.CurrentTrackIndex == 3)
			{
				if (m_eFirstObjective == EChallengeFirstObjective.FinishBeforeX)
				{
					Kart kart2 = Singleton<GameManager>.Instance.GameMode.GetKart(m_eCharacterToBeat, bOnlyAI: true);
					if ((Object)(object)kart2 != (Object)null && kart2.RaceStats.GetRank() < num)
					{
						flag = true;
						m_bSuccesFirstObjective = false;
					}
				}
				else if (m_eFirstObjective == EChallengeFirstObjective.FinishAtPosX && m_iPosToFinish < num)
				{
					flag = true;
					m_bSuccesFirstObjective = false;
				}
			}
			if (((m_eGameMode == E_GameModeType.SINGLE && m_eSingleRaceObjective == EChallengeSingleRaceObjective.EarnXCoins) || (m_eGameMode == E_GameModeType.CHAMPIONSHIP && m_eChampionshipObjective == EChallengeChampionshipObjective.EarnXCoins)) && Singleton<RewardManager>.Instance.RaceCoins < m_iCoinsToEarn)
			{
				flag = true;
				m_bSuccesSecondObjective = false;
			}
			if (m_eGameMode == E_GameModeType.CHAMPIONSHIP && m_eChampionshipObjective == EChallengeChampionshipObjective.FinishAllAtPosX && m_iPosToFinishForAll < num)
			{
				flag = true;
				m_bSuccesSecondObjective = false;
			}
			if (flag)
			{
				ImmediateFailed();
				return;
			}
		}
		if (m_eGameMode != E_GameModeType.CHAMPIONSHIP || (m_eGameMode == E_GameModeType.CHAMPIONSHIP && Singleton<GameConfigurator>.Instance.CurrentTrackIndex == 3))
		{
			m_eState = EChallengeState.Succeeded;
			Singleton<RewardManager>.Instance.EndChallenge(pSuccess: true, m_sReward, m_eRewardType, m_eRarity);
			Singleton<GameSaveManager>.Instance.SetChallengeInfos(m_eGameMode, m_eFirstObjective, m_eCharacterToBeat, m_eSingleRaceObjective, m_eChampionshipObjective, m_eMedalImposed, m_eCharacterImposed, m_eKartImposed, ((Object)m_pChampionshipImposed).name, m_iTrackImposed, m_eState, m_bIsMonday, m_eDifficulty, m_sReward, m_eRewardType, m_eRarity, save: true);
		}
	}

	public void ImmediateFailed()
	{
		m_bCurrentFailed = true;
		if (m_eState != EChallengeState.Succeeded)
		{
			m_eState = EChallengeState.Failed;
		}
		Singleton<GameSaveManager>.Instance.SetChallengeInfos(m_eGameMode, m_eFirstObjective, m_eCharacterToBeat, m_eSingleRaceObjective, m_eChampionshipObjective, m_eMedalImposed, m_eCharacterImposed, m_eKartImposed, ((Object)m_pChampionshipImposed).name, m_iTrackImposed, m_eState, m_bIsMonday, m_eDifficulty, m_sReward, m_eRewardType, m_eRarity, save: true);
	}

	public void Notify(EChallengeSingleRaceObjective _Objective)
	{
		if (m_eGameMode == E_GameModeType.SINGLE && m_eSingleRaceObjective == _Objective)
		{
			ImmediateFailed();
		}
	}

	public void GetLocalizedObjectives(out string _First, out string _Second)
	{
		_First = null;
		_Second = null;
		if (m_eGameMode == E_GameModeType.TIME_TRIAL)
		{
			_First = Localization.instance.Get("MENU_CHALLENGE_TIMETRIAL") + " " + Localization.instance.Get("MENU_REWARDS_MEDAL" + (int)m_eMedalImposed);
			return;
		}
		if (m_eFirstObjective == EChallengeFirstObjective.FinishAtPosX)
		{
			_First = string.Format(Localization.instance.Get("MENU_CHALLENGE_FIRST_OBJ2"), m_iPosToFinish + 1);
		}
		else if (m_eFirstObjective == EChallengeFirstObjective.FinishBeforeX)
		{
			if (m_eGameMode == E_GameModeType.SINGLE)
			{
				_First = string.Format(Localization.instance.Get("MENU_CHALLENGE_FIRST_OBJ1"), m_eCharacterToBeat.ToString());
			}
			else
			{
				_First = string.Format(Localization.instance.Get("MENU_CHALLENGE_FIRST_OBJ1B"), m_eCharacterToBeat.ToString());
			}
		}
		if (m_eGameMode == E_GameModeType.SINGLE)
		{
			switch (m_eSingleRaceObjective)
			{
			case EChallengeSingleRaceObjective.EarnXCoins:
				_Second = string.Format(Localization.instance.Get("MENU_CHALLENGE_SECOND_OBJ1"), m_iCoinsToEarn);
				break;
			case EChallengeSingleRaceObjective.NoBonus:
				_Second = Localization.instance.Get("MENU_CHALLENGE_SECOND_OBJ3");
				break;
			case EChallengeSingleRaceObjective.NoDrift:
				_Second = Localization.instance.Get("MENU_CHALLENGE_SECOND_OBJ2");
				break;
			case EChallengeSingleRaceObjective.NoFall:
				_Second = Localization.instance.Get("MENU_CHALLENGE_SECOND_OBJ4");
				break;
			}
		}
		else if (m_eGameMode == E_GameModeType.CHAMPIONSHIP)
		{
			switch (m_eChampionshipObjective)
			{
			case EChallengeChampionshipObjective.EarnXCoins:
				_Second = string.Format(Localization.instance.Get("MENU_CHALLENGE_SECOND_OBJ1_2"), m_iCoinsToEarn);
				break;
			case EChallengeChampionshipObjective.FinishAllAtPosX:
				_Second = string.Format(Localization.instance.Get("MENU_CHALLENGE_SECOND_OBJ5"), m_iPosToFinishForAll + 1);
				break;
			}
		}
	}

	public bool GetSomeoneToBeat()
	{
		return m_eFirstObjective == EChallengeFirstObjective.FinishBeforeX;
	}

	public ECharacter GetCharacterToBeat()
	{
		return m_eCharacterToBeat;
	}

	public void ChooseOppositeCharacter()
	{
		switch (m_eCharacterToBeat)
		{
		case ECharacter.ODIE:
		case ECharacter.ARLENE:
		case ECharacter.NERMAL:
			m_eCharacterImposed = ECharacter.GARFIELD;
			break;
		case ECharacter.JON:
			m_eCharacterImposed = ECharacter.LIZ;
			break;
		case ECharacter.LIZ:
			m_eCharacterImposed = ECharacter.JON;
			break;
		case ECharacter.HARRY:
			m_eCharacterImposed = ECharacter.SQUEAK;
			break;
		case ECharacter.SQUEAK:
			m_eCharacterImposed = ECharacter.HARRY;
			break;
		case ECharacter.GARFIELD:
			switch (Random.Range(0, 3))
			{
			case 0:
				m_eCharacterImposed = ECharacter.ARLENE;
				break;
			case 1:
				m_eCharacterImposed = ECharacter.ODIE;
				break;
			case 2:
				m_eCharacterImposed = ECharacter.NERMAL;
				break;
			}
			break;
		}
	}
}
