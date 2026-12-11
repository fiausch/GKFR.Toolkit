using System;
using System.Collections;
using System.Collections.Generic;

namespace Aube;

public class SortedMultiListEnumerator<t_Key, t_Value> : IEnumerator<KeyValuePair<t_Key, t_Value>>, IEnumerator, IDisposable
{
	private SortedMultiList<t_Key, t_Value> m_collection;

	private KeyValuePair<t_Key, t_Value> m_current;

	private int m_index;

	public virtual KeyValuePair<t_Key, t_Value> Current => m_current;

	object IEnumerator.Current => m_current;

	public SortedMultiListEnumerator()
	{
	}

	public SortedMultiListEnumerator(SortedMultiList<t_Key, t_Value> collection)
	{
		m_collection = collection;
		m_index = -1;
		m_current = default;
	}

	public virtual void Dispose()
	{
		m_collection = null;
		m_index = -1;
		m_current = default;
	}

	public virtual bool MoveNext()
	{
		if (++m_index >= m_collection.Count)
		{
			return false;
		}
		m_current = m_collection[m_index];
		return true;
	}

	public virtual void Reset()
	{
		m_index = -1;
		m_current = default;
	}
}
