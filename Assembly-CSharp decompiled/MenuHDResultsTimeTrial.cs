using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MenuHDResultsTimeTrial : AbstractMenuHD
{
	[Header("Top part")]
	[SerializeField]
	private CommonMenuHeaderInfos m_trackTitle;

	[SerializeField]
	private TextMeshProUGUI m_finishedTitle;

	[Header("Middle part")]
	[SerializeField]
	private TextMeshProUGUI m_lapTimeTitle;

	[SerializeField]
	private TextMeshProUGUI[] m_lapTimesLabels = new TextMeshProUGUI[3];

	[SerializeField]
	private Image m_playerMedalImage;

	[SerializeField]
	private TextMeshProUGUI m_playerNameLabel;

	[SerializeField]
	private TextMeshProUGUI m_playerTimeLabel;

	[SerializeField]
	private GameObject m_newHighscoreContainer;

	[SerializeField]
	private TextMeshProUGUI m_newHighscoreLabel;

	[SerializeField]
	private TextMeshProUGUI m_cheaterText;

	[SerializeField]
	private Image m_sameLapTimeImage;

	[Header("Right part")]
	[SerializeField]
	[Tooltip("Right part with player best time and time to beat.")]
	private HUDTimeTrialMedalsHD m_timeTrialMedals;

	private bool newRecord;

	public override void Init(int playerId, Camera cam)
	{
		base.Init(playerId, cam);
		HUDInGameHD.TimeTrialResults = this;
	}

	public override void Enter(bool useLastSelection)
	{
		base.Enter(useLastSelection);
		m_newHighscoreContainer.SetActive(newRecord);
		((TMP_Text)m_newHighscoreLabel).text = Localization.instance.Get("HUD_FINISHTIMETRIAL_RECORD");
		newRecord = false;
		m_trackTitle.InitHeaderInfos();
		m_trackTitle.SetTitleText(GetTrackTitleText());
		((TMP_Text)m_finishedTitle).text = Localization.instance.Get("HUD_FINISHRACE_FINISH");
		int index = Singleton<GameConfigurator>.Instance.ChampionShipData.Index;
		int currentTrackIndex = Singleton<GameConfigurator>.Instance.CurrentTrackIndex;
		string startScene = Singleton<GameConfigurator>.Instance.StartScene;
		m_timeTrialMedals.Init(index, currentTrackIndex, startScene, isTimeTrial: true, getOnlineWorldRecord: true);
		InitMidPart();
	}

	public override void OnSubmitAction()
	{
		AskNextMenu(PAGE.REWARDS, this);
	}

	public void SetNewRecord()
	{
		newRecord = true;
	}

	private void InitMidPart()
	{
		RcVehicleRaceStats raceStats = Singleton<GameManager>.Instance.GameMode.GetLocalHumanDriver(0).Kart.RaceStats;
		((TMP_Text)m_lapTimeTitle).text = Localization.instance.Get("TIME_TRIAL_LAP_TIMES");
		for (int i = 0; i < m_lapTimesLabels.Length; i++)
		{
			((TMP_Text)m_lapTimesLabels[i]).text = TimeSpan.FromMilliseconds((double)raceStats.GetLapTime(i)).FormatRaceTime();
		}
		((TMP_Text)m_playerNameLabel).text = Singleton<GameConfigurator>.Instance.GetPlayerConfig().PlayerHandle.Nickname;
		((TMP_Text)m_playerTimeLabel).text = TimeSpan.FromMilliseconds((double)raceStats.GetRaceTime()).FormatRaceTime();
		E_TimeTrialMedal _FromMedal = E_TimeTrialMedal.None;
		TimeTrialGameMode.GetMedalBeaten(ref _FromMedal, 0, out var _);
		m_playerMedalImage.sprite = UISprites.MedalIcons[(int)_FromMedal];
		((Behaviour)m_playerMedalImage).enabled = (Object)(object)m_playerMedalImage.sprite != (Object)null;
		TextMeshProUGUI cheaterText = m_cheaterText;
		if (cheaterText != null)
		{
			((Component)cheaterText).gameObject.SetActive(TimeSpan.FromMilliseconds((double)raceStats.GetRaceTime()).TotalSeconds < 40.0);
		}
		Image sameLapTimeImage = m_sameLapTimeImage;
		if (sameLapTimeImage != null)
		{
			((Component)sameLapTimeImage).gameObject.SetActive(((TMP_Text)m_lapTimesLabels[0]).text == ((TMP_Text)m_lapTimesLabels[1]).text && ((TMP_Text)m_lapTimesLabels[1]).text == ((TMP_Text)m_lapTimesLabels[2]).text);
		}
	}

	private string GetTrackTitleText()
	{
		Localization instance = Localization.instance;
		string format = instance.Get("HUD_DYN_SINGLE_RACE_RESULTS");
		string arg = instance.Get("MENU_TIME_TRIAL");
		return string.Format(format, arg);
	}
}
