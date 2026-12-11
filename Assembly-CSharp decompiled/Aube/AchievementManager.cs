namespace Aube;

public abstract class AchievementManager : Singleton<AchievementManager>
{
	public abstract void Init();

	public abstract void UnlockAchievement(string achievementId, BasePlayerHandle.PlayerId ident);

	public abstract void ReportProgresse(string achievementId, float progress, BasePlayerHandle.PlayerId ident);
}
