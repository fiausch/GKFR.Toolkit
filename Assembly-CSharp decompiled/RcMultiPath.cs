using UnityEngine;

public class RcMultiPath : MonoBehaviour
{
	private static RcMultiPath m_idealPath;

	private const float RESET_MULTIPATH_SQR_DIST = 2500f;

	protected RcMultiPathSection[] m_pSections;

	protected int m_iNbSection;

	protected float m_fTotalLength;

	public GameObject m_pFirstSection;

	public bool m_bDebugDraw;

	protected bool m_bValuePaths;

	public bool BValuePaths => m_bValuePaths;

	public int NbSections => m_iNbSection;

	public float TotalLength => m_fTotalLength;

	public static RcMultiPath GetIdealPath()
	{
		return m_idealPath;
	}

	public RcMultiPathSection GetMultiPathSection(int _Index)
	{
		return m_pSections[_Index];
	}

	public RcMultiPath()
	{
		m_iNbSection = 0;
		m_fTotalLength = 0f;
		m_pFirstSection = null;
		m_bDebugDraw = false;
		m_bValuePaths = true;
	}

	public void Start()
	{
		Rebuild();
		GameObject val = GameObject.Find("SplineRespawn");
		if ((Object)(object)val != (Object)null)
		{
			m_idealPath = val.GetComponent<RcMultiPath>();
		}
	}

	public void Rebuild()
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		m_iNbSection = 0;
		m_fTotalLength = 0f;
		RcMultiPathSection[] componentsInChildren = ((Component)this).GetComponentsInChildren<RcMultiPathSection>();
		m_pSections = new RcMultiPathSection[componentsInChildren.Length];
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].CreateFastPath(m_bValuePaths);
		}
		RcMultiPathSection component = m_pFirstSection.GetComponent<RcMultiPathSection>();
		if (Object.op_Implicit((Object)(object)component))
		{
			AddSection(component);
			for (int j = 0; j < component.GetNbBranchesBefore() && Object.op_Implicit((Object)(object)component.GetBeforeSection(j)); j++)
			{
				Vector3 firstPoint = component.GetSimplePath().GetFirstPoint();
				Vector3 lastPoint = component.GetBeforeSection(j).GetSimplePath().GetLastPoint();
				Vector3 val = firstPoint - lastPoint;
				float magnitude = val.magnitude;
				component.GetBeforeSection(j).SetDistToEndLine(magnitude, component.GetBeforeSection(j));
			}
			m_fTotalLength = component.GetDistToEndLine() + component.GetLength();
		}
		NormalizeSectionLengthes();
	}

	public void Stop()
	{
		RcMultiPathSection[] componentsInChildren = ((Component)this).GetComponentsInChildren<RcMultiPathSection>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].DeleteFastPath();
		}
		for (int j = 0; j < m_pSections.Length; j++)
		{
			m_pSections[j] = null;
		}
		m_iNbSection = 0;
	}

	public float GetDistToEndLine(MultiPathPosition _mpPosition)
	{
		if (m_iNbSection > 0 && (Object)(object)_mpPosition.section == (Object)(object)m_pSections[0] && _mpPosition.pathPosition.index == 0 && _mpPosition.pathPosition.ratio < 0f)
		{
			RcFastPath simplePath = _mpPosition.section.GetSimplePath();
			return -1f * simplePath.GetSegmentLength(_mpPosition.pathPosition.index) * _mpPosition.pathPosition.ratio;
		}
		if ((Object)(object)_mpPosition.section != (Object)null)
		{
			return _mpPosition.section.GetDistToEndLine(_mpPosition.pathPosition);
		}
		return 0f;
	}

	public void AddSection(RcMultiPathSection pSection)
	{
		m_pSections[m_iNbSection] = pSection;
		m_iNbSection++;
		AttachExtremities(pSection);
	}

	public void AttachExtremities(RcMultiPathSection pSection)
	{
		AttachExtremity(pSection);
		for (int i = 0; i < pSection.GetNbBranchesAfter() && Object.op_Implicit((Object)(object)pSection.GetAfterSection(i)); i++)
		{
			AttachExtremity(pSection.GetAfterSection(i));
		}
	}

	public void AttachExtremity(RcMultiPathSection pSection)
	{
		if ((Object)(object)pSection == (Object)null)
		{
			return;
		}
		RcMultiPathSection rcMultiPathSection = null;
		for (int i = 0; i < m_iNbSection; i++)
		{
			if ((Object)(object)m_pSections[i] == (Object)(object)pSection)
			{
				rcMultiPathSection = m_pSections[i];
				break;
			}
		}
		if (!Object.op_Implicit((Object)(object)rcMultiPathSection))
		{
			AddSection(pSection);
		}
	}

	public void ResetPosition(ref MultiPathPosition _mpPosition, Vector3 _position3D)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		PathPosition uNDEFINED_POSITION = PathPosition.UNDEFINED_POSITION;
		float num = 1E+38f;
		for (int i = 0; i < m_iNbSection; i++)
		{
			RcMultiPathSection rcMultiPathSection = m_pSections[i];
			uNDEFINED_POSITION = PathPosition.UNDEFINED_POSITION;
			rcMultiPathSection.GetSimplePath().UpdatePathPosition(ref uNDEFINED_POSITION, _position3D, 3, 1, _2D: true, _loopSearch: true);
			if (uNDEFINED_POSITION.sqrDist < num || (Object)(object)_mpPosition.section == (Object)null)
			{
				_mpPosition.section = rcMultiPathSection;
				_mpPosition.pathPosition = uNDEFINED_POSITION;
				num = uNDEFINED_POSITION.sqrDist;
			}
		}
	}

	public static void UpdateMPPosition(ref MultiPathPosition _mpPosition, Vector3 _position3D, int segmentForward, int segmentBackward, bool _2D)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		if (_mpPosition.pathPosition.index != -1 && _mpPosition.pathPosition.sqrDist < 2500f)
		{
			_mpPosition.section.UpdateMPPosition(ref _mpPosition, _position3D, segmentForward, segmentBackward, _2D);
		}
		else
		{
			m_idealPath.ResetPosition(ref _mpPosition, _position3D);
		}
	}

	public void RefreshRespawn(RcVehicleRaceStats _Stats)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		UpdateMPPosition(ref _Stats.m_GuidePosition, _Stats.GetVehicle().GetPosition(), 2, 1, _2D: false);
		RcFastPath simplePath = _Stats.GetGuidePosition().section.GetSimplePath();
		int index = _Stats.GetGuidePosition().pathPosition.index;
		float prc = Mathf.Clamp(_Stats.GetGuidePosition().pathPosition.ratio, 0f, 1f);
		bool flag = true;
		if (m_bValuePaths)
		{
			RcFastValuePath rcFastValuePath = (RcFastValuePath)simplePath;
			flag = _Stats.GetVehicle().GetGroundSurface() != -1 && rcFastValuePath.GetPointValue(index) != -1f;
		}
		if (flag && _Stats.GetVehicle().IsOnGround())
		{
			simplePath.GetRawPos(index, prc, out var outPos);
			outPos += Vector3.up;
			Vector3 val = simplePath.GetSegment(index);
			val -= Vector3.Dot(val, Vector3.up) * Vector3.up;
			val.Normalize();
			Quaternion respawnOrientation = default;
			respawnOrientation.SetLookRotation(val, Vector3.up);
			_Stats.GetVehicle().SetRespawnPos(outPos);
			_Stats.GetVehicle().SetRespawnOrientation(respawnOrientation);
		}
		float num = Mathf.Max(m_fTotalLength * 0.25f, 10f);
		float num2 = GetDistToEndLine(_Stats.GetGuidePosition());
		_Stats.SetDistToEndLine(num2);
		if (_Stats.GetNbCheckPointValidated() == 0 && num2 < num)
		{
			num2 = m_fTotalLength;
		}
		if (_Stats.GetNbCheckPointValidated() > 0 && num2 > m_fTotalLength - num)
		{
			num2 = 0f;
		}
		_Stats.SetDistToEndOfLap(num2);
		float num3 = num2;
		num3 += (float)(_Stats.GetRaceNbLap() - _Stats.GetLogicNbLap()) * m_fTotalLength;
		_Stats.SetDistToEndOfRace(num3);
	}

	protected void NormalizeSectionLengthes()
	{
		RcMultiPathSection[] pSections = m_pSections;
		foreach (RcMultiPathSection rcMultiPathSection in pSections)
		{
			if ((Object)(object)rcMultiPathSection != (Object)null && (Object)(object)rcMultiPathSection != (Object)(object)m_pFirstSection)
			{
				float length = rcMultiPathSection.GetLength();
				float distToEndLine = rcMultiPathSection.GetDistToEndLine();
				float num = rcMultiPathSection.m_pBeforeBranches[0].GetDistToEndLine() - distToEndLine;
				if (length > 0f && num > length)
				{
					rcMultiPathSection.SetMultipathScale(num / length);
				}
			}
		}
	}
}
