using System;
using UnityEngine;

namespace Aube;

[Serializable]
public class AnimationSequenceControllerRef : ResourcePointerGeneric<AnimationSequenceController>
{
	[SerializeField]
	private ResourceGuid m_animatorGuid = new ResourceGuid();

	public ResourceGuid AnimatorGuid => m_animatorGuid;

	public AnimationSequenceControllerRef()
		: base((string)null, (string)null)
	{
	}

	public AnimationSequenceControllerRef(ResourcePointer other)
		: base(other)
	{
	}

	public override void CopyFrom(ResourcePointer other)
	{
		base.CopyFrom(other);
		if (other is AnimationSequenceControllerRef animationSequenceControllerRef)
		{
			m_animatorGuid.CopyFrom(animationSequenceControllerRef.m_animatorGuid);
		}
	}

	public override void Clear()
	{
		base.Clear();
		m_animatorGuid = new ResourceGuid();
	}
}
