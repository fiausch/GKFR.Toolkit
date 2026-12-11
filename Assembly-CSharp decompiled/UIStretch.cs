using UnityEngine;

[ExecuteInEditMode]
[AddComponentMenu("NGUI/UI/Stretch")]
public class UIStretch : MonoBehaviour
{
	public enum Style
	{
		None,
		Horizontal,
		Vertical,
		Both,
		BasedOnHeight,
		FillKeepingRatio,
		FitInternalKeepingRatio
	}

	public Camera uiCamera;

	public UIWidget widgetContainer;

	public UIPanel panelContainer;

	public Style style;

	public bool runOnlyOnce;

	public Vector2 relativeSize = Vector2.one;

	public Vector2 initialSize = Vector2.one;

	private Transform mTrans;

	private UIRoot mRoot;

	private Animation mAnim;

	private Rect mRect;

	private void Awake()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		mAnim = ((Component)this).GetComponent<Animation>();
		mRect = default;
		mTrans = ((Component)this).transform;
	}

	private void Start()
	{
		if ((Object)(object)uiCamera == (Object)null)
		{
			uiCamera = NGUITools.FindCameraForLayer(((Component)this).gameObject.layer);
		}
		mRoot = NGUITools.FindInParents<UIRoot>(((Component)this).gameObject);
		Update();
	}

	private void Update()
	{
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0224: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0248: Unknown result type (might be due to invalid IL or missing references)
		//IL_024d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0458: Unknown result type (might be due to invalid IL or missing references)
		//IL_045d: Unknown result type (might be due to invalid IL or missing references)
		//IL_046b: Unknown result type (might be due to invalid IL or missing references)
		if (((Object)(object)mAnim != (Object)null && mAnim.isPlaying) || style == Style.None)
		{
			return;
		}
		float num = 1f;
		if ((Object)(object)panelContainer != (Object)null)
		{
			if (panelContainer.clipping == UIDrawCall.Clipping.None)
			{
				mRect.xMin = (float)(-Screen.width) * 0.5f;
				mRect.yMin = (float)(-Screen.height) * 0.5f;
				mRect.xMax = 0f - mRect.xMin;
				mRect.yMax = 0f - mRect.yMin;
			}
			else
			{
				Vector4 clipRange = panelContainer.clipRange;
				mRect.x = clipRange.x - clipRange.z * 0.5f;
				mRect.y = clipRange.y - clipRange.w * 0.5f;
				mRect.width = clipRange.z;
				mRect.height = clipRange.w;
			}
		}
		else if ((Object)(object)widgetContainer != (Object)null)
		{
			Transform cachedTransform = widgetContainer.cachedTransform;
			Vector3 localScale = cachedTransform.localScale;
			Vector3 localPosition = cachedTransform.localPosition;
			Vector3 val = Vector2.op_Implicit(widgetContainer.relativeSize);
			Vector3 val2 = Vector2.op_Implicit(widgetContainer.pivotOffset);
			val2.y--;
			val2.x *= widgetContainer.relativeSize.x * localScale.x;
			val2.y *= widgetContainer.relativeSize.y * localScale.y;
			mRect.x = localPosition.x + val2.x;
			mRect.y = localPosition.y + val2.y;
			mRect.width = val.x * localScale.x;
			mRect.height = val.y * localScale.y;
		}
		else
		{
			if (!((Object)(object)uiCamera != (Object)null))
			{
				return;
			}
			mRect = uiCamera.pixelRect;
			if ((Object)(object)mRoot != (Object)null)
			{
				num = mRoot.pixelSizeAdjustment;
			}
		}
		float num2 = mRect.width;
		float num3 = mRect.height;
		if (num != 1f && num3 > 1f)
		{
			float num4 = (float)mRoot.activeHeight / num3;
			num2 *= num4;
			num3 *= num4;
		}
		Vector3 localScale2 = mTrans.localScale;
		if (style == Style.BasedOnHeight)
		{
			localScale2.x = relativeSize.x * num3;
			localScale2.y = relativeSize.y * num3;
		}
		else if (style == Style.FillKeepingRatio)
		{
			float num5 = num2 / num3;
			if (initialSize.x / initialSize.y < num5)
			{
				float num6 = num2 / initialSize.x;
				localScale2.x = num2;
				localScale2.y = initialSize.y * num6;
			}
			else
			{
				float num7 = num3 / initialSize.y;
				localScale2.x = initialSize.x * num7;
				localScale2.y = num3;
			}
		}
		else if (style == Style.FitInternalKeepingRatio)
		{
			float num8 = num2 / num3;
			if (initialSize.x / initialSize.y > num8)
			{
				float num9 = num2 / initialSize.x;
				localScale2.x = num2;
				localScale2.y = initialSize.y * num9;
			}
			else
			{
				float num10 = num3 / initialSize.y;
				localScale2.x = initialSize.x * num10;
				localScale2.y = num3;
			}
		}
		else
		{
			if (style == Style.Both || style == Style.Horizontal)
			{
				localScale2.x = relativeSize.x * num2;
			}
			if (style == Style.Both || style == Style.Vertical)
			{
				localScale2.y = relativeSize.y * num3;
			}
		}
		if (mTrans.localScale != localScale2)
		{
			mTrans.localScale = localScale2;
		}
		if (runOnlyOnce && Application.isPlaying)
		{
			Object.Destroy((Object)(object)this);
		}
	}

	public UIStretch()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
	}
}
