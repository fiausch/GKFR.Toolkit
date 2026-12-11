using System;
using UnityEngine;
using UnityEngine.UI;

public class HUDFadeHD : MonoBehaviour
{
	public enum FadeType
	{
		FADE_IN,
		FADE_OUT
	}

	[SerializeField]
	private Image m_fadeTexture;

	[SerializeField]
	private float m_fadeInDuration = 0.25f;

	[SerializeField]
	private float m_fadeOutDuration = 0.25f;

	private float m_elapsedTime;

	private bool m_enabled;

	private float m_fTimer;

	private Kart m_kart;

	private FadeType m_fadeType;

	private Canvas m_canvas;

	public void ResetFade()
	{
		m_enabled = false;
		((Behaviour)m_canvas).enabled = false;
		m_kart = null;
		RemoveFade();
	}

	public void SetKart(Kart kart)
	{
		if ((Object)(object)m_kart == (Object)null)
		{
			m_kart = kart;
			if ((Object)(object)m_kart != (Object)null)
			{
				Kart kart2 = m_kart;
				kart2.OnRespawn = (Action)Delegate.Combine(kart2.OnRespawn, new Action(FadeOut));
				Kart kart3 = m_kart;
				kart3.OnKilled = (Action)Delegate.Combine(kart3.OnKilled, new Action(FadeIn));
			}
		}
	}

	public void FadeIn()
	{
		DoFadeIn(m_fadeInDuration);
	}

	public void DoFadeIn(float _Time)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		m_enabled = true;
		((Behaviour)m_canvas).enabled = true;
		m_elapsedTime = 0f;
		m_fadeType = FadeType.FADE_IN;
		Color color = ((Graphic)m_fadeTexture).color;
		color.a = 0f;
		((Graphic)m_fadeTexture).color = color;
		m_fTimer = _Time;
	}

	public void FadeOut()
	{
		DoFadeOut(m_fadeOutDuration);
	}

	public void RemoveFade()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Color color = ((Graphic)m_fadeTexture).color;
		color.a = 0f;
		((Graphic)m_fadeTexture).color = color;
	}

	public void DoFadeOut(float _Time)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		m_enabled = true;
		((Behaviour)m_canvas).enabled = true;
		m_elapsedTime = 0f;
		m_fadeType = FadeType.FADE_OUT;
		Color color = ((Graphic)m_fadeTexture).color;
		color.a = 1f;
		((Graphic)m_fadeTexture).color = color;
		m_fTimer = _Time;
	}

	public void ForceIn()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		((Behaviour)m_canvas).enabled = true;
		Color color = ((Graphic)m_fadeTexture).color;
		color.a = 1f;
		((Graphic)m_fadeTexture).color = color;
	}

	public void OnDestroy()
	{
		if ((Object)(object)m_kart != (Object)null)
		{
			Kart kart = m_kart;
			kart.OnRespawn = (Action)Delegate.Remove(kart.OnRespawn, new Action(FadeOut));
			Kart kart2 = m_kart;
			kart2.OnKilled = (Action)Delegate.Remove(kart2.OnKilled, new Action(FadeIn));
		}
	}

	private float GetTime(float pDuration)
	{
		float num = m_elapsedTime / pDuration;
		if (m_fadeType == FadeType.FADE_IN)
		{
			return num;
		}
		if (m_fadeType == FadeType.FADE_OUT)
		{
			return 1f - num;
		}
		return 0f;
	}

	private void Awake()
	{
		m_canvas = ((Component)m_fadeTexture).GetComponent<Canvas>();
	}

	private void Update()
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		if (m_enabled)
		{
			m_elapsedTime += Time.deltaTime;
			float fTimer = m_fTimer;
			if (m_elapsedTime >= fTimer)
			{
				m_elapsedTime = fTimer;
				m_enabled = false;
			}
			float time = GetTime(fTimer);
			Color color = ((Graphic)m_fadeTexture).color;
			color.a = Mathf.Lerp(0f, 1f, time);
			((Graphic)m_fadeTexture).color = color;
			if (color.a == 0f)
			{
				((Behaviour)m_canvas).enabled = false;
			}
		}
	}
}
