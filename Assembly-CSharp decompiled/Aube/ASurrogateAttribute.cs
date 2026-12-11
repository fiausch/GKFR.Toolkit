using System;

namespace Aube;

public class ASurrogateAttribute : Attribute
{
	private Type m_surrogateType;

	private Type m_targetType;

	public Type SurrogateType => m_surrogateType;

	public Type TargetType => m_targetType;

	public ASurrogateAttribute(Type surrogateType, Type targetType)
	{
		m_surrogateType = surrogateType;
		m_targetType = targetType;
	}
}
