using UnityEngine;
using UnityEngine.UI;

public class HUDNapAttackFadeHD : MonoBehaviour
{
	public enum E_FadeType
	{
		FadeIn,
		FadeOut
	}

	public Image FadeTexture;

	public float FadeInDuration = 0.25f;

	public float FadeOutDuration = 0.25f;

	private E_FadeType m_fadeType;

	private float m_elapsedTime;

	private bool m_enabled;

	private Canvas m_canvas;

	private float Duration
	{
		get
		{
			if (m_fadeType != E_FadeType.FadeIn)
			{
				return FadeOutDuration;
			}
			return FadeInDuration;
		}
	}

	public void Update()
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		if (!m_enabled)
		{
			return;
		}
		m_elapsedTime += Time.deltaTime;
		float duration = Duration;
		if (m_elapsedTime >= duration)
		{
			m_elapsedTime = duration;
			m_enabled = false;
			if (m_fadeType == E_FadeType.FadeIn)
			{
				FadeOut();
			}
		}
		float time = GetTime(duration);
		Color color = ((Graphic)FadeTexture).color;
		color.a = Mathf.Lerp(0f, 1f, time);
		((Graphic)FadeTexture).color = color;
		if (color.a == 0f)
		{
			((Behaviour)m_canvas).enabled = false;
		}
	}

	public void FadeIn()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		m_enabled = true;
		((Behaviour)m_canvas).enabled = true;
		m_elapsedTime = 0f;
		m_fadeType = E_FadeType.FadeIn;
		Color color = ((Graphic)FadeTexture).color;
		color.a = 0f;
		((Graphic)FadeTexture).color = color;
	}

	public void FadeOut()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		m_enabled = true;
		((Behaviour)m_canvas).enabled = true;
		m_elapsedTime = 0f;
		m_fadeType = E_FadeType.FadeOut;
		Color color = ((Graphic)FadeTexture).color;
		color.a = 1f;
		((Graphic)FadeTexture).color = color;
	}

	private void Awake()
	{
		m_canvas = ((Component)FadeTexture).GetComponent<Canvas>();
	}

	private float GetTime(float pDuration)
	{
		float num = m_elapsedTime / pDuration;
		if (m_fadeType == E_FadeType.FadeIn)
		{
			return num;
		}
		if (m_fadeType == E_FadeType.FadeOut)
		{
			return 1f - num;
		}
		return 0f;
	}
}
