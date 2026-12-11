using UnityEngine;

public static class VectorExtensions
{
	public static int Compare(this Vector3 target, Vector3 other)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		if (target.x < other.x)
		{
			return -1;
		}
		if (target.x == other.x)
		{
			if (target.y < other.y)
			{
				return -1;
			}
			if (target.y == other.y)
			{
				if (target.z < other.z)
				{
					return -1;
				}
				if (target.z == other.z)
				{
					return 0;
				}
				return 1;
			}
			return 1;
		}
		return 1;
	}

	public static Vector2 ConvertXZ(this Vector3 target)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		return new Vector2(target.x, target.z);
	}

	public static Vector3 ConvertXZ(this Vector2 target)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		return new Vector3(target.x, 0f, target.y);
	}

	public static Vector3 ProjectOnXZ(this Vector3 target)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		return new Vector3(target.x, 0f, target.z);
	}

	public static bool Approximatively(this Vector3 v, Vector3 other)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		if (Mathf.Approximately(v.x, other.x) && Mathf.Approximately(v.y, other.y))
		{
			return Mathf.Approximately(v.z, other.z);
		}
		return false;
	}
}
