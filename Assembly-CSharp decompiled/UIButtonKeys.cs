using UnityEngine;

[RequireComponent(typeof(Collider))]
[AddComponentMenu("NGUI/Interaction/Button Keys")]
public class UIButtonKeys : MonoBehaviour
{
	public bool startsSelected;

	public UIButtonKeys selectOnClick;

	public UIButtonKeys selectOnUp;

	public UIButtonKeys selectOnDown;

	public UIButtonKeys selectOnLeft;

	public UIButtonKeys selectOnRight;

	public bool rewiredHorizontal2;

	public bool rewiredVertical2;

	private void OnEnable()
	{
		if (startsSelected && (Object)(object)UICamera.selectedObject == (Object)null)
		{
			if (!NGUITools.GetActive(UICamera.selectedObject))
			{
				UICamera.selectedObject = ((Component)this).gameObject;
			}
			else
			{
				UICamera.Notify(((Component)this).gameObject, "OnHover", true);
			}
		}
	}

	private void OnKey(KeyCode key)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected I4, but got Unknown
		if (!((Behaviour)this).enabled || !NGUITools.GetActive(((Component)this).gameObject))
		{
			return;
		}
		switch (key - 273)
		{
		case 3:
			if ((Object)(object)selectOnLeft != (Object)null)
			{
				UICamera.selectedObject = ((Component)selectOnLeft).gameObject;
			}
			break;
		case 2:
			if ((Object)(object)selectOnRight != (Object)null)
			{
				UICamera.selectedObject = ((Component)selectOnRight).gameObject;
			}
			break;
		case 0:
			if ((Object)(object)selectOnUp != (Object)null)
			{
				UICamera.selectedObject = ((Component)selectOnUp).gameObject;
			}
			break;
		case 1:
			if ((Object)(object)selectOnDown != (Object)null)
			{
				UICamera.selectedObject = ((Component)selectOnDown).gameObject;
			}
			break;
		}
	}

	private void OnClick()
	{
		if (((Behaviour)this).enabled && (Object)(object)selectOnClick != (Object)null)
		{
			UICamera.selectedObject = ((Component)selectOnClick).gameObject;
		}
	}
}
