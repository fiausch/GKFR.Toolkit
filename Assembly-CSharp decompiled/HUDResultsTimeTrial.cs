using Aube;
using UnityEngine;

public class HUDResultsTimeTrial : MonoBehaviour
{
	public GameObject[] Medals;

	public UILabel TrackName;

	public UILabel Summary;

	public UILabel MedalEarned;

	public UITexturePattern DifficultyIcon;

	public UITexturePattern ChampionshipIcon;

	public GameObject GUIMedalEarned;

	public GameObject FacebookButton;

	private E_TimeTrialMedal m_ePreviousMedal;

	private bool m_bDeferedDisplay;

	private E_TimeTrialMedal CurrMedal;

	public void SetPreviousMedal(E_TimeTrialMedal Medal)
	{
		m_ePreviousMedal = Medal;
	}

	public void Start()
	{
		for (int i = 0; i < Medals.Length; i++)
		{
			Medals[i].SetActive(i <= (int)(m_ePreviousMedal - 1));
		}
		string startScene = Singleton<GameConfigurator>.Instance.StartScene;
		CurrMedal = Singleton<GameSaveManager>.Instance.GetMedal(startScene, isChallenge: false);
		if (m_ePreviousMedal < CurrMedal)
		{
			m_bDeferedDisplay = true;
			m_ePreviousMedal++;
			MedalEarned.text = string.Format(Localization.instance.Get("MENU_REWARDS_TIME_TRIAL_MEDAL"), Localization.instance.Get("MENU_REWARDS_MEDAL" + (int)CurrMedal));
			Summary.text = Localization.instance.Get("HUD_FINISHRACE_FINISHFIRST");
		}
		ChampionshipIcon.ChangeTexture(Singleton<GameConfigurator>.Instance.ChampionShipData.Index);
		DifficultyIcon.ChangeTexture((int)Singleton<GameConfigurator>.Instance.Difficulty);
		if ((Object)(object)Singleton<GameConfigurator>.Instance.ChampionShipData != (Object)null)
		{
			TrackName.text = Singleton<GameConfigurator>.Instance.ChampionShipData.TracksName[Singleton<GameConfigurator>.Instance.CurrentTrackIndex];
		}
		FacebookButton.SetActive(false);
	}

	public void Update()
	{
		if (m_bDeferedDisplay)
		{
			if (!Medals[(int)(m_ePreviousMedal - 1)].activeSelf)
			{
				Medals[(int)(m_ePreviousMedal - 1)].SetActive(true);
				Medals[(int)(m_ePreviousMedal - 1)].GetComponent<Animation>().Play();
			}
			if (m_ePreviousMedal >= CurrMedal)
			{
				m_bDeferedDisplay = false;
			}
			if (!Medals[(int)(m_ePreviousMedal - 1)].GetComponent<Animation>().isPlaying)
			{
				m_ePreviousMedal++;
			}
		}
	}

	public void OnFacebook()
	{
		if ((Object)(object)Aube.Singleton<EntryPoint>.Instance != (Object)null)
		{
			string text = "";
			int currMedal = (int)CurrMedal;
			string startScene = Singleton<GameConfigurator>.Instance.StartScene;
			string time = "";
			Singleton<GameSaveManager>.Instance.GetTimeTrialRecord(startScene, ref time);
			text = string.Format(Localization.instance.Get("FB_TIMETRIAL_TITLE_" + currMedal), Localization.instance.Get("MENU_REWARDS_MEDAL" + (int)CurrMedal), Singleton<GameConfigurator>.Instance.ChampionShipData.TracksName[Singleton<GameConfigurator>.Instance.CurrentTrackIndex]);
			string sDescription = string.Format(Localization.instance.Get("FB_TIMETRIAL_DESCRIPTION"), time);
			Aube.Singleton<EntryPoint>.Instance.OnFacebook(text, sDescription);
		}
	}
}
