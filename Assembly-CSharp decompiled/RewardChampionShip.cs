public class RewardChampionShip : RewardUnlockableItem
{
	public Difficulty Difficulty = Difficulty.NORMAL;

	public string ChampionShip;

	protected override void GetReward()
	{
		UnlockableItemSate championShipState = Singleton<GameSaveManager>.Instance.GetChampionShipState(ChampionShip, Difficulty);
		if (championShipState == UnlockableItemSate.HIDDEN && State == UnlockableItemSate.NEWLOCKED)
		{
			Singleton<RewardManager>.Instance.ShowChampionShip(ChampionShip, Difficulty);
		}
		else if (State == UnlockableItemSate.NEWUNLOCKED && (championShipState == UnlockableItemSate.NEWLOCKED || championShipState == UnlockableItemSate.LOCKED || Singleton<RewardManager>.Instance.ContainsShownChampionShip(ChampionShip, Difficulty)))
		{
			Singleton<RewardManager>.Instance.UnlockChampionShip(ChampionShip, Difficulty);
		}
	}
}
