using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Runtime.Serialization;

namespace Aube;

public class SaveFormatter : ISaveFormatter
{
	private static Dictionary<Type, ISerializationSurrogate> ms_surrogates;

	private IFormatter m_formatter;

	private Stream m_stream;

	public SerializationBinder Binder
	{
		get
		{
			return m_formatter.Binder;
		}
		set
		{
			m_formatter.Binder = value;
		}
	}

	public StreamingContext Context
	{
		get
		{
			return m_formatter.Context;
		}
		set
		{
			m_formatter.Context = value;
		}
	}

	public ISurrogateSelector SurrogateSelector
	{
		get
		{
			return m_formatter.SurrogateSelector;
		}
		set
		{
			m_formatter.SurrogateSelector = value;
		}
	}

	public Stream Stream
	{
		get
		{
			return m_stream;
		}
		set
		{
			m_stream = value;
		}
	}

	public SaveFormatter(IFormatter formatter, Stream stream = null)
	{
		Stream = stream;
		m_formatter = formatter;
		Dictionary<Type, ISerializationSurrogate> surrogates = GetSurrogates();
		if (surrogates == null)
		{
			return;
		}
		SurrogateSelector surrogateSelector = new SurrogateSelector();
		foreach (KeyValuePair<Type, ISerializationSurrogate> item in surrogates)
		{
			surrogateSelector.AddSurrogate(item.Key, new StreamingContext(StreamingContextStates.All), item.Value);
		}
		m_formatter.SurrogateSelector = surrogateSelector;
	}

	public T Deserialize<T>()
	{
		return (T)m_formatter.Deserialize(m_stream);
	}

	public void Serialize(object graph)
	{
		m_formatter.Serialize(m_stream, graph);
	}

	private static Dictionary<Type, ISerializationSurrogate> GetSurrogates()
	{
		if (ms_surrogates == null)
		{
			ms_surrogates = new Dictionary<Type, ISerializationSurrogate>();
			Type[] types = Assembly.GetExecutingAssembly().GetTypes();
			for (int i = 0; i < types.Length; i++)
			{
				ASurrogateAttribute[] array = types[i].GetCustomAttributes(typeof(ASurrogateAttribute), inherit: true) as ASurrogateAttribute[];
				for (int j = 0; j < array.Length; j++)
				{
					ms_surrogates.Add(array[j].TargetType, Activator.CreateInstance(array[j].SurrogateType) as ISerializationSurrogate);
				}
			}
		}
		return ms_surrogates;
	}
}
