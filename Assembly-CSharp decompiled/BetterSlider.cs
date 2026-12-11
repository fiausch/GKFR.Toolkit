using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class BetterSlider : Slider
{
	public enum Axis
	{
		Horizontal,
		Vertical
	}

	public Axis CurrentAxis
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Invalid comparison between Unknown and I4
			if ((int)((Slider)this).direction != 0 && (int)((Slider)this).direction != 1)
			{
				return Axis.Vertical;
			}
			return Axis.Horizontal;
		}
	}

	private bool ReverseValue
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Invalid comparison between Unknown and I4
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Invalid comparison between Unknown and I4
			if ((int)((Slider)this).direction != 1)
			{
				return (int)((Slider)this).direction == 3;
			}
			return true;
		}
	}

	private float StepSize
	{
		get
		{
			if (!((Slider)this).wholeNumbers)
			{
				return (((Slider)this).maxValue - ((Slider)this).minValue) * 0.1f;
			}
			return 1f;
		}
	}

	public override void OnMove(AxisEventData eventData)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected I4, but got Unknown
		if (!((UIBehaviour)this).IsActive() || !((Selectable)this).IsInteractable())
		{
			return;
		}
		MoveDirection moveDir = eventData.moveDir;
		switch ((int)moveDir)
		{
		case 0:
			if (CurrentAxis == Axis.Horizontal && (Object)(object)((Selectable)this).FindSelectableOnLeft() == (Object)null)
			{
				((Slider)this).Set(ReverseValue ? (((Slider)this).value + StepSize) : (((Slider)this).value - StepSize), true);
			}
			break;
		case 2:
			if (CurrentAxis == Axis.Horizontal && (Object)(object)((Selectable)this).FindSelectableOnRight() == (Object)null)
			{
				((Slider)this).Set(ReverseValue ? (((Slider)this).value - StepSize) : (((Slider)this).value + StepSize), true);
			}
			break;
		case 1:
			if (CurrentAxis == Axis.Vertical && (Object)(object)((Selectable)this).FindSelectableOnUp() == (Object)null)
			{
				((Slider)this).Set(ReverseValue ? (((Slider)this).value - StepSize) : (((Slider)this).value + StepSize), true);
			}
			break;
		case 3:
			if (CurrentAxis == Axis.Vertical && (Object)(object)((Selectable)this).FindSelectableOnDown() == (Object)null)
			{
				((Slider)this).Set(ReverseValue ? (((Slider)this).value + StepSize) : (((Slider)this).value - StepSize), true);
			}
			break;
		}
	}
}
