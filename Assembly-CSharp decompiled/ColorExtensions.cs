using UnityEngine;

public static class ColorExtensions
{
	public static Color Set(this Color color, uint hexColor, uint alpha = 255u)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		color.r = (float)((hexColor & 0xFF0000) >> 16) / 255f;
		color.g = (float)((hexColor & 0xFF00) >> 8) / 255f;
		color.b = (float)(hexColor & 0xFF) / 255f;
		color.a = (float)alpha / 255f;
		return color;
	}
}
