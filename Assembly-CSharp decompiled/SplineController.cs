using System;
using System.Collections.Generic;
using UnityEngine;

[AddComponentMenu("Splines/Spline Controller")]
[RequireComponent(typeof(SplineInterpolator))]
public class SplineController : MonoBehaviour
{
	public GameObject SplineRoot;

	public float Duration = 10f;

	public eOrientationMode OrientationMode;

	public eWrapMode WrapMode;

	public bool AutoStart = true;

	public bool AutoClose = true;

	public bool HideOnExecute = true;

	private SplineInterpolator mSplineInterp;

	private Transform[] mTransforms;

	private void OnDrawGizmos()
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		Transform[] transforms = GetTransforms();
		if (transforms.Length >= 2)
		{
			SplineInterpolator splineInterpolator = ((Component)this).GetComponent(typeof(SplineInterpolator)) as SplineInterpolator;
			SetupSplineInterpolator(splineInterpolator, transforms);
			splineInterpolator.StartInterpolation(null, bRotations: false, WrapMode);
			Vector3 val = transforms[0].position;
			for (int i = 1; i <= 100; i++)
			{
				float timeParam = (float)i * Duration / 100f;
				Vector3 hermiteAtTime = splineInterpolator.GetHermiteAtTime(timeParam);
				Vector3 val2 = hermiteAtTime - val;
				Gizmos.color = new Color(val2.magnitude * 2f, 0f, 0f, 1f);
				Gizmos.DrawLine(val, hermiteAtTime);
				val = hermiteAtTime;
			}
		}
	}

	public void Start()
	{
		mSplineInterp = ((Component)this).GetComponent(typeof(SplineInterpolator)) as SplineInterpolator;
		mTransforms = GetTransforms();
		if (HideOnExecute)
		{
			DisableTransforms();
		}
		if (AutoStart)
		{
			FollowSpline();
		}
	}

	private void SetupSplineInterpolator(SplineInterpolator interp, Transform[] trans)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		interp.Reset();
		float num = (AutoClose ? (Duration / (float)trans.Length) : (Duration / (float)(trans.Length - 1)));
		int i;
		for (i = 0; i < trans.Length; i++)
		{
			if (OrientationMode == eOrientationMode.NODE)
			{
				interp.AddPoint(trans[i].position, trans[i].rotation, num * (float)i, new Vector2(0f, 1f));
			}
			else if (OrientationMode == eOrientationMode.TANGENT)
			{
				interp.AddPoint(quat: (i != trans.Length - 1) ? Quaternion.LookRotation(trans[i + 1].position - trans[i].position, trans[i].up) : ((!AutoClose) ? trans[i].rotation : Quaternion.LookRotation(trans[0].position - trans[i].position, trans[i].up)), pos: trans[i].position, timeInSeconds: num * (float)i, easeInOut: new Vector2(0f, 1f));
			}
		}
		if (AutoClose)
		{
			interp.SetAutoCloseMode(num * (float)i);
		}
	}

	private Transform[] GetTransforms()
	{
		if ((Object)(object)SplineRoot != (Object)null)
		{
			List<Transform> list = new List<Component>(SplineRoot.GetComponentsInChildren(typeof(Transform))).ConvertAll((Converter<Component, Transform>)((Component c) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Expected Obj, but got Unknown
				return (Transform)c;
			}));
			list.Remove(SplineRoot.transform);
			list.Sort((Transform a, Transform b) => ((Object)a).name.CompareTo(((Object)b).name));
			return list.ToArray();
		}
		return null;
	}

	private void DisableTransforms()
	{
		if ((Object)(object)SplineRoot != (Object)null)
		{
			SplineRoot.SetActive(false);
		}
	}

	private void FollowSpline()
	{
		if (mTransforms.Length != 0)
		{
			SetupSplineInterpolator(mSplineInterp, mTransforms);
			mSplineInterp.StartInterpolation(null, bRotations: true, WrapMode);
		}
	}
}
