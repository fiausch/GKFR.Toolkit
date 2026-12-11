using UnityEngine;

namespace Aube;

public class AnimatorFloatBehaviour : AnimatorParamBehaviour
{
	[SerializeField]
	private float m_min;

	[SerializeField]
	private float m_max;

	[SerializeField]
	private bool m_round;

	protected override void SetValue(Animator animator)
	{
		float num = Random.Range(m_min, m_max);
		animator.SetFloat(Param, m_round ? ((float)Math.Round(num)) : num);
	}
}
