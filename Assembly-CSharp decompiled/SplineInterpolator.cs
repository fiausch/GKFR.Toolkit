using System;
using System.Collections.Generic;
using UnityEngine;

public class SplineInterpolator : MonoBehaviour
{
	internal class SplineNode
	{
		internal Vector3 Point;

		internal Quaternion Rot;

		internal float Time;

		internal Vector2 EaseIO;

		internal SplineNode(Vector3 p, Quaternion q, float t, Vector2 io)
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			Point = p;
			Rot = q;
			Time = t;
			EaseIO = io;
		}

		internal SplineNode(SplineNode o)
		{
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			Point = o.Point;
			Rot = o.Rot;
			Time = o.Time;
			EaseIO = o.EaseIO;
		}
	}

	private eEndPointsMode mEndPointsMode;

	private List<SplineNode> mNodes = new List<SplineNode>();

	private string mState = "";

	private bool mRotations;

	private OnEndCallback mOnEndCallback;

	private float mCurrentTime;

	private int mCurrentIdx = 1;

	public void Awake()
	{
		Reset();
	}

	public void StartInterpolation(OnEndCallback endCallback, bool bRotations, eWrapMode mode)
	{
		if (mState != "Reset")
		{
			throw new Exception("First reset, add points and then call here");
		}
		mState = ((mode == eWrapMode.ONCE) ? "Once" : "Loop");
		mRotations = bRotations;
		mOnEndCallback = endCallback;
		SetInput();
	}

	public void Reset()
	{
		mNodes.Clear();
		mState = "Reset";
		mCurrentIdx = 1;
		mCurrentTime = 0f;
		mRotations = false;
		mEndPointsMode = eEndPointsMode.AUTO;
	}

	public void AddPoint(Vector3 pos, Quaternion quat, float timeInSeconds, Vector2 easeInOut)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		if (mState != "Reset")
		{
			throw new Exception("Cannot add points after start");
		}
		mNodes.Add(new SplineNode(pos, quat, timeInSeconds, easeInOut));
	}

	private void SetInput()
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		if (mNodes.Count < 2)
		{
			throw new Exception("Invalid number of points");
		}
		if (mRotations)
		{
			for (int i = 1; i < mNodes.Count; i++)
			{
				SplineNode splineNode = mNodes[i];
				SplineNode splineNode2 = mNodes[i - 1];
				if (Quaternion.Dot(splineNode.Rot, splineNode2.Rot) < 0f)
				{
					splineNode.Rot.x = 0f - splineNode.Rot.x;
					splineNode.Rot.y = 0f - splineNode.Rot.y;
					splineNode.Rot.z = 0f - splineNode.Rot.z;
					splineNode.Rot.w = 0f - splineNode.Rot.w;
				}
			}
		}
		if (mEndPointsMode == eEndPointsMode.AUTO)
		{
			mNodes.Insert(0, mNodes[0]);
			mNodes.Add(mNodes[mNodes.Count - 1]);
		}
		else if (mEndPointsMode == eEndPointsMode.EXPLICIT && mNodes.Count < 4)
		{
			throw new Exception("Invalid number of points");
		}
	}

	private void SetExplicitMode()
	{
		if (mState != "Reset")
		{
			throw new Exception("Cannot change mode after start");
		}
		mEndPointsMode = eEndPointsMode.EXPLICIT;
	}

	public void SetAutoCloseMode(float joiningPointTime)
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		if (mState != "Reset")
		{
			throw new Exception("Cannot change mode after start");
		}
		mEndPointsMode = eEndPointsMode.AUTOCLOSED;
		mNodes.Add(new SplineNode(mNodes[0]));
		mNodes[mNodes.Count - 1].Time = joiningPointTime;
		Vector3 val = mNodes[1].Point - mNodes[0].Point;
		Vector3 normalized = val.normalized;
		val = mNodes[mNodes.Count - 2].Point - mNodes[mNodes.Count - 1].Point;
		Vector3 normalized2 = val.normalized;
		val = mNodes[1].Point - mNodes[0].Point;
		float magnitude = val.magnitude;
		val = mNodes[mNodes.Count - 2].Point - mNodes[mNodes.Count - 1].Point;
		float magnitude2 = val.magnitude;
		SplineNode splineNode = new SplineNode(mNodes[0]);
		splineNode.Point = mNodes[0].Point + normalized2 * magnitude;
		SplineNode splineNode2 = new SplineNode(mNodes[mNodes.Count - 1]);
		splineNode2.Point = mNodes[0].Point + normalized * magnitude2;
		mNodes.Insert(0, splineNode);
		mNodes.Add(splineNode2);
	}

	public void Update()
	{
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		if (mState == "Reset" || mState == "Stopped" || mNodes.Count < 4)
		{
			return;
		}
		mCurrentTime += Time.deltaTime;
		if (mCurrentTime >= mNodes[mCurrentIdx + 1].Time)
		{
			if (mCurrentIdx < mNodes.Count - 3)
			{
				mCurrentIdx++;
			}
			else if (mState != "Loop")
			{
				mState = "Stopped";
				((Component)this).transform.position = mNodes[mNodes.Count - 2].Point;
				if (mRotations)
				{
					((Component)this).transform.rotation = mNodes[mNodes.Count - 2].Rot;
				}
				if (mOnEndCallback != null)
				{
					mOnEndCallback();
				}
			}
			else
			{
				mCurrentIdx = 1;
				mCurrentTime = 0f;
			}
		}
		if (mState != "Stopped")
		{
			float t = (mCurrentTime - mNodes[mCurrentIdx].Time) / (mNodes[mCurrentIdx + 1].Time - mNodes[mCurrentIdx].Time);
			t = MathUtils.Ease(t, mNodes[mCurrentIdx].EaseIO.x, mNodes[mCurrentIdx].EaseIO.y);
			((Component)this).transform.position = GetHermiteInternal(mCurrentIdx, t);
			if (mRotations)
			{
				((Component)this).transform.rotation = GetSquad(mCurrentIdx, t);
			}
		}
	}

	private Quaternion GetSquad(int idxFirstPoint, float t)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		Quaternion rot = mNodes[idxFirstPoint - 1].Rot;
		Quaternion rot2 = mNodes[idxFirstPoint].Rot;
		Quaternion rot3 = mNodes[idxFirstPoint + 1].Rot;
		Quaternion rot4 = mNodes[idxFirstPoint + 2].Rot;
		Quaternion squadIntermediate = MathUtils.GetSquadIntermediate(rot, rot2, rot3);
		Quaternion squadIntermediate2 = MathUtils.GetSquadIntermediate(rot2, rot3, rot4);
		return MathUtils.GetQuatSquad(t, rot2, rot3, squadIntermediate, squadIntermediate2);
	}

	public Vector3 GetHermiteInternal(int idxFirstPoint, float t)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		float num = t * t;
		float num2 = num * t;
		Vector3 point = mNodes[idxFirstPoint - 1].Point;
		Vector3 point2 = mNodes[idxFirstPoint].Point;
		Vector3 point3 = mNodes[idxFirstPoint + 1].Point;
		Vector3 point4 = mNodes[idxFirstPoint + 2].Point;
		Vector3 val = 0.5f * (point3 - point);
		Vector3 val2 = 0.5f * (point4 - point2);
		float num3 = 2f * num2 - 3f * num + 1f;
		float num4 = -2f * num2 + 3f * num;
		float num5 = num2 - 2f * num + t;
		float num6 = num2 - num;
		return num3 * point2 + num4 * point3 + num5 * val + num6 * val2;
	}

	public Vector3 GetHermiteAtTime(float timeParam)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		if (timeParam >= mNodes[mNodes.Count - 2].Time)
		{
			return mNodes[mNodes.Count - 2].Point;
		}
		int i;
		for (i = 1; i < mNodes.Count - 2 && !(mNodes[i].Time > timeParam); i++)
		{
		}
		int num = i - 1;
		float t = (timeParam - mNodes[num].Time) / (mNodes[num + 1].Time - mNodes[num].Time);
		t = MathUtils.Ease(t, mNodes[num].EaseIO.x, mNodes[num].EaseIO.y);
		return GetHermiteInternal(num, t);
	}
}
