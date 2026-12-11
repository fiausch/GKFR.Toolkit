using System;
using System.Collections.Generic;
using Aube;

public static class ListExtensions
{
	public static void AddRange<T>(this List<T> list, IReadList<T> listToAdd)
	{
		if (list.Capacity < list.Count + listToAdd.Count)
		{
			list.Capacity = list.Count + listToAdd.Count;
		}
		foreach (T item in listToAdd)
		{
			list.Add(item);
		}
	}

	public static void Resize<T>(this List<T> list, int size, T element = default(T))
	{
		int count = list.Count;
		if (size < count)
		{
			list.RemoveRange(size, count - size);
		}
		else if (size > count)
		{
			if (size > list.Capacity)
			{
				list.Capacity = size;
			}
			int i = 0;
			for (int num = size - count; i < num; i++)
			{
				list.Add(element);
			}
		}
	}

	public static bool IsEqualTo<T>(this List<T> first, List<T> second, IEqualityComparer<T> comparer)
	{
		if (comparer == null)
		{
			comparer = EqualityComparer<T>.Default;
		}
		int count = first.Count;
		if (count != second.Count)
		{
			return false;
		}
		for (int i = 0; i < count; i++)
		{
			if (!comparer.Equals(first[i], second[i]))
			{
				return false;
			}
		}
		return true;
	}

	public static T Find<T, T2>(this List<T> list, Func<T, T2, bool> comparer, T2 valueToFind)
	{
		foreach (T item in list)
		{
			if (comparer(item, valueToFind))
			{
				return item;
			}
		}
		return default;
	}
}
