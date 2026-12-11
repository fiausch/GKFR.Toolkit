using UnityEngine;

namespace Polybrush;

public static class z_ComponentIndexUtility
{
	public static readonly GUIContent[] ComponentIndexPopupDescriptions = new GUIContent[4]
	{
		new GUIContent("X (R)"),
		new GUIContent("Y (G)"),
		new GUIContent("Z (B)"),
		new GUIContent("W (A)")
	};

	public static readonly int[] ComponentIndexPopupValues = new int[4] { 0, 1, 2, 3 };

	public static float GetValueAtIndex(this Vector3 value, z_ComponentIndex index)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		return index switch
		{
			z_ComponentIndex.R => value.x, 
			z_ComponentIndex.G => value.y, 
			z_ComponentIndex.B => value.z, 
			_ => 0f, 
		};
	}

	public static float GetValueAtIndex(this Vector4 value, z_ComponentIndex index)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		return index switch
		{
			z_ComponentIndex.R => value.x, 
			z_ComponentIndex.G => value.y, 
			z_ComponentIndex.B => value.z, 
			z_ComponentIndex.A => value.w, 
			_ => 0f, 
		};
	}

	public static float GetValueAtIndex(this Color value, z_ComponentIndex index)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		return index switch
		{
			z_ComponentIndex.R => value.r, 
			z_ComponentIndex.G => value.g, 
			z_ComponentIndex.B => value.b, 
			z_ComponentIndex.A => value.a, 
			_ => 0f, 
		};
	}

	public static uint ToFlag(this z_ComponentIndex e)
	{
		int num = (int)(e + 1);
		if (num >= 3)
		{
			if (num != 3)
			{
				return 8u;
			}
			return 4u;
		}
		return (uint)num;
	}

	public static string GetString(this z_ComponentIndex component, z_ComponentIndexType type = z_ComponentIndexType.Vector)
	{
		int num = (int)component;
		return type switch
		{
			z_ComponentIndexType.Vector => num switch
			{
				2 => "Z", 
				1 => "Y", 
				0 => "X", 
				_ => "W", 
			}, 
			z_ComponentIndexType.Color => num switch
			{
				2 => "B", 
				1 => "G", 
				0 => "R", 
				_ => "A", 
			}, 
			_ => num.ToString(), 
		};
	}

	static z_ComponentIndexUtility()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected Obj, but got Unknown
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected Obj, but got Unknown
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected Obj, but got Unknown
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected Obj, but got Unknown
	}
}
