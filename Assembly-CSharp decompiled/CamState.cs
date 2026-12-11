using Cinemachine;
using UnityEngine;

public abstract class CamState : MonoBehaviour
{
	[HideInInspector]
	public bool m_bDamping = true;

	protected const int REAR_PRIORITY = 100;

	protected const int FALL_PRIORITY = 20;

	protected const int BOOST_PRIORITY = 10;

	protected const int FOLLOW_PRIORITY = 0;

	public abstract ECamState state { get; }

	public virtual ICinemachineCamera Camera => null;

	public Transform m_Target { get; set; }

	public virtual void Init(Transform target)
	{
	}

	public virtual void Enter(Transform _Transform, Transform _Target)
	{
		if ((Object)(object)_Target != (Object)null)
		{
			m_Target = _Target;
		}
	}

	public virtual ECamState Manage(float dt)
	{
		return state;
	}

	public virtual void Exit()
	{
	}
}
