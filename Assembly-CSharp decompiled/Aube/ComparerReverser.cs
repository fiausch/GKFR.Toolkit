using System.Collections.Generic;

namespace Aube;

public class ComparerReverser<T> : IComparer<T>
{
	private readonly IComparer<T> m_wrappedComparer;

	public ComparerReverser(IComparer<T> comparer)
	{
		m_wrappedComparer = comparer;
	}

	public int Compare(T operand1, T operand2)
	{
		return m_wrappedComparer.Compare(operand2, operand1);
	}
}
