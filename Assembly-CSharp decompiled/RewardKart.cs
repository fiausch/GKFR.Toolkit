using System;

[Serializable]
public class RewardKart : RewardUnlockableItem
{
	public ECharacter Kart;

	protected override void GetReward()
	{
		if (Singleton<GameSaveManager>.Instance.GetKartState(Kart) == UnlockableItemSate.LOCKED)
		{
			Singleton<RewardManager>.Instance.UnlockKart(Kart);
		}
	}
}
