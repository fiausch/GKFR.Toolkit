using System;
using UnityEngine;

[AddComponentMenu("NGUI/Interaction/Slider")]
public class UISlider : IgnoreTimeScale
{
	public enum Direction
	{
		Horizontal,
		Vertical
	}

	public delegate void OnValueChange(float val);

	public static UISlider current;

	public Transform foreground;

	public Transform thumb;

	public Direction direction;

	public GameObject eventReceiver;

	public string functionName = "OnSliderChange";

	public OnValueChange onValueChange;

	public int numberOfSteps;

	[HideInInspector]
	[SerializeField]
	private float rawValue = 1f;

	private BoxCollider mCol;

	private Transform mTrans;

	private Transform mFGTrans;

	private UIWidget mFGWidget;

	private UISprite mFGFilled;

	private bool mInitDone;

	private Vector2 mSize = Vector2.zero;

	private Vector2 mCenter = Vector2.op_Implicit(Vector3.zero);

	public float sliderValue
	{
		get
		{
			float num = rawValue;
			if (numberOfSteps > 1)
			{
				num = Mathf.Round(num * (float)(numberOfSteps - 1)) / (float)(numberOfSteps - 1);
			}
			return num;
		}
		set
		{
			Set(value, force: false);
		}
	}

	public Vector2 fullSize
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return mSize;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			if (mSize != value)
			{
				mSize = value;
				ForceUpdate();
			}
		}
	}

	private void Init()
	{
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		mInitDone = true;
		if ((Object)(object)foreground != (Object)null)
		{
			mFGWidget = ((Component)foreground).GetComponent<UIWidget>();
			mFGFilled = (((Object)(object)mFGWidget != (Object)null) ? (mFGWidget as UISprite) : null);
			mFGTrans = ((Component)foreground).transform;
			if (mSize == Vector2.zero)
			{
				mSize = Vector2.op_Implicit(foreground.localScale);
			}
			if (mCenter == Vector2.zero)
			{
				mCenter = Vector2.op_Implicit(foreground.localPosition + foreground.localScale * 0.5f);
			}
		}
		else if ((Object)(object)mCol != (Object)null)
		{
			if (mSize == Vector2.zero)
			{
				mSize = Vector2.op_Implicit(mCol.size);
			}
			if (mCenter == Vector2.zero)
			{
				mCenter = Vector2.op_Implicit(mCol.center);
			}
		}
		else
		{
			Debug.LogWarning((object)"UISlider expected to find a foreground object or a box collider to work with", (Object)(object)this);
		}
	}

	private void Awake()
	{
		mTrans = ((Component)this).transform;
		Collider component = ((Component)this).GetComponent<Collider>();
		mCol = (BoxCollider)(object)((component is BoxCollider) ? component : null);
	}

	private void Start()
	{
		Init();
		if (Application.isPlaying && (Object)(object)thumb != (Object)null && (Object)(object)((Component)thumb).GetComponent<Collider>() != (Object)null)
		{
			UIEventListener uIEventListener = UIEventListener.Get(((Component)thumb).gameObject);
			uIEventListener.onPress = (UIEventListener.BoolDelegate)Delegate.Combine(uIEventListener.onPress, new UIEventListener.BoolDelegate(OnPressThumb));
			uIEventListener.onDrag = (UIEventListener.VectorDelegate)Delegate.Combine(uIEventListener.onDrag, new UIEventListener.VectorDelegate(OnDragThumb));
		}
		Set(rawValue, force: true);
	}

	private void OnPress(bool pressed)
	{
		if ((((Behaviour)this).enabled & pressed) && UICamera.currentTouchID != -100)
		{
			UpdateDrag();
		}
	}

	private void OnDrag(Vector2 delta)
	{
		if (((Behaviour)this).enabled)
		{
			UpdateDrag();
		}
	}

	private void OnPressThumb(GameObject go, bool pressed)
	{
		if (((Behaviour)this).enabled & pressed)
		{
			UpdateDrag();
		}
	}

	private void OnDragThumb(GameObject go, Vector2 delta)
	{
		if (((Behaviour)this).enabled)
		{
			UpdateDrag();
		}
	}

	private void OnKey(KeyCode key)
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Invalid comparison between Unknown and I4
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Invalid comparison between Unknown and I4
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Invalid comparison between Unknown and I4
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Invalid comparison between Unknown and I4
		if (!((Behaviour)this).enabled)
		{
			return;
		}
		float num = (((float)numberOfSteps > 1f) ? (1f / (float)(numberOfSteps - 1)) : 0.125f);
		if (direction == Direction.Horizontal)
		{
			if ((int)key == 276)
			{
				Set(rawValue - num, force: false);
			}
			else if ((int)key == 275)
			{
				Set(rawValue + num, force: false);
			}
		}
		else if ((int)key == 274)
		{
			Set(rawValue - num, force: false);
		}
		else if ((int)key == 273)
		{
			Set(rawValue + num, force: false);
		}
	}

	private void UpdateDrag()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		if (!((Object)(object)mCol == (Object)null) && !((Object)(object)UICamera.currentCamera == (Object)null) && UICamera.currentTouch != null)
		{
			UICamera.currentTouch.clickNotification = UICamera.ClickNotification.None;
			Ray val = UICamera.currentCamera.ScreenPointToRay(Vector2.op_Implicit(UICamera.currentTouch.pos));
			Plane val2 = new Plane(mTrans.rotation * Vector3.back, mTrans.position);
			float num = default;
			if (val2.Raycast(val, ref num))
			{
				Vector3 val3 = mTrans.localPosition + Vector2.op_Implicit(mCenter - mSize * 0.5f);
				Vector3 val4 = mTrans.localPosition - val3;
				Vector3 val5 = mTrans.InverseTransformPoint(val.GetPoint(num)) + val4;
				Set((direction == Direction.Horizontal) ? (val5.x / mSize.x) : (val5.y / mSize.y), force: false);
			}
		}
	}

	private void Set(float input, bool force)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		if (!mInitDone)
		{
			Init();
		}
		float num = Mathf.Clamp01(input);
		if (num < 0.001f)
		{
			num = 0f;
		}
		float num2 = sliderValue;
		rawValue = num;
		float num3 = sliderValue;
		if (!force && num2 == num3)
		{
			return;
		}
		Vector3 val = Vector2.op_Implicit(mSize);
		if (direction == Direction.Horizontal)
		{
			val.x *= num3;
		}
		else
		{
			val.y *= num3;
		}
		if ((Object)(object)mFGFilled != (Object)null && mFGFilled.type == UISprite.Type.Filled)
		{
			mFGFilled.fillAmount = num3;
		}
		else if ((Object)(object)foreground != (Object)null)
		{
			mFGTrans.localScale = val;
			if ((Object)(object)mFGWidget != (Object)null)
			{
				if (num3 > 0.001f)
				{
					((Behaviour)mFGWidget).enabled = true;
					mFGWidget.MarkAsChanged();
				}
				else
				{
					((Behaviour)mFGWidget).enabled = false;
				}
			}
		}
		if ((Object)(object)thumb != (Object)null)
		{
			Vector3 localPosition = thumb.localPosition;
			if ((Object)(object)mFGFilled != (Object)null && mFGFilled.type == UISprite.Type.Filled)
			{
				if (mFGFilled.fillDirection == UISprite.FillDirection.Horizontal)
				{
					localPosition.x = (mFGFilled.invert ? (mSize.x - val.x) : val.x);
				}
				else if (mFGFilled.fillDirection == UISprite.FillDirection.Vertical)
				{
					localPosition.y = (mFGFilled.invert ? (mSize.y - val.y) : val.y);
				}
				else
				{
					Debug.LogWarning((object)"Slider thumb is only supported with Horizontal or Vertical fill direction", (Object)(object)this);
				}
			}
			else if (direction == Direction.Horizontal)
			{
				localPosition.x = val.x;
			}
			else
			{
				localPosition.y = val.y;
			}
			thumb.localPosition = localPosition;
		}
		current = this;
		if ((Object)(object)eventReceiver != (Object)null && !string.IsNullOrEmpty(functionName) && Application.isPlaying)
		{
			eventReceiver.SendMessage(functionName, (object)num3, (SendMessageOptions)1);
		}
		if (onValueChange != null)
		{
			onValueChange(num3);
		}
		current = null;
	}

	public void ForceUpdate()
	{
		Set(rawValue, force: true);
	}

	public UISlider()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
	}
}
