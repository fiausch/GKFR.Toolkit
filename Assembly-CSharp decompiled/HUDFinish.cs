using System;
using UnityEngine;

public class HUDFinish : MonoBehaviour
{
	public GameObject Finish;

	public GameObject Victory;

	public UILabel Message;

	public float LabelHideDelay = 1f;

	private int m_iRank;

	private float m_fLabelHideDelay;

	private bool m_bDelayedHideMessage;

	public Driver Driver { get; set; }

	public bool isDisplaying => Finish.activeSelf;

	public float AnimDuration => Finish.GetComponent<Animation>().clip.length;

	public void Awake()
	{
		Finish.SetActive(false);
		Victory.SetActive(false);
	}

	public void Show()
	{
		Finish.SetActive(true);
		Victory.SetActive(false);
		m_bDelayedHideMessage = true;
		if (Singleton<GameConfigurator>.Instance.GameModeType == E_GameModeType.TUTORIAL)
		{
			Message.text = Localization.instance.Get("HUD_SUCCESS");
			m_bDelayedHideMessage = false;
		}
		else if (Driver.Kart.RaceStats.GetRank() == 0)
		{
			Victory.SetActive(true);
			if (Singleton<GameConfigurator>.Instance.GameModeType == E_GameModeType.TIME_TRIAL)
			{
				Message.text = Localization.instance.Get("HUD_FINISHTIMETRIAL_RECORD");
			}
			else
			{
				Message.text = Localization.instance.Get("HUD_FINISHRACE_FINISHFIRST");
			}
		}
		else
		{
			Message.text = Localization.instance.Get("HUD_FINISHRACE_FINISH");
		}
	}

	public void ShowLap(int iLap, int nbTotalLaps)
	{
		if (iLap >= 2 && iLap <= nbTotalLaps)
		{
			Finish.SetActive(true);
			Victory.SetActive(false);
			Message.text = Localization.instance.Get("HUD_LAP_" + iLap);
			m_bDelayedHideMessage = true;
		}
	}

	public void Update()
	{
		if (m_bDelayedHideMessage)
		{
			m_fLabelHideDelay += Time.deltaTime;
			if (m_fLabelHideDelay >= LabelHideDelay)
			{
				Hide();
			}
		}
	}

	public void Hide()
	{
		Finish.SetActive(false);
		m_fLabelHideDelay = 0f;
		m_bDelayedHideMessage = false;
	}

	public void Start()
	{
		if (Object.op_Implicit((Object)(object)Driver?.Kart))
		{
			Kart kart = Driver.Kart;
			kart.OnLapEnded = (Action<int, int>)Delegate.Combine(kart.OnLapEnded, new Action<int, int>(ShowLap));
		}
	}

	public void OnDestroy()
	{
		if (Object.op_Implicit((Object)(object)Driver?.Kart))
		{
			Kart kart = Driver.Kart;
			kart.OnLapEnded = (Action<int, int>)Delegate.Remove(kart.OnLapEnded, new Action<int, int>(ShowLap));
		}
	}
}
