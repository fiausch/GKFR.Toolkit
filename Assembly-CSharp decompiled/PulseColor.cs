using UnityEngine;

public class PulseColor : MonoBehaviour
{
	public Color colorStart = Color.red;

	public Color colorEnd = Color.green;

	public float duration = 1f;

	public void Update()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		float num = Mathf.PingPong(Time.time, duration) / duration;
		((Component)this).GetComponent<Renderer>().material.color = Color.Lerp(colorStart, colorEnd, num);
	}

	public PulseColor()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
	}
}
