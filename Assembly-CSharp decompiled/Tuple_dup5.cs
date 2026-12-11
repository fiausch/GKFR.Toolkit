using System;

[Serializable]
public class Tuple<T1, T2, T3, T4, T5> : Tuple<T1, T2, T3, T4>
{
	public T5 Item5;

	public Tuple()
		: this(default(T1), default(T2), default(T3), default(T4), default(T5))
	{
	}

	public Tuple(T1 pItem1, T2 pItem2, T3 pItem3, T4 pItem4, T5 pItem5)
		: base(pItem1, pItem2, pItem3, pItem4)
	{
		Item5 = pItem5;
	}
}
