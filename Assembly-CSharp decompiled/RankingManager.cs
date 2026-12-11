using System;
using System.Collections.Generic;
using Aube;

public class RankingManager
{
	private Dictionary<int, RaceScoreData> m_raceScores = new Dictionary<int, RaceScoreData>();

	private List<int> m_sortedDriverIdsForChampionship = new List<int>();

	private List<int> m_sortedDriverIdsForSingleRace = new List<int>();

	public void Reset()
	{
		m_raceScores.Clear();
		m_sortedDriverIdsForChampionship.Clear();
		m_sortedDriverIdsForSingleRace.Clear();
	}

	public void InitPlayer(int driverId, bool bIsAi)
	{
		if (!m_raceScores.ContainsKey(driverId))
		{
			RaceScoreData raceScoreData = null;
			if (Singleton<GameConfigurator>.Instance.GameModeType == E_GameModeType.CHAMPIONSHIP)
			{
				raceScoreData = new ChampionShipScoreData(driverId, bIsAi);
				m_sortedDriverIdsForChampionship.Add(driverId);
			}
			else
			{
				raceScoreData = new RaceScoreData(driverId, bIsAi);
			}
			m_sortedDriverIdsForSingleRace.Add(driverId);
			m_raceScores.Add(driverId, raceScoreData);
		}
	}

	public void SetDriverScore(int driverId, int iScore)
	{
		m_raceScores[driverId].SetScore(iScore);
	}

	public void RestartRace()
	{
		foreach (RaceScoreData value in m_raceScores.Values)
		{
			value.RestartRace();
		}
	}

	public void ResetRace()
	{
		foreach (RaceScoreData value in m_raceScores.Values)
		{
			value.ResetRace();
		}
	}

	public void ComputePositions(bool bChampionship, bool compareScoreAndNotPosition)
	{
		int[] array = m_sortedDriverIdsForSingleRace.ToArray();
		Array.Sort(array, new RaceScoreDataComparer(m_raceScores, compareScoreAndNotPosition));
		for (int i = 0; i < array.Length; i++)
		{
			int num = array[i];
			m_sortedDriverIdsForSingleRace[i] = num;
			m_raceScores[num].SetRank(i);
		}
		if (bChampionship)
		{
			Array.Sort(array, new ChampionShipScoreDataComparer(m_raceScores));
			for (int j = 0; j < array.Length; j++)
			{
				int num2 = array[j];
				m_sortedDriverIdsForChampionship[j] = num2;
				((ChampionShipScoreData)m_raceScores[num2]).SetChampionShipPosition(j);
			}
		}
	}

	public RaceScoreData GetRaceScoreData(int position)
	{
		if (position >= 0 && position < m_sortedDriverIdsForSingleRace.Count)
		{
			return m_raceScores[m_sortedDriverIdsForSingleRace[position]];
		}
		return null;
	}

	public ChampionShipScoreData GetChampionshipScoreData(int position)
	{
		if (position >= 0 && position < m_sortedDriverIdsForChampionship.Count)
		{
			return (ChampionShipScoreData)m_raceScores[m_sortedDriverIdsForChampionship[position]];
		}
		return null;
	}

	public RaceScoreData GetScoreData(int driverId)
	{
		return m_raceScores[driverId];
	}

	public void SetInitialRank(int driverId, int rank)
	{
		RaceScoreData scoreData = GetScoreData(driverId);
		if (scoreData == null)
		{
			Log.Error("No RaceScoreData for driver id " + driverId);
			return;
		}
		if (scoreData.Rank != 0)
		{
			Log.Warning("RacePosition not 0 for driver id " + driverId + " (probably normal if restarting a race).");
		}
		if (scoreData.PreviousRank != 0)
		{
			Log.Warning("PreviousRacePosition not 0 for driver id " + driverId + " (probably normal if restarting a race).");
		}
		scoreData.SetRank(rank);
	}

	public int RaceScoreCount()
	{
		return m_raceScores.Count;
	}

	public Dictionary<int, RaceScoreData> GetRaceScores()
	{
		return m_raceScores;
	}
}
