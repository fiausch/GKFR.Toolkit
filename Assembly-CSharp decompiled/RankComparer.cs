using System.Collections.Generic;

internal class RankComparer : IComparer<Tuple<int, Driver>>
{
	public RankComparer(RacingAIManager pAIManager)
	{
	}

	public int Compare(Driver driver1, Driver driver2)
	{
		if (driver1.Kart.RaceStats.GetDistToEndOfRace() < driver2.Kart.RaceStats.GetDistToEndOfRace())
		{
			return -1;
		}
		return 1;
	}

	public int Compare(Tuple<int, Driver> x, Tuple<int, Driver> y)
	{
		return Compare(x.Item2, y.Item2);
	}
}
