using System.Collections.Generic;
using System.Text;
using UnityEngine;

[ExecuteInEditMode]
[AddComponentMenu("NGUI/UI/Font")]
public class UIFont : MonoBehaviour
{
	public enum Alignment
	{
		Left,
		Center,
		Right
	}

	public enum SymbolStyle
	{
		None,
		Uncolored,
		Colored
	}

	[HideInInspector]
	[SerializeField]
	private Material mMat;

	[HideInInspector]
	[SerializeField]
	private Rect mUVRect = new Rect(0f, 0f, 1f, 1f);

	[HideInInspector]
	[SerializeField]
	private BMFont mFont = new BMFont();

	[HideInInspector]
	[SerializeField]
	private int mSpacingX;

	[HideInInspector]
	[SerializeField]
	private int mSpacingY;

	[HideInInspector]
	[SerializeField]
	private UIAtlas mAtlas;

	[HideInInspector]
	[SerializeField]
	private UIFont mReplacement;

	[HideInInspector]
	[SerializeField]
	private float mPixelSize = 1f;

	[HideInInspector]
	[SerializeField]
	private List<BMSymbol> mSymbols = new List<BMSymbol>();

	[HideInInspector]
	[SerializeField]
	private Font mDynamicFont;

	[HideInInspector]
	[SerializeField]
	private int mDynamicFontSize = 16;

	[HideInInspector]
	[SerializeField]
	private FontStyle mDynamicFontStyle;

	[HideInInspector]
	[SerializeField]
	private float mDynamicFontOffset;

	private UIAtlas.Sprite mSprite;

	private int mPMA = -1;

	private bool mSpriteSet;

	private List<Color> mColors = new List<Color>();

	private static CharacterInfo mTemp;

	private static CharacterInfo mChar;

	public BMFont bmFont
	{
		get
		{
			if (!((Object)(object)mReplacement != (Object)null))
			{
				return mFont;
			}
			return mReplacement.bmFont;
		}
	}

	public int texWidth
	{
		get
		{
			if (!((Object)(object)mReplacement != (Object)null))
			{
				if (mFont == null)
				{
					return 1;
				}
				return mFont.texWidth;
			}
			return mReplacement.texWidth;
		}
	}

	public int texHeight
	{
		get
		{
			if (!((Object)(object)mReplacement != (Object)null))
			{
				if (mFont == null)
				{
					return 1;
				}
				return mFont.texHeight;
			}
			return mReplacement.texHeight;
		}
	}

	public bool hasSymbols
	{
		get
		{
			if (!((Object)(object)mReplacement != (Object)null))
			{
				return mSymbols.Count != 0;
			}
			return mReplacement.hasSymbols;
		}
	}

	public List<BMSymbol> symbols
	{
		get
		{
			if (!((Object)(object)mReplacement != (Object)null))
			{
				return mSymbols;
			}
			return mReplacement.symbols;
		}
	}

	public UIAtlas atlas
	{
		get
		{
			if (!((Object)(object)mReplacement != (Object)null))
			{
				return mAtlas;
			}
			return mReplacement.atlas;
		}
		set
		{
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			if ((Object)(object)mReplacement != (Object)null)
			{
				mReplacement.atlas = value;
			}
			else
			{
				if (!((Object)(object)mAtlas != (Object)(object)value))
				{
					return;
				}
				if ((Object)(object)value == (Object)null)
				{
					if ((Object)(object)mAtlas != (Object)null)
					{
						mMat = mAtlas.spriteMaterial;
					}
					if (sprite != null)
					{
						mUVRect = uvRect;
					}
				}
				mPMA = -1;
				mAtlas = value;
				MarkAsDirty();
			}
		}
	}

	public Material material
	{
		get
		{
			if ((Object)(object)mReplacement != (Object)null)
			{
				return mReplacement.material;
			}
			if ((Object)(object)mAtlas != (Object)null)
			{
				return mAtlas.spriteMaterial;
			}
			if ((Object)(object)mMat != (Object)null)
			{
				if ((Object)(object)mDynamicFont != (Object)null && (Object)(object)mMat != (Object)(object)mDynamicFont.material)
				{
					mMat.mainTexture = mDynamicFont.material.mainTexture;
				}
				return mMat;
			}
			if ((Object)(object)mDynamicFont != (Object)null)
			{
				return mDynamicFont.material;
			}
			return null;
		}
		set
		{
			if ((Object)(object)mReplacement != (Object)null)
			{
				mReplacement.material = value;
			}
			else if ((Object)(object)mMat != (Object)(object)value)
			{
				mPMA = -1;
				mMat = value;
				MarkAsDirty();
			}
		}
	}

	public float pixelSize
	{
		get
		{
			if ((Object)(object)mReplacement != (Object)null)
			{
				return mReplacement.pixelSize;
			}
			if ((Object)(object)mAtlas != (Object)null)
			{
				return mAtlas.pixelSize;
			}
			return mPixelSize;
		}
		set
		{
			if ((Object)(object)mReplacement != (Object)null)
			{
				mReplacement.pixelSize = value;
				return;
			}
			if ((Object)(object)mAtlas != (Object)null)
			{
				mAtlas.pixelSize = value;
				return;
			}
			float num = Mathf.Clamp(value, 0.25f, 4f);
			if (mPixelSize != num)
			{
				mPixelSize = num;
				MarkAsDirty();
			}
		}
	}

	public bool premultipliedAlpha
	{
		get
		{
			if ((Object)(object)mReplacement != (Object)null)
			{
				return mReplacement.premultipliedAlpha;
			}
			if ((Object)(object)mAtlas != (Object)null)
			{
				return mAtlas.premultipliedAlpha;
			}
			if (mPMA == -1)
			{
				Material val = material;
				mPMA = (((Object)(object)val != (Object)null && (Object)(object)val.shader != (Object)null && ((Object)val.shader).name.Contains("Premultiplied")) ? 1 : 0);
			}
			return mPMA == 1;
		}
	}

	public Texture2D texture
	{
		get
		{
			if ((Object)(object)mReplacement != (Object)null)
			{
				return mReplacement.texture;
			}
			Material val = material;
			if (!((Object)(object)val != (Object)null))
			{
				return null;
			}
			Texture mainTexture = val.mainTexture;
			return (Texture2D)(object)((mainTexture is Texture2D) ? mainTexture : null);
		}
	}

	public Rect uvRect
	{
		get
		{
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0157: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			if ((Object)(object)mReplacement != (Object)null)
			{
				return mReplacement.uvRect;
			}
			if ((Object)(object)mAtlas != (Object)null && mSprite == null && sprite != null)
			{
				Texture val = mAtlas.texture;
				if ((Object)(object)val != (Object)null)
				{
					mUVRect = mSprite.outer;
					if (mAtlas.coordinates == UIAtlas.Coordinates.Pixels)
					{
						mUVRect = NGUIMath.ConvertToTexCoords(mUVRect, val.width, val.height);
					}
					if (mSprite.hasPadding)
					{
						Rect val2 = mUVRect;
						mUVRect.xMin = val2.xMin - mSprite.paddingLeft * val2.width;
						mUVRect.yMin = val2.yMin - mSprite.paddingBottom * val2.height;
						mUVRect.xMax = val2.xMax + mSprite.paddingRight * val2.width;
						mUVRect.yMax = val2.yMax + mSprite.paddingTop * val2.height;
					}
					if (mSprite.hasPadding)
					{
						Trim();
					}
				}
			}
			return mUVRect;
		}
		set
		{
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			if ((Object)(object)mReplacement != (Object)null)
			{
				mReplacement.uvRect = value;
			}
			else if (sprite == null && mUVRect != value)
			{
				mUVRect = value;
				MarkAsDirty();
			}
		}
	}

	public string spriteName
	{
		get
		{
			if (!((Object)(object)mReplacement != (Object)null))
			{
				return mFont.spriteName;
			}
			return mReplacement.spriteName;
		}
		set
		{
			if ((Object)(object)mReplacement != (Object)null)
			{
				mReplacement.spriteName = value;
			}
			else if (mFont.spriteName != value)
			{
				mFont.spriteName = value;
				MarkAsDirty();
			}
		}
	}

	public int horizontalSpacing
	{
		get
		{
			if (!((Object)(object)mReplacement != (Object)null))
			{
				return mSpacingX;
			}
			return mReplacement.horizontalSpacing;
		}
		set
		{
			if ((Object)(object)mReplacement != (Object)null)
			{
				mReplacement.horizontalSpacing = value;
			}
			else if (mSpacingX != value)
			{
				mSpacingX = value;
				MarkAsDirty();
			}
		}
	}

	public int verticalSpacing
	{
		get
		{
			if (!((Object)(object)mReplacement != (Object)null))
			{
				return mSpacingY;
			}
			return mReplacement.verticalSpacing;
		}
		set
		{
			if ((Object)(object)mReplacement != (Object)null)
			{
				mReplacement.verticalSpacing = value;
			}
			else if (mSpacingY != value)
			{
				mSpacingY = value;
				MarkAsDirty();
			}
		}
	}

	public bool isValid
	{
		get
		{
			if (!((Object)(object)mDynamicFont != (Object)null))
			{
				return mFont.isValid;
			}
			return true;
		}
	}

	public int size
	{
		get
		{
			if (!((Object)(object)mReplacement != (Object)null))
			{
				if (!isDynamic)
				{
					return mFont.charSize;
				}
				return mDynamicFontSize;
			}
			return mReplacement.size;
		}
	}

	public UIAtlas.Sprite sprite
	{
		get
		{
			if ((Object)(object)mReplacement != (Object)null)
			{
				return mReplacement.sprite;
			}
			if (!mSpriteSet)
			{
				mSprite = null;
			}
			if (mSprite == null)
			{
				if ((Object)(object)mAtlas != (Object)null && !string.IsNullOrEmpty(mFont.spriteName))
				{
					mSprite = mAtlas.GetSprite(mFont.spriteName);
					if (mSprite == null)
					{
						mSprite = mAtlas.GetSprite(((Object)this).name);
					}
					mSpriteSet = true;
					if (mSprite == null)
					{
						mFont.spriteName = null;
					}
				}
				int i = 0;
				for (int count = mSymbols.Count; i < count; i++)
				{
					symbols[i].MarkAsDirty();
				}
			}
			return mSprite;
		}
	}

	public UIFont replacement
	{
		get
		{
			return mReplacement;
		}
		set
		{
			UIFont uIFont = value;
			if ((Object)(object)uIFont == (Object)(object)this)
			{
				uIFont = null;
			}
			if ((Object)(object)mReplacement != (Object)(object)uIFont)
			{
				if ((Object)(object)uIFont != (Object)null && (Object)(object)uIFont.replacement == (Object)(object)this)
				{
					uIFont.replacement = null;
				}
				if ((Object)(object)mReplacement != (Object)null)
				{
					MarkAsDirty();
				}
				mReplacement = uIFont;
				MarkAsDirty();
			}
		}
	}

	public bool isDynamic => (Object)(object)mDynamicFont != (Object)null;

	public Font dynamicFont
	{
		get
		{
			if (!((Object)(object)mReplacement != (Object)null))
			{
				return mDynamicFont;
			}
			return mReplacement.dynamicFont;
		}
		set
		{
			if ((Object)(object)mReplacement != (Object)null)
			{
				mReplacement.dynamicFont = value;
			}
			else if ((Object)(object)mDynamicFont != (Object)(object)value)
			{
				if ((Object)(object)mDynamicFont != (Object)null)
				{
					material = null;
				}
				mDynamicFont = value;
				MarkAsDirty();
			}
		}
	}

	public int dynamicFontSize
	{
		get
		{
			if (!((Object)(object)mReplacement != (Object)null))
			{
				return mDynamicFontSize;
			}
			return mReplacement.dynamicFontSize;
		}
		set
		{
			if ((Object)(object)mReplacement != (Object)null)
			{
				mReplacement.dynamicFontSize = value;
				return;
			}
			value = Mathf.Clamp(value, 4, 128);
			if (mDynamicFontSize != value)
			{
				mDynamicFontSize = value;
				MarkAsDirty();
			}
		}
	}

	public FontStyle dynamicFontStyle
	{
		get
		{
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			if (!((Object)(object)mReplacement != (Object)null))
			{
				return mDynamicFontStyle;
			}
			return mReplacement.dynamicFontStyle;
		}
		set
		{
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			if ((Object)(object)mReplacement != (Object)null)
			{
				mReplacement.dynamicFontStyle = value;
			}
			else if (mDynamicFontStyle != value)
			{
				mDynamicFontStyle = value;
				MarkAsDirty();
			}
		}
	}

	private Texture dynamicTexture
	{
		get
		{
			if (Object.op_Implicit((Object)(object)mReplacement))
			{
				return mReplacement.dynamicTexture;
			}
			if (isDynamic)
			{
				return mDynamicFont.material.mainTexture;
			}
			return null;
		}
	}

	private void Trim()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		Texture val = mAtlas.texture;
		if ((Object)(object)val != (Object)null && mSprite != null)
		{
			Rect val2 = NGUIMath.ConvertToPixels(mUVRect, ((Texture)texture).width, ((Texture)texture).height, round: true);
			Rect val3 = ((mAtlas.coordinates == UIAtlas.Coordinates.TexCoords) ? NGUIMath.ConvertToPixels(mSprite.outer, val.width, val.height, round: true) : mSprite.outer);
			int xMin = Mathf.RoundToInt(val3.xMin - val2.xMin);
			int yMin = Mathf.RoundToInt(val3.yMin - val2.yMin);
			int xMax = Mathf.RoundToInt(val3.xMax - val2.xMin);
			int yMax = Mathf.RoundToInt(val3.yMax - val2.yMin);
			mFont.Trim(xMin, yMin, xMax, yMax);
		}
	}

	private bool References(UIFont font)
	{
		if ((Object)(object)font == (Object)null)
		{
			return false;
		}
		if ((Object)(object)font == (Object)(object)this)
		{
			return true;
		}
		if (!((Object)(object)mReplacement != (Object)null))
		{
			return false;
		}
		return mReplacement.References(font);
	}

	public static bool CheckIfRelated(UIFont a, UIFont b)
	{
		if ((Object)(object)a == (Object)null || (Object)(object)b == (Object)null)
		{
			return false;
		}
		if (a.isDynamic && b.isDynamic && a.dynamicFont.fontNames[0] == b.dynamicFont.fontNames[0])
		{
			return true;
		}
		if (!((Object)(object)a == (Object)(object)b) && !a.References(b))
		{
			return b.References(a);
		}
		return true;
	}

	public void MarkAsDirty()
	{
		if ((Object)(object)mReplacement != (Object)null)
		{
			mReplacement.MarkAsDirty();
		}
		mSprite = null;
		UILabel[] array = NGUITools.FindActive<UILabel>();
		int i = 0;
		for (int num = array.Length; i < num; i++)
		{
			UILabel uILabel = array[i];
			if (((Behaviour)uILabel).enabled && NGUITools.GetActive(((Component)uILabel).gameObject) && CheckIfRelated(this, uILabel.font))
			{
				UIFont font = uILabel.font;
				uILabel.font = null;
				uILabel.font = font;
			}
		}
		int j = 0;
		for (int count = mSymbols.Count; j < count; j++)
		{
			symbols[j].MarkAsDirty();
		}
	}

	public void Request(string text)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		if (!string.IsNullOrEmpty(text))
		{
			if ((Object)(object)mReplacement != (Object)null)
			{
				mReplacement.Request(text);
			}
			else if ((Object)(object)mDynamicFont != (Object)null)
			{
				mDynamicFont.RequestCharactersInTexture("j", mDynamicFontSize, mDynamicFontStyle);
				mDynamicFont.GetCharacterInfo('j', ref mTemp, mDynamicFontSize, mDynamicFontStyle);
				mDynamicFontOffset = mDynamicFontSize + mTemp.maxY;
				mDynamicFont.RequestCharactersInTexture(text, mDynamicFontSize, mDynamicFontStyle);
			}
		}
	}

	public Vector2 CalculatePrintedSize(string text, bool encoding, SymbolStyle symbolStyle)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)mReplacement != (Object)null)
		{
			return mReplacement.CalculatePrintedSize(text, encoding, symbolStyle);
		}
		Vector2 zero = Vector2.zero;
		bool flag = isDynamic;
		if (flag || (mFont != null && mFont.isValid && !string.IsNullOrEmpty(text)))
		{
			if (encoding)
			{
				text = NGUITools.StripSymbols(text);
			}
			if ((Object)(object)mDynamicFont != (Object)null)
			{
				mDynamicFont.RequestCharactersInTexture(text, mDynamicFontSize);
			}
			int length = text.Length;
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			int num5 = size;
			int num6 = num5 + mSpacingY;
			bool flag2 = encoding && symbolStyle != SymbolStyle.None && hasSymbols;
			for (int i = 0; i < length; i++)
			{
				char c = text[i];
				if (c == '\n')
				{
					if (num2 > num)
					{
						num = num2;
					}
					num2 = 0;
					num3 += num6;
					num4 = 0;
				}
				else if (c < ' ')
				{
					num4 = 0;
				}
				else if (!flag)
				{
					BMSymbol bMSymbol = (flag2 ? MatchSymbol(text, i, length) : null);
					if (bMSymbol == null)
					{
						BMGlyph glyph = mFont.GetGlyph(c);
						if (glyph != null)
						{
							num2 += mSpacingX + ((num4 != 0) ? (glyph.advance + glyph.GetKerning(num4)) : glyph.advance);
							num4 = c;
						}
					}
					else
					{
						num2 += mSpacingX + bMSymbol.width;
						i += bMSymbol.length - 1;
						num4 = 0;
					}
				}
				else if (mDynamicFont.GetCharacterInfo(c, ref mChar, mDynamicFontSize, mDynamicFontStyle))
				{
					num2 += mSpacingX + mChar.advance;
				}
			}
			float num7 = ((num5 > 0) ? (1f / (float)num5) : 1f);
			zero.x = num7 * (float)((num2 > num) ? num2 : num);
			zero.y = num7 * (float)(num3 + num6);
		}
		return zero;
	}

	private static void EndLine(ref StringBuilder s)
	{
		int num = s.Length - 1;
		if (num > 0 && s[num] == ' ')
		{
			s[num] = '\n';
		}
		else
		{
			s.Append('\n');
		}
	}

	public string GetEndOfLineThatFits(string text, float maxWidth, bool encoding, SymbolStyle symbolStyle)
	{
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)mReplacement != (Object)null)
		{
			return mReplacement.GetEndOfLineThatFits(text, maxWidth, encoding, symbolStyle);
		}
		int num = Mathf.RoundToInt(maxWidth * (float)size);
		if (num < 1)
		{
			return text;
		}
		if ((Object)(object)mDynamicFont != (Object)null)
		{
			mDynamicFont.RequestCharactersInTexture(text, mDynamicFontSize);
		}
		int length = text.Length;
		int num2 = num;
		BMGlyph bMGlyph = null;
		int num3 = length;
		bool flag = encoding && symbolStyle != SymbolStyle.None && hasSymbols;
		bool flag2 = isDynamic;
		while (num3 > 0 && num2 > 0)
		{
			char c = text[--num3];
			BMSymbol bMSymbol = (flag ? MatchSymbol(text, num3, length) : null);
			int num4 = mSpacingX;
			if (!flag2)
			{
				if (bMSymbol != null)
				{
					num4 += bMSymbol.advance;
				}
				else
				{
					BMGlyph glyph = mFont.GetGlyph(c);
					if (glyph == null)
					{
						bMGlyph = null;
						continue;
					}
					num4 += glyph.advance + (bMGlyph?.GetKerning(c) ?? 0);
					bMGlyph = glyph;
				}
			}
			else if (mDynamicFont.GetCharacterInfo(c, ref mChar, mDynamicFontSize, mDynamicFontStyle))
			{
				num4 += mChar.advance;
			}
			num2 -= num4;
		}
		if (num2 < 0)
		{
			num3++;
		}
		return text.Substring(num3, length - num3);
	}

	public bool WrapText(string text, out string finalText, float width, float height, int lines, bool encoding, SymbolStyle symbolStyle)
	{
		//IL_02ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)mReplacement != (Object)null)
		{
			return mReplacement.WrapText(text, out finalText, width, height, lines, encoding, symbolStyle);
		}
		if (width == 0f)
		{
			width = 100000f;
		}
		if (height == 0f)
		{
			height = 100000f;
		}
		int num = Mathf.FloorToInt(width * (float)size);
		int num2 = Mathf.FloorToInt(height * (float)size);
		if (num < 1 || num2 < 1)
		{
			finalText = "";
			return false;
		}
		int num3 = ((lines > 0) ? lines : 999999);
		if (height != 0f)
		{
			num3 = Mathf.Min(num3, Mathf.FloorToInt(height));
			if (num3 == 0)
			{
				finalText = "";
				return false;
			}
		}
		if ((Object)(object)mDynamicFont != (Object)null)
		{
			mDynamicFont.RequestCharactersInTexture(text, mDynamicFontSize);
		}
		StringBuilder s = new StringBuilder();
		int length = text.Length;
		int num4 = num;
		int num5 = 0;
		int i = 0;
		int j = 0;
		bool flag = true;
		bool flag2 = lines != 1;
		int num6 = 1;
		bool flag3 = encoding && symbolStyle != SymbolStyle.None && hasSymbols;
		bool flag4 = isDynamic;
		for (; j < length; j++)
		{
			char c = text[j];
			if (c == '\n')
			{
				if (!flag2 || num6 == num3)
				{
					break;
				}
				num4 = num;
				if (i < j)
				{
					s.Append(text.Substring(i, j - i + 1));
				}
				else
				{
					s.Append(c);
				}
				flag = true;
				num6++;
				i = j + 1;
				num5 = 0;
				continue;
			}
			if (c == ' ' && num5 != 32 && i < j)
			{
				s.Append(text.Substring(i, j - i + 1));
				flag = false;
				i = j + 1;
				num5 = c;
			}
			if (encoding && c == '[' && j + 2 < length)
			{
				if (text[j + 1] == '-' && text[j + 2] == ']')
				{
					j += 2;
					continue;
				}
				if (j + 7 < length && text[j + 7] == ']' && NGUITools.EncodeColor(NGUITools.ParseColor(text, j + 1)) == text.Substring(j + 1, 6).ToUpper())
				{
					j += 7;
					continue;
				}
			}
			BMSymbol bMSymbol = (flag3 ? MatchSymbol(text, j, length) : null);
			int num7 = mSpacingX;
			if (!flag4)
			{
				if (bMSymbol != null)
				{
					num7 += bMSymbol.advance;
				}
				else
				{
					BMGlyph bMGlyph = ((bMSymbol == null) ? mFont.GetGlyph(c) : null);
					if (bMGlyph == null)
					{
						continue;
					}
					num7 += ((num5 != 0) ? (bMGlyph.advance + bMGlyph.GetKerning(num5)) : bMGlyph.advance);
				}
			}
			else if (mDynamicFont.GetCharacterInfo(c, ref mChar, mDynamicFontSize, mDynamicFontStyle))
			{
				num7 += mChar.advance;
			}
			num4 -= num7;
			if (num4 < 0)
			{
				if (!flag && flag2 && num6 != num3)
				{
					for (; i < length && text[i] == ' '; i++)
					{
					}
					flag = true;
					num4 = num;
					j = i - 1;
					num5 = 0;
					if (!flag2 || num6 == num3)
					{
						break;
					}
					num6++;
					EndLine(ref s);
					continue;
				}
				s.Append(text.Substring(i, Mathf.Max(0, j - i)));
				if (!flag2 || num6 == num3)
				{
					i = j;
					break;
				}
				EndLine(ref s);
				flag = true;
				num6++;
				if (c == ' ')
				{
					i = j + 1;
					num4 = num;
				}
				else
				{
					i = j;
					num4 = num - num7;
				}
				num5 = 0;
			}
			else
			{
				num5 = c;
			}
			if (!flag4 && bMSymbol != null)
			{
				j += bMSymbol.length - 1;
				num5 = 0;
			}
		}
		if (i < j)
		{
			s.Append(text.Substring(i, j - i));
		}
		finalText = s.ToString();
		if (flag2 && j != length)
		{
			if (lines > 0)
			{
				return num6 <= lines;
			}
			return false;
		}
		return true;
	}

	public bool WrapText(string text, out string finalText, float maxWidth, float maxHeight, int maxLineCount, bool encoding)
	{
		return WrapText(text, out finalText, maxWidth, maxHeight, maxLineCount, encoding, SymbolStyle.None);
	}

	public bool WrapText(string text, out string finalText, float maxWidth, float maxHeight, int maxLineCount)
	{
		return WrapText(text, out finalText, maxWidth, maxHeight, maxLineCount, encoding: false, SymbolStyle.None);
	}

	private void Align(BetterList<Vector3> verts, int indexOffset, Alignment alignment, int x, int lineWidth)
	{
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		if (alignment == Alignment.Left)
		{
			return;
		}
		int num = size;
		if (num <= 0)
		{
			return;
		}
		float num2 = 0f;
		if (alignment == Alignment.Right)
		{
			num2 = Mathf.RoundToInt((float)(lineWidth - x));
			if (num2 < 0f)
			{
				num2 = 0f;
			}
			num2 /= (float)size;
		}
		else
		{
			num2 = Mathf.RoundToInt((float)(lineWidth - x) * 0.5f);
			if (num2 < 0f)
			{
				num2 = 0f;
			}
			num2 /= (float)size;
			if ((lineWidth & 1) == 1)
			{
				num2 += 0.5f / (float)num;
			}
		}
		for (int i = indexOffset; i < verts.size; i++)
		{
			Vector3 val = verts.buffer[i];
			val.x += num2;
			verts.buffer[i] = val;
		}
	}

	public void Print(string text, Color32 color, BetterList<Vector3> verts, BetterList<Vector2> uvs, BetterList<Color32> cols, bool encoding, SymbolStyle symbolStyle, Alignment alignment, int lineWidth, bool premultiply)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0633: Unknown result type (might be due to invalid IL or missing references)
		//IL_0644: Unknown result type (might be due to invalid IL or missing references)
		//IL_0660: Unknown result type (might be due to invalid IL or missing references)
		//IL_0684: Unknown result type (might be due to invalid IL or missing references)
		//IL_068b: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_06da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_042b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0444: Unknown result type (might be due to invalid IL or missing references)
		//IL_045e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0465: Unknown result type (might be due to invalid IL or missing references)
		//IL_047c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0483: Unknown result type (might be due to invalid IL or missing references)
		//IL_049a: Unknown result type (might be due to invalid IL or missing references)
		//IL_049f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0782: Unknown result type (might be due to invalid IL or missing references)
		//IL_0789: Unknown result type (might be due to invalid IL or missing references)
		//IL_0790: Unknown result type (might be due to invalid IL or missing references)
		//IL_079c: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_07aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_07bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_07de: Unknown result type (might be due to invalid IL or missing references)
		//IL_0718: Unknown result type (might be due to invalid IL or missing references)
		//IL_071f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0726: Unknown result type (might be due to invalid IL or missing references)
		//IL_0732: Unknown result type (might be due to invalid IL or missing references)
		//IL_0739: Unknown result type (might be due to invalid IL or missing references)
		//IL_0740: Unknown result type (might be due to invalid IL or missing references)
		//IL_074c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0753: Unknown result type (might be due to invalid IL or missing references)
		//IL_075a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0766: Unknown result type (might be due to invalid IL or missing references)
		//IL_076d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0774: Unknown result type (might be due to invalid IL or missing references)
		//IL_051c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0521: Unknown result type (might be due to invalid IL or missing references)
		//IL_0526: Unknown result type (might be due to invalid IL or missing references)
		//IL_052a: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0802: Unknown result type (might be due to invalid IL or missing references)
		//IL_0809: Unknown result type (might be due to invalid IL or missing references)
		//IL_0810: Unknown result type (might be due to invalid IL or missing references)
		//IL_081b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0822: Unknown result type (might be due to invalid IL or missing references)
		//IL_0829: Unknown result type (might be due to invalid IL or missing references)
		//IL_0834: Unknown result type (might be due to invalid IL or missing references)
		//IL_083b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0842: Unknown result type (might be due to invalid IL or missing references)
		//IL_053c: Unknown result type (might be due to invalid IL or missing references)
		//IL_054f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0556: Unknown result type (might be due to invalid IL or missing references)
		//IL_055d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0568: Unknown result type (might be due to invalid IL or missing references)
		//IL_056f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0576: Unknown result type (might be due to invalid IL or missing references)
		//IL_0581: Unknown result type (might be due to invalid IL or missing references)
		//IL_0588: Unknown result type (might be due to invalid IL or missing references)
		//IL_058f: Unknown result type (might be due to invalid IL or missing references)
		//IL_059a: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_05dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0602: Unknown result type (might be due to invalid IL or missing references)
		//IL_0609: Unknown result type (might be due to invalid IL or missing references)
		//IL_0610: Unknown result type (might be due to invalid IL or missing references)
		//IL_0509: Unknown result type (might be due to invalid IL or missing references)
		//IL_025c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0275: Unknown result type (might be due to invalid IL or missing references)
		//IL_028f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0296: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0307: Unknown result type (might be due to invalid IL or missing references)
		//IL_0321: Unknown result type (might be due to invalid IL or missing references)
		//IL_0381: Unknown result type (might be due to invalid IL or missing references)
		//IL_0382: Unknown result type (might be due to invalid IL or missing references)
		//IL_0387: Unknown result type (might be due to invalid IL or missing references)
		//IL_0389: Unknown result type (might be due to invalid IL or missing references)
		//IL_0390: Unknown result type (might be due to invalid IL or missing references)
		//IL_0395: Unknown result type (might be due to invalid IL or missing references)
		//IL_036b: Unknown result type (might be due to invalid IL or missing references)
		//IL_040d: Unknown result type (might be due to invalid IL or missing references)
		//IL_040f: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)mReplacement != (Object)null)
		{
			mReplacement.Print(text, color, verts, uvs, cols, encoding, symbolStyle, alignment, lineWidth, premultiply);
		}
		else
		{
			if (text == null)
			{
				return;
			}
			if (!isValid)
			{
				Debug.LogError((object)"Attempting to print using an invalid font!");
				return;
			}
			if ((Object)(object)mDynamicFont != (Object)null)
			{
				mDynamicFont.RequestCharactersInTexture(text, mDynamicFontSize);
			}
			bool flag = isDynamic;
			mColors.Clear();
			mColors.Add(Color32.op_Implicit(color));
			int num = size;
			Vector2 val = (Vector2)((num > 0) ? new Vector2(1f / (float)num, 1f / (float)num) : Vector2.one);
			int num2 = verts.size;
			int num3 = 0;
			int num4 = 0;
			int num5 = 0;
			int num6 = 0;
			int num7 = num + mSpacingY;
			Vector3 zero = Vector3.zero;
			Vector3 zero2 = Vector3.zero;
			Vector2 val2 = Vector2.zero;
			Vector2 val3 = Vector2.zero;
			Rect val4 = uvRect;
			float num8 = val4.width / (float)mFont.texWidth;
			float num9 = mUVRect.height / (float)mFont.texHeight;
			int length = text.Length;
			bool flag2 = encoding && symbolStyle != SymbolStyle.None && hasSymbols && sprite != null;
			for (int i = 0; i < length; i++)
			{
				char c = text[i];
				if (c == '\n')
				{
					if (num4 > num3)
					{
						num3 = num4;
					}
					if (alignment != Alignment.Left)
					{
						Align(verts, num2, alignment, num4, lineWidth);
						num2 = verts.size;
					}
					num4 = 0;
					num5 += num7;
					num6 = 0;
					continue;
				}
				if (c < ' ')
				{
					num6 = 0;
					continue;
				}
				if (encoding && c == '[')
				{
					int num10 = NGUITools.ParseSymbol(text, i, mColors, premultiply);
					if (num10 > 0)
					{
						color = Color32.op_Implicit(mColors[mColors.Count - 1]);
						i += num10 - 1;
						continue;
					}
				}
				if (!flag)
				{
					BMSymbol bMSymbol = (flag2 ? MatchSymbol(text, i, length) : null);
					if (bMSymbol == null)
					{
						BMGlyph glyph = mFont.GetGlyph(c);
						if (glyph == null)
						{
							continue;
						}
						if (num6 != 0)
						{
							num4 += glyph.GetKerning(num6);
						}
						if (c == ' ')
						{
							num4 += mSpacingX + glyph.advance;
							num6 = c;
							continue;
						}
						zero.x = val.x * (float)(num4 + glyph.offsetX);
						zero.y = (0f - val.y) * (float)(num5 + glyph.offsetY);
						zero2.x = zero.x + val.x * (float)glyph.width;
						zero2.y = zero.y - val.y * (float)glyph.height;
						val2.x = mUVRect.xMin + num8 * (float)glyph.x;
						val2.y = mUVRect.yMax - num9 * (float)glyph.y;
						val3.x = val2.x + num8 * (float)glyph.width;
						val3.y = val2.y - num9 * (float)glyph.height;
						num4 += mSpacingX + glyph.advance;
						num6 = c;
						if (glyph.channel == 0 || glyph.channel == 15)
						{
							for (int j = 0; j < 4; j++)
							{
								cols.Add(color);
							}
						}
						else
						{
							Color val5 = Color32.op_Implicit(color);
							val5 *= 0.49f;
							switch (glyph.channel)
							{
							case 1:
								val5.b += 0.51f;
								break;
							case 2:
								val5.g += 0.51f;
								break;
							case 4:
								val5.r += 0.51f;
								break;
							case 8:
								val5.a += 0.51f;
								break;
							}
							for (int k = 0; k < 4; k++)
							{
								cols.Add(Color32.op_Implicit(val5));
							}
						}
					}
					else
					{
						zero.x = val.x * (float)(num4 + bMSymbol.offsetX);
						zero.y = (0f - val.y) * (float)(num5 + bMSymbol.offsetY);
						zero2.x = zero.x + val.x * (float)bMSymbol.width;
						zero2.y = zero.y - val.y * (float)bMSymbol.height;
						Rect val6 = bMSymbol.uvRect;
						val2.x = val6.xMin;
						val2.y = val6.yMax;
						val3.x = val6.xMax;
						val3.y = val6.yMin;
						num4 += mSpacingX + bMSymbol.advance;
						i += bMSymbol.length - 1;
						num6 = 0;
						if (symbolStyle == SymbolStyle.Colored)
						{
							for (int l = 0; l < 4; l++)
							{
								cols.Add(color);
							}
						}
						else
						{
							Color32 item = Color32.op_Implicit(Color.white);
							item.a = color.a;
							for (int m = 0; m < 4; m++)
							{
								cols.Add(item);
							}
						}
					}
					verts.Add(new Vector3(zero2.x, zero.y));
					verts.Add(new Vector3(zero2.x, zero2.y));
					verts.Add(new Vector3(zero.x, zero2.y));
					verts.Add(new Vector3(zero.x, zero.y));
					uvs.Add(new Vector2(val3.x, val2.y));
					uvs.Add(new Vector2(val3.x, val3.y));
					uvs.Add(new Vector2(val2.x, val3.y));
					uvs.Add(new Vector2(val2.x, val2.y));
				}
				else if (mDynamicFont.GetCharacterInfo(c, ref mChar, mDynamicFontSize, mDynamicFontStyle))
				{
					zero.x = val.x * (float)(num4 + mChar.minX);
					zero.y = (0f - val.y) * ((float)(num5 - mChar.maxY) + mDynamicFontOffset);
					zero2.x = zero.x + val.x * (float)mChar.advance;
					zero2.y = zero.y - val.y * (float)mChar.size;
					val2 = mChar.uvBottomLeft;
					val3 = mChar.uvTopRight;
					num4 += mSpacingX + mChar.advance;
					for (int n = 0; n < 4; n++)
					{
						cols.Add(color);
					}
					if (mChar.flipped)
					{
						uvs.Add(new Vector2(val2.x, val3.y));
						uvs.Add(new Vector2(val2.x, val2.y));
						uvs.Add(new Vector2(val3.x, val2.y));
						uvs.Add(new Vector2(val3.x, val3.y));
					}
					else
					{
						uvs.Add(new Vector2(val3.x, val2.y));
						uvs.Add(new Vector2(val2.x, val2.y));
						uvs.Add(new Vector2(val2.x, val3.y));
						uvs.Add(new Vector2(val3.x, val3.y));
					}
					verts.Add(new Vector3(zero2.x, zero.y));
					verts.Add(new Vector3(zero.x, zero.y));
					verts.Add(new Vector3(zero.x, zero2.y));
					verts.Add(new Vector3(zero2.x, zero2.y));
				}
			}
			if (alignment != Alignment.Left && num2 < verts.size)
			{
				Align(verts, num2, alignment, num4, lineWidth);
				num2 = verts.size;
			}
		}
	}

	private BMSymbol GetSymbol(string sequence, bool createIfMissing)
	{
		int i = 0;
		for (int count = mSymbols.Count; i < count; i++)
		{
			BMSymbol bMSymbol = mSymbols[i];
			if (bMSymbol.sequence == sequence)
			{
				return bMSymbol;
			}
		}
		if (createIfMissing)
		{
			BMSymbol bMSymbol2 = new BMSymbol();
			bMSymbol2.sequence = sequence;
			mSymbols.Add(bMSymbol2);
			return bMSymbol2;
		}
		return null;
	}

	private BMSymbol MatchSymbol(string text, int offset, int textLength)
	{
		int count = mSymbols.Count;
		if (count == 0)
		{
			return null;
		}
		textLength -= offset;
		for (int i = 0; i < count; i++)
		{
			BMSymbol bMSymbol = mSymbols[i];
			int length = bMSymbol.length;
			if (length == 0 || textLength < length)
			{
				continue;
			}
			bool flag = true;
			for (int j = 0; j < length; j++)
			{
				if (text[offset + j] != bMSymbol.sequence[j])
				{
					flag = false;
					break;
				}
			}
			if (flag && bMSymbol.Validate(atlas))
			{
				return bMSymbol;
			}
		}
		return null;
	}

	public void AddSymbol(string sequence, string spriteName)
	{
		GetSymbol(sequence, createIfMissing: true).spriteName = spriteName;
		MarkAsDirty();
	}

	public void RemoveSymbol(string sequence)
	{
		BMSymbol symbol = GetSymbol(sequence, createIfMissing: false);
		if (symbol != null)
		{
			symbols.Remove(symbol);
		}
		MarkAsDirty();
	}

	public void RenameSymbol(string before, string after)
	{
		BMSymbol symbol = GetSymbol(before, createIfMissing: false);
		if (symbol != null)
		{
			symbol.sequence = after;
		}
		MarkAsDirty();
	}

	public bool UsesSprite(string s)
	{
		if (!string.IsNullOrEmpty(s))
		{
			if (s.Equals(spriteName))
			{
				return true;
			}
			int i = 0;
			for (int count = symbols.Count; i < count; i++)
			{
				BMSymbol bMSymbol = symbols[i];
				if (s.Equals(bMSymbol.spriteName))
				{
					return true;
				}
			}
		}
		return false;
	}

	public UIFont()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
	}
}
