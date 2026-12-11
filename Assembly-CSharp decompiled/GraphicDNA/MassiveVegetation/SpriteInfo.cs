using System;
using System.Globalization;
using UnityEngine;

namespace GraphicDNA.MassiveVegetation;

[Serializable]
public class SpriteInfo
{
	[SerializeField]
	public bool Enabled = true;

	[SerializeField]
	public Sprite Sprite;

	[SerializeField]
	private Vector2 mDefaultWorldSize = new Vector2(5f, 5f);

	[SerializeField]
	private float xCenter01 = 0.5f;

	[SerializeField]
	private float yCenter01 = 0.5f;

	[SerializeField]
	private Vector2 mAllowedSizeVariation;

	[SerializeField]
	private bool mAllowSpriteFlip = true;

	public Vector2 DefaultWorldSize
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return mDefaultWorldSize;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			mDefaultWorldSize = value;
		}
	}

	public Vector2 AllowedWorldSizeVariation
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return mAllowedSizeVariation;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			mAllowedSizeVariation = value;
		}
	}

	public Vector2 UVTopLeft
	{
		get
		{
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			return new Vector2(Sprite.uv[0].x, Sprite.uv[3].y);
		}
	}

	public Vector2 UVBottomRight
	{
		get
		{
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			return new Vector2(Sprite.uv[3].x, Sprite.uv[0].y);
		}
	}

	public float XCenter01
	{
		get
		{
			return xCenter01;
		}
		set
		{
			xCenter01 = value;
		}
	}

	public float YCenter01
	{
		get
		{
			return yCenter01;
		}
		set
		{
			yCenter01 = value;
		}
	}

	public bool AllowSpriteFlip
	{
		get
		{
			return mAllowSpriteFlip;
		}
		set
		{
			mAllowSpriteFlip = value;
		}
	}

	public float Aspect
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			Vector2 val = UVBottomRight - UVTopLeft;
			float x = val.x;
			float y = val.y;
			float result = 1f;
			if (y != 0f)
			{
				result = Math.Max(1E-05f, x / y);
			}
			return result;
		}
	}

	public SpriteInfo(Sprite pSprite)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		Enabled = true;
		Sprite = pSprite;
		string[] array = ((Object)pSprite).name.Split(new char[1] { '_' }, StringSplitOptions.RemoveEmptyEntries);
		float worldHeight = 5f;
		float allowedVariationHeight = 0.1f;
		if (array.Length > 2)
		{
			if (float.TryParse(array[1], NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var result))
			{
				worldHeight = Math.Max(1E-05f, result);
			}
			if (array.Length >= 3 && float.TryParse(array[2], NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out result))
			{
				allowedVariationHeight = Math.Max(0f, result);
			}
		}
		CalcSizesFromAspect(worldHeight, allowedVariationHeight);
	}

	public SpriteInfo(Sprite pSprite, Vector2 pDefaultWorldSize, Vector2 pAllowedSizeVariation)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		Enabled = true;
		Sprite = pSprite;
		mDefaultWorldSize = new Vector2(Math.Max(pDefaultWorldSize.x, 1E-05f), Math.Max(pDefaultWorldSize.y, 1E-05f));
		mAllowedSizeVariation = new Vector2(Math.Max(pAllowedSizeVariation.x, 0f), Math.Max(pAllowedSizeVariation.y, 0f));
		CalcPivotCenter();
	}

	public static float WidthFromHeightAspect(float worldHeight, float aspect)
	{
		return worldHeight * aspect;
	}

	public void CalcSizesFromAspect(float worldHeight, float allowedVariationHeight)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		float aspect = Aspect;
		mDefaultWorldSize = new Vector2(WidthFromHeightAspect(worldHeight, aspect), worldHeight);
		mAllowedSizeVariation = new Vector2(WidthFromHeightAspect(allowedVariationHeight, aspect), allowedVariationHeight);
		CalcPivotCenter();
	}

	public void CalcPivotCenter()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		XCenter01 = 0.5f;
		YCenter01 = 0.5f;
		if (!((Object)(object)Sprite == (Object)null))
		{
			float x = Sprite.pivot.x;
			Rect rect = Sprite.rect;
			float num = x / rect.width;
			float y = Sprite.pivot.y;
			rect = Sprite.rect;
			Vector2 val = new Vector2(num, y / rect.height);
			XCenter01 = val.x;
			YCenter01 = val.y;
		}
	}
}
