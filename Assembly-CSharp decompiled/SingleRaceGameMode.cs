public class SingleRaceGameMode : CommonRaceGameMode
{
	protected override void OnLocalHumanDriverRaceEnded(RcVehicle pVehicle)
	{
		base.OnLocalHumanDriverRaceEnded(pVehicle);
		int rank = pVehicle.RaceStats.GetRank();
		if (Singleton<RewardManager>.Instance.EarnReward(Singleton<GameConfigurator>.Instance.StartScene, rank))
		{
			Singleton<GameSaveManager>.Instance.Save();
		}
		PlayEndOfRaceSound(rank == 0);
	}

	public override void FillResults()
	{
		ComputePlayersRank(bChampionship: false, compareScoreAndNotPosition: true);
		base.FillResults();
	}
}
