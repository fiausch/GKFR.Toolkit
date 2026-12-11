using System;
using System.Collections;
using System.Collections.Generic;
using Steamworks;
using UnityEngine;

namespace Aube;

public class LeaderboardManagerSteam : LeaderboardManager
{
	public string m_LeaderboardNameFormat = "LDB_{0}";

	public override void AddScore(uint board, BasePlayerHandle.PlayerId playerId, uint score, Action<bool> callback, ulong additionalData)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		if (SteamUtils.GetAppID().m_AppId == 480)
		{
			((MonoBehaviour)this).StartCoroutine(AddScoreCoroutine(board, playerId, score / 1000, callback, additionalData));
		}
		else
		{
			((MonoBehaviour)this).StartCoroutine(AddScoreCoroutine(board, playerId, score, callback, additionalData));
		}
	}

	public override void GetBottomWorldRanking(uint board, uint count, BasePlayerHandle.PlayerId playerId, Action<List<LeaderboardRow>, bool> callback)
	{
		throw new NotImplementedException();
	}

	public override void GetFriendsRanking(uint board, BasePlayerHandle.PlayerId playerId, Action<List<LeaderboardRow>, bool> callback)
	{
		((MonoBehaviour)this).StartCoroutine(GetFriendsRankingCoroutine(board, playerId, callback));
	}

	public override void GetRankingAround(uint board, uint aroundCount, BasePlayerHandle.PlayerId playerId, Action<List<LeaderboardRow>, bool> callback)
	{
		((MonoBehaviour)this).StartCoroutine(GetRankingAroundCoroutine(board, aroundCount, playerId, callback));
	}

	public override void GetTopWorldRanking(uint board, uint count, BasePlayerHandle.PlayerId playerId, Action<List<LeaderboardRow>, bool> callback)
	{
		((MonoBehaviour)this).StartCoroutine(GetTopWorldRankingCoroutine(board, count, playerId, callback));
	}

	public override void GetUserRanking(uint board, BasePlayerHandle.PlayerId playerId, Action<LeaderboardRow, bool> callback)
	{
		((MonoBehaviour)this).StartCoroutine(GetUserRankingCoroutine(board, playerId, callback));
	}

	public override void Init()
	{
	}

	private IEnumerator FindLeaderboard(uint board, Action<bool, SteamLeaderboard_t> callback)
	{
		bool error = false;
		SteamLeaderboard_t highScoreLeaderboard = default;
		bool findLeaderboardCallCompleted = false;
		string boardId = m_LeaderboardNameFormat.Replace("{0}", string.Concat(board));
		if (SteamUtils.GetAppID().m_AppId == 480)
		{
			boardId = "Quickest Win";
		}
		SteamAPICall_t val = SteamUserStats.FindLeaderboard(boardId);
		CallResult<LeaderboardFindResult_t>.Create((APIDispatchDelegate<LeaderboardFindResult_t>)null).Set(val, (APIDispatchDelegate<LeaderboardFindResult_t>)((LeaderboardFindResult_t leaderboardFindResult, bool failure) =>
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			if (!failure && leaderboardFindResult.m_bLeaderboardFound == 1)
			{
				highScoreLeaderboard = leaderboardFindResult.m_hSteamLeaderboard;
			}
			else
			{
				error = true;
			}
			findLeaderboardCallCompleted = true;
		}));
		while (!findLeaderboardCallCompleted)
		{
			yield return null;
		}
		if (error)
		{
			Log.Error("Can't find leaderboard " + boardId);
		}
		callback?.Invoke(!error, highScoreLeaderboard);
	}

	private IEnumerator AddScoreCoroutine(uint board, BasePlayerHandle.PlayerId playerId, uint score, Action<bool> callback, ulong additionalData)
	{
		bool error = false;
		SteamLeaderboard_t highScoreLeaderboard = default;
		bool findDone = false;
		yield return FindLeaderboard(board, (bool result, SteamLeaderboard_t leaderboard) =>
		{
			//IL_0004: Unknown result type (might be due to invalid IL or missing references)
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			if (result)
			{
				highScoreLeaderboard = leaderboard;
			}
			else
			{
				error = true;
			}
			findDone = true;
		});
		while (!findDone)
		{
			yield return null;
		}
		if (error)
		{
			yield break;
		}
		LeaderboardScoreUploaded_t leaderboardScore = default;
		bool uploadLeaderboardScoreCallCompleted = false;
		byte[] bytes = BitConverter.GetBytes(additionalData);
		int[] array = new int[2]
		{
			BitConverter.ToInt32(bytes, 0),
			BitConverter.ToInt32(bytes, 4)
		};
		SteamAPICall_t val = SteamUserStats.UploadLeaderboardScore(highScoreLeaderboard, (ELeaderboardUploadScoreMethod)1, (int)score, array, 2);
		CallResult<LeaderboardScoreUploaded_t>.Create((APIDispatchDelegate<LeaderboardScoreUploaded_t>)null).Set(val, (APIDispatchDelegate<LeaderboardScoreUploaded_t>)((LeaderboardScoreUploaded_t scoreUploadedResult, bool failure) =>
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			if (!failure && scoreUploadedResult.m_bSuccess == 1)
			{
				leaderboardScore = scoreUploadedResult;
			}
			else
			{
				error = true;
			}
			uploadLeaderboardScoreCallCompleted = true;
		}));
		while (!uploadLeaderboardScoreCallCompleted)
		{
			yield return null;
		}
		if (error)
		{
			Log.Error("Can't send score");
		}
	}

	private IEnumerator GetUserRankingCoroutine(uint board, BasePlayerHandle.PlayerId playerId, Action<LeaderboardRow, bool> callback)
	{
		LeaderboardRow resultRow = default;
		if (!SteamManager.Initialized)
		{
			callback?.Invoke(resultRow, arg2: false);
			yield break;
		}
		bool error = false;
		SteamLeaderboard_t highScoreLeaderboard = default;
		bool findDone = false;
		yield return FindLeaderboard(board, (bool result, SteamLeaderboard_t leaderboard) =>
		{
			//IL_0004: Unknown result type (might be due to invalid IL or missing references)
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			if (result)
			{
				highScoreLeaderboard = leaderboard;
			}
			else
			{
				error = true;
			}
			findDone = true;
		});
		while (!findDone)
		{
			yield return null;
		}
		if (error)
		{
			callback?.Invoke(resultRow, arg2: false);
			yield break;
		}
		LeaderboardScoresDownloaded_t leaderboardScore = default;
		bool downloadLeaderboardScoreCallCompleted = false;
		CSteamID[] array = new CSteamID[1] { Singleton<PlayerManager>.Instance.GetPlayer<PlayerHandle>(playerId).UserId };
		SteamAPICall_t val = SteamUserStats.DownloadLeaderboardEntriesForUsers(highScoreLeaderboard, array, 1);
		CallResult<LeaderboardScoresDownloaded_t>.Create((APIDispatchDelegate<LeaderboardScoresDownloaded_t>)null).Set(val, (APIDispatchDelegate<LeaderboardScoresDownloaded_t>)((LeaderboardScoresDownloaded_t scoreDownloadResult, bool failure) =>
		{
			//IL_0004: Unknown result type (might be due to invalid IL or missing references)
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			if (!failure)
			{
				leaderboardScore = scoreDownloadResult;
			}
			else
			{
				error = true;
			}
			downloadLeaderboardScoreCallCompleted = true;
		}));
		while (!downloadLeaderboardScoreCallCompleted)
		{
			yield return null;
		}
		if (error)
		{
			Log.Error("Error getting user score");
			callback?.Invoke(resultRow, arg2: false);
			yield break;
		}
		if (leaderboardScore.m_cEntryCount > 0)
		{
			int[] array2 = new int[2];
			LeaderboardEntry_t entry = default;
			if (SteamUserStats.GetDownloadedLeaderboardEntry(leaderboardScore.m_hSteamLeaderboardEntries, 0, ref entry, array2, 2))
			{
				resultRow = GetRowFromData(entry, array2);
			}
		}
		callback?.Invoke(resultRow, arg2: true);
	}

	private IEnumerator GetTopWorldRankingCoroutine(uint board, uint count, BasePlayerHandle.PlayerId playerId, Action<List<LeaderboardRow>, bool> callback)
	{
		List<LeaderboardRow> resultRows = new List<LeaderboardRow>();
		if (!SteamManager.Initialized)
		{
			callback?.Invoke(resultRows, arg2: false);
			yield break;
		}
		bool error = false;
		SteamLeaderboard_t highScoreLeaderboard = default;
		bool findDone = false;
		yield return FindLeaderboard(board, (bool result, SteamLeaderboard_t leaderboard) =>
		{
			//IL_0004: Unknown result type (might be due to invalid IL or missing references)
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			if (result)
			{
				highScoreLeaderboard = leaderboard;
			}
			else
			{
				error = true;
			}
			findDone = true;
		});
		while (!findDone)
		{
			yield return null;
		}
		if (error)
		{
			callback?.Invoke(resultRows, arg2: false);
			yield break;
		}
		LeaderboardScoresDownloaded_t leaderboardScore = default;
		bool downloadLeaderboardScoreCallCompleted = false;
		SteamAPICall_t val = SteamUserStats.DownloadLeaderboardEntries(highScoreLeaderboard, (ELeaderboardDataRequest)0, 1, (int)count);
		CallResult<LeaderboardScoresDownloaded_t>.Create((APIDispatchDelegate<LeaderboardScoresDownloaded_t>)null).Set(val, (APIDispatchDelegate<LeaderboardScoresDownloaded_t>)((LeaderboardScoresDownloaded_t scoreDownloadResult, bool failure) =>
		{
			//IL_0004: Unknown result type (might be due to invalid IL or missing references)
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			if (!failure)
			{
				leaderboardScore = scoreDownloadResult;
			}
			else
			{
				error = true;
			}
			downloadLeaderboardScoreCallCompleted = true;
		}));
		while (!downloadLeaderboardScoreCallCompleted)
		{
			yield return null;
		}
		if (error)
		{
			Log.Error("Error getting users score");
			callback?.Invoke(resultRows, arg2: false);
			yield break;
		}
		LeaderboardEntry_t entry = default;
		for (int num = 0; num < leaderboardScore.m_cEntryCount; num++)
		{
			int[] array = new int[2];
			if (SteamUserStats.GetDownloadedLeaderboardEntry(leaderboardScore.m_hSteamLeaderboardEntries, num, ref entry, array, 2))
			{
				resultRows.Add(GetRowFromData(entry, array));
			}
		}
		callback?.Invoke(resultRows, arg2: true);
	}

	private IEnumerator GetRankingAroundCoroutine(uint board, uint aroundcount, BasePlayerHandle.PlayerId playerId, Action<List<LeaderboardRow>, bool> callback)
	{
		List<LeaderboardRow> resultRows = new List<LeaderboardRow>();
		if (!SteamManager.Initialized)
		{
			callback?.Invoke(resultRows, arg2: false);
			yield break;
		}
		bool error = false;
		SteamLeaderboard_t highScoreLeaderboard = default;
		bool findDone = false;
		yield return FindLeaderboard(board, (bool result, SteamLeaderboard_t leaderboard) =>
		{
			//IL_0004: Unknown result type (might be due to invalid IL or missing references)
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			if (result)
			{
				highScoreLeaderboard = leaderboard;
			}
			else
			{
				error = true;
			}
			findDone = true;
		});
		while (!findDone)
		{
			yield return null;
		}
		if (error)
		{
			callback?.Invoke(resultRows, arg2: false);
			yield break;
		}
		LeaderboardScoresDownloaded_t leaderboardScore = default;
		bool downloadLeaderboardScoreCallCompleted = false;
		SteamAPICall_t val;
		if (Singleton<PlayerManager>.Instance.GetPlayer<PlayerHandle>(playerId).UserId == SteamUser.GetSteamID())
		{
			val = SteamUserStats.DownloadLeaderboardEntries(highScoreLeaderboard, (ELeaderboardDataRequest)1, (int)(0 - aroundcount), (int)aroundcount);
		}
		else
		{
			LeaderboardRow userRow = default;
			yield return GetUserRankingCoroutine(board, playerId, (LeaderboardRow row, bool result) =>
			{
				if (result)
				{
					userRow = row;
				}
			});
			if (userRow.rank == 0)
			{
				Log.Error("Error getting user score");
				callback?.Invoke(resultRows, arg2: false);
				yield break;
			}
			val = SteamUserStats.DownloadLeaderboardEntries(highScoreLeaderboard, (ELeaderboardDataRequest)0, Mathf.Max(1, (int)(userRow.rank - aroundcount)), (int)(userRow.rank + aroundcount));
		}
		CallResult<LeaderboardScoresDownloaded_t>.Create((APIDispatchDelegate<LeaderboardScoresDownloaded_t>)null).Set(val, (APIDispatchDelegate<LeaderboardScoresDownloaded_t>)((LeaderboardScoresDownloaded_t scoreDownloadResult, bool failure) =>
		{
			//IL_0004: Unknown result type (might be due to invalid IL or missing references)
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			if (!failure)
			{
				leaderboardScore = scoreDownloadResult;
			}
			else
			{
				error = true;
			}
			downloadLeaderboardScoreCallCompleted = true;
		}));
		while (!downloadLeaderboardScoreCallCompleted)
		{
			yield return null;
		}
		if (error)
		{
			Log.Error("Error getting users score");
			callback?.Invoke(resultRows, arg2: false);
			yield break;
		}
		LeaderboardEntry_t entry = default;
		for (int num = 0; num < leaderboardScore.m_cEntryCount; num++)
		{
			int[] array = new int[2];
			if (SteamUserStats.GetDownloadedLeaderboardEntry(leaderboardScore.m_hSteamLeaderboardEntries, num, ref entry, array, 2))
			{
				resultRows.Add(GetRowFromData(entry, array));
			}
		}
		callback?.Invoke(resultRows, arg2: true);
	}

	private IEnumerator GetFriendsRankingCoroutine(uint board, BasePlayerHandle.PlayerId playerId, Action<List<LeaderboardRow>, bool> callback)
	{
		List<LeaderboardRow> resultRows = new List<LeaderboardRow>();
		if (!SteamManager.Initialized)
		{
			callback?.Invoke(resultRows, arg2: false);
			yield break;
		}
		bool error = false;
		SteamLeaderboard_t highScoreLeaderboard = default;
		bool findDone = false;
		yield return FindLeaderboard(board, (bool result, SteamLeaderboard_t leaderboard) =>
		{
			//IL_0004: Unknown result type (might be due to invalid IL or missing references)
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			if (result)
			{
				highScoreLeaderboard = leaderboard;
			}
			else
			{
				error = true;
			}
			findDone = true;
		});
		while (!findDone)
		{
			yield return null;
		}
		if (error)
		{
			callback?.Invoke(resultRows, arg2: false);
			yield break;
		}
		LeaderboardScoresDownloaded_t leaderboardScore = default;
		bool downloadLeaderboardScoreCallCompleted = false;
		if (!(Singleton<PlayerManager>.Instance.GetPlayer<PlayerHandle>(playerId).UserId == SteamUser.GetSteamID()))
		{
			Log.Error("Only get local user friend");
			callback?.Invoke(resultRows, arg2: false);
			yield break;
		}
		SteamAPICall_t val = SteamUserStats.DownloadLeaderboardEntries(highScoreLeaderboard, (ELeaderboardDataRequest)2, 0, 0);
		CallResult<LeaderboardScoresDownloaded_t>.Create((APIDispatchDelegate<LeaderboardScoresDownloaded_t>)null).Set(val, (APIDispatchDelegate<LeaderboardScoresDownloaded_t>)((LeaderboardScoresDownloaded_t scoreDownloadResult, bool failure) =>
		{
			//IL_0004: Unknown result type (might be due to invalid IL or missing references)
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			if (!failure)
			{
				leaderboardScore = scoreDownloadResult;
			}
			else
			{
				error = true;
			}
			downloadLeaderboardScoreCallCompleted = true;
		}));
		while (!downloadLeaderboardScoreCallCompleted)
		{
			yield return null;
		}
		if (error)
		{
			Log.Error("Error getting friends score");
			callback?.Invoke(resultRows, arg2: false);
			yield break;
		}
		LeaderboardEntry_t entry = default;
		for (int num = 0; num < leaderboardScore.m_cEntryCount; num++)
		{
			int[] array = new int[2];
			if (SteamUserStats.GetDownloadedLeaderboardEntry(leaderboardScore.m_hSteamLeaderboardEntries, num, ref entry, array, 2))
			{
				resultRows.Add(GetRowFromData(entry, array));
			}
		}
		callback?.Invoke(resultRows, arg2: true);
	}

	private LeaderboardRow GetRowFromData(LeaderboardEntry_t entry, int[] details)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		LeaderboardRow result = new LeaderboardRow
		{
			player = SteamFriends.GetFriendPersonaName(entry.m_steamIDUser),
			playerUniqueId = string.Concat(entry.m_steamIDUser.m_SteamID),
			rank = (uint)entry.m_nGlobalRank
		};
		if (SteamUtils.GetAppID().m_AppId == 480)
		{
			result.data = (uint)(entry.m_nScore * 1000);
		}
		else
		{
			result.data = (uint)entry.m_nScore;
		}
		byte[] array = new byte[8];
		for (int i = 0; i < 2; i++)
		{
			BitConverter.GetBytes(details[i]).CopyTo(array, i * 4);
		}
		if (SteamUtils.GetAppID().m_AppId == 480)
		{
			result.secondaryData = 0uL;
		}
		else
		{
			result.secondaryData = BitConverter.ToUInt64(array, 0);
		}
		return result;
	}
}
