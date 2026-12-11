using System;

[Serializable]
public class Tuple<T1, T2, T3, T4> : Tuple<T1, T2, T3>
{
	public T4 Item4;

	public Tuple()
		: this(default(T1), default(T2), default(T3), default(T4))
	{
	}

	public Tuple(T1 pItem1, T2 pItem2, T3 pItem3, T4 pItem4)
		: base(pItem1, pItem2, pItem3)
	{
		Item4 = pItem4;
	}
}
