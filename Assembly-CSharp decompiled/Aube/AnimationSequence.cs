using UnityEngine;

namespace Aube;

public abstract class AnimationSequence : ThreadScriptableObject
{
	public abstract bool IsValid(Animator animator);

	public abstract bool IsPlaying(Animator animator);

	public abstract void Play(Animator animator);

	public abstract void Stop(Animator animator);
}
