using System;
using System.Collections.Generic;
using UnityEngine;

public class BezierCurveManager : MonoBehaviour, IBezierCurveManager
{
	private List<IBezierWaypoint> waypointList = new List<IBezierWaypoint>();

	private Bezier bezier;

	public bool EnableDistanceCalculations;

	public bool DrawPoints;

	public bool DrawCurve = true;

	public bool DrawControlPoints;

	public bool IsFullLoop;

	public float SecondsForFullLoop = 1f;

	public Color DebugColor = Color.white;

	public void Awake()
	{
		Component[] componentsInChildren = ((Component)this).gameObject.GetComponentsInChildren(typeof(IBezierWaypoint));
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			IBezierWaypoint item = (IBezierWaypoint)componentsInChildren[i];
			waypointList.Add(item);
		}
		bezier = new Bezier(waypointList.ToArray());
	}

	public void Start()
	{
		if (EnableDistanceCalculations)
		{
			bezier.SetUpDistanceLists(IsFullLoop);
			SecondsForFullLoop = 100f - bezier.MaxDistance / 10f;
		}
	}

	public Vector3 GetPositionAtTime(float time)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		time /= SecondsForFullLoop;
		return bezier.GetPointAtTime(time, IsFullLoop);
	}

	public Vector3 GetPositionAtDistance(float distance, float time)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (EnableDistanceCalculations)
		{
			time /= SecondsForFullLoop;
			float num = bezier.LookupDistanceOfExistingTime(time);
			float t = bezier.FindTimePointAlongeSplineAtDistance(distance + num);
			return bezier.GetPointAtTime(t, IsFullLoop);
		}
		throw new Exception("In order to use GetPositionAtDistance the EnableDistanceCalculation variable must be set to true at start up so the distance points can be pre-calculated");
	}

	public void OnDrawGizmos()
	{
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		List<BezierWaypoint> list = new List<BezierWaypoint>();
		Component[] componentsInChildren = ((Component)this).gameObject.GetComponentsInChildren(typeof(BezierWaypoint));
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			BezierWaypoint bezierWaypoint = (BezierWaypoint)(object)componentsInChildren[i];
			bezierWaypoint.SetControlPoints();
			if (bezierWaypoint.IsValid)
			{
				list.Add(bezierWaypoint);
			}
		}
		if (!DrawCurve || list.Count == 0)
		{
			return;
		}
		IBezierWaypoint[] waypointsArray = list.ToArray();
		Bezier bezier = new Bezier(waypointsArray);
		for (float num = 0f; num < 1f; num += 0.001f)
		{
			if (num < 0.999f)
			{
				Gizmos.color = DebugColor;
				Gizmos.DrawLine(bezier.GetPointAtTime(num, IsFullLoop), bezier.GetPointAtTime(num + 0.001f, IsFullLoop));
			}
		}
	}

	public BezierCurveManager()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
	}
}
