using System;
using System.Collections.Generic;
using UnityEngine;

namespace Aube;

[RequireComponent(typeof(AudioSource))]
public class AudioSourceSpecifier : MonoBehaviour
{
	private AudioSource m_audioSource;

	private float m_audioSourceVolume;

	private HashSet<Action<float>> m_callbacks;

	[SerializeField]
	private AudioSourceCategory m_category;

	public AudioSourceCategory category
	{
		get
		{
			return m_category;
		}
		set
		{
			if (m_category != value)
			{
				AudioSourceManager.UnregisterCallbackVolume(m_category, OnVolumeChange);
				AudioSourceManager.UnregisterCallbackPause(m_category, OnPauseChange);
				m_category = value;
				AudioSourceManager.RegisterCallbackVolume(m_category, OnVolumeChange);
				AudioSourceManager.RegisterCallbackPause(m_category, OnPauseChange);
			}
		}
	}

	public void RegisterCallback(Action<float> a_callback)
	{
		if (m_callbacks == null)
		{
			m_callbacks = new HashSet<Action<float>>();
		}
		m_callbacks.Add(a_callback);
	}

	public void UnregisterCallback(Action<float> a_callback)
	{
		m_callbacks.Remove(a_callback);
	}

	private void Awake()
	{
		m_audioSource = ((Component)this).GetComponent<AudioSource>();
		m_audioSourceVolume = m_audioSource.volume;
		m_audioSource.volume = m_audioSourceVolume * AudioSourceManager.GetVolume(m_category);
		AudioSourceManager.RegisterCallbackVolume(m_category, OnVolumeChange);
		AudioSourceManager.RegisterCallbackPause(m_category, OnPauseChange);
		m_callbacks = new HashSet<Action<float>>();
	}

	private void OnDestroy()
	{
		AudioSourceManager.UnregisterCallbackVolume(m_category, OnVolumeChange);
		AudioSourceManager.UnregisterCallbackPause(m_category, OnPauseChange);
	}

	private void OnPauseChange(bool pause)
	{
		if (pause)
		{
			m_audioSource.Pause();
		}
		else if (m_audioSource.time != 0f)
		{
			m_audioSource.Play();
		}
	}

	private void OnVolumeChange(float a_volume)
	{
		float num = m_audioSourceVolume * a_volume;
		m_audioSource.volume = num;
		if (m_callbacks == null)
		{
			return;
		}
		foreach (Action<float> callback in m_callbacks)
		{
			callback(num);
		}
	}
}
