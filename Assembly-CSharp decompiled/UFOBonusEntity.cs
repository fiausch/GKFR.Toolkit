using System.Collections.Generic;
using Photon.Pun;
using UnityEngine;

public class UFOBonusEntity : BonusEntity
{
	[SerializeField]
	public enum UFO_STATE
	{
		GOOD,
		BAD
	}

	private enum GreenRaySynchroState
	{
		NOT_SYNCHRO,
		SYNCHRO,
		FINAL
	}

	private const float OVERTAKEN_CHECK_SAFETY = 8f;

	private GreenRaySynchroState m_greenRayState;

	private RcRace m_race;

	private Kart m_target;

	private MultiPathPosition m_pathPosition = MultiPathPosition.NewUndefinedPosition;

	private MultiPathPosition m_nextPathPosition = MultiPathPosition.NewUndefinedPosition;

	private float m_firstDistanceToPath;

	private float m_currentSpeed;

	private bool m_hasPassedTarget;

	private float m_previousUfoDistanceToEndLine;

	private float m_specifiedTargetPos;

	private List<UFO> m_ufo = new List<UFO>();

	private Ray m_ray;

	private LayerMask m_colWallUfoLayerMask;

	private float m_currentTimerFinalDestination;

	private int m_ufoToMove = -1;

	private bool m_crossSection;

	private float m_timerToLeaveUfo = -1f;

	private float m_currentTimerToDestroyUFO;

	private float m_safeCounter = 6f;

	private float m_currentSafeCounter;

	private float m_bonusDuration;

	private float m_durationGreenRayTimer;

	private float m_currentDurationGreenRay;

	private int m_currentUfoIndex;

	private bool m_ufoOvertaken;

	[SerializeField]
	private float m_timerToDestroyUFO = 20f;

	[SerializeField]
	private float m_ufoHeight = 5f;

	[SerializeField]
	private float m_timerToFinalDestination = 1f;

	[SerializeField]
	private float m_endDistance = 100f;

	[SerializeField]
	private float m_speedForward = 200f;

	[SerializeField]
	private float m_durationGreenRay = 1.5f;

	[SerializeField]
	private float m_minDistToAugmentDurationGreenRay = 80f;

	[SerializeField]
	private float m_minDistToSynchronizeGreenRay = 30f;

	[SerializeField]
	private float m_minDistToStopGreenRay = 10f;

	[SerializeField]
	private float m_overtakingDistance = 15f;

	[SerializeField]
	private LayerMask m_groundCol = LayerMask.op_Implicit(0);

	[SerializeField]
	private AudioSource m_soundLaunched;

	[SerializeField]
	private AudioSource m_soundTravel;

	[SerializeField]
	private AudioSource m_soundDeploy;

	[SerializeField]
	private AudioSource m_soundIdleInplace;

	[SerializeField]
	private AudioSource m_soundChangingGreenRay;

	public float BonusDuration => m_bonusDuration;

	public float UfoHeight => m_ufoHeight;

	public LayerMask GroundCol
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return m_groundCol;
		}
	}

	public float GetDistToEndLine()
	{
		return m_previousUfoDistanceToEndLine;
	}

	public override void Launch(int launcherDriverId, bool behind, Vector3 direction, Vector3 deltaPos)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		base.Launch(launcherDriverId, behind, direction, deltaPos);
		if (GkNetMgr.Instance.IsConnected)
		{
			GkNetMgr.Instance.TransferOwnership(((Component)this).gameObject, GkNetMgr.Instance.MasterClientRoomId);
		}
		m_race = (Singleton<GameManager>.Instance.GameMode as InGameGameMode).Race;
		m_ufoOvertaken = false;
		m_currentSafeCounter = 0f;
		m_durationGreenRayTimer = m_durationGreenRay;
		m_currentDurationGreenRay = m_durationGreenRay;
		m_currentUfoIndex = 0;
		m_greenRayState = GreenRaySynchroState.NOT_SYNCHRO;
		float num = m_speedForward + m_launcher.GetBonusMgr().GetBonusValue(BonusCategory.UFO, EBonusCustomEffect.SPEED) * m_speedForward / 100f;
		m_bonusDuration = m_launcher.GetBonusMgr().GetBonusValue(BonusCategory.UFO, EBonusCustomEffect.DURATION);
		m_currentSpeed = num / 3.6f;
		m_currentTimerToDestroyUFO = 0f;
		InitPathPosition();
		ResetAllUfos();
		m_currentTimerFinalDestination = 0f;
		m_target = (Kart)m_race.GetRankedVehicle(0).GetVehicle();
		m_transform.rotation = ((Component)Launcher).transform.rotation;
		m_transform.position = ((Component)Launcher).transform.position + ((Component)m_launcher).transform.up * m_ufoHeight;
		for (int i = 0; i < m_ufo.Count; i++)
		{
			m_ufo[i].Appear();
		}
		m_state = BONUS_STATE.BONUS_LAUNCHED;
		if (Object.op_Implicit((Object)(object)m_soundLaunched) && Object.op_Implicit((Object)(object)m_soundTravel))
		{
			m_soundLaunched.Play();
			m_soundTravel.Play();
		}
	}

	public void InitPathPosition()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		RcMultiPath.UpdateMPPosition(ref m_pathPosition, m_launcher.Transform.position, 0, 0, _2D: false);
		m_previousUfoDistanceToEndLine = RcMultiPath.GetIdealPath().GetDistToEndLine(m_pathPosition);
	}

	public void SetDefaultValues()
	{
		m_pathPosition = MultiPathPosition.NewUndefinedPosition;
		m_nextPathPosition = MultiPathPosition.NewUndefinedPosition;
		m_target = null;
		m_hasPassedTarget = false;
		m_previousUfoDistanceToEndLine = 0f;
		m_specifiedTargetPos = 0f;
		m_ufoToMove = -1;
		m_crossSection = false;
		ResetAllUfos();
		m_timerToLeaveUfo = -1f;
	}

	public void PositionUfosToBlockRoad()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		m_ray.origin = m_transform.position;
		m_ray.direction = m_transform.rotation * Vector3.left;
		Vector3 zero = Vector3.zero;
		_ = Vector3.zero;
		RaycastHit val = default;
		bool flag = Physics.Raycast(m_ray, ref val, 25f, LayerMask.op_Implicit(m_colWallUfoLayerMask));
		m_ray.direction = m_transform.rotation * Vector3.down;
		RaycastHit val2 = default;
		bool flag2 = Physics.Raycast(m_ray, ref val2, 25f, LayerMask.op_Implicit(m_groundCol));
		m_ray.direction = m_transform.rotation * Vector3.right;
		RaycastHit val3 = default;
		bool flag3 = Physics.Raycast(m_ray, ref val3, 25f, LayerMask.op_Implicit(m_colWallUfoLayerMask));
		if (flag & flag3 & flag2)
		{
			zero = new Vector3(val.point.x, val2.point.y + m_ufoHeight, val.point.z);
			Vector3 val4 = new Vector3(val3.point.x, val2.point.y + m_ufoHeight, val3.point.z) - zero;
			float distanceBetweenUfos = val4.magnitude / 3f;
			SynchronizeUfoArrived(distanceBetweenUfos, zero, m_ray.direction);
		}
	}

	public void ResetAllUfos()
	{
		for (int i = 0; i < m_ufo.Count; i++)
		{
			m_ufo[i].Reset();
		}
	}

	public void UFOInPlace(int _UfoToMove)
	{
		m_state = BONUS_STATE.BONUS_ONGROUND;
		if (_UfoToMove == -1)
		{
			for (int i = 0; i < m_ufo.Count; i++)
			{
				m_ufo[i].InPlace(_ActiveComponents: true);
			}
		}
		else
		{
			m_ufo[_UfoToMove].InPlace(_ActiveComponents: false);
		}
		if (Object.op_Implicit((Object)(object)m_soundTravel) && Object.op_Implicit((Object)(object)m_soundDeploy))
		{
			m_soundDeploy.Play();
			m_soundIdleInplace.Play();
			m_soundTravel.Stop();
		}
	}

	public void MoveUfoTowardsFinalDestination(float deltaTime, int ufoToMove)
	{
		if (ufoToMove == -1)
		{
			for (int i = 0; i < m_ufo.Count; i++)
			{
				m_ufo[i].Move(deltaTime);
			}
		}
		else
		{
			m_ufo[ufoToMove].Move(deltaTime);
		}
	}

	public void RemoveUFO(bool all)
	{
		if (GkNetMgr.Instance.IsMasterClient)
		{
			GkNetMgr.Instance.Rpc((MonoBehaviour)(object)this, "DoRemoveUFO", (RpcTarget)0, all);
		}
		else if (GkNetMgr.Instance.IsDisconnected)
		{
			DoRemoveUFO(all);
		}
	}

	[PunRPC]
	public void DoRemoveUFO(bool all)
	{
		if (all)
		{
			for (int i = 0; i < m_ufo.Count; i++)
			{
				m_ufo[i].DeactivateCollider();
			}
			m_timerToLeaveUfo = 0f;
		}
		else
		{
			m_ufo[m_ufoToMove].PlayLeaveAnim();
			m_state = BONUS_STATE.BONUS_TRIGGERED;
		}
		if (Object.op_Implicit((Object)(object)m_soundDeploy))
		{
			m_soundDeploy.Stop();
			m_soundIdleInplace.Stop();
		}
	}

	[PunRPC]
	public void OnObjectEnteredUfoTrigger(int objectViewId, int ufoId)
	{
		GameObject gameObject = GkNetMgr.Instance.GetGameObject(objectViewId);
		if ((Object)(object)gameObject != (Object)null)
		{
			m_ufo[ufoId].DoOnTriggerEnter(gameObject);
		}
	}

	public void MatchToTarget(UFO ufo, Kart newTarget)
	{
		m_bonusDuration = newTarget.GetBonusMgr().GetBonusValue(BonusCategory.UFO, EBonusCustomEffect.DURATION);
		m_state = BONUS_STATE.BONUS_ANIMLAUNCHED;
		m_currentTimerFinalDestination = 0f;
		m_target = newTarget;
		for (int i = 0; i < m_ufo.Count; i++)
		{
			if ((Object)(object)m_ufo[i] != (Object)(object)ufo)
			{
				m_ufo[i].PlayLeaveAnim();
				continue;
			}
			m_ufoToMove = i;
			m_ufo[i].MoveToTarget(m_target, m_timerToFinalDestination);
		}
	}

	public void SynchronizeGoodRay(int ufoIndex, bool isGoodRayChoosen)
	{
		if (GkNetMgr.Instance.IsMasterClient)
		{
			GkNetMgr.Instance.Rpc((MonoBehaviour)(object)this, "DoChooseGoodRay", (RpcTarget)0, ufoIndex, isGoodRayChoosen);
		}
		else if (GkNetMgr.Instance.IsDisconnected)
		{
			DoChooseGoodRay(ufoIndex, isGoodRayChoosen);
		}
	}

	[PunRPC]
	public void DoChooseGoodRay(int ufoIndex, bool isGoodRayChoosen)
	{
		m_soundChangingGreenRay.Play();
		m_ufo[ufoIndex].ChangeUfoParticles(UFO_STATE.GOOD);
		m_ufo[(ufoIndex + 1) % 3].ChangeUfoParticles(UFO_STATE.BAD);
		m_ufo[(ufoIndex + 2) % 3].ChangeUfoParticles(UFO_STATE.BAD);
		m_ufo[ufoIndex].GoodRay = isGoodRayChoosen;
		if (isGoodRayChoosen)
		{
			m_greenRayState = GreenRaySynchroState.FINAL;
		}
	}

	public void LeaveUfo()
	{
		if (GkNetMgr.Instance.IsMasterClient)
		{
			GkNetMgr.Instance.Rpc((MonoBehaviour)(object)this, "DoLeaveUfo", (RpcTarget)0);
		}
		else if (GkNetMgr.Instance.IsDisconnected)
		{
			DoLeaveUfo();
		}
	}

	[PunRPC]
	public void DoLeaveUfo()
	{
		for (int i = 0; i < m_ufo.Count; i++)
		{
			m_ufo[i].PlayLeaveAnim();
			m_state = BONUS_STATE.BONUS_TRIGGERED;
		}
	}

	public void SynchronizeDistanceToEndLine(float distanceToEndLine)
	{
		if (GkNetMgr.Instance.IsMasterClient)
		{
			GkNetMgr.Instance.Rpc((MonoBehaviour)(object)this, "DoSynchronizeDistanceToEndLine", (RpcTarget)0, distanceToEndLine);
		}
		else if (GkNetMgr.Instance.IsDisconnected)
		{
			DoSynchronizeDistanceToEndLine(distanceToEndLine);
		}
	}

	[PunRPC]
	public void DoSynchronizeDistanceToEndLine(float distanceToEndLine)
	{
		m_previousUfoDistanceToEndLine = distanceToEndLine;
	}

	public void SynchronizeUfoArrived(float distanceBetweenUfos, Vector3 leftPos, Vector3 rayDirection)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		if (GkNetMgr.Instance.IsMasterClient)
		{
			GkNetMgr.Instance.Rpc((MonoBehaviour)(object)this, "DoSynchronizeUfoArrived", (RpcTarget)0, distanceBetweenUfos, leftPos, rayDirection, ((Component)this).transform.position, ((Component)this).transform.rotation);
		}
		else if (GkNetMgr.Instance.IsDisconnected)
		{
			DoSynchronizeUfoArrived(distanceBetweenUfos, leftPos, rayDirection, ((Component)this).transform.position, ((Component)this).transform.rotation);
		}
	}

	[PunRPC]
	public void DoSynchronizeUfoArrived(float distanceBetweenUfos, Vector3 leftPos, Vector3 rayDirection, Vector3 ufoBonusEntityPosition, Quaternion ufoBonusEntityRotation)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		((Component)this).transform.position = ufoBonusEntityPosition;
		((Component)this).transform.rotation = ufoBonusEntityRotation;
		GkNetTransformSync component = ((Component)this).GetComponent<GkNetTransformSync>();
		if ((Object)(object)component != (Object)null)
		{
			component.ForceTeleport();
		}
		for (int i = 0; i < m_ufo.Count; i++)
		{
			Vector3 finalPosition = leftPos + rayDirection * ((float)i * distanceBetweenUfos + distanceBetweenUfos / 2f);
			m_ufo[i].Launch(finalPosition, m_timerToFinalDestination, distanceBetweenUfos);
		}
		if (m_state == BONUS_STATE.BONUS_LAUNCHED)
		{
			m_state = BONUS_STATE.BONUS_ANIMLAUNCHED;
		}
	}

	public override bool OnRpc(byte rpcId, object[] p)
	{
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		if (rpcId == GkNetRpc.GetRpcId("DoRemoveUFO"))
		{
			DoRemoveUFO((bool)p[0]);
		}
		else if (rpcId == GkNetRpc.GetRpcId("DoChooseGoodRay"))
		{
			DoChooseGoodRay((int)p[0], (bool)p[1]);
		}
		else if (rpcId == GkNetRpc.GetRpcId("DoLeaveUfo"))
		{
			DoLeaveUfo();
		}
		else if (rpcId == GkNetRpc.GetRpcId("DoSynchronizeDistanceToEndLine"))
		{
			DoSynchronizeDistanceToEndLine((float)p[0]);
		}
		else if (rpcId == GkNetRpc.GetRpcId("DoSynchronizeUfoArrived"))
		{
			DoSynchronizeUfoArrived((float)p[0], (Vector3)p[1], (Vector3)p[2], (Vector3)p[3], (Quaternion)p[4]);
		}
		else
		{
			if (rpcId != GkNetRpc.GetRpcId("OnObjectEnteredUfoTrigger"))
			{
				return base.OnRpc(rpcId, p);
			}
			OnObjectEnteredUfoTrigger((int)p[0], (int)p[1]);
		}
		return true;
	}

	protected override void Awake()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		base.Awake();
		m_colWallUfoLayerMask = LayerMask.op_Implicit(1 << LayerMask.NameToLayer("ColWallUFO"));
		int num = 0;
		foreach (Transform item in ((Component)this).transform)
		{
			UFO component = ((Component)item).GetComponent<UFO>();
			if ((Object)(object)component != (Object)null)
			{
				component.Id = num;
				m_ufo.Add(component);
				num++;
			}
		}
	}

	private void Update()
	{
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_025c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0271: Unknown result type (might be due to invalid IL or missing references)
		//IL_0316: Unknown result type (might be due to invalid IL or missing references)
		//IL_031b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0326: Unknown result type (might be due to invalid IL or missing references)
		//IL_032b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0330: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0483: Unknown result type (might be due to invalid IL or missing references)
		//IL_048a: Unknown result type (might be due to invalid IL or missing references)
		//IL_048f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0494: Unknown result type (might be due to invalid IL or missing references)
		//IL_0498: Unknown result type (might be due to invalid IL or missing references)
		//IL_049d: Unknown result type (might be due to invalid IL or missing references)
		//IL_049f: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04de: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0504: Unknown result type (might be due to invalid IL or missing references)
		//IL_0516: Unknown result type (might be due to invalid IL or missing references)
		//IL_0468: Unknown result type (might be due to invalid IL or missing references)
		//IL_046d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0478: Unknown result type (might be due to invalid IL or missing references)
		//IL_047d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0482: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)m_target == (Object)null)
		{
			return;
		}
		float deltaTime = Time.deltaTime;
		if (m_state == BONUS_STATE.BONUS_ANIMLAUNCHED)
		{
			m_currentTimerFinalDestination += deltaTime;
			if (m_currentTimerFinalDestination > m_timerToFinalDestination)
			{
				UFOInPlace(m_ufoToMove);
			}
			else
			{
				MoveUfoTowardsFinalDestination(deltaTime, m_ufoToMove);
			}
		}
		if (GkNetMgr.Instance.IsDisconnectedOrMasterClient)
		{
			m_currentTimerToDestroyUFO += deltaTime;
			if (m_currentTimerToDestroyUFO > -1f && m_currentTimerToDestroyUFO > m_timerToDestroyUFO && m_state < BONUS_STATE.BONUS_ANIMLAUNCHED)
			{
				RemoveUFO(all: true);
				m_currentTimerToDestroyUFO = -1f;
			}
		}
		Vector3 position = m_target.GetPosition();
		if (m_state == BONUS_STATE.BONUS_LAUNCHED)
		{
			m_target = (Kart)m_race.GetRankedVehicle(0).GetVehicle();
			bool flag = false;
			float distToEndLine = RcMultiPath.GetIdealPath().GetDistToEndLine(m_pathPosition);
			if (distToEndLine - m_previousUfoDistanceToEndLine > 500f)
			{
				flag = true;
			}
			float distToEndLine2 = RcMultiPath.GetIdealPath().GetDistToEndLine(m_target.RaceStats.GetGuidePosition());
			if ((Object)(object)m_target == (Object)(object)m_launcher || (Mathf.Abs(distToEndLine2 - distToEndLine) < 15f && distToEndLine < distToEndLine2))
			{
				m_hasPassedTarget = true;
			}
			RcFastValuePath rcFastValuePath = null;
			if (RcMultiPath.GetIdealPath().BValuePaths)
			{
				rcFastValuePath = (RcFastValuePath)m_pathPosition.section.GetSimplePath();
			}
			if (m_hasPassedTarget && Mathf.Abs(((m_specifiedTargetPos != 0f) ? m_specifiedTargetPos : distToEndLine2) - distToEndLine) > m_endDistance && !flag && rcFastValuePath != null && (rcFastValuePath.GetIntPointValue(m_pathPosition.pathPosition.index) & 2) == 0 && !m_crossSection)
			{
				if (GkNetMgr.Instance.IsDisconnectedOrMasterClient)
				{
					PositionUfosToBlockRoad();
				}
			}
			else
			{
				if (flag && Mathf.Abs(distToEndLine2 - m_previousUfoDistanceToEndLine) < m_endDistance)
				{
					m_specifiedTargetPos = distToEndLine - m_endDistance;
				}
				SynchronizeDistanceToEndLine(distToEndLine);
				RcMultiPath.UpdateMPPosition(ref m_pathPosition, m_transform.position, 3, 1, _2D: false);
				m_nextPathPosition = m_pathPosition;
				if (m_firstDistanceToPath == 0f)
				{
					m_firstDistanceToPath = 5f + Mathf.Clamp(Mathf.Abs(m_pathPosition.section.GetSimplePath().GetSignedDistToSegment2D(m_transform.position, m_pathPosition.pathPosition.index, Vector3.up)), 0f, 50f);
				}
				else if (m_firstDistanceToPath > 5f && Mathf.Abs(m_pathPosition.section.GetSimplePath().GetSignedDistToSegment2D(m_transform.position, m_pathPosition.pathPosition.index, Vector3.up)) < 1f)
				{
					m_firstDistanceToPath = 5f;
				}
				float _distance = m_firstDistanceToPath;
				position = m_pathPosition.section.GetSimplePath().MoveOnPath(ref m_nextPathPosition.pathPosition, ref _distance, _smooth: true) + Vector3.up * m_ufoHeight;
				if (m_nextPathPosition.pathPosition.index == m_pathPosition.section.GetSimplePath().GetNbPoints() - 1 && _distance > 0f)
				{
					RcMultiPathSection rcMultiPathSection = null;
					float num = float.MaxValue;
					RcMultiPathSection[] pAfterBranches = m_pathPosition.section.m_pAfterBranches;
					foreach (RcMultiPathSection rcMultiPathSection2 in pAfterBranches)
					{
						if ((Object)(object)m_target.RaceStats.GetGuidePosition().section == (Object)(object)rcMultiPathSection2)
						{
							rcMultiPathSection = rcMultiPathSection2;
							break;
						}
						if (Object.op_Implicit((Object)(object)rcMultiPathSection2) && rcMultiPathSection2.GetDistToEndLine() < num)
						{
							rcMultiPathSection = rcMultiPathSection2;
							num = rcMultiPathSection2.GetDistToEndLine();
						}
					}
					if ((Object)(object)rcMultiPathSection != (Object)null)
					{
						if (m_hasPassedTarget && m_pathPosition.section.m_pAfterBranches.Length > 1)
						{
							m_crossSection = true;
						}
						else if (m_hasPassedTarget && m_crossSection && m_pathPosition.section.m_pAfterBranches.Length == 1)
						{
							m_crossSection = false;
						}
						m_nextPathPosition.pathPosition = PathPosition.UNDEFINED_POSITION;
						position = rcMultiPathSection.GetSimplePath().MoveOnPath(ref m_nextPathPosition.pathPosition, ref _distance, _smooth: true) + Vector3.up * m_ufoHeight;
					}
				}
				Vector3 val = position - m_transform.position;
				Vector3 normalized = val.normalized;
				if (normalized != Vector3.zero && GkNetMgr.Instance.IsDisconnectedOrMasterClient)
				{
					Transform transform = m_transform;
					transform.position += deltaTime * normalized * m_currentSpeed;
					Quaternion val2 = default;
					val2 = Quaternion.LookRotation(normalized);
					if (m_transform.rotation != val2)
					{
						m_transform.rotation = val2;
					}
				}
			}
		}
		else if (m_state == BONUS_STATE.BONUS_ONGROUND)
		{
			float distanceToTarget = 0f;
			if (m_greenRayState == GreenRaySynchroState.NOT_SYNCHRO || (m_greenRayState == GreenRaySynchroState.SYNCHRO && GkNetMgr.Instance.IsDisconnectedOrMasterClient))
			{
				UpdateWhichRayIsGoodRay(deltaTime, ref distanceToTarget);
			}
			if (GkNetMgr.Instance.IsDisconnectedOrMasterClient)
			{
				CheckForTargetOvertakingUFO();
			}
			switch (m_greenRayState)
			{
			case GreenRaySynchroState.NOT_SYNCHRO:
				if (distanceToTarget <= m_minDistToSynchronizeGreenRay)
				{
					m_greenRayState = GreenRaySynchroState.SYNCHRO;
				}
				break;
			case GreenRaySynchroState.SYNCHRO:
				if (GkNetMgr.Instance.IsDisconnectedOrMasterClient && distanceToTarget < m_minDistToStopGreenRay)
				{
					SynchronizeGoodRay(m_currentUfoIndex, isGoodRayChoosen: true);
				}
				if (distanceToTarget > m_minDistToSynchronizeGreenRay)
				{
					m_greenRayState = GreenRaySynchroState.NOT_SYNCHRO;
				}
				break;
			}
		}
		else if (m_state == BONUS_STATE.BONUS_TRIGGERED)
		{
			bool flag2 = true;
			m_currentSafeCounter += deltaTime;
			for (int j = 0; j < m_ufo.Count; j++)
			{
				if (m_ufo[j].AnimLeaveIsPlaying())
				{
					flag2 = false;
					break;
				}
			}
			if (m_currentSafeCounter >= m_safeCounter)
			{
				flag2 = true;
			}
			if (flag2)
			{
				NetDestroy();
			}
		}
		if (m_timerToLeaveUfo != -1f)
		{
			m_timerToLeaveUfo += deltaTime;
			if (m_timerToLeaveUfo > 0.8f)
			{
				LeaveUfo();
				m_timerToLeaveUfo = -1f;
			}
		}
	}

	private void UpdateWhichRayIsGoodRay(float dt, ref float distanceToTarget)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		m_target = (Kart)m_race.GetRankedVehicle(0).GetVehicle();
		Vector3 val = m_target.GetPosition() - ((Component)this).transform.position;
		distanceToTarget = val.magnitude;
		float num = Mathf.InverseLerp(m_minDistToAugmentDurationGreenRay, 0f, distanceToTarget);
		m_durationGreenRayTimer += dt;
		if (m_durationGreenRay * (num * 5f) > m_durationGreenRay)
		{
			m_currentDurationGreenRay = m_durationGreenRay * (num * 5f);
		}
		if (m_durationGreenRayTimer >= m_currentDurationGreenRay)
		{
			m_currentUfoIndex = (m_currentUfoIndex + 1) % m_ufo.Count;
			if (m_greenRayState == GreenRaySynchroState.NOT_SYNCHRO)
			{
				DoChooseGoodRay(m_currentUfoIndex, isGoodRayChoosen: false);
			}
			else if (GkNetMgr.Instance.IsDisconnectedOrMasterClient)
			{
				SynchronizeGoodRay(m_currentUfoIndex, isGoodRayChoosen: false);
			}
			m_durationGreenRayTimer = 0f;
		}
	}

	private void CheckForTargetOvertakingUFO()
	{
		if (!m_ufoOvertaken)
		{
			RcMultiPath idealPath = RcMultiPath.GetIdealPath();
			float totalLength = idealPath.TotalLength;
			float num = totalLength - m_race.GetRankedVehicle(0).GetDistToEndLine();
			float num2 = totalLength - idealPath.GetDistToEndLine(m_pathPosition);
			float num3 = ((num > num2) ? (num - num2) : (num + totalLength - num2));
			if (num3 > m_overtakingDistance && num3 < m_overtakingDistance + 8f)
			{
				m_ufoOvertaken = true;
				RemoveUFO(all: true);
			}
		}
	}

	protected override void DoDestroy()
	{
		SetDefaultValues();
		Singleton<BonusMgr>.Instance.IsUfoInUse = false;
		base.DoDestroy();
	}

	public UFOBonusEntity()
	{
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
	}
}
