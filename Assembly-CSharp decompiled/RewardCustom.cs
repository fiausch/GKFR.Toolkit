public class RewardCustom : RewardRandomBase
{
	protected override void GetReward()
	{
		if (State == UnlockableItemSate.NEWLOCKED && Singleton<GameSaveManager>.Instance.GetCustomState(Items[0]) == UnlockableItemSate.HIDDEN)
		{
			foreach (string item in Items)
			{
				Singleton<RewardManager>.Instance.ShowCustom(item);
			}
			return;
		}
		if (State == UnlockableItemSate.NEWUNLOCKED)
		{
			for (int i = 0; i < Items.Count; i++)
			{
				Singleton<RewardManager>.Instance.UnlockCustom(Items[i], Rarities[i]);
			}
		}
	}
}
