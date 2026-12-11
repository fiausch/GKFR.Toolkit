public class RaceScoreData
{
	private int m_score;

	private int m_previousRank;

	private int m_previousRankForReset;

	private int m_rank;

	private bool m_isAI;

	private int m_driverId;

	private int m_previousScore;

	public int RaceScore => m_score;

	public bool IsAI
	{
		get
		{
			return m_isAI;
		}
		set
		{
			m_isAI = value;
		}
	}

	public int Rank
	{
		get
		{
			return m_rank;
		}
		set
		{
			m_rank = value;
		}
	}

	public int DriverId => m_driverId;

	public int PreviousRaceScore => m_previousScore;

	public int PreviousRank => m_previousRank;

	public RaceScoreData(int driverId, bool pIsAI)
	{
		m_driverId = driverId;
		m_score = 0;
		m_isAI = pIsAI;
		m_previousRank = 0;
		m_rank = 0;
		m_previousScore = 0;
		m_previousRankForReset = 0;
	}

	public virtual void RestartRace()
	{
		m_score = m_previousScore;
		m_rank = m_previousRank;
		m_previousRank = m_previousRankForReset;
	}

	public void ResetRace()
	{
		m_score = 0;
		m_previousScore = 0;
	}

	public virtual bool SetScore(int iScore)
	{
		if (m_score <= 0)
		{
			m_previousScore = m_score;
			m_score += iScore;
			return true;
		}
		return false;
	}

	public void SetRank(int rank)
	{
		m_previousRankForReset = m_previousRank;
		m_previousRank = m_rank;
		m_rank = rank;
	}
}
