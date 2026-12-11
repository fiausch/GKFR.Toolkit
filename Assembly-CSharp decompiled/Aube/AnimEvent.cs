using UnityEngine;

namespace Aube;

public abstract class AnimEvent : ScriptableObject
{
	public abstract void Execute(GameObject context, AnimationEvent evt);
}
