using System;

namespace Aube;

public static class AubePreferences
{
	public class HardAssertClass
	{
		private bool m_value;

		public bool Value
		{
			get
			{
				return m_value;
			}
			set
			{
				m_value = value;
			}
		}
	}

	private const string KEY_HARD_ASSERT = "Game/Play/HardAssert";

	private static HardAssertClass s_hardAssert = new HardAssertClass();

	public static bool HardAssert
	{
		get
		{
			return s_hardAssert.Value;
		}
		set
		{
			s_hardAssert.Value = value;
		}
	}

	public static void TeamCity_ActivateHardAssert()
	{
		s_hardAssert.Value = true;
	}

	public static T GetValue<T>(string name, T defaultValue)
	{
		return defaultValue;
	}

	public static bool GetEnumValue<T>(string enumValueName, ref T value, bool ignoreCase = false)
	{
		string[] names = Enum.GetNames(typeof(T));
		T[] array = (T[])Enum.GetValues(typeof(T));
		for (int i = 0; i < names.Length; i++)
		{
			if (string.Compare(names[i], enumValueName, ignoreCase) == 0)
			{
				value = array[i];
				return true;
			}
		}
		return false;
	}
}
