using System.Collections.Generic;
using UnityEngine;

public class DebugAiGameMode : InGameGameMode
{
	public override void CreatePlayers()
	{
		DebugMgr.Instance.LoadDefaultPlayer(0, this);
	}

	private int GetRandomStartPos(List<int> pAvailableStartPos)
	{
		int num = pAvailableStartPos[Random.Range(0, pAvailableStartPos.Count)];
		pAvailableStartPos.Remove(num);
		return num;
	}

	public override void ComputeVehiclesPositionsOnStartLineBasedOnRank()
	{
		GameObject val = GameObject.Find("Start");
		if (!((Object)(object)val != (Object)null))
		{
			return;
		}
		List<int> pAvailableStartPos = new List<int> { 0, 1, 2, 3, 4, 5, 6, 7 };
		foreach (Driver value in m_drivers.Values)
		{
			StartPositions[value.Id] = val.transform.GetChild(GetRandomStartPos(pAvailableStartPos));
		}
	}
}
