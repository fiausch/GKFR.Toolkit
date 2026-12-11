using System;

[Serializable]
public class Chance
{
	public int Good;

	public int Average;

	public int Bad;

	public Chance(int pGood, int pAverage, int pBad)
	{
		Good = pGood;
		Average = pAverage;
		Bad = pBad;
	}

	public int GetChance(E_AILevel pLevel)
	{
		return pLevel switch
		{
			E_AILevel.GOOD => Good, 
			E_AILevel.AVERAGE => Average, 
			E_AILevel.BAD => Bad, 
			_ => 0, 
		};
	}
}
