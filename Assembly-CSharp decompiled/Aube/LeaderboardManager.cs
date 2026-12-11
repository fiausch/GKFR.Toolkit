using System;
using System.Collections.Generic;

namespace Aube;

public abstract class LeaderboardManager : Singleton<LeaderboardManager>
{
	public struct LeaderboardRow
	{
		public string player;

		public string playerUniqueId;

		public uint rank;

		public uint data;

		public ulong secondaryData;
	}

	protected PlayerHandle m_playerHandle;

	protected bool m_isSuccess;

	public abstract void Init();

	public abstract void AddScore(uint board, BasePlayerHandle.PlayerId playerId, uint score, Action<bool> callback, ulong additionalData = 0uL);

	public abstract void GetUserRanking(uint board, BasePlayerHandle.PlayerId playerId, Action<LeaderboardRow, bool> callback);

	public abstract void GetRankingAround(uint board, uint aroundCount, BasePlayerHandle.PlayerId playerId, Action<List<LeaderboardRow>, bool> callback);

	public abstract void GetTopWorldRanking(uint board, uint count, BasePlayerHandle.PlayerId playerId, Action<List<LeaderboardRow>, bool> callback);

	public abstract void GetBottomWorldRanking(uint board, uint count, BasePlayerHandle.PlayerId playerId, Action<List<LeaderboardRow>, bool> callback);

	public abstract void GetFriendsRanking(uint board, BasePlayerHandle.PlayerId playerId, Action<List<LeaderboardRow>, bool> callback);
}
