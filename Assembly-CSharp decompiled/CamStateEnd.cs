using UnityEngine;

public class CamStateEnd : CamState
{
	public Vector3 Offset;

	public float Speed;

	public override ECamState state => ECamState.End;

	public override void Enter(Transform _Transform, Transform _Target)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		base.Enter(_Transform, _Target);
		if ((Object)(object)m_Target != (Object)null)
		{
			((Component)this).transform.position = m_Target.position + Offset;
		}
	}

	public override ECamState Manage(float dt)
	{
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)m_Target == (Object)null)
		{
			if ((Object)(object)Singleton<GameManager>.Instance.GameMode != (Object)null)
			{
				GameObject gameObject = ((Component)((Component)this).GetComponent<CameraBase>().Driver).gameObject;
				if ((Object)(object)gameObject != (Object)null)
				{
					m_Target = ((Component)gameObject.transform.Find("cible_camera")).transform;
				}
			}
			if ((Object)(object)m_Target == (Object)null)
			{
				return state;
			}
			((Component)this).transform.position = m_Target.position + Offset;
		}
		((Component)this).transform.RotateAround(m_Target.localPosition, Vector3.up, Speed * dt);
		Vector3 val = -((Component)this).transform.forward;
		val.y = 0f;
		((Component)this).transform.position = m_Target.position + Quaternion.LookRotation(val) * Offset;
		((Component)this).transform.LookAt(m_Target);
		return state;
	}

	public override void Exit()
	{
	}
}
