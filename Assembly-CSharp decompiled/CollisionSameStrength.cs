using System;
using UnityEngine;

[Serializable]
public class CollisionSameStrength
{
	[Range(0f, 50f)]
	public float m_ForwardImpulse = 1f;

	[Range(0f, 0.1f)]
	public float m_ForwardImpulseSpeedFactor = 0.03f;
}
