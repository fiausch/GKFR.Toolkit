using System;
using UnityEngine;

[Serializable]
public class DrivingHelps
{
	[Range(-0.5f, -0.1f)]
	[Tooltip("Slip at which ABS is triggered (slip = 0 means free rolling, slip = -1 means wheel is locked")]
	public float m_ABSSlipThreshold = -0.1f;

	[Range(1f, 100f)]
	[Tooltip("Speed under which ABS is effective (above this speed, ABS won't be triggered)")]
	public float m_ABSSpeedThresholdKPH = 40f;

	[Range(0f, 10f)]
	public float m_ABSFactor;
}
