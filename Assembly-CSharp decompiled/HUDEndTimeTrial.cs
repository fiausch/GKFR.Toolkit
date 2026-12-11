using System;
using System.Collections.Generic;
using UnityEngine;

public class HUDEndTimeTrial : MonoBehaviour
{
	protected List<UILabel> CharacterName = new List<UILabel>();

	protected List<UILabel> RaceTime = new List<UILabel>();

	protected List<GameObject> RecordGO = new List<GameObject>();

	protected UILabel LapTimes;

	public UILabel TrackName;

	public UITexturePattern DifficultySprite;

	public UITexturePattern ChampionshipIcon;

	protected List<GameObject> m_Custom = new List<GameObject>();

	protected List<UISprite> m_CustomSprite = new List<UISprite>();

	protected List<UITexturePattern> m_CustomRarity = new List<UITexturePattern>();

	protected List<UISprite> m_Character = new List<UISprite>();

	protected List<GameObject> m_CharacterGO = new List<GameObject>();

	protected List<UISprite> m_Kart = new List<UISprite>();

	protected List<GameObject> m_KartGO = new List<GameObject>();

	protected List<List<GameObject>> m_Stars = new List<List<GameObject>>();

	protected List<GameObject> Records = new List<GameObject>();

	protected List<UISprite> GuiPerso = new List<UISprite>();

	protected int m_iIndexToFillPlayerData;

	private float m_fElapsedTime;

	public virtual void Awake()
	{
		int nbPlayers = GetNbPlayers();
		for (int i = 0; i < nbPlayers; i++)
		{
			string text = ((Object)((Component)this).gameObject).name + "/Panel/Anchor_Center/Panel" + (i + 1) + "Place";
			GameObject val = GameObject.Find(text + "/Name");
			CharacterName.Add(val.GetComponent<UILabel>());
			GameObject val2 = GameObject.Find(text + "/Time");
			RaceTime.Add(val2.GetComponent<UILabel>());
			GameObject item = GameObject.Find(text + "/RecordText");
			RecordGO.Add(item);
			GameObject val3 = GameObject.Find(text + "/GuiPersonage");
			GuiPerso.Add(val3.GetComponent<UISprite>());
			GameObject item2 = GameObject.Find(text + "/02custom");
			m_Custom.Add(item2);
			item2 = GameObject.Find(text + "/02custom/custom");
			m_CustomRarity.Add(item2.GetComponent<UITexturePattern>());
			item2 = GameObject.Find(text + "/02custom/customIcon");
			m_CustomSprite.Add(item2.GetComponent<UISprite>());
			GameObject val4 = GameObject.Find(text + "/iconpersonage");
			m_CharacterGO.Add(val4);
			m_Character.Add(val4.GetComponent<UISprite>());
			val4 = GameObject.Find(text + "/kartIcon");
			m_KartGO.Add(val4);
			m_Kart.Add(val4.GetComponent<UISprite>());
			m_Stars.Add(new List<GameObject>());
			for (int j = 0; j < 3; j++)
			{
				GameObject item3 = GameObject.Find(text + "/02star" + (j + 1));
				m_Stars[i].Add(item3);
			}
		}
		GameObject val5 = GameObject.Find(((Object)((Component)this).gameObject).name + "/Panel/Anchor_Center/LabelTime");
		if (Object.op_Implicit((Object)(object)val5))
		{
			LapTimes = val5.GetComponent<UILabel>();
		}
		for (int k = 0; k < 3; k++)
		{
			GameObject val6 = GameObject.Find(((Object)((Component)this).gameObject).name + "/Panel/Anchor_Center/RecordLap" + (k + 1));
			if (Object.op_Implicit((Object)(object)val6))
			{
				Records.Add(val6);
			}
		}
		m_iIndexToFillPlayerData = 0;
		m_fElapsedTime = Time.time;
	}

	public virtual void FillStats(Dictionary<int, PlayerData> pPlayerData)
	{
		DifficultySprite.ChangeTexture((int)Singleton<GameConfigurator>.Instance.Difficulty);
		if ((Object)(object)Singleton<GameConfigurator>.Instance.ChampionShipData != (Object)null)
		{
			ChampionshipIcon.ChangeTexture(Singleton<GameConfigurator>.Instance.ChampionShipData.Index);
		}
		if ((Object)(object)Singleton<GameConfigurator>.Instance.ChampionShipData != (Object)null)
		{
			string arg = Singleton<GameConfigurator>.Instance.ChampionShipData.TracksName[Singleton<GameConfigurator>.Instance.CurrentTrackIndex];
			TrackName.text = string.Format(Localization.instance.Get("HUD_DYN_ENDTIMETRIAL_RESULTS"), arg);
		}
		PlayerData value = pPlayerData.Peek().Value;
		if (CharacterName != null)
		{
			CharacterName[m_iIndexToFillPlayerData].text = "";
		}
		foreach (CharacterCarac character in PlayerGameEntities.CharacterList)
		{
			if (character.Owner == value.Character)
			{
				m_Character[m_iIndexToFillPlayerData].spriteName = character.SpriteName;
				break;
			}
		}
		foreach (KartCarac kart in PlayerGameEntities.KartList)
		{
			if (kart.Owner == value.Kart)
			{
				m_Kart[m_iIndexToFillPlayerData].spriteName = kart.SpriteName;
				break;
			}
		}
		if (value.Custom.Contains("_Def"))
		{
			m_Custom[m_iIndexToFillPlayerData].SetActive(false);
		}
		else
		{
			m_Custom[m_iIndexToFillPlayerData].SetActive(true);
			foreach (KartCustom kartCustom in PlayerGameEntities.KartCustomList)
			{
				if (((Object)kartCustom).name == value.Custom)
				{
					m_CustomSprite[m_iIndexToFillPlayerData].spriteName = kartCustom.SpriteName;
					m_CustomRarity[m_iIndexToFillPlayerData].ChangeTexture((int)kartCustom.Rarity);
					break;
				}
			}
		}
		foreach (GameObject item in m_Stars[m_iIndexToFillPlayerData])
		{
			item.SetActive(false);
		}
		for (int i = 0; i < value.NbStars; i++)
		{
			m_Stars[m_iIndexToFillPlayerData][i].SetActive(true);
		}
		Driver localHumanDriver = Singleton<GameManager>.Instance.GameMode.GetLocalHumanDriver(0);
		RcVehicleRaceStats raceStats = localHumanDriver.Kart.RaceStats;
		if (RaceTime != null)
		{
			RaceTime[m_iIndexToFillPlayerData].text = TimeSpan.FromMilliseconds((double)raceStats.GetRaceTime()).FormatRaceTime();
		}
		ShowLapTime(raceStats);
		if (LogManager.Instance != null)
		{
			m_fElapsedTime = Time.time - m_fElapsedTime;
			if (Singleton<GameConfigurator>.Instance.CurrentTrackIndex >= 0 && Singleton<GameConfigurator>.Instance.CurrentTrackIndex < Singleton<GameConfigurator>.Instance.ChampionShipData.TracksName.Length)
			{
				Singleton<GameConfigurator>.Instance.RankingManager.GetScoreData(localHumanDriver.Id);
				Singleton<GameManager>.Instance.GameMode.GetPlayerHud(value.DriverId);
			}
		}
	}

	public virtual int GetNbPlayers()
	{
		return 1;
	}

	public virtual void ShowLapTime(RcVehicleRaceStats pStats)
	{
		if ((Object)(object)LapTimes != (Object)null)
		{
			LapTimes.text = "";
			for (int i = 0; i < 3; i++)
			{
				UILabel lapTimes = LapTimes;
				lapTimes.text = lapTimes.text + (i + 1) + "- " + TimeSpan.FromMilliseconds((double)pStats.GetLapTime(i)).FormatRaceTime();
				if (i < 2)
				{
					LapTimes.text += "\n";
				}
			}
		}
		string startScene = Singleton<GameConfigurator>.Instance.StartScene;
		int time = 0;
		Singleton<GameSaveManager>.Instance.GetTimeTrialRecord(startScene, ref time);
		if (pStats.GetRaceTime() < time || time < 0)
		{
			RecordGO[0].gameObject.SetActive(true);
		}
		else
		{
			RecordGO[0].gameObject.SetActive(false);
		}
		int time2 = 0;
		Singleton<GameSaveManager>.Instance.GetTimeTrialBestTime(startScene, ref time2);
		for (int j = 0; j < 3; j++)
		{
			if ((Object)(object)Records[j] != (Object)null)
			{
				if (pStats.GetLapTime(j) == pStats.GetBestLapTime() && (pStats.GetBestLapTime() < time2 || time2 < 0))
				{
					Records[j].gameObject.SetActive(true);
				}
				else
				{
					Records[j].gameObject.SetActive(false);
				}
			}
		}
	}
}
