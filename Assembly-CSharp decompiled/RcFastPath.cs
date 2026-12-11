using UnityEngine;

public class RcFastPath
{
	public enum PathSide
	{
		SIDE_ANY,
		SIDE_LEFT,
		SIDE_RIGHT
	}

	public const int INVALID_PATH_INDEX = -1;

	private const float FASTPATH_SPLINE_TENSION_INV = 0.166666f;

	protected int m_iMaxArraySize;

	protected PathControlPoint[] m_ControlPoints;

	protected float m_fTotalLength;

	protected bool m_bFlagLoop;

	private Vector3[] m_points = new Vector3[4];

	public int m_iNbPoints { get; set; }

	public RcFastPathComp CreationObject { get; set; }

	public Vector3 GetControlPointPos(int id)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		return m_ControlPoints[id].m_Pos;
	}

	public Vector3 GetTangent(int id)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		Vector3 val = m_ControlPoints[id].m_PostTangent - m_ControlPoints[id].m_Pos;
		return val.normalized;
	}

	public Vector3 GetPostTangent(int id)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		return m_ControlPoints[id].m_PostTangent;
	}

	public Vector3 GetPreTangent(int id)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		return m_ControlPoints[id].m_PreTangent;
	}

	public Vector3 GetBiNormal(int i)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		return m_ControlPoints[i].m_BiNormal;
	}

	public float GetSegmentLength(int id)
	{
		if (id < m_iNbPoints)
		{
			return m_ControlPoints[id].m_SegmentLength;
		}
		return 0f;
	}

	public float GetDistToEndOfPath(int id)
	{
		return m_ControlPoints[id].m_DistToEndOfPath;
	}

	public float GetLeftWidth(int id)
	{
		return m_ControlPoints[id].m_LeftWidth;
	}

	public float GetRightWidth(int id)
	{
		return m_ControlPoints[id].m_RightWidth;
	}

	public float GetWidth(int id)
	{
		return m_ControlPoints[id].m_LeftWidth + m_ControlPoints[id].m_RightWidth;
	}

	public float GetAngle(int id)
	{
		return m_ControlPoints[id].m_Angle;
	}

	public float GetMaxSpeedFactor(int id)
	{
		return m_ControlPoints[id].m_MaxSpeedFactor;
	}

	public void SetMaxSpeedFactor(int id, int percentage)
	{
		m_ControlPoints[id].m_MaxSpeedFactor = 0.01f * (float)percentage;
	}

	public void SetLeftWidth(int id, float val)
	{
		m_ControlPoints[id].m_LeftWidth = val;
	}

	public void SetRightWidth(int id, float val)
	{
		m_ControlPoints[id].m_RightWidth = val;
	}

	public void AllocateControlPoints(int nb_points)
	{
		m_iMaxArraySize = nb_points;
		m_ControlPoints = new PathControlPoint[m_iMaxArraySize];
		for (int i = 0; i < m_iMaxArraySize; i++)
		{
			m_ControlPoints[i].Init();
		}
	}

	public RcFastPath(int _arraySize)
	{
		m_iNbPoints = 0;
		m_fTotalLength = 0f;
		m_bFlagLoop = false;
		AllocateControlPoints(m_iMaxArraySize);
	}

	public RcFastPath(GameObject slowPath)
	{
		m_iNbPoints = slowPath.transform.childCount;
		m_iMaxArraySize = m_iNbPoints;
		CreationObject = slowPath.GetComponent<RcFastPathComp>();
		if (m_iNbPoints > 0)
		{
			AllocateControlPoints(m_iMaxArraySize);
			if ((Object)(object)CreationObject != (Object)null)
			{
				CreationObject.Path = this;
				CreationObject.UpdateInternalData();
			}
		}
	}

	public AIPathHandler GetAIPathHandler()
	{
		if ((Object)(object)CreationObject == (Object)null)
		{
			return null;
		}
		return ((Component)CreationObject).gameObject.GetComponentInParent<AIPathHandler>();
	}

	public AIDriveSettings GetAIDriveSettings()
	{
		AIPathHandler aIPathHandler = GetAIPathHandler();
		if ((Object)(object)aIPathHandler == (Object)null)
		{
			return null;
		}
		return aIPathHandler.m_AiSettings;
	}

	public void UpdateInternalData(GameObject slowPath)
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		//IL_023e: Unknown result type (might be due to invalid IL or missing references)
		//IL_023f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0258: Unknown result type (might be due to invalid IL or missing references)
		//IL_0259: Unknown result type (might be due to invalid IL or missing references)
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		//IL_026a: Unknown result type (might be due to invalid IL or missing references)
		//IL_026f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0271: Unknown result type (might be due to invalid IL or missing references)
		//IL_0296: Unknown result type (might be due to invalid IL or missing references)
		//IL_0299: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0301: Unknown result type (might be due to invalid IL or missing references)
		//IL_0306: Unknown result type (might be due to invalid IL or missing references)
		//IL_030b: Unknown result type (might be due to invalid IL or missing references)
		//IL_032a: Unknown result type (might be due to invalid IL or missing references)
		//IL_033c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0341: Unknown result type (might be due to invalid IL or missing references)
		//IL_0346: Unknown result type (might be due to invalid IL or missing references)
		m_bFlagLoop = CreationObject.IsLooping();
		m_fTotalLength = 0f;
		if (m_iNbPoints <= 0)
		{
			return;
		}
		for (int num = m_iNbPoints - 1; num >= 0; num--)
		{
			Transform child = slowPath.transform.GetChild(num);
			GkPathControlPoint component = ((Component)child).gameObject.GetComponent<GkPathControlPoint>();
			CreationObject.CalcRotation(num);
			m_ControlPoints[num].m_Pos = child.position;
			m_ControlPoints[num].m_LeftWidth = component.m_LeftWidth;
			m_ControlPoints[num].m_RightWidth = component.m_RightWidth;
			m_ControlPoints[num].m_BiNormal = ((Component)component).transform.rotation * Vector3.right;
			SetMaxSpeedFactor(num, component.m_MaxSpeedFactor);
			int num2 = num + 1;
			if (num2 >= m_iNbPoints)
			{
				num2 = ((!IsLooping()) ? (m_iNbPoints - 1) : 0);
			}
			Vector3 val = slowPath.transform.GetChild(num2).position - m_ControlPoints[num].m_Pos;
			m_ControlPoints[num].m_SegmentLength = val.magnitude;
			if (num < m_iNbPoints - 1)
			{
				m_fTotalLength += m_ControlPoints[num].m_SegmentLength;
				m_ControlPoints[num].m_DistToEndOfPath = m_ControlPoints[num + 1].m_DistToEndOfPath + m_ControlPoints[num].m_SegmentLength;
			}
			else if (m_bFlagLoop)
			{
				m_ControlPoints[num].m_DistToEndOfPath = m_ControlPoints[num].m_SegmentLength;
			}
			else
			{
				m_ControlPoints[num].m_DistToEndOfPath = 0f;
			}
		}
		Vector3 val2 = GetSegment(0);
		m_ControlPoints[0].m_PostTangent = Vector3.zero;
		m_ControlPoints[0].m_Angle = 0f;
		for (int i = 1; i < m_iNbPoints; i++)
		{
			Vector3 segment = GetSegment(i);
			m_ControlPoints[i].m_Angle = Vector3.Angle(val2, segment);
			m_ControlPoints[i].m_PostTangent = (val2 + segment) * 0.125f;
			val2 = segment;
		}
		if (m_bFlagLoop)
		{
			m_ControlPoints[0].m_Angle = Vector3.Angle(val2, GetSegment(0));
			m_ControlPoints[0].m_PostTangent = (val2 + GetSegment(0)) * 0.125f;
		}
		for (int j = 0; j < m_iNbPoints; j++)
		{
			m_ControlPoints[j].m_PreTangent = m_ControlPoints[j].m_Pos - m_ControlPoints[j].m_PostTangent;
			m_ControlPoints[j].m_PostTangent = m_ControlPoints[j].m_Pos + m_ControlPoints[j].m_PostTangent;
		}
	}

	public float GetDistToEndOfPath(int i, float ratio)
	{
		if (m_iNbPoints == 0)
		{
			return 0f;
		}
		return m_ControlPoints[i].m_DistToEndOfPath - m_ControlPoints[i].m_SegmentLength * ratio;
	}

	public int GetSegmentForEndOfPathDist(float dist, out float ratio)
	{
		if (m_iNbPoints <= 1 || dist >= m_fTotalLength)
		{
			ratio = 0f;
			if (m_iNbPoints != 0)
			{
				return 0;
			}
			return -1;
		}
		if (dist <= 0f)
		{
			ratio = 1f;
			return m_iNbPoints - 1;
		}
		int num = 0;
		int num2 = m_iNbPoints - 1;
		while (num + 1 < num2)
		{
			int num3 = (num + num2) / 2;
			if (dist <= m_ControlPoints[num3].m_DistToEndOfPath)
			{
				num = num3;
			}
			else
			{
				num2 = num3;
			}
		}
		ratio = (m_ControlPoints[num].m_DistToEndOfPath - dist) / m_ControlPoints[num].m_SegmentLength;
		return num;
	}

	public Vector3 GetSegment(int segInd)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		if (m_iNbPoints < 0)
		{
			return Vector3.zero;
		}
		int num = segInd + 1;
		if (num >= m_iNbPoints)
		{
			num -= m_iNbPoints;
		}
		return m_ControlPoints[num].m_Pos - m_ControlPoints[segInd].m_Pos;
	}

	public bool IsOnRight(Vector3 pt, int index, Vector3 up)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		Vector3 segment = GetSegment(index);
		Vector3 val = pt - m_ControlPoints[index].m_Pos;
		Vector3 val2 = Vector3.Cross(segment, val);
		return -1f * Vector3.Dot(val2, up) <= 0f;
	}

	public bool IsOnRight(Vector3 pt, PathPosition _pathPosition, Vector3 up)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return IsOnRight(pt, _pathPosition.index, up);
	}

	public void GetRawPos(PathPosition _pathPosition, out Vector3 outPos, bool use_spline = false)
	{
		GetRawPos(_pathPosition.index, _pathPosition.ratio, out outPos, use_spline);
	}

	public void GetRawPos(int segmentIndex, float prc, out Vector3 outPos, bool use_spline = false)
	{
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		if (m_ControlPoints != null && m_iNbPoints != 0)
		{
			if (segmentIndex < m_iNbPoints)
			{
				if (m_iNbPoints < 2 || prc == 0f)
				{
					outPos = m_ControlPoints[segmentIndex].m_Pos;
				}
				else if (use_spline)
				{
					int num = segmentIndex + 1;
					int num2 = m_iNbPoints - 1;
					if (m_bFlagLoop)
					{
						if (num > num2)
						{
							num = 0;
						}
					}
					else if (num > num2)
					{
						num = num2;
					}
					outPos = RcUtils.CalcSplinePoint(m_ControlPoints[segmentIndex].m_Pos, m_ControlPoints[segmentIndex].m_PostTangent, m_ControlPoints[num].m_PreTangent, m_ControlPoints[num].m_Pos, prc);
				}
				else
				{
					outPos = m_ControlPoints[segmentIndex].m_Pos + GetSegment(segmentIndex) * prc;
				}
			}
			else
			{
				outPos = Vector3.zero;
			}
		}
		else
		{
			outPos = Vector3.zero;
		}
	}

	public Vector3 GetSegmentBegin(int segInd)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		return m_ControlPoints[segInd].m_Pos;
	}

	public Vector3 GetSegmentEnd(int segInd)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		return m_ControlPoints[(segInd + 1) % m_iNbPoints].m_Pos;
	}

	public virtual void SetSize(int _newSize, bool _updateLengthsAndDistances)
	{
		if (_newSize >= m_iMaxArraySize)
		{
			_newSize = m_iMaxArraySize;
		}
		for (int i = m_iNbPoints; i < _newSize; i++)
		{
			m_ControlPoints[i].Init();
		}
		m_iNbPoints = _newSize;
		if (!_updateLengthsAndDistances)
		{
			return;
		}
		for (int num = m_iNbPoints - 1; num >= 0; num--)
		{
			if (num < m_iNbPoints - 1)
			{
				m_fTotalLength += m_ControlPoints[num].m_SegmentLength;
				m_ControlPoints[num].m_DistToEndOfPath = m_ControlPoints[num + 1].m_DistToEndOfPath + m_ControlPoints[num].m_SegmentLength;
			}
			else
			{
				m_ControlPoints[num].m_DistToEndOfPath = 0f;
			}
		}
	}

	public void SetPointPos(int pointIndex, Vector3 _newPosition)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		if (pointIndex < 0 || pointIndex >= m_iNbPoints)
		{
			return;
		}
		m_ControlPoints[pointIndex].m_Pos = _newPosition;
		int num = pointIndex + 1;
		if (num >= m_iNbPoints)
		{
			num -= m_iNbPoints;
		}
		int num2 = pointIndex - 1;
		if (num2 < 0)
		{
			num2 += m_iNbPoints;
		}
		m_fTotalLength -= m_ControlPoints[num2].m_SegmentLength;
		m_fTotalLength -= m_ControlPoints[pointIndex].m_SegmentLength;
		ref PathControlPoint reference = ref m_ControlPoints[num2];
		Vector3 val = m_ControlPoints[pointIndex].m_Pos - m_ControlPoints[num2].m_Pos;
		reference.m_SegmentLength = val.magnitude;
		ref PathControlPoint reference2 = ref m_ControlPoints[pointIndex];
		val = m_ControlPoints[num].m_Pos - m_ControlPoints[pointIndex].m_Pos;
		reference2.m_SegmentLength = val.magnitude;
		m_fTotalLength += m_ControlPoints[num2].m_SegmentLength;
		m_fTotalLength += m_ControlPoints[pointIndex].m_SegmentLength;
		for (int num3 = pointIndex; num3 >= 0; num3--)
		{
			if (num3 < m_iNbPoints - 1)
			{
				m_ControlPoints[num3].m_DistToEndOfPath = m_ControlPoints[num3 + 1].m_DistToEndOfPath + m_ControlPoints[num3].m_SegmentLength;
			}
			else
			{
				m_ControlPoints[num3].m_DistToEndOfPath = 0f;
			}
		}
	}

	public void ResetSidedPosition(ref PathPosition _pathPosition, Vector3 position, bool _loopSearch, PathSide _side, Vector3 _up)
	{
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		Vector3 val;
		if (m_iNbPoints <= 0)
		{
			_pathPosition = PathPosition.UNDEFINED_POSITION;
		}
		else if (m_iNbPoints > 1)
		{
			float num = float.MaxValue;
			float num2 = float.MaxValue;
			int index = -1;
			float ratio = 0f;
			int num3 = m_iNbPoints - 1;
			if (!_loopSearch)
			{
				num3 = m_iNbPoints - 2;
			}
			for (int i = 0; i <= num3; i++)
			{
				Vector3 pos = m_ControlPoints[i].m_Pos;
				int num4 = ((i < m_iNbPoints - 1) ? (i + 1) : (i - m_iNbPoints + 1));
				Vector3 pos2 = m_ControlPoints[num4].m_Pos;
				float num5 = 0f;
				num5 = ((m_ControlPoints[i].m_SegmentLength == 0f) ? (-1f) : (Vector3.Dot(position - pos, pos2 - pos) / (m_ControlPoints[i].m_SegmentLength * m_ControlPoints[i].m_SegmentLength)));
				if (num5 < 0f)
				{
					val = pos - position;
					num2 = val.sqrMagnitude;
				}
				else if (num5 > 1f)
				{
					val = pos2 - position;
					num2 = val.sqrMagnitude;
				}
				else
				{
					float num6 = (1f - num5) * pos.x + num5 * pos2.x - position.x;
					float num7 = (1f - num5) * pos.y + num5 * pos2.y - position.y;
					float num8 = (1f - num5) * pos.z + num5 * pos2.z - position.z;
					num2 = num6 * num6 + num7 * num7 + num8 * num8;
				}
				if (i == 0 || num2 < num)
				{
					bool flag = _side == PathSide.SIDE_ANY;
					if (!flag)
					{
						bool flag2 = IsOnRight(position, i, _up);
						flag = (flag2 && _side == PathSide.SIDE_RIGHT) || (!flag2 && _side == PathSide.SIDE_LEFT);
					}
					if (flag)
					{
						num = num2;
						index = i;
						ratio = num5;
					}
				}
			}
			_pathPosition.index = index;
			_pathPosition.ratio = ratio;
			_pathPosition.sqrDist = num;
		}
		else
		{
			_pathPosition.index = 0;
			_pathPosition.ratio = 0f;
			val = m_ControlPoints[0].m_Pos - position;
			_pathPosition.sqrDist = val.sqrMagnitude;
		}
	}

	public void UpdatePosition(ref PathPosition _pathPosition, Vector3 position, int startIndex, int endIndex, bool _loopSearch)
	{
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		Vector3 val2;
		if (m_iNbPoints <= 0)
		{
			_pathPosition = PathPosition.UNDEFINED_POSITION;
		}
		else if (m_iNbPoints > 1)
		{
			float num = 1E+38f;
			float num2 = 1E+38f;
			int index = -1;
			float ratio = 0f;
			bool flag = startIndex > endIndex;
			_loopSearch = _loopSearch && m_bFlagLoop;
			if (!_loopSearch && endIndex >= m_iNbPoints - 1)
			{
				endIndex = m_iNbPoints - 2;
			}
			for (int i = startIndex; (i <= endIndex) | flag; i++)
			{
				Vector3 pos = m_ControlPoints[i].m_Pos;
				int num3 = ((i < m_iNbPoints - 1) ? (i + 1) : (i - m_iNbPoints + 1));
				Vector3 pos2 = m_ControlPoints[num3].m_Pos;
				Vector3 val = position - pos;
				float num4 = 0f;
				num4 = ((m_ControlPoints[i].m_SegmentLength == 0f) ? (-1f) : (Vector3.Dot(val, pos2 - pos) / (m_ControlPoints[i].m_SegmentLength * m_ControlPoints[i].m_SegmentLength)));
				if (num4 < 0f)
				{
					val2 = pos - position;
					num2 = val2.sqrMagnitude;
				}
				else if (num4 > 1f)
				{
					val2 = pos2 - position;
					num2 = val2.sqrMagnitude;
				}
				else
				{
					num2 = Vector3.Dot(val, GetBiNormal(i));
					num2 *= num2;
				}
				if (i == startIndex || num2 < num)
				{
					num = num2;
					index = i;
					ratio = num4;
				}
				if (flag && i == m_iNbPoints - 1)
				{
					i = -1;
					flag = false;
				}
			}
			_pathPosition.index = index;
			_pathPosition.ratio = ratio;
			_pathPosition.sqrDist = num;
		}
		else
		{
			_pathPosition.index = 0;
			_pathPosition.ratio = 0f;
			val2 = m_ControlPoints[0].m_Pos - position;
			_pathPosition.sqrDist = val2.sqrMagnitude;
		}
	}

	public void UpdatePosition2D(ref PathPosition _pathPosition, Vector3 position, int startIndex, int endIndex, bool _loopSearch)
	{
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		if (m_iNbPoints <= 0)
		{
			_pathPosition = PathPosition.UNDEFINED_POSITION;
		}
		else if (m_iNbPoints > 1)
		{
			if (!_loopSearch && endIndex >= m_iNbPoints - 1)
			{
				endIndex = m_iNbPoints - 2;
			}
			float num = 1E+38f;
			int index = -1;
			float ratio = 0f;
			bool flag = startIndex > endIndex;
			for (int i = startIndex; (i <= endIndex) | flag; i++)
			{
				float x = GetControlPointPos(i).x;
				float z = GetControlPointPos(i).z;
				int num2 = i + 1;
				if (num2 >= m_iNbPoints)
				{
					num2 -= m_iNbPoints;
				}
				float x2 = GetControlPointPos(num2).x;
				float z2 = GetControlPointPos(num2).z;
				float num3 = 0f;
				num3 = ((m_ControlPoints[i].m_SegmentLength == 0f) ? (-1f) : (((position.x - x) * (x2 - x) + (position.z - z) * (z2 - z)) / (m_ControlPoints[i].m_SegmentLength * m_ControlPoints[i].m_SegmentLength)));
				float num4;
				float num5;
				if (num3 < 0f)
				{
					num4 = x - position.x;
					num5 = z - position.z;
				}
				else if (num3 > 1f)
				{
					num4 = x2 - position.x;
					num5 = z2 - position.z;
				}
				else
				{
					num4 = (1f - num3) * x + num3 * x2 - position.x;
					num5 = (1f - num3) * z + num3 * z2 - position.z;
				}
				float num6 = num4 * num4 + num5 * num5;
				if (i == startIndex || num6 < num)
				{
					num = num6;
					index = i;
					ratio = num3;
				}
				if (flag && i == m_iNbPoints - 1)
				{
					i = -1;
					flag = false;
				}
			}
			_pathPosition.index = index;
			_pathPosition.ratio = ratio;
			_pathPosition.sqrDist = num;
		}
		else
		{
			float num4 = GetControlPointPos(0).x - position.x;
			float num5 = GetControlPointPos(0).z - position.z;
			_pathPosition.index = 0;
			_pathPosition.ratio = 0f;
			_pathPosition.sqrDist = num4 * num4 + num5 * num5;
		}
	}

	public float GetSignedDistToSegment2D(Vector3 position, int index, Vector3 up)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		if (m_iNbPoints > 1)
		{
			int num = ((index < m_iNbPoints) ? index : (index - m_iNbPoints));
			int num2 = num + 1;
			if (num2 >= m_iNbPoints)
			{
				num2 -= m_iNbPoints;
			}
			Vector3 val = position - Vector3.Dot(position, up) * up;
			Vector3 val2 = m_ControlPoints[num].Project(up);
			Vector3 val3 = m_ControlPoints[num2].Project(up);
			float num3 = RcUtils.PointToSegmentDistance(val, val2, val3);
			Vector3 val4 = Vector3.Cross(val3 - val2, val - val2);
			if (-1f * Vector3.Dot(val4, up) <= 0f)
			{
				return 0f - num3;
			}
			return num3;
		}
		return -1E+37f;
	}

	public bool IsLooping()
	{
		return m_bFlagLoop;
	}

	public int PrevIndex(int i, int dec = 1)
	{
		i -= dec;
		if (i >= 0)
		{
			return i;
		}
		if (m_bFlagLoop)
		{
			return i + m_iNbPoints;
		}
		return 0;
	}

	public int NextIndex(int i, int inc = 1)
	{
		i += inc;
		int num = m_iNbPoints - 1;
		if (i <= num)
		{
			return i;
		}
		if (m_bFlagLoop)
		{
			return i - m_iNbPoints;
		}
		return num;
	}

	public void SetLoop(bool bLoop)
	{
		m_bFlagLoop = bLoop;
	}

	public void ResetPosition(ref PathPosition _pathPosition, Vector3 position, bool _loopSearch)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		if (m_iNbPoints != 0)
		{
			UpdatePosition(ref _pathPosition, position, 0, m_iNbPoints - 1, _loopSearch);
		}
		else
		{
			_pathPosition = PathPosition.UNDEFINED_POSITION;
		}
	}

	public int GetNbPoints()
	{
		return m_iNbPoints;
	}

	public void UpdatePathPosition(ref PathPosition _pathPosition, Vector3 _position3D, int segmentForward, int segmentBackward, bool _2D, bool _loopSearch)
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		if (m_iNbPoints <= 0)
		{
			_pathPosition = PathPosition.UNDEFINED_POSITION;
		}
		else if (_pathPosition.index != -1)
		{
			int i = _pathPosition.index - segmentBackward;
			int num = _pathPosition.index + segmentForward;
			for (; i < 0; i += GetNbPoints())
			{
			}
			while (num >= GetNbPoints())
			{
				num -= GetNbPoints();
			}
			if (_2D)
			{
				UpdatePosition2D(ref _pathPosition, _position3D, i, num, _loopSearch);
			}
			else
			{
				UpdatePosition(ref _pathPosition, _position3D, i, num, _loopSearch);
			}
		}
		else
		{
			ResetPosition(ref _pathPosition, _position3D, _loopSearch);
		}
	}

	public int GetPosAtDist(int startInd, float dist, out Vector3 position, out float ratio, bool use_spline = false)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		ratio = 0f;
		position = Vector3.zero;
		if (m_iNbPoints <= 0)
		{
			position = Vector3.zero;
			return -1;
		}
		if (m_iNbPoints == 1 || m_fTotalLength == 0f)
		{
			position = m_ControlPoints[0].m_Pos;
			return 0;
		}
		bool flag = false;
		int num = ((startInd != -1) ? startInd : 0);
		float segmentLength = m_ControlPoints[num].m_SegmentLength;
		while (!flag && (m_bFlagLoop || num <= m_iNbPoints - 2))
		{
			segmentLength = m_ControlPoints[num].m_SegmentLength;
			if (dist < segmentLength)
			{
				flag = true;
				continue;
			}
			dist -= segmentLength;
			num++;
			if (num >= m_iNbPoints)
			{
				num -= m_iNbPoints;
			}
		}
		if (!flag)
		{
			position = GetControlPointPos(m_iNbPoints - 1);
			return m_iNbPoints - 1;
		}
		if (num < m_iNbPoints)
		{
			if (GetSegmentLength(num) != 0f)
			{
				ratio = dist / GetSegmentLength(num);
			}
			GetRawPos(num, ratio, out position, use_spline);
		}
		return num;
	}

	public Vector3 GetFirstPoint()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		return m_ControlPoints[0].m_Pos;
	}

	public Vector3 GetLastPoint()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		return m_ControlPoints[m_iNbPoints - 1].m_Pos;
	}

	public float GetClosestSqrDistToPoint(Vector3 position)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		if (m_iNbPoints > 0)
		{
			float num = float.MaxValue;
			for (int i = 0; (i < m_iNbPoints && m_bFlagLoop) || i < m_iNbPoints - 1; i++)
			{
				Vector3 pos = m_ControlPoints[i].m_Pos;
				int num2 = i + 1;
				if (num2 >= m_iNbPoints)
				{
					num2 = 0;
				}
				Vector3 pos2 = m_ControlPoints[num2].m_Pos;
				float num3 = RcUtils.PointToSegmentSqrDistance(position, pos, pos2);
				if (num3 < num)
				{
					num = num3;
				}
			}
			return num;
		}
		return 0f;
	}

	public Vector3 MoveOnPath(ref PathPosition _pathPosition, ref float _distance, bool _smooth)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		if (m_iNbPoints == 0)
		{
			return Vector3.zero;
		}
		if (m_iNbPoints == 1)
		{
			return m_ControlPoints[0].m_Pos;
		}
		int num = 0;
		float num2 = _distance;
		if (_pathPosition.index == -1)
		{
			num = 0;
		}
		else
		{
			num = _pathPosition.index;
			num2 += m_ControlPoints[num].m_SegmentLength * _pathPosition.ratio;
		}
		int num3 = (_pathPosition.index = GetPosAtDist(num, num2, out var position, out var _));
		_pathPosition.sqrDist = 0f;
		_pathPosition.ratio = RcUtils.PointToSegmentRatio(position, GetSegmentBegin(num3), GetSegmentEnd(num3));
		if (!_smooth)
		{
			return position;
		}
		if (!m_bFlagLoop && (num3 < 1 || num3 >= m_iNbPoints - 3))
		{
			return position;
		}
		m_points[0] = m_ControlPoints[(num3 + m_iNbPoints - 1) % m_iNbPoints].m_Pos;
		m_points[1] = m_ControlPoints[num3].m_Pos;
		m_points[2] = m_ControlPoints[(num3 + 1) % m_iNbPoints].m_Pos;
		m_points[3] = m_ControlPoints[(num3 + 2) % m_iNbPoints].m_Pos;
		return RcUtils.GetSmoothPos(m_points[0], m_points[1], m_points[2], m_points[3], _pathPosition.ratio, 6f);
	}

	public float GetTotalLength(bool _includeLoopSegment)
	{
		if (_includeLoopSegment)
		{
			return m_fTotalLength + m_ControlPoints[m_iNbPoints - 1].m_SegmentLength;
		}
		return m_fTotalLength;
	}
}
