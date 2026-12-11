using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HD_TrackSelection_Item : MonoBehaviour
{
	private int m_voteCount;

	[SerializeField]
	private Image m_background;

	[Header("Puzzle Part")]
	[SerializeField]
	private GameObject m_puzzleContainer;

	[SerializeField]
	private TextMeshProUGUI m_puzzleText;

	[SerializeField]
	private GameObject m_boardPuzzleFull;

	[SerializeField]
	private GameObject m_boardPuzzle;

	[Header("TimeTrial Part")]
	[SerializeField]
	private GameObject m_timeTrialContainer;

	[SerializeField]
	private TextMeshProUGUI m_timeTrialText;

	[SerializeField]
	private GameObject m_boardTimeNull;

	[SerializeField]
	private GameObject m_boardTime;

	[Header("Multiplayer Part")]
	[SerializeField]
	private GameObject m_vote;

	[SerializeField]
	private Animator m_voteAnim;

	[SerializeField]
	private TextMeshProUGUI m_voteText;

	private TrackId m_trackId = TrackId.NONE;

	private int m_championShipIndex;

	private int m_trackIndex;

	private int m_maxPuzzleValue = 3;

	public TrackId TrackId => m_trackId;

	public int ChampionShipIndex => m_championShipIndex;

	public int TrackIndex => m_trackIndex;

	public void ChangeBackground(Sprite background)
	{
		m_background.sprite = background;
	}

	public void SetTrackIdChampionShipIndexTrackIndex(TrackId trackId, int championshipIndex, int trackIndex)
	{
		m_trackId = trackId;
		m_championShipIndex = championshipIndex;
		m_trackIndex = trackIndex;
	}

	public void ManageShowPuzzlesAndDeactivateTimeTrial()
	{
		if (m_timeTrialContainer.activeSelf)
		{
			m_timeTrialContainer.SetActive(false);
		}
		if (Singleton<GameConfigurator>.Instance.NbLocalPlayers > 1 || GkNetMgr.Instance.IsConnected)
		{
			m_puzzleContainer.SetActive(false);
		}
		else
		{
			m_puzzleContainer.SetActive(true);
		}
	}

	public void ManageShowTimeTrialAndDeactivatePuzzles()
	{
		if (m_puzzleContainer.activeSelf)
		{
			m_puzzleContainer.SetActive(false);
		}
		m_timeTrialContainer.SetActive(true);
	}

	public void UpdatePuzzleText(int value)
	{
		((TMP_Text)m_puzzleText).text = value.ToString();
		if (value == m_maxPuzzleValue)
		{
			if (m_boardPuzzle.activeSelf)
			{
				m_boardPuzzle.SetActive(false);
			}
			m_boardPuzzleFull.SetActive(true);
		}
		else
		{
			if (m_boardPuzzleFull.activeSelf)
			{
				m_boardPuzzleFull.SetActive(false);
			}
			m_boardPuzzle.SetActive(true);
		}
	}

	public void ShowVote(bool isMultiPlayer)
	{
		m_vote.SetActive(isMultiPlayer);
	}

	public void SetVote(int nbrVote)
	{
		if (((Component)m_voteAnim).gameObject.activeSelf)
		{
			if ((nbrVote == 0 && m_voteCount > 0) || (nbrVote == 0 && m_voteCount == 0))
			{
				m_voteAnim.SetTrigger("SelectionVote_off");
			}
			else
			{
				m_voteAnim.ResetTrigger("SelectionVote_off");
				m_voteAnim.SetTrigger("SelectionVote_add");
			}
		}
		m_voteCount = nbrVote;
		((TMP_Text)m_voteText).text = m_voteCount.ToString();
	}

	public void UpdateTimeTrialText(string trackName)
	{
		int time = 0;
		Singleton<GameSaveManager>.Instance.GetTimeTrialRecord(trackName, ref time);
		if ((float)time > 0f)
		{
			if (m_boardTimeNull.activeSelf)
			{
				m_boardTimeNull.SetActive(false);
			}
			m_boardTime.SetActive(true);
		}
		else
		{
			if (m_boardTime.activeSelf)
			{
				m_boardTime.SetActive(false);
			}
			m_boardTimeNull.SetActive(true);
		}
		string text = TimeSpan.FromMilliseconds((double)time).FormatRaceTime();
		((TMP_Text)m_timeTrialText).text = text;
	}
}
