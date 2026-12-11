using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Aube;

[Serializable]
public class SerializableHashSet<TKey> : ISerializationCallbackReceiver, IEnumerable<TKey>, IEnumerable
{
	[NonSerialized]
	private HashSet<TKey> m_hashSet = new HashSet<TKey>();

	[SerializeField]
	[HideInInspector]
	private List<TKey> m_keys = new List<TKey>();

	[NonSerialized]
	private bool m_serializing;

	public HashSet<TKey> HashSet
	{
		get
		{
			if (m_serializing)
			{
				OnAfterDeserialize();
			}
			return m_hashSet;
		}
	}

	public static implicit operator HashSet<TKey>(SerializableHashSet<TKey> hashSet)
	{
		return hashSet.HashSet;
	}

	public IEnumerator<TKey> GetEnumerator()
	{
		return HashSet.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return HashSet.GetEnumerator();
	}

	public void OnAfterDeserialize()
	{
		if (m_serializing)
		{
			m_hashSet.Clear();
			for (int i = 0; i < m_keys.Count; i++)
			{
				m_hashSet.Add(m_keys[i]);
			}
			m_keys.Clear();
			m_serializing = false;
		}
	}

	public void OnBeforeSerialize()
	{
		if (m_serializing)
		{
			return;
		}
		m_serializing = true;
		m_keys.Clear();
		m_keys.Capacity = m_hashSet.Count;
		foreach (TKey item in m_hashSet)
		{
			m_keys.Add(item);
		}
	}
}
