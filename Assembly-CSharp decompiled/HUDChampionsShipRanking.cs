using UnityEngine;

public class HUDChampionsShipRanking : HUDEndRace
{
	public override void FillPositions()
	{
		base.FillPositions();
		if ((Object)(object)Singleton<GameConfigurator>.Instance.ChampionShipData != (Object)null)
		{
			string championShipName = Singleton<GameConfigurator>.Instance.ChampionShipData.ChampionShipName;
			LabelTitle.text = string.Format(Localization.instance.Get("HUD_DYN_CHAMPIONSHIP_GENERAL"), championShipName);
		}
		for (int i = 0; i < PointsToAdd.Count; i++)
		{
			LabelPoint[i].text = PointsToAdd[i] + " pts";
		}
	}

	public override void GetScoreInfos(int iIndex, out int iKartIndex, out int iScore, out int iTotalScore, out bool bEquality)
	{
		ChampionShipScoreData championshipScoreData = Singleton<GameConfigurator>.Instance.RankingManager.GetChampionshipScoreData(iIndex);
		if (LogManager.Instance != null)
		{
			_ = championshipScoreData.IsAI;
		}
		if (iIndex > 0)
		{
			ChampionShipScoreData championshipScoreData2 = Singleton<GameConfigurator>.Instance.RankingManager.GetChampionshipScoreData(iIndex - 1);
			bEquality = championshipScoreData.ChampionshipScore == championshipScoreData2.ChampionshipScore;
		}
		else
		{
			bEquality = false;
		}
		iKartIndex = championshipScoreData.DriverId;
		iScore = championshipScoreData.ChampionshipScore;
		iTotalScore = 0;
	}

	public override int GetTrackIndex()
	{
		return Singleton<GameConfigurator>.Instance.CurrentTrackIndex - 1;
	}

	public override void Update()
	{
	}
}
