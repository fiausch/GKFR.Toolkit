using System;
using System.Collections.Generic;
using Aube;
using UnityEngine;

public class BonusMgr : Singleton<BonusMgr>
{
	public const int MAX_BONUS_ENTITY = 20;

	private bool m_isUfoInUse;

	private Dictionary<Type, List<BonusEntity>> m_launchedBonuses = new Dictionary<Type, List<BonusEntity>>();

	public bool IsUfoInUse
	{
		get
		{
			return m_isUfoInUse;
		}
		set
		{
			m_isUfoInUse = value;
		}
	}

	public Dictionary<Type, List<BonusEntity>> LaunchedBonuses => m_launchedBonuses;

	public List<BonusEntity> PieEntities => GetLaunchedBonuses(typeof(PieBonusEntity));

	public List<BonusEntity> AutolockPieEntities => GetLaunchedBonuses(typeof(AutolockPieBonusEntity));

	public List<BonusEntity> SpringEntities => GetLaunchedBonuses(typeof(SpringBonusEntity));

	public List<BonusEntity> MagicEntities => GetLaunchedBonuses(typeof(MagicBonusEntity));

	public List<BonusEntity> DiamondEntities => GetLaunchedBonuses(typeof(DiamondBonusEntity));

	public UFOBonusEntity UFOEntity
	{
		get
		{
			if (GetLaunchedBonuses(typeof(UFOBonusEntity)).Count <= 0)
			{
				return null;
			}
			return (UFOBonusEntity)m_launchedBonuses[typeof(UFOBonusEntity)][0];
		}
	}

	public GKResourcesManager.GKResources BonusCategoryToGKResources(BonusCategory category)
	{
		return category switch
		{
			BonusCategory.PIE => GKResourcesManager.GKResources.PIE, 
			BonusCategory.AUTOLOCK_PIE => GKResourcesManager.GKResources.AUTOLOCK_PIE, 
			BonusCategory.DIAMOND => GKResourcesManager.GKResources.DIAMOND, 
			BonusCategory.SPRING => GKResourcesManager.GKResources.SPRING, 
			BonusCategory.MAGIC => GKResourcesManager.GKResources.MAGIC, 
			BonusCategory.UFO => GKResourcesManager.GKResources.UFO, 
			_ => GKResourcesManager.GKResources.PIE, 
		};
	}

	public void StartScene()
	{
		m_isUfoInUse = false;
	}

	public void Reset()
	{
		foreach (List<BonusEntity> value in m_launchedBonuses.Values)
		{
			foreach (BonusEntity item in value)
			{
				if ((Object)(object)item != (Object)null)
				{
					ReleaseViewId(item);
					if ((Object)(object)((Component)item).gameObject != (Object)null)
					{
						Aube.Singleton<GKResourcesManager>.Instance?.ReleaseInstance(((Component)item).gameObject);
					}
				}
			}
			value.Clear();
		}
		PieBonusEntity.ResetLastId();
	}

	public void ReleaseBonus(BonusEntity bonus)
	{
		ReleaseViewId(bonus);
		m_launchedBonuses[((object)bonus).GetType()].Remove(bonus);
		Aube.Singleton<GKResourcesManager>.Instance.ReleaseInstance(((Component)bonus).gameObject);
	}

	public void LaunchBonus(BonusCategory item, Kart kart, bool behind, int viewId, Vector3 direction, Vector3 deltaPos)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		switch (item)
		{
		case BonusCategory.PIE:
		case BonusCategory.AUTOLOCK_PIE:
		case BonusCategory.DIAMOND:
		case BonusCategory.UFO:
		case BonusCategory.MAGIC:
			AcquireAndLaunchBonus(item, kart, behind, viewId, direction, deltaPos);
			break;
		case BonusCategory.SPRING:
			if (behind)
			{
				AcquireAndLaunchBonus(item, kart, behind, viewId, direction, deltaPos);
			}
			else
			{
				kart.GetBonusMgr().GetBonusEffectMgr().ActivateBonusEffect(EBonusEffect.BONUSEFFECT_JUMP);
			}
			break;
		case BonusCategory.LASAGNA:
			kart.GetBonusMgr().GetBonusEffectMgr().ActivateBonusEffect(EBonusEffect.BONUSEFFECT_BOOST);
			kart.KartSound.PlaySound(17, sendToOtherClients: false);
			break;
		case BonusCategory.NAP:
			NapBehavior(kart);
			break;
		case BonusCategory.PARFUME:
			kart.GetBonusMgr().GetBonusEffectMgr().ActivateBonusEffect(EBonusEffect.BONUSEFFECT_ATTRACTED);
			break;
		}
	}

	public void AllocateBonusEffectsViewIds()
	{
		if (!GkNetMgr.Instance.IsMasterClient)
		{
			return;
		}
		foreach (Driver value in Singleton<GameManager>.Instance.GameMode.Drivers.Values)
		{
			value.Kart.BonusMgr.AllocateBonusEffectsViewIds();
		}
	}

	public int AcquireViewId()
	{
		return GkNetMgr.Instance.AcquireViewId();
	}

	private void ReleaseViewId(BonusEntity bonus)
	{
		if ((Object)(object)GkNetMgr.Instance != (Object)null && GkNetMgr.Instance.IsConnected)
		{
			GkNetMgr.Instance.ReleaseViewId(((Component)bonus).gameObject);
		}
	}

	private BonusEntity AcquireAndLaunchBonus(BonusCategory item, Kart kart, bool behind, int viewId, Vector3 direction, Vector3 deltaPos)
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		BonusEntity bonusEntity = Aube.Singleton<GKResourcesManager>.Instance.AcquireResource(BonusCategoryToGKResources(item));
		if (GkNetMgr.Instance.IsConnected)
		{
			GkNetMgr.Instance.AssignViewId(((Component)bonusEntity).gameObject, viewId, GkNetMgr.Instance.GetOwnerDriverId(((Component)kart.Driver).gameObject));
		}
		GkNetMgr.InitNetSyncMethod(((Component)bonusEntity).gameObject);
		GetLaunchedBonuses(((object)bonusEntity).GetType()).Add(bonusEntity);
		bonusEntity.Launch(kart.DriverId, behind, direction, deltaPos);
		return bonusEntity;
	}

	private List<BonusEntity> GetLaunchedBonuses(Type bonusType)
	{
		if (!m_launchedBonuses.ContainsKey(bonusType))
		{
			m_launchedBonuses.Add(bonusType, new List<BonusEntity>());
		}
		return m_launchedBonuses[bonusType];
	}

	private void NapBehavior(Kart kart)
	{
		int rank = kart.RaceStats.GetRank();
		Singleton<GameManager>.Instance.SoundManager.PlaySound(ERaceSounds.NapUsed);
		kart.Anim.LaunchSuccessAnim(pLaunch: true);
		kart.KartSound.PlayVoice((Random.value > 0.5f) ? KartSound.EVoices.Good2 : KartSound.EVoices.Good);
		foreach (Driver value in Singleton<GameManager>.Instance.GameMode.Drivers.Values)
		{
			Kart kart2 = value.Kart;
			if (kart2.DriverId != kart.DriverId && kart2.RaceStats.GetRank() < rank && !((ParfumeBonusEffect)kart2.GetBonusMgr().GetBonusEffectMgr().GetBonusEffect(EBonusEffect.BONUSEFFECT_ATTRACTED)).Activated && !kart2.Driver.IsInvulnerable)
			{
				((NapBonusEffect)kart2.GetBonusMgr().GetBonusEffectMgr().GetBonusEffect(EBonusEffect.BONUSEFFECT_SLEPT)).Launcher = kart;
				kart2.GetBonusMgr().GetBonusEffectMgr().ActivateBonusEffect(EBonusEffect.BONUSEFFECT_SLEPT);
			}
		}
	}
}
