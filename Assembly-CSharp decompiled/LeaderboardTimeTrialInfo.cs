public struct LeaderboardTimeTrialInfo
{
	public int rowIndex;

	public int rank;

	public string nickname;

	public string onlineId;

	public CharacterCarac character;

	public KartCarac kart;

	public BonusCustom hat;

	public KartCustom custom;

	public int bestTime;

	public bool isPlayer;

	public void UpdateCombination(ulong encodedData)
	{
		GkUtils.DecodeCombination((uint)encodedData, out character, out kart, out hat, out custom);
	}
}
