using UnityEngine;

public struct PathControlPoint
{
	public Vector3 m_PreTangent;

	public Vector3 m_Pos;

	public Vector3 m_PostTangent;

	public Vector3 m_BiNormal;

	public float m_SegmentLength;

	public float m_DistToEndOfPath;

	public float m_LeftWidth;

	public float m_RightWidth;

	public float m_Angle;

	public float m_MaxSpeedFactor;

	public void Init()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		m_PreTangent = Vector3.zero;
		m_Pos = Vector3.zero;
		m_PostTangent = Vector3.zero;
		m_BiNormal = Vector3.zero;
		m_SegmentLength = 0f;
		m_DistToEndOfPath = 0f;
		m_LeftWidth = 100f;
		m_RightWidth = 100f;
		m_Angle = 0f;
		m_MaxSpeedFactor = 1f;
	}

	public Vector3 Project(Vector3 dir)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		return m_Pos - Vector3.Dot(m_Pos, dir) * dir;
	}
}
