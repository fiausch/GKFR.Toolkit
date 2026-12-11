using UnityEngine;

namespace Aube.AnimatorData;

public abstract class FloatParam : Param
{
	public override AnimatorControllerParameterType Type => (AnimatorControllerParameterType)1;

	public FloatParam(string name, bool optional = false)
		: base(name, optional)
	{
	}
}
