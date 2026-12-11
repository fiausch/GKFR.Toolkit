using System;
using System.Collections.Generic;
using UnityEngine;

namespace Aube;

public static class AudioSourceManager
{
	private static HashSet<Action<bool>>[] m_pauseCallbacks;

	private static bool m_preferencesLoaded;

	private static HashSet<Action<float>>[] m_volumeCallbacks;

	private static float[] m_volumes;

	static AudioSourceManager()
	{
		int length = Enum.GetValues(typeof(AudioSourceCategory)).Length;
		m_volumes = new float[length];
		m_volumes.Populate(1f);
		m_volumeCallbacks = new HashSet<Action<float>>[length];
		m_volumeCallbacks.Populate(null);
		m_pauseCallbacks = new HashSet<Action<bool>>[length];
		m_pauseCallbacks.Populate(null);
		m_preferencesLoaded = false;
	}

	public static float GetVolume(AudioSourceCategory a_category)
	{
		if (!m_preferencesLoaded)
		{
			LoadPreferences();
		}
		return m_volumes[(int)a_category];
	}

	public static void LoadPreferences()
	{
		foreach (AudioSourceCategory value in Enum.GetValues(typeof(AudioSourceCategory)))
		{
			m_volumes[(int)value] = PlayerPrefsAube.GetFloat("Sounds|Volume|" + value, 1f);
		}
		m_preferencesLoaded = true;
	}

	public static void Pause(AudioSourceCategory a_category, bool pause)
	{
		if (m_pauseCallbacks[(int)a_category] == null)
		{
			return;
		}
		foreach (Action<bool> item in m_pauseCallbacks[(int)a_category])
		{
			item(pause);
		}
	}

	public static void RegisterCallbackPause(AudioSourceCategory a_category, Action<bool> a_callback)
	{
		if (m_pauseCallbacks[(int)a_category] == null)
		{
			m_pauseCallbacks[(int)a_category] = new HashSet<Action<bool>>();
		}
		m_pauseCallbacks[(int)a_category].Add(a_callback);
	}

	public static void RegisterCallbackVolume(AudioSourceCategory a_category, Action<float> a_callback)
	{
		if (m_volumeCallbacks[(int)a_category] == null)
		{
			m_volumeCallbacks[(int)a_category] = new HashSet<Action<float>>();
		}
		m_volumeCallbacks[(int)a_category].Add(a_callback);
	}

	public static void SavePreferences()
	{
		foreach (AudioSourceCategory value in Enum.GetValues(typeof(AudioSourceCategory)))
		{
			PlayerPrefsAube.SetFloat("Sounds|Volume|" + value, m_volumes[(int)value]);
		}
	}

	public static void SetVolume(AudioSourceCategory a_category, float a_volume)
	{
		float num = Mathf.Clamp(a_volume, 0f, 1f);
		m_volumes[(int)a_category] = num;
		if (m_volumeCallbacks[(int)a_category] == null)
		{
			return;
		}
		foreach (Action<float> item in m_volumeCallbacks[(int)a_category])
		{
			item(num);
		}
	}

	public static void UnregisterCallbackPause(AudioSourceCategory a_category, Action<bool> a_callback)
	{
		m_pauseCallbacks[(int)a_category].Remove(a_callback);
	}

	public static void UnregisterCallbackVolume(AudioSourceCategory a_category, Action<float> a_callback)
	{
		m_volumeCallbacks[(int)a_category].Remove(a_callback);
	}
}
