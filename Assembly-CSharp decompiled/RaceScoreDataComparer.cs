using System.Collections.Generic;
using Aube;

internal class RaceScoreDataComparer : IComparer<int>
{
	private Dictionary<int, RaceScoreData> m_raceScores;

	private bool m_compareScoreAndNotPosition;

	public RaceScoreDataComparer(Dictionary<int, RaceScoreData> raceScores, bool compareScoreAndNotPosition)
	{
		m_raceScores = raceScores;
		m_compareScoreAndNotPosition = compareScoreAndNotPosition;
	}

	public int Compare(int driverId1, int driverId2)
	{
		if (driverId1 == driverId2)
		{
			Log.Error("The same driver shouldn't be present twice in the scores data...");
			return 0;
		}
		RaceScoreData raceScoreData = m_raceScores[driverId1];
		RaceScoreData raceScoreData2 = m_raceScores[driverId2];
		if (m_compareScoreAndNotPosition)
		{
			if (raceScoreData.RaceScore != raceScoreData2.RaceScore)
			{
				return raceScoreData2.RaceScore.CompareTo(raceScoreData.RaceScore);
			}
			if (raceScoreData2.IsAI == raceScoreData.IsAI)
			{
				return raceScoreData.PreviousRaceScore.CompareTo(raceScoreData2.PreviousRaceScore);
			}
			if (raceScoreData2.IsAI)
			{
				return raceScoreData2.RaceScore.CompareTo(raceScoreData.RaceScore + 1);
			}
			return raceScoreData2.RaceScore.CompareTo(raceScoreData.RaceScore - 1);
		}
		if (raceScoreData.Rank != raceScoreData2.Rank)
		{
			return raceScoreData.Rank.CompareTo(raceScoreData2.Rank);
		}
		if (raceScoreData2.IsAI)
		{
			return raceScoreData.Rank.CompareTo(raceScoreData2.Rank + 1);
		}
		return raceScoreData.Rank.CompareTo(raceScoreData2.Rank - 1);
	}
}
