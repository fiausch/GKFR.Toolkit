using UnityEngine;

namespace Aube.AnimatorData;

public abstract class IntegerParam : Param
{
	public override AnimatorControllerParameterType Type => (AnimatorControllerParameterType)3;

	public IntegerParam(string name, bool optional = false)
		: base(name, optional)
	{
	}
}
