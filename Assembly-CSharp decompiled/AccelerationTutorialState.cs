using UnityEngine;

public class AccelerationTutorialState : IGTutorialState
{
	public ETutorialState ENextState_Mobile = ETutorialState.Direction_Gyro;

	public override ETutorialState NextState
	{
		get
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Invalid comparison between Unknown and I4
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Invalid comparison between Unknown and I4
			if ((int)Application.platform == 8 || (int)Application.platform == 11)
			{
				return ENextState_Mobile;
			}
			return ENextState;
		}
	}
}
