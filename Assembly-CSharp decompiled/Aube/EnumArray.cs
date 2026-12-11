using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using UnityEngine;

namespace Aube;

[Serializable]
public class EnumArray<ENUM, CLASS> : EnumArrayBase where ENUM : struct, IConvertible
{
	[SerializeField]
	private CLASS[] m_internalArray;

	[SerializeField]
	private string[] m_names;

	private Dictionary<ENUM, int> m_keyValue = new Dictionary<ENUM, int>();

	public int Length => m_internalArray.Length;

	public CLASS[] RawArray => m_internalArray;

	public CLASS this[int a_index]
	{
		get
		{
			return m_internalArray[a_index];
		}
		set
		{
			m_internalArray[a_index] = value;
		}
	}

	public CLASS this[uint a_index]
	{
		get
		{
			return this[(int)a_index];
		}
		set
		{
			this[(int)a_index] = value;
		}
	}

	public CLASS this[ENUM a_enum]
	{
		get
		{
			return this[ConvertEnumToIndex(a_enum)];
		}
		set
		{
			this[ConvertEnumToIndex(a_enum)] = value;
		}
	}

	public EnumArray()
	{
		m_internalArray = new CLASS[Enum.GetValues(typeof(ENUM)).Length];
	}

	public EnumArray(Dictionary<ENUM, CLASS> source)
		: this()
	{
		foreach (KeyValuePair<ENUM, CLASS> item in source)
		{
			this[ConvertEnumToIndex(item.Key)] = item.Value;
		}
	}

	public virtual void OnAfterDeserialize()
	{
	}

	public virtual void OnBeforeSerialize()
	{
	}

	protected virtual int ConvertEnumToIndex(ENUM a_enum)
	{
		if (!m_keyValue.TryGetValue(a_enum, out var value))
		{
			value = Convert.ToInt32(a_enum);
			m_keyValue.Add(a_enum, value);
		}
		return value;
	}

	[Conditional("UNITY_EDITOR")]
	private void CheckEnum()
	{
	}

	private bool IsValidEnum()
	{
		ENUM[] array = Enum.GetValues(typeof(ENUM)) as ENUM[];
		return array.Length == array.Distinct().Count();
	}
}
