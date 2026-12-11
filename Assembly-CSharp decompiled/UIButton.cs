using UnityEngine;

[AddComponentMenu("NGUI/Interaction/Button")]
public class UIButton : UIButtonColor
{
	public Color disabledColor = Color.grey;

	public bool isEnabled
	{
		get
		{
			Collider component = ((Component)this).GetComponent<Collider>();
			if (Object.op_Implicit((Object)(object)component))
			{
				return component.enabled;
			}
			return false;
		}
		set
		{
			Collider component = ((Component)this).GetComponent<Collider>();
			if (Object.op_Implicit((Object)(object)component) && component.enabled != value)
			{
				component.enabled = value;
				UpdateColor(value, immediate: false);
			}
		}
	}

	protected override void OnEnable()
	{
		if (isEnabled)
		{
			base.OnEnable();
		}
		else
		{
			UpdateColor(shouldBeEnabled: false, immediate: true);
		}
	}

	public override void OnHover(bool isOver)
	{
		if (isEnabled)
		{
			base.OnHover(isOver);
		}
	}

	public override void OnPress(bool isPressed)
	{
		if (isEnabled)
		{
			base.OnPress(isPressed);
		}
	}

	public void UpdateColor(bool shouldBeEnabled, bool immediate)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		if (Object.op_Implicit((Object)(object)tweenTarget))
		{
			if (!mStarted)
			{
				mStarted = true;
				Init();
			}
			Color color = (shouldBeEnabled ? defaultColor : disabledColor);
			TweenColor tweenColor = TweenColor.Begin(tweenTarget, 0.15f, color);
			if (immediate)
			{
				tweenColor.color = color;
				((Behaviour)tweenColor).enabled = false;
			}
		}
	}

	public UIButton()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
	}
}
