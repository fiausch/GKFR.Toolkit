using System;
using UnityEngine;

namespace Aube;

[AddComponentMenu("Scripts/Movement/Frequency Shake")]
public class FrequencyShake : ShakeComponent<FrequencyShakeParameters>
{
	private float m_shakeTimer;

	protected override bool InitShake()
	{
		m_shakeTimer = 0f;
		bool flag = true;
		int num = 0;
		while (flag && num < 6)
		{
			FrequencyShakeParameters parameters = GetParameters(num);
			flag = parameters == null || parameters.period > 0f;
			num++;
		}
		return flag;
	}

	protected override void PostUpdateShake()
	{
		m_shakeTimer += Time.deltaTime;
	}

	protected override void UpdateShake(ref Vector3 a_translation, ref Vector3 a_eulerRotation)
	{
		for (int i = 0; i < 6; i++)
		{
			FrequencyShakeParameters parameters = GetParameters(i);
			if (parameters != null)
			{
				float num = Mathf.Sin(m_shakeTimer * (float)System.Math.PI * 2f / parameters.period) * GetCurrentIntensity(i);
				switch (i)
				{
				case 0:
					a_translation.x = num;
					break;
				case 1:
					a_translation.y = num;
					break;
				case 2:
					a_translation.z = num;
					break;
				case 3:
					a_eulerRotation.x = num;
					break;
				case 4:
					a_eulerRotation.y = num;
					break;
				case 5:
					a_eulerRotation.z = num;
					break;
				}
			}
		}
	}
}
