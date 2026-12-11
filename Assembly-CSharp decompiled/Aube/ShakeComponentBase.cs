using System;
using UnityEngine;

namespace Aube;

public abstract class ShakeComponentBase : MonoBehaviour
{
	[Flags]
	public enum RotationAxis
	{
		Pitch = 0,
		Yaw = 1,
		Roll = 2
	}

	[Flags]
	public enum TranslationAxis
	{
		PositionX = 0,
		PositionY = 1,
		PositionZ = 2
	}

	[SerializeField]
	[MaskField]
	public RotationAxis m_rotationAxis;

	private float[] m_currentIntensity;

	private float[] m_decaySpeed;

	private Vector3 m_originalPosition;

	private Quaternion m_originalRotation;

	[SerializeField]
	private bool m_playOnStart;

	private Quaternion[,] m_rotationUnits;

	[SerializeField]
	[MaskField]
	private TranslationAxis m_translationAxis;

	private Vector3[] m_translationUnits;

	protected RotationAxis rotationAxis => m_rotationAxis;

	protected TranslationAxis translationAxis => m_translationAxis;

	public void DoShake()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_023f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Unknown result type (might be due to invalid IL or missing references)
		//IL_0269: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_026a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0262: Unknown result type (might be due to invalid IL or missing references)
		m_originalPosition = ((Component)this).transform.localPosition;
		m_originalRotation = ((Component)this).transform.localRotation;
		m_currentIntensity = new float[6];
		m_decaySpeed = new float[6];
		m_translationUnits = new Vector3[3];
		m_rotationUnits = new Quaternion[3, 2];
		Quaternion val = QuaternionFromMatrix(((Component)this).transform.worldToLocalMatrix);
		Quaternion val2 = QuaternionFromMatrix(((Component)this).transform.localToWorldMatrix);
		for (int i = 0; i < 6; i++)
		{
			ShakeParameters baseParameters = GetBaseParameters(i);
			if (baseParameters == null)
			{
				m_currentIntensity[i] = 0f;
				m_decaySpeed[i] = 0f;
			}
			else
			{
				m_currentIntensity[i] = baseParameters.intensity;
				m_decaySpeed[i] = ((baseParameters.duration <= 0f) ? float.MaxValue : (baseParameters.intensity / baseParameters.duration));
			}
			switch (i)
			{
			case 0:
				m_translationUnits[0] = ((baseParameters == null || baseParameters.coordinateSystem == ShakeParameters.CoordinateSystem.World) ? Vector3.right : ((Component)this).transform.right);
				break;
			case 1:
				m_translationUnits[1] = ((baseParameters == null || baseParameters.coordinateSystem == ShakeParameters.CoordinateSystem.World) ? Vector3.up : ((Component)this).transform.up);
				break;
			case 2:
				m_translationUnits[2] = ((baseParameters == null || baseParameters.coordinateSystem == ShakeParameters.CoordinateSystem.World) ? Vector3.forward : ((Component)this).transform.forward);
				break;
			case 3:
				m_rotationUnits[0, 0] = ((baseParameters == null || baseParameters.coordinateSystem == ShakeParameters.CoordinateSystem.World) ? val : Quaternion.identity);
				m_rotationUnits[0, 1] = ((baseParameters == null || baseParameters.coordinateSystem == ShakeParameters.CoordinateSystem.World) ? val2 : Quaternion.identity);
				break;
			case 4:
				m_rotationUnits[1, 0] = ((baseParameters == null || baseParameters.coordinateSystem == ShakeParameters.CoordinateSystem.World) ? val : Quaternion.identity);
				m_rotationUnits[1, 1] = ((baseParameters == null || baseParameters.coordinateSystem == ShakeParameters.CoordinateSystem.World) ? val2 : Quaternion.identity);
				break;
			case 5:
				m_rotationUnits[2, 0] = ((baseParameters == null || baseParameters.coordinateSystem == ShakeParameters.CoordinateSystem.World) ? val : Quaternion.identity);
				m_rotationUnits[2, 1] = ((baseParameters == null || baseParameters.coordinateSystem == ShakeParameters.CoordinateSystem.World) ? val2 : Quaternion.identity);
				break;
			}
		}
		bool enabled = InitShake();
		((Behaviour)this).enabled = enabled;
	}

	protected abstract ShakeParameters GetBaseParameters(int a_degreeOfFreedom);

	protected float GetCurrentIntensity(int a_degreeOfFreedom)
	{
		return m_currentIntensity[a_degreeOfFreedom];
	}

	protected virtual bool InitShake()
	{
		return true;
	}

	protected virtual void PostUpdateShake()
	{
	}

	protected abstract void UpdateShake(ref Vector3 a_translation, ref Vector3 a_eulerRotation);

	private static Quaternion QuaternionFromMatrix(Matrix4x4 m)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		Quaternion val = new Quaternion
		{
			w = Mathf.Sqrt(Mathf.Max(0f, 1f + m[0, 0] + m[1, 1] + m[2, 2])) / 2f,
			x = Mathf.Sqrt(Mathf.Max(0f, 1f + m[0, 0] - m[1, 1] - m[2, 2])) / 2f,
			y = Mathf.Sqrt(Mathf.Max(0f, 1f - m[0, 0] + m[1, 1] - m[2, 2])) / 2f,
			z = Mathf.Sqrt(Mathf.Max(0f, 1f - m[0, 0] - m[1, 1] + m[2, 2])) / 2f
		};
		val.x *= Mathf.Sign(val.x * (m[2, 1] - m[1, 2]));
		val.y *= Mathf.Sign(val.y * (m[0, 2] - m[2, 0]));
		val.z *= Mathf.Sign(val.z * (m[1, 0] - m[0, 1]));
		return val;
	}

	private void Start()
	{
		if (m_playOnStart)
		{
			DoShake();
		}
		else
		{
			((Behaviour)this).enabled = false;
		}
	}

	private void Update()
	{
		//IL_024d: Unknown result type (might be due to invalid IL or missing references)
		//IL_025e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		if (m_currentIntensity == null)
		{
			((Behaviour)this).enabled = false;
			return;
		}
		int i;
		for (i = 0; i < 6 && m_currentIntensity[i] <= 0f; i++)
		{
		}
		if (i < 6)
		{
			Vector3 a_translation = Vector3.zero;
			Vector3 a_eulerRotation = Vector3.zero;
			UpdateShake(ref a_translation, ref a_eulerRotation);
			Vector3 val = Vector3.zero;
			Quaternion val2 = Quaternion.identity;
			for (i = 0; i < 6; i++)
			{
				if (GetBaseParameters(i) != null)
				{
					switch (i)
					{
					case 0:
						val += a_translation.x * m_translationUnits[0];
						break;
					case 1:
						val += a_translation.y * m_translationUnits[1];
						break;
					case 2:
						val += a_translation.z * m_translationUnits[2];
						break;
					case 3:
						val2 *= m_rotationUnits[0, 0] * Quaternion.Euler(a_eulerRotation.x, 0f, 0f) * m_rotationUnits[0, 1];
						break;
					case 4:
						val2 *= m_rotationUnits[1, 0] * Quaternion.Euler(0f, a_eulerRotation.y, 0f) * m_rotationUnits[1, 1];
						break;
					case 5:
						val2 *= m_rotationUnits[2, 0] * Quaternion.Euler(0f, 0f, a_eulerRotation.z) * m_rotationUnits[2, 1];
						break;
					}
				}
			}
			((Component)this).transform.localPosition = m_originalPosition + val;
			((Component)this).transform.localRotation = m_originalRotation * val2;
			for (i = 0; i < 6; i++)
			{
				m_currentIntensity[i] -= m_decaySpeed[i] * Time.deltaTime;
				m_currentIntensity[i] = Mathf.Max(0f, m_currentIntensity[i]);
			}
			PostUpdateShake();
		}
		else
		{
			((Component)this).transform.localPosition = m_originalPosition;
			((Component)this).transform.localRotation = m_originalRotation;
			((Behaviour)this).enabled = false;
		}
	}
}
