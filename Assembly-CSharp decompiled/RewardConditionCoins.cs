public class RewardConditionCoins : RewardConditionBase
{
	public int CollectedCoins;

	public override bool CanGiveReward()
	{
		return false;
	}
}
