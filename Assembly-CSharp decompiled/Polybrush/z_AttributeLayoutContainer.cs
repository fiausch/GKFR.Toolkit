using System;
using UnityEngine;

namespace Polybrush;

[Serializable]
public class z_AttributeLayoutContainer : ScriptableObject, IEquatable<z_AttributeLayoutContainer>
{
	public Shader shader;

	public z_AttributeLayout[] attributes;

	public static z_AttributeLayoutContainer Create(Shader shader, z_AttributeLayout[] attributes)
	{
		z_AttributeLayoutContainer z_AttributeLayoutContainer2 = ScriptableObject.CreateInstance<z_AttributeLayoutContainer>();
		z_AttributeLayoutContainer2.shader = shader;
		z_AttributeLayoutContainer2.attributes = attributes;
		return z_AttributeLayoutContainer2;
	}

	public bool Equals(z_AttributeLayoutContainer other)
	{
		if ((Object)(object)shader != (Object)(object)other.shader)
		{
			return false;
		}
		int num = ((attributes != null) ? attributes.Length : 0);
		int num2 = ((other.attributes != null) ? other.attributes.Length : 0);
		if (num != num2)
		{
			return false;
		}
		for (int i = 0; i < num; i++)
		{
			if (!attributes[i].Equals(other.attributes[num2]))
			{
				return false;
			}
		}
		return true;
	}
}
