using System;
using UnityEngine;

[Serializable]
public class AIDriveSettings
{
	public float m_ForecastTime = 0.7f;

	public float m_AimSteerFactor = 10f;

	public float m_WantedSpeedAdd = 4f;

	public float m_LateralSpeedFactor = 2f;

	public float m_AngleSpeedFactor = 0.005f;

	public float m_AveragePathSpeedFactor = 0.9f;

	public float m_BadPathSpeedFactor = 0.8f;

	[Range(1f, 100f)]
	public float m_ObstacleMaxDetectDist = 50f;

	[Range(0f, 50f)]
	public float m_ObstacleCost = 1f;

	public LayerMask m_DrivableLayers;
}
