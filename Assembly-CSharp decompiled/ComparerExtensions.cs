using System.Collections.Generic;
using Aube;

public static class ComparerExtensions
{
	public static IComparer<T> Reverse<T>(this IComparer<T> comparer)
	{
		return new ComparerReverser<T>(comparer);
	}
}
