using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using UnityEngine;

namespace Aube;

public class AubeQualitySettings : ScriptableObject, ISerializationCallbackReceiver
{
	public delegate void ChangeFunction(IQualitySetting setting);

	public interface IQualitySetting
	{
		string Name { get; }

		string Group { get; }

		string Key { get; }

		string StringValue { get; }

		void CreateConsoleVariable(string prefix);

		void DestroyConsoleVariable();

		IQualitySettingValue DeserializeValue(string value);
	}

	public class QualitySetting<T> : IQualitySetting
	{
		protected T m_value;

		protected T m_default;

		protected ChangeFunction m_changeCallback;

		public string Name { get; private set; }

		public string Group { get; private set; }

		public string Key
		{
			get
			{
				if (!string.IsNullOrEmpty(Group))
				{
					return Group + "." + Name;
				}
				return Name;
			}
		}

		public T Value
		{
			get
			{
				return m_value;
			}
			set
			{
				SetValue(value, force: false);
			}
		}

		public string StringValue
		{
			get
			{
				try
				{
					if (typeof(T).IsEnum)
					{
						return m_value.ToString();
					}
					return (string)Convert.ChangeType(m_value, typeof(string), CultureInfo.InvariantCulture);
				}
				catch
				{
					return string.Empty;
				}
			}
		}

		protected string ConsoleVariableName { get; set; }

		public void SetValue(T value, bool force)
		{
			if (force || !EqualityComparer<T>.Default.Equals(m_value, value))
			{
				m_value = value;
				m_changeCallback?.Invoke(this);
				if (ConsoleVariableName != null)
				{
					Singleton<ConsoleCommand>.Instance.SetVariable(ConsoleVariableName, m_value);
				}
			}
		}

		public QualitySetting(string group, string name, T defaultValue, ChangeFunction callback = null)
		{
			Name = name;
			Group = group ?? string.Empty;
			m_value = defaultValue;
			m_default = defaultValue;
			m_changeCallback = callback;
		}

		public void RegisterChangeCallBack(ChangeFunction callback, bool register)
		{
			DelegateExtensions.Register(ref m_changeCallback, callback, register);
		}

		public void CreateConsoleVariable(string prefix)
		{
			if (ConsoleVariableName != null)
			{
				DestroyConsoleVariable();
			}
			ConsoleVariableName = ((prefix != null) ? (prefix + Key) : Key);
			Singleton<ConsoleCommand>.Instance.CreateVariable(ConsoleVariableName, m_value, "", OnConsoleVariableCommand);
		}

		public void DestroyConsoleVariable()
		{
			Singleton<ConsoleCommand>.Instance?.DestroyVariable(ConsoleVariableName);
			ConsoleVariableName = null;
		}

		public IQualitySettingValue DeserializeValue(string value)
		{
			return new QualitySettingValue<T>
			{
				Key = Key,
				Value = FromString(value, m_default)
			};
		}

		public static T FromString(string value, T fallback = default(T))
		{
			try
			{
				if (typeof(T).IsEnum)
				{
					return (T)Enum.Parse(typeof(T), value, ignoreCase: true);
				}
				return (T)Convert.ChangeType(value, typeof(T), CultureInfo.InvariantCulture);
			}
			catch
			{
				return fallback;
			}
		}

		public static string ToString(T value)
		{
			try
			{
				if (typeof(T).IsEnum)
				{
					return value.ToString();
				}
				return (string)Convert.ChangeType(value, typeof(string), CultureInfo.InvariantCulture);
			}
			catch
			{
				return string.Empty;
			}
		}

		private void OnConsoleVariableCommand(ConsoleCommand.Parameters parameters)
		{
			T variable = Singleton<ConsoleCommand>.Instance.GetVariable(ConsoleVariableName, m_value);
			if (!EqualityComparer<T>.Default.Equals(m_value, variable))
			{
				m_value = variable;
				m_changeCallback?.Invoke(this);
			}
		}
	}

	[Serializable]
	public abstract class IQualitySettingValue
	{
		[SerializeField]
		public string Key;

		public abstract string StringValue { get; }

		public abstract void ApplyTo(IQualitySetting setting, bool force);
	}

	[Serializable]
	public class QualitySettingValue<T> : IQualitySettingValue
	{
		[SerializeField]
		public T Value;

		public override string StringValue
		{
			get
			{
				try
				{
					if (typeof(T).IsEnum)
					{
						return Value.ToString();
					}
					return (string)Convert.ChangeType(Value, typeof(string), CultureInfo.InvariantCulture);
				}
				catch
				{
					return string.Empty;
				}
			}
		}

		public override void ApplyTo(IQualitySetting setting, bool force)
		{
			(setting as QualitySetting<T>).SetValue(Value, force);
		}
	}

	[Serializable]
	public class QualitySettingStorage
	{
		[SerializeField]
		public string Key;

		[SerializeField]
		public string Value;
	}

	[Serializable]
	public class QualityLevel : ISerializationCallbackReceiver
	{
		[SerializeField]
		public string Name;

		private List<IQualitySettingValue> m_RuntimeValues = new List<IQualitySettingValue>();

		[SerializeField]
		private List<QualitySettingStorage> m_Values = new List<QualitySettingStorage>();

		private Dictionary<string, IQualitySetting> m_SettingsDict;

		public List<IQualitySettingValue> Values => m_RuntimeValues;

		public void SetSettingsDict(Dictionary<string, IQualitySetting> settingsDict)
		{
			if (settingsDict != m_SettingsDict)
			{
				m_SettingsDict = settingsDict;
				OnAfterDeserialize();
			}
		}

		public void OnBeforeSerialize()
		{
			m_Values.Clear();
			foreach (IQualitySettingValue runtimeValue in m_RuntimeValues)
			{
				m_Values.Add(new QualitySettingStorage
				{
					Key = runtimeValue.Key,
					Value = runtimeValue.StringValue
				});
			}
		}

		public void OnAfterDeserialize()
		{
			if (m_SettingsDict == null)
			{
				return;
			}
			m_RuntimeValues = new List<IQualitySettingValue>(m_Values.Count);
			foreach (QualitySettingStorage value2 in m_Values)
			{
				if (m_SettingsDict.TryGetValue(value2.Key, out var value))
				{
					m_RuntimeValues.Add(value.DeserializeValue(value2.Value));
				}
			}
		}
	}

	[SerializeField]
	private List<QualityLevel> m_QualityLevels = new List<QualityLevel>();

	private int m_qualityLevel = -1;

	private List<IQualitySetting> m_settingsList;

	private Dictionary<string, IQualitySetting> m_settingsDict;

	public List<QualityLevel> QualityLevels => m_QualityLevels;

	public int GetQualityLevel()
	{
		return m_qualityLevel;
	}

	public int GetQualityLevelByName(string name)
	{
		for (int i = 0; i < m_QualityLevels.Count; i++)
		{
			if (string.Equals(name, m_QualityLevels[i].Name, StringComparison.OrdinalIgnoreCase))
			{
				return i;
			}
		}
		return -1;
	}

	public void SetQualityLevel(int level, bool force = false)
	{
		if ((force || level != m_qualityLevel) && level >= 0 && level < m_QualityLevels.Count)
		{
			if (m_qualityLevel == -1)
			{
				force = true;
			}
			m_qualityLevel = level;
			ApplyQualityLevel(force);
		}
	}

	public void ApplyQualityLevel(bool force)
	{
		if (m_qualityLevel < 0 || m_qualityLevel >= m_QualityLevels.Count)
		{
			return;
		}
		Dictionary<string, IQualitySetting> settingsDict = GetSettingsDict();
		QualityLevel qualityLevel = m_QualityLevels[m_qualityLevel];
		qualityLevel.SetSettingsDict(GetSettingsDict());
		foreach (IQualitySettingValue value2 in qualityLevel.Values)
		{
			if (settingsDict.TryGetValue(value2.Key, out var value))
			{
				value2.ApplyTo(value, force);
			}
		}
	}

	public void OnBeforeSerialize()
	{
	}

	public void OnAfterDeserialize()
	{
		Dictionary<string, IQualitySetting> settingsDict = GetSettingsDict();
		foreach (QualityLevel qualityLevel in m_QualityLevels)
		{
			qualityLevel.SetSettingsDict(settingsDict);
		}
	}

	public List<IQualitySetting> GetSettings()
	{
		if (m_settingsList == null)
		{
			m_settingsList = new List<IQualitySetting>();
			FieldInfo[] fields = ((object)this).GetType().GetFields(BindingFlags.Static | BindingFlags.Public);
			for (int i = 0; i < fields.Length; i++)
			{
				if (fields[i].GetValue(null) is IQualitySetting item)
				{
					m_settingsList.Add(item);
				}
			}
			m_settingsList.Sort((IQualitySetting a, IQualitySetting b) =>
			{
				int num = string.Compare(a.Group, b.Group, StringComparison.OrdinalIgnoreCase);
				if (num == 0)
				{
					num = string.Compare(a.Name, b.Name, StringComparison.OrdinalIgnoreCase);
				}
				return num;
			});
		}
		return m_settingsList;
	}

	public Dictionary<string, IQualitySetting> GetSettingsDict()
	{
		if (m_settingsDict == null)
		{
			List<IQualitySetting> settings = GetSettings();
			m_settingsDict = new Dictionary<string, IQualitySetting>(settings.Count, StringComparer.OrdinalIgnoreCase);
			foreach (IQualitySetting item in settings)
			{
				try
				{
					m_settingsDict.Add(item.Key, item);
				}
				catch (ArgumentException)
				{
					Debug.LogError((object)("[AubeQualitySettings] duplicate entry: " + item.Key));
				}
			}
		}
		return m_settingsDict;
	}

	public void CreateConsoleVariables(string prefix = "Quality.")
	{
		foreach (IQualitySetting setting in GetSettings())
		{
			setting.CreateConsoleVariable(prefix);
		}
	}

	public void DestroyConsoleVariables()
	{
		foreach (IQualitySetting setting in GetSettings())
		{
			setting.DestroyConsoleVariable();
		}
	}
}
