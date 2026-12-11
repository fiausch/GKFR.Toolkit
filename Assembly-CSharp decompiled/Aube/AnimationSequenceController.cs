using System.Collections.Generic;
using UnityEngine;

namespace Aube;

[CreateAssetMenu(menuName = "Game/Animation/Sequence/Sequence")]
public class AnimationSequenceController : AnimationSequence
{
	[SerializeField]
	private RuntimeAnimatorController m_animator;

	[SerializeField]
	private AnimationSequenceParam m_controlParam;

	[SerializeField]
	private List<AnimationSequenceClip> m_clips = new List<AnimationSequenceClip>();

	public override bool IsValid(Animator animator)
	{
		return (Object)(object)animator.runtimeAnimatorController == (Object)(object)m_animator;
	}

	public override bool IsPlaying(Animator animator)
	{
		return animator.GetBool(m_controlParam.Hash);
	}

	public override void Play(Animator animator)
	{
		RuntimeAnimatorController obj = ((animator != null) ? animator.runtimeAnimatorController : null);
		AnimatorOverrideController val = (AnimatorOverrideController)(object)((obj is AnimatorOverrideController) ? obj : null);
		if ((Object)(object)val != (Object)null)
		{
			AList<KeyValuePair<AnimationClip, AnimationClip>> aList = PoolManager.Acquire<AList<KeyValuePair<AnimationClip, AnimationClip>>>();
			val.GetOverrides((List<KeyValuePair<AnimationClip, AnimationClip>>)aList);
			foreach (AnimationSequenceClip clip in m_clips)
			{
				if ((Object)(object)clip.Override != (Object)null)
				{
					int num = FindIndex(aList, clip.Original);
					if (num >= 0)
					{
						aList[num] = new KeyValuePair<AnimationClip, AnimationClip>(aList[num].Key, clip.Override);
					}
					else
					{
						Log.Error(((Object)clip.Override).name + " not found", LogTag.Animation, (Object)(object)this);
					}
				}
			}
			val.ApplyOverrides((IList<KeyValuePair<AnimationClip, AnimationClip>>)aList);
			PoolManager.Release(aList);
			animator.SetBool(m_controlParam.Hash, true);
		}
		else
		{
			Log.Error(typeof(AnimatorOverrideController).Name + " not found", LogTag.Animation, (Object)(object)this);
		}
	}

	public override void Stop(Animator animator)
	{
		animator.SetBool(m_controlParam.Hash, false);
	}

	private int FindIndex(List<KeyValuePair<AnimationClip, AnimationClip>> overrides, AnimationClip clip)
	{
		for (int i = 0; i < overrides.Count; i++)
		{
			if ((Object)(object)overrides[i].Key == (Object)(object)clip)
			{
				return i;
			}
		}
		return -1;
	}
}
