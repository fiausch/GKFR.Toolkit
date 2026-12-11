using System;
using UnityEngine;

[Serializable]
public class CollisionAttack
{
	[Range(0f, 50f)]
	public float m_LateralImpulse = 10f;

	[Range(0f, 50f)]
	public float m_ForwardImpulse = 5f;

	[Range(0f, 0.1f)]
	public float m_ForwardImpulseSpeedFactor = 0.03f;

	[Range(0f, 50f)]
	public float m_SlowDown = 10f;

	[Range(0f, 500f)]
	public float m_SpinSpeed = 200f;

	[Tooltip("No collision duration when attacked")]
	public float m_NoCollisionDuration = 2f;

	[Tooltip("No control duration when attacked")]
	public float m_NoControlDuration = 2f;

	[Range(0f, 1000f)]
	[Tooltip("Yaw Damping")]
	public float m_YawDamping = 100f;

	[Tooltip("Yaw damping duration")]
	public float m_YawDampingDuration = 1f;

	[Range(0f, 1000f)]
	[Tooltip("Stop speed damping")]
	public float m_StopForceFactor = 100f;

	[Tooltip("Stop duration")]
	public float m_StopDuration = 0.5f;
}
