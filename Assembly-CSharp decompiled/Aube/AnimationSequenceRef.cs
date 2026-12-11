using System;
using UnityEngine;

namespace Aube;

[Serializable]
public class AnimationSequenceRef : ResourcePointerGeneric<AnimationSequence>
{
	[SerializeField]
	[HideInInspector]
	private AnimationSequenceControllerRef m_controllerRef = new AnimationSequenceControllerRef();

	public AnimationSequenceControllerRef ControllerRef
	{
		get
		{
			if (!m_controllerRef.IsValid)
			{
				return null;
			}
			return m_controllerRef;
		}
	}

	public AnimationSequenceRef()
		: base((string)null, (string)null)
	{
	}

	public AnimationSequenceRef(ResourcePointer other)
		: base(other)
	{
	}

	public override void CopyFrom(ResourcePointer other)
	{
		base.CopyFrom(other);
		if (other is AnimationSequenceRef animationSequenceRef)
		{
			m_controllerRef.CopyFrom(animationSequenceRef.m_controllerRef);
		}
	}
}
