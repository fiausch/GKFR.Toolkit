using System;
using UnityEngine;

[Serializable]
public class DriftConfig
{
	[Range(0f, 10f)]
	[Tooltip("Power boost when drifting, to avoid speed loss")]
	public float m_BoostFactor = 0.3f;

	[Range(0.9f, 0.99f)]
	[Tooltip("Filter when leaving drift, to have a more progressive return to normal (higher value means slower filter")]
	public float m_ReturnToNormalFilter = 0.95f;

	[Range(1f, 20f)]
	[Tooltip("Reduction of tires stiffness when drifting")]
	public float m_DriftToTireStiffness = 10f;

	[Range(0.05f, 0.2f)]
	[Tooltip("Inertia when drifting, lowering gives quicker yaw response")]
	public float m_YawInertia = 0.1f;

	[Range(0f, 500f)]
	public float m_ConstrainGain = 300f;

	[Range(0f, 300f)]
	public float m_ConstrainDamping = 100f;

	[Range(0f, 1f)]
	public float m_ConstrainOffset = 0.5f;

	[Range(0f, 30f)]
	public float m_ConstrainMinAngleDeg = 10f;
}
