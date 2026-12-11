using UnityEngine;

public class CamStatePath : CamState
{
	private MultiPathPosition m_PathPosition;

	private MultiPathPosition m_NextPathPosition;

	public float LookDistance = 5f;

	public float Speed = 10f;

	public float TargetHeight = 2f;

	public Vector3 Offset = new Vector3(0f, 0.5f, -3f);

	public float TargetDamping = 1f;

	public float PosDamping = 1f;

	public override ECamState state => ECamState.Path;

	public override void Enter(Transform _Transform, Transform _Target)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		base.Enter(_Transform, _Target);
		GameObject val = GameObject.Find("Start");
		m_Target = new GameObject().transform;
		Transform transform = ((Component)m_Target).transform;
		Vector3 position = (((Component)this).transform.position = val.transform.position);
		transform.position = position;
		Transform transform2 = ((Component)m_Target).transform;
		Quaternion rotation = (((Component)this).transform.rotation = val.transform.rotation);
		transform2.rotation = rotation;
		m_PathPosition = MultiPathPosition.NewUndefinedPosition;
		m_NextPathPosition = MultiPathPosition.NewUndefinedPosition;
		RcMultiPath.UpdateMPPosition(ref m_PathPosition, m_Target.position, 0, 0, _2D: false);
	}

	public override ECamState Manage(float dt)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		RcMultiPath.UpdateMPPosition(ref m_PathPosition, m_Target.position, 3, 1, _2D: false);
		m_NextPathPosition = m_PathPosition;
		Vector3 zero = Vector3.zero;
		RcMultiPathSection rcMultiPathSection = m_PathPosition.section;
		zero = rcMultiPathSection.GetSimplePath().MoveOnPath(ref m_NextPathPosition.pathPosition, ref LookDistance, _smooth: false);
		if (m_NextPathPosition.pathPosition.index == m_PathPosition.section.GetSimplePath().GetNbPoints() - 1)
		{
			float num = 1E+38f;
			RcMultiPathSection[] pAfterBranches = m_PathPosition.section.m_pAfterBranches;
			foreach (RcMultiPathSection rcMultiPathSection2 in pAfterBranches)
			{
				if (Object.op_Implicit((Object)(object)rcMultiPathSection2) && rcMultiPathSection2.GetDistToEndLine() < num)
				{
					rcMultiPathSection = rcMultiPathSection2;
					num = rcMultiPathSection2.GetDistToEndLine();
				}
			}
			if ((Object)(object)rcMultiPathSection != (Object)null)
			{
				m_NextPathPosition.pathPosition = PathPosition.UNDEFINED_POSITION;
			}
			zero = rcMultiPathSection.GetSimplePath().MoveOnPath(ref m_NextPathPosition.pathPosition, ref LookDistance, _smooth: false);
		}
		zero += Vector3.up * TargetHeight;
		Vector3 val = zero - m_Target.position;
		Vector3 normalized = val.normalized;
		Quaternion val2 = default;
		if (normalized != Vector3.zero)
		{
			Transform target = m_Target;
			target.position += dt * (normalized * Speed);
			val2 = Quaternion.Lerp(m_Target.rotation, Quaternion.LookRotation(normalized), dt * TargetDamping);
			m_Target.rotation = val2;
		}
		((Component)this).transform.position = Vector3.Lerp(((Component)this).transform.position, m_Target.position + val2 * Offset, dt * PosDamping);
		((Component)this).transform.LookAt(m_Target);
		return state;
	}

	public override void Exit()
	{
		Object.DestroyImmediate((Object)(object)((Component)m_Target).gameObject);
		m_Target = null;
	}

	public CamStatePath()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
	}
}
