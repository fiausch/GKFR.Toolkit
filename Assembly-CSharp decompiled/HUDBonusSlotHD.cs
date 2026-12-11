using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HUDBonusSlotHD : MonoBehaviour
{
	public Action<int> OnAnimationFinished;

	public Action InformSwapOk;

	public Action InformLaunchFinished;

	private Image m_image;

	[SerializeField]
	private List<Sprite> m_sprites = new List<Sprite>();

	[SerializeField]
	private float m_timerBeforeDeceleration = 1f;

	[SerializeField]
	private float m_slowDownTimer = 1.5f;

	[SerializeField]
	private float m_baseFps;

	[SerializeField]
	private int m_slotIndex;

	private float m_bonusIndex;

	private float m_customFPS = 30f;

	private BONUS_ANIM_STATE m_eState;

	private float m_currentTimer;

	private int m_wantedBonus;

	private int m_lastBonusIndex = -1;

	public BonusCategory WantedBonus
	{
		get
		{
			return (BonusCategory)m_wantedBonus;
		}
		set
		{
			m_wantedBonus = (int)value;
		}
	}

	public BONUS_ANIM_STATE State => m_eState;

	public void Start()
	{
		m_eState = BONUS_ANIM_STATE.STOPPED;
		m_currentTimer = m_timerBeforeDeceleration;
		m_wantedBonus = 0;
	}

	public void Awake()
	{
		m_image = ((Component)this).gameObject.GetComponent<Image>();
	}

	public void Update()
	{
		if (m_sprites.Count <= 1 || !Application.isPlaying || !(m_customFPS > 0f) || m_eState <= BONUS_ANIM_STATE.STOPPED)
		{
			return;
		}
		m_bonusIndex += m_customFPS * Time.deltaTime * 0.5f;
		m_bonusIndex %= m_sprites.Count;
		if (m_lastBonusIndex != (int)m_bonusIndex)
		{
			m_lastBonusIndex = (int)m_bonusIndex;
			m_image.sprite = m_sprites[(int)m_bonusIndex];
			Singleton<GameManager>.Instance.SoundManager.PlaySound(ERaceSounds.BonusRoulette);
		}
		if (m_eState == BONUS_ANIM_STATE.DECELERATED)
		{
			if (m_customFPS > 0f)
			{
				m_customFPS -= Time.deltaTime * m_baseFps / m_slowDownTimer;
			}
			if (m_customFPS <= 0f)
			{
				if ((int)m_bonusIndex != m_wantedBonus - 1 && m_wantedBonus > 0)
				{
					m_image.sprite = m_sprites[m_wantedBonus - 1];
				}
				m_eState = BONUS_ANIM_STATE.STOPPED;
				if (OnAnimationFinished != null)
				{
					OnAnimationFinished(m_slotIndex);
				}
			}
		}
		if (m_customFPS > 0f)
		{
			m_bonusIndex += m_customFPS * Time.deltaTime * 0.5f;
		}
		if (m_currentTimer >= 0f && m_eState == BONUS_ANIM_STATE.STARTED)
		{
			m_currentTimer -= Time.deltaTime;
			if (m_currentTimer < 0f)
			{
				DoStopAnim();
			}
		}
	}

	public void Affect(HUDBonusSlotHD _ba)
	{
		m_customFPS = _ba.m_customFPS;
		m_baseFps = _ba.m_baseFps;
		m_slowDownTimer = _ba.m_slowDownTimer;
		m_eState = _ba.m_eState;
		m_bonusIndex = _ba.m_bonusIndex;
		m_currentTimer = _ba.m_currentTimer;
		m_wantedBonus = _ba.m_wantedBonus;
		if (m_eState == BONUS_ANIM_STATE.STOPPED && m_wantedBonus > 0)
		{
			m_image.sprite = m_sprites[m_wantedBonus - 1];
			((Component)this).gameObject.SetActive(true);
		}
		else if (m_eState == BONUS_ANIM_STATE.DECELERATED && m_wantedBonus > 0)
		{
			((Component)this).gameObject.SetActive(true);
		}
		else
		{
			_ = m_wantedBonus;
		}
	}

	public void OnTouch()
	{
		if (m_eState == BONUS_ANIM_STATE.STARTED)
		{
			DoStopAnim();
		}
	}

	public void DoStopAnim()
	{
		m_eState = BONUS_ANIM_STATE.DECELERATED;
		m_bonusIndex = ((float)(m_wantedBonus - 1) - 0.5f * m_baseFps * m_slowDownTimer + m_baseFps * m_slowDownTimer * (float)m_sprites.Count) % (float)m_sprites.Count + 0.5f;
	}

	public void Reset()
	{
		m_customFPS = m_baseFps;
		m_eState = BONUS_ANIM_STATE.STOPPED;
		m_bonusIndex = 0f;
		m_currentTimer = m_timerBeforeDeceleration;
		m_wantedBonus = 0;
	}

	public void Deactivate()
	{
	}

	public void Launch(BonusCategory _WantedBonus)
	{
		Reset();
		((Component)this).gameObject.SetActive(true);
		WantedBonus = _WantedBonus;
		m_eState = BONUS_ANIM_STATE.STARTED;
	}

	public void OnSwapOk()
	{
		InformSwapOk?.Invoke();
	}

	public void OnLaunchFinished()
	{
		InformLaunchFinished?.Invoke();
	}
}
