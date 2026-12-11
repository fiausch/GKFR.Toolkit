using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEngine;

namespace Aube;

public class LocalizationManager : Singleton<LocalizationManager>
{
	public enum Language
	{
		FR,
		UK,
		GE
	}

	public enum LocEvent
	{
		LANG_CHANGED,
		AUDIO_LANG_CHANGED
	}

	public delegate void LangDelegate(LocEvent evt);

	public class LocalizationData
	{
		private Dictionary<string, string> m_persistentLines = new Dictionary<string, string>();

		private AList<string> m_orderedKeys = new AList<string>();

		public IReadList<string> OrderedKeys => m_orderedKeys;

		public LocalizationData(Dictionary<string, string> lines, AList<string> orderedKeys)
		{
			m_persistentLines = lines;
			m_orderedKeys = orderedKeys;
		}

		public void OverrideLocalizationWith(Dictionary<string, string> extraData)
		{
			foreach (KeyValuePair<string, string> extraDatum in extraData)
			{
				if (m_persistentLines.ContainsKey(extraDatum.Key.ToUpper()))
				{
					m_persistentLines.Remove(extraDatum.Key.ToUpper());
				}
				m_persistentLines.Add(extraDatum.Key.ToUpper(), extraDatum.Value);
			}
		}

		public string GetTranslationByKey(LocalizationKey key)
		{
			string value = null;
			if (!m_persistentLines.TryGetValue(key.Value, out value))
			{
				Log.Warning("Could not find a translation for '" + key.Value + "'", LogTag.Localization);
			}
			if (!string.IsNullOrEmpty(value) && value.Contains("\\n"))
			{
				value = value.Replace("\\n", "\n");
			}
			if (!string.IsNullOrEmpty(value))
			{
				return value;
			}
			return key.RawKey;
		}

		public void GetTranslationBetweenKeys(ref List<string> result, LocalizationKey keyBegin, LocalizationKey keyEnd)
		{
			result.Clear();
			bool flag = false;
			foreach (string orderedKey in m_orderedKeys)
			{
				if (keyBegin.Value.ToUpper() == orderedKey)
				{
					flag = true;
				}
				if (flag)
				{
					result.Add(orderedKey);
				}
				if (keyEnd.Value.ToUpper() == orderedKey)
				{
					flag = false;
				}
			}
		}
	}

	public delegate void LoadDataAsyncDelegate(LocalizationData data);

	public delegate void LoadAudioAsyncDelegate(AudioClip audioClip);

	private Language m_current;

	private Language m_audioLanguage;

	private LangDelegate m_listeners;

	private LocalizationData m_localizationData;

	private CultureInfo m_textCultureInfo;

	private static string ms_textFileName = "LANG_DB";

	private static string ms_textAssetBundle = "ui";

	private static string ms_voiceAssetBundle = "sound";

	public static string TextAssetBundle
	{
		get
		{
			return ms_textAssetBundle;
		}
		set
		{
			ms_textAssetBundle = value;
		}
	}

	public static string TextFileName
	{
		get
		{
			return ms_textFileName;
		}
		set
		{
			ms_textFileName = value;
		}
	}

	public static string VoiceAssetBundle
	{
		get
		{
			return ms_voiceAssetBundle;
		}
		set
		{
			ms_voiceAssetBundle = value;
		}
	}

	public LocalizationData LocData => m_localizationData;

	public Language Current
	{
		get
		{
			return m_current;
		}
		set
		{
			if (m_current != value)
			{
				m_current = value;
				UpdateTextCultureInfo();
				ReloadAsync((LocalizationData locData) =>
				{
					m_localizationData = locData;
					m_listeners?.Invoke(LocEvent.LANG_CHANGED);
				});
			}
		}
	}

	public Language AudioLanguage
	{
		get
		{
			return m_audioLanguage;
		}
		set
		{
			if (value != m_audioLanguage)
			{
				m_audioLanguage = value;
				m_listeners?.Invoke(LocEvent.AUDIO_LANG_CHANGED);
			}
		}
	}

	public CultureInfo TextCultureInfo => m_textCultureInfo;

	public static void LoadDataAsync(Language language, LoadDataAsyncDelegate callback)
	{
		ResourcePointerGeneric<TextAsset> resourcePointer = new ResourcePointerGeneric<TextAsset>(ms_textAssetBundle, ms_textFileName + "_" + language);
		resourcePointer.LoadAsync((ResourcePointer deleg) =>
		{
			Dictionary<string, string> dic = new Dictionary<string, string>();
			AList<string> orderedKeys = new AList<string>();
			if ((Object)(object)resourcePointer.Resource != (Object)null)
			{
				string[,] textGrid = ParseText(((object)resourcePointer.Resource).ToString());
				FillDictionary(textGrid, ref dic);
				FillOrderedKeys(textGrid, ref orderedKeys);
			}
			else
			{
				Log.Error("Could not load persistent translation " + resourcePointer.ToString(), LogTag.Localization);
			}
			LocalizationData data = new LocalizationData(dic, orderedKeys);
			callback?.Invoke(data);
		});
	}

	public static void GetAudioSourceForKeyAsync(LocalizationKey key, Language language, LoadAudioAsyncDelegate callback)
	{
		ResourcePointerGeneric<AudioClip> resourcePointer = new ResourcePointerGeneric<AudioClip>(ms_voiceAssetBundle, key.Value);
		resourcePointer.LoadAsync((ResourcePointer load) =>
		{
			AudioClip audioClip = null;
			if ((Object)(object)resourcePointer.Resource != (Object)null)
			{
				audioClip = resourcePointer.Resource;
			}
			else
			{
				Log.Warning("No audio found for " + resourcePointer.ToString(), LogTag.Localization);
			}
			callback?.Invoke(audioClip);
		});
	}

	public string GetTranslationByKey(LocalizationKey key)
	{
		if ((Object)(object)Singleton<LocalizationManager>.Instance == (Object)null)
		{
			return key.RawKey;
		}
		if (m_localizationData == null)
		{
			Log.Warning("You try to acces a value with a key when file is not loaded.", LogTag.Localization);
			return key.RawKey;
		}
		return m_localizationData.GetTranslationByKey(key);
	}

	public void RegisterListener(LangDelegate method, bool register)
	{
		if (register)
		{
			m_listeners = (LangDelegate)Delegate.Combine(m_listeners, method);
		}
		else
		{
			m_listeners = (LangDelegate)Delegate.Remove(m_listeners, method);
		}
	}

	public string GetLanguageTag(Language language)
	{
		switch (language)
		{
		case Language.FR:
			return "fr-FR";
		case Language.GE:
			return "de-DE";
		case Language.UK:
			return "en-US";
		default:
			Log.Error("Unknown language: " + language, LogTag.Localization);
			return "";
		}
	}

	protected void OnEnable()
	{
		string twoLetterISOLanguageName = CultureInfo.InstalledUICulture.TwoLetterISOLanguageName;
		if (!(twoLetterISOLanguageName == "fr"))
		{
			if (twoLetterISOLanguageName == "de")
			{
				m_current = Language.GE;
			}
			else
			{
				m_current = Language.UK;
			}
		}
		else
		{
			m_current = Language.FR;
		}
		m_audioLanguage = m_current;
		UpdateTextCultureInfo();
		ReloadAsync((LocalizationData locData) =>
		{
			if (m_localizationData == null)
			{
				m_localizationData = locData;
			}
		});
	}

	protected void ReloadAsync(LoadDataAsyncDelegate callback)
	{
		LoadDataAsync(m_current, callback);
	}

	protected void OverrideLocalizationWith(Dictionary<string, string> extraData)
	{
		m_localizationData.OverrideLocalizationWith(extraData);
	}

	private static void FillDictionary(string[,] textGrid, ref Dictionary<string, string> dic)
	{
		int i = 0;
		for (int length = textGrid.GetLength(1); i < length; i++)
		{
			if (!string.IsNullOrEmpty(textGrid[0, i]))
			{
				string key = textGrid[0, i].Trim();
				string value = textGrid[1, i].Trim();
				if (!dic.ContainsKey(key))
				{
					dic.Add(key, value);
				}
			}
		}
	}

	private static void FillOrderedKeys(string[,] textGrid, ref AList<string> orderedKeys)
	{
		int i = 0;
		for (int length = textGrid.GetLength(1); i < length; i++)
		{
			if (!string.IsNullOrEmpty(textGrid[0, i]))
			{
				string item = textGrid[0, i].Trim();
				orderedKeys.Add(item);
			}
		}
	}

	private static string[] ParseLine(string line)
	{
		return (from Match m in Regex.Matches(line, "(((?<x>(?=[,\\r\\n]+))|\"(?<x>([^\"]|\"\")+)\"|(?<x>[^,\\r\\n]+)),?)", RegexOptions.ExplicitCapture)
			select m.Groups[1].Value).ToArray();
	}

	private static string[,] ParseText(string text)
	{
		string text2 = ",";
		string text3 = "***";
		string text4 = "=";
		text = text.Replace(text2, text3);
		string[] array = text.Split(new char[1] { "\n"[0] });
		string[,] array2 = new string[2, array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			int num = array[i].IndexOf(text4[0]);
			if (num >= 0)
			{
				char[] array3 = array[i].ToCharArray();
				array3[num] = text2[0];
				string[] array4 = ParseLine(new string(array3));
				array2[0, i] = array4[0];
				array2[1, i] = array4[1].Replace(text3, text2);
			}
		}
		return array2;
	}

	private void UpdateTextCultureInfo()
	{
		m_textCultureInfo = new CultureInfo(GetLanguageTag(m_current));
	}
}
