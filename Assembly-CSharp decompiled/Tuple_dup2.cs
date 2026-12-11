using System;

[Serializable]
public class Tuple<T1, T2> : Tuple<T1>
{
	public T2 Item2;

	public Tuple()
		: this(default(T1), default(T2))
	{
	}

	public Tuple(T1 pItem1, T2 pItem2)
		: base(pItem1)
	{
		Item2 = pItem2;
	}
}
