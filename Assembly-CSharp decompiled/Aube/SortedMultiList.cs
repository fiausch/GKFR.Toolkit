using System.Collections;
using System.Collections.Generic;

namespace Aube;

public class SortedMultiList<t_Key, t_Value> : ICollection<KeyValuePair<t_Key, t_Value>>, IEnumerable<KeyValuePair<t_Key, t_Value>>, IEnumerable
{
	public enum Policy
	{
		First,
		Last
	}

	private static Policy DefaultInsertPolicy = Policy.Last;

	private readonly IComparer<t_Key> m_comparer;

	private readonly Policy m_insertPolicy;

	private List<KeyValuePair<t_Key, t_Value>> m_internalStructure;

	public int Count => m_internalStructure.Count;

	public bool IsReadOnly => false;

	public virtual KeyValuePair<t_Key, t_Value> this[int index] => m_internalStructure[index];

	public SortedMultiList()
		: this(DefaultInsertPolicy, (IComparer<t_Key>)Comparer<t_Key>.Default, 0)
	{
	}

	public SortedMultiList(Policy policy)
		: this(policy, (IComparer<t_Key>)Comparer<t_Key>.Default, 0)
	{
	}

	public SortedMultiList(IComparer<t_Key> comparer)
		: this(DefaultInsertPolicy, comparer, 0)
	{
	}

	public SortedMultiList(Policy policy, IComparer<t_Key> comparer)
		: this(DefaultInsertPolicy, comparer, 0)
	{
	}

	public SortedMultiList(int capacity)
		: this(DefaultInsertPolicy, (IComparer<t_Key>)Comparer<t_Key>.Default, capacity)
	{
	}

	public SortedMultiList(Policy policy, int capacity)
		: this(DefaultInsertPolicy, (IComparer<t_Key>)Comparer<t_Key>.Default, capacity)
	{
	}

	public SortedMultiList(IComparer<t_Key> comparer, int capacity)
		: this(DefaultInsertPolicy, comparer, capacity)
	{
	}

	public SortedMultiList(Policy policy, IComparer<t_Key> comparer, int capacity)
	{
		m_internalStructure = new List<KeyValuePair<t_Key, t_Value>>(capacity);
		m_insertPolicy = policy;
		m_comparer = comparer;
	}

	public virtual void Add(KeyValuePair<t_Key, t_Value> kvp)
	{
		int index = FindIndex(kvp.Key);
		m_internalStructure.Insert(index, kvp);
	}

	public void Clear()
	{
		m_internalStructure.Clear();
	}

	public virtual bool Contains(KeyValuePair<t_Key, t_Value> kvp)
	{
		int num = FindIndex(kvp.Key, Policy.First);
		bool flag = false;
		while (!flag && num < m_internalStructure.Count && m_comparer.Compare(kvp.Key, m_internalStructure[num].Key) == 0)
		{
			if (Comparer<t_Value>.Default.Compare(kvp.Value, m_internalStructure[num].Value) == 0)
			{
				flag = true;
			}
			else
			{
				num++;
			}
		}
		return flag;
	}

	public virtual void CopyTo(KeyValuePair<t_Key, t_Value>[] array, int arrayIndex)
	{
	}

	public virtual IEnumerator<KeyValuePair<t_Key, t_Value>> GetEnumerator()
	{
		return new SortedMultiListEnumerator<t_Key, t_Value>(this);
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return new SortedMultiListEnumerator<t_Key, t_Value>(this);
	}

	public void Insert(t_Key key, t_Value value)
	{
		Add(new KeyValuePair<t_Key, t_Value>(key, value));
	}

	public virtual bool Remove(KeyValuePair<t_Key, t_Value> kvp)
	{
		return Remove(kvp.Key, kvp.Value);
	}

	public bool Remove(t_Key key, t_Value value)
	{
		int num = FindIndex(key, Policy.First);
		bool flag = false;
		while (!flag && num < m_internalStructure.Count && m_comparer.Compare(key, m_internalStructure[num].Key) == 0)
		{
			if (Comparer<t_Value>.Default.Compare(value, m_internalStructure[num].Value) == 0)
			{
				m_internalStructure.RemoveAt(num);
				flag = true;
			}
			else
			{
				num++;
			}
		}
		return flag;
	}

	public void RemoveAt(int index)
	{
		m_internalStructure.RemoveAt(index);
	}

	private int FindIndex(t_Key key)
	{
		return FindIndex(key, m_insertPolicy);
	}

	private int FindIndex(t_Key key, Policy policy)
	{
		int num = 0;
		int num2 = Count;
		while (num < num2)
		{
			int num3 = (num + num2) / 2;
			int num4 = m_comparer.Compare(key, m_internalStructure[num3].Key);
			if (num4 == 0)
			{
				switch (policy)
				{
				case Policy.First:
					num2 = num3;
					break;
				case Policy.Last:
					num = num3 + 1;
					break;
				default:
					return -1;
				}
			}
			else if (num4 < 0)
			{
				num2 = num3;
			}
			else
			{
				num = num3 + 1;
			}
		}
		return num;
	}
}
