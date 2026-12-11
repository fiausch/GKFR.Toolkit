using UnityEngine;

namespace Aube;

public class AnimatorBoolBehaviour : AnimatorParamBehaviour
{
	[SerializeField]
	protected bool m_value = true;

	protected override void SetValue(Animator animator)
	{
		animator.SetBool(Param, m_value);
	}
}
