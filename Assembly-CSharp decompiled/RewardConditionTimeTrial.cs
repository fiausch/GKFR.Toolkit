public class RewardConditionTimeTrial : RewardConditionBase
{
	public string Track;

	public E_TimeTrialMedal Medal;

	public override bool CanGiveReward()
	{
		E_TimeTrialMedal medal = Singleton<GameSaveManager>.Instance.GetMedal(Track, isChallenge: false);
		E_TimeTrialMedal medal2 = Singleton<RewardManager>.Instance.Medal;
		if (medal < Medal)
		{
			return medal2 >= Medal;
		}
		return false;
	}
}
