using System;
using UnityEngine;

[Serializable]
public class Chassis
{
	[Range(20f, 80f)]
	[Tooltip("Front to Rear center repartition, bigger value moves mass closer to the front wheels")]
	public float m_COG_FrontRear_Perc = 50f;

	[Range(-0.5f, 0.5f)]
	[Tooltip("Center of gravity height")]
	public float m_COG_Height;

	[Tooltip("Force Drift")]
	public bool m_ForceDriftMode;

	[Tooltip("Inertia")]
	public Vector3 m_InertiaTensor;
}
