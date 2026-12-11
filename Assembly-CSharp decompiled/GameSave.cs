using System;
using System.IO;
using System.Text;
using System.Xml.Serialization;
using Aube;
using Aube.Relays;
using UnityEngine;

[XmlType("Ge")]
public class GameSave
{
	[XmlIgnore]
	public string FilePath;

	private static UTF8Encoding s_encoder = new UTF8Encoding();

	private static GameSave m_gameSaveInstance = null;

	private Action<SaveManager.BaseResponse.ReturnCodeEnum, GameSave> m_callbackLoad;

	private static bool m_isInitialize = false;

	private static Relay<bool> m_initCallback = new Relay<bool>(2);

	[XmlElement("A")]
	public EncodedDictionary<byte[]> SaveData { get; set; }

	public GameSave()
	{
		SaveData = new EncodedDictionary<byte[]>();
	}

	public static bool Exists(string gameSaveName)
	{
		return File.Exists(GetFilePath(gameSaveName));
	}

	public static void Initialize(Action<bool> initCallback)
	{
		initCallback(obj: true);
	}

	public static void CleanGameSaveList()
	{
	}

	private static void OnInitSaveManager(bool isInitialize)
	{
		m_isInitialize = isInitialize;
		Relay<bool> relay = new Relay<bool>();
		m_initCallback.CopyTo(relay, allowDuplicates: true);
		m_initCallback.RemoveAll();
		relay.Dispatch(m_isInitialize);
	}

	public static void Delete(string gameSaveName, Action<SaveManager.BaseResponse.ReturnCodeEnum> deleteCallback)
	{
	}

	public static void Load(string gameSaveName, Action<SaveManager.BaseResponse.ReturnCodeEnum, GameSave> loadCallback)
	{
		string filePath_Old = GetFilePath_Old(gameSaveName);
		if (File.Exists(filePath_Old))
		{
			try
			{
				m_gameSaveInstance = Deserialize(filePath_Old);
				File.Delete(filePath_Old);
			}
			catch (Exception)
			{
				File.Delete(filePath_Old);
				Log.Error("Corrupted Game Save");
			}
			if (m_gameSaveInstance != null)
			{
				string filePath = GetFilePath(gameSaveName);
				m_gameSaveInstance.Serialize(filePath, null);
			}
		}
		filePath_Old = GetFilePath(gameSaveName);
		if (File.Exists(filePath_Old))
		{
			try
			{
				m_gameSaveInstance = Deserialize(filePath_Old);
			}
			catch (Exception)
			{
				File.Delete(filePath_Old);
				Log.Error("Corrupted Game Save");
			}
		}
		if (m_gameSaveInstance == null)
		{
			m_gameSaveInstance = new GameSave();
		}
		m_gameSaveInstance.FilePath = filePath_Old;
		loadCallback(SaveManager.BaseResponse.ReturnCodeEnum.Ok, m_gameSaveInstance);
	}

	public void Save(string filename, Action<SaveManager.BaseResponse> saveCallback)
	{
		FilePath = GetFilePath(filename);
		Serialize(FilePath, saveCallback);
	}

	public void SetString(string key, string value)
	{
		byte[] bytes = s_encoder.GetBytes(value);
		SetValue(key, bytes);
	}

	public void SetInt(string key, int value)
	{
		string value2 = Convert.ToString(value);
		SetString(key, value2);
	}

	public void SetFloat(string key, float value)
	{
		string value2 = Convert.ToString(value);
		SetString(key, value2);
	}

	public void SetBool(string key, bool value)
	{
		string value2 = Convert.ToString(value);
		SetString(key, value2);
	}

	public string GetString(string key)
	{
		byte[] bytes = s_encoder.GetBytes(key);
		if (SaveData.ContainsKey(bytes))
		{
			byte[] bytes2 = SaveData[bytes];
			return s_encoder.GetString(bytes2);
		}
		return null;
	}

	public float GetFloat(string key)
	{
		string text = GetString(key);
		if (text != null)
		{
			return (float)Convert.ToDouble(text);
		}
		return float.MinValue;
	}

	public int GetInt(string key)
	{
		string text = GetString(key);
		if (text != null)
		{
			return Convert.ToInt32(text);
		}
		return int.MinValue;
	}

	public bool GetBool(string key)
	{
		string text = GetString(key);
		if (text != null)
		{
			return Convert.ToBoolean(text);
		}
		return false;
	}

	public string GetString(string key, string defaultValue)
	{
		byte[] bytes = s_encoder.GetBytes(key);
		if (SaveData.ContainsKey(bytes))
		{
			byte[] bytes2 = SaveData[bytes];
			return s_encoder.GetString(bytes2);
		}
		SetString(key, defaultValue);
		return defaultValue;
	}

	public float GetFloat(string key, float defaultValue)
	{
		string text = GetString(key);
		if (text != null)
		{
			return (float)Convert.ToDouble(text);
		}
		SetFloat(key, defaultValue);
		return defaultValue;
	}

	public int GetInt(string key, int defaultValue)
	{
		string text = GetString(key);
		if (text != null)
		{
			return Convert.ToInt32(text);
		}
		SetInt(key, defaultValue);
		return defaultValue;
	}

	public bool GetBool(string key, bool defaultValue)
	{
		string text = GetString(key);
		if (text != null)
		{
			return Convert.ToBoolean(text);
		}
		SetBool(key, defaultValue);
		return defaultValue;
	}

	private static string GetFilePath_Old(string gameSaveName)
	{
		string deviceUniqueIdentifier = SystemInfo.deviceUniqueIdentifier;
		byte[] bytes = s_encoder.GetBytes(gameSaveName);
		string path = Convert.ToBase64String(s_encoder.GetBytes(deviceUniqueIdentifier)) + Convert.ToBase64String(bytes);
		return Path.Combine(Application.persistentDataPath.Replace("com.microids.garfieldkartfuriousracing.steam", "unity.AnumanInteractive.GarfieldKart_FuriousRacing"), path);
	}

	private static string GetFilePath(string gameSaveName)
	{
		byte[] bytes = s_encoder.GetBytes(Singleton<GameConfigurator>.Instance.GetPlayerConfig().PlayerHandle.GetOnlineId());
		string path = string.Concat(str1: Convert.ToBase64String(s_encoder.GetBytes(gameSaveName)), str0: Convert.ToBase64String(bytes));
		string persistentDataPath = Application.persistentDataPath;
		persistentDataPath = persistentDataPath.Replace("Anuman Interactive", "Microids");
		if (!Directory.Exists(persistentDataPath))
		{
			string path2 = persistentDataPath.Remove(persistentDataPath.Length - "/Garfield Kart Furious Racing".Length);
			if (!Directory.Exists(path2))
			{
				Directory.CreateDirectory(path2);
			}
			Directory.CreateDirectory(persistentDataPath);
		}
		return Path.Combine(persistentDataPath, path);
	}

	private static GameSave Deserialize(string filePath)
	{
		GameSave gameSave = new GameSave();
		FileStream fileStream = File.Open(filePath, FileMode.Open);
		StreamReader streamReader = new StreamReader(fileStream);
		string text = null;
		while ((text = streamReader.ReadLine()) != null)
		{
			string[] array = text.Split(new char[1] { ';' });
			byte[] pKey = Convert.FromBase64String(array[0]);
			byte[] pValue = Convert.FromBase64String(array[1]);
			gameSave.SaveData.Add(pKey, pValue);
		}
		streamReader.Close();
		fileStream.Close();
		return gameSave;
	}

	private void Serialize(string filePath, Action<SaveManager.BaseResponse> saveCallback)
	{
		FileStream fileStream = File.Open(filePath, FileMode.Create);
		StreamWriter streamWriter = new StreamWriter(fileStream);
		foreach (SerializablePair<byte[], byte[]> saveDatum in SaveData)
		{
			string text = Convert.ToBase64String(saveDatum.Key);
			string text2 = Convert.ToBase64String(saveDatum.Value);
			streamWriter.WriteLine(text + ";" + text2);
		}
		streamWriter.Close();
		fileStream.Close();
		SaveManager.BaseResponse baseResponse = new SaveManager.BaseResponse();
		baseResponse.ReturnCode = SaveManager.BaseResponse.ReturnCodeEnum.Ok;
		saveCallback?.Invoke(baseResponse);
	}

	private void SetValue(string key, byte[] value)
	{
		byte[] bytes = s_encoder.GetBytes(key);
		if (SaveData.ContainsKey(bytes))
		{
			SaveData[bytes] = value;
		}
		else
		{
			SaveData.Add(bytes, value);
		}
	}
}
