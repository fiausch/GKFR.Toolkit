using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class HUDPause : MonoBehaviour
{
	private bool m_bPause;

	private GameObject m_pPanelPauseChampionship;

	private GameObject m_pOptionsPauseChampionship;

	private GameObject m_pButtonRetryChampionship;

	public UILocalize ResumeChampionshipLabel;

	public GameObject WaitingForServerChampionshipLabel;

	public GameObject ResumeChampionshipButton;

	public GameObject PrevButton;

	private GameObject m_pPanelPauseRace;

	public GameObject ResumeRaceButton;

	private GameObject m_pOptionsPauseRace;

	private GameObject m_pChangeTrackRace;

	private GameObject m_pChangeCharacterRace;

	private GameObject m_pRetryRace;

	private GameObject m_pPanelPauseRaceMultiClient;

	public GameObject ResumeRaceMultiClientButton;

	public GameObject WaitingForServerLabel;

	public GameObject OptionsButtonMultiClient;

	private GameObject m_pOptionsPauseRaceMulti;

	private GameObject m_pControlsPanel;

	private GameObject m_oLastPauseBeforeOptions;

	private HUDInGame m_pHudInGame;

	private Kart _Kart;

	private bool m_bEndOfRace;

	public List<UITexturePattern> PuzzlePiecePauseChampionship = new List<UITexturePattern>();

	public List<UITexturePattern> PuzzlePiecePauseRace = new List<UITexturePattern>();

	public List<GameObject> NamePlates = new List<GameObject>();

	private List<string> m_DisconnectedPlayers = new List<string>();

	public Animation DisconnectionMessage;

	public UILabel DisconnectionLabel;

	public GameObject PanelPauseChampionship => m_pPanelPauseChampionship;

	public void Awake()
	{
		m_pPanelPauseChampionship = null;
		m_pPanelPauseRaceMultiClient = null;
		m_pPanelPauseRace = null;
		m_pButtonRetryChampionship = null;
		m_pHudInGame = null;
		m_bEndOfRace = false;
		m_oLastPauseBeforeOptions = null;
		if (Object.op_Implicit((Object)(object)PrevButton))
		{
			PrevButton.SetActive(true);
		}
	}

	public void Start()
	{
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Invalid comparison between Unknown and I4
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Invalid comparison between Unknown and I4
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Invalid comparison between Unknown and I4
		//IL_0292: Unknown result type (might be due to invalid IL or missing references)
		//IL_0299: Invalid comparison between Unknown and I4
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Invalid comparison between Unknown and I4
		//IL_029b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a1: Invalid comparison between Unknown and I4
		m_bPause = false;
		m_pHudInGame = ((Component)this).gameObject.GetComponent<HUDInGame>();
		m_pPanelPauseChampionship = ((Component)((Component)this).transform.Find("Camera/PanelPauseChampionship")).gameObject;
		m_pPanelPauseRace = ((Component)((Component)this).transform.Find("Camera/PanelPauseRace")).gameObject;
		m_pControlsPanel = ((Component)((Component)this).transform.Find("Camera/PanelOptionControles")).gameObject;
		if (Object.op_Implicit((Object)(object)m_pControlsPanel))
		{
			m_pControlsPanel.SetActive(false);
		}
		if ((Object)(object)m_pPanelPauseChampionship != (Object)null)
		{
			m_pButtonRetryChampionship = ((Component)m_pPanelPauseChampionship.transform.Find("PanelButtonsPause/Anchor_Center/ButtonRecommencer")).gameObject;
			m_pOptionsPauseChampionship = ((Component)m_pPanelPauseChampionship.transform.Find("PanelButtonsPause/Anchor_Center/ButtonOptions")).gameObject;
			if (Object.op_Implicit((Object)(object)m_pOptionsPauseChampionship))
			{
				if ((int)Application.platform != 11 && (int)Application.platform != 8)
				{
					m_pOptionsPauseChampionship.SetActive(false);
				}
				if (Singleton<ChallengeManager>.Instance.IsActive)
				{
					m_pButtonRetryChampionship.SetActive(false);
				}
			}
			m_pPanelPauseChampionship.SetActive(false);
		}
		if ((Object)(object)m_pPanelPauseRace != (Object)null)
		{
			m_pOptionsPauseRace = ((Component)m_pPanelPauseRace.transform.Find("PanelButtonsPause/Anchor_Center/ButtonOptions")).gameObject;
			m_pChangeTrackRace = ((Component)m_pPanelPauseRace.transform.Find("PanelButtonsPause/Anchor_Center/ButtonChangerCircuit")).gameObject;
			m_pChangeCharacterRace = ((Component)m_pPanelPauseRace.transform.Find("PanelButtonsPause/Anchor_Center/ButtonChangePersonage")).gameObject;
			m_pRetryRace = ((Component)m_pPanelPauseRace.transform.Find("PanelButtonsPause/Anchor_Center/ButtonRecommencer")).gameObject;
			if (Object.op_Implicit((Object)(object)m_pOptionsPauseRace))
			{
				if ((int)Application.platform != 11 && (int)Application.platform != 8)
				{
					m_pOptionsPauseRace.SetActive(false);
				}
				if (Singleton<GameConfigurator>.Instance.GameModeType == E_GameModeType.TUTORIAL)
				{
					m_pChangeTrackRace.SetActive(false);
					m_pChangeCharacterRace.SetActive(false);
				}
				if (Singleton<ChallengeManager>.Instance.IsActive)
				{
					m_pChangeTrackRace.SetActive(false);
					m_pChangeCharacterRace.SetActive(false);
					m_pRetryRace.SetActive(false);
				}
			}
			m_pPanelPauseRace.SetActive(false);
		}
		m_pPanelPauseRaceMultiClient = ((Component)((Component)this).transform.Find("Camera/PanelPauseRaceMultiClient")).gameObject;
		if (Object.op_Implicit((Object)(object)m_pPanelPauseRaceMultiClient))
		{
			m_pOptionsPauseRaceMulti = ((Component)m_pPanelPauseRaceMultiClient.transform.Find("PanelButtonsPause/Anchor_Center/ButtonOptions")).gameObject;
			if (Object.op_Implicit((Object)(object)m_pOptionsPauseRaceMulti) && (int)Application.platform != 11 && (int)Application.platform != 8)
			{
				m_pOptionsPauseRaceMulti.SetActive(false);
			}
			m_pPanelPauseRaceMultiClient.SetActive(false);
		}
	}

	public void Update()
	{
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Invalid comparison between Unknown and I4
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Invalid comparison between Unknown and I4
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_0219: Invalid comparison between Unknown and I4
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Invalid comparison between Unknown and I4
		if ((Object)(object)DisconnectionMessage != (Object)null && m_DisconnectedPlayers.Count != 0 && !DisconnectionMessage.isPlaying)
		{
			DisconnectionLabel.text = string.Format(Localization.instance.Get("NETWORK_CLIENT_DISCONNECT"), m_DisconnectedPlayers[0]);
			DisconnectionMessage.Play("CartoucheMulti");
			m_DisconnectedPlayers.RemoveAt(0);
		}
		if (m_bEndOfRace || m_pHudInGame.EndHUDDisplayed || Singleton<GameManager>.Instance.GameMode.GameState == E_GameState.Tutorial)
		{
			return;
		}
		foreach (Driver value in Singleton<GameManager>.Instance.GameMode.Drivers.Values)
		{
			if (!value.IsHuman || Singleton<InputManager>.Instance.GetAction(value.LocalHumanId, EAction.Pause) != 1f)
			{
				continue;
			}
			if (!m_bPause)
			{
				_Kart = value.Kart;
				if (Object.op_Implicit((Object)(object)Singleton<GameManager>.Instance.SoundManager))
				{
					Singleton<GameManager>.Instance.SoundManager.PlaySound(ERaceSounds.Pause);
					if (Object.op_Implicit((Object)(object)_Kart))
					{
						KartSound kartSound = _Kart.KartSound;
						if (Object.op_Implicit((Object)(object)kartSound))
						{
							kartSound.PauseSounds(_Pause: true);
						}
					}
				}
				if (Singleton<GameConfigurator>.Instance.GameModeType == E_GameModeType.CHAMPIONSHIP)
				{
					if ((Object)(object)m_pPanelPauseChampionship != (Object)null)
					{
						m_pPanelPauseChampionship.SetActive(true);
						if (Object.op_Implicit((Object)(object)m_pOptionsPauseChampionship) && (int)Application.platform != 11 && (int)Application.platform != 8)
						{
							m_pOptionsPauseChampionship.SetActive(false);
						}
						else
						{
							m_pOptionsPauseChampionship.SetActive(true);
						}
						ResumeChampionshipLabel.key = "HUD_PAUSE_RESUME";
						WaitingForServerChampionshipLabel.SetActive(false);
						ShowPuzzlePiece(bChampionship: true);
						Pause();
						NeedToShowRetry();
					}
				}
				else
				{
					if ((Object)(object)m_pPanelPauseRace != (Object)null)
					{
						m_pPanelPauseRace.SetActive(true);
						if (Object.op_Implicit((Object)(object)m_pOptionsPauseRace) && (int)Application.platform != 11 && (int)Application.platform != 8)
						{
							m_pOptionsPauseRace.SetActive(false);
						}
						ShowPuzzlePiece(bChampionship: false);
					}
					Pause();
				}
				if (m_bPause)
				{
					Time.timeScale = 0f;
				}
			}
			else
			{
				Unpause();
				if (Time.timeScale == 1f && Singleton<GameConfigurator>.Instance.GameModeType == E_GameModeType.TUTORIAL && !((TutorialGameMode)Singleton<GameManager>.Instance.GameMode).InstructionShown)
				{
					Time.timeScale = 0f;
				}
			}
		}
	}

	public void NeedToShowRetry()
	{
		m_pButtonRetryChampionship.SetActive(false);
	}

	public void ShowEndOfRace()
	{
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Invalid comparison between Unknown and I4
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Invalid comparison between Unknown and I4
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Invalid comparison between Unknown and I4
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Invalid comparison between Unknown and I4
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Invalid comparison between Unknown and I4
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Invalid comparison between Unknown and I4
		m_bEndOfRace = true;
		if (Singleton<GameConfigurator>.Instance.GameModeType == E_GameModeType.CHAMPIONSHIP)
		{
			NeedToShowRetry();
			if (Singleton<GameConfigurator>.Instance.CurrentTrackIndex < Singleton<GameConfigurator>.Instance.ChampionShipData.Tracks.Length)
			{
				ResumeChampionshipLabel.key = "HUD_QUITCHAMPIONSHIP_CIRCUITSUIVANT";
				ResumeChampionshipButton.SetActive(true);
				WaitingForServerChampionshipLabel.SetActive(false);
				if (Object.op_Implicit((Object)(object)m_pOptionsPauseChampionship) && (int)Application.platform != 11 && (int)Application.platform != 8)
				{
					m_pOptionsPauseChampionship.SetActive(false);
				}
				else
				{
					m_pOptionsPauseChampionship.SetActive(true);
				}
				PrevButton.SetActive(true);
			}
			else
			{
				ResumeChampionshipLabel.key = "HUD_QUITCHAMPIONSHIP_RESULTS";
				ResumeChampionshipButton.SetActive(true);
				WaitingForServerChampionshipLabel.SetActive(false);
				if (Object.op_Implicit((Object)(object)m_pOptionsPauseChampionship) && (int)Application.platform != 11 && (int)Application.platform != 8)
				{
					m_pOptionsPauseChampionship.SetActive(false);
				}
				else
				{
					m_pOptionsPauseChampionship.SetActive(true);
				}
			}
			m_pPanelPauseChampionship.SetActive(true);
			ShowPuzzlePiece(bChampionship: true);
		}
		else if ((Object)(object)m_pPanelPauseRace != (Object)null)
		{
			m_pPanelPauseRace.SetActive(true);
			if (Object.op_Implicit((Object)(object)m_pOptionsPauseRace) && (int)Application.platform != 11 && (int)Application.platform != 8)
			{
				m_pOptionsPauseRace.SetActive(false);
			}
			ShowPuzzlePiece(bChampionship: false);
			ResumeRaceButton.SetActive(false);
		}
	}

	public void Pause()
	{
		m_bPause = true;
		if ((Object)(object)m_pHudInGame != (Object)null)
		{
			m_pHudInGame.Pause(_Pause: true);
		}
	}

	public void Unpause()
	{
		if (!m_bPause)
		{
			return;
		}
		if (Object.op_Implicit((Object)(object)m_pControlsPanel) && m_pControlsPanel.activeSelf)
		{
			OnBackOptions();
		}
		if ((Object)(object)m_pPanelPauseChampionship != (Object)null)
		{
			m_pPanelPauseChampionship.SetActive(false);
		}
		if ((Object)(object)m_pPanelPauseRace != (Object)null)
		{
			m_pPanelPauseRace.SetActive(false);
		}
		if ((Object)(object)m_pPanelPauseRaceMultiClient != (Object)null)
		{
			m_pPanelPauseRaceMultiClient.SetActive(false);
		}
		m_bPause = false;
		Time.timeScale = 1f;
		if (Object.op_Implicit((Object)(object)_Kart))
		{
			KartSound kartSound = _Kart.KartSound;
			if (Object.op_Implicit((Object)(object)kartSound))
			{
				kartSound.PauseSounds(_Pause: false);
			}
		}
		if ((Object)(object)m_pHudInGame != (Object)null)
		{
			m_pHudInGame.Pause(_Pause: false);
		}
		if (Object.op_Implicit((Object)(object)Singleton<GameManager>.Instance.SoundManager))
		{
			Singleton<GameManager>.Instance.SoundManager.PlaySound(ERaceSounds.Pause);
		}
	}

	public void OnRetry()
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		if (!m_bEndOfRace)
		{
			Unpause();
		}
		else
		{
			if (Singleton<GameConfigurator>.Instance.GameModeType == E_GameModeType.CHAMPIONSHIP)
			{
				Singleton<GameConfigurator>.Instance.CurrentTrackIndex--;
			}
			m_bEndOfRace = false;
		}
		if (Singleton<GameConfigurator>.Instance.GameModeType == E_GameModeType.CHAMPIONSHIP)
		{
			Singleton<GameConfigurator>.Instance.RestartChampionShipRace();
		}
		else
		{
			Singleton<GameConfigurator>.Instance.RankingManager.RestartRace();
		}
		Scene activeScene = SceneManager.GetActiveScene();
		LoadingManager.LoadLevel(activeScene.name.Split(new char[1] { '_' })[0]);
	}

	public void OnQuit()
	{
		Unpause();
		GkNetMgr.Instance.Disconnect();
		Singleton<GameConfigurator>.Instance.MenuToLaunch = EMenus.MENU_WELCOME;
		LoadingManager.LoadLevel("MenuRoot");
	}

	public void OnChangeCharacter()
	{
		Unpause();
		Singleton<GameConfigurator>.Instance.MenuToLaunch = EMenus.MENU_SELECT_KART;
		LoadingManager.LoadLevel("MenuRoot");
	}

	public void OnChangeTrack()
	{
		Unpause();
		Singleton<GameConfigurator>.Instance.MenuToLaunch = EMenus.MENU_SELECT_TRACK;
		LoadingManager.LoadLevel("MenuRoot");
	}

	public void OnResume()
	{
		if (m_bEndOfRace)
		{
			if (Singleton<GameConfigurator>.Instance.GameModeType == E_GameModeType.CHAMPIONSHIP)
			{
				if (Singleton<GameConfigurator>.Instance.CurrentTrackIndex < Singleton<GameConfigurator>.Instance.ChampionShipData.Tracks.Length)
				{
					GameManager.StartNextChampionshipRace();
					return;
				}
				Singleton<GameManager>.Instance.GameMode.SetGameState(E_GameState.Podium);
				m_pPanelPauseChampionship.SetActive(false);
			}
			else
			{
				Unpause();
				if (Time.timeScale == 1f && Singleton<GameConfigurator>.Instance.GameModeType == E_GameModeType.TUTORIAL && !((TutorialGameMode)Singleton<GameManager>.Instance.GameMode).InstructionShown)
				{
					Time.timeScale = 0f;
				}
			}
		}
		else
		{
			Unpause();
			if (Time.timeScale == 1f && Singleton<GameConfigurator>.Instance.GameModeType == E_GameModeType.TUTORIAL && !((TutorialGameMode)Singleton<GameManager>.Instance.GameMode).InstructionShown)
			{
				Time.timeScale = 0f;
			}
		}
	}

	public void ShowPuzzlePiece(bool bChampionship)
	{
		if (Singleton<GameConfigurator>.Instance.GameModeType == E_GameModeType.TIME_TRIAL)
		{
			for (int i = 0; i < PuzzlePiecePauseRace.Count; i++)
			{
				((Component)PuzzlePiecePauseRace[i]).gameObject.SetActive(false);
			}
			return;
		}
		List<UITexturePattern> list = (bChampionship ? PuzzlePiecePauseChampionship : PuzzlePiecePauseRace);
		string startScene = Singleton<GameConfigurator>.Instance.StartScene;
		for (int j = 0; j < list.Count; j++)
		{
			string piece = startScene + "_" + j;
			list[j].ChangeTexture(Singleton<GameSaveManager>.Instance.IsPuzzlePieceUnlocked(piece) ? 1 : 0);
		}
	}

	public void OnBackOptions()
	{
		if (Object.op_Implicit((Object)(object)m_pControlsPanel))
		{
			HUDOptions component = m_pControlsPanel.GetComponent<HUDOptions>();
			if (Object.op_Implicit((Object)(object)component))
			{
				component.SaveSensibility();
			}
			m_pControlsPanel.SetActive(false);
		}
		if (Object.op_Implicit((Object)(object)m_oLastPauseBeforeOptions))
		{
			m_oLastPauseBeforeOptions.SetActive(true);
		}
	}

	public void OnOptions()
	{
		if (Object.op_Implicit((Object)(object)m_pControlsPanel))
		{
			m_pControlsPanel.SetActive(true);
			if (m_pPanelPauseChampionship.activeSelf)
			{
				m_oLastPauseBeforeOptions = m_pPanelPauseChampionship;
			}
			else if (m_pPanelPauseRace.activeSelf)
			{
				m_oLastPauseBeforeOptions = m_pPanelPauseRace;
			}
			else if (Object.op_Implicit((Object)(object)m_pPanelPauseRaceMultiClient))
			{
				m_oLastPauseBeforeOptions = m_pPanelPauseRaceMultiClient;
			}
			if (Object.op_Implicit((Object)(object)m_oLastPauseBeforeOptions))
			{
				m_oLastPauseBeforeOptions.SetActive(false);
			}
		}
	}

	public void CreateNamePlates()
	{
	}

	public void RemoveNamePlate(Kart K)
	{
		for (int i = 0; i < NamePlates.Count; i++)
		{
			if ((Object)(object)NamePlates[i].transform.parent == (Object)(object)K.Transform)
			{
				NamePlates[i].SetActive(false);
			}
		}
	}

	public void OnApplicationPause(bool goingPause)
	{
		Debug.Log((object)("OnApplicationPause + " + goingPause));
		if (goingPause || LoadingManager.IsLoading())
		{
			return;
		}
		if (m_bPause)
		{
			if (Object.op_Implicit((Object)(object)_Kart))
			{
				KartSound kartSound = _Kart.KartSound;
				if (Object.op_Implicit((Object)(object)kartSound))
				{
					kartSound.PauseSounds(_Pause: true);
				}
			}
			return;
		}
		foreach (Driver value in Singleton<GameManager>.Instance.GameMode.Drivers.Values)
		{
			if (value.IsHuman)
			{
				Singleton<InputManager>.Instance.SetAction(value.LocalHumanId, EAction.Pause, 1f);
				break;
			}
		}
	}
}
