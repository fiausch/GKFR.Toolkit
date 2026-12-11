using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace Aube;

[Serializable]
public abstract class AEnum
{
	public enum Mode
	{
		CUSTOM,
		UNIQUE
	}

	public class Info
	{
		public AEnum Enum { get; private set; }

		public string Name { get; private set; }

		public Info(AEnum aenum, string name)
		{
			Enum = aenum;
			Name = name;
		}

		public override string ToString()
		{
			return $"[{Enum.GetType().Name}:{Name}({Enum.Value})]";
		}
	}

	private static Dictionary<Type, AList<Info>> s_infos = new Dictionary<Type, AList<Info>>();

	[SerializeField]
	private int m_value;

	public int Value
	{
		get
		{
			return m_value;
		}
		protected set
		{
			m_value = value;
		}
	}

	public static implicit operator int(AEnum aenum)
	{
		return aenum?.Value ?? 0;
	}

	public static IReadList<Info> GetEnums(Type enumType)
	{
		Type type = enumType;
		AList<Info> value = null;
		if (!s_infos.TryGetValue(type, out value))
		{
			value = new AList<Info>();
			while (type != null)
			{
				FieldInfo[] fields = type.GetFields(BindingFlags.DeclaredOnly | BindingFlags.Static | BindingFlags.Public);
				for (int i = 0; i < fields.Length; i++)
				{
					if (fields[i].FieldType.IsAssignableFrom(enumType))
					{
						value.Add(new Info(fields[i].GetValue(null) as AEnum, fields[i].Name));
					}
				}
				type = ((type == typeof(object)) ? null : type.BaseType);
			}
			value.Sort((Info a, Info b) => a.Enum.Value.CompareTo(b.Enum.Value));
		}
		return value;
	}

	public AEnum(int value)
	{
		m_value = value;
	}

	~AEnum()
	{
		s_infos.Clear();
	}

	protected abstract Mode GetMode();

	private bool IsInConflictWith(AEnum other)
	{
		if ((GetMode() == Mode.UNIQUE || other.GetMode() == Mode.UNIQUE) && other.Value == Value)
		{
			if (!GetType().IsAssignableFrom(other.GetType()))
			{
				return other.GetType().IsAssignableFrom(GetType());
			}
			return true;
		}
		return false;
	}
}
