using System;
using Aube.Relays;

namespace Aube;

public class StateEventManager<T> where T : struct, IComparable
{
	private T m_currentEvent;

	private int m_currentIndex = -1;

	private Relay<T>[] m_relays;

	public T CurrentEvent
	{
		get
		{
			return m_currentEvent;
		}
		set
		{
			m_currentEvent = value;
			m_currentIndex = ConvertToEnumIndex(m_currentEvent);
			m_relays[m_currentIndex].Dispatch(m_currentEvent);
		}
	}

	public StateEventManager(T currentEvent)
	{
		m_relays = new Relay<T>[Enum.GetValues(typeof(T)).Length];
		for (int i = 0; i < m_relays.Length; i++)
		{
			m_relays[i] = new Relay<T>(0, 10);
		}
		CurrentEvent = currentEvent;
	}

	public bool RegisterOnStateEvent(T eventToListen, Action<T> callback, bool register)
	{
		int num = ConvertToEnumIndex(eventToListen);
		if (register)
		{
			if (m_currentIndex >= num)
			{
				callback?.Invoke(eventToListen);
				return false;
			}
			m_relays[num].AddOnce(callback);
			return true;
		}
		m_relays[num].RemoveOnce(callback);
		return true;
	}

	private int ConvertToEnumIndex(T evt)
	{
		return Convert.ToInt32(evt);
	}
}
