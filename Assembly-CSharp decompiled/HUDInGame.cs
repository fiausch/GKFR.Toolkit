using System;
using System.Collections;
using UnityEngine;

public class HUDInGame : MonoBehaviour
{
	public float ChampResultNextButtonDelay = 5f;

	private float m_fDelayNext = 0.3f;

	private GameObject m_pHudTrackPresentation;

	private GameObject m_pHudChallenge;

	private GameObject m_pHudEndChampionShipRace;

	private GameObject m_pHudEndChampionShipRank;

	private GameObject _nextButton;

	private GameObject m_pHudEndSingleRace;

	private GameObject m_pHhudEndTimeTrialRace1;

	private GameObject m_pHudEndTimeTrialRace2;

	private GameObject m_pHudTimeTrialResults;

	private GameObject m_pHudMiniMap;

	private GameObject _hudChampionShipResult;

	private HUDTrackPresentation m_pHudTrackPresentationComp;

	private HUDEndChampionsShipRace m_pHudEndChampionshipRaceComp;

	private HUDEndSingleRace m_pHudEndSingleRaceComp;

	private HUDEndTimeTrial m_pHudEndTimeTrialComp;

	private HUDEndTimeTrialMedal m_pHudEndTimeTrialMedalComp;

	private HUDResultsTimeTrial m_pHudTimeTrialResultsComp;

	private HUDPause m_pHudPauseComp;

	private bool m_bEndChampionshipSecond;

	private bool m_bNeedToEnterFinishRace;

	private bool m_bEndHUDDisplayed;

	private bool m_bFinishLineCrossed;

	private bool m_needDisplayResults;

	private HUDMiniMap _hudMiniMapComp;

	private bool m_bDelayTrackPresentation;

	private float _deferNextDisplayTimer;

	private bool _deferNextDisplay;

	private EndRaceGameState m_pState;

	public Driver Driver { get; set; }

	public EndRaceGameState EndState
	{
		set
		{
			m_pState = value;
		}
	}

	public HUDPause HUDPause => m_pHudPauseComp;

	public HUDMiniMap HudMiniMapComp => _hudMiniMapComp;

	public HUDTrackPresentation TrackPresentation => m_pHudTrackPresentationComp;

	public HUDEndChampionsShipRace EndChampionshipRace => m_pHudEndChampionshipRaceComp;

	public HUDEndSingleRace HUDEndSingleRace => m_pHudEndSingleRaceComp;

	public HUDEndTimeTrial HUDEndTimeTrial => m_pHudEndTimeTrialComp;

	public HUDResultsTimeTrial HUDTimeTrialResults => m_pHudTimeTrialResultsComp;

	public HUDEndTimeTrialMedal HUDEndTimeTrial2 => m_pHudEndTimeTrialMedalComp;

	public GameObject HudEndChampionshipRace => m_pHudEndChampionShipRace;

	public GameObject HudEndChampionshipRank => m_pHudEndChampionShipRank;

	public GameObject NextButton => _nextButton;

	public bool FinishLineCrossed => m_bFinishLineCrossed;

	public bool EndHUDDisplayed => m_bEndHUDDisplayed;

	public GameObject HUDPodium => _hudChampionShipResult;

	private void Awake()
	{
		m_pHudEndChampionShipRace = null;
		m_pHudEndChampionShipRank = null;
		m_pHhudEndTimeTrialRace1 = null;
		m_pHudEndTimeTrialRace2 = null;
		m_pHudTimeTrialResults = null;
		m_pHudTrackPresentation = null;
		m_pHudChallenge = null;
		m_bEndChampionshipSecond = false;
		HUDNextButton.OnNextClick = (Action)Delegate.Combine(HUDNextButton.OnNextClick, new Action(DoNext));
		m_pHudTrackPresentation = ((Component)((Component)this).transform.FindInHierarchy("PanelTrackPresentation")).gameObject;
		m_pHudChallenge = ((Component)((Component)this).transform.FindInHierarchy("PanelResultatsChallenge")).gameObject;
		m_pHudPauseComp = ((Component)this).gameObject.GetComponent<HUDPause>();
		m_pHudTrackPresentationComp = m_pHudTrackPresentation.GetComponent<HUDTrackPresentation>();
		m_pHudEndChampionShipRace = ((Component)((Component)this).transform.FindInHierarchy("PanelEndChampionship1")).gameObject;
		m_pHudEndChampionshipRaceComp = m_pHudEndChampionShipRace.GetComponent<HUDEndChampionsShipRace>();
		m_pHudEndChampionshipRaceComp.Init();
		m_pHudEndChampionShipRank = ((Component)((Component)this).transform.FindInHierarchy("PanelEndChampionship2")).gameObject;
		m_pHudEndChampionShipRank.GetComponent<HUDChampionsShipRanking>().Init();
		m_pHudEndSingleRace = ((Component)((Component)this).transform.FindInHierarchy("PanelEndRace")).gameObject;
		m_pHudEndSingleRaceComp = m_pHudEndSingleRace.GetComponent<HUDEndSingleRace>();
		m_pHudEndSingleRaceComp.Init();
		m_pHhudEndTimeTrialRace1 = ((Component)((Component)this).transform.FindInHierarchy("PanelEndTimeTrial1")).gameObject;
		m_pHudEndTimeTrialRace2 = ((Component)((Component)this).transform.FindInHierarchy("PanelEndTimeTrial2")).gameObject;
		m_pHudTimeTrialResults = ((Component)((Component)this).transform.FindInHierarchy("PanelResultatsTimeTrial")).gameObject;
		m_pHudEndTimeTrialComp = m_pHhudEndTimeTrialRace1.GetComponent<HUDEndTimeTrial>();
		m_pHudTimeTrialResultsComp = m_pHudTimeTrialResults.GetComponent<HUDResultsTimeTrial>();
		m_pHudEndTimeTrialMedalComp = m_pHudEndTimeTrialRace2.GetComponent<HUDEndTimeTrialMedal>();
		_hudChampionShipResult = ((Component)((Component)this).transform.FindInHierarchy("PanelResultatsChampionnat")).gameObject;
		_nextButton = ((Component)((Component)this).transform.FindInHierarchy("PanelButtonNext")).gameObject;
		m_pHudMiniMap = ((Component)((Component)this).transform.FindInHierarchy("PanelMiniMap")).gameObject;
		_hudMiniMapComp = m_pHudMiniMap.GetComponent<HUDMiniMap>();
		m_bNeedToEnterFinishRace = false;
	}

	private void Start()
	{
		m_pHudEndChampionShipRace.SetActive(false);
		m_pHudEndChampionShipRank.SetActive(false);
		m_pHudEndSingleRace.SetActive(false);
		m_pHhudEndTimeTrialRace1.SetActive(false);
		m_pHudEndTimeTrialRace2.SetActive(false);
		m_pHudTimeTrialResults.SetActive(false);
		_hudChampionShipResult.SetActive(false);
		_nextButton.SetActive(false);
		m_pHudTrackPresentation.SetActive(false);
		m_pHudChallenge.SetActive(false);
		m_pHudMiniMap.SetActive(false);
	}

	private void OnDestroy()
	{
		HUDNextButton.OnNextClick = (Action)Delegate.Remove(HUDNextButton.OnNextClick, new Action(DoNext));
	}

	public void EnterTrackPresentation()
	{
		m_bDelayTrackPresentation = true;
	}

	public void ExitTrackPresentation()
	{
		m_pHudTrackPresentation.SetActive(false);
	}

	public void EnterFinishRace()
	{
		m_bNeedToEnterFinishRace = true;
		m_bFinishLineCrossed = true;
		m_needDisplayResults = true;
	}

	public void StartRace()
	{
		bool flag = Singleton<GameConfigurator>.Instance.GameModeType != E_GameModeType.TIME_TRIAL && Singleton<GameConfigurator>.Instance.GameModeType != E_GameModeType.TUTORIAL;
		if (flag)
		{
			_hudMiniMapComp.StartRace();
		}
		m_pHudMiniMap.SetActive(flag);
	}

	public void ShowEndTutorialHUD()
	{
		if (Singleton<GameConfigurator>.Instance.GameModeType == E_GameModeType.TUTORIAL && ((TutorialGameMode)Singleton<GameManager>.Instance.GameMode).TutorialState == ETutorialState.End)
		{
			m_pHudMiniMap.SetActive(true);
		}
	}

	public void Pause(bool _Pause)
	{
		if (Singleton<GameManager>.Instance.GameMode.GameState == E_GameState.Result)
		{
			if (Singleton<GameConfigurator>.Instance.GameModeType == E_GameModeType.CHAMPIONSHIP)
			{
				if (!m_bEndChampionshipSecond)
				{
					m_pHudEndChampionShipRace.SetActive(!_Pause);
				}
				else
				{
					m_pHudEndChampionShipRank.SetActive(!_Pause);
				}
			}
			else if (Singleton<GameConfigurator>.Instance.GameModeType == E_GameModeType.SINGLE)
			{
				m_pHudEndSingleRace.SetActive(!_Pause);
			}
			_nextButton.SetActive(!_Pause);
		}
		else if (Singleton<GameManager>.Instance.GameMode.GameState == E_GameState.TrackPresentation)
		{
			m_pHudTrackPresentation.SetActive(!_Pause);
		}
		else
		{
			if (FinishLineCrossed)
			{
				return;
			}
			foreach (Driver value in Singleton<GameManager>.Instance.GameMode.Drivers.Values)
			{
				_ = value;
			}
			m_pHudMiniMap.SetActive(Singleton<GameConfigurator>.Instance.GameModeType != E_GameModeType.TIME_TRIAL && !_Pause);
		}
	}

	public void EndRace()
	{
		m_bEndHUDDisplayed = true;
		m_pHudMiniMap.SetActive(false);
		switch (Singleton<GameConfigurator>.Instance.GameModeType)
		{
		case E_GameModeType.CHAMPIONSHIP:
			m_pHudEndChampionShipRace.SetActive(true);
			break;
		case E_GameModeType.SINGLE:
			m_pHudEndSingleRace.SetActive(true);
			break;
		case E_GameModeType.TIME_TRIAL:
			m_pHhudEndTimeTrialRace1.SetActive(true);
			break;
		}
	}

	public void DoNext()
	{
		((MonoBehaviour)this).StartCoroutine(Next());
	}

	private IEnumerator Next()
	{
		if (m_pHudChallenge.activeSelf)
		{
			if (Singleton<GameConfigurator>.Instance.GameModeType == E_GameModeType.CHAMPIONSHIP && Singleton<ChallengeManager>.Instance.Success)
			{
				Singleton<GameManager>.Instance.GameMode.SetGameState(E_GameState.Podium);
				m_pHudChallenge.SetActive(false);
				_nextButton.SetActive(false);
			}
			else
			{
				LoadingManager.LoadLevel("MenuRoot");
			}
		}
		else if (m_needDisplayResults)
		{
			m_needDisplayResults = false;
			m_pState?.GoToResults();
		}
		else if (Singleton<GameConfigurator>.Instance.GameModeType == E_GameModeType.CHAMPIONSHIP)
		{
			if (m_pHudEndChampionShipRank.activeSelf)
			{
				m_pHudEndChampionShipRank.SetActive(false);
				_nextButton.SetActive(false);
				yield return (object)new WaitForSeconds(m_fDelayNext);
				if (Singleton<GameManager>.Instance.GameMode.GameState != E_GameState.Podium)
				{
					ShowEndOfRace();
				}
			}
			else if (m_pHudEndChampionShipRace.activeSelf)
			{
				m_bEndChampionshipSecond = true;
				m_pHudEndChampionShipRace.SetActive(false);
				yield return (object)new WaitForSeconds(m_fDelayNext);
				if (Singleton<GameManager>.Instance.GameMode.GameState != E_GameState.Podium)
				{
					m_pHudEndChampionShipRank.SetActive(true);
					m_pHudEndChampionShipRank.GetComponent<HUDChampionsShipRanking>().FillPositions();
				}
			}
			else
			{
				GameManager.StartNextChampionshipRace();
			}
		}
		else if (Singleton<GameConfigurator>.Instance.GameModeType == E_GameModeType.TIME_TRIAL)
		{
			if (m_pHudTimeTrialResults.activeSelf)
			{
				m_pHudTimeTrialResults.SetActive(false);
				_nextButton.SetActive(false);
				yield return (object)new WaitForSeconds(m_fDelayNext);
				ShowEndOfRace();
			}
			else if (m_pHudEndTimeTrialRace2.activeSelf)
			{
				m_pHudEndTimeTrialRace2.SetActive(false);
				yield return (object)new WaitForSeconds(m_fDelayNext);
				m_pHudTimeTrialResults.SetActive(true);
			}
			else if (m_pHhudEndTimeTrialRace1.activeSelf)
			{
				m_bEndChampionshipSecond = true;
				m_pHhudEndTimeTrialRace1.SetActive(false);
				yield return (object)new WaitForSeconds(m_fDelayNext);
				m_pHudEndTimeTrialRace2.SetActive(true);
			}
		}
		else if (Singleton<GameConfigurator>.Instance.GameModeType == E_GameModeType.SINGLE)
		{
			m_pHudEndSingleRace.SetActive(false);
			_nextButton.SetActive(false);
			yield return (object)new WaitForSeconds(m_fDelayNext);
			if (Singleton<GameManager>.Instance.GameMode.GameState != E_GameState.Podium)
			{
				ShowEndOfRace();
			}
		}
		yield return null;
	}

	public void ShowEndOfRace()
	{
		if (Singleton<ChallengeManager>.Instance.IsActive)
		{
			if (Singleton<ChallengeManager>.Instance.GameMode == E_GameModeType.CHAMPIONSHIP && Singleton<GameConfigurator>.Instance.CurrentTrackIndex < Singleton<GameConfigurator>.Instance.ChampionShipData.Tracks.Length && Singleton<ChallengeManager>.Instance.CurrentSuccess)
			{
				m_pHudPauseComp.ShowEndOfRace();
				return;
			}
			m_pHudChallenge.SetActive(true);
			_nextButton.SetActive(true);
		}
		else
		{
			m_pHudPauseComp.ShowEndOfRace();
		}
	}

	public void ShowFailedChallenge()
	{
		m_pHudChallenge.SetActive(true);
		_nextButton.SetActive(true);
		m_pHudMiniMap.SetActive(false);
	}

	private void Update()
	{
		if (m_bNeedToEnterFinishRace)
		{
			m_bNeedToEnterFinishRace = false;
			m_pHudMiniMap.SetActive(false);
			HideRaceHud();
			_nextButton.SetActive(true);
		}
		if (m_bDelayTrackPresentation)
		{
			m_pHudTrackPresentation.SetActive(true);
			m_bDelayTrackPresentation = false;
		}
		if (_deferNextDisplay)
		{
			_deferNextDisplayTimer -= Time.deltaTime;
			if (_deferNextDisplayTimer <= 0f)
			{
				_nextButton.SetActive(true);
				_deferNextDisplayTimer = 0f;
				_deferNextDisplay = false;
			}
		}
	}

	public void ShowHudPodium()
	{
		DeferedNextButtonDisplay(ChampResultNextButtonDelay);
		_hudChampionShipResult.SetActive(true);
	}

	private void DeferedNextButtonDisplay(float Duration)
	{
		_deferNextDisplay = true;
		_deferNextDisplayTimer = Duration;
	}

	private void HideRaceHud()
	{
		foreach (Driver value in Singleton<GameManager>.Instance.GameMode.Drivers.Values)
		{
			value.Kart.Hud?.HideRaceHud();
		}
	}

	public void PlayerDisconnected(Kart K)
	{
		if (Object.op_Implicit((Object)(object)m_pHudPauseComp))
		{
			m_pHudPauseComp.RemoveNamePlate(K);
		}
		if (Object.op_Implicit((Object)(object)_hudMiniMapComp))
		{
			_hudMiniMapComp.RemovePlayer(K);
		}
	}

	public void MoveToHudLayer(string layerName)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		int num = LayerMask.NameToLayer(layerName);
		MoveToLayer(((Component)this).gameObject.transform, num);
		int num2 = 1 << num;
		((Component)this).gameObject.GetComponentInChildren<Camera>().cullingMask = num2;
		((Component)this).gameObject.GetComponentInChildren<UICamera>().eventReceiverMask = LayerMask.op_Implicit(num2);
	}

	private void MoveToLayer(Transform root, int layer)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected Obj, but got Unknown
		((Component)root).gameObject.layer = layer;
		foreach (Transform item in root)
		{
			Transform root2 = item;
			MoveToLayer(root2, layer);
		}
	}
}
