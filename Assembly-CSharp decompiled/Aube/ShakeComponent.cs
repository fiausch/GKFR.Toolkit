using UnityEngine;

namespace Aube;

public abstract class ShakeComponent<t_ParameterClass> : ShakeComponentBase where t_ParameterClass : ShakeParameters
{
	[SerializeField]
	private t_ParameterClass[] m_parameters = new t_ParameterClass[6];

	protected override ShakeParameters GetBaseParameters(int a_degreeOfFreedom)
	{
		return GetParameters(a_degreeOfFreedom);
	}

	protected t_ParameterClass GetParameters(int a_degreeOfFreedom)
	{
		if ((a_degreeOfFreedom < 3 && ((uint)translationAxis & (uint)(1 << a_degreeOfFreedom)) != 0) || (a_degreeOfFreedom >= 3 && ((uint)rotationAxis & (uint)(1 << a_degreeOfFreedom - 3)) != 0))
		{
			return m_parameters[a_degreeOfFreedom];
		}
		return null;
	}
}
