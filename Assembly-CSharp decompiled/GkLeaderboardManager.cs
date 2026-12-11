using System;
using System.Collections.Generic;
using Aube;
using Aube.Relays;
using UnityEngine;

public static class GkLeaderboardManager
{
	public enum Event
	{
		NONE,
		CONNECTION_LOST
	}

	public enum SpecialLeaderboard
	{
		RANKING = 99
	}

	public static class MultiplayerRankScore
	{
		public enum MultiplayerRankLetter
		{
			C_MINUS,
			C,
			C_PLUS,
			B_MINUS,
			B,
			B_PLUS,
			A_MINUS,
			A,
			A_PLUS,
			S_MINUS,
			S,
			S_PLUS
		}

		public enum MultiplayerRankLaurel
		{
			BRONZE,
			SILVER,
			GOLD,
			PLATINE
		}

		public static int[] RankValue = new int[8] { 16, 12, 8, 6, 4, 3, 2, 1 };

		private const int UINT13_MAX = 8191;

		private const int UINT18_MAX = 262143;

		public static void InitializePlayerConfigMultiplayerRankScoreCallback(int rank, bool isSuccess)
		{
			if (isSuccess)
			{
				Singleton<GameConfigurator>.Instance.GetPlayerConfig().MultiplayerRankScore = rank;
				return;
			}
			Singleton<GameConfigurator>.Instance.GetPlayerConfig().MultiplayerRankScore = 0;
			Log.Warning("Couldn't reach leaderboard");
		}

		public static int GetAssociatedIconIndex(int combinedRank)
		{
			int points = GetPoints(combinedRank);
			int racesFinished = GetRacesFinished(combinedRank);
			racesFinished = ((racesFinished <= 0) ? 1 : racesFinished);
			double num = (double)points / (double)racesFinished;
			num = ((num < 1.0) ? 1.0 : num);
			int num2 = (int)((num - 1.0) / 1.25);
			return (num2 > 11) ? 11 : num2;
		}

		public static int CreateCombinedRank(int pts, int racesFinished)
		{
			return (pts << 13) | ((8191 - racesFinished) & 0x1FFF);
		}

		public static int GetPoints(int combinedRank)
		{
			return (combinedRank >> 13) & 0x3FFFF;
		}

		public static int GetIncrementedCombinedRank(int combinedRank, int ptsToAdd, bool incrementRacesFinished = true)
		{
			int num = GetRacesFinished(combinedRank);
			if (GetPoints(combinedRank) + ptsToAdd > 262143)
			{
				return CreateCombinedRank(262143, num);
			}
			if (incrementRacesFinished && num <= 8191)
			{
				num++;
			}
			return CreateCombinedRank(GetPoints(combinedRank) + ptsToAdd, num);
		}

		public static int GetRacesFinished(int combinedRank)
		{
			return (8191 - combinedRank) & 0x1FFF;
		}

		public static int IncrementRacesFinished(int combinedRank)
		{
			return ++combinedRank;
		}
	}

	public delegate void PlayerRank(int rank, bool isSuccess);

	public delegate void WorldRecord(int grandPrixId, int trackId, TimeSpan time, bool isSuccess);

	public delegate void BoardRowsWithPlayer(uint board, LeaderboardManager.LeaderboardRow playerRow, List<LeaderboardManager.LeaderboardRow> rows);

	public delegate void BoardRows(uint board, List<LeaderboardManager.LeaderboardRow> rows);

	private static Relay<Event> m_eventRelay = new Relay<Event>();

	public static void AddScore(int grandPrixId, int trackId, int time, uint encodedCombination)
	{
		if (!((Object)(object)Aube.Singleton<LeaderboardManager>.Instance == (Object)null))
		{
			BasePlayerHandle.PlayerId playerId = Singleton<GameConfigurator>.Instance.GetPlayerConfig().PlayerId;
			Aube.Singleton<LeaderboardManager>.Instance.AddScore(GetBoard(grandPrixId, trackId), playerId, (uint)time, null, encodedCombination);
		}
	}

	public static void GetWorldRecord(int grandPrixId, int trackId, WorldRecord callback)
	{
		if ((Object)(object)Aube.Singleton<LeaderboardManager>.Instance == (Object)null)
		{
			callback(grandPrixId, trackId, default, isSuccess: false);
			return;
		}
		uint board = GetBoard(grandPrixId, trackId);
		BasePlayerHandle.PlayerId playerId = Singleton<GameConfigurator>.Instance.GetPlayerConfig().PlayerId;
		Aube.Singleton<LeaderboardManager>.Instance.GetTopWorldRanking(board, 1u, playerId, (List<LeaderboardManager.LeaderboardRow> rows, bool success) =>
		{
			GetWorldRecordCallback(grandPrixId, trackId, callback, rows, success);
		});
	}

	public static void GetWorldLeaderboardRows(int grandPrixId, int trackId, BoardRowsWithPlayer callback)
	{
		if ((Object)(object)Aube.Singleton<LeaderboardManager>.Instance == (Object)null)
		{
			callback(GetBoard(grandPrixId, trackId), default, new List<LeaderboardManager.LeaderboardRow>());
			return;
		}
		uint board = GetBoard(grandPrixId, trackId);
		BasePlayerHandle.PlayerId playerId = Singleton<GameConfigurator>.Instance.GetPlayerConfig().PlayerId;
		Aube.Singleton<LeaderboardManager>.Instance.GetRankingAround(board, 1u, playerId, (List<LeaderboardManager.LeaderboardRow> rows, bool success) =>
		{
			GetWorldLeaderboardRowsSequel(board, callback, rows, success);
		});
	}

	public static void GetWorldSpecialLeaderboardRows(SpecialLeaderboard ldb, BoardRowsWithPlayer callback)
	{
		if ((Object)(object)Aube.Singleton<LeaderboardManager>.Instance == (Object)null)
		{
			callback(GetSpecialBoard(ldb), default, new List<LeaderboardManager.LeaderboardRow>());
			return;
		}
		uint board = GetSpecialBoard(ldb);
		BasePlayerHandle.PlayerId playerId = Singleton<GameConfigurator>.Instance.GetPlayerConfig().PlayerId;
		Aube.Singleton<LeaderboardManager>.Instance.GetRankingAround(board, 1u, playerId, (List<LeaderboardManager.LeaderboardRow> rows, bool success) =>
		{
			GetWorldLeaderboardRowsSequel(board, callback, rows, success);
		});
	}

	public static void GetFriendLeaderboardRows(int grandPrixId, int trackId, BoardRows callback)
	{
		if ((Object)(object)Aube.Singleton<LeaderboardManager>.Instance == (Object)null)
		{
			callback(GetBoard(grandPrixId, trackId), new List<LeaderboardManager.LeaderboardRow>());
			return;
		}
		uint board = GetBoard(grandPrixId, trackId);
		BasePlayerHandle.PlayerId playerId = Singleton<GameConfigurator>.Instance.GetPlayerConfig().PlayerId;
		Aube.Singleton<LeaderboardManager>.Instance.GetFriendsRanking(board, playerId, (List<LeaderboardManager.LeaderboardRow> rows, bool success) =>
		{
			GetFriendRankingCallback(board, callback, rows, success);
		});
	}

	public static void GetFriendSpecialLeaderboardRows(SpecialLeaderboard ldb, BoardRows callback)
	{
		if ((Object)(object)Aube.Singleton<LeaderboardManager>.Instance == (Object)null)
		{
			callback(GetSpecialBoard(ldb), new List<LeaderboardManager.LeaderboardRow>());
			return;
		}
		uint board = GetSpecialBoard(ldb);
		BasePlayerHandle.PlayerId playerId = Singleton<GameConfigurator>.Instance.GetPlayerConfig().PlayerId;
		Aube.Singleton<LeaderboardManager>.Instance.GetFriendsRanking(board, playerId, (List<LeaderboardManager.LeaderboardRow> rows, bool success) =>
		{
			GetFriendRankingCallback(board, callback, rows, success);
		});
	}

	public static void SetMultiplayerRankScore(int rankScore)
	{
		if (!((Object)(object)Aube.Singleton<LeaderboardManager>.Instance == (Object)null))
		{
			BasePlayerHandle.PlayerId playerId = Singleton<GameConfigurator>.Instance.GetPlayerConfig().PlayerId;
			Aube.Singleton<LeaderboardManager>.Instance.AddScore(GetSpecialBoard(SpecialLeaderboard.RANKING), playerId, (uint)rankScore, null, 0uL);
		}
	}

	public static void GetMultiplayerRank(PlayerRank callback)
	{
		if ((Object)(object)Aube.Singleton<LeaderboardManager>.Instance == (Object)null)
		{
			callback(0, isSuccess: false);
			return;
		}
		BasePlayerHandle.PlayerId playerId = Singleton<GameConfigurator>.Instance.GetPlayerConfig().PlayerId;
		Aube.Singleton<LeaderboardManager>.Instance.GetUserRanking(GetSpecialBoard(SpecialLeaderboard.RANKING), playerId, (LeaderboardManager.LeaderboardRow row, bool success) =>
		{
			GetMultiplayerRankCallBack(callback, playerId, row, success);
		});
	}

	private static void GetMultiplayerRankCallBack(PlayerRank callback, BasePlayerHandle.PlayerId playerId, LeaderboardManager.LeaderboardRow playerRow, bool isSuccess)
	{
		if (isSuccess)
		{
			if (playerRow.data == 0)
			{
				Aube.Singleton<LeaderboardManager>.Instance.AddScore(GetSpecialBoard(SpecialLeaderboard.RANKING), playerId, 65535u, null, 0uL);
				callback?.Invoke(65535, isSuccess: true);
			}
			else
			{
				callback?.Invoke((int)playerRow.data, isSuccess: true);
			}
		}
		else
		{
			Log.Error("Callback unsuccessful : GetPlayerRankCallBack");
			callback?.Invoke(0, isSuccess: false);
		}
	}

	public static void RegisterEventListener(Action<Event> callback, bool register)
	{
		m_eventRelay.RegisterListener(callback, register);
	}

	public static uint GetBoard(int grandPrixId, int trackId)
	{
		return (uint)(grandPrixId * 4 + trackId);
	}

	public static uint GetSpecialBoard(SpecialLeaderboard spBoard)
	{
		return (uint)spBoard;
	}

	private static void GetWorldRecordCallback(int grandPrixId, int trackId, WorldRecord callback, List<LeaderboardManager.LeaderboardRow> playerRows, bool isSuccess)
	{
		if (isSuccess)
		{
			TimeSpan time = ((playerRows.Count == 1) ? TimeSpan.FromMilliseconds((double)(int)playerRows[0].data) : default(TimeSpan));
			callback?.Invoke(grandPrixId, trackId, time, isSuccess: true);
		}
		else
		{
			Log.Error("Callback unsucessful : GetWorldRecordCallback");
			callback?.Invoke(grandPrixId, trackId, default, isSuccess: false);
		}
	}

	private static void GetWorldLeaderboardRowsSequel(uint board, BoardRowsWithPlayer callback, List<LeaderboardManager.LeaderboardRow> aroundRows, bool isSuccess)
	{
		if (isSuccess)
		{
			PlayerConfig playerConfig = Singleton<GameConfigurator>.Instance.GetPlayerConfig();
			LeaderboardManager.LeaderboardRow playerRow = new LeaderboardManager.LeaderboardRow
			{
				rank = 0u
			};
			string onlineId = playerConfig.PlayerHandle.GetOnlineId();
			for (int i = 0; i < aroundRows.Count; i++)
			{
				if (aroundRows[i].playerUniqueId == onlineId)
				{
					playerRow = aroundRows[i];
					break;
				}
			}
			BasePlayerHandle.PlayerId playerId = playerConfig.PlayerId;
			if (playerRow.rank <= 5)
			{
				Aube.Singleton<LeaderboardManager>.Instance.GetTopWorldRanking(board, 7u, playerId, (List<LeaderboardManager.LeaderboardRow> rows, bool success) =>
				{
					GetTop7WorldRankingCallback(board, callback, playerRow, rows, success);
				});
			}
			else
			{
				Aube.Singleton<LeaderboardManager>.Instance.GetTopWorldRanking(board, 4u, playerId, (List<LeaderboardManager.LeaderboardRow> rows, bool success) =>
				{
					GetTop4WorldRankingAndConcatCallback(board, callback, playerRow, aroundRows, rows, success);
				});
			}
		}
		else
		{
			DispatchEvent(Event.CONNECTION_LOST);
			Log.Error("Callback unsucessful : GetWorldLeaderboardRowsSequel");
			callback(board, default, null);
		}
	}

	private static void GetTop7WorldRankingCallback(uint board, BoardRowsWithPlayer callback, LeaderboardManager.LeaderboardRow playerRow, List<LeaderboardManager.LeaderboardRow> rows, bool isSuccess)
	{
		if (isSuccess)
		{
			callback(board, playerRow, rows);
			return;
		}
		DispatchEvent(Event.CONNECTION_LOST);
		Log.Error("Callback unsuccessful : GetTop7WorldRanking");
		callback(board, default, new List<LeaderboardManager.LeaderboardRow>());
	}

	private static void GetTop4WorldRankingAndConcatCallback(uint board, BoardRowsWithPlayer callback, LeaderboardManager.LeaderboardRow playerRow, List<LeaderboardManager.LeaderboardRow> aroundRows, List<LeaderboardManager.LeaderboardRow> rows, bool isSuccess)
	{
		if (isSuccess)
		{
			aroundRows = GetListWithoutDuplicates(aroundRows, rows);
			rows.AddRange(aroundRows);
			callback(board, playerRow, rows);
		}
		else
		{
			DispatchEvent(Event.CONNECTION_LOST);
			Log.Error("Callback unsuccessful : GetTop4WorldRankingAndConcat");
			callback(board, default, new List<LeaderboardManager.LeaderboardRow>());
		}
	}

	private static void GetFriendRankingCallback(uint board, BoardRows callback, List<LeaderboardManager.LeaderboardRow> friends, bool isSuccess)
	{
		if (isSuccess)
		{
			callback(board, friends);
			return;
		}
		DispatchEvent(Event.CONNECTION_LOST);
		Log.Error("Callback unsucessful : GetFriendRankingCallback");
		callback(board, null);
	}

	private static List<LeaderboardManager.LeaderboardRow> GetListWithoutDuplicates(List<LeaderboardManager.LeaderboardRow> listToCheck, List<LeaderboardManager.LeaderboardRow> listForComparison)
	{
		List<LeaderboardManager.LeaderboardRow> list = new List<LeaderboardManager.LeaderboardRow>();
		for (int i = 0; i < listToCheck.Count; i++)
		{
			bool flag = true;
			for (int j = 0; (j < listForComparison.Count) & flag; j++)
			{
				if (listToCheck[i].playerUniqueId == listForComparison[j].playerUniqueId)
				{
					flag = false;
				}
			}
			if (flag)
			{
				list.Add(listToCheck[i]);
			}
		}
		return list;
	}

	private static void DispatchEvent(Event evt)
	{
		m_eventRelay.Dispatch(evt);
	}
}
