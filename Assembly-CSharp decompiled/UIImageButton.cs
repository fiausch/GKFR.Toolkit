using UnityEngine;

[AddComponentMenu("NGUI/UI/Image Button")]
public class UIImageButton : MonoBehaviour
{
	public UISprite target;

	public string normalSprite;

	public string hoverSprite;

	public string pressedSprite;

	public string disabledSprite;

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
				UpdateImage();
			}
		}
	}

	private void OnEnable()
	{
		if ((Object)(object)target == (Object)null)
		{
			target = ((Component)this).GetComponentInChildren<UISprite>();
		}
		UpdateImage();
	}

	private void UpdateImage()
	{
		if ((Object)(object)target != (Object)null)
		{
			if (isEnabled)
			{
				target.spriteName = (UICamera.IsHighlighted(((Component)this).gameObject) ? hoverSprite : normalSprite);
			}
			else
			{
				target.spriteName = disabledSprite;
			}
			target.MakePixelPerfect();
		}
	}

	private void OnHover(bool isOver)
	{
		if (isEnabled && (Object)(object)target != (Object)null)
		{
			target.spriteName = (isOver ? hoverSprite : normalSprite);
			target.MakePixelPerfect();
		}
	}

	private void OnPress(bool pressed)
	{
		if (pressed)
		{
			target.spriteName = pressedSprite;
			target.MakePixelPerfect();
		}
		else
		{
			UpdateImage();
		}
	}
}
