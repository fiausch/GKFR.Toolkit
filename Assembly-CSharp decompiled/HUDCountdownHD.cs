using System.Collections;
using Aube.Relays;
using UnityEngine;
using UnityEngine.UI;

public class HUDCountdownHD : MonoBehaviour
{
	[SerializeField]
	private Image m_sprite3;

	[SerializeField]
	private Image m_sprite2;

	[SerializeField]
	private Image m_sprite1;

	[SerializeField]
	private Image m_spriteGo;

	[SerializeField]
	private float GoHideDelay = 1f;

	private int m_currentCountdown = 4;

	private float m_currentGoShowTimer;

	private Driver m_driver;

	public Relay OnFinishCountdown { get; } = new Relay();

	public float RealTimer { get; private set; } = 4f;

	public void StartRace(Driver driver)
	{
		RealTimer = 4f;
		m_currentCountdown = 4;
		m_driver = driver;
		HideCountdown();
	}

	public void SetCountdown(int countdown)
	{
		m_currentGoShowTimer = 0f;
		m_currentCountdown = countdown;
		((Component)this).gameObject.SetActive(m_currentCountdown >= 0);
		((Component)m_sprite3).gameObject.SetActive(m_currentCountdown == 3);
		((Component)m_sprite2).gameObject.SetActive(m_currentCountdown == 2);
		((Component)m_sprite1).gameObject.SetActive(m_currentCountdown == 1);
		((Component)m_spriteGo).gameObject.SetActive(m_currentCountdown == 0);
		if (m_currentCountdown == 0)
		{
			((MonoBehaviour)this).StartCoroutine(DelayedHideGo());
		}
	}

	public void OnFinishNumberAnimation()
	{
		if (m_currentCountdown >= 2)
		{
			RealTimer = m_currentCountdown;
		}
		m_driver.VibrationManager?.Play(VibrationManager.Vibration.COUNTDOWN);
		if (m_driver.LocalHumanId == 0)
		{
			if (m_currentCountdown == 0)
			{
				Singleton<GameManager>.Instance.SoundManager.PlaySound(ERaceSounds.CountdownGo);
				OnFinishCountdown.Dispatch();
			}
			else
			{
				Singleton<GameManager>.Instance.SoundManager.PlaySound(ERaceSounds.Countdown);
			}
		}
	}

	private void Awake()
	{
		HideCountdown();
	}

	private void Update()
	{
		if (RealTimer <= 3f)
		{
			RealTimer = Mathf.Max(RealTimer - Time.deltaTime, 0f);
		}
		if (((Component)m_spriteGo).gameObject.activeSelf)
		{
			if (m_currentCountdown == 0)
			{
				m_currentGoShowTimer += Time.deltaTime;
			}
			if (((InGameGameMode)Singleton<GameManager>.Instance.GameMode).HasRaceStarted && m_currentGoShowTimer > 2f)
			{
				SetCountdown(-1);
			}
		}
	}

	private void HideCountdown()
	{
		((Component)m_sprite3).gameObject.SetActive(false);
		((Component)m_sprite2).gameObject.SetActive(false);
		((Component)m_sprite1).gameObject.SetActive(false);
		((Component)m_spriteGo).gameObject.SetActive(false);
	}

	private IEnumerator DelayedHideGo()
	{
		yield return (object)new WaitForSeconds(GoHideDelay);
		SetCountdown(-1);
	}
}
