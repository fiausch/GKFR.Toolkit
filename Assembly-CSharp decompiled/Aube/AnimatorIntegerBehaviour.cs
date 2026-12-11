using UnityEngine;

namespace Aube;

public class AnimatorIntegerBehaviour : AnimatorParamBehaviour
{
	[SerializeField]
	private int m_min;

	[SerializeField]
	private int m_max;

	protected override void SetValue(Animator animator)
	{
		animator.SetInteger(Param, Random.Range(m_min, m_max));
	}
}
