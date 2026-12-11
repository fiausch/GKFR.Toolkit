using UnityEngine;

public class BezierControlPoint : MonoBehaviour, IBezierControlPoint
{
	public BezierControlPointSide side;

	public BezierControlPointSide Side => side;

	public Vector3 CurrentPosition
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return ((Component)this).transform.position;
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((Component)this).transform.position = value;
		}
	}

	public void OnDrawGizmos()
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)((Component)this).transform.parent.parent != (Object)null && (((Component)((Component)this).transform.parent.parent).GetComponent(typeof(BezierCurveManager)) as BezierCurveManager).DrawControlPoints)
		{
			Gizmos.DrawIcon(((Component)this).transform.position, "/BezierControlPoint.png");
		}
	}

	public void OnDrawGizmosSelected()
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)((Component)this).transform.parent != (Object)null)
		{
			Component component = ((Component)((Component)this).transform.parent).GetComponent(typeof(BezierWaypoint));
			if ((Object)(object)component != (Object)null && component is BezierWaypoint)
			{
				BezierWaypoint obj = component as BezierWaypoint;
				Vector3 vectorToFootPoint = obj.CurrentPosition - ((Component)this).transform.position;
				obj.SetPositionOfOther(this, vectorToFootPoint);
			}
		}
	}
}
