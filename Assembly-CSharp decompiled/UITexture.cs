using UnityEngine;

[ExecuteInEditMode]
[AddComponentMenu("NGUI/UI/Texture")]
public class UITexture : UIWidget
{
	[HideInInspector]
	[SerializeField]
	private Rect mRect = new Rect(0f, 0f, 1f, 1f);

	[HideInInspector]
	[SerializeField]
	private Shader mShader;

	[HideInInspector]
	[SerializeField]
	private Texture mTexture;

	[HideInInspector]
	[SerializeField]
	private Material mMat;

	private bool mCreatingMat;

	private Material mDynamicMat;

	private int mPMA = -1;

	public Rect uvRect
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return mRect;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			if (mRect != value)
			{
				mRect = value;
				MarkAsChanged();
			}
		}
	}

	public Shader shader
	{
		get
		{
			if ((Object)(object)mShader == (Object)null)
			{
				Material val = material;
				if ((Object)(object)val != (Object)null)
				{
					mShader = val.shader;
				}
				if ((Object)(object)mShader == (Object)null)
				{
					mShader = Shader.Find("Unlit/Transparent Colored");
				}
			}
			return mShader;
		}
		set
		{
			if ((Object)(object)mShader != (Object)(object)value)
			{
				mShader = value;
				Material val = material;
				if ((Object)(object)val != (Object)null)
				{
					val.shader = value;
				}
				mPMA = -1;
			}
		}
	}

	public bool hasDynamicMaterial => (Object)(object)mDynamicMat != (Object)null;

	public override Material material
	{
		get
		{
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Expected Obj, but got Unknown
			if ((Object)(object)mMat != (Object)null)
			{
				return mMat;
			}
			if ((Object)(object)mDynamicMat != (Object)null)
			{
				return mDynamicMat;
			}
			if (!mCreatingMat && (Object)(object)mDynamicMat == (Object)null)
			{
				mCreatingMat = true;
				if ((Object)(object)mShader == (Object)null)
				{
					mShader = Shader.Find("Unlit/Texture");
				}
				Cleanup();
				mDynamicMat = new Material(mShader);
				((Object)mDynamicMat).hideFlags = (HideFlags)52;
				mDynamicMat.mainTexture = mTexture;
				mPMA = 0;
				mCreatingMat = false;
			}
			return mDynamicMat;
		}
		set
		{
			if ((Object)(object)mMat != (Object)(object)value)
			{
				Cleanup();
				mMat = value;
				mPMA = -1;
				MarkAsChanged();
			}
		}
	}

	public bool premultipliedAlpha
	{
		get
		{
			if (mPMA == -1)
			{
				Material val = material;
				mPMA = (((Object)(object)val != (Object)null && (Object)(object)val.shader != (Object)null && ((Object)val.shader).name.Contains("Premultiplied")) ? 1 : 0);
			}
			return mPMA == 1;
		}
	}

	public override Texture mainTexture
	{
		get
		{
			if ((Object)(object)mMat != (Object)null)
			{
				return mMat.mainTexture;
			}
			if ((Object)(object)mTexture != (Object)null)
			{
				return mTexture;
			}
			return null;
		}
		set
		{
			RemoveFromPanel();
			Material val = material;
			if ((Object)(object)val != (Object)null)
			{
				mPanel = null;
				mTexture = value;
				val.mainTexture = value;
				if (((Behaviour)this).enabled)
				{
					CreatePanel();
				}
			}
		}
	}

	private void OnDestroy()
	{
		Cleanup();
	}

	private void Cleanup()
	{
		if ((Object)(object)mDynamicMat != (Object)null)
		{
			NGUITools.Destroy((Object)(object)mDynamicMat);
			mDynamicMat = null;
		}
	}

	public override void MakePixelPerfect()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		Texture val = mainTexture;
		if ((Object)(object)val != (Object)null)
		{
			Vector3 localScale = cachedTransform.localScale;
			float num = val.width;
			Rect val2 = uvRect;
			localScale.x = num * val2.width;
			float num2 = val.height;
			val2 = uvRect;
			localScale.y = num2 * val2.height;
			localScale.z = 1f;
			cachedTransform.localScale = localScale;
		}
		base.MakePixelPerfect();
	}

	public override void OnFill(BetterList<Vector3> verts, BetterList<Vector2> uvs, BetterList<Color32> cols)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		Color val = color;
		val.a *= mPanel.alpha;
		Color32 item = Color32.op_Implicit(premultipliedAlpha ? NGUITools.ApplyPMA(val) : val);
		verts.Add(new Vector3(1f, 0f, 0f));
		verts.Add(new Vector3(1f, -1f, 0f));
		verts.Add(new Vector3(0f, -1f, 0f));
		verts.Add(new Vector3(0f, 0f, 0f));
		uvs.Add(new Vector2(mRect.xMax, mRect.yMax));
		uvs.Add(new Vector2(mRect.xMax, mRect.yMin));
		uvs.Add(new Vector2(mRect.xMin, mRect.yMin));
		uvs.Add(new Vector2(mRect.xMin, mRect.yMax));
		cols.Add(item);
		cols.Add(item);
		cols.Add(item);
		cols.Add(item);
	}

	public UITexture()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
	}
}
