using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace Polybrush;

public static class z_GradientSerializer
{
	public static string Serialize(this Gradient gradient)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		StringBuilder stringBuilder = new StringBuilder();
		GradientColorKey[] colorKeys = gradient.colorKeys;
		foreach (GradientColorKey val in colorKeys)
		{
			Color color = val.color;
			stringBuilder.Append(color.ToString("F3"));
			stringBuilder.Append("&");
			float time = val.time;
			stringBuilder.Append(time.ToString("F3"));
			stringBuilder.Append("|");
		}
		stringBuilder.Append("\n");
		GradientAlphaKey[] alphaKeys = gradient.alphaKeys;
		foreach (GradientAlphaKey val2 in alphaKeys)
		{
			float time = val2.alpha;
			stringBuilder.Append(time.ToString("F4"));
			stringBuilder.Append("&");
			time = val2.time;
			stringBuilder.Append(time.ToString("F3"));
			stringBuilder.Append("|");
		}
		return stringBuilder.ToString();
	}

	public static bool Deserialize(string str, out Gradient gradient)
	{
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Expected Obj, but got Unknown
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		gradient = null;
		string[] array = str.Split(new char[1] { '\n' });
		if (array.Length < 2)
		{
			return false;
		}
		string[] array2 = array[0].Split(new char[1] { '|' });
		string[] array3 = array[1].Split(new char[1] { '|' });
		if (array2.Length < 2 || array3.Length < 2)
		{
			return false;
		}
		List<GradientColorKey> list = new List<GradientColorKey>();
		List<GradientAlphaKey> list2 = new List<GradientAlphaKey>();
		string[] array4 = array2;
		for (int i = 0; i < array4.Length; i++)
		{
			string[] array5 = array4[i].Split(new char[1] { '&' });
			if (array5.Length >= 2 && TryParseColor(array5[0], out var value) && float.TryParse(array5[1], out var result))
			{
				list.Add(new GradientColorKey(value, result));
			}
		}
		array4 = array3;
		for (int i = 0; i < array4.Length; i++)
		{
			string[] array6 = array4[i].Split(new char[1] { '&' });
			if (array6.Length >= 2 && float.TryParse(array6[0], out var result2) && float.TryParse(array6[1], out var result3))
			{
				list2.Add(new GradientAlphaKey(result2, result3));
			}
		}
		gradient = new Gradient();
		gradient.SetKeys(list.ToArray(), list2.ToArray());
		return true;
	}

	private static bool TryParseColor(string str, out Color value)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		string[] array = str.Replace("RGBA(", "").Replace(")", "").Split(new char[1] { ',' });
		value = Color.white;
		if (array.Length != 4)
		{
			return false;
		}
		float result = 1f;
		if (!float.TryParse(array[0], out value.r))
		{
			return false;
		}
		if (!float.TryParse(array[1], out value.g))
		{
			return false;
		}
		if (!float.TryParse(array[2], out value.b))
		{
			return false;
		}
		if (!float.TryParse(array[3], out result))
		{
			return false;
		}
		value.a = result / 255f;
		return true;
	}
}
