using System;
using Photon.Pun;
using UnityEngine;

public class AutolockPieBonusEntity : PieBonusEntity
{
	private Kart m_target;

	private bool m_offRail;

	private MultiPathPosition m_pathPosition = MultiPathPosition.NewUndefinedPosition;

	private MultiPathPosition m_nextPathPosition = MultiPathPosition.NewUndefinedPosition;

	private float m_firstDistanceToPath;

	private int m_difficulty;

	[SerializeField]
	private float m_quitRailDist = 10f;

	[SerializeField]
	private float m_catchUpOnBoost = 0.25f;

	[SerializeField]
	private AudioSource m_soundLocked;

	public override void Launch(int launcherDriverId, bool behind, Vector3 direction, Vector3 deltaPos)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		base.Launch(launcherDriverId, behind, direction, deltaPos);
		if (!behind)
		{
			RcVehicleRaceStats raceStats = m_launcher.RaceStats;
			if (raceStats.GetRank() == 0)
			{
				m_target = null;
			}
			else
			{
				m_target = (Kart)raceStats.GetPreceding();
				if ((Object)(object)m_target != (Object)null)
				{
					m_difficulty = (int)m_target.GetVehiclePhysic().Difficulty;
					m_currentSpeed = (m_target.GetVehiclePhysic().m_Speeds[m_difficulty].m_MaxSpeedKPH + m_launcher.GetBonusMgr().GetBonusValue(BonusCategory.PIE, EBonusCustomEffect.SPEED) * m_currentSpeed / 100f) * 0.5f;
					KartBonusMgr bonusMgr = m_target.GetBonusMgr();
					bonusMgr.OnLaunchBonus = (Action<BonusCategory, bool>)Delegate.Combine(bonusMgr.OnLaunchBonus, new Action<BonusCategory, bool>(OnTargetLaunchedBonus));
					Kart target = m_target;
					target.OnMagicEffect = (Action<Kart>)Delegate.Combine(target.OnMagicEffect, new Action<Kart>(ChangeTarget));
				}
			}
			m_offRail = false;
			m_rigidBody.isKinematic = !GkNetMgr.Instance.IsGameObjectMine(((Component)this).gameObject);
		}
		else
		{
			m_rigidBody.isKinematic = false;
		}
	}

	public override void SetActive(bool active)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		if (active)
		{
			if (!m_behind)
			{
				RcMultiPath.UpdateMPPosition(ref m_pathPosition, m_launcher.Transform.position, 0, 0, _2D: false);
			}
		}
		else
		{
			SetDefaultValues();
		}
	}

	public override bool OnRpc(byte rpcId, object[] p)
	{
		if (rpcId == GkNetRpc.GetRpcId("DoSynchronizeOffRail"))
		{
			DoSynchronizeOffRail();
			return true;
		}
		return base.OnRpc(rpcId, p);
	}

	protected override void FixedUpdate()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		base.FixedUpdate();
		if (!GkNetMgr.Instance.IsGameObjectMine(((Component)this).gameObject) || (Object)(object)m_target == (Object)null)
		{
			return;
		}
		Vector3 targetPoint = m_target.GetPosition();
		if (!m_offRail)
		{
			FollowPath(ref targetPoint);
		}
		Vector3 val = targetPoint - m_transform.position;
		m_direction = val.normalized;
		if (m_direction != Vector3.zero)
		{
			Quaternion val2 = default;
			val2 = Quaternion.LookRotation(m_direction);
			if (m_transform.rotation != val2)
			{
				m_transform.rotation = val2;
			}
			if (m_target.IsBoosting())
			{
				m_rigidBody.velocity = m_direction * (m_currentSpeed * (1f - m_catchUpOnBoost) + m_target.GetMaxSpeed() * m_catchUpOnBoost);
			}
			else
			{
				m_rigidBody.velocity = m_direction * m_currentSpeed;
			}
			m_rigidBody.angularVelocity = m_direction * 3f;
		}
	}

	private void FollowPath(ref Vector3 targetPoint)
	{
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_028a: Unknown result type (might be due to invalid IL or missing references)
		//IL_028f: Unknown result type (might be due to invalid IL or missing references)
		float distToEndLine = RcMultiPath.GetIdealPath().GetDistToEndLine(m_pathPosition);
		float distToEndLine2 = RcMultiPath.GetIdealPath().GetDistToEndLine(m_target.RaceStats.GetGuidePosition());
		if (Mathf.Abs(distToEndLine2 - distToEndLine) <= m_quitRailDist && distToEndLine2 <= distToEndLine)
		{
			SynchronizeOffRail();
			m_currentSpeed = m_target.GetVehiclePhysic().m_Speeds[m_difficulty].m_MaxSpeedKPH * 0.75f;
			m_currentSpeed += m_launcher.GetBonusMgr().GetBonusValue(BonusCategory.PIE, EBonusCustomEffect.SPEED) * m_currentSpeed / 100f;
			return;
		}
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
		targetPoint = m_pathPosition.section.GetSimplePath().MoveOnPath(ref m_nextPathPosition.pathPosition, ref _distance, _smooth: true);
		if (m_nextPathPosition.pathPosition.index != m_pathPosition.section.GetSimplePath().GetNbPoints() - 1 || !(_distance > 0f))
		{
			return;
		}
		RcMultiPathSection rcMultiPathSection = null;
		float num = 1E+38f;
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
			m_nextPathPosition.pathPosition = PathPosition.UNDEFINED_POSITION;
			targetPoint = rcMultiPathSection.GetSimplePath().MoveOnPath(ref m_nextPathPosition.pathPosition, ref _distance, _smooth: true);
		}
	}

	protected override void DoDestroy()
	{
		if (Object.op_Implicit((Object)(object)m_soundLocked))
		{
			m_soundLocked.Stop();
		}
		SetDefaultValues();
		base.DoDestroy();
	}

	protected override void PlayImpactParticles(GKResourcesManager.GKResources particleType, Vector3 position)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		base.PlayImpactParticles(GKResourcesManager.GKResources.AUTOLOCK_PIE_IMPACT, m_transform.position);
	}

	protected override void DoStickOnGround(Vector3 normal)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		base.DoStickOnGround(normal);
		if (Object.op_Implicit((Object)(object)m_soundLocked))
		{
			m_soundLocked.Stop();
		}
	}

	private void ChangeTarget(Kart newTarget)
	{
		Kart target = m_target;
		if ((Object)(object)target != (Object)null)
		{
			target.OnMagicEffect = (Action<Kart>)Delegate.Remove(target.OnMagicEffect, new Action<Kart>(ChangeTarget));
			KartBonusMgr bonusMgr = target.GetBonusMgr();
			bonusMgr.OnLaunchBonus = (Action<BonusCategory, bool>)Delegate.Remove(bonusMgr.OnLaunchBonus, new Action<BonusCategory, bool>(OnTargetLaunchedBonus));
		}
		if (newTarget.RaceStats.GetRank() > target.RaceStats.GetRank())
		{
			m_target = null;
			return;
		}
		m_target = newTarget;
		if ((Object)(object)newTarget != (Object)null)
		{
			newTarget.OnMagicEffect = (Action<Kart>)Delegate.Combine(newTarget.OnMagicEffect, new Action<Kart>(ChangeTarget));
			KartBonusMgr bonusMgr2 = newTarget.GetBonusMgr();
			bonusMgr2.OnLaunchBonus = (Action<BonusCategory, bool>)Delegate.Combine(bonusMgr2.OnLaunchBonus, new Action<BonusCategory, bool>(OnTargetLaunchedBonus));
			m_offRail = false;
			ComputeBaseSpeed();
			m_currentSpeed = (m_target.GetVehiclePhysic().m_Speeds[m_difficulty].m_MaxSpeedKPH + m_launcher.GetBonusMgr().GetBonusValue(BonusCategory.PIE, EBonusCustomEffect.SPEED) * m_currentSpeed / 100f) * 0.5f;
			if (Object.op_Implicit((Object)(object)m_soundLocked) && Object.op_Implicit((Object)(object)m_soundTravel))
			{
				m_soundTravel.Play();
				m_soundLocked.Stop();
			}
		}
	}

	private void SetDefaultValues()
	{
		m_pathPosition = MultiPathPosition.NewUndefinedPosition;
		m_nextPathPosition = MultiPathPosition.NewUndefinedPosition;
		m_offRail = false;
		if ((Object)(object)m_target != (Object)null)
		{
			KartBonusMgr bonusMgr = m_target.GetBonusMgr();
			bonusMgr.OnLaunchBonus = (Action<BonusCategory, bool>)Delegate.Remove(bonusMgr.OnLaunchBonus, new Action<BonusCategory, bool>(OnTargetLaunchedBonus));
			Kart target = m_target;
			target.OnMagicEffect = (Action<Kart>)Delegate.Remove(target.OnMagicEffect, new Action<Kart>(ChangeTarget));
			m_target = null;
		}
		m_firstDistanceToPath = 0f;
	}

	private void OnTargetLaunchedBonus(BonusCategory item, bool behind)
	{
		if (item == BonusCategory.SPRING && !behind && m_offRail)
		{
			ChangeTarget(m_target.RaceStats.GetPreceding() as Kart);
		}
	}

	private void SynchronizeOffRail()
	{
		if (GkNetMgr.Instance.IsConnected)
		{
			GkNetMgr.Instance.Rpc((MonoBehaviour)(object)this, "DoSynchronizeOffRail", (RpcTarget)0);
		}
		else
		{
			DoSynchronizeOffRail();
		}
	}

	[PunRPC]
	private void DoSynchronizeOffRail()
	{
		m_offRail = true;
		if (Object.op_Implicit((Object)(object)m_soundLocked) && Object.op_Implicit((Object)(object)m_soundTravel))
		{
			m_soundTravel.Stop();
			m_soundLocked.Play();
		}
	}
}
