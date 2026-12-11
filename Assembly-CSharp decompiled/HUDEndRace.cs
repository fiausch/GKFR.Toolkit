using System.Collections.Generic;
using UnityEngine;

public abstract class HUDEndRace : MonoBehaviour
{
	private float m_fInertia = 0.3f;

	private float m_fDelayCounter;

	private List<UILabel> LabelCharacter = new List<UILabel>();

	protected List<UILabel> LabelPoint = new List<UILabel>();

	private List<float> CurrentPointsAdded = new List<float>();

	protected List<int> PointsToAdd = new List<int>();

	protected List<int> BasePoints = new List<int>();

	private List<UITexturePattern> LabelPosition = new List<UITexturePattern>();

	private List<UITexturePattern> BackgroundPlace = new List<UITexturePattern>();

	private List<UITexturePattern> BackgroundPersonage = new List<UITexturePattern>();

	private List<UITexturePattern> m_CustomRarity = new List<UITexturePattern>();

	private List<UISprite> m_CustomSprite = new List<UISprite>();

	private List<GameObject> m_Custom = new List<GameObject>();

	private List<UITexturePattern> m_HatRarity = new List<UITexturePattern>();

	private List<UISprite> m_HatSprite = new List<UISprite>();

	private List<GameObject> m_Hat = new List<GameObject>();

	private List<UISprite> m_Character = new List<UISprite>();

	private List<UISprite> m_Kart = new List<UISprite>();

	private List<List<GameObject>> m_Stars = new List<List<GameObject>>();

	private List<UITexturePattern> m_PuzzlePieces = new List<UITexturePattern>();

	public UITexturePattern DifficultySprite;

	public UITexturePattern ChampionshipIcon;

	protected UILabel LabelTitle;

	private float m_fElapsedTime;

	public virtual void Init()
	{
		for (int i = 0; i < 8; i++)
		{
			string text = ((Object)((Component)this).gameObject).name + "/Anchor_Center/Panel" + (i + 1) + "place";
			GameObject val = GameObject.Find(text + "/02LabelName");
			LabelCharacter.Add(val.GetComponent<UILabel>());
			GameObject val2 = GameObject.Find(text + "/02LabelPts");
			LabelPoint.Add(val2.GetComponent<UILabel>());
			PointsToAdd.Add(-1);
			CurrentPointsAdded.Add(0f);
			BasePoints.Add(0);
			LabelPosition.Add(GameObject.Find(text + "/02place").GetComponent<UITexturePattern>());
			if ((Object)(object)LabelPosition[i] != (Object)null)
			{
				LabelPosition[i].ChangeTexture(0);
			}
			GameObject val3 = GameObject.Find(text + "/02PersonagePlace");
			BackgroundPlace.Add(val3.GetComponent<UITexturePattern>());
			val3 = GameObject.Find(text + "/02Personage");
			BackgroundPersonage.Add(val3.GetComponent<UITexturePattern>());
			GameObject item = GameObject.Find(text + "/02custom");
			m_Custom.Add(item);
			item = GameObject.Find(text + "/02custom/02custom");
			m_CustomRarity.Add(item.GetComponent<UITexturePattern>());
			item = GameObject.Find(text + "/02custom/02customIcon");
			m_CustomSprite.Add(item.GetComponent<UISprite>());
			GameObject item2 = GameObject.Find(text + "/02hat");
			m_Hat.Add(item2);
			item2 = GameObject.Find(text + "/02hat/02hat");
			m_HatRarity.Add(item2.GetComponent<UITexturePattern>());
			item2 = GameObject.Find(text + "/02hat/02hatIcon");
			m_HatSprite.Add(item2.GetComponent<UISprite>());
			GameObject val4 = GameObject.Find(text + "/02iconpersonage");
			m_Character.Add(val4.GetComponent<UISprite>());
			val4 = GameObject.Find(text + "/02kartIcon");
			m_Kart.Add(val4.GetComponent<UISprite>());
			m_Stars.Add(new List<GameObject>());
			for (int j = 0; j < 5; j++)
			{
				GameObject item3 = GameObject.Find(text + "/stars/02star" + (j + 1));
				m_Stars[i].Add(item3);
			}
		}
		for (int k = 0; k < 3; k++)
		{
			GameObject val5 = GameObject.Find(((Object)((Component)this).gameObject).name + "/Anchor_TopRight/Puzzle" + (k + 1));
			m_PuzzlePieces.Add(val5.GetComponent<UITexturePattern>());
		}
		GameObject val6 = GameObject.Find(((Object)((Component)this).gameObject).name + "/Anchor_Center/TrackPres/Title");
		LabelTitle = val6.GetComponent<UILabel>();
		DifficultySprite.ChangeTexture((int)Singleton<GameConfigurator>.Instance.Difficulty);
		if ((Object)(object)Singleton<GameConfigurator>.Instance.ChampionShipData != (Object)null)
		{
			ChampionshipIcon.ChangeTexture(Singleton<GameConfigurator>.Instance.ChampionShipData.Index);
		}
		m_fElapsedTime = Time.time;
	}

	public virtual void FillPositions()
	{
		int trackIndex = GetTrackIndex();
		string text = Singleton<GameConfigurator>.Instance.ChampionShipData.Tracks[trackIndex];
		foreach (UITexturePattern item in BackgroundPersonage)
		{
			item.ChangeTexture(0);
		}
		foreach (UITexturePattern item2 in BackgroundPlace)
		{
			item2.ChangeTexture(0);
		}
		for (int i = 0; i < 3; i++)
		{
			string piece = text + "_" + i;
			m_PuzzlePieces[i].ChangeTexture(Singleton<GameSaveManager>.Instance.IsPuzzlePieceUnlocked(piece) ? 1 : 0);
		}
		Dictionary<int, PlayerData> playerDataList = Singleton<GameConfigurator>.Instance.PlayerDataList;
		bool bEquality = false;
		for (int j = 0; j < Singleton<GameConfigurator>.Instance.RankingManager.RaceScoreCount(); j++)
		{
			GetScoreInfos(j, out var driverId, out var iScore, out var iTotalScore, out bEquality);
			PlayerData pData = playerDataList[driverId];
			bool bHighlight = Singleton<GameManager>.Instance.GameMode.GetKart(driverId).GetControlType() == RcVehicle.ControlType.Human;
			FillRank(pData, iScore, iTotalScore, j, bEquality, bHighlight);
		}
		if (LogManager.Instance != null)
		{
			m_fElapsedTime = Time.time - m_fElapsedTime;
			if (!(this is HUDChampionsShipRanking) && Singleton<GameConfigurator>.Instance.CurrentTrackIndex >= 0 && Singleton<GameConfigurator>.Instance.CurrentTrackIndex < Singleton<GameConfigurator>.Instance.ChampionShipData.TracksName.Length)
			{
				int id = Singleton<GameManager>.Instance.GameMode.GetLocalHumanDriver(0).Id;
				Singleton<GameConfigurator>.Instance.RankingManager.GetScoreData(id);
				_ = (Object)(object)Singleton<GameManager>.Instance.GameMode.GetDriver(id).GetComponentInChildren<KartHumanController>() != (Object)null;
			}
		}
	}

	private void FillRank(PlayerData pData, int iScore, int iTotalScore, int pPosition, bool pEquality, bool bHighlight)
	{
		if (pData != null)
		{
			Debug.Log((object)Localization.instance.Get("MENU_PERSO_" + pData.Character));
			LabelCharacter[pPosition].text = Localization.instance.Get("MENU_PERSO_" + pData.Character);
			foreach (CharacterCarac character in PlayerGameEntities.CharacterList)
			{
				if (character.Owner == pData.Character)
				{
					m_Character[pPosition].spriteName = character.SpriteName;
					break;
				}
			}
			foreach (KartCarac kart2 in PlayerGameEntities.KartList)
			{
				if (kart2.Owner == pData.Character)
				{
					m_Kart[pPosition].spriteName = kart2.SpriteName;
					break;
				}
			}
			if (pData.Hat.Contains("_Def"))
			{
				m_Hat[pPosition].SetActive(false);
			}
			else
			{
				m_Hat[pPosition].SetActive(true);
				foreach (BonusCustom hat in PlayerGameEntities.HatList)
				{
					if (((Object)hat).name == pData.Hat)
					{
						m_HatSprite[pPosition].spriteName = hat.SpriteName;
						m_HatRarity[pPosition].ChangeTexture((int)hat.Rarity);
						break;
					}
				}
			}
			if (pData.Custom.Contains("_Def"))
			{
				m_Custom[pPosition].SetActive(false);
			}
			else
			{
				m_Custom[pPosition].SetActive(true);
				foreach (KartCustom kartCustom in PlayerGameEntities.KartCustomList)
				{
					if (((Object)kartCustom).name == pData.Custom)
					{
						m_CustomSprite[pPosition].spriteName = kartCustom.SpriteName;
						m_CustomRarity[pPosition].ChangeTexture((int)kartCustom.Rarity);
						break;
					}
				}
			}
			Kart kart = Singleton<GameManager>.Instance.GameMode.GetKart(pData.DriverId);
			if (Object.op_Implicit((Object)(object)kart))
			{
				_ = Singleton<GameConfigurator>.Instance.RankingManager.GetScoreData(kart.GetVehicleId()).IsAI;
			}
			foreach (GameObject item in m_Stars[pPosition])
			{
				item.SetActive(false);
			}
			for (int i = 0; i < pData.NbStars; i++)
			{
				m_Stars[pPosition][i].SetActive(true);
			}
		}
		LabelPoint[pPosition].text = iTotalScore + " pts";
		PointsToAdd[pPosition] = iScore;
		CurrentPointsAdded[pPosition] = iTotalScore;
		BasePoints[pPosition] = iTotalScore;
		if (pEquality && (Object)(object)LabelPosition[pPosition] != (Object)null)
		{
			LabelPosition[pPosition].ChangeTexture(1);
		}
		if (Object.op_Implicit((Object)(object)BackgroundPersonage[pPosition]) && Object.op_Implicit((Object)(object)BackgroundPlace[pPosition]))
		{
			if (bHighlight)
			{
				BackgroundPersonage[pPosition].ChangeTexture(2);
				BackgroundPlace[pPosition].ChangeTexture(2);
			}
			else
			{
				BackgroundPersonage[pPosition].ChangeTexture(pPosition % 2);
				BackgroundPlace[pPosition].ChangeTexture(pPosition % 2);
			}
		}
	}

	public abstract void GetScoreInfos(int iIndex, out int driverId, out int iScore, out int iTotalScore, out bool bEquality);

	public virtual int GetTrackIndex()
	{
		return Singleton<GameConfigurator>.Instance.CurrentTrackIndex;
	}

	public virtual void Update()
	{
		float deltaTime = Time.deltaTime;
		if (PointsToAdd.Count > 0 && m_fDelayCounter < 1f)
		{
			m_fDelayCounter += deltaTime;
		}
		if (!(m_fDelayCounter >= 1f))
		{
			return;
		}
		for (int i = 0; i < PointsToAdd.Count; i++)
		{
			if (PointsToAdd[i] + BasePoints[i] != (int)(CurrentPointsAdded[i] + 0.5f))
			{
				CurrentPointsAdded[i] = Tricks.ComputeInertia(CurrentPointsAdded[i], PointsToAdd[i] + BasePoints[i], m_fInertia, deltaTime);
				LabelPoint[i].text = (int)(CurrentPointsAdded[i] + 0.5f) + " pts";
			}
		}
	}
}
