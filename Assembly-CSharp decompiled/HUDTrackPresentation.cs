using System;
using System.Collections.Generic;
using Aube.Relays;
using Rewired;
using UnityEngine;

public class HUDTrackPresentation : MonoBehaviour
{
	public GameObject PanelChallenge;

	public GameObject PanelTimeTrial;

	public UILabel TrackName;

	public UITexturePattern GameModeSprite;

	public UITexturePattern DifficultySprite;

	public UITexturePattern ChampionshipIcon;

	public UILabel NetworkSynchro;

	public GameObject Valid;

	private UITexturePattern ValidTexture;

	public UISprite MedalIcon;

	public UILabel MedalTime;

	public UILabel BestTime;

	public UILabel ChallengeFirstObjective;

	public UILabel ChallengeSecondObjective;

	private bool m_hasGoButtonBeenClicked;

	public GameObject MedalPanel;

	public List<GameObject> PuzzleGO = new List<GameObject>();

	private List<UITexturePattern> m_PuzzlePiece = new List<UITexturePattern>();

	public UILabel m_oTimerLabel;

	private Relay m_startRaceButtonClickedRelay = new Relay();

	public void Start()
	{
		InitValidButton();
		if ((Object)(object)Valid != (Object)null)
		{
			ValidTexture = Valid.GetComponent<UITexturePattern>();
		}
		if ((Object)(object)m_oTimerLabel != (Object)null)
		{
			((Behaviour)m_oTimerLabel).enabled = false;
		}
		foreach (GameObject item in PuzzleGO)
		{
			UITexturePattern component = item.GetComponent<UITexturePattern>();
			m_PuzzlePiece.Add(component);
		}
		((Component)NetworkSynchro).gameObject.SetActive(false);
		if ((Object)(object)Singleton<GameConfigurator>.Instance.ChampionShipData != (Object)null)
		{
			ChampionshipIcon.ChangeTexture(Singleton<GameConfigurator>.Instance.ChampionShipData.Index);
			if (Singleton<GameConfigurator>.Instance.GameModeType == E_GameModeType.CHAMPIONSHIP)
			{
				TrackName.text = string.Format(Localization.instance.Get("HUD_DYN_CHAMPIONSHIP_ROUND"), Singleton<GameConfigurator>.Instance.ChampionShipData.ChampionShipName, Singleton<GameConfigurator>.Instance.CurrentTrackIndex + 1);
			}
			else
			{
				TrackName.text = Singleton<GameConfigurator>.Instance.ChampionShipData.TracksName[Singleton<GameConfigurator>.Instance.CurrentTrackIndex];
			}
		}
		DifficultySprite.ChangeTexture((int)Singleton<GameConfigurator>.Instance.Difficulty);
		PanelChallenge.NullSafe((GameObject p) =>
		{
			p.SetActive(false);
		});
		PanelTimeTrial.NullSafe((GameObject p) =>
		{
			p.SetActive(false);
		});
		if (Singleton<ChallengeManager>.Instance.IsActive)
		{
			string _First = "";
			string _Second = "";
			Singleton<ChallengeManager>.Instance.GetLocalizedObjectives(out _First, out _Second);
			ChallengeFirstObjective.text = _First;
			ChallengeSecondObjective.text = _Second;
			PanelChallenge.NullSafe((GameObject p) =>
			{
				p.SetActive(true);
			});
		}
		switch (Singleton<GameConfigurator>.Instance.GameModeType)
		{
		case E_GameModeType.TIME_TRIAL:
		{
			if ((Object)(object)GameModeSprite != (Object)null)
			{
				GameModeSprite.ChangeTexture(2);
			}
			PanelTimeTrial.NullSafe((GameObject p) =>
			{
				p.SetActive(true);
			});
			string startScene2 = Singleton<GameConfigurator>.Instance.StartScene;
			string time = "";
			Singleton<GameSaveManager>.Instance.GetTimeTrialRecord(startScene2, ref time);
			BestTime.text = time;
			TimeTrialConfig timeToBeatFromTrack = TimeTrialConfigsContainer.GetTimeToBeatFromTrack(LoadingManager.LevelToLoad);
			switch (Singleton<GameSaveManager>.Instance.GetMedal(startScene2, isChallenge: true))
			{
			case E_TimeTrialMedal.Platinium:
				MedalPanel.SetActive(false);
				break;
			case E_TimeTrialMedal.Gold:
				MedalTime.text = TimeSpan.FromMilliseconds((double)timeToBeatFromTrack.Platinium).FormatRaceTime();
				MedalIcon.spriteName = "icon_medal_platinum";
				break;
			case E_TimeTrialMedal.Silver:
				MedalTime.text = TimeSpan.FromMilliseconds((double)timeToBeatFromTrack.Gold).FormatRaceTime();
				MedalIcon.spriteName = "icon_medal_gold";
				break;
			case E_TimeTrialMedal.Bronze:
				MedalTime.text = TimeSpan.FromMilliseconds((double)timeToBeatFromTrack.Silver).FormatRaceTime();
				MedalIcon.spriteName = "icon_medal_silver";
				break;
			case E_TimeTrialMedal.None:
				MedalTime.text = TimeSpan.FromMilliseconds((double)timeToBeatFromTrack.Bronze).FormatRaceTime();
				MedalIcon.spriteName = "icon_medal_bronze";
				break;
			}
			{
				foreach (GameObject item2 in PuzzleGO)
				{
					item2.SetActive(false);
				}
				break;
			}
		}
		case E_GameModeType.CHAMPIONSHIP:
		{
			if ((Object)(object)GameModeSprite != (Object)null)
			{
				GameModeSprite.ChangeTexture(0);
			}
			string startScene4 = Singleton<GameConfigurator>.Instance.StartScene;
			for (int num3 = 0; num3 < m_PuzzlePiece.Count; num3++)
			{
				string piece3 = startScene4 + "_" + num3;
				m_PuzzlePiece[num3].ChangeTexture(Singleton<GameSaveManager>.Instance.IsPuzzlePieceUnlocked(piece3) ? 1 : 0);
			}
			break;
		}
		case E_GameModeType.SINGLE:
		{
			if ((Object)(object)GameModeSprite != (Object)null)
			{
				GameModeSprite.ChangeTexture(1);
			}
			string startScene3 = Singleton<GameConfigurator>.Instance.StartScene;
			for (int num2 = 0; num2 < m_PuzzlePiece.Count; num2++)
			{
				string piece2 = startScene3 + "_" + num2;
				m_PuzzlePiece[num2].ChangeTexture(Singleton<GameSaveManager>.Instance.IsPuzzlePieceUnlocked(piece2) ? 1 : 0);
			}
			break;
		}
		default:
		{
			string startScene = Singleton<GameConfigurator>.Instance.StartScene;
			for (int num = 0; num < m_PuzzlePiece.Count; num++)
			{
				string piece = startScene + "_" + num;
				m_PuzzlePiece[num].ChangeTexture(Singleton<GameSaveManager>.Instance.IsPuzzlePieceUnlocked(piece) ? 1 : 0);
			}
			break;
		}
		}
	}

	public void Update()
	{
		foreach (Player player in ReInput.players.Players)
		{
			if (player.GetButtonDown("Submit"))
			{
				OnValid();
			}
		}
	}

	public void OnValid()
	{
		if (m_hasGoButtonBeenClicked)
		{
			return;
		}
		m_hasGoButtonBeenClicked = true;
		if (GkNetMgr.Instance.IsConnected)
		{
			ValidTexture.ChangeTexture(1);
			((Component)NetworkSynchro).gameObject.SetActive(true);
			if (!GkNetMgr.Instance.IsMasterClient)
			{
				NetworkSynchro.text = Localization.instance.Get("NETWORK_WAITING_SERVER");
			}
			else
			{
				NetworkSynchro.text = Localization.instance.Get("NETWORK_WAITING_CLIENTS");
			}
		}
		m_startRaceButtonClickedRelay.Dispatch();
	}

	public void ShowStartRaceButton(bool show)
	{
		InitValidButton();
		Valid.SetActive(show);
	}

	public void SetTimer(int time)
	{
		((Behaviour)m_oTimerLabel).enabled = true;
		m_oTimerLabel.text = time.ToString();
	}

	public void RegisterStartRaceButtonClick(Action callback, bool register)
	{
		m_startRaceButtonClickedRelay.RegisterListener(callback, register);
	}

	private void InitValidButton()
	{
		if ((Object)(object)Valid == (Object)null)
		{
			Valid = ((Component)((Component)this).transform.FindInHierarchy("Valid")).gameObject;
		}
	}
}
