using UnityEngine;

namespace Aube.AnimatorData;

public abstract class BoolParam : Param
{
	public override AnimatorControllerParameterType Type => (AnimatorControllerParameterType)4;

	public BoolParam(string name, bool optional = false)
		: base(name, optional)
	{
	}
}
