using UnityEngine;

namespace Aube.AI;

public static class SteeringBehaviors
{
	public class ObstacleConfig
	{
		public float m_boundingRadius;

		public Vector2 m_forward;

		public float m_maxDetectionBoxLength;

		public float m_maxSpeed;

		public float m_minDetectionBoxLength;

		public Vector2 m_position;

		public float m_speed;

		public GameObject m_target;
	}

	public class ObstacleResult
	{
		public float m_intersection = float.MaxValue;

		public ObstacleConfig m_obstacle;
	}

	public static Vector2 Alignment(Vector2 a_me, Vector2[] a_others, Vector2[] a_othersForward, float a_alignmentRadius)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		Vector2 val = Vector2.zero;
		int num = 0;
		for (int i = 0; i < a_others.Length; i++)
		{
			if (Vector2.SqrMagnitude(a_others[i] - a_me) <= a_alignmentRadius * a_alignmentRadius)
			{
				val += a_othersForward[i];
				num++;
			}
		}
		if (num > 0)
		{
			val /= (float)num;
			val.Normalize();
		}
		return val;
	}

	public static Vector2 Arrive(Vector2 a_me, Vector2 a_target, float a_slowingRadius)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		Vector2 val = a_target - a_me;
		Vector2 normalized = val.normalized;
		return normalized * Mathf.Clamp(normalized.magnitude / a_slowingRadius, 0f, 1f);
	}

	public static Vector2 Evade(Vector2 a_me, Vector2 a_target, Vector2 a_targetForward, float a_distance)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		Vector2 result = Vector2.zero;
		Vector2 val = a_me - a_target;
		if (val.magnitude < a_distance)
		{
			Vector2 val2 = Vector2.op_Implicit(Quaternion.Euler(0f, 0f, 90f) * Vector2.op_Implicit(a_targetForward));
			if ((double)val.magnitude == 0.0)
			{
				result = val2;
			}
			else
			{
				Vector2 val3 = val / val.magnitude;
				if (Vector2.Dot(val3, a_targetForward) > 0f)
				{
					Vector2 val4 = Vector2.op_Implicit(Quaternion.Euler(0f, 0f, 90f) * Vector2.op_Implicit(-val3));
					result = ((Vector2.Dot(val3, val2) > 0f) ? (-val4) : val4);
					result *= a_distance - val.magnitude;
				}
			}
		}
		return result;
	}

	public static Vector2 ObstacleAvoidance(ObstacleConfig me, ObstacleConfig[] obstacles, out ObstacleResult result, float brakingWeight = 0f)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		float num = Mathf.Clamp01((me.m_maxSpeed > 0f) ? (me.m_speed / me.m_maxSpeed) : 0f);
		float num2 = Mathf.Lerp(me.m_minDetectionBoxLength, me.m_maxDetectionBoxLength, num);
		float num3 = num2 * num2;
		result = new ObstacleResult();
		Vector2 val = Vector2.zero;
		Vector3 val2 = new Vector3(me.m_position.x, 0f, me.m_position.y);
		Vector3 lookRotation = new Vector3(me.m_forward.x, 0f, me.m_forward.y);
		Quaternion val3 = default;
		val3.SetLookRotation(lookRotation);
		Matrix4x4 val4 = Matrix4x4.TRS(val2, val3, Vector3.one);
		for (int i = 0; i < obstacles.Length; i++)
		{
			if (!(Vector2.SqrMagnitude(me.m_position - obstacles[i].m_position) <= num3))
			{
				continue;
			}
			Matrix4x4 inverse = val4.inverse;
			Vector2 val5 = inverse.MultiplyPoint(obstacles[i].m_position.ConvertXZ()).ConvertXZ();
			if (!(val5.y >= 0f))
			{
				continue;
			}
			float num4 = obstacles[i].m_boundingRadius + me.m_boundingRadius;
			if (Mathf.Abs(val5.x) < num4)
			{
				float x = val5.x;
				float y = val5.y;
				float num5 = Mathf.Sqrt(num4 * num4 - x * x);
				float num6 = y - num5;
				if (num6 <= 0f)
				{
					num6 = y + num5;
				}
				if (num6 < result.m_intersection)
				{
					result.m_obstacle = obstacles[i];
					result.m_intersection = num6;
					val = val5;
				}
			}
		}
		if (result.m_obstacle == null)
		{
			result = null;
		}
		Vector2 zero = Vector2.zero;
		if (result != null)
		{
			float num7 = 1f + (num2 - val.y) / num2;
			zero.x = (result.m_obstacle.m_boundingRadius - val.x) * num7;
			zero.y = (result.m_obstacle.m_boundingRadius - val.y) * brakingWeight;
		}
		Vector2 val6 = val4.MultiplyVector(zero.ConvertXZ()).ConvertXZ();
		return val6.normalized;
	}

	public static Vector2 Separation(Vector2 a_me, Vector2[] a_others, float a_separationRadius)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		Vector2 val = Vector2.zero;
		int num = 0;
		foreach (Vector2 val2 in a_others)
		{
			if (Vector2.SqrMagnitude(val2 - a_me) <= a_separationRadius * a_separationRadius)
			{
				val += a_me - val2;
				num++;
			}
		}
		if (num > 0)
		{
			val /= (float)num;
			val.Normalize();
		}
		return val;
	}
}
