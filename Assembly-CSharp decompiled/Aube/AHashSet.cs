using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Aube;

[Serializable]
public class AHashSet<T> : HashSet<T>, IReadHashSet<T>, PoolManager.IObject
{
	private static IReadHashSet<T> ms_empty = new AHashSet<T>();

	public static IReadHashSet<T> Empty => ms_empty;

	public AHashSet()
	{
	}

	public AHashSet(IReadHashSet<T> collection)
	{
		UnionWith(collection);
	}

	public AHashSet(IEqualityComparer<T> comparer)
		: base(comparer)
	{
	}

	public AHashSet(IEnumerable<T> collection)
		: base(collection)
	{
	}

	public AHashSet(IEnumerable<T> collection, IEqualityComparer<T> comparer)
		: base(collection, comparer)
	{
	}

	public T Find<T2>(Func<T, T2, bool> comparer, T2 valueToCompare)
	{
		using (Enumerator enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				T current = enumerator.Current;
				if (comparer(current, valueToCompare))
				{
					return current;
				}
			}
		}
		return default;
	}

	public T Peek()
	{
		Enumerator enumerator = GetEnumerator();
		if (enumerator.MoveNext())
		{
			return enumerator.Current;
		}
		return default;
	}

	public void UnionWith(IReadHashSet<T> collection)
	{
		foreach (T item in collection)
		{
			Add(item);
		}
	}

	public void Reset()
	{
		Clear();
	}

	public void Release()
	{
		PoolManager.Release(this);
	}

	protected AHashSet(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}

	Enumerator IReadHashSet<T>.GetEnumerator()
	{
		return GetEnumerator();
	}
}
