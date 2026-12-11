using UnityEngine;

public class DebugAiHandler : AIPathHandler
{
	public E_AILevel AILevel;

	public bool IsPlayerIA;

	public GameObject StartPath;

	public override void Start()
	{
		if (Application.isPlaying)
		{
			CreateAllIdealPaths();
			_AIManager.Init(this);
			Driver value = Singleton<GameManager>.Instance.GameMode.Drivers.Peek().Value;
			Kart kart = value.Kart;
			if (Object.op_Implicit((Object)(object)kart) && IsPlayerIA)
			{
				kart.SetControlType(RcVehicle.ControlType.AI);
				RegisterController(value, AILevel);
				((Component)value).GetComponentInChildren<RcVirtualController>().SetDrivingEnabled(_enabled: true);
			}
			else
			{
				kart.SetControlType(RcVehicle.ControlType.Human);
			}
		}
	}

	public override void InitIdealPaths(RacingAI pAI, int pIndex)
	{
		pAI.IdealPath = new RcFastValuePath(StartPath);
	}
}
