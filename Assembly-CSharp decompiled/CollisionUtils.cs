using System.Collections.Generic;
using UnityEngine;

public class CollisionUtils : MonoBehaviour
{
	public static Color BoundsColor = Color.green;

	private static Vector3[] aAxes;

	private static Vector3[] bAxes;

	private static Vector3[] AllAxes;

	private static Vector3[] aVertices;

	private static Vector3[] bVertices;

	private static float minOverlap = 0f;

	private static List<Vector3> penetrationAxes;

	private static List<float> penetrationAxesDistance;

	public static bool CheckCollision(Collider a, Collider b)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		//IL_022d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		minOverlap = 0f;
		aAxes = new Vector3[3]
		{
			((Component)a).transform.right,
			((Component)a).transform.up,
			((Component)a).transform.forward
		};
		bAxes = new Vector3[3]
		{
			((Component)b).transform.right,
			((Component)b).transform.up,
			((Component)b).transform.forward
		};
		AllAxes = new Vector3[15]
		{
			aAxes[0],
			aAxes[1],
			aAxes[2],
			bAxes[0],
			bAxes[1],
			bAxes[2],
			Vector3.Cross(aAxes[0], bAxes[0]),
			Vector3.Cross(aAxes[0], bAxes[1]),
			Vector3.Cross(aAxes[0], bAxes[2]),
			Vector3.Cross(aAxes[1], bAxes[0]),
			Vector3.Cross(aAxes[1], bAxes[1]),
			Vector3.Cross(aAxes[1], bAxes[2]),
			Vector3.Cross(aAxes[2], bAxes[0]),
			Vector3.Cross(aAxes[2], bAxes[1]),
			Vector3.Cross(aAxes[2], bAxes[2])
		};
		_ = aAxes.Length;
		_ = bAxes.Length;
		aVertices = GetColliderVertexPositions(a);
		bVertices = GetColliderVertexPositions(b);
		int num = aVertices.Length;
		int num2 = bVertices.Length;
		penetrationAxes = new List<Vector3>();
		penetrationAxesDistance = new List<float>();
		bool result = false;
		if (ProjectionHasOverlap(((Component)a).transform, ((Component)b).transform, AllAxes.Length, AllAxes, num2, bVertices, num, aVertices))
		{
			result = true;
		}
		else if (ProjectionHasOverlap(((Component)b).transform, ((Component)a).transform, AllAxes.Length, AllAxes, num, aVertices, num2, bVertices))
		{
			result = true;
		}
		return result;
	}

	private static Vector3[] GetColliderVertexPositions(Collider c)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		Vector3[] array = new Vector3[8];
		Matrix4x4 localToWorldMatrix = ((Component)c).transform.localToWorldMatrix;
		Quaternion rotation = ((Component)c).transform.rotation;
		((Component)c).transform.rotation = Quaternion.identity;
		Bounds bounds = c.bounds;
		Vector3 extents = bounds.extents;
		array[0] = localToWorldMatrix.MultiplyPoint3x4(extents);
		array[1] = localToWorldMatrix.MultiplyPoint3x4(new Vector3(0f - extents.x, extents.y, extents.z));
		array[2] = localToWorldMatrix.MultiplyPoint3x4(new Vector3(extents.x, extents.y, 0f - extents.z));
		array[3] = localToWorldMatrix.MultiplyPoint3x4(new Vector3(0f - extents.x, extents.y, 0f - extents.z));
		array[4] = localToWorldMatrix.MultiplyPoint3x4(new Vector3(extents.x, 0f - extents.y, extents.z));
		array[5] = localToWorldMatrix.MultiplyPoint3x4(new Vector3(0f - extents.x, 0f - extents.y, extents.z));
		array[6] = localToWorldMatrix.MultiplyPoint3x4(new Vector3(extents.x, 0f - extents.y, 0f - extents.z));
		array[7] = localToWorldMatrix.MultiplyPoint3x4(-extents);
		((Component)c).transform.rotation = rotation;
		return array;
	}

	private static bool ProjectionHasOverlap(Transform aTransform, Transform bTransform, int aAxesLength, Vector3[] aAxes, int bVertsLength, Vector3[] bVertices, int aVertsLength, Vector3[] aVertices)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		minOverlap = float.PositiveInfinity;
		for (int i = 0; i < aAxesLength; i++)
		{
			float num = float.MaxValue;
			float num2 = float.MaxValue;
			float num3 = float.MinValue;
			float num4 = float.MinValue;
			Vector3 val = aAxes[i];
			if (aAxes[i] == Vector3.zero)
			{
				return true;
			}
			for (int j = 0; j < bVertsLength; j++)
			{
				float num5 = FindScalarProjection(bVertices[j], val);
				if (num5 < num)
				{
					num = num5;
				}
				if (num5 > num3)
				{
					num3 = num5;
				}
			}
			for (int k = 0; k < aVertsLength; k++)
			{
				float num6 = FindScalarProjection(aVertices[k], val);
				if (num6 < num2)
				{
					num2 = num6;
				}
				if (num6 > num4)
				{
					num4 = num6;
				}
			}
			float num7 = FindOverlap(num2, num4, num, num3);
			if (num7 < minOverlap)
			{
				minOverlap = num7;
				penetrationAxes.Add(val);
				penetrationAxesDistance.Add(num7);
			}
			if (num7 <= 0f)
			{
				return false;
			}
		}
		return true;
	}

	private static float FindScalarProjection(Vector3 point, Vector3 axis)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return Vector3.Dot(point, axis);
	}

	private static float FindOverlap(float astart, float aend, float bstart, float bend)
	{
		if (astart < bstart)
		{
			if (aend < bstart)
			{
				return 0f;
			}
			return aend - bstart;
		}
		if (bend < astart)
		{
			return 0f;
		}
		return bend - astart;
	}

	static CollisionUtils()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
	}
}
