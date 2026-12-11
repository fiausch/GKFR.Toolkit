using UnityEngine;

public class HUDEndSingleRace : HUDEndRace
{
	public GameObject FacebookButton;

	public override void Init()
	{
		base.Init();
		FacebookButton.SetActive(false);
	}

	public override void FillPositions()
	{
		base.FillPositions();
		if ((Object)(object)Singleton<GameConfigurator>.Instance.ChampionShipData != (Object)null)
		{
			string arg = Singleton<GameConfigurator>.Instance.ChampionShipData.TracksName[Singleton<GameConfigurator>.Instance.CurrentTrackIndex];
			LabelTitle.text = string.Format(Localization.instance.Get("HUD_DYN_SINGLE_RACE_RESULTS"), arg);
		}
	}

	public override void GetScoreInfos(int position, out int driverId, out int iScore, out int iTotalScore, out bool bEquality)
	{
		RaceScoreData raceScoreData = Singleton<GameConfigurator>.Instance.RankingManager.GetRaceScoreData(position);
		if (position > 0)
		{
			bEquality = raceScoreData.RaceScore == Singleton<GameConfigurator>.Instance.RankingManager.GetRaceScoreData(position - 1).RaceScore;
		}
		else
		{
			bEquality = false;
		}
		driverId = raceScoreData.DriverId;
		iScore = raceScoreData.RaceScore;
		iTotalScore = 0;
	}

	public void OnFacebook()
	{
	}
}
