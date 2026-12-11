using System;
using UnityEngine;

namespace Aube;

[Serializable]
public class LocalizationKey
{
	[SerializeField]
	private string m_key;

	public string RawKey
	{
		get
		{
			return m_key;
		}
		set
		{
			m_key = value;
		}
	}

	public string Value => m_key.Trim().ToUpper();

	public LocalizationKey(string value = "")
	{
		m_key = value;
	}

	public string GetTranslation(bool upperCase = false)
	{
		string text = Singleton<LocalizationManager>.Instance.GetTranslationByKey(this);
		if (upperCase)
		{
			text = text.ToUpper(Singleton<LocalizationManager>.Instance.TextCultureInfo);
		}
		return text;
	}

	public bool HasKey()
	{
		return GetTranslation() != RawKey;
	}

	public override string ToString()
	{
		return Value;
	}
}
