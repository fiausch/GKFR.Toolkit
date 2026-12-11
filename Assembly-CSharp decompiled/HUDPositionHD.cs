using System;
using System.Collections.Generic;
using System.Globalization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HUDPositionHD : MonoBehaviour
{
	[SerializeField]
	private GameObject m_wrongWay;

	[SerializeField]
	private TextMeshProUGUI m_wrongWayLabel;

	[SerializeField]
	private bool m_stopTimer;

	[SerializeField]
	private float m_lastLapPitchGain = 0.1f;

	[SerializeField]
	protected GameObject m_rankContainer;

	[SerializeField]
	protected List<Sprite> m_rankSprites = new List<Sprite>();

	[SerializeField]
	protected Image m_rank;

	[SerializeField]
	private GameObject m_lapCounterRoot;

	[Header("Timer")]
	[SerializeField]
	protected GameObject m_rootTime;

	[SerializeField]
	protected TextMeshProUGUI m_labelLap;

	[SerializeField]
	protected TextMeshProUGUI m_raceTimeLabel;

	[SerializeField]
	protected GameObject m_rootLapTime;

	[SerializeField]
	protected TextMeshProUGUI m_lapTimeLabel;

	[SerializeField]
	protected TextMeshProUGUI m_timeDifferenceLabel;

	[SerializeField]
	protected float m_frozenLapTimeMaxDuration = 3f;

	[SerializeField]
	[EditorUnit("em")]
	private float m_timerMonospacing = 2.5f;

	[SerializeField]
	private Color m_frozenTimerColor = Color.blue;

	[SerializeField]
	private Color m_badDifferenceColor = Color.red;

	[SerializeField]
	private Color m_goodDifferenceColor = Color.green;

	[Header("Time To Beat")]
	[SerializeField]
	private TextMeshProUGUI m_timeToBeatTitleLabel;

	[SerializeField]
	private Image m_timeToBeatMedal;

	[SerializeField]
	private TextMeshProUGUI m_timeToBeatTimeLabel;

	[Header("Puzzle")]
	[SerializeField]
	private GameObject m_puzzlePiecesRoot;

	[SerializeField]
	protected Sprite m_puzzleFillSprite;

	[SerializeField]
	private List<GameObject> m_puzzleGO = new List<GameObject>();

	[SerializeField]
	protected List<Image> m_puzzleImages = new List<Image>();

	[SerializeField]
	protected List<Animation> m_puzzlesAnimation = new List<Animation>();

	private int m_currentRank = -1;

	private int m_currentLap = -1;

	private int m_lastLapCount = 3;

	protected int m_RaceTimeMs;

	private bool m_oldWrongWay;

	private bool m_raceEnded;

	private int m_raceTimeToBeat;

	private int m_lapTimeToBeat;

	private bool m_frozenLapTime;

	private float m_frozenLapTimeDuration;

	private GameObject m_timeDifferenceParent;

	private int m_iLogPuzzle;

	public bool WrongWay
	{
		get
		{
			return m_wrongWay.activeSelf;
		}
		set
		{
			GameObject wrongWay = m_wrongWay;
			if (wrongWay != null)
			{
				wrongWay.SetActive(value);
			}
			if (value)
			{
				Singleton<GameManager>.Instance.SoundManager.PlaySound(ERaceSounds.WrongWay);
			}
			else
			{
				Singleton<GameManager>.Instance.SoundManager.StopSound(ERaceSounds.WrongWay);
			}
		}
	}

	public int LogPuzzle => m_iLogPuzzle;

	public Driver Driver { get; set; }

	public void StartRace()
	{
		Kart kart = Driver.Kart;
		kart.OnLapEnded = (Action<int, int>)Delegate.Combine(kart.OnLapEnded, new Action<int, int>(UpdateRaceLaps));
		Kart kart2 = Driver.Kart;
		kart2.OnRaceEnded = (Action<RcVehicle>)Delegate.Combine(kart2.OnRaceEnded, new Action<RcVehicle>(OnRaceEnded));
		m_lapCounterRoot.SetActive(true);
		m_puzzlePiecesRoot.SetActive(Singleton<GameConfigurator>.Instance.NbLocalPlayers == 1 && !GkNetMgr.Instance.IsConnected);
		m_rootLapTime.SetActive(false);
		WrongWay = false;
		m_oldWrongWay = false;
		m_raceEnded = false;
		m_currentLap = 0;
		m_lastLapCount = 3;
		UpdateLocalization();
		E_GameModeType gameModeType = Singleton<GameConfigurator>.Instance.GameModeType;
		((Component)m_rank).gameObject.SetActive(gameModeType != E_GameModeType.TIME_TRIAL);
		m_rootTime.SetActive(gameModeType == E_GameModeType.TIME_TRIAL);
		((Component)m_labelLap).gameObject.SetActive(true);
		if (gameModeType == E_GameModeType.TIME_TRIAL)
		{
			InitTimeTrial();
		}
		MenuHDTrackPresentation.InitPuzzlePieces(m_puzzleImages.ToArray(), Singleton<GameConfigurator>.Instance.StartScene, Singleton<GameConfigurator>.Instance.GameModeType == E_GameModeType.TIME_TRIAL);
	}

	public void EndRace()
	{
		Kart kart = Driver.Kart;
		kart.OnLapEnded = (Action<int, int>)Delegate.Remove(kart.OnLapEnded, new Action<int, int>(UpdateRaceLaps));
		Kart kart2 = Driver.Kart;
		kart2.OnRaceEnded = (Action<RcVehicle>)Delegate.Remove(kart2.OnRaceEnded, new Action<RcVehicle>(OnRaceEnded));
		m_lapCounterRoot.SetActive(false);
		m_puzzlePiecesRoot.SetActive(false);
		m_rootLapTime.SetActive(false);
		WrongWay = false;
	}

	public void Enter()
	{
		UpdateLocalization();
		WrongWay = m_oldWrongWay;
	}

	public void Exit()
	{
		m_oldWrongWay = WrongWay;
		WrongWay = false;
	}

	public void Update()
	{
		if ((Object)(object)Driver != (Object)null && !m_raceEnded)
		{
			DisplayRaceStats(Driver.Kart.RaceStats);
		}
	}

	public void TakePuzzlePiece(int iIndex)
	{
		if (iIndex < 0 || iIndex >= m_puzzleGO.Count)
		{
			return;
		}
		bool flag = true;
		for (int i = 0; i < 2; i++)
		{
			if (i != iIndex)
			{
				string piece = Singleton<GameConfigurator>.Instance.StartScene + "_" + i;
				if (!Singleton<GameSaveManager>.Instance.IsPuzzlePieceUnlocked(piece))
				{
					flag = false;
					break;
				}
			}
		}
		if (flag)
		{
			foreach (Animation item in m_puzzlesAnimation)
			{
				item.Play("PuzzlePiece_Turn");
			}
		}
		else if ((Object)(object)m_puzzlesAnimation[iIndex] != (Object)null)
		{
			m_puzzlesAnimation[iIndex].Play("PuzzlePiece_Turn");
		}
		if ((Object)(object)m_puzzleImages[iIndex] != (Object)null)
		{
			m_puzzleImages[iIndex].sprite = m_puzzleFillSprite;
			if (LogManager.Instance != null)
			{
				m_iLogPuzzle++;
			}
		}
	}

	public void StopTimerAt(int raceTime)
	{
		if (!m_stopTimer)
		{
			m_RaceTimeMs = raceTime;
			m_stopTimer = true;
		}
	}

	public void DisplayRaceStats(RcVehicleRaceStats stats)
	{
		int rank = stats.GetRank();
		bool flag = Singleton<GameConfigurator>.Instance.GameModeType == E_GameModeType.TIME_TRIAL;
		m_rankContainer.SetActive(!flag);
		if (((Component)this).gameObject.activeSelf)
		{
			if (flag)
			{
				m_RaceTimeMs = stats.GetRaceTime();
				TimeSpan tS = TimeSpan.FromMilliseconds((double)m_RaceTimeMs);
				((TMP_Text)m_raceTimeLabel).text = "<mspace=" + m_timerMonospacing.ToString(CultureInfo.InvariantCulture) + "em>" + tS.FormatRaceTime();
				UpdateLapTime(stats);
			}
			else if (m_currentRank != rank)
			{
				m_rank.sprite = UISprites.RankIcons[rank];
				m_currentRank = rank;
			}
		}
	}

	public void UpdateRaceLaps(int currentLap, int nbTotalLaps)
	{
		m_currentLap = currentLap;
		m_lastLapCount = nbTotalLaps;
		((TMP_Text)m_labelLap).text = Localization.instance.Get("HUD_INGAME_LAP") + " : " + m_currentLap + " / " + m_lastLapCount;
		if (Object.op_Implicit((Object)(object)Singleton<GameManager>.Instance.SoundManager) && m_currentLap > 1)
		{
			if (m_currentLap < nbTotalLaps)
			{
				Singleton<GameManager>.Instance.SoundManager.PlaySound(ERaceSounds.NewLap);
			}
			else
			{
				Singleton<GameManager>.Instance.SoundManager.PlaySound(ERaceSounds.LastLap);
				AudioSource mainMusic = Singleton<GameManager>.Instance.GameMode.MainMusic;
				mainMusic.pitch += m_lastLapPitchGain;
			}
		}
		if (Singleton<GameConfigurator>.Instance.GameModeType == E_GameModeType.TIME_TRIAL)
		{
			UpdateTimeTrialLap(currentLap);
		}
	}

	private void UpdateLocalization()
	{
		((TMP_Text)m_wrongWayLabel).text = Localization.instance.Get("HUD_WRONG_WAY");
		((TMP_Text)m_labelLap).text = Localization.instance.Get("HUD_INGAME_LAP") + " : " + m_currentLap + " / " + m_lastLapCount;
	}

	private void EarnCoins(int pTotalCoins)
	{
	}

	private void InitTimeTrial()
	{
		m_timeDifferenceParent = ((Component)((TMP_Text)m_timeDifferenceLabel).transform.parent).gameObject;
		m_timeDifferenceParent.SetActive(false);
		string startScene = Singleton<GameConfigurator>.Instance.StartScene;
		E_TimeTrialMedal medal = Singleton<GameSaveManager>.Instance.GetMedal(startScene, isChallenge: true);
		if (medal != E_TimeTrialMedal.Platinium)
		{
			TimeTrialConfig timeToBeatFromTrack = TimeTrialConfigsContainer.GetTimeToBeatFromTrack(startScene);
			switch (medal)
			{
			case E_TimeTrialMedal.None:
				m_raceTimeToBeat = timeToBeatFromTrack.Bronze;
				break;
			case E_TimeTrialMedal.Bronze:
				m_raceTimeToBeat = timeToBeatFromTrack.Silver;
				break;
			case E_TimeTrialMedal.Silver:
				m_raceTimeToBeat = timeToBeatFromTrack.Gold;
				break;
			case E_TimeTrialMedal.Gold:
				m_raceTimeToBeat = timeToBeatFromTrack.Platinium;
				break;
			}
		}
		else
		{
			Singleton<GameSaveManager>.Instance.GetTimeTrialRecord(startScene, ref m_raceTimeToBeat);
		}
		m_lapTimeToBeat = m_raceTimeToBeat / 3;
		int a_index = (int)((medal != E_TimeTrialMedal.Platinium) ? (medal + 1) : E_TimeTrialMedal.Platinium);
		m_timeToBeatMedal.sprite = UISprites.MedalIcons[a_index];
		((TMP_Text)m_timeToBeatTitleLabel).text = Localization.instance.Get("TIME_TRIAL_TIME_TO_BEAT");
		((TMP_Text)m_timeToBeatTimeLabel).text = TimeSpan.FromMilliseconds((double)m_raceTimeToBeat).FormatRaceTime();
	}

	private void UpdateTimeTrialLap(int currentLap)
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		if (currentLap == 1)
		{
			m_rootLapTime.SetActive(true);
		}
		if (currentLap > 1)
		{
			m_frozenLapTime = true;
			m_frozenLapTimeDuration = 0f;
			string text = TimeSpan.FromMilliseconds((double)Driver.Kart.RaceStats.GetCurrentLapTime()).FormatRaceTime();
			((TMP_Text)m_lapTimeLabel).text = GetMonospaceTag() + text;
			((Graphic)m_lapTimeLabel).color = m_frozenTimerColor;
			m_timeDifferenceParent.SetActive(true);
			int num = Driver.Kart.RaceStats.GetRaceTime() - m_lapTimeToBeat * (m_currentLap - 1);
			string text2 = "";
			if (num <= 0)
			{
				((Graphic)m_timeDifferenceLabel).color = m_goodDifferenceColor;
				text2 = "-";
				num = -num;
			}
			else
			{
				((Graphic)m_timeDifferenceLabel).color = m_badDifferenceColor;
				text2 = "+";
			}
			((TMP_Text)m_timeDifferenceLabel).text = GetMonospaceTag() + text2 + TimeSpan.FromMilliseconds((double)num).FormatRaceTime();
		}
	}

	private void UpdateLapTime(RcVehicleRaceStats stats)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		if (m_currentLap <= 0 || m_currentLap > m_lastLapCount)
		{
			return;
		}
		if (!m_frozenLapTime)
		{
			TimeSpan tS = TimeSpan.FromMilliseconds((double)stats.GetCurrentLapTime());
			((TMP_Text)m_lapTimeLabel).text = GetMonospaceTag() + tS.FormatRaceTime();
			((Graphic)m_lapTimeLabel).color = Color.white;
			return;
		}
		m_frozenLapTimeDuration += Time.deltaTime;
		if (m_frozenLapTimeDuration > m_frozenLapTimeMaxDuration)
		{
			m_frozenLapTime = false;
			m_timeDifferenceParent.SetActive(false);
		}
	}

	private void OnRaceEnded(RcVehicle vehicle)
	{
		Kart kart = vehicle as Kart;
		if (!((Object)(object)kart == (Object)null) && !((Object)(object)kart.Driver != (Object)(object)Driver))
		{
			m_raceEnded = true;
			DisplayRaceStats(kart.RaceStats);
		}
	}

	private string GetMonospaceTag()
	{
		return "<mspace=" + m_timerMonospacing.ToString(CultureInfo.InvariantCulture) + "em>";
	}

	public HUDPositionHD()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
	}
}
