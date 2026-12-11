using UnityEngine;
using UnityEngine.Rendering;

namespace Aube;

public static class GameObjectStateUtils
{
	public static void ApplyLightmapFix(bool preLighting)
	{
		if (preLighting)
		{
			LightmapFixHelper[] array = Object.FindObjectsOfType<LightmapFixHelper>();
			for (int i = 0; i < array.Length; i++)
			{
				array[i].OnPreLighting();
			}
		}
		else
		{
			LightmapFixHelper[] array = Object.FindObjectsOfType<LightmapFixHelper>();
			for (int i = 0; i < array.Length; i++)
			{
				array[i].OnPostLighting();
			}
		}
	}

	public static void CastShadowsOnStaticObjects(bool toCast)
	{
		MeshRenderer[] array = Object.FindObjectsOfType<MeshRenderer>();
		foreach (MeshRenderer val in array)
		{
			if (((Component)val).gameObject.isStatic)
			{
				((Renderer)val).shadowCastingMode = (ShadowCastingMode)(toCast ? 1 : 0);
			}
		}
	}

	public static void DynamicToStatic(string rootName, string namePart, bool toStatic)
	{
		if (!toStatic)
		{
			CastShadowsOnStaticObjects(toStatic);
		}
		if (namePart != null && namePart != "")
		{
			GameObject val = GameObject.Find(rootName);
			if ((Object)(object)val != (Object)null)
			{
				Component[] componentsInChildren = val.GetComponentsInChildren(typeof(Transform));
				foreach (Component val2 in componentsInChildren)
				{
					if (((Object)val2.gameObject).name.Contains(namePart))
					{
						val2.gameObject.isStatic = toStatic;
					}
				}
			}
		}
		if (toStatic)
		{
			CastShadowsOnStaticObjects(toStatic);
		}
	}

	private static void ChildrenToStatic(GameObject Go, bool toStatic)
	{
		Component[] componentsInChildren = Go.GetComponentsInChildren(typeof(Transform));
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].gameObject.isStatic = toStatic;
		}
	}
}
