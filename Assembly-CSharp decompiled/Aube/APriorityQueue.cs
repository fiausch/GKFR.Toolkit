using System;
using System.Collections.Generic;

namespace Aube;

public class APriorityQueue<T> where T : IComparable<T>
{
	private List<T> m_data;

	public int Count => m_data.Count;

	public int Capacity => m_data.Capacity;

	public APriorityQueue(int capacity)
	{
		m_data = new List<T>(capacity);
	}

	public void Clear()
	{
		m_data.Clear();
	}

	public void Enqueue(T item)
	{
		m_data.Add(item);
		int num = m_data.Count - 1;
		while (num > 0)
		{
			int num2 = (num - 1) / 2;
			if (m_data[num].CompareTo(m_data[num2]) < 0)
			{
				T value = m_data[num];
				m_data[num] = m_data[num2];
				m_data[num2] = value;
				num = num2;
				continue;
			}
			break;
		}
	}

	public T Dequeue()
	{
		int num = m_data.Count - 1;
		T result = m_data[0];
		m_data[0] = m_data[num];
		m_data.RemoveAt(num);
		num--;
		int num2 = 0;
		while (true)
		{
			int num3 = num2 * 2 + 1;
			if (num3 > num)
			{
				break;
			}
			int num4 = num3 + 1;
			if (num4 <= num && m_data[num4].CompareTo(m_data[num3]) < 0)
			{
				num3 = num4;
			}
			if (m_data[num2].CompareTo(m_data[num3]) <= 0)
			{
				break;
			}
			T value = m_data[num2];
			m_data[num2] = m_data[num3];
			m_data[num3] = value;
			num2 = num3;
		}
		return result;
	}

	public T Peek()
	{
		return m_data[0];
	}

	public override string ToString()
	{
		string text = "";
		for (int i = 0; i < m_data.Count; i++)
		{
			text = text + m_data[i].ToString() + " ";
		}
		return text + "count = " + m_data.Count;
	}

	public bool IsConsistent()
	{
		if (m_data.Count == 0)
		{
			return true;
		}
		int num = m_data.Count - 1;
		for (int i = 0; i < m_data.Count; i++)
		{
			int num2 = 2 * i + 1;
			int num3 = 2 * i + 2;
			if (num2 <= num && m_data[i].CompareTo(m_data[num2]) > 0)
			{
				return false;
			}
			if (num3 <= num && m_data[i].CompareTo(m_data[num3]) > 0)
			{
				return false;
			}
		}
		return true;
	}
}
