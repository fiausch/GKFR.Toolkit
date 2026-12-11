using UnityEngine;

namespace Aube;

public class AnimatorTriggerBehaviour : AnimatorBoolBehaviour
{
	protected override void SetValue(Animator animator)
	{
		if (m_value)
		{
			animator.SetTrigger(Param);
		}
		else
		{
			animator.ResetTrigger(Param);
		}
	}
}
