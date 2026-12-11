using System;
using System.Globalization;

public static class StringExtensions
{
	public static bool ToBoolean(this string str)
	{
		if (str == "true" || str == "True")
		{
			return true;
		}
		return false;
	}

	public static T ToEnum<T>(this string str)
	{
		string[] names = Enum.GetNames(typeof(T));
		int i;
		for (i = 0; i < names.Length && names[i] != str; i++)
		{
		}
		return (T)Enum.GetValues(typeof(T)).GetValue(i);
	}

	public static float ToFloat(this string str)
	{
		float result = 0f;
		float.TryParse(str, NumberStyles.Number, CultureInfo.InvariantCulture, out result);
		return result;
	}

	public static int ToInteger(this string str)
	{
		int result = 0;
		if (!string.IsNullOrEmpty(str) && !string.IsNullOrWhiteSpace(str))
		{
			int.TryParse(str, NumberStyles.Number, CultureInfo.InvariantCulture, out result);
		}
		return result;
	}

	public static string ToPascalCase(this string str, bool withSpace = false)
	{
		if (str == null)
		{
			return str;
		}
		if (str.Length < 2)
		{
			return str.ToUpper();
		}
		string[] array = str.Split(new char[2] { ' ', '_' }, StringSplitOptions.RemoveEmptyEntries);
		string text = "";
		string[] array2 = array;
		foreach (string text2 in array2)
		{
			string text3 = ((withSpace && !string.IsNullOrEmpty(text)) ? " " : "");
			text = text + text3 + text2.Substring(0, 1).ToUpper() + text2.Substring(1).ToLower();
		}
		return text;
	}
}
