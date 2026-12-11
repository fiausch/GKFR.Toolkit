using System;
using System.Collections.Generic;
using UnityEngine;

namespace Aube;

[Serializable]
public static class ResizeArray
{
	public static void Add(int key, object obj)
	{
		LightmapData[] lightmaps = LightmapSettings.lightmaps;
		List<object> list = new List<object>();
		for (int i = 0; i < lightmaps.Length; i++)
		{
			list.Add(lightmaps[i]);
		}
		if (key >= list.Count)
		{
			list.Add(obj);
		}
		else
		{
			list[key] = obj;
		}
		LightmapData[] array = new LightmapData[list.Count];
		for (int j = 0; j < list.Count; j++)
		{
			object obj2 = list[j];
			LightmapData val = (LightmapData)((obj2 is LightmapData) ? obj2 : null);
			array[j] = val;
		}
		LightmapSettings.lightmaps = array;
	}
}
