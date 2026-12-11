using System;
using UnityEngine;

namespace Aube;

[Serializable]
public class FrequencyShakeParameters : ShakeParameters
{
	[SerializeField]
	private float m_period;

	public float period => m_period;
}
