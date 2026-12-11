using System.Collections.Generic;
using UnityEngine;

namespace Aube;

[CreateAssetMenu(menuName = "Game/Animation/Sequence/Container")]
public class AnimationSequenceContainer : AnimationSequence
{
	[SerializeField]
	private List<AnimationSequenceControllerRef> m_sequences = new AList<AnimationSequenceControllerRef>();

	public IReadList<AnimationSequenceControllerRef> Sequences => m_sequences as IReadList<AnimationSequenceControllerRef>;

	public override bool IsValid(Animator animator)
	{
		return FindSequence(animator, check: false) != null;
	}

	public override bool IsPlaying(Animator animator)
	{
		AnimationSequence animationSequence = FindSequence(animator);
		if (!(animationSequence != null))
		{
			return false;
		}
		return animationSequence.IsPlaying(animator);
	}

	public override void Play(Animator animator)
	{
		FindSequence(animator)?.Play(animator);
	}

	public override void Stop(Animator animator)
	{
		FindSequence(animator)?.Stop(animator);
	}

	private AnimationSequence FindSequence(Animator animator, bool check = true)
	{
		foreach (AnimationSequenceControllerRef sequence in m_sequences)
		{
			if (sequence.Resource != null && sequence.Resource.IsValid(animator))
			{
				return sequence.Resource;
			}
		}
		if (check)
		{
			Log.Error(animator.SafeToString() + " not found", LogTag.Animation, (Object)(object)this);
		}
		return null;
	}
}
