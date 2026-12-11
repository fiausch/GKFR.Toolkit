using System;
using UnityEngine;

namespace Aube;

public abstract class PathAttribute : PropertyAttribute
{
	public enum PathType
	{
		None,
		Assets,
		Resources
	}

	public readonly PathType type;

	public PathAttribute()
		: this(PathType.None)
	{
	}

	public PathAttribute(PathType a_type)
	{
		type = a_type;
	}

	public static string GetLocalizedPath(string path)
	{
		if (Singleton<LocalizationManager>.IsInstanced && !string.IsNullOrEmpty(path))
		{
			string[] names = Enum.GetNames(typeof(LocalizationManager.Language));
			for (int i = 0; i < names.Length; i++)
			{
				string text = names[i] + "/";
				if (path.Contains(text))
				{
					return path.Replace(text, Singleton<LocalizationManager>.Instance.Current.ToString() + "/");
				}
			}
		}
		return path;
	}

	public static bool MakePathRelativeToResourcesFolder(ref string a_path)
	{
		int length = "Resources/".Length;
		int num = a_path.LastIndexOf("Resources/");
		if (num >= 0 && num < a_path.Length - length)
		{
			int num2 = num + length;
			a_path = a_path.Substring(num2, a_path.Length - num2);
			return true;
		}
		return false;
	}

	public bool ValidatePath(ref string a_path)
	{
		if (string.IsNullOrEmpty(a_path))
		{
			return true;
		}
		if (type == PathType.None)
		{
			return true;
		}
		bool result = true;
		switch (type)
		{
		case PathType.Assets:
		{
			string text2 = Application.dataPath.Substring(0, Application.dataPath.Length - "Assets".Length);
			a_path = a_path.Substring(text2.Length, a_path.Length - text2.Length);
			break;
		}
		case PathType.Resources:
		{
			string text = Application.dataPath.Substring(0, Application.dataPath.Length);
			a_path = a_path.Substring(text.Length, a_path.Length - text.Length);
			result = MakePathRelativeToResourcesFolder(ref a_path);
			break;
		}
		}
		return result;
	}
}
