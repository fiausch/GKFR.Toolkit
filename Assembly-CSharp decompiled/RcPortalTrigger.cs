using System.Collections.Generic;
using System.Diagnostics;
using Aube;
using Photon.Pun;
using UnityEngine;

public class RcPortalTrigger : MonoBehaviour, IGkNetRpc
{
	public enum PortalType
	{
		Vertical,
		Horizontal
	}

	public enum PortalSide
	{
		None,
		Normal,
		Reverse,
		Both
	}

	public enum PortalAction
	{
		StartLine,
		EndLine,
		CheckPoint,
		RefreshRespawn
	}

	public PortalType m_eTriggerType;

	public PortalSide m_eTriggerSide;

	public PortalAction m_eActionType;

	public int m_iId;

	private PortalSide m_eSideTriggered;

	private Vector3 m_vBL;

	private Vector3 m_vTR;

	private Vector3 m_vBLtoTL;

	private Vector3 m_vBLtoBR;

	private Vector3 m_vNormal;

	private RcRace m_pRace;

	private Dictionary<int, bool> m_savedIsBehindPortal = new Dictionary<int, bool>();

	public void Start()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		m_pRace = (RcRace)(object)Object.FindObjectOfType(typeof(RcRace));
		Vector3 size = ((BoxCollider)((Component)this).GetComponent<Collider>()).size;
		m_vTR = ((Component)this).transform.position + ((Component)this).transform.rotation * new Vector3(size.x, size.y, 0f);
		m_vBL = ((Component)this).transform.position + ((Component)this).transform.rotation * new Vector3(0f - size.x, 0f - size.y, 0f);
		m_vBLtoTL = (m_vBLtoBR = m_vTR - m_vBL);
		if (m_eTriggerType == PortalType.Vertical)
		{
			m_vBLtoBR.y = 0f;
			m_vBLtoTL.x = 0f;
			m_vBLtoTL.z = 0f;
		}
		else if (m_eTriggerType == PortalType.Horizontal)
		{
			m_vBLtoBR.z = 0f;
			m_vBLtoTL.x = 0f;
			m_vBLtoTL.y = 0f;
		}
		m_vNormal = Vector3.Cross(m_vBLtoBR, m_vBLtoTL);
		m_vNormal.Normalize();
		if (size.z < 2f)
		{
			Log.Warning("Portal Z size is below 2m: " + size.z, LogTag.Checkpoints, (Object)(object)this);
		}
	}

	public virtual void OnTriggerExit(Collider other)
	{
		if (!((Behaviour)this).enabled)
		{
			Log.Warning("RcPortalTrigger disabled", LogTag.Checkpoints, (Object)(object)this);
			return;
		}
		RcVehicle componentInChildren = ((Component)other).gameObject.GetComponentInChildren<RcVehicle>();
		if ((Object)(object)componentInChildren == (Object)null)
		{
			return;
		}
		bool flag = IsTriggeredBy(componentInChildren);
		m_savedIsBehindPortal.Remove(componentInChildren.GetVehicleId());
		if (!flag)
		{
			return;
		}
		RcVehicleRaceStats componentInChildren2 = ((Component)other).gameObject.GetComponentInChildren<RcVehicleRaceStats>();
		if (Object.op_Implicit((Object)(object)componentInChildren2) && Object.op_Implicit((Object)(object)m_pRace))
		{
			if (GkNetMgr.Instance.IsMasterClient)
			{
				SendVehicleTriggered(componentInChildren2.GetVehicle().GetVehicleId(), m_eSideTriggered, m_pRace.RaceTime);
			}
			else if (GkNetMgr.Instance.IsConnected)
			{
				m_pRace.RememberPortalCrossing(componentInChildren2.GetVehicle().GetVehicleId(), this, m_eSideTriggered, m_pRace.RaceTime, isFromMaster: false);
			}
			else
			{
				DoVehicleTriggered(componentInChildren2, (int)m_eSideTriggered, m_pRace.RaceTime);
			}
		}
	}

	public void SendVehicleTriggered(int driverId, PortalSide side, int raceTime)
	{
		GkNetMgr.Instance.Rpc((MonoBehaviour)(object)this, "RPCVehicleTriggered", (RpcTarget)0, driverId, (byte)side, raceTime);
	}

	public void OnTriggerEnter(Collider other)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		if (!((Behaviour)this).enabled)
		{
			Log.Warning("RcPortalTrigger disabled", LogTag.Checkpoints, (Object)(object)this);
			return;
		}
		RcVehicle componentInChildren = ((Component)other).gameObject.GetComponentInChildren<RcVehicle>();
		if ((Object)(object)componentInChildren != (Object)null && !m_savedIsBehindPortal.ContainsKey(componentInChildren.GetVehicleId()))
		{
			Vector3 position = componentInChildren.GetPosition();
			m_savedIsBehindPortal[componentInChildren.GetVehicleId()] = IsKartPositionBehindPortal(position);
		}
	}

	public void DoVehicleTriggered(RcVehicleRaceStats pStats, int side, int raceTime)
	{
		if (side == 1 || side == 2)
		{
			if (m_eActionType == PortalAction.StartLine)
			{
				m_pRace.CrossStartLine(pStats, side == 2, raceTime);
			}
			else if (m_eActionType == PortalAction.CheckPoint)
			{
				m_pRace.CrossCheckPoint(pStats, m_iId);
			}
			else if (m_eActionType == PortalAction.RefreshRespawn)
			{
				m_pRace.ForceRefreshRespawn(pStats);
			}
		}
	}

	public void OverrideTriggerEnterCoordinates(int driverId, Vector3 position)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		m_savedIsBehindPortal[driverId] = IsKartPositionBehindPortal(position);
	}

	[PunRPC]
	public void RPCVehicleTriggered(int driverId, byte side, int raceTime)
	{
		if (!GkNetMgr.Instance.IsMasterClient)
		{
			m_pRace.RememberPortalCrossing(driverId, this, (PortalSide)side, raceTime, isFromMaster: true);
		}
		if (Singleton<GameManager>.IsInstanced && (Object)(object)Singleton<GameManager>.Instance.GameMode != (Object)null && Singleton<GameManager>.Instance.GameMode.Drivers.ContainsKey(driverId))
		{
			RcVehicleRaceStats raceStats = Singleton<GameManager>.Instance.GameMode.Drivers[driverId].Kart.RaceStats;
			DoVehicleTriggered(raceStats, side, raceTime);
		}
	}

	public bool OnRpc(byte rpcId, object[] p)
	{
		if (rpcId == GkNetRpc.GetRpcId("RPCVehicleTriggered"))
		{
			RPCVehicleTriggered((int)p[0], (byte)p[1], (int)p[2]);
			return true;
		}
		return false;
	}

	private bool IsTriggeredBy(RcVehicle vehicle)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		if (m_eTriggerSide == PortalSide.None)
		{
			Log.Warning("RcPortalTrigger not configured?", LogTag.Checkpoints, (Object)(object)this);
			return false;
		}
		Vector3 position = vehicle.GetPosition();
		bool flag = IsKartPositionBehindPortal(position);
		if (!m_savedIsBehindPortal.ContainsKey(vehicle.GetVehicleId()))
		{
			Log.Warning("Vehicle exited the portal but didn't enter it!? Ignoring...", LogTag.Checkpoints);
		}
		else if (!m_savedIsBehindPortal[vehicle.GetVehicleId()] & flag)
		{
			if (m_eTriggerSide == PortalSide.Reverse || m_eTriggerSide == PortalSide.Both)
			{
				m_eSideTriggered = PortalSide.Reverse;
				return true;
			}
		}
		else if (m_savedIsBehindPortal[vehicle.GetVehicleId()] && !flag && (m_eTriggerSide == PortalSide.Normal || m_eTriggerSide == PortalSide.Both))
		{
			m_eSideTriggered = PortalSide.Normal;
			return true;
		}
		return false;
	}

	private bool IsKartPositionBehindPortal(Vector3 currentObjectPosition)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		return Vector3.Dot(currentObjectPosition - m_vBL, m_vNormal) <= 0f;
	}

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	private void DebugLog(RcVehicle vehicle, string msg)
	{
		if (((Kart)vehicle).Driver.IsHuman)
		{
			_ = ((Kart)vehicle).Driver.IsLocal;
		}
	}
}
