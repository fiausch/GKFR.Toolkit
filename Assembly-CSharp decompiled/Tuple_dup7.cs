using System;

[Serializable]
public class Tuple<T1, T2, T3, T4, T5, T6, T7> : Tuple<T1, T2, T3, T4, T5, T6>
{
	public T7 Item7;

	public Tuple()
		: this(default(T1), default(T2), default(T3), default(T4), default(T5), default(T6), default(T7))
	{
	}

	public Tuple(T1 pItem1, T2 pItem2, T3 pItem3, T4 pItem4, T5 pItem5, T6 pItem6, T7 pItem7)
		: base(pItem1, pItem2, pItem3, pItem4, pItem5, pItem6)
	{
		Item7 = pItem7;
	}
}
