using System;

[Serializable]
public class RewardHat : RewardRandomBase
{
	protected override void GetReward()
	{
		if (State == UnlockableItemSate.NEWLOCKED && Singleton<GameSaveManager>.Instance.GetHatState(Items[0]) == UnlockableItemSate.HIDDEN)
		{
			foreach (string item in Items)
			{
				Singleton<RewardManager>.Instance.ShowHat(item);
			}
			return;
		}
		if (State == UnlockableItemSate.NEWUNLOCKED)
		{
			for (int i = 0; i < Items.Count; i++)
			{
				Singleton<RewardManager>.Instance.UnlockHat(Items[i], Rarities[i]);
			}
		}
	}
}
