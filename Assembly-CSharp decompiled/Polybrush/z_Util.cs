using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using UnityEngine;

namespace Polybrush;

public static class z_Util
{
	public static T[] Fill<T>(T value, int count)
	{
		T[] array = new T[count];
		for (int i = 0; i < count; i++)
		{
			array[i] = value;
		}
		return array;
	}

	public static T[] Fill<T>(Func<int, T> constructor, int count)
	{
		T[] array = new T[count];
		for (int i = 0; i < count; i++)
		{
			array[i] = constructor(i);
		}
		return array;
	}

	public static T[] Duplicate<T>(T[] array)
	{
		if (array == null)
		{
			return null;
		}
		T[] array2 = new T[array.Length];
		Array.Copy(array, 0, array2, 0, array.Length);
		return array2;
	}

	public static Dictionary<K, V> InitDictionary<K, V>(Func<int, K> keyFunc, Func<int, V> valueFunc, int count)
	{
		Dictionary<K, V> dictionary = new Dictionary<K, V>(count);
		for (int i = 0; i < count; i++)
		{
			dictionary.Add(keyFunc(i), valueFunc(i));
		}
		return dictionary;
	}

	public static string ToString<T>(this IEnumerable<T> enumerable, string delim)
	{
		if (enumerable == null)
		{
			return "";
		}
		return string.Join(delim ?? "", enumerable.Select((T x) => (x == null) ? "" : x.ToString()).ToArray());
	}

	public static string ToString<K, V>(this Dictionary<K, V> dictionary, string delim)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (KeyValuePair<K, V> item in dictionary)
		{
			stringBuilder.AppendLine(item.Key.ToString() + ": " + item.Value.ToString());
		}
		return stringBuilder.ToString();
	}

	public static void Resize<T>(ref T[] array, int newSize)
	{
		T[] array2 = new T[newSize];
		Array.Copy(array, array2, Math.Min(array.Length, newSize));
		array = array2;
	}

	public static Dictionary<K, T> SetValuesAsKey<T, K>(this Dictionary<T, IEnumerable<K>> dic)
	{
		Dictionary<K, T> dictionary = new Dictionary<K, T>();
		foreach (KeyValuePair<T, IEnumerable<K>> item in dic)
		{
			foreach (K item2 in item.Value)
			{
				dictionary.Add(item2, item.Key);
			}
		}
		return dictionary;
	}

	public static Dictionary<T, int> GetCommonLookup<T>(this List<List<T>> lists)
	{
		Dictionary<T, int> dictionary = new Dictionary<T, int>();
		int num = 0;
		foreach (List<T> list in lists)
		{
			foreach (T item in list)
			{
				dictionary.Add(item, num);
			}
			num++;
		}
		return dictionary;
	}

	public static Color32 Lerp(Color32 lhs, Color32 rhs, z_ColorMask mask, float alpha)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		return new Color32(mask.r ? ((byte)((float)(int)lhs.r * (1f - alpha) + (float)(int)rhs.r * alpha)) : lhs.r, mask.g ? ((byte)((float)(int)lhs.g * (1f - alpha) + (float)(int)rhs.g * alpha)) : lhs.g, mask.b ? ((byte)((float)(int)lhs.b * (1f - alpha) + (float)(int)rhs.b * alpha)) : lhs.b, mask.a ? ((byte)((float)(int)lhs.a * (1f - alpha) + (float)(int)rhs.a * alpha)) : lhs.a);
	}

	public static Color32 Lerp(Color32 lhs, Color32 rhs, float alpha)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		return new Color32((byte)((float)(int)lhs.r * (1f - alpha) + (float)(int)rhs.r * alpha), (byte)((float)(int)lhs.g * (1f - alpha) + (float)(int)rhs.g * alpha), (byte)((float)(int)lhs.b * (1f - alpha) + (float)(int)rhs.b * alpha), (byte)((float)(int)lhs.a * (1f - alpha) + (float)(int)rhs.a * alpha));
	}

	public static AnimationCurve ClampAnimationKeys(AnimationCurve curve, float firstKeyTime, float firstKeyValue, float secondKeyTime, float secondKeyValue)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Expected Obj, but got Unknown
		Keyframe[] keys = curve.keys;
		int num = curve.length - 1;
		keys[0].time = firstKeyTime;
		keys[0].value = firstKeyValue;
		keys[num].time = secondKeyTime;
		keys[num].value = secondKeyValue;
		curve.keys = keys;
		return new AnimationCurve(keys);
	}

	public static Enum Next(this Enum value)
	{
		int num = Enum.GetNames(value.GetType()).Length;
		return (Enum)Enum.ToObject(value.GetType(), (Convert.ToInt32(value) + 1) % num);
	}

	public static bool IsValid<T>(this T target) where T : z_IValid
	{
		return target?.IsValid ?? false;
	}

	internal static string IncrementPrefix(string prefix, string name)
	{
		string text = name;
		Match match = new Regex("^(" + prefix + "[0-9]*_)").Match(name);
		if (match.Success)
		{
			string s = match.Value.Replace(prefix, "").Replace("_", "");
			int result = 0;
			if (int.TryParse(s, out result))
			{
				return name.Replace(match.Value, prefix + (result + 1) + "_");
			}
			return prefix + "0_" + name;
		}
		return prefix + "0_" + name;
	}

	public static Mesh GetMesh(this GameObject gameObject)
	{
		MeshFilter component = gameObject.GetComponent<MeshFilter>();
		if ((Object)(object)component != (Object)null && (Object)(object)component.sharedMesh != (Object)null)
		{
			return component.sharedMesh;
		}
		SkinnedMeshRenderer component2 = gameObject.GetComponent<SkinnedMeshRenderer>();
		if ((Object)(object)component2 != (Object)null && (Object)(object)component2.sharedMesh != (Object)null)
		{
			return component2.sharedMesh;
		}
		return null;
	}

	public static List<Material> GetMaterials(this GameObject gameObject)
	{
		List<Material> list = new List<Material>();
		Renderer[] components = gameObject.GetComponents<Renderer>();
		foreach (Renderer val in components)
		{
			list.AddRange(val.sharedMaterials);
		}
		return list;
	}

	public static Dictionary<T, List<K>> ToDictionary<T, K>(this IEnumerable<IGrouping<T, K>> groups)
	{
		Dictionary<T, List<K>> dictionary = new Dictionary<T, List<K>>();
		foreach (IGrouping<T, K> group in groups)
		{
			dictionary.Add(group.Key, group.ToList());
		}
		return dictionary;
	}
}
