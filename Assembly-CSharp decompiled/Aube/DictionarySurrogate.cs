using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Aube;

public abstract class DictionarySurrogate<DIC, KEY, VAL> : ISerializationSurrogate where DIC : Dictionary<KEY, VAL>
{
	protected const string KEYS = "Keys";

	protected const string VALUES = "Values";

	public virtual void GetObjectData(object obj, SerializationInfo info, StreamingContext context)
	{
		DIC dictionary = obj as DIC;
		info.AddValue("Keys", GetKeys(dictionary));
		info.AddValue("Values", GetValues(dictionary));
	}

	public virtual object SetObjectData(object obj, SerializationInfo info, StreamingContext context, ISurrogateSelector selector)
	{
		KEY[] keys = GetKeys(info);
		VAL[] values = GetValues(info);
		DIC val = CreateDictionary(keys.Length);
		for (int i = 0; i < keys.Length; i++)
		{
			val.Add(keys[i], values[i]);
		}
		return val;
	}

	protected abstract DIC CreateDictionary(int capacity);

	protected virtual object GetKeys(DIC dictionary)
	{
		KEY[] array = new KEY[dictionary.Keys.Count];
		int num = 0;
		foreach (KEY key in dictionary.Keys)
		{
			array[num++] = key;
		}
		return array;
	}

	protected virtual KEY[] GetKeys(SerializationInfo info)
	{
		return info.GetValue("Keys", typeof(KEY[])) as KEY[];
	}

	protected virtual object GetValues(DIC dictionary)
	{
		VAL[] array = new VAL[dictionary.Values.Count];
		int num = 0;
		foreach (VAL value in dictionary.Values)
		{
			array[num++] = value;
		}
		return array;
	}

	protected virtual VAL[] GetValues(SerializationInfo info)
	{
		return info.GetValue("Values", typeof(VAL[])) as VAL[];
	}
}
