using System;
using Aube;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HUDTimeTrialMedalsHD : MonoBehaviour
{
	[Serializable]
	protected class RaceTime
	{
		public Image medal;

		public TextMeshProUGUI timeLabel;
	}

	[Serializable]
	protected class RaceMedalTimes : EnumArray<E_TimeTrialMedal, RaceTime>
	{
	}

	[SerializeField]
	protected TextMeshProUGUI m_playerBestTimeTitle;

	[SerializeField]
	protected TextMeshProUGUI m_timeToBeatTitle;

	[SerializeField]
	protected TextMeshProUGUI m_worldRecordTimeTitle;

	[SerializeField]
	protected TextMeshProUGUI m_worldRecordTimeLabel;

	[SerializeField]
	protected RaceTime m_playerBestTime;

	[SerializeField]
	protected RaceMedalTimes m_medalTimes;

	protected int m_grandPrixId;

	protected int m_trackId;

	protected bool m_automaticallyGetOnlineWorldRecord;

	public void Init(int grandPrixId, int trackId, string trackName, bool isTimeTrial, bool getOnlineWorldRecord = false)
	{
		m_grandPrixId = grandPrixId;
		m_trackId = trackId;
		m_automaticallyGetOnlineWorldRecord = getOnlineWorldRecord;
		((Component)this).gameObject.SetActive(isTimeTrial);
		if (isTimeTrial)
		{
			((TMP_Text)m_playerBestTimeTitle).text = Localization.instance.Get("TIME_TRIAL_PERSONAL_BEST");
			((TMP_Text)m_worldRecordTimeTitle).text = Localization.instance.Get("TIME_TRIAL_WORLD_RECORD");
			((TMP_Text)m_timeToBeatTitle).text = Localization.instance.Get("TIME_TRIAL_TIME_TO_BEAT");
			SetPlayerBestTime(trackName);
			if (MenuManager.CurrentPage == PAGE.TRACKSELECTION_MENU)
			{
				SetMedalTimesFromMenu(trackName);
			}
			else
			{
				SetMedalTimes();
			}
		}
	}

	public void SetWorldRecord(string worldRecord)
	{
		((TMP_Text)m_worldRecordTimeLabel).text = worldRecord;
	}

	protected void SetPlayerBestTime(string trackName)
	{
		string time = "";
		Singleton<GameSaveManager>.Instance.GetTimeTrialRecord(trackName, ref time);
		((TMP_Text)m_playerBestTime.timeLabel).text = time;
		E_TimeTrialMedal medal = Singleton<GameSaveManager>.Instance.GetMedal(trackName, isChallenge: true);
		m_playerBestTime.medal.sprite = UISprites.MedalIcons[(int)medal];
		if ((Object)(object)m_playerBestTime.medal.sprite == (Object)null)
		{
			((Behaviour)m_playerBestTime.medal).enabled = false;
		}
		else if (medal > E_TimeTrialMedal.None)
		{
			((Behaviour)m_playerBestTime.medal).enabled = true;
		}
	}

	protected void SetMedalTimes()
	{
		TimeTrialConfig timeToBeatFromTrack = TimeTrialConfigsContainer.GetTimeToBeatFromTrack(LoadingManager.LevelToLoad);
		MedalsToSet(timeToBeatFromTrack);
	}

	protected void SetMedalTimesFromMenu(string trackName)
	{
		TimeTrialConfig timeToBeatFromTrack = TimeTrialConfigsContainer.GetTimeToBeatFromTrack(trackName);
		MedalsToSet(timeToBeatFromTrack);
	}

	protected void MedalsToSet(TimeTrialConfig timeTrialConfig)
	{
		((TMP_Text)m_worldRecordTimeLabel).text = TimeSpan.FromMilliseconds(0.0).FormatRaceTime();
		if (m_automaticallyGetOnlineWorldRecord)
		{
			GkLeaderboardManager.GetWorldRecord(m_grandPrixId, m_trackId, GetWorldRecordCallback);
		}
		((TMP_Text)m_medalTimes[4].timeLabel).text = TimeSpan.FromMilliseconds((double)timeTrialConfig.Platinium).FormatRaceTime();
		((TMP_Text)m_medalTimes[3].timeLabel).text = TimeSpan.FromMilliseconds((double)timeTrialConfig.Gold).FormatRaceTime();
		((TMP_Text)m_medalTimes[2].timeLabel).text = TimeSpan.FromMilliseconds((double)timeTrialConfig.Silver).FormatRaceTime();
		((TMP_Text)m_medalTimes[1].timeLabel).text = TimeSpan.FromMilliseconds((double)timeTrialConfig.Bronze).FormatRaceTime();
		m_medalTimes[4].medal.sprite = UISprites.MedalIcons[4];
		m_medalTimes[3].medal.sprite = UISprites.MedalIcons[3];
		m_medalTimes[2].medal.sprite = UISprites.MedalIcons[2];
		m_medalTimes[1].medal.sprite = UISprites.MedalIcons[1];
	}

	protected void GetWorldRecordCallback(int grandPrixId, int trackId, TimeSpan time, bool isSuccess)
	{
		if (m_grandPrixId == grandPrixId && m_trackId == trackId)
		{
			((TMP_Text)m_worldRecordTimeLabel).text = time.FormatRaceTime();
		}
	}
}
