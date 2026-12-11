using System;

namespace Aube;

public class AchievementManagerAndroid : AchievementManager
{
	public override void Init()
	{
		throw new NotImplementedException();
	}

	public override void ReportProgresse(string achievementId, float progress, BasePlayerHandle.PlayerId ident)
	{
		throw new NotImplementedException();
	}

	public override void UnlockAchievement(string achievementId, BasePlayerHandle.PlayerId ident)
	{
		throw new NotImplementedException();
	}
}
