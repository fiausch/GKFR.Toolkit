using System;
using UnityEngine;

[Serializable]
public class Brakes
{
	public float m_LowSpeedBrakeTorque = 5f;

	public float m_HighSpeedBrakeTorque = 10f;

	public float m_BrakeHighSpeedKPH = 70f;

	public float m_ReverseBrakeTorque = 10f;

	[Range(0f, 100f)]
	public float m_FrontRearRepart = 55f;
}
