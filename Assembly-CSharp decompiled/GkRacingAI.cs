using System;
using Aube;
using UnityEngine;

public class GkRacingAI : RacingAI
{
	public delegate void ManageDelegate(bool bCheckBonusBehind, bool bCheckBonusForward, bool bCheckForward, bool bCheckBehind, float fBonusDistance, float fVehicleForwardDistance, float fVehicleBehindDistance, float fItemColRadius, float fItemSpeed);

	private float _bonusDefenseDelay;

	private float _bonusAttackDelay;

	private float _bonusDelayMax;

	private float _bonusTimer;

	private float _bonusMaxTimer;

	private float _tryDetachDiamondTimer;

	private float _pieBeforeDistance;

	private float _pieBehindDistance;

	private float _diamondBeforeDistance;

	private float _diamondBehindDistance;

	private float _defenseZoneRadius;

	private float _magicDistance;

	private float _shootChance;

	private bool m_bCanAttack;

	private bool m_bKeepItem;

	private float _keepItemChance;

	public Action<GkRacingAI> OnNeedPath;

	private float _RatioItemSphereCollider = 1.3f;

	private bool _wantDetachDiamond;

	private bool _DontUseItem;

	public ManageDelegate Manage;

	public override void Init()
	{
		base.Init();
		_bonusTimer = 0f;
		_bonusMaxTimer = 0f;
		BehaviourSettings behaviourSettings = Singleton<GameConfigurator>.Instance.AISettings.BehaviourSettings;
		switch (Singleton<GameConfigurator>.Instance.Difficulty)
		{
		case Difficulty.EASY:
			_bonusDefenseDelay = behaviourSettings.EasyBonusDelay;
			break;
		case Difficulty.NORMAL:
			_bonusDefenseDelay = behaviourSettings.NormalBonusDelay;
			break;
		case Difficulty.HARD:
			_bonusDefenseDelay = behaviourSettings.HardBonusDelay;
			break;
		}
		_bonusDelayMax = behaviourSettings.BonusDelayMax + Random.Range(behaviourSettings.BonusDelayBeforeUseMin, behaviourSettings.BonusDelayBeforeUseMax);
		_bonusAttackDelay = Random.Range(behaviourSettings.BonusDelayBeforeUseMin, behaviourSettings.BonusDelayBeforeUseMax);
		_pieBeforeDistance = behaviourSettings.PieBeforeDistance;
		_pieBehindDistance = behaviourSettings.PieBehindDistance;
		_diamondBeforeDistance = behaviourSettings.DiamondBeforeDistance;
		_diamondBehindDistance = behaviourSettings.DiamondBehindDistance;
		_magicDistance = behaviourSettings.MagicDistance;
		_defenseZoneRadius = behaviourSettings.DefenseZoneRadius;
		_shootChance = behaviourSettings.ShootChance.GetChance(_level);
		_keepItemChance = behaviourSettings.KeepItemChance;
		_RatioItemSphereCollider = behaviourSettings.RatioSphereCollider;
		_tryDetachDiamondTimer = 0f;
		_wantDetachDiamond = false;
		_DontUseItem = false;
		Kart kart = (Kart)Vehicle;
		kart.OnHit = (Action)Delegate.Combine(kart.OnHit, new Action(Reset));
		if (_level == E_AILevel.BAD)
		{
			Manage = ManageAI;
		}
		else
		{
			Manage = ManageAI;
		}
	}

	public override void StartAntiJam()
	{
		base.StartAntiJam();
		if (OnNeedPath != null)
		{
			RcFastValuePath rcFastValuePath = (RcFastValuePath)CurrentPath;
			if (rcFastValuePath.PathType == E_PathType.SHORTCUT || rcFastValuePath.PathType == E_PathType.NONE)
			{
				OnNeedPath(this);
				_jamTime = 0f;
				_reverseTime = 0f;
				_antiJamTime = 0f;
				Reset();
			}
		}
	}

	public override void Update()
	{
		base.Update();
		Kart kart = (Kart)Vehicle;
		BonusCategory item = kart.GetBonusMgr().GetItem(0);
		if (!kart.GetBonusMgr().CanGetItem(0) && Singleton<GameManager>.Instance.GameMode.GameState != E_GameState.Podium)
		{
			_bonusTimer += Time.deltaTime;
			if (!m_bKeepItem)
			{
				_bonusMaxTimer += Time.deltaTime;
			}
			else if (!kart.GetBonusMgr().CanGetItem(1))
			{
				m_bKeepItem = false;
			}
			if (_bonusTimer > _bonusDefenseDelay)
			{
				m_bCanAttack = ((_bonusMaxTimer > _bonusAttackDelay) ? true : false);
				_bonusTimer -= _bonusDefenseDelay;
				switch (item)
				{
				case BonusCategory.UFO:
				case BonusCategory.NAP:
					if ((float)Singleton<RandomManager>.Instance.Next(0, 100) < _shootChance && (item == BonusCategory.NAP || (item == BonusCategory.UFO && kart.RaceStats.GetRank() != 0)))
					{
						ActivateBonus(kart, pBehind: false);
					}
					break;
				case BonusCategory.LASAGNA:
					if (kart.HasDiamondAttached && (float)Singleton<RandomManager>.Instance.Next(0, 100) < _shootChance)
					{
						ActivateBonus(kart, pBehind: false);
					}
					break;
				case BonusCategory.DIAMOND:
				{
					DiamondBonusEntity component4 = Aube.Singleton<GKResourcesManager>.Instance.BonusPrefab[GKResourcesManager.GKResources.DIAMOND].GetComponent<DiamondBonusEntity>();
					Manage(bCheckBonusBehind: true, bCheckBonusForward: false, bCheckForward: true, bCheckBehind: true, _defenseZoneRadius, _diamondBeforeDistance, _diamondBehindDistance, component4.MinDistance * _RatioItemSphereCollider, Singleton<GameConfigurator>.Instance.AISettings.BehaviourSettings.DiamondBeforeDistance / (component4.LifeTime * 0.5f));
					break;
				}
				case BonusCategory.PIE:
				{
					PieBonusEntity component = Aube.Singleton<GKResourcesManager>.Instance.BonusPrefab[GKResourcesManager.GKResources.PIE].GetComponent<PieBonusEntity>();
					Manage(bCheckBonusBehind: true, bCheckBonusForward: true, bCheckForward: true, bCheckBehind: true, _defenseZoneRadius, _pieBeforeDistance, _pieBehindDistance, ((Component)component).GetComponent<SphereCollider>().radius * _RatioItemSphereCollider, component.GetMsSpeed());
					break;
				}
				case BonusCategory.AUTOLOCK_PIE:
				{
					AutolockPieBonusEntity component3 = Aube.Singleton<GKResourcesManager>.Instance.BonusPrefab[GKResourcesManager.GKResources.AUTOLOCK_PIE].GetComponent<AutolockPieBonusEntity>();
					if (kart.RaceStats.GetRank() == 0)
					{
						Manage(bCheckBonusBehind: true, bCheckBonusForward: true, bCheckForward: false, bCheckBehind: true, _defenseZoneRadius, 0f, _pieBehindDistance, ((Component)component3).GetComponent<SphereCollider>().radius * _RatioItemSphereCollider, component3.GetMsSpeed());
					}
					else
					{
						Manage(bCheckBonusBehind: true, bCheckBonusForward: true, bCheckForward: true, bCheckBehind: true, _defenseZoneRadius, 0f, _pieBehindDistance, ((Component)component3).GetComponent<SphereCollider>().radius * _RatioItemSphereCollider, component3.GetMsSpeed());
					}
					break;
				}
				case BonusCategory.MAGIC:
				{
					MagicBonusEntity component2 = Aube.Singleton<GKResourcesManager>.Instance.BonusPrefab[GKResourcesManager.GKResources.MAGIC].GetComponent<MagicBonusEntity>();
					Manage(bCheckBonusBehind: false, bCheckBonusForward: false, bCheckForward: true, bCheckBehind: false, 0f, _magicDistance, 0f, ((Component)component2).GetComponent<SphereCollider>().radius * _RatioItemSphereCollider, RcUtils.KphToMs(component2.Speed));
					break;
				}
				case BonusCategory.PARFUME:
					if (kart.GetBonusMgr().GetBonusValue(BonusCategory.PARFUME, EBonusCustomEffect.REPULSE) != 0f)
					{
						if (!m_bCanAttack)
						{
							break;
						}
						if ((float)Singleton<RandomManager>.Instance.Next(0, 100) < _shootChance)
						{
							Kart kart2 = (Kart)kart.RaceStats.GetPreceding();
							if ((Object)(object)kart2 != (Object)null && Mathf.Abs(kart2.RaceStats.GetDistToEndOfRace() - kart.RaceStats.GetDistToEndOfRace()) < _defenseZoneRadius * 3f)
							{
								ActivateBonus(kart, pBehind: false);
								break;
							}
							kart2 = (Kart)kart.RaceStats.GetPursuant();
							if ((Object)(object)kart2 != (Object)null && Mathf.Abs(kart2.RaceStats.GetDistToEndOfRace() - kart.RaceStats.GetDistToEndOfRace()) < _defenseZoneRadius * 3f)
							{
								ActivateBonus(kart, pBehind: false);
							}
						}
						else
						{
							BehaviourSettings behaviourSettings = Singleton<GameConfigurator>.Instance.AISettings.BehaviourSettings;
							_bonusAttackDelay += Random.Range(behaviourSettings.BonusDelayBeforeUseMin, behaviourSettings.BonusDelayBeforeUseMax);
						}
						break;
					}
					if (kart.OnUfoCatchMe == null)
					{
						kart.OnUfoCatchMe = (Action<Kart>)Delegate.Combine(kart.OnUfoCatchMe, new Action<Kart>(UseParfume));
					}
					if (kart.IsSleeping() && (float)Singleton<RandomManager>.Instance.Next(0, 100) < _shootChance && !_DontUseItem)
					{
						ActivateBonus(kart, pBehind: false);
						break;
					}
					if (kart.HasDiamondAttached && (float)Singleton<RandomManager>.Instance.Next(0, 100) < _shootChance && !_DontUseItem)
					{
						ActivateBonus(kart, pBehind: false);
						break;
					}
					if (kart.HasDiamondAttached)
					{
						_DontUseItem = true;
					}
					Manage(bCheckBonusBehind: true, bCheckBonusForward: true, bCheckForward: false, bCheckBehind: false, _defenseZoneRadius, 0f, 0f, 0f, 0f);
					break;
				case BonusCategory.SPRING:
					if ((kart.HasDiamondAttached || kart.HasNapEffect()) && (float)Singleton<RandomManager>.Instance.Next(0, 100) < _shootChance && !_DontUseItem)
					{
						ActivateBonus(kart, pBehind: false);
						break;
					}
					if (kart.HasDiamondAttached || kart.HasNapEffect())
					{
						_DontUseItem = true;
					}
					Manage(bCheckBonusBehind: true, bCheckBonusForward: true, bCheckForward: false, bCheckBehind: false, _defenseZoneRadius, 0f, 0f, 0f, 0f);
					break;
				}
			}
			else
			{
				m_bKeepItem = (((float)Singleton<RandomManager>.Instance.Next(0, 100) < _keepItemChance) ? true : false);
			}
			if (_bonusMaxTimer > _bonusDelayMax)
			{
				_bonusMaxTimer = 0f;
				ForceThrow(item);
			}
		}
		if (kart.HasDiamondAttached)
		{
			if (_tryDetachDiamondTimer > 0f)
			{
				_tryDetachDiamondTimer -= Time.deltaTime;
			}
			if (!(_tryDetachDiamondTimer <= 0f))
			{
				return;
			}
			if (!_wantDetachDiamond)
			{
				if ((float)Singleton<RandomManager>.Instance.Next(0, 100) < _shootChance)
				{
					_wantDetachDiamond = true;
				}
				else
				{
					_tryDetachDiamondTimer = _bonusDefenseDelay * 10f;
				}
			}
			else if (kart.IsOnGround())
			{
				kart.UpdateDriftJump(0f, 1f, 0f);
				_tryDetachDiamondTimer = 0.5f;
			}
		}
		else
		{
			_wantDetachDiamond = false;
		}
	}

	public void ForceThrow(BonusCategory item)
	{
		switch (item)
		{
		case BonusCategory.PIE:
		case BonusCategory.AUTOLOCK_PIE:
		case BonusCategory.SPRING:
		case BonusCategory.DIAMOND:
		case BonusCategory.PARFUME:
			ActivateBonus((Kart)Vehicle, pBehind: true);
			break;
		case BonusCategory.LASAGNA:
		case BonusCategory.NAP:
		case BonusCategory.MAGIC:
			ActivateBonus((Kart)Vehicle, pBehind: false);
			break;
		case BonusCategory.UFO:
			break;
		}
	}

	public void ActivateBonus(Kart pKart, bool pBehind)
	{
		BehaviourSettings behaviourSettings = Singleton<GameConfigurator>.Instance.AISettings.BehaviourSettings;
		pKart.GetBonusMgr().ActivateBonus(pBehind);
		_bonusTimer = 0f;
		_bonusMaxTimer = 0f;
		_bonusAttackDelay = Random.Range(behaviourSettings.BonusDelayBeforeUseMin, behaviourSettings.BonusDelayBeforeUseMax);
		_bonusDelayMax = behaviourSettings.BonusDelayMax + Random.Range(behaviourSettings.BonusDelayBeforeUseMin, behaviourSettings.BonusDelayBeforeUseMax);
		m_bKeepItem = false;
		_DontUseItem = false;
		if (pKart.OnUfoCatchMe != null)
		{
			pKart.OnUfoCatchMe = (Action<Kart>)Delegate.Remove(pKart.OnUfoCatchMe, new Action<Kart>(UseParfume));
		}
	}

	public override void DebugDrawGizmos()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		base.DebugDrawGizmos();
		Kart kart = (Kart)Vehicle;
		Vector3 forward = ((Component)kart).transform.parent.forward;
		forward.Normalize();
		Vector3 position = kart.GetPosition();
		Debug.DrawLine(position, position + forward * 10f, Color.white);
		Debug.DrawLine(position, position + kart.GetCameraAt() * 10f, Color.green);
	}

	public bool checkEntity(BonusEntity entity, Kart kart, float bonusDistance, float itemColRadius)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		Vector3 launchHorizontalDirection = kart.LaunchHorizontalDirection;
		Vector2 val = new Vector2(launchHorizontalDirection.x, launchHorizontalDirection.z);
		Vector2 val2 = new Vector2(((Component)kart).transform.position.x, ((Component)kart).transform.position.z);
		float radius = kart.GetVehiclePhysic().radius;
		float radius2 = ((Component)entity).GetComponent<SphereCollider>().radius;
		if (((Component)entity).gameObject.activeSelf && entity.IsStatic())
		{
			Vector2 val3 = entity.GetFlatPosition() - val2;
			if (val3.sqrMagnitude < bonusDistance)
			{
				float num = Vector2.Dot(val, val3);
				float num2 = radius + radius2;
				if (num > 0f && val3.sqrMagnitude - num * num < num2 * num2)
				{
					num2 = radius2 + itemColRadius;
					if (itemColRadius == 0f || val3.sqrMagnitude - num * num < num2 * num2)
					{
						ActivateBonus(kart, pBehind: false);
						return true;
					}
				}
			}
		}
		return false;
	}

	public void ManageAI(bool bCheckBonusBehind, bool bCheckBonusForward, bool bCheckForward, bool bCheckBehind, float fBonusDistance, float fVehicleForwardDistance, float fVehicleBehindDistance, float fItemColRadius, float fItemSpeed)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0409: Unknown result type (might be due to invalid IL or missing references)
		//IL_0413: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_043e: Unknown result type (might be due to invalid IL or missing references)
		//IL_044f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0459: Unknown result type (might be due to invalid IL or missing references)
		//IL_045e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0462: Unknown result type (might be due to invalid IL or missing references)
		//IL_0467: Unknown result type (might be due to invalid IL or missing references)
		//IL_042a: Unknown result type (might be due to invalid IL or missing references)
		//IL_042e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0433: Unknown result type (might be due to invalid IL or missing references)
		//IL_0472: Unknown result type (might be due to invalid IL or missing references)
		//IL_0483: Unknown result type (might be due to invalid IL or missing references)
		//IL_048d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0494: Unknown result type (might be due to invalid IL or missing references)
		//IL_049b: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04db: Unknown result type (might be due to invalid IL or missing references)
		//IL_04de: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0507: Unknown result type (might be due to invalid IL or missing references)
		//IL_050a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0511: Unknown result type (might be due to invalid IL or missing references)
		//IL_0516: Unknown result type (might be due to invalid IL or missing references)
		//IL_0518: Unknown result type (might be due to invalid IL or missing references)
		//IL_051a: Unknown result type (might be due to invalid IL or missing references)
		//IL_051e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0525: Unknown result type (might be due to invalid IL or missing references)
		//IL_052a: Unknown result type (might be due to invalid IL or missing references)
		//IL_052f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0530: Unknown result type (might be due to invalid IL or missing references)
		//IL_0535: Unknown result type (might be due to invalid IL or missing references)
		//IL_0537: Unknown result type (might be due to invalid IL or missing references)
		//IL_0539: Unknown result type (might be due to invalid IL or missing references)
		//IL_0597: Unknown result type (might be due to invalid IL or missing references)
		//IL_0598: Unknown result type (might be due to invalid IL or missing references)
		//IL_059a: Unknown result type (might be due to invalid IL or missing references)
		//IL_059f: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b2: Unknown result type (might be due to invalid IL or missing references)
		if ((float)Singleton<RandomManager>.Instance.Next(0, 100) > _shootChance)
		{
			return;
		}
		Kart kart = (Kart)Vehicle;
		Vector3 launchHorizontalDirection = kart.LaunchHorizontalDirection;
		Vector2 val = new Vector2(launchHorizontalDirection.x, launchHorizontalDirection.z);
		Vector2 val2 = new Vector2(((Component)kart).transform.position.x, ((Component)kart).transform.position.z);
		float radius = kart.GetVehiclePhysic().radius;
		fBonusDistance *= fBonusDistance;
		fVehicleForwardDistance *= fVehicleForwardDistance;
		fVehicleBehindDistance *= fVehicleBehindDistance;
		Vector2 val5;
		if (bCheckBonusBehind)
		{
			foreach (AutolockPieBonusEntity autolockPieEntity in Singleton<BonusMgr>.Instance.AutolockPieEntities)
			{
				if (!((Component)autolockPieEntity).gameObject.activeSelf || autolockPieEntity.IsStatic())
				{
					continue;
				}
				Vector2 val3 = val2 - autolockPieEntity.GetFlatPosition();
				if (val3.sqrMagnitude < fBonusDistance && Vector2.Dot(val, val3) > 0f)
				{
					bool pBehind = true;
					if (fItemColRadius == 0f)
					{
						pBehind = false;
					}
					ActivateBonus(kart, pBehind);
					return;
				}
			}
			foreach (PieBonusEntity pieEntity in Singleton<BonusMgr>.Instance.PieEntities)
			{
				if (!((Component)pieEntity).gameObject.activeSelf || pieEntity.IsStatic())
				{
					continue;
				}
				Vector2 val4 = val2 - pieEntity.GetFlatPosition();
				if (!(val4.sqrMagnitude < fBonusDistance))
				{
					continue;
				}
				if (fItemColRadius == 0f)
				{
					Vector2 normalized = val4.normalized;
					val5 = pieEntity.GetFlatVelocity();
					if (Vector2.Dot(normalized, val5.normalized) > 0.707f)
					{
						ActivateBonus(kart, pBehind: false);
						return;
					}
				}
				else
				{
					float num = Vector2.Dot(val, pieEntity.GetFlatVelocity());
					val5 = pieEntity.GetFlatVelocity();
					if (num / val5.magnitude > 0.707f && Vector2.Dot(val, val4) / val4.magnitude > 0.707f)
					{
						ActivateBonus(kart, pBehind: true);
						return;
					}
				}
			}
		}
		if (bCheckBonusForward)
		{
			foreach (AutolockPieBonusEntity autolockPieEntity2 in Singleton<BonusMgr>.Instance.AutolockPieEntities)
			{
				if (checkEntity(autolockPieEntity2, kart, fBonusDistance, fItemColRadius))
				{
					return;
				}
			}
			foreach (PieBonusEntity pieEntity2 in Singleton<BonusMgr>.Instance.PieEntities)
			{
				if (checkEntity(pieEntity2, kart, fBonusDistance, fItemColRadius))
				{
					return;
				}
			}
			foreach (DiamondBonusEntity diamondEntity in Singleton<BonusMgr>.Instance.DiamondEntities)
			{
				if (checkEntity(diamondEntity, kart, fBonusDistance, fItemColRadius))
				{
					return;
				}
			}
			foreach (SpringBonusEntity springEntity in Singleton<BonusMgr>.Instance.SpringEntities)
			{
				if (checkEntity(springEntity, kart, fBonusDistance, fItemColRadius))
				{
					return;
				}
			}
		}
		if (!m_bCanAttack)
		{
			return;
		}
		bool flag = false;
		bool flag2 = false;
		GameMode gameMode = Singleton<GameManager>.Instance.GameMode;
		int rank = kart.RaceStats.GetRank();
		if (bCheckForward && fVehicleForwardDistance == 0f)
		{
			ActivateBonus(kart, pBehind: false);
		}
		foreach (Driver value in gameMode.Drivers.Values)
		{
			if (!((Object)(object)value != (Object)(object)kart.Driver))
			{
				continue;
			}
			Kart kart2 = value.Kart;
			if (!((Component)kart2).gameObject.activeSelf || !((Behaviour)kart2).enabled)
			{
				continue;
			}
			RcVehiclePhysic vehiclePhysic = kart2.GetVehiclePhysic();
			Vector2 val6 = new Vector2(vehiclePhysic.GetLinearVelocity().x, vehiclePhysic.GetLinearVelocity().z);
			float magnitude = val6.magnitude;
			if (magnitude != 0f)
			{
				val6 /= magnitude;
			}
			else
			{
				val5 = new Vector2(((Component)kart2).transform.forward.x, ((Component)kart2).transform.forward.z);
				val6 = val5.normalized;
			}
			Vector2 val7 = new Vector2(((Component)kart2).transform.position.x, ((Component)kart2).transform.position.z);
			Vector2 val8 = new Vector2(val6.y, 0f - val6.x);
			float num2 = Vector2.SqrMagnitude(val2 - val7);
			if (bCheckForward && kart2.RaceStats.GetRank() < rank && num2 < fVehicleForwardDistance)
			{
				float num3 = Vector2.Dot(val8, val * fItemSpeed);
				if (num3 != 0f)
				{
					float num4 = Vector2.Dot(val8, val7 - val2) / num3;
					Vector2 val9 = val * fItemSpeed * num4;
					Vector2 val10 = val7 + val6 * magnitude * num4 - val2;
					float num5 = Vector2.Dot(val9, val10);
					float num6 = val10.sqrMagnitude - num5 * num5 / val9.sqrMagnitude;
					float num7 = fItemColRadius + radius;
					if (num6 < num7 * num7)
					{
						flag2 = true;
						bCheckBehind = false;
						break;
					}
				}
			}
			if (!bCheckBehind || flag || kart2.RaceStats.GetNbLapCompleted() < kart.RaceStats.GetNbLapCompleted() || !(num2 < fVehicleBehindDistance))
			{
				continue;
			}
			Vector2 val11 = val2 - val7;
			if (Vector2.Dot(val, val11) > 0f)
			{
				float num8 = Vector2.Dot(val6, val11);
				float num9 = fItemColRadius + radius;
				if (num8 > 0f && val11.sqrMagnitude - num8 * num8 < num9 * num9)
				{
					flag = true;
				}
			}
		}
		if (flag2)
		{
			ActivateBonus(kart, pBehind: false);
		}
		else if (flag)
		{
			ActivateBonus(kart, pBehind: true);
		}
	}

	public void UseParfume(Kart pKart)
	{
		if ((float)Singleton<RandomManager>.Instance.Next(0, 100) < _shootChance)
		{
			ActivateBonus(pKart, pBehind: false);
		}
	}
}
