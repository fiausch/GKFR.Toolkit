using UnityEngine;

public class RaceCoin : RaceItem
{
	private bool _sendEvent;

	public override void Awake()
	{
		_sendEvent = false;
		if (Singleton<GameConfigurator>.Instance.GameModeType == E_GameModeType.TIME_TRIAL)
		{
			Object.Destroy((Object)(object)((Component)this).gameObject);
		}
		else
		{
			base.Awake();
		}
	}

	public override void DoOnTriggerEnter(GameObject other, int otherlayer)
	{
		if (!((Object)(object)other == (Object)null))
		{
			RcVehicle componentInChildren = other.GetComponentInChildren<RcVehicle>();
			if ((Object)(object)componentInChildren != (Object)null)
			{
				_sendEvent = componentInChildren.GetControlType() == RcVehicle.ControlType.Human && Singleton<GameManager>.Instance.GameMode.GameState == E_GameState.Race;
				DoTrigger(componentInChildren);
			}
		}
	}

	protected override void DoTrigger(RcVehicle pVehicle)
	{
		base.DoTrigger(pVehicle);
		((Behaviour)((Component)this).GetComponentInChildren<Light>()).enabled = false;
		if (_sendEvent)
		{
			((Kart)pVehicle).KartSound.PlaySoundImmediately(18);
		}
	}
}
