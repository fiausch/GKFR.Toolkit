using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LeaderboardRankingItem : MonoBehaviour
{
	[SerializeField]
	private Image m_rankLaurels;

	[SerializeField]
	private Image m_rankImage;

	[SerializeField]
	private TextMeshProUGUI m_rankText;

	[SerializeField]
	private TextMeshProUGUI m_nicknameText;

	[SerializeField]
	private TextMeshProUGUI m_rankInfos;

	[SerializeField]
	private Image m_laurelLeftRankScoreIcon;

	[SerializeField]
	private Image m_RankScoreIcon;

	[SerializeField]
	private Image m_laurelRightRankScoreIcon;

	private LeaderboardTimeTrialItemCommonParameters m_commonParameters;

	private Image m_backgroundImage;

	public LeaderboardRankingInfo Info { get; private set; }

	public void UpdateInfo(LeaderboardRankingInfo newInfo)
	{
		((Component)this).gameObject.SetActive(true);
		Info = newInfo;
		((TMP_Text)m_nicknameText).text = newInfo.nickname;
		UpdateRank(newInfo.rank);
		UpdateColors(newInfo.rowIndex, newInfo.isPlayer, newInfo.isPlayer);
		UpdateMultiplayerRankScore(newInfo.multiplayerRankScore);
	}

	public void ShowNormal()
	{
		UpdateColors(Info.rowIndex, Info.isPlayer, isSelected: false);
	}

	public void ShowSelected()
	{
		UpdateColors(Info.rowIndex, Info.isPlayer, isSelected: true);
	}

	public void Reset()
	{
		((Component)this).gameObject.SetActive(false);
	}

	private void Awake()
	{
		m_commonParameters = ((Component)((Component)this).transform.parent).GetComponent<LeaderboardTimeTrialItemCommonParameters>();
		m_backgroundImage = ((Component)this).GetComponent<Image>();
	}

	private void UpdateRank(int rank)
	{
		bool flag = rank < 3;
		((Component)m_rankImage).gameObject.SetActive(flag);
		((Component)m_rankText).gameObject.SetActive(!flag);
		if (flag)
		{
			Image rankLaurels = m_rankLaurels;
			if (rankLaurels != null)
			{
				((Component)rankLaurels).gameObject.SetActive(rank == 0);
			}
			m_rankImage.sprite = UISprites.RankIcons[rank];
		}
		else
		{
			((TMP_Text)m_rankText).text = (rank + 1).ToString();
		}
	}

	private void UpdateColors(int rowIndex, bool isPlayer, bool isSelected)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		Color backgroundColor;
		Sprite slotBackground;
		if (isSelected)
		{
			m_commonParameters.GetSelectedSprites(out backgroundColor, out slotBackground);
		}
		else if (isPlayer)
		{
			m_commonParameters.GetPlayerSprites(out backgroundColor, out slotBackground);
		}
		else if ((rowIndex + 1) % 2 == 0)
		{
			m_commonParameters.GetEvenSprites(out backgroundColor, out slotBackground);
		}
		else
		{
			m_commonParameters.GetOddSprites(out backgroundColor, out slotBackground);
		}
		((Graphic)m_backgroundImage).color = backgroundColor;
	}

	private void UpdateMultiplayerRankScore(int newScore)
	{
		if (GkLeaderboardManager.MultiplayerRankScore.GetRacesFinished(Info.multiplayerRankScore) >= 10)
		{
			((Component)m_RankScoreIcon).gameObject.SetActive(true);
			((Component)m_laurelLeftRankScoreIcon).gameObject.SetActive(true);
			((Component)m_laurelRightRankScoreIcon).gameObject.SetActive(true);
			int associatedIconIndex = GkLeaderboardManager.MultiplayerRankScore.GetAssociatedIconIndex(Info.multiplayerRankScore);
			m_RankScoreIcon.sprite = UISprites.MultiplayerRank[associatedIconIndex];
			m_laurelLeftRankScoreIcon.sprite = UISprites.MultiplayerLaurel[associatedIconIndex / 3];
			m_laurelRightRankScoreIcon.sprite = UISprites.MultiplayerLaurel[associatedIconIndex / 3];
		}
		else
		{
			((Component)m_RankScoreIcon).gameObject.SetActive(false);
			((Component)m_laurelLeftRankScoreIcon).gameObject.SetActive(false);
			((Component)m_laurelRightRankScoreIcon).gameObject.SetActive(false);
		}
		if (GkLeaderboardManager.MultiplayerRankScore.GetRacesFinished(Info.multiplayerRankScore) >= 10)
		{
			((TMP_Text)m_rankInfos).text = GkLeaderboardManager.MultiplayerRankScore.GetPoints(Info.multiplayerRankScore) + " / " + GkLeaderboardManager.MultiplayerRankScore.GetRacesFinished(Info.multiplayerRankScore);
		}
		else
		{
			((TMP_Text)m_rankInfos).text = Localization.instance.Get("MENU_LEADERBOARD_RANKING_QUALIFYING");
		}
	}
}
