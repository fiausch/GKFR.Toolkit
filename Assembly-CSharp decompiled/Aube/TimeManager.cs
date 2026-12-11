using System;
using System.Collections.Generic;
using Aube.Relays;
using UnityEngine;

namespace Aube;

public class TimeManager
{
	public delegate void TimeScaleDelegate(float timeScale, float fixedDeltaTime);

	private struct Request
	{
		public float TimeScale { get; set; }

		public float FixedDeltaTime { get; set; }

		public object Owner { get; set; }

		public Request(object owner, float timeScale, float fixedDeltaTime)
		{
			Owner = owner;
			TimeScale = timeScale;
			FixedDeltaTime = fixedDeltaTime;
		}
	}

	private float m_defaultFixedDeltaTime = -1f;

	private List<Request> m_requests = new List<Request>();

	private Relay<float, float> m_listeners = new Relay<float, float>();

	public float DefaultTimeScale
	{
		get
		{
			if (FindRequestIndex(this) >= 0)
			{
				return m_requests[FindRequestIndex(this)].TimeScale;
			}
			return Time.timeScale;
		}
	}

	public float DefaultFixedDeltaTime => m_defaultFixedDeltaTime;

	public bool IsPaused => Time.timeScale == 0f;

	public TimeManager()
	{
		m_defaultFixedDeltaTime = Time.fixedDeltaTime;
		SetDefaultTimeScale(Time.timeScale);
	}

	public void RegisterListener(Action<float, float> method, bool register)
	{
		m_listeners.RegisterListener(method, register);
	}

	public void PauseGame(object owner, bool pause)
	{
		if (pause)
		{
			SetTimeScale(owner, 0f);
		}
		else
		{
			RestoreTimeScale(owner);
		}
	}

	public void SetDefaultTimeScale(float timeScale, bool scaleFixedDeltaTime = false)
	{
		SetTimeScale(this, timeScale, scaleFixedDeltaTime);
	}

	public void SetTimeScale(object owner, float timeScale, bool scaleFixedDeltaTime = false)
	{
		Request request = new Request(owner, timeScale, m_defaultFixedDeltaTime * (scaleFixedDeltaTime ? timeScale : 1f));
		int num = FindRequestIndex(owner);
		if (num >= 0)
		{
			m_requests[num] = request;
			if (num >= m_requests.Count - 1)
			{
				UpdateTimeScale();
			}
		}
		else
		{
			m_requests.Add(request);
			UpdateTimeScale();
		}
	}

	public void RestoreTimeScale(object owner)
	{
		int num = FindRequestIndex(owner);
		if (num >= 0)
		{
			m_requests.RemoveAt(num);
			if (num >= m_requests.Count)
			{
				UpdateTimeScale();
			}
		}
	}

	public void Reset()
	{
		m_requests.RemoveRange(1, m_requests.Count - 1);
		UpdateTimeScale();
	}

	private int FindRequestIndex(object owner)
	{
		for (int i = 0; i < m_requests.Count; i++)
		{
			if (m_requests[i].Owner == owner)
			{
				return i;
			}
		}
		return -1;
	}

	private void UpdateTimeScale()
	{
		Time.timeScale = m_requests[m_requests.Count - 1].TimeScale;
		Time.fixedDeltaTime = m_requests[m_requests.Count - 1].FixedDeltaTime;
		if (Singleton<GameManager>.IsInstanced)
		{
			m_listeners.Dispatch(Time.timeScale, Time.fixedDeltaTime);
		}
	}
}
