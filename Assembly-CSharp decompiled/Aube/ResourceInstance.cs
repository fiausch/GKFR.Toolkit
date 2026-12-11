using System;
using UnityEngine;

namespace Aube;

[Serializable]
public class ResourceInstance<T> : IResourceInstance where T : Object
{
	private T m_instance;

	[SerializeField]
	private T m_resource;

	public T Instance => m_instance;

	public void Instantiate(Transform parent)
	{
		if ((Object)(object)m_instance == (Object)null)
		{
			m_instance = Object.Instantiate<T>(m_resource, parent);
		}
	}
}
