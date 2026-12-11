using UnityEngine;

public static class GameObjectExtensions
{
	public static T GetComponentOnlyInParents<T>(this GameObject reference) where T : Component
	{
		if (!((Object)(object)reference.transform.parent != (Object)null))
		{
			return default;
		}
		return ((Component)reference.transform.parent).gameObject.GetComponentInParent<T>();
	}

	public static T[] GetComponentsOnlyInParents<T>(this GameObject reference, bool includeInactive = false) where T : Component
	{
		if (!((Object)(object)reference.transform.parent != (Object)null))
		{
			return new T[0];
		}
		return ((Component)reference.transform.parent).gameObject.GetComponentsInParent<T>(includeInactive);
	}

	public static void SetLayerInHierarchy(this GameObject a_root, int a_layer)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected Obj, but got Unknown
		if ((Object)(object)a_root == (Object)null)
		{
			return;
		}
		a_root.layer = a_layer;
		foreach (Transform item in a_root.transform)
		{
			Transform val = item;
			if (!((Object)(object)val == (Object)null))
			{
				((Component)val).gameObject.SetLayerInHierarchy(a_layer);
			}
		}
	}
}
