using UnityEngine;

namespace Aube;

public abstract class AnimatorParamBehaviour : StateMachineBehaviour
{
	public enum Behaviour
	{
		ENTER,
		EXIT
	}

	[SerializeField]
	private Behaviour m_behaviour;

	[SerializeField]
	private AnimatorParam m_param = new AnimatorParam();

	protected int Param => m_param.Hash;

	public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		((StateMachineBehaviour)this).OnStateEnter(animator, stateInfo, layerIndex);
		if (m_behaviour == Behaviour.ENTER)
		{
			SetValue(animator);
		}
	}

	public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		((StateMachineBehaviour)this).OnStateExit(animator, stateInfo, layerIndex);
		if (m_behaviour == Behaviour.EXIT)
		{
			SetValue(animator);
		}
	}

	protected abstract void SetValue(Animator animator);
}
