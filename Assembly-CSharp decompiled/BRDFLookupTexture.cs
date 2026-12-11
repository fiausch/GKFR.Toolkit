using System;
using UnityEngine;

[ExecuteInEditMode]
public class BRDFLookupTexture : MonoBehaviour
{
	public float intensity = 1f;

	public float diffuseIntensity = 1f;

	public Color keyColor = ColorRGB(188, 158, 118);

	public Color fillColor = ColorRGB(86, 91, 108);

	public Color backColor = ColorRGB(44, 54, 57);

	public float wrapAround;

	public float metalic;

	public float specularIntensity = 1f;

	public float specularShininess = 5f / 64f;

	public float translucency;

	public Color translucentColor = ColorRGB(255, 82, 82);

	public int lookupTextureWidth = 128;

	public int lookupTextureHeight = 128;

	public bool fastPreview = true;

	public Texture2D lookupTexture;

	private void Awake()
	{
		if (!Object.op_Implicit((Object)(object)lookupTexture))
		{
			Bake();
		}
	}

	private static Color ColorRGB(int r, int g, int b)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return new Color((float)r / 255f, (float)g / 255f, (float)b / 255f, 0f);
	}

	private void CheckConsistency()
	{
		intensity = Mathf.Max(0f, intensity);
		wrapAround = Mathf.Clamp(wrapAround, -1f, 1f);
		metalic = Mathf.Clamp(metalic, 0f, 12f);
		diffuseIntensity = Mathf.Max(0f, diffuseIntensity);
		specularIntensity = Mathf.Max(0f, specularIntensity);
		specularShininess = Mathf.Clamp(specularShininess, 0.01f, 1f);
		translucency = Mathf.Clamp01(translucency);
	}

	private Color PixelFunc(float ndotl, float ndoth)
	{
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		ndotl *= Mathf.Pow(ndoth, metalic);
		float num = (1f + metalic * 0.25f) * Mathf.Max(0f, diffuseIntensity - (1f - ndoth) * metalic);
		float num2 = Mathf.Clamp01(Mathf.InverseLerp(0f - wrapAround, 1f, ndotl * 2f - 1f));
		float num3 = Mathf.Clamp01(Mathf.InverseLerp(-1f, Mathf.Max(-0.99f, 0f - wrapAround), ndotl * 2f - 1f));
		Color val = num * Color.Lerp(backColor, Color.Lerp(fillColor, keyColor, num2), num3) + backColor * (1f - num) * Mathf.Clamp01(diffuseIntensity);
		float num4 = specularShininess * 128f;
		float num5 = (num4 + 2f) * (num4 + 4f) / ((float)Math.PI * 8f * (Mathf.Pow(2f, (0f - num4) / 2f) + num4));
		float num6 = specularIntensity * num5 * Mathf.Pow(ndoth, num4);
		float num7 = ndotl + 0.1f;
		float num8 = 0.5f * translucency * Mathf.Clamp01(1f - num7 * ndoth) * Mathf.Clamp01(1f - ndotl);
		return (val * intensity + translucentColor * num8 + new Color(0f, 0f, 0f, num6)) * intensity;
	}

	private void TextureFunc(Texture2D tex)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < ((Texture)tex).height; i++)
		{
			for (int j = 0; j < ((Texture)tex).width; j++)
			{
				float num = ((Texture)tex).width;
				float num2 = ((Texture)tex).height;
				float num3 = (float)j / num;
				float num4 = (float)i / num2;
				float ndotl = num3;
				float ndoth = num4;
				Color val = PixelFunc(ndotl, ndoth);
				tex.SetPixel(j, i, val);
			}
		}
	}

	private void GenerateLookupTexture(int width, int height)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected Obj, but got Unknown
		Texture2D val = ((!Object.op_Implicit((Object)(object)lookupTexture) || ((Texture)lookupTexture).width != width || ((Texture)lookupTexture).height != height) ? new Texture2D(width, height, (TextureFormat)5, false) : lookupTexture);
		CheckConsistency();
		TextureFunc(val);
		val.Apply();
		((Texture)val).wrapMode = (TextureWrapMode)1;
		if ((Object)(object)lookupTexture != (Object)(object)val)
		{
			Object.DestroyImmediate((Object)(object)lookupTexture);
		}
		lookupTexture = val;
	}

	public void Preview()
	{
		GenerateLookupTexture(32, 64);
	}

	public void Bake()
	{
		GenerateLookupTexture(lookupTextureWidth, lookupTextureHeight);
	}

	public BRDFLookupTexture()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
	}
}
