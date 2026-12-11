using System;
using System.Diagnostics;
using System.IO;
using UnityEngine;

public class DebugMgr
{
	private static DebugMgr _instance;

	private DebugSettingsData _dbgData;

	public static DebugMgr Instance
	{
		get
		{
			if (GamePreferences.DebugMgr.Value && _instance == null)
			{
				_instance = new DebugMgr();
			}
			return _instance;
		}
	}

	public DebugSettingsData dbgData
	{
		get
		{
			if ((Object)(object)_dbgData == (Object)null)
			{
				_dbgData = Resources.Load("DebugSettings") as DebugSettingsData;
			}
			if ((Object)(object)_dbgData == (Object)null)
			{
				Debug.LogWarning((object)"Loading DebugSettings returns null");
			}
			return _dbgData;
		}
		protected set
		{
		}
	}

	[Conditional("DEBUG")]
	public void Start()
	{
		if (GamePreferences.DebugMgr.Value && dbgData.DisplayFPS)
		{
			Object.DontDestroyOnLoad(Object.Instantiate(Resources.Load("HudFpsDisplay 1")));
		}
	}

	protected static string GetHeader(int frame, EDbgCategory cat)
	{
		StackTrace stackTrace = new StackTrace(fNeedFileInfo: true);
		string text = Time.time.ToString("0.00");
		string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(stackTrace.GetFrame(frame).GetFileName());
		string text2 = stackTrace.GetFrame(frame).GetFileLineNumber().ToString();
		string name = stackTrace.GetFrame(frame).GetMethod().Name;
		string text3 = fileNameWithoutExtension + ":" + name + "() (line " + text2 + ")\n";
		if (Instance.dbgData.LogCategory)
		{
			text3 = "[" + cat.ToString() + "] " + text3;
		}
		if (Instance.dbgData.LogTimeStamp)
		{
			text3 = "[" + text + "] " + text3;
		}
		return text3;
	}

	[Conditional("DEBUG")]
	public static void Log(object message)
	{
		_ = GamePreferences.DebugMgr.Value;
	}

	[Conditional("DEBUG")]
	public static void Log(object message, EDbgCategory cat)
	{
		_ = GamePreferences.DebugMgr.Value;
	}

	[Conditional("DEBUG")]
	private static void Log(object message, EDbgCategory cat, int frame)
	{
		if (Instance.dbgData.Categories[(int)cat])
		{
			Debug.Log((object)string.Concat(GetHeader(frame, cat), message, "\n--------------------"));
		}
	}

	[Conditional("DEBUG")]
	public static void LogWarning(object message)
	{
		_ = GamePreferences.DebugMgr.Value;
	}

	[Conditional("DEBUG")]
	public static void LogWarning(object message, EDbgCategory cat)
	{
		_ = GamePreferences.DebugMgr.Value;
	}

	[Conditional("DEBUG")]
	public static void LogWarning(object message, EDbgCategory cat, int frame)
	{
		if (Instance.dbgData.Categories[(int)cat])
		{
			Debug.LogWarning((object)string.Concat(GetHeader(frame, cat), message, "\n--------------------"));
		}
	}

	[Conditional("DEBUG")]
	public static void LogError(object message)
	{
		Debug.LogError((object)string.Concat(GetHeader(2, EDbgCategory.ERROR), message, "\n--------------------"));
	}

	[Conditional("DEBUG")]
	public static void LogError(Exception pException)
	{
		while (pException.InnerException != null)
		{
			pException = pException.InnerException;
		}
	}

	[Conditional("DEBUG")]
	public void Update()
	{
		if (GamePreferences.DebugMgr.Value && Input.GetKeyDown((KeyCode)97))
		{
			dbgData.DisplayAnnotation = !dbgData.DisplayAnnotation;
		}
	}

	public bool IsAnnotationDisplayed()
	{
		return dbgData.DisplayAnnotation;
	}

	public bool IsLoadingScreenShortcut()
	{
		return dbgData.ShortcutLoadingScreen;
	}

	public void LoadDefaultPlayer(int pIndex, GameMode pGameMode)
	{
		LoadDefaultPlayer(pIndex, pGameMode, pLock: false, isAI: false);
	}

	public void LoadDefaultPlayer(int pIndex, GameMode pGameMode, bool pLock, bool isAI)
	{
		if ((Object)(object)pGameMode != (Object)null)
		{
			pGameMode.CreatePlayer(dbgData.DefaultCharacter, dbgData.DefaultKart, ((Object)dbgData.DefaultKartCustom).name, ((Object)dbgData.DefaultHat).name, 0, pIndex, 0, pLock, isAI, E_AILevel.AVERAGE);
		}
	}
}
