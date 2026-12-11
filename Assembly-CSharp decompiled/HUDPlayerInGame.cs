using UnityEngine;

public class HUDPlayerInGame : MonoBehaviour
{
	public float ChampResultNextButtonDelay = 5f;

	private GameObject m_pHudBonus;

	private GameObject m_pHudPosition;

	private GameObject m_pHudCountdown;

	private GameObject m_pHudFinish;

	private GameObject m_pHudRadar;

	private GameObject m_pHudFade;

	private HUDCountdown m_pHudCountdownComp;

	private HUDBonus m_pHudBonusComp;

	private HUDPosition m_pHudPositionComp;

	private HUDFinish m_pHudFinishComp;

	private HUDFade m_pHudFadeComp;

	private bool m_bNeedToEnterFinishRace;

	private bool m_bFinishLineCrossed;

	private HUDRadar _hudRadarComp;

	public Driver Driver { get; set; }

	public HUDRadar HudRadarComp => _hudRadarComp;

	public HUDFinish HUDFinish => m_pHudFinishComp;

	public HUDCountdown Countdown => m_pHudCountdownComp;

	public HUDFade HUDFade => m_pHudFadeComp;

	public HUDBonus Bonus => m_pHudBonusComp;

	public HUDPosition Position => m_pHudPositionComp;

	public bool FinishLineCrossed => m_bFinishLineCrossed;

	public void Awake()
	{
		m_pHudBonus = null;
		m_pHudPosition = null;
		m_pHudCountdown = null;
		m_pHudCountdownComp = null;
		m_pHudBonusComp = null;
		m_pHudPositionComp = null;
		m_pHudFinish = null;
		m_pHudFadeComp = null;
		m_pHudFade = null;
		m_pHudBonus = ((Component)((Component)this).transform.FindInHierarchy("PanelBonus")).gameObject;
		m_pHudPosition = ((Component)((Component)this).transform.FindInHierarchy("PanelPosition")).gameObject;
		m_pHudCountdown = ((Component)((Component)this).transform.FindInHierarchy("PanelCountdown")).gameObject;
		m_pHudFinish = ((Component)((Component)this).transform.FindInHierarchy("PanelFinish")).gameObject;
		m_pHudCountdownComp = m_pHudCountdown.GetComponent<HUDCountdown>();
		m_pHudBonusComp = ((Component)this).GetComponent<HUDBonus>();
		m_pHudPositionComp = m_pHudPosition.GetComponent<HUDPosition>();
		m_pHudFinishComp = m_pHudFinish.GetComponent<HUDFinish>();
		m_pHudRadar = ((Component)((Component)this).transform.FindInHierarchy("PanelRadar")).gameObject;
		_hudRadarComp = m_pHudRadar.GetComponent<HUDRadar>();
		m_pHudFade = ((Component)((Component)this).transform.FindInHierarchy("PanelFade")).gameObject;
		m_pHudFadeComp = m_pHudFade.GetComponentInChildren<HUDFade>();
		m_bNeedToEnterFinishRace = false;
	}

	public void Start()
	{
		m_pHudBonus.SetActive(false);
		m_pHudPosition.SetActive(false);
		m_pHudFinish.SetActive(false);
		m_pHudCountdown.SetActive(false);
		m_pHudRadar.SetActive(false);
	}

	public void OnDestroy()
	{
	}

	public void EnterTrackPresentation()
	{
	}

	public void EnterFinishRace()
	{
		m_bNeedToEnterFinishRace = true;
		m_bFinishLineCrossed = true;
	}

	public void ExitFinishRace()
	{
		m_pHudFinish.SetActive(false);
	}

	public void StartRace()
	{
		bool flag = Singleton<GameConfigurator>.Instance.GameModeType != E_GameModeType.TIME_TRIAL && Singleton<GameConfigurator>.Instance.GameModeType != E_GameModeType.TUTORIAL;
		if (flag)
		{
			_hudRadarComp.StartRace();
		}
		if (Singleton<GameConfigurator>.Instance.GameModeType != E_GameModeType.TUTORIAL)
		{
			m_pHudPositionComp.Driver = Driver;
			m_pHudFinishComp.Driver = Driver;
			m_pHudPosition.SetActive(true);
			m_pHudFinish.SetActive(true);
		}
		m_pHudBonus.SetActive(flag);
		m_pHudRadar.SetActive(flag);
		if (Singleton<GameConfigurator>.Instance.GameModeType != E_GameModeType.TUTORIAL)
		{
			m_pHudCountdown.SetActive(true);
		}
	}

	public void ShowEndTutorialHUD()
	{
		if (Singleton<GameConfigurator>.Instance.GameModeType == E_GameModeType.TUTORIAL && ((TutorialGameMode)Singleton<GameManager>.Instance.GameMode).TutorialState == ETutorialState.End)
		{
			_hudRadarComp.StartRace();
			m_pHudRadar.SetActive(true);
			m_pHudPosition.SetActive(true);
			m_pHudFinish.SetActive(true);
		}
	}

	public void Pause(bool _Pause)
	{
		if (Singleton<GameManager>.Instance.GameMode.GameState != E_GameState.Result && Singleton<GameManager>.Instance.GameMode.GameState != E_GameState.TrackPresentation && !FinishLineCrossed)
		{
			m_pHudBonus.SetActive(Singleton<GameConfigurator>.Instance.GameModeType != E_GameModeType.TIME_TRIAL && (Singleton<GameConfigurator>.Instance.GameModeType != E_GameModeType.TUTORIAL || ((TutorialGameMode)Singleton<GameManager>.Instance.GameMode).ShowHUDBonus) && !_Pause);
			m_pHudRadar.SetActive(Singleton<GameConfigurator>.Instance.GameModeType != E_GameModeType.TIME_TRIAL && (Singleton<GameConfigurator>.Instance.GameModeType != E_GameModeType.TUTORIAL || ((TutorialGameMode)Singleton<GameManager>.Instance.GameMode).Ended) && !_Pause);
			m_pHudPosition.SetActive((Singleton<GameConfigurator>.Instance.GameModeType != E_GameModeType.TUTORIAL || ((TutorialGameMode)Singleton<GameManager>.Instance.GameMode).Ended) && !_Pause);
			if (Singleton<GameManager>.Instance.GameMode.GameState == E_GameState.Start && Singleton<GameConfigurator>.Instance.GameModeType != E_GameModeType.TUTORIAL)
			{
				m_pHudCountdown.SetActive(!_Pause);
			}
			if (Singleton<GameConfigurator>.Instance.GameModeType == E_GameModeType.TUTORIAL)
			{
				((TutorialGameMode)Singleton<GameManager>.Instance.GameMode).Pause(_Pause);
			}
		}
		m_pHudFinish.SetActive(!_Pause);
	}

	public void EndRace()
	{
		m_pHudRadar.SetActive(false);
	}

	public void ShowFailedChallenge()
	{
		m_pHudPosition.SetActive(false);
		m_pHudBonus.SetActive(false);
		m_pHudRadar.SetActive(false);
	}

	public void Update()
	{
		if (m_bNeedToEnterFinishRace)
		{
			m_bNeedToEnterFinishRace = false;
			HideRaceHud();
			m_pHudFinish.GetComponent<HUDFinish>().Show();
		}
	}

	public void HideRaceHud()
	{
		if (Singleton<GameConfigurator>.Instance.GameModeType == E_GameModeType.TIME_TRIAL)
		{
			m_pHudPositionComp.Lap = false;
		}
		else
		{
			m_pHudPosition.SetActive(false);
		}
		m_pHudRadar.SetActive(false);
		m_pHudBonus.SetActive(false);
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
