using UnityEngine;

namespace Aube;

[AddComponentMenu("Scripts/Movement/Random Shake")]
public class RandomShake : ShakeComponent<ShakeParameters>
{
	protected override void UpdateShake(ref Vector3 a_translation, ref Vector3 a_eulerRotation)
	{
		for (int i = 0; i < 6; i++)
		{
			if (GetParameters(i) != null)
			{
				float currentIntensity = GetCurrentIntensity(i);
				float num = Mathf.Min(0f - currentIntensity, currentIntensity);
				float num2 = Mathf.Max(0f - currentIntensity, currentIntensity);
				switch (i)
				{
				case 0:
					a_translation.x = Random.Range(num, num2);
					break;
				case 1:
					a_translation.y = Random.Range(num, num2);
					break;
				case 2:
					a_translation.z = Random.Range(num, num2);
					break;
				case 3:
					a_eulerRotation.x = Random.Range(num, num2);
					break;
				case 4:
					a_eulerRotation.y = Random.Range(num, num2);
					break;
				case 5:
					a_eulerRotation.z = Random.Range(num, num2);
					break;
				}
			}
		}
	}
}
