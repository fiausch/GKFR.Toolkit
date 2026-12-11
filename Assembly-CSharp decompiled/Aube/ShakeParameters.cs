using System;
using UnityEngine;

namespace Aube;

[Serializable]
public class ShakeParameters
{
	public enum CoordinateSystem
	{
		Local,
		World
	}

	[SerializeField]
	private CoordinateSystem m_coordinateSystem;

	[SerializeField]
	private float m_duration;

	[SerializeField]
	private float m_intensity;

	public CoordinateSystem coordinateSystem => m_coordinateSystem;

	public float duration => m_duration;

	public float intensity => m_intensity;
}
