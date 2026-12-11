using Aube;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MenuHDPlayerRank : MonoBehaviour
{
	[Header("Unranked")]
	[SerializeField]
	private GameObject m_unrankedRootRank;

	[Header("Ranked")]
	[SerializeField]
	private GameObject m_rankedRootRank;

	[Header("RankIcons")]
	[SerializeField]
	private Image m_playerRankIcon;

	[SerializeField]
	private Image m_playerRankLaurelLeft;

	[SerializeField]
	private Image m_playerRankLaurelRight;

	[SerializeField]
	private bool noRankIcon;

	[Header("Stats")]
	[SerializeField]
	private TextMeshProUGUI m_textPodium;

	[SerializeField]
	private TextMeshProUGUI m_textRace;

	[SerializeField]
	private TextMeshProUGUI m_unrankedCoursesCounter;

	[SerializeField]
	private bool noRankText;

	public void Initialize()
	{
		if (Singleton<GameConfigurator>.Instance.GetPlayerConfig().MultiplayerRankScore == 0)
		{
			GkLeaderboardManager.GetMultiplayerRank(RefreshRankStatsCallback);
		}
		else
		{
			RefreshRankStats();
		}
	}

	private void RefreshRankStats()
	{
		int multiplayerRankScore = Singleton<GameConfigurator>.Instance.GetPlayerConfig().MultiplayerRankScore;
		int racesFinished = GkLeaderboardManager.MultiplayerRankScore.GetRacesFinished(multiplayerRankScore);
		if (racesFinished >= 10)
		{
			m_rankedRootRank.SetActive(true);
			m_unrankedRootRank.SetActive(false);
			int associatedIconIndex = GkLeaderboardManager.MultiplayerRankScore.GetAssociatedIconIndex(multiplayerRankScore);
			if (!noRankIcon)
			{
				m_playerRankIcon.sprite = UISprites.MultiplayerRank[associatedIconIndex];
				m_playerRankLaurelLeft.sprite = UISprites.MultiplayerLaurel[associatedIconIndex / 3];
				m_playerRankLaurelRight.sprite = UISprites.MultiplayerLaurel[associatedIconIndex / 3];
			}
			if (!noRankText)
			{
				((TMP_Text)m_textPodium).text = GkLeaderboardManager.MultiplayerRankScore.GetPoints(multiplayerRankScore).ToString();
				((TMP_Text)m_textRace).text = racesFinished.ToString();
			}
		}
		else
		{
			m_rankedRootRank.SetActive(false);
			m_unrankedRootRank.SetActive(true);
			((TMP_Text)m_unrankedCoursesCounter).text = racesFinished.ToString();
		}
	}

	private void RefreshRankStatsCallback(int rank, bool isSuccess)
	{
		if (isSuccess)
		{
			Singleton<GameConfigurator>.Instance.GetPlayerConfig().MultiplayerRankScore = rank;
			RefreshRankStats();
		}
		else
		{
			Singleton<GameConfigurator>.Instance.GetPlayerConfig().MultiplayerRankScore = 0;
			Log.Warning("Couldn't reach leaderboard during startup");
		}
	}

	private void RefreshIcons()
	{
		int associatedIconIndex = GkLeaderboardManager.MultiplayerRankScore.GetAssociatedIconIndex(Singleton<GameConfigurator>.Instance.GetPlayerConfig().MultiplayerRankScore);
		if (!noRankIcon)
		{
			m_playerRankIcon.sprite = UISprites.MultiplayerRank[associatedIconIndex];
			m_playerRankLaurelLeft.sprite = UISprites.MultiplayerLaurel[associatedIconIndex / 3];
			m_playerRankLaurelRight.sprite = UISprites.MultiplayerLaurel[associatedIconIndex / 3];
		}
	}
}
