using UnityEngine;

public static class AnimatorExtensions
{
	public static bool IsAnimPlaying(this Animator animator, int animNameHash, int layerIndex = 0)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)animator != (Object)null)
		{
			AnimatorStateInfo currentAnimatorStateInfo = animator.GetCurrentAnimatorStateInfo(layerIndex);
			if (currentAnimatorStateInfo.tagHash == animNameHash)
			{
				if (animator.IsInTransition(layerIndex))
				{
					return true;
				}
				if (!currentAnimatorStateInfo.loop)
				{
					return currentAnimatorStateInfo.normalizedTime <= 1f;
				}
				return true;
			}
			if (animator.IsInTransition(layerIndex))
			{
				AnimatorStateInfo nextAnimatorStateInfo = animator.GetNextAnimatorStateInfo(layerIndex);
				return nextAnimatorStateInfo.tagHash == animNameHash;
			}
			return false;
		}
		return false;
	}
}
