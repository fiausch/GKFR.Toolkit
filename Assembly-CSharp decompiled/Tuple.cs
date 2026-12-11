using System;

[Serializable]
public class Tuple<T1>
{
	public T1 Item1;

	public Tuple()
		: this(default(T1))
	{
	}

	public Tuple(T1 pItem1)
	{
		Item1 = pItem1;
	}
}
