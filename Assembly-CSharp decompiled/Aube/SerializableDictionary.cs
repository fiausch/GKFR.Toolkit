using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Aube;

[Serializable]
public class SerializableDictionary<TKey, TValue> : DrawableDictionary, ISerializationCallbackReceiver, IDictionary<TKey, TValue>, ICollection<KeyValuePair<TKey, TValue>>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable
{
	private Dictionary<TKey, TValue> m_dictionary;

	[SerializeField]
	private List<TKey> m_keys = new List<TKey>();

	[SerializeField]
	private List<TValue> m_values = new List<TValue>();

	public int Count
	{
		get
		{
			if (m_dictionary == null)
			{
				return 0;
			}
			return m_dictionary.Count;
		}
	}

	public bool IsReadOnly => false;

	public ICollection<TKey> Keys
	{
		get
		{
			CheckDictionaryInit();
			return m_dictionary.Keys;
		}
	}

	public ICollection<TValue> Values
	{
		get
		{
			CheckDictionaryInit();
			return m_dictionary.Values;
		}
	}

	public TValue this[TKey key]
	{
		get
		{
			CheckDictionaryInit();
			return m_dictionary[key];
		}
		set
		{
			CheckDictionaryInit();
			m_dictionary[key] = value;
		}
	}

	public void Add(TKey key, TValue value)
	{
		CheckDictionaryInit();
		m_dictionary.Add(key, value);
	}

	public void Add(KeyValuePair<TKey, TValue> item)
	{
		CheckDictionaryInit();
		m_dictionary.Add(item.Key, item.Value);
	}

	public void Clear()
	{
		CheckDictionaryInit();
		m_dictionary.Clear();
	}

	public bool Contains(KeyValuePair<TKey, TValue> item)
	{
		CheckDictionaryInit();
		return ((ICollection<KeyValuePair<TKey, TValue>>)m_dictionary).Contains(item);
	}

	public bool ContainsKey(TKey key)
	{
		CheckDictionaryInit();
		return m_dictionary.ContainsKey(key);
	}

	public bool ContainsValue(TValue value)
	{
		CheckDictionaryInit();
		return m_dictionary.ContainsValue(value);
	}

	public void CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex)
	{
		CheckDictionaryInit();
		((ICollection<KeyValuePair<TKey, TValue>>)m_dictionary).CopyTo(array, arrayIndex);
	}

	public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
	{
		return m_dictionary.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return m_dictionary.GetEnumerator();
	}

	public void OnAfterDeserialize()
	{
		if (m_dictionary != null)
		{
			m_dictionary.Clear();
		}
		if (m_keys.Count > 0)
		{
			CheckDictionaryInit();
			m_dictionary.Clear();
			for (int i = 0; i < m_keys.Count; i++)
			{
				m_dictionary.Add(m_keys[i], m_values[i]);
			}
		}
		m_keys.Clear();
		m_values.Clear();
		m_keys.Capacity = 0;
		m_values.Capacity = 0;
	}

	public void OnBeforeSerialize()
	{
		m_keys.Clear();
		m_values.Clear();
		CheckDictionaryInit();
		m_keys.Capacity = m_dictionary.Count;
		m_values.Capacity = m_dictionary.Count;
		foreach (KeyValuePair<TKey, TValue> item in m_dictionary)
		{
			m_keys.Add(item.Key);
			m_values.Add(item.Value);
		}
	}

	public bool Remove(TKey key)
	{
		CheckDictionaryInit();
		return m_dictionary.Remove(key);
	}

	public bool Remove(KeyValuePair<TKey, TValue> item)
	{
		return Remove(item.Key);
	}

	public bool TryGetValue(TKey key, out TValue value)
	{
		CheckDictionaryInit();
		return m_dictionary.TryGetValue(key, out value);
	}

	private void CheckDictionaryInit()
	{
		if (m_dictionary == null)
		{
			m_dictionary = new Dictionary<TKey, TValue>();
		}
	}
}
