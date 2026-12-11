using UnityEngine;

namespace Aube.AnimatorData;

public abstract class Param : Item
{
	public abstract AnimatorControllerParameterType Type { get; }

	public Param(string name, bool optional = false)
		: base(name, optional)
	{
	}
}
