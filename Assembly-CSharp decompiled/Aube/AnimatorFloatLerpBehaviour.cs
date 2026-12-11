using UnityEngine;

namespace Aube;

public class AnimatorFloatLerpBehaviour : StateMachineBehaviour
{
	[SerializeField]
	[Tooltip("The control parameter")]
	private AnimatorParam m_controlBoolParam = new AnimatorParam();

	[SerializeField]
	[Tooltip("The parameter to update")]
	private AnimatorParam m_param = new AnimatorParam();

	[SerializeField]
	[Tooltip("Minimal value to reach if the control parameter is false")]
	private float m_min;

	[SerializeField]
	[Tooltip("Maximal value to reach if the control parameter is false")]
	private float m_max = 100f;

	[SerializeField]
	[Tooltip("Speed used to reach the target")]
	private float m_speed = 100f;

	public override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Expected I4, but got Unknown
		((StateMachineBehaviour)this).OnStateUpdate(animator, stateInfo, layerIndex);
		float num = animator.GetFloat(m_param.Hash);
		float target = GetTarget(animator);
		if (num != target)
		{
			float num2 = 0f;
			AnimatorUpdateMode updateMode = animator.updateMode;
			switch ((int)updateMode)
			{
			case 0:
				num2 = Time.deltaTime;
				break;
			case 1:
				num2 = Time.fixedDeltaTime;
				break;
			case 2:
				num2 = Time.unscaledDeltaTime;
				break;
			}
			float num3 = (animator.GetBool(m_controlBoolParam.Hash) ? 1f : (-1f));
			float num4 = Mathf.Clamp(num + num3 * m_speed * num2, m_min, m_max);
			animator.SetFloat(m_param.Hash, num4);
		}
	}

	protected float GetTarget(Animator animator)
	{
		if (!animator.GetBool(m_controlBoolParam.Hash))
		{
			return m_min;
		}
		return m_max;
	}
}
