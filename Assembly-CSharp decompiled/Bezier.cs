using System.Collections.Generic;
using UnityEngine;

public class Bezier
{
	private List<IBezierWaypoint> waypointList;

	private Vector3[] vectorArray;

	private const int NumberOfArray = 1000;

	private const float OneOverNum = 0.001f;

	private float[] distanceArray = new float[1000];

	private float[] timeArray = new float[1000];

	public float MaxDistance;

	public Bezier(IBezierWaypoint[] waypointsArray)
	{
		waypointList = new List<IBezierWaypoint>();
		foreach (IBezierWaypoint item in waypointsArray)
		{
			waypointList.Add(item);
		}
	}

	public void SetUpDistanceLists(bool fullLoop)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		distanceArray[0] = 0f;
		timeArray[0] = 0f;
		Vector3 val = GetPointAtTime(0f, fullLoop);
		Vector3 zero = Vector3.zero;
		float num = 0f;
		for (int i = 1; i < 1000; i++)
		{
			zero = GetPointAtTime((float)i * 0.001f, fullLoop);
			float num2 = num;
			Vector3 val2 = val - zero;
			num = num2 + val2.magnitude;
			distanceArray[i] = num;
			timeArray[i] = (float)i * 0.001f;
			val = zero;
		}
		MaxDistance = num;
	}

	public Vector3 GetPointAtTime(float t, bool fullLoop)
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		t %= 1f;
		if (t < 0f)
		{
			t = 1f + t;
		}
		int num = ((!fullLoop) ? (waypointList.Count - 1) : waypointList.Count);
		int num2 = Mathf.FloorToInt(t * (float)num);
		float t2 = t * (float)num - (float)num2;
		Vector3 currentPosition = waypointList[CheckWithinArray(num2, waypointList.Count)].CurrentPosition;
		Vector3 currentPosition2 = waypointList[CheckWithinArray(num2, waypointList.Count)].RightPoint.CurrentPosition;
		Vector3 currentPosition3 = waypointList[CheckWithinArray(num2 + 1, waypointList.Count)].LeftPoint.CurrentPosition;
		Vector3 currentPosition4 = waypointList[CheckWithinArray(num2 + 1, waypointList.Count)].CurrentPosition;
		return DoBezierFor4Points(t2, currentPosition, currentPosition2, currentPosition3, currentPosition4);
	}

	private int CheckWithinArray(int x, int c)
	{
		if (x >= c)
		{
			return x % c;
		}
		return x;
	}

	private Vector3 DoBezierFor4Points(float t, Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		Vector3 zero = Vector3.zero;
		float num = 1f - t;
		return zero + p0 * num * num * num + p1 * t * 3f * num * num + p2 * 3f * t * t * num + p3 * t * t * t;
	}

	public float FindTimePointAlongeSplineAtDistance(float distance)
	{
		distance %= MaxDistance;
		if (distance < 0f)
		{
			distance = MaxDistance + distance;
		}
		float result = 0f;
		for (int i = 0; i < 1000; i++)
		{
			result = timeArray[i];
			if (distance < distanceArray[i])
			{
				break;
			}
		}
		return result;
	}

	public float LookupDistanceOfExistingTime(float time)
	{
		time %= 1f;
		float result = 0f;
		for (int i = 0; i < 1000; i++)
		{
			result = distanceArray[i];
			if (time < timeArray[i])
			{
				break;
			}
		}
		return result;
	}
}
