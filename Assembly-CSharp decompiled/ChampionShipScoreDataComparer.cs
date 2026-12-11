using System.Collections.Generic;
using Aube;

internal class ChampionShipScoreDataComparer : IComparer<int>
{
	private Dictionary<int, RaceScoreData> m_raceScores;

	public ChampionShipScoreDataComparer(Dictionary<int, RaceScoreData> raceScores)
	{
		m_raceScores = raceScores;
	}

	public int Compare(int driverId1, int driverId2)
	{
		if (driverId1 == driverId2)
		{
			Log.Error("The same driver shouldn't be present twice in the scores data...");
			return 0;
		}
		ChampionShipScoreData championShipScoreData = (ChampionShipScoreData)m_raceScores[driverId1];
		ChampionShipScoreData championShipScoreData2 = (ChampionShipScoreData)m_raceScores[driverId2];
		if (championShipScoreData.ChampionshipScore != championShipScoreData2.ChampionshipScore)
		{
			return championShipScoreData2.ChampionshipScore.CompareTo(championShipScoreData.ChampionshipScore);
		}
		if (championShipScoreData2.IsAI == championShipScoreData.IsAI)
		{
			return championShipScoreData.PreviousChampionshipScore.CompareTo(championShipScoreData2.PreviousChampionshipScore);
		}
		if (championShipScoreData2.IsAI)
		{
			return championShipScoreData2.ChampionshipScore.CompareTo(championShipScoreData.ChampionshipScore + 1);
		}
		return championShipScoreData2.ChampionshipScore.CompareTo(championShipScoreData.ChampionshipScore - 1);
	}
}
