using System;
using TMPro;
using UnityEngine;

public class HUDLapCounterHD : MonoBehaviour
{
	[SerializeField]
	private GameObject Finish;

	[SerializeField]
	private GameObject Victory;

	[SerializeField]
	private TextMeshProUGUI Message;

	private int m_iRank;

	private Driver m_driver;

	public Driver Driver
	{
		get
		{
			return m_driver;
		}
		set
		{
			m_driver = value;
			if (Object.op_Implicit((Object)(object)Driver?.Kart))
			{
				Kart kart = Driver.Kart;
				kart.OnLapEnded = (Action<int, int>)Delegate.Combine(kart.OnLapEnded, new Action<int, int>(ShowLap));
			}
		}
	}

	public bool isDisplaying => Finish.activeSelf;

	public float AnimDuration => Finish.GetComponent<Animation>().clip.length;

	public void Awake()
	{
		Finish.SetActive(false);
		Victory.SetActive(false);
	}

	public void Enter()
	{
		Finish.SetActive(false);
		Victory.SetActive(false);
	}

	public void FillRank(int _iRank)
	{
		m_iRank = _iRank;
	}

	public void Show()
	{
		Finish.SetActive(true);
		Victory.SetActive(false);
		Finish.GetComponent<Animation>().Play();
		if (Singleton<GameConfigurator>.Instance.GameModeType == E_GameModeType.TUTORIAL)
		{
			((TMP_Text)Message).text = Localization.instance.Get("HUD_SUCCESS");
		}
		else if (m_iRank == 0)
		{
			Victory.SetActive(true);
			if (Singleton<GameConfigurator>.Instance.GameModeType == E_GameModeType.TIME_TRIAL)
			{
				((TMP_Text)Message).text = Localization.instance.Get("HUD_FINISHTIMETRIAL_RECORD");
			}
			else
			{
				((TMP_Text)Message).text = Localization.instance.Get("HUD_FINISHRACE_FINISHFIRST");
			}
		}
		else
		{
			((TMP_Text)Message).text = Localization.instance.Get("HUD_FINISHRACE_FINISH");
		}
	}

	private void ShowLap(int iLap, int nbTotalLaps)
	{
		if (iLap >= 2 && iLap <= nbTotalLaps)
		{
			Finish.SetActive(true);
			Finish.GetComponent<Animation>().Play();
			Victory.SetActive(false);
			((TMP_Text)Message).text = Localization.instance.Get("HUD_LAP_" + iLap);
		}
	}

	private void Update()
	{
	}

	private void OnDestroy()
	{
		if (Object.op_Implicit((Object)(object)Driver?.Kart))
		{
			Kart kart = Driver.Kart;
			kart.OnLapEnded = (Action<int, int>)Delegate.Remove(kart.OnLapEnded, new Action<int, int>(ShowLap));
		}
	}
}
