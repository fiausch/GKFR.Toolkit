using System;
using System.Collections.Generic;
using Aube.Relays.Binding;
using UnityEngine;

namespace Aube.Relays;

[Serializable]
public abstract class RelayBase<TDelegate> : IRelayLinkBase<TDelegate> where TDelegate : class
{
	protected List<TDelegate[]> m_listenersCopies = new List<TDelegate[]>(1) { null };

	protected int m_dispatchLevel = -1;

	[SerializeField]
	protected TDelegate[] m_listeners;

	[SerializeField]
	protected int m_count;

	[SerializeField]
	protected TDelegate[] m_listenersOnce;

	[SerializeField]
	protected int m_onceCount;

	public int ListenerCount => m_count;

	public int ListenerCapacity
	{
		get
		{
			if (m_listeners == null)
			{
				return 0;
			}
			return m_listeners.Length;
		}
	}

	public int OneTimeListenerCount => m_onceCount;

	public int OneTimeListenerCapacity
	{
		get
		{
			if (m_listenersOnce == null)
			{
				return 0;
			}
			return m_listenersOnce.Length;
		}
	}

	public RelayBase(int listenersCapacity = 1, int oneTimeListenersCapacity = 0)
	{
		ReserveListeners(listenersCapacity);
		ReserveOneTimeListeners(oneTimeListenersCapacity);
	}

	public void ReserveListeners(int capacity)
	{
		if (capacity > ListenerCapacity)
		{
			m_listeners = Expand(m_listeners, capacity, m_count);
		}
	}

	public void ReserveOneTimeListeners(int capacity)
	{
		if (capacity > OneTimeListenerCapacity)
		{
			m_listenersOnce = Expand(m_listenersOnce, capacity, m_onceCount);
		}
	}

	public bool Contains(TDelegate listener)
	{
		return Contains(m_listeners, m_count, listener);
	}

	public bool AddListener(TDelegate listener, bool allowDuplicates = false)
	{
		if (listener == null)
		{
			Log.Warning("Tried to add a null listener to a Relay.");
			return false;
		}
		if (!allowDuplicates && Contains(listener))
		{
			return false;
		}
		if (m_count == ListenerCapacity)
		{
			ReserveListeners(Mathf.Max(1, ListenerCapacity * 2));
		}
		m_listeners[m_count] = listener;
		m_count++;
		return true;
	}

	public IRelayBinding BindListener(TDelegate listener, bool allowDuplicates = false)
	{
		if (AddListener(listener, allowDuplicates))
		{
			return new RelayBinding<TDelegate>(this, listener, allowDuplicates, isListening: true);
		}
		return null;
	}

	public bool AddOnce(TDelegate listener, bool allowDuplicates = false)
	{
		if (listener == null)
		{
			Log.Warning("Tried to add a null listener to a Relay.");
			return false;
		}
		if (!allowDuplicates && Contains(m_listenersOnce, m_onceCount, listener))
		{
			return false;
		}
		if (m_onceCount == OneTimeListenerCapacity)
		{
			ReserveOneTimeListeners(Mathf.Max(1, OneTimeListenerCapacity * 2));
		}
		m_listenersOnce[m_onceCount] = listener;
		m_onceCount++;
		return true;
	}

	public bool RegisterListener(TDelegate listener, bool register, bool allowDuplicates = false)
	{
		if (register)
		{
			return AddListener(listener, allowDuplicates);
		}
		return RemoveListener(listener);
	}

	public bool RemoveListener(TDelegate listener)
	{
		bool result = false;
		for (int i = 0; i < m_count; i++)
		{
			if (m_listeners[i].Equals(listener))
			{
				RemoveAt(i);
				result = true;
				break;
			}
		}
		return result;
	}

	public bool RemoveOnce(TDelegate listener)
	{
		bool result = false;
		for (int i = 0; i < m_onceCount; i++)
		{
			if (m_listenersOnce[i].Equals(listener))
			{
				RemoveOnceAt(i);
				result = true;
				break;
			}
		}
		return result;
	}

	public void RemoveAll(bool removePersistentListeners = true, bool removeOneTimeListeners = true)
	{
		if (removePersistentListeners)
		{
			if (m_listeners != null)
			{
				Array.Clear(m_listeners, 0, m_listeners.Length);
			}
			m_count = 0;
		}
		if (removeOneTimeListeners && m_listenersOnce != null)
		{
			Array.Clear(m_listenersOnce, 0, m_listenersOnce.Length);
			m_onceCount = 0;
		}
	}

	public void CopyTo(RelayBase<TDelegate> other, bool allowDuplicates)
	{
		other.ReserveListeners(m_count);
		other.ReserveOneTimeListeners(m_onceCount);
		for (int i = 0; i < m_count; i++)
		{
			other.AddListener(m_listeners[i], allowDuplicates);
		}
		for (int j = 0; j < m_onceCount; j++)
		{
			other.AddOnce(m_listenersOnce[j], allowDuplicates);
		}
	}

	protected void RemoveAt(int i)
	{
		m_count = RemoveAt(m_listeners, m_count, i);
	}

	protected void RemoveOnceAt(int i)
	{
		m_onceCount = RemoveAt(m_listenersOnce, m_onceCount, i);
	}

	protected int RemoveAt(TDelegate[] arr, int count, int i)
	{
		count--;
		for (int j = i; j < count; j++)
		{
			arr[j] = arr[j + 1];
		}
		arr[count] = null;
		return count;
	}

	protected void StartDispatch(out TDelegate[] listenersCopy, out int totalCount)
	{
		if (m_listenersCopies == null)
		{
			totalCount = 0;
			listenersCopy = null;
			return;
		}
		m_dispatchLevel++;
		totalCount = m_count + m_onceCount;
		if (m_listenersCopies.Count < m_dispatchLevel + 1)
		{
			m_listenersCopies.Add(new TDelegate[totalCount]);
		}
		else if (m_listenersCopies[m_dispatchLevel] == null || m_listenersCopies[m_dispatchLevel].Length < totalCount)
		{
			m_listenersCopies[m_dispatchLevel] = new TDelegate[totalCount];
		}
		listenersCopy = m_listenersCopies[m_dispatchLevel];
		if (m_listenersOnce != null)
		{
			Array.Copy(m_listenersOnce, 0, listenersCopy, 0, m_onceCount);
		}
		if (m_listeners != null)
		{
			Array.Copy(m_listeners, 0, listenersCopy, m_onceCount, m_count);
		}
		RemoveAll(removePersistentListeners: false);
	}

	protected void EndDispatch(int count)
	{
		if (m_listenersCopies != null)
		{
			Array.Clear(m_listenersCopies[m_dispatchLevel], 0, count);
			m_dispatchLevel--;
		}
	}

	private bool Contains(TDelegate[] arr, int c, TDelegate d)
	{
		for (int i = 0; i < c; i++)
		{
			if (arr[i].Equals(d))
			{
				return true;
			}
		}
		return false;
	}

	private TDelegate[] Expand(TDelegate[] arr, int cap, int count)
	{
		TDelegate[] array = ((cap == 0) ? null : new TDelegate[cap]);
		for (int i = 0; i < count; i++)
		{
			array[i] = arr[i];
		}
		return array;
	}
}
