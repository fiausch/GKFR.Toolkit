using UnityEngine;
using UnityEngine.UI;

public class FpsDisplay : MonoBehaviour
{
	public float updateInterval = 0.5f;

	private float accum;

	private int frames;

	private float timeleft;

	public void Start()
	{
		if (!Object.op_Implicit((Object)(object)((Component)this).GetComponent<Text>()))
		{
			((Behaviour)this).enabled = false;
		}
		else
		{
			timeleft = updateInterval;
		}
	}

	public void Update()
	{
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		timeleft -= Time.deltaTime;
		accum += Time.timeScale / Time.deltaTime;
		frames++;
		if ((double)timeleft <= 0.0)
		{
			float num = accum / (float)frames;
			string text = $"{num:F2} FPS";
			((Component)this).GetComponent<Text>().text = text;
			if (num < 30f)
			{
				((Graphic)((Component)this).GetComponent<Text>()).material.color = Color.yellow;
			}
			else if (num < 10f)
			{
				((Graphic)((Component)this).GetComponent<Text>()).material.color = Color.red;
			}
			else
			{
				((Graphic)((Component)this).GetComponent<Text>()).material.color = Color.green;
			}
			timeleft = updateInterval;
			accum = 0f;
			frames = 0;
		}
	}
}
