using System;
using Aube;
using UnityEngine;

public class VibrationManager : MonoBehaviour
{
	[Serializable]
	public class VibrationsEnum : EnumArray<Vibration, SingleVibration>
	{
	}

	public enum Vibration
	{
		BOOST,
		COLLISION,
		DRIFT,
		LANDING,
		OFFROAD,
		COUNTDOWN,
		BOXPICKUP,
		PUZZLEPICKUP,
		UFO
	}

	[SerializeField]
	private Driver m_driver;

	[SerializeField]
	private VibrationsEnum m_vibrationsEnum = new VibrationsEnum();

	private static float m_vibrationIntensity;

	public VibrationsEnum Vibrations
	{
		get
		{
			return m_vibrationsEnum;
		}
		set
		{
			m_vibrationsEnum = value;
		}
	}

	public static float VibrationIntensity
	{
		get
		{
			return m_vibrationIntensity;
		}
		set
		{
			m_vibrationIntensity = value;
		}
	}

	public void Play(Vibration v)
	{
		if (m_driver.IsHuman && m_driver.IsLocal && !m_driver.Kart.IsAutoPilot())
		{
			Vibrations[(int)v].Play();
		}
	}

	public void Stop(Vibration v)
	{
		if (m_driver.IsHuman && m_driver.IsLocal)
		{
			Vibrations[(int)v].Stop();
		}
	}

	public void StopAll()
	{
		if (m_driver.IsHuman && m_driver.IsLocal)
		{
			for (int i = 0; i < Vibrations.Length; i++)
			{
				Vibrations[i].Stop();
			}
		}
	}

	private void Start()
	{
		m_driver.VibrationManager = this;
	}

	private void Update()
	{
		for (int i = 0; i < Vibrations.Length; i++)
		{
			if (Vibrations[i].IsPlaying)
			{
				Vibrations[i].Update(m_driver);
			}
		}
	}
}
