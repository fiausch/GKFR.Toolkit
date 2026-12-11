using UnityEngine;

namespace Aube;

public class KeyboardInputUnity : IKeyboardInput
{
	public string inputString => Input.inputString;

	public bool GetKey(KeyCode code)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return Input.GetKey(code);
	}

	public bool GetKeyDown(KeyCode code)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return Input.GetKeyDown(code);
	}

	public bool GetKeyUp(KeyCode code)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return Input.GetKeyUp(code);
	}
}
