using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEngine;

public class GameOptionManager : BaseSaveManager<GameOptionManager>
{
	public enum ELangID
	{
		French,
		English,
		German,
		Spanish,
		Italian,
		Russian,
		Chinese
	}

	private Action m_initCallback;

	private ELangID m_language;

	private float m_sfxVolume;

	private float m_musicVolume;

	private float m_masterVolume;

	private float m_vibrationIntensity;

	private float m_gyroSensibility;

	private E_InputType m_inputType;

	private const string LANGUAGE = "lang_";

	private const string SFXVOL = "sfx_";

	private const string MUSICVOL = "mus_";

	private const string MASTERVOL = "master_";

	private const string VIBRATIONINT = "vibration_";

	private const string GYRO = "gyro_";

	private const string INPUT = "inp_";

	private const string SAVE = "options";

	private List<TextAsset> m_languageList;

	private static string[] m_languageCodeList = new string[7] { "Lang_DB_FR", "Lang_DB_UK", "Lang_DB_GE", "Lang_DB_SP", "Lang_DB_IT", "Lang_DB_RU", "Lang_DB_CH" };

	public void Init(Action initCallback)
	{
		m_saveName = "options";
		m_initCallback = initCallback;
		GameSave.Initialize(OnSaveManagerInit);
	}

	public override void Save()
	{
		base.Save();
	}

	private void OnSaveManagerInit(bool isInit)
	{
		if (isInit)
		{
			Load(null);
		}
	}

	public void InitLanguage()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Invalid comparison between Unknown and I4
		string text = "";
		if ((int)Application.platform != 11 && (int)Application.platform != 8)
		{
			DirectoryInfo directoryInfo = new DirectoryInfo(Application.dataPath + "/../External/");
			if (!directoryInfo.Exists)
			{
				Debug.LogWarning((object)("SplashScreens: Could not find directory " + directoryInfo.FullName));
			}
			else
			{
				string text2 = Path.Combine(directoryInfo.FullName, "Language.csv");
				if (!File.Exists(text2))
				{
					Debug.LogWarning((object)(text2 + " not exist"));
				}
				else
				{
					string[] array = File.ReadAllText(text2).Split(new char[1] { ';' });
					if ((array.Length == 1 && array[0] != "") || (array.Length == 2 && array[1] == "" && array[0] != ""))
					{
						text = SplitCsvLine(array[0])[0];
					}
				}
			}
		}
		if (text == "")
		{
			m_languageList = PlayerGameEntities.LocalizationtList;
		}
		else
		{
			m_languageList = new List<TextAsset>();
			TextAsset val = null;
			foreach (TextAsset localizationt in PlayerGameEntities.LocalizationtList)
			{
				if (((Object)localizationt).name == text)
				{
					val = localizationt;
				}
			}
			if ((Object)(object)val != (Object)null)
			{
				m_languageList[0] = val;
			}
			else
			{
				m_languageList[0] = PlayerGameEntities.LocalizationtList[0];
			}
		}
		Localization.instance.languages = m_languageList.ToArray();
		SelectGoodLanguage();
	}

	private void SelectGoodLanguage()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Invalid comparison between Unknown and I4
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Invalid comparison between Unknown and I4
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Invalid comparison between Unknown and I4
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Invalid comparison between Unknown and I4
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Invalid comparison between Unknown and I4
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Invalid comparison between Unknown and I4
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Invalid comparison between Unknown and I4
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Invalid comparison between Unknown and I4
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Invalid comparison between Unknown and I4
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Invalid comparison between Unknown and I4
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Invalid comparison between Unknown and I4
		SystemLanguage systemLanguage = Application.systemLanguage;
		ELangID eLangId;
		if ((int)systemLanguage <= 21)
		{
			if ((int)systemLanguage <= 14)
			{
				if ((int)systemLanguage != 6)
				{
					if ((int)systemLanguage != 14)
					{
						goto IL_0064;
					}
					eLangId = ELangID.French;
				}
				else
				{
					eLangId = ELangID.Chinese;
				}
			}
			else if ((int)systemLanguage != 15)
			{
				if ((int)systemLanguage != 21)
				{
					goto IL_0064;
				}
				eLangId = ELangID.Italian;
			}
			else
			{
				eLangId = ELangID.German;
			}
		}
		else if ((int)systemLanguage <= 34)
		{
			if ((int)systemLanguage != 30)
			{
				if ((int)systemLanguage != 34)
				{
					goto IL_0064;
				}
				eLangId = ELangID.Spanish;
			}
			else
			{
				eLangId = ELangID.Russian;
			}
		}
		else if ((int)systemLanguage != 40)
		{
			if ((int)systemLanguage != 41)
			{
				goto IL_0064;
			}
			eLangId = ELangID.Chinese;
		}
		else
		{
			eLangId = ELangID.Chinese;
		}
		goto IL_0066;
		IL_0066:
		string gameLanguage = GetGameLanguage(eLangId);
		string pLanguage = ((m_gameSave != null) ? m_gameSave.GetString("lang_", gameLanguage) : gameLanguage);
		SetLanguage(pLanguage, pSave: false);
		m_language = GetCurrentLangId();
		return;
		IL_0064:
		eLangId = ELangID.English;
		goto IL_0066;
	}

	protected override void LoadCallback(GameSave gameSave, Action<GameSave> loadCallback)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Invalid comparison between Unknown and I4
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Invalid comparison between Unknown and I4
		m_gameSave = gameSave;
		m_gyroSensibility = 0f;
		m_inputType = E_InputType.Keyboard;
		E_InputType e_InputType = E_InputType.Keyboard;
		if ((int)Application.platform == 11 || (int)Application.platform == 8)
		{
			e_InputType = E_InputType.Gyroscopic;
		}
		int inputType = ((m_gameSave != null) ? m_gameSave.GetInt("inp_", (int)e_InputType) : ((int)e_InputType));
		m_inputType = (E_InputType)inputType;
		SelectGoodLanguage();
		m_sfxVolume = ((m_gameSave != null) ? m_gameSave.GetFloat("sfx_", 0.5f) : 0.5f);
		SetSfxVolume(m_sfxVolume, pSave: false);
		m_musicVolume = ((m_gameSave != null) ? m_gameSave.GetFloat("mus_", 0.5f) : 0.5f);
		SetMusicVolume(m_musicVolume, pSave: false);
		m_masterVolume = ((m_gameSave != null) ? m_gameSave.GetFloat("master_", 0.5f) : 0.5f);
		SetMasterVolume(m_masterVolume, pSave: false);
		m_vibrationIntensity = ((m_gameSave != null) ? m_gameSave.GetFloat("vibration_", 0.5f) : 0.5f);
		SetVibrationIntensity(m_vibrationIntensity, pSave: false);
		m_gyroSensibility = ((m_gameSave != null) ? m_gameSave.GetFloat("gyro_", 0.7f) : 0.7f);
		loadCallback?.Invoke(m_gameSave);
		m_initCallback();
	}

	public float GetSfxVolume()
	{
		return m_sfxVolume;
	}

	public float GetMusicVolume()
	{
		return m_musicVolume;
	}

	public float GetMasterVolume()
	{
		return m_masterVolume;
	}

	public float GetVibrationIntensity()
	{
		return m_vibrationIntensity;
	}

	public float GetGyroSensibility()
	{
		return m_gyroSensibility;
	}

	public E_InputType GetInputType()
	{
		return m_inputType;
	}

	public void SetMasterVolume(float pVolume, bool pSave)
	{
		if (Singleton<GameManager>.Instance != null && !((Object)(object)Singleton<GameManager>.Instance.SoundManager == (Object)null) && !((Object)(object)Singleton<GameManager>.Instance.SoundManager.AudioMixer == (Object)null))
		{
			m_masterVolume = pVolume;
			Singleton<GameManager>.Instance.SoundManager.AudioMixer.SetFloat("MasterVolume", Mathf.Log10(m_masterVolume) * 20f);
			m_gameSave?.SetFloat("master_", m_masterVolume);
			if (pSave)
			{
				Save();
			}
		}
	}

	public void SetSfxVolume(float pVolume, bool pSave)
	{
		m_sfxVolume = pVolume;
		Singleton<GameManager>.Instance.SoundManager.AudioMixer.SetFloat("SFXVolume", Mathf.Log10(m_sfxVolume) * 20f);
		m_gameSave?.SetFloat("sfx_", m_sfxVolume);
		if (pSave)
		{
			Save();
		}
	}

	public void SetMusicVolume(float pVolume, bool pSave)
	{
		m_musicVolume = pVolume;
		Singleton<GameManager>.Instance.SoundManager.AudioMixer.SetFloat("MusicVolume", Mathf.Log10(m_musicVolume) * 20f);
		m_gameSave?.SetFloat("mus_", m_musicVolume);
		if (pSave)
		{
			Save();
		}
	}

	public void SetVibrationIntensity(float intensity, bool pSave)
	{
		m_vibrationIntensity = intensity;
		m_gameSave?.SetFloat("vibration_", m_vibrationIntensity);
		VibrationManager.VibrationIntensity = m_vibrationIntensity;
		if (pSave)
		{
			Save();
		}
	}

	public void SetGyroSensibility(float fSensibility, bool pSave)
	{
		m_gyroSensibility = fSensibility;
		m_gameSave.SetFloat("gyro_", m_gyroSensibility);
		if (pSave)
		{
			Save();
		}
	}

	public void SetInputType(E_InputType pInputType, bool pSave)
	{
		m_inputType = pInputType;
		m_gameSave?.SetInt("inp_", (int)m_inputType);
		if (pSave)
		{
			Save();
		}
	}

	public void SetLanguage(string pLanguage, bool pSave)
	{
		SetLanguage(ConvertLangStringToId(pLanguage), pSave);
	}

	public void SetLanguage(ELangID eLanguage, bool pSave)
	{
		string gameLanguage = GetGameLanguage(eLanguage);
		m_language = ConvertLangStringToId(gameLanguage);
		Localization.instance.currentLanguage = gameLanguage;
		m_gameSave?.SetString("lang_", gameLanguage);
		if (pSave)
		{
			Save();
		}
	}

	public ELangID GetCurrentLangId()
	{
		return m_language;
	}

	public string ConvertLangIdToString(ELangID eLangId)
	{
		uint num = (uint)eLangId;
		if (num >= m_languageCodeList.Length)
		{
			num = 1u;
		}
		return m_languageCodeList[num];
	}

	public ELangID ConvertLangStringToId(string sLang)
	{
		int num = 0;
		string[] languageCodeList = m_languageCodeList;
		for (int i = 0; i < languageCodeList.Length; i++)
		{
			if (languageCodeList[i] == sLang)
			{
				return (ELangID)num;
			}
			num++;
		}
		return ELangID.English;
	}

	public int GetLanguagesNumber()
	{
		return m_languageList.Count;
	}

	public string GetGameLanguage(ELangID eLangId)
	{
		string text = ConvertLangIdToString(eLangId);
		for (int i = 0; i < m_languageList.Count; i++)
		{
			if (text == ((Object)m_languageList[i]).name)
			{
				return text;
			}
		}
		if (m_languageList.Count > 0)
		{
			return ((Object)m_languageList[0]).name;
		}
		return "";
	}

	public static string[] SplitCsvLine(string line)
	{
		return (from Match m in Regex.Matches(line, "(((?<x>(?=[,\\r\\n]+))|\"(?<x>([^\"]|\"\")+)\"|(?<x>[^,\\r\\n]+)),?)", RegexOptions.ExplicitCapture)
			select m.Groups[1].Value).ToArray();
	}
}
