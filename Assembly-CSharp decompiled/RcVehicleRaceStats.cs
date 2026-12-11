using Aube;
using UnityEngine;

public class RcVehicleRaceStats : MonoBehaviour
{
	private const int MAX_LAP = 16;

	private const int MAX_CHECKPOINTS = 16;

	public bool CanCompleteLap = true;

	protected int m_iRank;

	protected bool m_bReverse;

	protected int m_iNbLapCompleted;

	protected int m_iLogicNbLap;

	protected int m_iRaceTimeMs = -1;

	protected int m_iLapStartTimeMs;

	protected int m_iCurrentLapTime;

	protected int m_iCurrentDiffTime;

	protected int[] m_LapTimeMs = new int[16];

	protected int m_iIdxLastLapTimeMs = -1;

	protected int[] m_CheckPointTimeMs = new int[16];

	protected float m_fDistToEndOfLap;

	protected float m_fDistToEndOfRace;

	protected float m_fDistToEndLine;

	protected int m_iRaceNbCheckPoints;

	protected int m_iBestLapTimeMs = 599990;

	protected int m_iNbCheckPointValidated;

	protected bool m_bRaceEnded;

	public MultiPathPosition m_GuidePosition = MultiPathPosition.NewUndefinedPosition;

	protected RcVehicle m_pVehicle;

	protected RcVehicle m_pPrecedingVehicle;

	protected RcVehicle m_pPursuantVehicle;

	protected bool m_bDebugDraw;

	private const float MAX_ANGLE_REVERSE = 100f;

	private RcRace Race => (Singleton<GameManager>.Instance.GameMode as InGameGameMode).Race;

	public int GetRank()
	{
		return m_iRank;
	}

	public int GetBestLapTime()
	{
		return m_iBestLapTimeMs;
	}

	public void SetBestLapTime(int _iValue)
	{
		m_iBestLapTimeMs = _iValue;
	}

	public bool IsReverse()
	{
		return m_bReverse;
	}

	public int GetRaceTime()
	{
		if (m_iRaceTimeMs < 0)
		{
			return 0;
		}
		return m_iRaceTimeMs;
	}

	public int GetCurrentLapTime()
	{
		if (m_iCurrentLapTime < 0)
		{
			return 0;
		}
		return m_iCurrentLapTime;
	}

	public int GetCurrentDiffTime()
	{
		return m_iCurrentDiffTime;
	}

	public void SetCurrentDiffTime(int _iValue)
	{
		m_iCurrentDiffTime = _iValue;
	}

	public int GetLastLapTime()
	{
		if (m_iIdxLastLapTimeMs >= 0)
		{
			return m_LapTimeMs[m_iIdxLastLapTimeMs];
		}
		return 0;
	}

	public int GetLapTime(int _Idx)
	{
		if (_Idx <= m_iIdxLastLapTimeMs && m_iIdxLastLapTimeMs >= 0)
		{
			return m_LapTimeMs[_Idx];
		}
		return 0;
	}

	public int GetCheckPointTime(int _Idx)
	{
		if (_Idx <= m_iNbCheckPointValidated && _Idx >= 0)
		{
			return m_CheckPointTimeMs[_Idx];
		}
		return 0;
	}

	public int GetNbLapCompleted()
	{
		return m_iNbLapCompleted;
	}

	public int GetLogicNbLap()
	{
		return m_iLogicNbLap;
	}

	public float GetDistToEndOfLap()
	{
		return m_fDistToEndOfLap;
	}

	public float GetDistToEndOfRace()
	{
		return m_fDistToEndOfRace;
	}

	public float GetDistToEndLine()
	{
		return m_fDistToEndLine;
	}

	public bool IsRaceEnded()
	{
		return m_bRaceEnded;
	}

	public MultiPathPosition GetGuidePosition()
	{
		return m_GuidePosition;
	}

	public void SetRank(int _Pos)
	{
		m_iRank = _Pos;
	}

	public void SetReverse(bool _bIsReverse)
	{
		m_bReverse = _bIsReverse;
	}

	public void SetDistToEndOfLap(float _dist)
	{
		m_fDistToEndOfLap = _dist;
	}

	public void SetDistToEndOfRace(float _dist)
	{
		m_fDistToEndOfRace = _dist;
	}

	public void SetDistToEndLine(float _dist)
	{
		m_fDistToEndLine = _dist;
	}

	public void SetPreceding(RcVehicle pPrecedingPlayer)
	{
		m_pPrecedingVehicle = pPrecedingPlayer;
	}

	public void SetPursuant(RcVehicle pPursuantPlayer)
	{
		m_pPursuantVehicle = pPursuantPlayer;
	}

	public RcVehicle GetVehicle()
	{
		return m_pVehicle;
	}

	public RcVehicle GetPreceding()
	{
		return m_pPrecedingVehicle;
	}

	public RcVehicle GetPursuant()
	{
		return m_pPursuantVehicle;
	}

	public int GetNbCheckPointValidated()
	{
		return m_iNbCheckPointValidated;
	}

	public void SetRaceNbCheckPoints(int _NbCheckpoints)
	{
		m_iRaceNbCheckPoints = _NbCheckpoints;
		m_iNbCheckPointValidated = m_iRaceNbCheckPoints;
	}

	public int GetRaceNbLap()
	{
		return Race.GetRaceNbLap();
	}

	public void SetDebugDraw(bool bDebugDraw)
	{
		m_bDebugDraw = bDebugDraw;
	}

	public void Awake()
	{
		m_pVehicle = ((Component)((Component)this).transform.parent).GetComponentInChildren<RcVehicle>();
		if ((Object)(object)m_pVehicle != (Object)null)
		{
			m_pVehicle.RaceStats = this;
		}
		else
		{
			Log.Error("Can't find RcVehicle component.", (Object)(object)this);
		}
	}

	public void Start()
	{
		Reset();
		if ((Object)(object)Race != (Object)null)
		{
			Race.AddVehicle(this);
		}
		m_bDebugDraw = m_pVehicle.GetControlType() == RcVehicle.ControlType.Human;
	}

	public void Update()
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		Kart kart = (Kart)GetVehicle();
		if (kart.GetControlType() != RcVehicle.ControlType.Human)
		{
			SetReverse(_bIsReverse: false);
			return;
		}
		MultiPathPosition guidePosition = GetGuidePosition();
		if (guidePosition.pathPosition.index != -1)
		{
			RcFastPath simplePath = guidePosition.section.GetSimplePath();
			int id = (guidePosition.pathPosition.index + 1) % simplePath.GetNbPoints();
			Vector3 val = simplePath.GetControlPointPos(id) - simplePath.GetControlPointPos(guidePosition.pathPosition.index);
			Vector3 forward = ((Component)kart).transform.forward;
			float num = Vector3.Angle(val, forward);
			SetReverse(num > 100f);
		}
	}

	public void Reset()
	{
		m_GuidePosition = MultiPathPosition.NewUndefinedPosition;
		m_iRank = 0;
		m_bReverse = false;
		m_iNbLapCompleted = 0;
		m_iLogicNbLap = 0;
		m_iLapStartTimeMs = 0;
		m_iRaceTimeMs = -1;
		m_iIdxLastLapTimeMs = -1;
		m_iBestLapTimeMs = int.MaxValue;
		m_iCurrentDiffTime = 0;
		m_iNbCheckPointValidated = m_iRaceNbCheckPoints;
		m_bRaceEnded = false;
		for (int i = 0; i < 16; i++)
		{
			m_LapTimeMs[i] = 0;
		}
		for (int j = 0; j < 16; j++)
		{
			m_CheckPointTimeMs[j] = 0;
		}
	}

	public void RefreshTime(int _gameTime)
	{
		if (!m_bRaceEnded)
		{
			if (m_iRaceTimeMs >= 0)
			{
				m_iRaceTimeMs = _gameTime;
			}
			m_iCurrentLapTime = m_iRaceTimeMs - m_iLapStartTimeMs;
		}
	}

	public void CrossStartLine(int _gameTime, bool _bReverse)
	{
		E_GameState e_GameState = (((Object)(object)Singleton<GameManager>.Instance.GameMode != (Object)null) ? Singleton<GameManager>.Instance.GameMode.GameState : E_GameState.Race);
		if (m_bRaceEnded && e_GameState != E_GameState.Race)
		{
			return;
		}
		bool flag = false;
		if (_bReverse)
		{
			m_iLogicNbLap--;
			m_iNbCheckPointValidated = m_iRaceNbCheckPoints;
		}
		else if (m_iNbCheckPointValidated == m_iRaceNbCheckPoints)
		{
			m_iLogicNbLap++;
			m_CheckPointTimeMs[0] = m_iCurrentLapTime;
			m_iNbCheckPointValidated = 0;
		}
		if (m_iNbLapCompleted < m_iLogicNbLap)
		{
			m_iNbLapCompleted++;
			m_pVehicle.OnLapEnded?.Invoke(m_iNbLapCompleted, GetRaceNbLap());
			flag = true;
		}
		if (!CanCompleteLap)
		{
			m_iNbLapCompleted = 0;
			m_iLogicNbLap = 0;
		}
		bool flag2 = false;
		if (m_iLogicNbLap >= Race.GetRaceNbLap() + 1 && !m_bRaceEnded)
		{
			RefreshTime(_gameTime);
			m_bRaceEnded = true;
			flag2 = true;
		}
		if (((m_iRaceTimeMs >= 0) & flag) && m_iLogicNbLap > 1)
		{
			m_LapTimeMs[++m_iIdxLastLapTimeMs] = m_iCurrentLapTime;
			if (m_iCurrentLapTime != 0 && m_iCurrentLapTime < m_iBestLapTimeMs)
			{
				m_iBestLapTimeMs = m_iCurrentLapTime;
			}
			m_iLapStartTimeMs = _gameTime;
			m_iCurrentLapTime = 0;
		}
		if (flag2)
		{
			if (m_pVehicle.OnRaceEnded != null)
			{
				m_pVehicle.OnRaceEnded(m_pVehicle);
			}
			m_pVehicle.SetRaceEnded(_raceEnded: true);
		}
	}

	public void StartChrono()
	{
		if (m_iRaceTimeMs < 0)
		{
			m_iRaceTimeMs = 0;
			m_iLapStartTimeMs = 0;
		}
		m_iCurrentLapTime = 0;
		if (m_pVehicle.OnRaceStated != null)
		{
			m_pVehicle.OnRaceStated();
		}
	}

	public void CrossCheckPoint(int _Cross)
	{
		if (_Cross == m_iNbCheckPointValidated)
		{
			m_CheckPointTimeMs[m_iNbCheckPointValidated] = m_iCurrentLapTime;
			m_iNbCheckPointValidated++;
			RcEventCheckPoint rcEventCheckPoint = default;
			rcEventCheckPoint.m_pVehicle = m_pVehicle;
			rcEventCheckPoint.m_iCheckpointIdx = _Cross;
			rcEventCheckPoint.m_iCheckpointTime = m_iCurrentLapTime;
		}
	}

	public void Respawn()
	{
		m_GuidePosition = MultiPathPosition.NewUndefinedPosition;
	}

	public int ForceEndRace(int _OverallWorstLap, int _WorstRace)
	{
		m_bRaceEnded = true;
		int num = 0;
		int num2 = 0;
		m_iRaceTimeMs = 0;
		int num3 = 10;
		int num4 = num3 + GetRank();
		int num5 = _OverallWorstLap * num4 / num3;
		for (num = 0; num < m_iNbLapCompleted; num++)
		{
			if (m_LapTimeMs[num] > num2)
			{
				num2 = m_LapTimeMs[num];
			}
		}
		float length = m_GuidePosition.section.GetLength();
		float num6 = length - m_GuidePosition.section.GetDistToEndLine();
		int num7 = (int)((float)m_iCurrentLapTime * (length / num6));
		if (num2 < num7)
		{
			num2 = num7;
		}
		if (num2 == 0)
		{
			num2 = num5;
		}
		for (num = 0; num < Race.GetRaceNbLap(); num++)
		{
			if (m_LapTimeMs[num] == 0)
			{
				m_LapTimeMs[num] = num2;
			}
			m_iRaceTimeMs += m_LapTimeMs[num];
			if (num == Race.GetRaceNbLap() - 1 && m_iRaceTimeMs <= _WorstRace)
			{
				int num8 = _WorstRace - m_iRaceTimeMs;
				num8 += 500 + (int)(Random.value * 1000f);
				m_LapTimeMs[num] += num8;
				m_iRaceTimeMs += num8;
			}
		}
		return m_iRaceTimeMs;
	}

	public int GetWorstLap()
	{
		int num = 0;
		for (int i = 0; i < Race.GetRaceNbLap(); i++)
		{
			if (m_LapTimeMs[i] > num)
			{
				num = m_LapTimeMs[i];
			}
		}
		return num;
	}

	public void Stop()
	{
		if ((Object)(object)Race != (Object)null)
		{
			Race.RemoveVehicle(this);
		}
	}

	public void ForceRefreshRespawn()
	{
		if ((Object)(object)Race != (Object)null)
		{
			Race.ForceRefreshRespawn(this);
		}
	}
}
