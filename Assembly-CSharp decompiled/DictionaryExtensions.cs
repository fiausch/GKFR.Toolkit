using System.Collections.Generic;

public static class DictionaryExtensions
{
	public static KeyValuePair<KEY, VAL> Peek<KEY, VAL>(this Dictionary<KEY, VAL> dictionary)
	{
		if (dictionary.Count > 0)
		{
			Dictionary<KEY, VAL>.Enumerator enumerator = dictionary.GetEnumerator();
			if (enumerator.MoveNext())
			{
				return enumerator.Current;
			}
		}
		return default;
	}

	public static VAL Peek<KEY, VAL>(this Dictionary<KEY, VAL>.ValueCollection values)
	{
		if (values.Count > 0)
		{
			Dictionary<KEY, VAL>.ValueCollection.Enumerator enumerator = values.GetEnumerator();
			if (enumerator.MoveNext())
			{
				return enumerator.Current;
			}
		}
		return default;
	}

	public static KEY Peek<KEY, VAL>(this Dictionary<KEY, VAL>.KeyCollection keys)
	{
		if (keys.Count > 0)
		{
			Dictionary<KEY, VAL>.KeyCollection.Enumerator enumerator = keys.GetEnumerator();
			if (enumerator.MoveNext())
			{
				return enumerator.Current;
			}
		}
		return default;
	}
}
