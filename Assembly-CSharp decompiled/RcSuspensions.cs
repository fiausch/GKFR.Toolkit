using System;
using UnityEngine;

[Serializable]
public class RcSuspensions
{
	[Range(10f, 1000f)]
	[Tooltip("Springs")]
	public float m_Springs = 200f;

	[Range(10f, 100f)]
	[Tooltip("Dampers")]
	public float m_Dampers = 15f;

	[Range(0.01f, 0.5f)]
	[Tooltip("Max Distance")]
	public float m_MaxDist = 0.1f;

	[Range(-1f, 1f)]
	[Tooltip("The distance along the vertical axis the suspension forces application point is offset below the center of mass (negative mean lower)")]
	public float m_ForceShift = 0.1f;

	[Range(0f, 4000f)]
	public float m_AntiPitchBar;

	[Range(0f, 0.3f)]
	public float m_RestCompression = 0.15f;

	[Range(0f, 50f)]
	public float m_CompressionJumpFactor = 25f;
}
