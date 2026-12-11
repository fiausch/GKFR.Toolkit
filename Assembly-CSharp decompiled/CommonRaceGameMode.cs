using System;
using System.Collections.Generic;
using UnityEngine;

public class CommonRaceGameMode : InGameGameMode
{
	public override void Awake()
	{
		base.Awake();
		ChanceDispatcher chanceDispatcher = _chanceDispatcher;
		chanceDispatcher.OnCreatePlayer = (Action<PlayerData>)Delegate.Combine(chanceDispatcher.OnCreatePlayer, new Action<PlayerData>(AddPlayerData));
	}

	public override void Dispose()
	{
		ChanceDispatcher chanceDispatcher = _chanceDispatcher;
		chanceDispatcher.OnCreatePlayer = (Action<PlayerData>)Delegate.Remove(chanceDispatcher.OnCreatePlayer, new Action<PlayerData>(AddPlayerData));
		base.Dispose();
	}

	protected override void OnLocalHumanDriverRaceEnded(RcVehicle pVehicle)
	{
		base.OnLocalHumanDriverRaceEnded(pVehicle);
		PlayFinishAnimsAndSounds(pVehicle);
		Singleton<RewardManager>.Instance.CanUnlockPuzzlePieces(pCanUnlock: true);
	}

	public override void UpdateScores()
	{
		List<Tuple<int, Driver>> list = new List<Tuple<int, Driver>>();
		int num = 0;
		foreach (Driver value in m_drivers.Values)
		{
			RcVehicleRaceStats raceStats = value.Kart.RaceStats;
			if (raceStats.IsRaceEnded())
			{
				int rank = raceStats.GetRank();
				if (rank > num)
				{
					num = rank;
				}
			}
			else
			{
				list.Add(new Tuple<int, Driver>(value.Id, value));
			}
		}
		num++;
		Tuple<int, Driver>[] array = list.ToArray();
		Array.Sort(array, new RankComparer(_aiManager));
		for (int i = 0; i < array.Length; i++)
		{
			int num2 = i + num;
			Tuple<int, Driver> tuple = array[i];
			Kart kart = GetKart(tuple.Item1);
			if (Object.op_Implicit((Object)(object)kart))
			{
				SetDriverScore(kart.GetVehicleId(), Singleton<GameConfigurator>.Instance.GameSettings.ChampionShipScores[num2]);
			}
		}
	}

	public override void ChooseVehiclesRankForStartLine()
	{
		if (!GkNetMgr.Instance.IsDisconnectedOrMasterClient)
		{
			return;
		}
		int num;
		if (GkNetMgr.Instance.IsConnected)
		{
			num = 0;
			foreach (Driver value in Drivers.Values)
			{
				if (value.IsHuman)
				{
					num++;
				}
			}
		}
		else
		{
			num = Singleton<GameConfigurator>.Instance.NbLocalPlayers;
		}
		int num2 = 0;
		int num3 = 0;
		switch (GamePreferences.PlayersPlacementOnStartLine.Value)
		{
		case HumanPlayersPlacement.BACK:
			num2 = 8 - num;
			num3 = 7;
			break;
		case HumanPlayersPlacement.MIXED:
			num2 = 0;
			num3 = 7;
			break;
		case HumanPlayersPlacement.FRONT:
			num2 = 0;
			num3 = num - 1;
			break;
		}
		List<int> list = new List<int>(8);
		for (int i = 0; i < 8; i++)
		{
			list.Add(i);
		}
		foreach (Driver value2 in Drivers.Values)
		{
			if (value2.IsHuman)
			{
				int num4 = -1;
				do
				{
					num4 = list[Singleton<RandomManager>.Instance.Next(list.Count - 1)];
				}
				while (num4 < num2 || num4 > num3);
				SetInitialPlayerRank(value2.Id, num4);
				list.Remove(num4);
			}
		}
		foreach (Driver value3 in Drivers.Values)
		{
			if (value3.IsAi)
			{
				int num5 = list[Singleton<RandomManager>.Instance.Next(list.Count - 1)];
				SetInitialPlayerRank(value3.Id, num5);
				list.Remove(num5);
			}
		}
		ComputePlayersRank(this is ChampionShipGameMode, compareScoreAndNotPosition: false);
	}

	public override void ComputeVehiclesPositionsOnStartLineBasedOnRank()
	{
		GameObject val = GameObject.Find("Start");
		foreach (Driver value2 in m_drivers.Values)
		{
			RaceScoreData scoreData = Singleton<GameConfigurator>.Instance.RankingManager.GetScoreData(value2.Id);
			int num = 8 - scoreData.Rank - 1;
			Transform value = RaycastStartPos(val.transform.GetChild(num));
			StartPositions[value2.Id] = value;
		}
	}

	private Transform RaycastStartPos(Transform t)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		RaycastHit val = default;
		if (Physics.Raycast(t.position + new Vector3(0f, 5f, 0f), -t.up, ref val))
		{
			Debug.DrawRay(t.position + new Vector3(0f, 5f, 0f), -t.up, Color.blue, 500f);
			Debug.DrawRay(val.point, val.normal, Color.red, 500f);
			t.rotation = Quaternion.FromToRotation(t.up, val.normal) * t.rotation;
			((Component)t).transform.position = val.point;
		}
		return t;
	}
}
