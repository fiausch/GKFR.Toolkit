using System;
using UnityEngine;

public static class RcUtils
{
	public const float RIGHT_HANDED = -1f;

	public const float SplineTangentFactor = 0.125f;

	private const float MS_TO_KMH = 3.6f;

	private const float KMH_TO_MS = 5f / 18f;

	private static Vector3[] m_controlerPoint = new Vector3[4];

	public static void COMPUTE_INERTIA(ref float v0, float v1, float Ine, float dt)
	{
		v0 += (1f - Ine) * (v1 - v0) * dt;
	}

	public static void COMPUTE_INERTIA(ref Vector3 v0, Vector3 v1, float Ine, float dt)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		v0 += (1f - Ine) * (v1 - v0) * dt;
	}

	public static float LinearInterpolation(float x1, float y1, float x2, float y2, float x)
	{
		return LinearInterpolation(x1, y1, x2, y2, x, clamp: false);
	}

	public static float LinearInterpolation(float x1, float y1, float x2, float y2, float x, bool clamp)
	{
		float num = (x - x1) / (x2 - x1);
		float num2 = y1 + num * (y2 - y1);
		if (clamp)
		{
			num2 = ((!(y1 < y2)) ? Mathf.Clamp(num2, y2, y1) : Mathf.Clamp(num2, y1, y2));
		}
		return num2;
	}

	public static bool IsOnRight(Vector3 pSegBegin, Vector3 pSegEnd, Vector3 pPt, Vector3 pUp)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		Vector3 val = pSegEnd - pSegBegin;
		Vector3 val2 = pPt - pSegBegin;
		return Vector3.Dot(Vector3.Cross(val, val2), pUp) <= 0f;
	}

	public static bool IsOnRight(Vector2 pSegBegin, Vector2 pSegEnd, Vector2 pPt)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		return (pSegEnd.x - pSegBegin.x) * (pPt.y - pSegBegin.y) - (pSegEnd.y - pSegBegin.y) * (pPt.x - pSegBegin.x) >= 0f;
	}

	public static bool Inside(Vector2 pP, Vector2 pSP0, Vector2 pSP1)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		if (pSP0.x != pSP1.x)
		{
			if (pSP0.x <= pP.x && pP.x <= pSP1.x)
			{
				return true;
			}
			if (pSP0.x >= pP.x && pP.x >= pSP1.x)
			{
				return true;
			}
		}
		else
		{
			if (pSP0.y <= pP.y && pP.y <= pSP1.y)
			{
				return true;
			}
			if (pSP0.y >= pP.y && pP.y >= pSP1.y)
			{
				return true;
			}
		}
		return false;
	}

	public static int SegmentsIntersection(Vector2 pS1P0, Vector2 pS1P1, Vector2 pS2P0, Vector2 pS2P1, ref Vector2 rpOut1, ref Vector2 rpOut2)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		Vector2 val = pS1P1 - pS1P0;
		Vector2 val2 = pS2P1 - pS2P0;
		Vector2 val3 = pS1P0 - pS2P0;
		float num = Vector2.Angle(val, val2);
		if (Mathf.Abs(num) < 1E-08f)
		{
			if (Vector2.Angle(val, val3) != 0f || Vector2.Angle(val2, val3) != 0f)
			{
				return 0;
			}
			float num2 = Vector2.Angle(val, val);
			float num3 = Vector2.Angle(val2, val2);
			if (num2 == 0f && num3 == 0f)
			{
				if (pS1P0 == pS2P0)
				{
					return 0;
				}
				rpOut1 = pS1P0;
				return 1;
			}
			if (num2 == 0f)
			{
				if (!Inside(pS1P0, pS2P0, pS2P1))
				{
					return 0;
				}
				rpOut1 = pS1P0;
				return 1;
			}
			if (num3 == 0f)
			{
				if (!Inside(pS2P0, pS1P0, pS1P1))
				{
					return 0;
				}
				rpOut1 = pS2P0;
				return 1;
			}
			Vector2 val4 = pS1P1 - pS2P0;
			float num4;
			float num5;
			if (val2.x != 0f)
			{
				num4 = val3.x / val2.x;
				num5 = val4.x / val2.x;
			}
			else
			{
				num4 = val3.y / val2.y;
				num5 = val4.y / val2.y;
			}
			if (num4 > num5)
			{
				float num6 = num4;
				num4 = num5;
				num5 = num6;
			}
			if (num4 > 1f || num5 < 0f)
			{
				return 0;
			}
			num4 = ((num4 < 0f) ? 0f : num4);
			num5 = ((num5 > 1f) ? 1f : num5);
			if (num4 == num5)
			{
				rpOut1 = pS2P0 + num4 * val2;
				return 1;
			}
			rpOut1 = pS2P0 + num4 * val2;
			rpOut2 = pS2P0 + num5 * val2;
			return 2;
		}
		float num7 = Vector2.Angle(val2, val3) / num;
		if (num7 < 0f || num7 > 1f)
		{
			return 0;
		}
		float num8 = Vector2.Angle(val, val3) / num;
		if (num8 < 0f || num8 > 1f)
		{
			return 0;
		}
		rpOut1 = pS1P0 + num7 * val;
		return 1;
	}

	public static float FastSqrtApprox(float pValue)
	{
		return ((int)pValue - 8388608 >> 1) + 536870912;
	}

	public static float PointToSegmentDistance(Vector3 point, Vector3 segmentP1, Vector3 segmentP2)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		return Mathf.Sqrt(PointToSegmentSqrDistance(point, segmentP1, segmentP2));
	}

	public static float PointToSegmentRatio(Vector2 point, Vector2 segmentP1, Vector2 segmentP2)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		if (segmentP1 == segmentP2)
		{
			return 0f;
		}
		Vector2 val = segmentP2 - segmentP1;
		return Vector3.Dot(Vector2.op_Implicit(point - segmentP1), Vector2.op_Implicit(val)) / val.SqrMagnitude();
	}

	public static float PointToSegmentRatio(Vector3 point, Vector3 segmentP1, Vector3 segmentP2)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		if (segmentP1 == segmentP2)
		{
			return 0f;
		}
		Vector3 val = segmentP2 - segmentP1;
		return Vector3.Dot(point - segmentP1, val) / val.sqrMagnitude;
	}

	public static float PointToSegmentSqrDistance(Vector2 point, Vector2 segmentP1, Vector2 segmentP2)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		float num;
		float num2;
		if (segmentP1 == segmentP2)
		{
			num = segmentP1.x - point.x;
			num2 = segmentP1.y - point.y;
		}
		else
		{
			float num3 = PointToSegmentRatio(point, segmentP1, segmentP2);
			if (num3 < 0f)
			{
				num = segmentP1.x - point.x;
				num2 = segmentP1.y - point.y;
			}
			else if (num3 > 1f)
			{
				num = segmentP2.x - point.x;
				num2 = segmentP2.y - point.y;
			}
			else
			{
				num = (1f - num3) * segmentP1.x + num3 * segmentP2.x - point.x;
				num2 = (1f - num3) * segmentP1.y + num3 * segmentP2.y - point.y;
			}
		}
		return num * num + num2 * num2;
	}

	public static float PointToSegmentSqrDistance(Vector3 point, Vector3 segmentP1, Vector3 segmentP2)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		float num;
		float num2;
		float num3;
		if (segmentP1 == segmentP2)
		{
			num = segmentP1.x - point.x;
			num2 = segmentP1.y - point.y;
			num3 = segmentP1.z - point.z;
		}
		else
		{
			float num4 = PointToSegmentRatio(point, segmentP1, segmentP2);
			if (num4 < 0f)
			{
				num = segmentP1.x - point.x;
				num2 = segmentP1.y - point.y;
				num3 = segmentP1.z - point.z;
			}
			else if (num4 > 1f)
			{
				num = segmentP2.x - point.x;
				num2 = segmentP2.y - point.y;
				num3 = segmentP2.z - point.z;
			}
			else
			{
				num = (1f - num4) * segmentP1.x + num4 * segmentP2.x - point.x;
				num2 = (1f - num4) * segmentP1.y + num4 * segmentP2.y - point.y;
				num3 = (1f - num4) * segmentP1.z + num4 * segmentP2.z - point.z;
			}
		}
		return num * num + num2 * num2 + num3 * num3;
	}

	public static Vector3 GetSmoothPos(Vector3 _Point1, Vector3 _Point2, Vector3 _Point3, Vector3 _Point4, float _Percentage, float _SplineTension)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		if (_Percentage == 0f)
		{
			return _Point2;
		}
		m_controlerPoint[0] = _Point2;
		m_controlerPoint[1] = _Point2 + (_Point3 - _Point1) / _SplineTension;
		m_controlerPoint[2] = _Point3 + (_Point2 - _Point4) / _SplineTension;
		m_controlerPoint[3] = _Point3;
		float num = 1f - _Percentage;
		float num2 = _Percentage * _Percentage;
		float num3 = num * num;
		Vector3 result = default;
		result.x = m_controlerPoint[0].x * num * num3 + m_controlerPoint[1].x * 3f * _Percentage * num3 + m_controlerPoint[2].x * 3f * num2 * num + m_controlerPoint[3].x * _Percentage * num2;
		result.y = m_controlerPoint[0].y * num * num3 + m_controlerPoint[1].y * 3f * _Percentage * num3 + m_controlerPoint[2].y * 3f * num2 * num + m_controlerPoint[3].y * _Percentage * num2;
		result.z = m_controlerPoint[0].z * num * num3 + m_controlerPoint[1].z * 3f * _Percentage * num3 + m_controlerPoint[2].z * 3f * num2 * num + m_controlerPoint[3].z * _Percentage * num2;
		return result;
	}

	public static float MsToKph(float pValue)
	{
		return pValue * 3.6f;
	}

	public static float KphToMs(float pValue)
	{
		return pValue * (5f / 18f);
	}

	public static float FastNormaliseApprox(ref Vector3 rpVector)
	{
		float num = FastSqrtApprox(rpVector.x * rpVector.x + rpVector.y * rpVector.y + rpVector.z * rpVector.z);
		if ((double)num > 1E-08)
		{
			float num2 = 1f / num;
			rpVector.x *= num2;
			rpVector.y *= num2;
			rpVector.z *= num2;
		}
		return num;
	}

	public static float Dot2D(Vector3 a, Vector3 b)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		return a.x * b.x + a.z * b.z;
	}

	public static float FastNormaliseApprox2D(ref Vector3 rpVector)
	{
		float num = FastSqrtApprox(rpVector.x * rpVector.x + rpVector.z * rpVector.z);
		if ((double)num > 1E-08)
		{
			float num2 = 1f / num;
			rpVector.x *= num2;
			rpVector.y *= num2;
			rpVector.z *= num2;
		}
		return num;
	}

	public static float Normalise2D(ref Vector3 rpVector)
	{
		float num = Mathf.Sqrt(rpVector.x * rpVector.x + rpVector.z * rpVector.z);
		if ((double)num > 1E-08)
		{
			float num2 = 1f / num;
			rpVector.x *= num2;
			rpVector.z *= num2;
		}
		rpVector.y = 0f;
		return num;
	}

	public static float Perlin(float pX, float pY, float pPersistence, int pOctaves)
	{
		float num = 0f;
		float num2 = 1f;
		for (int i = 0; i < pOctaves; i++)
		{
			float num3 = 1 << i;
			num += InterpolatedNoise(pX * num3, pY * num3) * num2;
			num2 *= pPersistence;
		}
		return num;
	}

	public static float InterpolateLine(float pA, float pB, float pX)
	{
		float num = pX * (float)Math.PI;
		float num2 = (1f - Mathf.Cos(num)) * 0.5f;
		return pA * (1f - num2) + pB * num2;
	}

	public static float Noise(int pX, int pY)
	{
		int num = pX + pY * 57;
		num = (num << 13) ^ num;
		return 1f - (float)((num * (num * num * 15731 + 789221) + 1376312589) & 0x7FFFFFFF) / 1.0737418E+09f;
	}

	public static float SmoothNoise(int pX, int pY)
	{
		float num = (Noise(pX - 1, pY - 1) + Noise(pX + 1, pY - 1) + Noise(pX - 1, pY + 1) + Noise(pX + 1, pY + 1)) / 16f;
		float num2 = (Noise(pX - 1, pY) + Noise(pX + 1, pY) + Noise(pX, pY - 1) + Noise(pX, pY + 1)) / 8f;
		float num3 = Noise(pX, pY) / 4f;
		return num + num2 + num3;
	}

	public static float InterpolatedNoise(float pX, float pY)
	{
		int num = (int)pX;
		float pX2 = pX - (float)num;
		int num2 = (int)pY;
		float pX3 = pY - (float)num2;
		float pA = SmoothNoise(num, num2);
		float pB = SmoothNoise(num + 1, num2);
		float pA2 = SmoothNoise(num, num2 + 1);
		float pB2 = SmoothNoise(num + 1, num2 + 1);
		float pA3 = InterpolateLine(pA, pB, pX2);
		float pB3 = InterpolateLine(pA2, pB2, pX2);
		return InterpolateLine(pA3, pB3, pX3);
	}

	public static bool IsOnRight(Vector3 pSegBegin, Vector3 pSegEnd, Vector3 pPt)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		Vector3 val = pSegEnd - pSegBegin;
		Vector3 val2 = pPt - pSegBegin;
		Vector3 val3 = Vector3.Cross(val, val2);
		return -1f * Vector3.Dot(val3, Vector3.up) <= 0f;
	}

	public static short CompressFloat(float value_in, float minValue, float maxValue)
	{
		float num = value_in;
		if (num > maxValue)
		{
			num = maxValue;
		}
		if (num < minValue)
		{
			num = minValue;
		}
		float num2 = 65535f * (num - minValue) / (maxValue - minValue) - 32768f;
		if (num2 < -32768f)
		{
			num2 = -32768f;
		}
		if (num2 > 32767f)
		{
			num2 = 32767f;
		}
		return (short)num2;
	}

	public static float DecompressFloat(short value_in, float minValue, float maxValue)
	{
		short num = value_in;
		float num2 = minValue + ((float)num + 32768f) / 65535f * (maxValue - minValue);
		if (num2 < minValue)
		{
			num2 = minValue;
		}
		else if (num2 > maxValue)
		{
			num2 = maxValue;
		}
		return num2;
	}

	public static Vector3 CalcSplinePoint(Vector3 a, Vector3 b, Vector3 c, Vector3 d, float t)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		float num = 1f - t;
		float num2 = num * num;
		float num3 = t * t;
		float num4 = num2 * num;
		float num5 = 3f * num2 * t;
		float num6 = 3f * num * num3;
		float num7 = num3 * t;
		return a * num4 + b * num5 + c * num6 + d * num7;
	}

	public static bool DropPoint(ref Vector3 pos, Vector3 up_dir)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		RaycastHit val = default;
		if (Physics.Raycast(pos + 2f * up_dir, -up_dir, ref val, 200f))
		{
			pos = val.point + new Vector3(0f, GamePreferences.AI_PathDropOffset.Value, 0f);
			return true;
		}
		if (Physics.Raycast(pos + 100f * up_dir, -up_dir, ref val, 200f))
		{
			pos = val.point + new Vector3(0f, GamePreferences.AI_PathDropOffset.Value, 0f);
			return true;
		}
		if (Physics.Raycast(pos - 100f * up_dir, up_dir, ref val, 200f))
		{
			pos = val.point + new Vector3(0f, GamePreferences.AI_PathDropOffset.Value, 0f);
			return true;
		}
		return false;
	}

	public static void DropObject(Transform p)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		Vector3 pos = p.position;
		if (DropPoint(ref pos, p.rotation * p.up))
		{
			p.position = pos;
		}
	}
}
