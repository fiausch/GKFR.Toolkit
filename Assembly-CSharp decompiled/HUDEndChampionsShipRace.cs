using UnityEngine;

public class HUDEndChampionsShipRace : HUDEndRace
{
	public override void FillPositions()
	{
		base.FillPositions();
		if ((Object)(object)Singleton<GameConfigurator>.Instance.ChampionShipData != (Object)null)
		{
			string championShipName = Singleton<GameConfigurator>.Instance.ChampionShipData.ChampionShipName;
			LabelTitle.text = string.Format(Localization.instance.Get("HUD_DYN_CHAMPIONSHIP_ROUND"), championShipName, Singleton<GameConfigurator>.Instance.CurrentTrackIndex);
		}
	}

	public override void GetScoreInfos(int iIndex, out int iKartIndex, out int iScore, out int iTotalScore, out bool bEquality)
	{
		ChampionShipScoreData championShipScoreData = (ChampionShipScoreData)Singleton<GameConfigurator>.Instance.RankingManager.GetRaceScoreData(iIndex);
		if (iIndex > 0)
		{
			bEquality = championShipScoreData.RaceScore == Singleton<GameConfigurator>.Instance.RankingManager.GetRaceScoreData(iIndex - 1).RaceScore;
		}
		else
		{
			bEquality = false;
		}
		iKartIndex = championShipScoreData.DriverId;
		iScore = championShipScoreData.RaceScore;
		iTotalScore = championShipScoreData.PreviousChampionshipScore;
	}

	public override int GetTrackIndex()
	{
		return Singleton<GameConfigurator>.Instance.CurrentTrackIndex - 1;
	}
}
