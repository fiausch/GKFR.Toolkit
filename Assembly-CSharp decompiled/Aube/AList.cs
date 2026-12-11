using System;
using System.Collections.Generic;

namespace Aube;

[Serializable]
public class AList<T> : List<T>, IReadList<T>, PoolManager.IObject
{
	private static IReadList<T> ms_empty = new AList<T>();

	public static IReadList<T> Empty => ms_empty;

	public AList()
	{
	}

	public AList(IReadList<T> collection)
		: base(collection.Count)
	{
		foreach (T item in collection)
		{
			Add(item);
		}
	}

	public AList(AList<T> collection)
		: base(collection.Count)
	{
		foreach (T item in collection)
		{
			Add(item);
		}
	}

	public AList(IEnumerable<T> collection)
		: base(collection)
	{
	}

	public AList(int capacity)
		: base(capacity)
	{
	}

	public void AddRange(List<T> list)
	{
		if (Capacity < Count + list.Count)
		{
			Capacity = Count + list.Count;
		}
		foreach (T item in list)
		{
			Add(item);
		}
	}

	public T FirstOrDefault()
	{
		if (Count <= 0)
		{
			return default;
		}
		return base[0];
	}

	public void Reset()
	{
		Clear();
	}

	public void Release()
	{
		PoolManager.Release(this);
	}

	int IReadList<T>.LastIndexOf(T value)
	{
		return LastIndexOf(value);
	}

	Enumerator IReadList<T>.GetEnumerator()
	{
		return GetEnumerator();
	}
}
