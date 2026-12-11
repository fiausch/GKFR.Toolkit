using Rewired;
using UnityEngine;

[AddComponentMenu("NGUI/Interaction/Button Key Binding")]
public class UIButtonKeyBinding : MonoBehaviour
{
	public string rewiredActionName = "";

	private UICamera uiCam;

	private Player rewiredPlayer;

	private void Start()
	{
		uiCam = UICamera.FindCameraForLayer(((Component)this).gameObject.layer);
		rewiredPlayer = UICamera.FindRewiredPlayerForLayer(((Component)this).gameObject.layer);
	}

	private void Update()
	{
		if (Object.op_Implicit((Object)(object)uiCam) && !uiCam.inputHasFocus && !string.IsNullOrEmpty(rewiredActionName))
		{
			if (rewiredPlayer.GetButtonDown(rewiredActionName))
			{
				((Component)this).SendMessage("OnPress", (object)true, (SendMessageOptions)1);
			}
			if (rewiredPlayer.GetButtonUp(rewiredActionName))
			{
				((Component)this).SendMessage("OnPress", (object)false, (SendMessageOptions)1);
				((Component)this).SendMessage("OnClick", (SendMessageOptions)1);
			}
		}
	}
}
