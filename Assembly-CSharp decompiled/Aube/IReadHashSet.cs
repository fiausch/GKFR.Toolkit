using System;
using System.Collections.Generic;

namespace Aube;

public interface IReadHashSet<T>
{
	int Count { get; }

	bool Contains(T value);

	void CopyTo(T[] array, int index);

	T Find<T2>(Func<T, T2, bool> comparer, T2 valueToCompare);

	HashSet<T>.Enumerator GetEnumerator();

	T Peek();
}
