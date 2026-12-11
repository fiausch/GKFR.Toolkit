using System;
using UnityEngine;

[Serializable]
public class Speeds
{
	[Range(0f, 200f)]
	public float m_MaxSpeedKPH = 90f;

	[Range(0f, 40f)]
	public float m_MaxReverseSpeedKPH = 36f;
}
