using UnityEngine;

public class CamStateCarPres : CamState
{
	private GameObject m_Start;

	public float StartDistance = 1f;

	public float Height = 1f;

	public float Speed = 1f;

	public override ECamState state => ECamState.CarPres;

	public override void Enter(Transform _Transform, Transform _Target)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		base.Enter(_Transform, _Target);
		m_Start = GameObject.Find("Start");
		((Component)this).transform.position = m_Start.transform.position;
		((Component)this).transform.rotation = m_Start.transform.rotation;
		Transform transform = ((Component)this).transform;
		transform.position += ((Component)this).transform.up * Height + ((Component)this).transform.forward * StartDistance;
		((Component)this).transform.LookAt(((Component)this).transform.position - ((Component)this).transform.forward);
	}

	public override ECamState Manage(float dt)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		Transform transform = ((Component)this).transform;
		transform.position += ((Component)this).transform.forward * dt * Speed;
		return state;
	}

	public override void Exit()
	{
	}
}
