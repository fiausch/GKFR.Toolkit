using System.Collections.Generic;
using UnityEngine;

public static class TransformExtensions
{
	public static Transform FindInHierarchy(this Transform root, string name)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected Obj, but got Unknown
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Expected Obj, but got Unknown
		if (((Object)root).name == name)
		{
			return root;
		}
		Queue<Transform> queue = new Queue<Transform>();
		foreach (Transform item3 in root)
		{
			Transform item = item3;
			queue.Enqueue(item);
		}
		Transform val = null;
		while ((Object)(object)val == (Object)null && queue.Count > 0)
		{
			Transform val2 = queue.Dequeue();
			if (((Object)val2).name == name)
			{
				val = val2;
				continue;
			}
			foreach (Transform item4 in val2)
			{
				Transform item2 = item4;
				queue.Enqueue(item2);
			}
		}
		return val;
	}
}
