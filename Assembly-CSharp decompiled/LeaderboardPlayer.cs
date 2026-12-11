using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LeaderboardPlayer : MonoBehaviour
{
	public string PlayerUniqueId = "";

	[Header("Player ranking (right side)")]
	[SerializeField]
	private Image m_rankImage;

	[SerializeField]
	private TextMeshProUGUI m_nameLabel;

	[Header("Player ranking (left side)")]
	[SerializeField]
	private GameObject m_rootRankingGeneric;

	[SerializeField]
	private GameObject m_rootRankingSimplified;

	private Image m_multiplayerRankIconGeneric;

	private TextMeshProUGUI m_multiplayerRankInfosGeneric;

	private TextMeshProUGUI m_RankingCourseScoreGeneric;

	private Image m_multiplayerRankIconSimplified;

	private TextMeshProUGUI m_RankingCourseScoreSimplified;

	[Header("Slots")]
	[SerializeField]
	private Image m_characterSlotImage;

	[SerializeField]
	private Image m_kartSlotImage;

	[SerializeField]
	private Image m_hatSlotImage;

	[SerializeField]
	private Image m_customSlotImage;

	[Header("Points and congrats")]
	[SerializeField]
	private TextMeshProUGUI m_nbPointsLabel;

	[SerializeField]
	private GameObject m_congrats;

	[Header("Background")]
	[SerializeField]
	private Image m_backgroundImage;

	[Header("Xbox")]
	[SerializeField]
	private Image m_selectionImage;

	private Image[] m_slotsBackgroundImages = new Image[4];

	private TextMeshProUGUI m_congratsLabel;

	public int Index { get; set; }

	public int Rank { get; private set; } = -1;

	public bool IsAI { get; private set; }

	public void Show(bool value)
	{
		((Component)this).gameObject.SetActive(value);
		m_rootRankingGeneric.SetActive(value && GkNetMgr.Instance.IsConnected);
		m_rootRankingSimplified.SetActive(false);
	}

	public void SetRank(int rank)
	{
		Rank = rank;
		m_rankImage.sprite = UISprites.RankIcons[rank];
	}

	public void SetName(string name, bool isAi)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		((TMP_Text)m_nameLabel).text = name;
		IsAI = isAi;
		if (isAi)
		{
			((Graphic)m_nameLabel).color = UIColors.AiText;
		}
		else
		{
			((Graphic)m_nameLabel).color = Color.white;
		}
	}

	public void SetSlots(PlayerData data)
	{
		m_characterSlotImage.sprite = UISprites.CharactersFaces[(int)data.Character];
		m_kartSlotImage.sprite = UISprites.KartIcons[(int)data.Kart];
		m_hatSlotImage.sprite = UISprites.HatIcons[data.Hat];
		m_customSlotImage.sprite = UISprites.KartCustomIcons[data.Custom];
		((Behaviour)m_hatSlotImage).enabled = (Object)(object)m_hatSlotImage.sprite != (Object)null;
		((Behaviour)m_customSlotImage).enabled = (Object)(object)m_customSlotImage.sprite != (Object)null;
	}

	public void SetCongrats(bool state, Color color)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		((TMP_Text)m_congratsLabel).text = Localization.instance.Get("HUD_SUCCESS");
		m_congrats.SetActive(state);
		((Graphic)m_congrats.GetComponent<Image>()).color = color;
	}

	public void SetPoints(int nbPoints, Material textMaterial)
	{
		((TMP_Text)m_nbPointsLabel).text = nbPoints.ToString();
		((TMP_Text)m_nbPointsLabel).fontMaterial = textMaterial;
	}

	public void SetMultiplayerRankIconSetActive(bool enabled)
	{
		m_rootRankingSimplified.SetActive(false);
		m_rootRankingGeneric.SetActive(enabled);
	}

	public void SetMultiplayerRank(PlayerData playerData, int courseRankPosition, bool parcitipationPoint = true, bool grandPrixResultScreen = false)
	{
		if (!GkNetMgr.Instance.Players.ContainsKey(playerData.DriverId))
		{
			return;
		}
		int num = GkLeaderboardManager.MultiplayerRankScore.RankValue[courseRankPosition] + (parcitipationPoint ? 1 : 0);
		int incrementedCombinedRank = GkLeaderboardManager.MultiplayerRankScore.GetIncrementedCombinedRank(GkNetMgr.Instance.Players[playerData.DriverId].MultiplayerRankScore, num, incrementRacesFinished: false);
		int racesFinished = GkLeaderboardManager.MultiplayerRankScore.GetRacesFinished(incrementedCombinedRank);
		if (!grandPrixResultScreen)
		{
			m_rootRankingSimplified.gameObject.SetActive(false);
			m_rootRankingGeneric.gameObject.SetActive(true);
			((Component)m_multiplayerRankInfosGeneric).gameObject.SetActive(true);
			((Component)m_multiplayerRankIconGeneric).gameObject.SetActive(racesFinished >= 10);
			if (racesFinished >= 10)
			{
				m_multiplayerRankIconGeneric.sprite = UISprites.MultiplayerRank[GkLeaderboardManager.MultiplayerRankScore.GetAssociatedIconIndex(incrementedCombinedRank)];
				((TMP_Text)m_multiplayerRankInfosGeneric).SetText(GkLeaderboardManager.MultiplayerRankScore.GetPoints(incrementedCombinedRank) + " / " + racesFinished + " ");
			}
			else
			{
				((TMP_Text)m_multiplayerRankInfosGeneric).SetText(racesFinished + " / 10 ");
			}
			((Component)m_RankingCourseScoreGeneric).gameObject.SetActive(racesFinished >= 10);
			((TMP_Text)m_RankingCourseScoreGeneric).SetText("(+" + num + ")");
		}
		else
		{
			bool num2 = racesFinished >= 10 && Singleton<GameConfigurator>.Instance.CurrentTrackIndex == Singleton<GameConfigurator>.Instance.ChampionShipData.Tracks.Length - 1;
			m_rootRankingGeneric.gameObject.SetActive(false);
			if (num2)
			{
				m_rootRankingSimplified.gameObject.SetActive(true);
				((Component)m_multiplayerRankIconSimplified).gameObject.SetActive(false);
				((TMP_Text)m_RankingCourseScoreSimplified).SetText("(+" + num + ")");
			}
			else
			{
				m_rootRankingSimplified.gameObject.SetActive(false);
			}
		}
		if (GkNetMgr.Instance.Players.ContainsKey(playerData.DriverId) && !grandPrixResultScreen)
		{
			GkNetMgr.Instance.Players[playerData.DriverId].MultiplayerRankScore = incrementedCombinedRank;
			if (Singleton<GameConfigurator>.Instance.GetPlayerConfig().PlayerHandle.GetOnlineId() == GkNetMgr.Instance.Players[playerData.DriverId].OnlineId)
			{
				Singleton<GameConfigurator>.Instance.GetPlayerConfig().MultiplayerRankScore = incrementedCombinedRank;
				GkLeaderboardManager.SetMultiplayerRankScore(incrementedCombinedRank);
			}
		}
	}

	public void SetBackgrounds(Sprite background, Sprite slotBackground)
	{
		m_backgroundImage.sprite = background;
		for (int i = 0; i < m_slotsBackgroundImages.Length; i++)
		{
			m_slotsBackgroundImages[i].sprite = slotBackground;
		}
	}

	public void ShowSelected(bool value)
	{
		((Component)m_selectionImage).gameObject.SetActive(value);
	}

	private void Awake()
	{
		m_slotsBackgroundImages[0] = ((Component)((Component)m_characterSlotImage).transform.parent).GetComponent<Image>();
		m_slotsBackgroundImages[1] = ((Component)((Component)m_kartSlotImage).transform.parent).GetComponent<Image>();
		m_slotsBackgroundImages[2] = ((Component)((Component)m_hatSlotImage).transform.parent).GetComponent<Image>();
		m_slotsBackgroundImages[3] = ((Component)((Component)m_customSlotImage).transform.parent).GetComponent<Image>();
		m_congratsLabel = ((Component)m_congrats.transform.GetChild(0)).GetComponent<TextMeshProUGUI>();
		m_rootRankingGeneric.SetActive(false);
		m_rootRankingSimplified.SetActive(false);
		m_RankingCourseScoreSimplified = ((Component)((Component)m_rootRankingSimplified.transform.GetChild(1)).transform.GetChild(0)).GetComponent<TextMeshProUGUI>();
		m_multiplayerRankIconSimplified = ((Component)((Component)m_rootRankingSimplified.transform.GetChild(1)).transform.GetChild(1)).GetComponent<Image>();
		m_multiplayerRankInfosGeneric = ((Component)((Component)m_rootRankingGeneric.transform.GetChild(1)).transform.GetChild(0)).GetComponent<TextMeshProUGUI>();
		m_RankingCourseScoreGeneric = ((Component)((Component)m_rootRankingGeneric.transform.GetChild(1)).transform.GetChild(1)).GetComponent<TextMeshProUGUI>();
		m_multiplayerRankIconGeneric = ((Component)((Component)m_rootRankingGeneric.transform.GetChild(1)).transform.GetChild(2)).GetComponent<Image>();
	}
}
