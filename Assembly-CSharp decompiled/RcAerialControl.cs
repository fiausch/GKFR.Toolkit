using System;
using UnityEngine;

[Serializable]
public class RcAerialControl
{
	[Range(0f, 200f)]
	[Tooltip("Keeps the vehicule horizontal (no pitch / no roll)")]
	public float m_RotSpring = 100f;

	[Range(0f, 100f)]
	[Tooltip("Damps the vehicule rotation (pitch / roll / yaw)")]
	public float m_RotDamping = 50f;

	[Range(0f, 1000f)]
	[Tooltip("Helps keeping the vehicule in the direction of speed")]
	public float m_YawStabGain = 70f;

	[Range(0f, 50f)]
	[Tooltip("How much the vehicule strafes when steering")]
	public float m_LateralCmdGain = 20f;

	protected float modifiedLateralCmdGain;

	[Range(0f, 100f)]
	public float m_YawCmdGain = 70f;

	[Range(0f, 50f)]
	public float m_RollCmdGain = 20f;

	[Range(0f, 100f)]
	public float m_VerticalCmdGain = 50f;

	[Range(0f, 2f)]
	public float m_BrakeCmdGain = 1f;

	[Range(0f, 100f)]
	public float m_MaxEnvelopeSpeedKPH = 80f;

	public float ModifiedLateralCmdGain
	{
		get
		{
			return modifiedLateralCmdGain;
		}
		set
		{
			modifiedLateralCmdGain = value;
		}
	}

	public float CalcSpeedFactor(float sqr_speed_ms)
	{
		float num = RcUtils.KphToMs(m_MaxEnvelopeSpeedKPH);
		float num2 = num * num;
		if (sqr_speed_ms > num2)
		{
			sqr_speed_ms = num2;
		}
		if (num2 <= 0f)
		{
			return 1f;
		}
		return sqr_speed_ms / num2;
	}
}
