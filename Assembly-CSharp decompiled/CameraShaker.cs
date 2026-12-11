using System;
using Aube;
using Cinemachine;
using UnityEngine;

public class CameraShaker : MonoBehaviour
{
	public enum SHAKE_TYPE
	{
		COLLISION,
		LANDING,
		BONUS
	}

	[Serializable]
	private class ImpulseSources : EnumArray<SHAKE_TYPE, CinemachineImpulseSource>
	{
	}

	[SerializeField]
	private ImpulseSources m_impulseSources;

	[SerializeField]
	private float m_landingShakeMultiplier = 0.23f;

	public void Shake(SHAKE_TYPE type)
	{
		m_impulseSources[(int)type].GenerateImpulse();
	}

	public void Shake(SHAKE_TYPE type, Vector3 velocity)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		if (type == SHAKE_TYPE.LANDING)
		{
			velocity *= m_landingShakeMultiplier;
		}
		m_impulseSources[(int)type].GenerateImpulse(velocity);
	}
}
