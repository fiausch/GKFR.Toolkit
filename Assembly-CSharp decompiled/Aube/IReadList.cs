using System.Collections.Generic;

namespace Aube;

public interface IReadList<T>
{
	int Count { get; }

	T this[int index] { get; }

	bool Contains(T value);

	void CopyTo(T[] array, int index);

	int IndexOf(T value);

	int LastIndexOf(T value);

	T FirstOrDefault();

	List<T>.Enumerator GetEnumerator();
}
