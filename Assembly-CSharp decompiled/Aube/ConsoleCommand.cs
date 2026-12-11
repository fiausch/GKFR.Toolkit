using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;

namespace Aube;

public class ConsoleCommand : Singleton<ConsoleCommand>
{
	public delegate void ConsoleCommandFunction(Parameters parameters);

	public delegate AutoCompleteResult ConsoleAutoCompleteFunction(string paramValue, int paramIndex);

	public delegate void ConsoleVariableStateFunction();

	public class Parameters
	{
		private static CultureInfo s_culture = new CultureInfo("en");

		private AList<string> m_values = new AList<string>();

		public int Count => m_values.Count;

		public IReadList<string> Values => m_values;

		public Parameters(string parameters)
		{
			m_values = new AList<string>(parameters.Split(new char[1] { ' ' }, StringSplitOptions.RemoveEmptyEntries));
		}

		public bool Check(int requiredParameters = -1)
		{
			if (requiredParameters >= 0)
			{
				if (m_values.Count < requiredParameters + 1)
				{
					Singleton<ConsoleCommand>.Instance.WriteLine("Error: not enough parameters for command. Expected " + requiredParameters + " found " + (m_values.Count - 1));
					return false;
				}
				if (m_values.Count > requiredParameters + 1)
				{
					int num = m_values.Count - 1 - requiredParameters;
					Singleton<ConsoleCommand>.Instance.WriteLine($"Warning: {num} additional parameters will be dropped:");
					for (int i = m_values.Count - num; i < m_values.Count; i++)
					{
						Singleton<ConsoleCommand>.Instance.WriteLine($"\"{m_values[i]}\"");
					}
					return true;
				}
			}
			return true;
		}

		public string GetValue(int index)
		{
			return m_values[index];
		}

		public bool GetValue<T>(int index, out T value)
		{
			if (typeof(T).IsEnum)
			{
				value = default;
				if (AubePreferences.GetEnumValue(GetValue(index), ref value, ignoreCase: true))
				{
					return true;
				}
			}
			else
			{
				try
				{
					value = (T)Convert.ChangeType(GetValue(index), typeof(T), s_culture);
					return true;
				}
				catch
				{
				}
			}
			Singleton<ConsoleCommand>.Instance.WriteLine($"Error: invalid parameter (#{index})");
			value = default;
			return false;
		}
	}

	public class AutoCompleteResult : IEnumerator<string>, IEnumerator, IDisposable
	{
		private int m_lowerBound;

		private int m_upperBound;

		private int m_current;

		private IList<string> m_list;

		public string CommonBase
		{
			get
			{
				if (m_lowerBound > m_upperBound)
				{
					return string.Empty;
				}
				string text = m_list[m_lowerBound];
				string text2 = m_list[m_upperBound];
				int i = 0;
				for (int num = System.Math.Min(text.Length, text2.Length); i < num && char.ToLowerInvariant(text[i]) == char.ToLowerInvariant(text2[i]); i++)
				{
				}
				return text.Substring(0, i);
			}
		}

		public int Count => m_upperBound - m_lowerBound + 1;

		public bool IsValid => m_upperBound - m_lowerBound >= 0;

		public string Current => m_list[m_current];

		object IEnumerator.Current => m_list[m_current];

		public AutoCompleteResult()
		{
			m_lowerBound = 0;
			m_upperBound = -1;
			m_current = -1;
			m_list = null;
		}

		public AutoCompleteResult(IList<string> list, int lowerBound = 0, int upperBound = int.MaxValue)
		{
			m_lowerBound = lowerBound;
			m_upperBound = ((upperBound < list.Count) ? upperBound : (list.Count - 1));
			m_current = -1;
			m_list = list;
		}

		public bool MoveTo(string key)
		{
			for (int i = m_lowerBound; i <= m_upperBound; i++)
			{
				if (string.Equals(m_list[i], key, StringComparison.OrdinalIgnoreCase))
				{
					m_current = i;
					return true;
				}
			}
			return false;
		}

		public bool MoveNext()
		{
			if (m_current == -1)
			{
				m_current = m_lowerBound;
			}
			else if (m_current <= m_upperBound)
			{
				m_current++;
			}
			return m_current <= m_upperBound;
		}

		public void Reset()
		{
			m_current = -1;
		}

		public void Dispose()
		{
			m_list = null;
		}
	}

	public class StaticCommand
	{
		public StaticCommand(string name, ConsoleCommandFunction callback, string desc, string exampleUsage)
		{
		}
	}

	public bool ConsoleIsDisplayed => false;

	public bool CreateVariable<T>(string name, T initialValue, string description = "", ConsoleCommandFunction callback = null)
	{
		return true;
	}

	public void DestroyVariable(string name)
	{
	}

	public void ExecuteLine(string inputLine)
	{
	}

	public T GetVariable<T>(string name, T defaultValue)
	{
		return defaultValue;
	}

	public void SetVariable<T>(string name, T value)
	{
	}

	public void WriteLine(string message)
	{
	}

	public void RegisterCommand(string name, ConsoleCommandFunction callback, string helpDescription = "(no description)", string exampleUsage = "", bool register = true)
	{
	}

	public void RegisterCommand(string name, ConsoleCommandFunction callback, ConsoleAutoCompleteFunction autocomplete, string helpDescription = "(no description)", string exampleUsage = "", bool register = true)
	{
	}

	public bool RegisterVariableCommandListener<T>(string name, ConsoleCommandFunction callback, bool register)
	{
		return false;
	}

	public bool RegisterVariableStateListener<T>(string name, ConsoleVariableStateFunction callback, bool register)
	{
		return false;
	}

	public void RemoveCommandIfExists(string name)
	{
	}
}
