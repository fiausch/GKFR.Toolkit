public class RewardConditionChallenge : RewardConditionBase
{
	public Difficulty Difficulty;

	public override bool CanGiveReward()
	{
		return false;
	}
}
