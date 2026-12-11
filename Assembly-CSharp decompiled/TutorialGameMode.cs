using System;
using System.Collections.Generic;
using UnityEngine;

public class TutorialGameMode : InGameGameMode
{
	public float AfterFailTimer = 2f;

	private bool m_bLaunched;

	private bool m_bSuccess;

	private bool m_bFail;

	private float m_fRedisplayTimer;

	private float m_fAfterSuccessTimer;

	private float m_fAfterFailTimer;

	private ETutorialState m_eCurrentTutoState;

	private GameObject[] m_oPanels = new GameObject[Enum.GetNames(typeof(ETutorialState)).Length];

	private IGTutorialState[] m_oPanelScripts = new IGTutorialState[Enum.GetNames(typeof(ETutorialState)).Length];

	private GameObject m_oSuccesLabel;

	private HUDLapCounterHD m_oFinish;

	private float m_fSuccessAnimDuration;

	private bool m_bInstructionShown;

	private bool m_bShowHUDBonus;

	private List<GameObject> m_cBBEs = new List<GameObject>();

	public float DriftAttemptTimer = 10f;

	private bool m_bDriftAttempt;

	private bool m_bBlueDrift;

	private bool m_bRedDrift;

	private float m_fDriftAttemptTimer;

	public int DriftTraining = 2;

	private int m_iDriftCount;

	private int m_iLeftGyro;

	private int m_iRightGyro;

	private int m_iLeft;

	private int m_iRight;

	private bool m_bWannaItem;

	private BonusCategory m_eDesiredItem;

	public bool ShowHUDBonus
	{
		get
		{
			return m_bShowHUDBonus;
		}
		set
		{
			m_bShowHUDBonus = value;
		}
	}

	public bool Ended => m_eCurrentTutoState == ETutorialState.End;

	public int DriftSuccessLevel
	{
		get
		{
			if (m_bRedDrift)
			{
				return 3;
			}
			if (m_bBlueDrift)
			{
				return 2;
			}
			if (m_bDriftAttempt)
			{
				return 1;
			}
			return 0;
		}
	}

	public bool WannaItem
	{
		get
		{
			return m_bWannaItem;
		}
		set
		{
			m_bWannaItem = value;
		}
	}

	public BonusCategory DesiredItem
	{
		get
		{
			return m_eDesiredItem;
		}
		set
		{
			m_eDesiredItem = value;
		}
	}

	public bool Launched => m_bLaunched;

	public bool InstructionShown => m_bInstructionShown;

	public ETutorialState TutorialState => m_eCurrentTutoState;

	public override void Awake()
	{
		base.Awake();
	}

	public override void Start()
	{
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Invalid comparison between Unknown and I4
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Invalid comparison between Unknown and I4
		base.Start();
		MenuHDPlayerRaceHUD playerHud = Singleton<GameManager>.Instance.GameMode.GetPlayerHud(0);
		m_oFinish = playerHud.HUDFinish;
		m_fSuccessAnimDuration = m_oFinish.AnimDuration;
		Object[] array = Object.FindObjectsOfType(typeof(BoxBonusEntity));
		for (int i = 0; i < array.Length; i++)
		{
			BoxBonusEntity boxBonusEntity = (BoxBonusEntity)(object)array[i];
			m_cBBEs.Add(((Component)boxBonusEntity).gameObject);
			((Component)boxBonusEntity).gameObject.SetActive(false);
		}
		array = Object.FindObjectsOfType(typeof(PuzzlePiece));
		for (int i = 0; i < array.Length; i++)
		{
			((Component)(PuzzlePiece)(object)array[i]).gameObject.SetActive(false);
		}
		if ((int)Application.platform == 8 || (int)Application.platform == 11)
		{
			Singleton<GameOptionManager>.Instance.SetInputType(E_InputType.Gyroscopic, pSave: false);
		}
		m_bInstructionShown = false;
	}

	public override void StartScene()
	{
		base.StartScene();
		Object[] array = Object.FindObjectsOfType(typeof(RcVehicleRaceStats));
		for (int i = 0; i < array.Length; i++)
		{
			((RcVehicleRaceStats)(object)array[i]).CanCompleteLap = false;
		}
		SetAIActive(bActivate: false);
		Singleton<GameManager>.Instance.GameMode.GetLocalHumanDriver(0).Kart.SetLocked(_locked: false);
	}

	public void FirstPanel()
	{
		if (!m_bLaunched)
		{
			StartState(ETutorialState.Acceleration);
			m_bLaunched = true;
			m_hasRaceStarted = true;
		}
	}

	public override void Update()
	{
		base.Update();
		if (m_oPanels[(int)m_eCurrentTutoState].activeSelf && m_oPanelScripts[(int)m_eCurrentTutoState].CanBeDisabled() && Input.anyKeyDown)
		{
			m_oPanels[(int)m_eCurrentTutoState].SetActive(false);
			Time.timeScale = 1f;
			m_bInstructionShown = true;
		}
		m_fRedisplayTimer += Time.deltaTime;
		if (!m_bSuccess && m_fRedisplayTimer >= m_oPanelScripts[(int)m_eCurrentTutoState].MaxStateTime)
		{
			StartState(m_eCurrentTutoState);
		}
		if (Object.op_Implicit((Object)(object)m_oFinish) && m_oFinish.isDisplaying)
		{
			m_fAfterSuccessTimer += Time.deltaTime;
			if (m_fAfterSuccessTimer >= m_oPanelScripts[(int)m_eCurrentTutoState].AfterSuccessDelay && m_fAfterSuccessTimer >= m_fSuccessAnimDuration)
			{
				NextState();
			}
		}
		if (m_bFail)
		{
			m_fAfterFailTimer += Time.deltaTime;
			if (m_fAfterFailTimer >= AfterFailTimer)
			{
				m_bFail = false;
				m_fAfterFailTimer = 0f;
				NextState();
			}
		}
		if (!m_bDriftAttempt)
		{
			return;
		}
		if (m_eCurrentTutoState != ETutorialState.Drift)
		{
			m_bDriftAttempt = false;
			return;
		}
		m_fDriftAttemptTimer += Time.deltaTime;
		if (m_fDriftAttemptTimer >= DriftAttemptTimer)
		{
			NextState();
			m_bDriftAttempt = false;
		}
	}

	public void NextState()
	{
		StartState(m_oPanels[(int)m_eCurrentTutoState].GetComponent<IGTutorialState>().NextState);
	}

	private void StartState(ETutorialState State)
	{
		Time.timeScale = 0f;
		m_oPanels[(int)m_eCurrentTutoState].SetActive(false);
		m_oPanelScripts[(int)m_eCurrentTutoState].OnExit();
		m_eCurrentTutoState = State;
		m_oPanelScripts[(int)m_eCurrentTutoState].OnEnter();
		m_oPanels[(int)m_eCurrentTutoState].SetActive(true);
		m_bInstructionShown = false;
		m_fRedisplayTimer = 0f;
		m_fAfterSuccessTimer = 0f;
		m_bSuccess = false;
		if (m_eCurrentTutoState == ETutorialState.End)
		{
			GrandFinal();
		}
	}

	public void SetAIActive(bool bActivate)
	{
		foreach (Driver value in m_drivers.Values)
		{
			Kart kart = value.Kart;
			if (kart.GetControlType() == RcVehicle.ControlType.AI)
			{
				kart.SetLocked(!bActivate);
			}
		}
	}

	public void OnSuccess()
	{
		if (Launched && Object.op_Implicit((Object)(object)m_oFinish))
		{
			m_oFinish.Show();
			m_fAfterSuccessTimer = 0f;
			m_bSuccess = true;
		}
	}

	public void OnFail()
	{
		m_fAfterFailTimer = 0f;
		m_bFail = true;
	}

	public void Accelerate()
	{
		if (m_eCurrentTutoState == ETutorialState.Acceleration && !m_bSuccess)
		{
			OnSuccess();
		}
	}

	public void Direction(float Steer)
	{
		if (m_eCurrentTutoState < ETutorialState.Direction_PC || m_eCurrentTutoState > ETutorialState.Direction_Tactile || m_bSuccess)
		{
			return;
		}
		if (Singleton<GameOptionManager>.Instance.GetInputType() == E_InputType.Gyroscopic)
		{
			if (Steer < 0f)
			{
				m_iLeftGyro++;
			}
			else if (Steer > 0f)
			{
				m_iRightGyro++;
			}
			if (m_iLeftGyro > 0 && m_iRightGyro > 0)
			{
				OnSuccess();
			}
			return;
		}
		if (Steer < 0f)
		{
			m_iLeft++;
		}
		else if (Steer > 0f)
		{
			m_iRight++;
		}
		if (m_iLeft > 0 && m_iRight > 0)
		{
			m_iLeft = 0;
			m_iRight = 0;
			OnSuccess();
		}
	}

	public void Brake()
	{
		if (m_eCurrentTutoState == ETutorialState.Brake)
		{
			OnSuccess();
		}
	}

	public void DriftAttempt()
	{
		if (m_eCurrentTutoState == ETutorialState.Drift)
		{
			m_bDriftAttempt = true;
		}
	}

	public void BlueDrift()
	{
		if ((m_eCurrentTutoState != ETutorialState.Drift && m_eCurrentTutoState != ETutorialState.Drift_TryAgain && m_eCurrentTutoState != ETutorialState.Drift_Perfect) || m_bSuccess)
		{
			return;
		}
		m_bBlueDrift = true;
		if (m_eCurrentTutoState == ETutorialState.Drift_Perfect)
		{
			m_iDriftCount++;
			if (m_iDriftCount >= DriftTraining)
			{
				OnSuccess();
			}
		}
		else
		{
			OnSuccess();
		}
	}

	public void RedDrift()
	{
		if ((m_eCurrentTutoState != ETutorialState.Drift && m_eCurrentTutoState != ETutorialState.Drift_TryAgain && m_eCurrentTutoState != ETutorialState.Drift_NotBad && m_eCurrentTutoState != ETutorialState.Drift_Perfect) || m_bSuccess)
		{
			return;
		}
		m_bRedDrift = true;
		if (m_eCurrentTutoState == ETutorialState.Drift_Perfect)
		{
			m_iDriftCount++;
			if (m_iDriftCount >= DriftTraining)
			{
				OnSuccess();
			}
		}
		else
		{
			OnSuccess();
		}
	}

	public void GotItem(BonusCategory Item)
	{
		if ((m_eCurrentTutoState == ETutorialState.Bonus || m_eCurrentTutoState == ETutorialState.Bonus_2) && !m_bSuccess && WannaItem && Item == DesiredItem)
		{
			OnSuccess();
			WannaItem = false;
		}
	}

	public void UsedBonus(BonusCategory Item, bool Behind)
	{
		if ((m_eCurrentTutoState == ETutorialState.Bonus_Lasagna || m_eCurrentTutoState == ETutorialState.Bonus_Pie || m_eCurrentTutoState == ETutorialState.Bonus_PieFailed || m_eCurrentTutoState == ETutorialState.Bonus_PieBehind) && !m_bSuccess && Item == DesiredItem)
		{
			((BonusTutorialState)m_oPanelScripts[(int)m_eCurrentTutoState]).LaunchedBehind = Behind;
			LaunchType type = ((BonusTutorialState)m_oPanelScripts[(int)m_eCurrentTutoState]).Type;
			if (type == LaunchType.ANY || (type == LaunchType.FRONT && !Behind) || ((type == LaunchType.BACK) & Behind))
			{
				OnSuccess();
			}
			else
			{
				OnFail();
			}
		}
	}

	public void GrandFinal()
	{
		SetAIActive(bActivate: true);
		Singleton<GameManager>.Instance.GameMode.GetPlayerHud(0).ShowEndTutorialHUD();
	}

	public void ReactivateBBEs()
	{
		foreach (GameObject cBBE in m_cBBEs)
		{
			cBBE.gameObject.SetActive(true);
		}
	}

	public override void ComputeVehiclesPositionsOnStartLineBasedOnRank()
	{
		GameObject val = GameObject.Find("StartTuto");
		if (!((Object)(object)val != (Object)null))
		{
			return;
		}
		foreach (Driver value in Drivers.Values)
		{
			StartPositions[value.Id] = val.transform.GetChild(value.LocalId);
		}
	}

	public void Pause(bool _Pause)
	{
		if (!m_bInstructionShown)
		{
			m_oPanels[(int)m_eCurrentTutoState].SetActive(!_Pause);
		}
	}
}
