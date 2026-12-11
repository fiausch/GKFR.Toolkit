using UnityEngine;

namespace Aube.AnimatorData;

public abstract class TriggerParam : Param
{
	public override AnimatorControllerParameterType Type => (AnimatorControllerParameterType)9;

	public TriggerParam(string name, bool optional = false)
		: base(name, optional)
	{
	}
}
