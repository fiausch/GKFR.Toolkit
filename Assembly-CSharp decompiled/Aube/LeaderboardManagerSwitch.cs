using System;
using System.Collections.Generic;

namespace Aube;

public class LeaderboardManagerSwitch : LeaderboardManager
{
	public override void AddScore(uint rankingScoreBoard, BasePlayerHandle.PlayerId playerId, uint score, Action<bool> callback, ulong additionalData)
	{
		throw new NotImplementedException();
	}

	public override void GetFriendsRanking(uint board, BasePlayerHandle.PlayerId playerId, Action<List<LeaderboardRow>, bool> callback)
	{
		throw new NotImplementedException();
	}

	public override void GetRankingAround(uint board, uint aroundCount, BasePlayerHandle.PlayerId playerId, Action<List<LeaderboardRow>, bool> callback)
	{
		throw new NotImplementedException();
	}

	public override void GetTopWorldRanking(uint board, uint count, BasePlayerHandle.PlayerId playerId, Action<List<LeaderboardRow>, bool> callback)
	{
		throw new NotImplementedException();
	}

	public override void Init()
	{
		throw new NotImplementedException();
	}

	public override void GetUserRanking(uint board, BasePlayerHandle.PlayerId playerId, Action<LeaderboardRow, bool> callback)
	{
		throw new NotImplementedException();
	}

	public override void GetBottomWorldRanking(uint board, uint count, BasePlayerHandle.PlayerId playerId, Action<List<LeaderboardRow>, bool> callback)
	{
		throw new NotImplementedException();
	}
}
