using System;
using UnityEngine;

namespace Polybrush;

public struct z_RndVec3(Vector3 vector) : IEquatable<z_RndVec3>
{
	public float x = vector.x;

	public float y = vector.y;

	public float z = vector.z;

	private const float resolution = 0.0001f;

	public bool Equals(z_RndVec3 p)
	{
		if (Mathf.Abs(x - p.x) < 0.0001f && Mathf.Abs(y - p.y) < 0.0001f)
		{
			return Mathf.Abs(z - p.z) < 0.0001f;
		}
		return false;
	}

	public bool Equals(Vector3 p)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		if (Mathf.Abs(x - p.x) < 0.0001f && Mathf.Abs(y - p.y) < 0.0001f)
		{
			return Mathf.Abs(z - p.z) < 0.0001f;
		}
		return false;
	}

	public override bool Equals(object b)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		if (!(b is z_RndVec3) || !Equals((z_RndVec3)b))
		{
			if (b is Vector3)
			{
				return Equals((Vector3)b);
			}
			return false;
		}
		return true;
	}

	public override int GetHashCode()
	{
		return ((27 * 29 + round(x)) * 29 + round(y)) * 29 + round(z);
	}

	public override string ToString()
	{
		return $"{{{x:F2}, {y:F2}, {z:F2}}}";
	}

	private int round(float v)
	{
		return (int)(v / 0.0001f);
	}

	public static implicit operator Vector3(z_RndVec3 p)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		return new Vector3(p.x, p.y, p.z);
	}

	public static implicit operator z_RndVec3(Vector3 p)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return new z_RndVec3(p);
	}
}
