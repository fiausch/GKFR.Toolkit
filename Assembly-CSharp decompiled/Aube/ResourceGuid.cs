using System;
using UnityEngine;

namespace Aube;

[Serializable]
public class ResourceGuid : IEquatable<ResourceGuid>
{
	[SerializeField]
	private string m_value;

	public string Value => m_value;

	public void CopyFrom(ResourceGuid other)
	{
		m_value = other.Value;
	}

	public bool Equals(ResourceGuid other)
	{
		if (other == null)
		{
			return false;
		}
		return string.Equals(m_value, other.m_value);
	}

	public override bool Equals(object other)
	{
		return Equals(other as ResourceGuid);
	}

	public override int GetHashCode()
	{
		return Math.GenerateHashCode(m_value);
	}
}
