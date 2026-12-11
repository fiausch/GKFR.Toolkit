using UnityEngine;

public class ChampionShipGameMode : CommonRaceGameMode
{
	private static int _nbFirstPlace;

	public override void Awake()
	{
		base.Awake();
		m_gameStates[6] = ((Component)this).gameObject.AddComponent<PodiumGameState>();
		m_gameStates[6].GameMode = this;
		((Behaviour)m_gameStates[6]).enabled = false;
	}

	protected override void OnLocalHumanDriverRaceEnded(RcVehicle pVehicle)
	{
		base.OnLocalHumanDriverRaceEnded(pVehicle);
		int rank = pVehicle.RaceStats.GetRank();
		PlayEndOfRaceSound(rank < 3);
	}

	public override void ChooseVehiclesRankForStartLine()
	{
		if (Singleton<GameConfigurator>.Instance.CurrentTrackIndex == 0)
		{
			base.ChooseVehiclesRankForStartLine();
		}
	}

	public override void FillResults()
	{
		if (Singleton<GameConfigurator>.Instance.CurrentTrackIndex == 0)
		{
			_nbFirstPlace = 0;
		}
		ComputePlayersRank(bChampionship: true, compareScoreAndNotPosition: true);
		if (Singleton<GameConfigurator>.Instance.RankingManager.GetScoreData(GetLocalHumanDriver(0).Id).Rank == 0)
		{
			_nbFirstPlace++;
		}
		bool flag = false;
		if (Singleton<GameConfigurator>.Instance.CurrentTrackIndex == Singleton<GameConfigurator>.Instance.ChampionShipData.Tracks.Length - 1)
		{
			int humanChampionshipPos = GetHumanChampionshipPos();
			Singleton<RewardManager>.Instance.PlayerRank = humanChampionshipPos;
			flag = Singleton<RewardManager>.Instance.EndChampionShip(humanChampionshipPos, _nbFirstPlace, save: false);
			foreach (RewardBase reward in Singleton<GameConfigurator>.Instance.ChampionShipData.Rewards)
			{
				if (!((Object)(object)reward == (Object)null))
				{
					bool flag2 = false;
					bool flag3 = Singleton<GameConfigurator>.Instance.ChampionshipPass != null && Singleton<GameConfigurator>.Instance.ChampionshipPass.State != EChampionshipPassState.None && (Object)(object)Singleton<GameConfigurator>.Instance.ChampionshipPass.ChampionshipSelectionned == (Object)(object)Singleton<GameConfigurator>.Instance.ChampionShipData && Singleton<GameConfigurator>.Instance.ChampionshipPass.Difficulty == Singleton<GameConfigurator>.Instance.Difficulty;
					if (reward is RewardChampionShip && (flag3 || GkNetMgr.Instance.IsConnected))
					{
						flag2 = true;
					}
					if (!flag2)
					{
						reward.GiveReward();
					}
				}
			}
			flag = Singleton<RewardManager>.Instance.EarnReward(Singleton<GameConfigurator>.Instance.StartScene, 0, E_TimeTrialMedal.None, 0f, _nbFirstPlace, Singleton<GameConfigurator>.Instance.ChampionShipData.Index);
			_nbFirstPlace = 0;
		}
		if (flag)
		{
			Singleton<GameSaveManager>.Instance.Save();
		}
		base.FillResults();
	}

	protected int GetHumanChampionshipPos()
	{
		return ((ChampionShipScoreData)Singleton<GameConfigurator>.Instance.RankingManager.GetScoreData(GetLocalHumanDriver(0).Id)).ChampionshipPosition;
	}
}
