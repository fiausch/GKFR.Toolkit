using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using UnityEngine;

namespace Aube;

public class Log : Singleton<Log>
{
	public enum Verbosity
	{
		DEBUG,
		INFO,
		WARNING,
		WARNING_PERF,
		ERROR,
		FATAL
	}

	private static bool[] s_disabled = new bool[Enum.GetValues(typeof(Verbosity)).Length];

	private static HashSet<string> s_blacklistedTags = new HashSet<string>();

	private static bool s_blacklistInitialized = false;

	private static StringBuilder s_buffer = new StringBuilder();

	private static object s_lock = new object();

	[Conditional("_DEBUG")]
	public static void Debug(string message, Object context = null)
	{
		Message(Verbosity.DEBUG, message, LogTag.Default, context);
	}

	public static void Error(string message, Object context = null)
	{
		Message(Verbosity.ERROR, message, LogTag.Default, context);
	}

	public static void Error(string message, LogTag tag, Object context = null)
	{
		Message(Verbosity.ERROR, message, tag, context);
	}

	public static void Fatal(string message, Object context = null)
	{
		Message(Verbosity.FATAL, message, LogTag.Default, context);
	}

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	public static void Info(string message, Object context = null)
	{
		Message(Verbosity.INFO, message, LogTag.Default, context);
	}

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	public static void Info(string message, LogTag tag, Object context = null)
	{
		Message(Verbosity.INFO, message, tag, context);
	}

	public static void Warning(string message, Object context = null)
	{
		Message(Verbosity.WARNING, message, LogTag.Default, context);
	}

	public static void Warning(string message, LogTag tag, Object context = null)
	{
		Message(Verbosity.WARNING, message, tag, context);
	}

	public static void WarningPerf(string message, Object context = null)
	{
		Message(Verbosity.WARNING_PERF, message, LogTag.Default, context);
	}

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	public static void LogStat(string statKey, string statValue)
	{
	}

	public static bool IsDisabled(Verbosity verbosity)
	{
		if (!s_disabled[(int)verbosity])
		{
			return GamePreferences.LogVerbosity.Value > verbosity;
		}
		return true;
	}

	public static void SetDisabled(Verbosity verbosity, bool value)
	{
		s_disabled[(int)verbosity] = value;
	}

	public static void Message(Verbosity verbosity, string message, LogTag tag, Object context = null)
	{
		lock (s_lock)
		{
			if (!s_blacklistInitialized)
			{
				s_blacklistInitialized = true;
				FillBlackListedTagsFromPreferences();
			}
			if (IsDisabled(verbosity) || (tag != null && s_blacklistedTags.Contains(tag.Name)))
			{
				return;
			}
			s_buffer.Length = 0;
			if (ThreadManager.IsInMainThread && GamePreferences.LogTimestamp.Value && Application.isPlaying)
			{
				s_buffer.AppendFormat("[{0:n3}]", Time.unscaledTime);
			}
			if (tag != null && verbosity != Verbosity.DEBUG && verbosity != Verbosity.INFO && tag.Who != LogTeam.ANYONE)
			{
				s_buffer.AppendFormat("[@{0}]", tag.WhoString);
			}
			if (context != (Object)null && ThreadManager.IsInMainThread)
			{
				s_buffer.AppendFormat("[{0}]", context.name);
			}
			if (s_buffer.Length > 0 && message.Length > 0 && message[0] != '[')
			{
				s_buffer.Append(" ");
			}
			s_buffer.Append(message);
			message = s_buffer.ToString();
			switch (verbosity)
			{
			case Verbosity.DEBUG:
			case Verbosity.INFO:
				if (Object.op_Implicit(context))
				{
					Debug.Log((object)message, context);
				}
				else
				{
					Debug.Log((object)message);
				}
				return;
			case Verbosity.WARNING:
			case Verbosity.WARNING_PERF:
				if (Object.op_Implicit(context))
				{
					Debug.LogWarning((object)message, context);
				}
				else
				{
					Debug.LogWarning((object)message);
				}
				return;
			case Verbosity.ERROR:
			case Verbosity.FATAL:
				if (Object.op_Implicit(context))
				{
					Debug.LogError((object)message, context);
				}
				else
				{
					Debug.LogError((object)message);
				}
				return;
			}
			try
			{
				throw new SystemException("invalid verbosity");
			}
			catch (Exception ex)
			{
				Debug.LogException(ex);
			}
		}
	}

	protected void OnEnable()
	{
		FillBlackListedTagsFromPreferences();
	}

	protected void OnDisable()
	{
	}

	private static void FillBlackListedTagsFromPreferences()
	{
		lock (s_lock)
		{
			s_blacklistedTags.Clear();
		}
	}
}
