using UnityEngine;

public class BezierWaypoint : MonoBehaviour, IBezierWaypoint
{
	private IBezierControlPoint leftPoint;

	private IBezierControlPoint rightPoint;

	public bool IsValid
	{
		get
		{
			if (LeftPoint != null)
			{
				return RightPoint != null;
			}
			return false;
		}
	}

	public IBezierControlPoint LeftPoint
	{
		get
		{
			return leftPoint;
		}
		set
		{
			leftPoint = value;
		}
	}

	public IBezierControlPoint RightPoint
	{
		get
		{
			return rightPoint;
		}
		set
		{
			rightPoint = value;
		}
	}

	public Vector3 CurrentPosition
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return ((Component)this).transform.position;
		}
	}

	public void Awake()
	{
		SetControlPoints();
	}

	public void SetControlPoints()
	{
		Component[] componentsInChildren = ((Component)this).GetComponentsInChildren(typeof(IBezierControlPoint));
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			IBezierControlPoint bezierControlPoint = (IBezierControlPoint)componentsInChildren[i];
			if (bezierControlPoint.Side == BezierControlPointSide.Left)
			{
				LeftPoint = bezierControlPoint;
			}
			else if (bezierControlPoint.Side == BezierControlPointSide.Right)
			{
				RightPoint = bezierControlPoint;
			}
			else
			{
				Debug.LogError((object)"Bezier Curve control points must be set either left or right in the Editor");
			}
		}
	}

	public void SetPositionOfOther(IBezierControlPoint controlPoint, Vector3 vectorToFootPoint)
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		if (RightPoint != null && LeftPoint != null)
		{
			vectorToFootPoint.Normalize();
			Vector3 val;
			if (controlPoint.Side == BezierControlPointSide.Left)
			{
				val = CurrentPosition - RightPoint.CurrentPosition;
				float magnitude = val.magnitude;
				RightPoint.CurrentPosition = CurrentPosition + vectorToFootPoint * magnitude;
			}
			else
			{
				val = CurrentPosition - LeftPoint.CurrentPosition;
				float magnitude2 = val.magnitude;
				LeftPoint.CurrentPosition = CurrentPosition + vectorToFootPoint * magnitude2;
			}
		}
	}

	public void OnDrawGizmos()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		BezierCurveManager bezierCurveManager = ((Component)((Component)this).transform.parent).GetComponent(typeof(BezierCurveManager)) as BezierCurveManager;
		if (!IsValid)
		{
			return;
		}
		if (bezierCurveManager.DrawPoints)
		{
			Gizmos.DrawIcon(((Component)this).transform.position, "/BezierWaypoint.png");
		}
		if (bezierCurveManager.DrawControlPoints)
		{
			SetControlPoints();
			if (RightPoint != null && LeftPoint != null)
			{
				Gizmos.DrawLine(RightPoint.CurrentPosition, LeftPoint.CurrentPosition);
			}
		}
	}
}
