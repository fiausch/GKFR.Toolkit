using System;
using System.Collections.Generic;
using UnityEngine;

public class HUDEndTimeTrialMedal : HUDEndTimeTrial
{
	public GameObject[] AlienIcons;

	public GameObject[] UFOIcons;

	private UILabel m_LapTime;

	private GameObject m_LapRecord;

	public override void Awake()
	{
		base.Awake();
		string text = ((Object)((Component)this).gameObject).name + "/Panel/Anchor_Center/";
		GameObject val = GameObject.Find(text + "BestTime");
		m_LapTime = val.GetComponent<UILabel>();
		m_LapRecord = GameObject.Find(text + "BestTimeRecordText");
	}

	public override void FillStats(Dictionary<int, PlayerData> pPlayerData)
	{
		string startScene = Singleton<GameConfigurator>.Instance.StartScene;
		RcVehicleRaceStats raceStats = Singleton<GameManager>.Instance.GameMode.GetLocalHumanDriver(0).Kart.RaceStats;
		TimeTrialConfig timeToBeatFromTrack = TimeTrialConfigsContainer.GetTimeToBeatFromTrack(LoadingManager.LevelToLoad);
		E_TimeTrialMedal medal = Singleton<GameSaveManager>.Instance.GetMedal(startScene, isChallenge: true);
		E_TimeTrialMedal e_TimeTrialMedal = medal;
		if (e_TimeTrialMedal != E_TimeTrialMedal.Platinium)
		{
			e_TimeTrialMedal++;
		}
		int num = 1;
		if (!TimeTrialGameMode.BeatTime(e_TimeTrialMedal))
		{
			m_iIndexToFillPlayerData = 1;
			num = 0;
		}
		base.FillStats(pPlayerData);
		if ((Object)(object)GuiPerso[m_iIndexToFillPlayerData] != (Object)null)
		{
			GuiPerso[m_iIndexToFillPlayerData].spriteName = "GUI_HUD_Select";
		}
		int time = 0;
		Singleton<GameSaveManager>.Instance.GetTimeTrialRecord(startScene, ref time);
		if (raceStats.GetRaceTime() < time || time < 0)
		{
			RecordGO[m_iIndexToFillPlayerData].gameObject.SetActive(true);
		}
		else
		{
			RecordGO[m_iIndexToFillPlayerData].gameObject.SetActive(false);
		}
		RecordGO[num].gameObject.SetActive(false);
		foreach (GameObject item in m_Stars[num])
		{
			item.SetActive(false);
		}
		switch (medal)
		{
		case E_TimeTrialMedal.Platinium:
		{
			int time2 = 0;
			string text = "";
			ECharacter character = ECharacter.NONE;
			ECharacter kart = ECharacter.NONE;
			string custom = "";
			string hat = "";
			Singleton<GameSaveManager>.Instance.GetTimeTrial(startScene, ref time2, ref character, ref kart, ref custom, ref hat);
			CharacterName[num].text = text;
			RaceTime[num].text = TimeSpan.FromMilliseconds((double)time2).FormatRaceTime();
			foreach (CharacterCarac character2 in PlayerGameEntities.CharacterList)
			{
				if (character2.Owner == character)
				{
					m_Character[num].spriteName = character2.SpriteName;
					break;
				}
			}
			foreach (KartCarac kart2 in PlayerGameEntities.KartList)
			{
				if (kart2.Owner == kart)
				{
					m_Kart[num].spriteName = kart2.SpriteName;
					break;
				}
			}
			if (custom.Contains("_Def"))
			{
				m_Custom[num].SetActive(false);
				break;
			}
			m_Custom[num].SetActive(true);
			foreach (KartCustom kartCustom in PlayerGameEntities.KartCustomList)
			{
				if (((Object)kartCustom).name == custom)
				{
					m_CustomSprite[num].spriteName = kartCustom.SpriteName;
					m_CustomRarity[num].ChangeTexture((int)kartCustom.Rarity);
					break;
				}
			}
			break;
		}
		case E_TimeTrialMedal.Gold:
			RaceTime[num].text = TimeSpan.FromMilliseconds((double)timeToBeatFromTrack.Platinium).FormatRaceTime();
			break;
		case E_TimeTrialMedal.Silver:
			RaceTime[num].text = TimeSpan.FromMilliseconds((double)timeToBeatFromTrack.Gold).FormatRaceTime();
			break;
		case E_TimeTrialMedal.Bronze:
			RaceTime[num].text = TimeSpan.FromMilliseconds((double)timeToBeatFromTrack.Silver).FormatRaceTime();
			break;
		case E_TimeTrialMedal.None:
			RaceTime[num].text = TimeSpan.FromMilliseconds((double)timeToBeatFromTrack.Bronze).FormatRaceTime();
			break;
		}
		if (medal != E_TimeTrialMedal.Platinium)
		{
			m_Custom[num].SetActive(false);
			m_CharacterGO[num].SetActive(false);
			m_KartGO[num].SetActive(false);
			UFOIcons[num].SetActive(true);
			AlienIcons[num].SetActive(true);
			CharacterName[num].text = Localization.instance.Get("MENU_TUTO_UFO_TITLE");
		}
		else
		{
			UFOIcons[num].SetActive(false);
			AlienIcons[num].SetActive(false);
		}
	}

	public override int GetNbPlayers()
	{
		return 2;
	}

	public override void ShowLapTime(RcVehicleRaceStats pStats)
	{
		int time = 0;
		string startScene = Singleton<GameConfigurator>.Instance.StartScene;
		Singleton<GameSaveManager>.Instance.GetTimeTrialBestTime(startScene, ref time);
		if (pStats.GetBestLapTime() < time || time < 0)
		{
			m_LapTime.text = TimeSpan.FromMilliseconds((double)pStats.GetBestLapTime()).FormatRaceTime();
			m_LapRecord.SetActive(true);
		}
		else
		{
			m_LapTime.text = TimeSpan.FromMilliseconds((double)time).FormatRaceTime();
			m_LapRecord.SetActive(false);
		}
	}
}
