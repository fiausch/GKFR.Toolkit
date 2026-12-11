using System;
using UnityEngine;

namespace Aube;

public static class Math
{
	[Serializable]
	public abstract class SmoothDampBase<T>
	{
		protected T m_speed;

		[SerializeField]
		[Tooltip("Approximately the time it will take to reach the target. A smaller value will reach the target faster")]
		protected float m_smoothTime = 1f;

		[SerializeField]
		[Tooltip("Optionally allows you to clamp the maximum speed")]
		protected float m_maxSpeed = float.PositiveInfinity;

		public float MaxSpeed
		{
			get
			{
				return m_maxSpeed;
			}
			set
			{
				m_maxSpeed = value;
			}
		}

		public float SmoothTime
		{
			get
			{
				return m_smoothTime;
			}
			set
			{
				m_smoothTime = value;
			}
		}

		public SmoothDampBase(float smoothTime = 1f, float maxSpeed = float.PositiveInfinity)
		{
			m_smoothTime = smoothTime;
			m_maxSpeed = maxSpeed;
		}

		public abstract T Compute(T current, T target, float deltaTime);

		public void Reset()
		{
			m_speed = default;
		}
	}

	[Serializable]
	public class SmoothDamp : SmoothDampBase<float>
	{
		public SmoothDamp(float smoothTime = 1f, float maxSpeed = float.PositiveInfinity)
			: base(smoothTime, maxSpeed)
		{
		}

		public override float Compute(float current, float target, float deltaTime)
		{
			return Mathf.SmoothDamp(current, target, ref m_speed, m_smoothTime, m_maxSpeed, deltaTime);
		}
	}

	[Serializable]
	public class SmoothDampAngle : SmoothDamp
	{
		public SmoothDampAngle(float smoothTime = 1f, float maxSpeed = float.PositiveInfinity)
			: base(smoothTime, maxSpeed)
		{
		}

		public override float Compute(float current, float target, float deltaTime)
		{
			return Mathf.SmoothDampAngle(current, target, ref m_speed, m_smoothTime, m_maxSpeed, deltaTime);
		}
	}

	[Serializable]
	public class SmoothDampVector3 : SmoothDampBase<Vector3>
	{
		public SmoothDampVector3(float smoothTime = 1f, float maxSpeed = float.PositiveInfinity)
			: base(smoothTime, maxSpeed)
		{
		}

		public override Vector3 Compute(Vector3 current, Vector3 target, float deltaTime)
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			return Vector3.SmoothDamp(current, target, ref m_speed, m_smoothTime, m_maxSpeed, deltaTime);
		}
	}

	public const float SQUARE_ROOT_2 = 1.4142135f;

	public const float SQUARE_ROOT_3 = 1.7320508f;

	private static int GENERATE_HASH_CODE_PRIME_NUMBER = 17;

	public static int GenerateHashCode(object object1)
	{
		int outHash = GENERATE_HASH_CODE_PRIME_NUMBER;
		AddObjectToHashCode(ref outHash, object1);
		return outHash;
	}

	public static int GenerateHashCode(object object1, object object2)
	{
		int outHash = GENERATE_HASH_CODE_PRIME_NUMBER;
		AddObjectToHashCode(ref outHash, object1);
		AddObjectToHashCode(ref outHash, object2);
		return outHash;
	}

	public static int GenerateHashCode(object object1, object object2, object object3)
	{
		int outHash = GENERATE_HASH_CODE_PRIME_NUMBER;
		AddObjectToHashCode(ref outHash, object1);
		AddObjectToHashCode(ref outHash, object2);
		AddObjectToHashCode(ref outHash, object3);
		return outHash;
	}

	public static int GenerateHashCode(object object1, object object2, object object3, object object4)
	{
		int outHash = GENERATE_HASH_CODE_PRIME_NUMBER;
		AddObjectToHashCode(ref outHash, object1);
		AddObjectToHashCode(ref outHash, object2);
		AddObjectToHashCode(ref outHash, object3);
		AddObjectToHashCode(ref outHash, object4);
		return outHash;
	}

	public static bool IsClamped(float value, float min, float max)
	{
		if (value >= min)
		{
			return value <= max;
		}
		return false;
	}

	public static float NormalizeAngle(float angle, float shift = 0f)
	{
		return angle + Mathf.Ceil((shift - angle) / 360f) * 360f;
	}

	public static float Sqr(float value)
	{
		return value * value;
	}

	public static int Sqr(int value)
	{
		return value * value;
	}

	public static int Round(float value)
	{
		return Mathf.FloorToInt(value + 0.5f);
	}

	public static void Swap<T>(ref T item1, ref T item2)
	{
		T val = item1;
		item1 = item2;
		item2 = val;
	}

	public static bool IntersectIntervals(float min1, float max1, float min2, float max2, out float resultMin, out float resultMax)
	{
		if (min1 > max1 || min2 > max2)
		{
			resultMin = float.PositiveInfinity;
			resultMax = float.NegativeInfinity;
			return false;
		}
		resultMin = Mathf.Max(min1, min2);
		resultMax = Mathf.Min(max1, max2);
		return resultMin <= resultMax;
	}

	public static bool IntersectIntervals(int min1, int max1, int min2, int max2, out int resultMin, out int resultMax)
	{
		if (min1 > max1 || min2 > max2)
		{
			resultMin = int.MaxValue;
			resultMax = int.MinValue;
			return false;
		}
		resultMin = Mathf.Max(min1, min2);
		resultMax = Mathf.Min(max1, max2);
		return resultMin <= resultMax;
	}

	public static bool LineIntersectionWithBounds(Vector3 lineStart, Vector3 lineDelta, Bounds bounds, out float lambdaMin, out float lambdaMax)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		Vector3 min = bounds.min;
		Vector3 max = bounds.max;
		if (!LineIntersectionWithBounds_Component(lineStart.x, lineDelta.x, min.x, max.x, out lambdaMin, out lambdaMax))
		{
			return false;
		}
		if (!LineIntersectionWithBounds_Component(lineStart.y, lineDelta.y, min.y, max.y, out var lambdaMin2, out var lambdaMax2))
		{
			return false;
		}
		if (!IntersectIntervals(lambdaMin, lambdaMax, lambdaMin2, lambdaMax2, out lambdaMin, out lambdaMax))
		{
			return false;
		}
		if (!LineIntersectionWithBounds_Component(lineStart.z, lineDelta.z, min.z, max.z, out lambdaMin2, out lambdaMax2))
		{
			return false;
		}
		return IntersectIntervals(lambdaMin, lambdaMax, lambdaMin2, lambdaMax2, out lambdaMin, out lambdaMax);
	}

	public static bool SegmentsIntersection(Vector2 p1, Vector2 p2, Vector2 p3, Vector2 p4, out Vector2 intersection, out float percentageFromP1)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		percentageFromP1 = -1f;
		intersection = Vector2.zero;
		float num = p2.x - p1.x;
		float num2 = p2.y - p1.y;
		float num3 = p4.x - p3.x;
		float num4 = p4.y - p3.y;
		float num5 = num2 * num3 - num * num4;
		if (num5 == 0f)
		{
			return false;
		}
		float num6 = ((p1.x - p3.x) * num4 + (p3.y - p1.y) * num3) / num5;
		float num7 = ((p3.x - p1.x) * num2 + (p1.y - p3.y) * num) / (0f - num5);
		intersection = new Vector2(p1.x + num * num6, p1.y + num2 * num6);
		percentageFromP1 = num6;
		if (num6 >= 0f && num6 <= 1f && num7 >= 0f)
		{
			return num7 <= 1f;
		}
		return false;
	}

	private static void AddObjectToHashCode(ref int outHash, object theObject)
	{
		outHash *= 23;
		if (theObject != null)
		{
			outHash += theObject.GetHashCode();
		}
	}

	private static bool LineIntersectionWithBounds_Component(float lineStart, float lineDelta, float boundsMin, float boundsMax, out float lambdaMin, out float lambdaMax)
	{
		boundsMin -= lineStart;
		boundsMax -= lineStart;
		float num = 1E-06f;
		if (Mathf.Abs(lineDelta) < num)
		{
			if (num >= boundsMin && 0f - num <= boundsMax)
			{
				lambdaMin = float.NegativeInfinity;
				lambdaMax = float.PositiveInfinity;
				return true;
			}
			lambdaMin = float.PositiveInfinity;
			lambdaMax = float.NegativeInfinity;
			return false;
		}
		float num2 = 1f / lineDelta;
		if (lineDelta > 0f)
		{
			lambdaMin = boundsMin * num2;
			lambdaMax = boundsMax * num2;
			return true;
		}
		lambdaMax = boundsMin * num2;
		lambdaMin = boundsMax * num2;
		return true;
	}
}
