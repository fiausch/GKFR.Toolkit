using System;
using UnityEngine;

[Serializable]
public class SingleVibration
{
	public enum VibrationMode
	{
		CONTINUOUS,
		CURVE,
		SIMPLE
	}

	private const float VIBRATION_STEP = 0.01f;

	[SerializeField]
	private VibrationMode m_mode;

	[SerializeField]
	private float m_duration;

	[SerializeField]
	private AnimationCurve m_intensityCurve;

	[SerializeField]
	private float m_intensity;

	private bool m_IsPlaying;

	private float m_curveTime;

	public bool IsPlaying => m_IsPlaying;

	public void Update(Driver driver)
	{
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		if (!m_IsPlaying || Time.timeScale == 0f)
		{
			return;
		}
		switch (m_mode)
		{
		case VibrationMode.SIMPLE:
		{
			for (int j = 0; j < Singleton<InputManager>.Instance.GetMotorQuantity(driver.LocalHumanId); j++)
			{
				Singleton<InputManager>.Instance.SetVibration(driver.LocalHumanId, m_intensity * VibrationManager.VibrationIntensity, m_duration);
			}
			Stop();
			break;
		}
		case VibrationMode.CURVE:
		{
			float curveTime = m_curveTime;
			Keyframe val = m_intensityCurve[m_intensityCurve.length - 1];
			if (curveTime > val.time)
			{
				m_curveTime = 0f;
				Stop();
				break;
			}
			for (int i = 0; i < Singleton<InputManager>.Instance.GetMotorQuantity(driver.LocalHumanId); i++)
			{
				Singleton<InputManager>.Instance.SetVibration(driver.LocalHumanId, m_intensityCurve.Evaluate(m_curveTime) * VibrationManager.VibrationIntensity, 0.01f);
				m_curveTime += Time.deltaTime;
			}
			break;
		}
		case VibrationMode.CONTINUOUS:
			Singleton<InputManager>.Instance.SetVibration(driver.LocalHumanId, m_intensity * VibrationManager.VibrationIntensity, 0.01f);
			break;
		}
	}

	public void Play()
	{
		m_IsPlaying = true;
	}

	public void Stop()
	{
		m_IsPlaying = false;
	}
}
