using UnityEngine;

public static class TimeManager
{
	public static void Pause()
	{
		Time.timeScale = 0f;
	}

	public static void Unpause()
	{
		Time.timeScale = 1f;
	}
}
