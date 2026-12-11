using UnityEngine;

public class CamStateRespawn : CamState
{
	private Vector3 m_RespawnPos;

	private Quaternion m_RespawnOrient;

	public float Distance = 10f;

	public float Height = 5f;

	protected Kart m_kart;

	public override ECamState state => ECamState.Respawn;

	public void Setup(Vector3 _RespawnPos, Quaternion _RespawnOrient)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		m_RespawnPos = _RespawnPos;
		m_RespawnOrient = _RespawnOrient;
	}

	public override void Enter(Transform _Transform, Transform _Target)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		base.Enter(_Transform, _Target);
		m_kart = ((Component)m_Target).GetComponentInChildren<Kart>();
		((Component)this).transform.position = m_RespawnPos;
		Transform transform = ((Component)this).transform;
		transform.position -= m_RespawnOrient * Vector3.forward * Distance;
		Transform transform2 = ((Component)this).transform;
		transform2.position += m_RespawnOrient * Vector3.up * Height;
	}

	public override ECamState Manage(float dt)
	{
		((Component)this).transform.LookAt(m_Target);
		if (m_kart.IsOnGround())
		{
			return ECamState.Follow;
		}
		return state;
	}

	public override void Exit()
	{
	}
}
