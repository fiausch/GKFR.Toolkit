using System;

[Serializable]
public class Tuple<T1, T2, T3> : Tuple<T1, T2>
{
	public T3 Item3;

	public Tuple()
		: this(default(T1), default(T2), default(T3))
	{
	}

	public Tuple(T1 pItem1, T2 pItem2, T3 pItem3)
		: base(pItem1, pItem2)
	{
		Item3 = pItem3;
	}
}
