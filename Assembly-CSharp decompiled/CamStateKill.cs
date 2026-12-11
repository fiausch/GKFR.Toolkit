using Cinemachine;
using UnityEngine;

public class CamStateKill : CamState
{
	public override ECamState state => ECamState.Kill;

	public override void Enter(Transform _Transform, Transform _Target)
	{
		base.Enter(_Transform, _Target);
		((Behaviour)((Component)this).GetComponent<CinemachineBrain>()).enabled = false;
	}

	public override ECamState Manage(float dt)
	{
		return state;
	}

	public override void Exit()
	{
		((Behaviour)((Component)this).GetComponent<CinemachineBrain>()).enabled = true;
	}
}
