using UnityEngine;

namespace Aube;

public class AnimationSequenceClip : ThreadScriptableObject
{
	[SerializeField]
	private AnimationClip m_original;

	[SerializeField]
	private AnimationClip m_override;

	public AnimationClip Original => m_original;

	public AnimationClip Override => m_override;
}
