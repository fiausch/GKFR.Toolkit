using UnityEngine;

[ExecuteInEditMode]
[AddComponentMenu("NGUI/Interaction/Drag Camera")]
public class UIDragCamera : IgnoreTimeScale
{
	public UIDraggableCamera draggableCamera;

	[HideInInspector]
	[SerializeField]
	private Component target;

	private void Awake()
	{
		if ((Object)(object)target != (Object)null)
		{
			if ((Object)(object)draggableCamera == (Object)null)
			{
				draggableCamera = target.GetComponent<UIDraggableCamera>();
				if ((Object)(object)draggableCamera == (Object)null)
				{
					draggableCamera = target.gameObject.AddComponent<UIDraggableCamera>();
				}
			}
			target = null;
		}
		else if ((Object)(object)draggableCamera == (Object)null)
		{
			draggableCamera = NGUITools.FindInParents<UIDraggableCamera>(((Component)this).gameObject);
		}
	}

	private void OnPress(bool isPressed)
	{
		if (((Behaviour)this).enabled && NGUITools.GetActive(((Component)this).gameObject) && (Object)(object)draggableCamera != (Object)null)
		{
			draggableCamera.Press(isPressed);
		}
	}

	private void OnDrag(Vector2 delta)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		if (((Behaviour)this).enabled && NGUITools.GetActive(((Component)this).gameObject) && (Object)(object)draggableCamera != (Object)null)
		{
			draggableCamera.Drag(delta);
		}
	}

	private void OnScroll(float delta)
	{
		if (((Behaviour)this).enabled && NGUITools.GetActive(((Component)this).gameObject) && (Object)(object)draggableCamera != (Object)null)
		{
			draggableCamera.Scroll(delta);
		}
	}
}
