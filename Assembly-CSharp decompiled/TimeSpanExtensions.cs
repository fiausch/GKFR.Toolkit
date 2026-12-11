using System;

public static class TimeSpanExtensions
{
	public static string FormatRaceTime(this TimeSpan TS)
	{
		if (TS.TotalMilliseconds <= 0.0)
		{
			return "--:--.---";
		}
		return $"{TS.Minutes:00}:{TS.Seconds:00}.{TS.Milliseconds:000}";
	}
}
