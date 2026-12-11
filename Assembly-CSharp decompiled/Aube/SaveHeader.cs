using System;
using UnityEngine;

namespace Aube;

[Serializable]
public class SaveHeader
{
	[Serializable]
	public class Flag : AEnum
	{
		public static readonly Flag COMPRESSED = new Flag(1);

		public Flag(int value)
			: base(value)
		{
		}

		protected override Mode GetMode()
		{
			return Mode.UNIQUE;
		}
	}

	[Serializable]
	public struct Flags
	{
		[SerializeField]
		private int m_flags;

		public bool HasFlag(Flag flag)
		{
			return (m_flags & flag.Value) != 0;
		}

		public void SetFlag(Flag flag, bool value)
		{
			m_flags = (value ? (m_flags | flag.Value) : (m_flags & ~flag.Value));
		}

		public void Clear()
		{
			m_flags = 0;
		}
	}

	[Serializable]
	public class GameVersion
	{
		[SerializeField]
		private string m_string;

		[NonSerialized]
		private Version m_value;

		public string String
		{
			get
			{
				return m_string;
			}
			set
			{
				m_string = value;
				m_value = null;
			}
		}

		public Version Value
		{
			get
			{
				return m_value ?? (m_value = new Version(m_string));
			}
			set
			{
				m_value = value;
				m_string = ((m_value != null) ? m_value.ToString() : null);
			}
		}
	}

	[SerializeField]
	protected DateTime m_date;

	[SerializeField]
	protected string m_name;

	[SerializeField]
	protected GameVersion m_version = new GameVersion();

	[SerializeField]
	protected Flags m_flags;

	public DateTime Date => m_date;

	public string Name => m_name;

	public Version Version => m_version.Value;

	public SaveHeader(string name)
	{
		m_name = name;
	}

	public bool HasFlag(Flag flag)
	{
		return m_flags.HasFlag(flag);
	}

	public virtual void Update(SaveContainer container, Flags flags)
	{
		m_date = DateTime.Now;
		m_version.Value = container.CurrentVersion;
		m_flags = flags;
	}

	public virtual void Clear()
	{
		m_date = default;
		m_name = null;
		m_version.Value = null;
		m_flags.Clear();
	}
}
