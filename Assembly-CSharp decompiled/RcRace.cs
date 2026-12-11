using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class RcRace : MonoBehaviour
{
	private struct VehicleCrossing(int driverId, RcPortalTrigger portal, RcPortalTrigger.PortalSide side, int raceTime, bool isFromMaster)
	{
		public int DriverId { get; set; } = driverId;

		public RcPortalTrigger Portal { get; set; } = portal;

		public RcPortalTrigger.PortalSide Side { get; set; } = side;

		public int RaceTime { get; set; } = raceTime;

		public bool IsFromMaster { get; set; } = isFromMaster;
	}

	private class VehicleComparer : IComparer<RcVehicleRaceStats>
	{
		public int Compare(RcVehicleRaceStats pa, RcVehicleRaceStats pb)
		{
			if (pa.IsRaceEnded() != pb.IsRaceEnded())
			{
				if (!pa.IsRaceEnded())
				{
					return 1;
				}
				return -1;
			}
			if (pa.IsRaceEnded() && pb.IsRaceEnded())
			{
				return pa.GetRaceTime() - pb.GetRaceTime();
			}
			if (!(pa.GetDistToEndOfRace() < pb.GetDistToEndOfRace()))
			{
				return 1;
			}
			return -1;
		}
	}

	protected int MS_FOR_ONE_HOUR = 3599999;

	protected int m_iRaceTime;

	protected List<RcVehicleRaceStats> m_pVehicleRaceStats = new List<RcVehicleRaceStats>();

	protected bool m_bEndOfRace;

	protected int m_iNbPlayers;

	protected RcMultiPath m_pMultiPath;

	protected RcCatchUp m_pCatchUp;

	private static List<RcVehicleRaceStats> s_sortedStats = new List<RcVehicleRaceStats>();

	private int m_iRaceNbCheckPoints;

	private bool m_bRaceStarted;

	private VehicleComparer m_pVehicleComp = new VehicleComparer();

	private List<VehicleCrossing> m_savedVehicleCrossings = new List<VehicleCrossing>();

	[SerializeField]
	[FormerlySerializedAs("m_iRaceNbLap")]
	private int m_nbOfLaps = 3;

	[SerializeField]
	private int m_endOfSplitScreenRaceTimeout = 20;

	private float m_trueRaceTime;

	public int RaceTime => m_iRaceTime;

	public int GetRaceNbLap()
	{
		return m_nbOfLaps;
	}

	public void SetRaceNbLap(int nbLaps)
	{
		m_nbOfLaps = nbLaps;
	}

	public int GetEndOfSplitScreenRaceTimeout()
	{
		return m_endOfSplitScreenRaceTimeout;
	}

	public int GetRaceNbCheckPoints()
	{
		return m_iRaceNbCheckPoints;
	}

	public int GetRaceNbPlayers()
	{
		return m_iNbPlayers;
	}

	public void AddVehicle(RcVehicleRaceStats pStats)
	{
		pStats.SetRaceNbCheckPoints(m_iRaceNbCheckPoints);
		m_pVehicleRaceStats.Add(pStats);
		m_iNbPlayers++;
		if (m_iRaceTime > 0)
		{
			pStats.GetVehicle().SetLocked(_locked: false);
			pStats.StartChrono();
			pStats.RefreshTime(m_iRaceTime);
		}
	}

	public void RemoveVehicle(RcVehicleRaceStats pStats)
	{
		m_pVehicleRaceStats.Remove(pStats);
		m_iNbPlayers--;
	}

	public RcVehicleRaceStats GetRankedVehicle(int _Rank)
	{
		for (int i = 0; i < m_iNbPlayers; i++)
		{
			if (Object.op_Implicit((Object)(object)m_pVehicleRaceStats[i]) && m_pVehicleRaceStats[i].GetRank() == _Rank)
			{
				return m_pVehicleRaceStats[i];
			}
		}
		return null;
	}

	public void StartRace()
	{
		for (int i = 0; i < m_iNbPlayers; i++)
		{
			if (Object.op_Implicit((Object)(object)m_pVehicleRaceStats[i]))
			{
				m_pVehicleRaceStats[i].StartChrono();
			}
		}
		m_bRaceStarted = true;
	}

	public void ComputeLateDriversFakeLaps()
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		RcVehicleRaceStats[] array = new RcVehicleRaceStats[m_iNbPlayers];
		for (int i = 0; i < m_iNbPlayers; i++)
		{
			array[i] = null;
		}
		for (int j = 0; j < m_iNbPlayers; j++)
		{
			if (!Object.op_Implicit((Object)(object)m_pVehicleRaceStats[j]))
			{
				continue;
			}
			num2 = m_pVehicleRaceStats[j].GetWorstLap();
			if (num2 > num)
			{
				num = num2;
			}
			if (m_pVehicleRaceStats[j].IsRaceEnded())
			{
				num4 = m_pVehicleRaceStats[j].GetRaceTime();
				if (num4 > num3)
				{
					num3 = num4;
				}
			}
			array[m_pVehicleRaceStats[j].GetRank()] = m_pVehicleRaceStats[j];
		}
		for (int k = 0; k < m_iNbPlayers; k++)
		{
			if (Object.op_Implicit((Object)(object)array[k]) && !array[k].IsRaceEnded())
			{
				num3 = array[k].ForceEndRace(num, num3);
			}
		}
		m_bEndOfRace = true;
	}

	public void CrossStartLine(RcVehicleRaceStats pStats, bool _bReverse, int raceTime)
	{
		pStats.CrossStartLine(raceTime, _bReverse);
		if (_bReverse)
		{
			return;
		}
		if (pStats.GetLogicNbLap() >= m_nbOfLaps + 1)
		{
			ComputeRacePositions();
			if (pStats.GetRank() == m_iNbPlayers)
			{
				m_bEndOfRace = true;
			}
		}
		ComputeRacePositions();
	}

	public void CrossCheckPoint(RcVehicleRaceStats pStats, int _Id)
	{
		pStats.CrossCheckPoint(_Id);
	}

	public void ForceRefreshRespawn(RcVehicleRaceStats pStats)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		m_pMultiPath.ResetPosition(ref pStats.m_GuidePosition, pStats.GetVehicle().GetPosition());
	}

	public void RememberPortalCrossing(int driverId, RcPortalTrigger portal, RcPortalTrigger.PortalSide side, int raceTime, bool isFromMaster)
	{
		for (int i = 0; i < m_savedVehicleCrossings.Count; i++)
		{
			VehicleCrossing vehicleCrossing = m_savedVehicleCrossings[i];
			if (vehicleCrossing.DriverId == driverId && (Object)(object)vehicleCrossing.Portal == (Object)(object)portal && vehicleCrossing.IsFromMaster != isFromMaster)
			{
				m_savedVehicleCrossings.RemoveAt(i);
				return;
			}
		}
		m_savedVehicleCrossings.Add(new VehicleCrossing(driverId, portal, side, raceTime, isFromMaster));
	}

	public void InitCatchUp()
	{
		m_pCatchUp = ((Component)this).gameObject.AddComponent<RcCatchUp>();
		if (GkNetMgr.Instance.IsDisconnected)
		{
			if (Singleton<GameConfigurator>.Instance.Difficulty == Difficulty.EASY)
			{
				m_pCatchUp.AddFactor(-200f, 0f, 0.05f);
				m_pCatchUp.AddFactor(0f, 0f, -0.15f);
				m_pCatchUp.AddFactor(50f, 0f, -0.25f);
				m_pCatchUp.AddFactor(200f, 0f, -0.5f);
			}
			else if (Singleton<GameConfigurator>.Instance.Difficulty == Difficulty.NORMAL)
			{
				m_pCatchUp.AddFactor(-100f, 0f, 0.1f);
				m_pCatchUp.AddFactor(0f, 0f, 0.05f);
				m_pCatchUp.AddFactor(100f, 0f, -0.1f);
				m_pCatchUp.AddFactor(500f, 0f, -0.5f);
			}
			else
			{
				m_pCatchUp.AddFactor(-50f, 0f, 0.1f);
				m_pCatchUp.AddFactor(0f, 0f, 0.1f);
				m_pCatchUp.AddFactor(200f, 0f, -0.05f);
			}
		}
		else if (Singleton<GameConfigurator>.Instance.Difficulty == Difficulty.EASY)
		{
			m_pCatchUp.AddFactor(-200f, 0.1f, 0.05f);
			m_pCatchUp.AddFactor(0f, 0f, -0.05f);
			m_pCatchUp.AddFactor(50f, 0f, -0.25f);
			m_pCatchUp.AddFactor(200f, 0f, -0.5f);
		}
		else if (Singleton<GameConfigurator>.Instance.Difficulty == Difficulty.NORMAL)
		{
			m_pCatchUp.AddFactor(-100f, 0.05f, 0.1f);
			m_pCatchUp.AddFactor(0f, 0f, 0.05f);
			m_pCatchUp.AddFactor(100f, 0f, -0.1f);
			m_pCatchUp.AddFactor(500f, 0f, -0.5f);
		}
		else
		{
			m_pCatchUp.AddFactor(-50f, 0.05f, 0.1f);
			m_pCatchUp.AddFactor(0f, 0f, 0.1f);
			m_pCatchUp.AddFactor(200f, 0f, -0.05f);
		}
	}

	protected void Awake()
	{
		m_iRaceNbCheckPoints = 0;
		RcPortalTrigger[] array = (RcPortalTrigger[])(object)Object.FindObjectsOfType(typeof(RcPortalTrigger));
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].m_eActionType == RcPortalTrigger.PortalAction.CheckPoint)
			{
				m_iRaceNbCheckPoints++;
			}
		}
		m_pMultiPath = (RcMultiPath)(object)Object.FindObjectOfType(typeof(RcMultiPath));
		m_bRaceStarted = false;
	}

	protected void Start()
	{
		GkNetMgr.Instance.RegisterEventListener(OnNetworkEvent, register: true);
	}

	protected void OnDestroy()
	{
		GkNetMgr.Instance?.RegisterEventListener(OnNetworkEvent, register: false);
	}

	protected void Update()
	{
		if (!Singleton<GameManager>.IsInstanced || (Object)(object)Singleton<GameManager>.Instance.GameMode == (Object)null)
		{
			return;
		}
		if (m_bRaceStarted)
		{
			m_trueRaceTime += Time.deltaTime;
			m_iRaceTime = Mathf.Min(Mathf.FloorToInt(m_trueRaceTime * 1000f), MS_FOR_ONE_HOUR);
			for (int i = 0; i < m_iNbPlayers; i++)
			{
				if (Object.op_Implicit((Object)(object)m_pVehicleRaceStats[i]))
				{
					m_pVehicleRaceStats[i].RefreshTime(m_iRaceTime);
				}
			}
		}
		if (Object.op_Implicit((Object)(object)m_pMultiPath))
		{
			float refDistToEndOfRace = 0f;
			if (Object.op_Implicit((Object)(object)Singleton<GameManager>.Instance.GameMode))
			{
				float num = float.MaxValue;
				foreach (Driver value in Singleton<GameManager>.Instance.GameMode.Drivers.Values)
				{
					if (value.IsHuman)
					{
						RcVehicleRaceStats raceStats = value.Kart.RaceStats;
						if ((Object)(object)raceStats != (Object)null)
						{
							num = Mathf.Min(num, raceStats.GetDistToEndOfRace());
						}
					}
				}
				if (num != float.MaxValue)
				{
					refDistToEndOfRace = num;
				}
			}
			for (int j = 0; j < m_iNbPlayers; j++)
			{
				if (Object.op_Implicit((Object)(object)m_pVehicleRaceStats[j]))
				{
					m_pMultiPath.RefreshRespawn(m_pVehicleRaceStats[j]);
					if (Object.op_Implicit((Object)(object)m_pCatchUp))
					{
						float distToEndOfRace = m_pVehicleRaceStats[j].GetDistToEndOfRace();
						m_pCatchUp.ComputeCatchUp(m_pVehicleRaceStats[j].GetVehicle(), distToEndOfRace, refDistToEndOfRace);
					}
				}
			}
		}
		ComputeRacePositions();
	}

	private void ComputeRacePositions()
	{
		s_sortedStats.Clear();
		for (int i = 0; i < m_iNbPlayers; i++)
		{
			if (Object.op_Implicit((Object)(object)m_pVehicleRaceStats[i]))
			{
				s_sortedStats.Add(m_pVehicleRaceStats[i]);
			}
		}
		s_sortedStats.Sort(m_pVehicleComp);
		for (int j = 0; j < s_sortedStats.Count; j++)
		{
			s_sortedStats[j].SetRank(j);
			if (j == 0)
			{
				s_sortedStats[j].SetPreceding(s_sortedStats[s_sortedStats.Count - 1].GetVehicle());
			}
			else
			{
				s_sortedStats[j].SetPreceding(s_sortedStats[j - 1].GetVehicle());
			}
			if (j == s_sortedStats.Count - 1)
			{
				s_sortedStats[j].SetPursuant(s_sortedStats[0].GetVehicle());
			}
			else
			{
				s_sortedStats[j].SetPursuant(s_sortedStats[j + 1].GetVehicle());
			}
		}
	}

	private void OnNetworkEvent(GkNetMgr.Event evt)
	{
		if (evt == GkNetMgr.Event.MASTER_CLIENT_SWITCHED && GkNetMgr.Instance.IsMasterClient)
		{
			ReplaySavedPortalCrossings();
		}
	}

	private void ReplaySavedPortalCrossings()
	{
		foreach (VehicleCrossing savedVehicleCrossing in m_savedVehicleCrossings)
		{
			savedVehicleCrossing.Portal.SendVehicleTriggered(savedVehicleCrossing.DriverId, savedVehicleCrossing.Side, savedVehicleCrossing.RaceTime);
		}
		m_savedVehicleCrossings.Clear();
	}
}
