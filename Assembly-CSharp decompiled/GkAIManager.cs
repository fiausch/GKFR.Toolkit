using System;
using UnityEngine;

[Serializable]
public class GkAIManager : RacingAIManager
{
	protected PathSettings _pathSettings;

	protected BehaviourSettings _behaviourSettings;

	protected Difficulty _difficulty = Difficulty.NORMAL;

	public override void Init(AIPathHandler pPathModule)
	{
		base.Init(pPathModule);
		_pathSettings = Singleton<GameConfigurator>.Instance.AISettings.PathSettings;
		_behaviourSettings = Singleton<GameConfigurator>.Instance.AISettings.BehaviourSettings;
		_difficulty = Singleton<GameConfigurator>.Instance.Difficulty;
	}

	public override RacingAI CreateAI()
	{
		GkRacingAI gkRacingAI = new GkRacingAI();
		gkRacingAI.OnNeedPath = (Action<GkRacingAI>)Delegate.Combine(gkRacingAI.OnNeedPath, new Action<GkRacingAI>(GivePath));
		return gkRacingAI;
	}

	protected override void CheckPositionOnPath(RacingAI ai)
	{
		if (!(ai.CurrentPath is RcFastValuePath))
		{
			return;
		}
		RcFastValuePathComp point = ((RcFastValuePath)ai.CurrentPath).GetPoint(ai.CurrentPathIndex);
		if (point is GkFastPathValueComp)
		{
			GkFastPathValueComp gkFastPathValueComp = (GkFastPathValueComp)point;
			float value = gkFastPathValueComp.GetValue();
			Kart kart = (Kart)ai.Vehicle;
			BonusCategory item = kart.GetBonusMgr().GetItem(0);
			bool flag = gkFastPathValueComp.ChangePath;
			if (value != 0f)
			{
				if (!gkFastPathValueComp.UseBonus)
				{
					flag = ((item == (BonusCategory)(int)value) ? true : false);
				}
				else if (item == (BonusCategory)(int)value)
				{
					if (kart.IsInShortCut || IsMore(_behaviourSettings.ShootChance.GetChance(ai.Level)))
					{
						((GkRacingAI)ai).ActivateBonus(kart, gkFastPathValueComp.Behind);
					}
				}
				else
				{
					flag = gkFastPathValueComp.ChangePathIfNoCondition;
				}
			}
			if (!flag)
			{
				return;
			}
			kart.IsInShortCut = false;
			if ((int)ai.Vehicle.GetArcadeDriftFactor() != 0 || ai.VirtualController.m_NoPathChange)
			{
				return;
			}
			if ((Object)(object)gkFastPathValueComp.Path != (Object)null)
			{
				if (TakeShortcut(ai.Level))
				{
					_pathModule.SetPathAvailable((RcFastValuePath)ai.CurrentPath);
					ai.IdealPath = _pathModule.GetShortcut(((Object)gkFastPathValueComp.Path).GetInstanceID());
					ai.PathPosition = PathPosition.UNDEFINED_POSITION;
					kart.IsInShortCut = true;
				}
			}
			else
			{
				GivePath((GkRacingAI)ai);
			}
		}
		else
		{
			if (!(point is GkFastPathDriftValueComp))
			{
				return;
			}
			E_DriftOrientation orientation = ((GkFastPathDriftValueComp)point).Orientation;
			if (orientation == E_DriftOrientation.None || IsMore(_behaviourSettings.DriftChance.GetChance(ai.Level)))
			{
				int num = (int)orientation;
				ai.Vehicle.SetArcadeDriftFactor(num);
				if (orientation != E_DriftOrientation.None)
				{
					((Kart)ai.Vehicle).UpdateDriftJump(num, 1f, 1f);
					((Kart)ai.Vehicle).isDriftHold = true;
				}
				else
				{
					((Kart)ai.Vehicle).UpdateDriftJump(num, 0f, 0f);
					((Kart)ai.Vehicle).isDriftHold = false;
				}
			}
		}
	}

	public void GivePath(GkRacingAI pAi)
	{
		E_PathType pathType = GetPathType(pAi.Level);
		_pathModule.SetPathAvailable((RcFastValuePath)pAi.CurrentPath);
		pAi.IdealPath = _pathModule.GetAvailablePath(pathType, pAi.Level);
		pAi.PathPosition = PathPosition.UNDEFINED_POSITION;
	}

	public bool IsMore(int probabilityPercent)
	{
		int num = Singleton<RandomManager>.Instance.Next(1, 100);
		return probabilityPercent >= num;
	}

	public bool TakeShortcut(E_AILevel pLevel)
	{
		if (Singleton<GameManager>.Instance.GameMode.GameState != E_GameState.Race)
		{
			return false;
		}
		switch (pLevel)
		{
		case E_AILevel.GOOD:
			if (_difficulty == Difficulty.EASY)
			{
				return IsMore(_pathSettings.EasyShortcutPathChance.Good);
			}
			if (_difficulty == Difficulty.NORMAL)
			{
				return IsMore(_pathSettings.NormalShortcutPathChance.Good);
			}
			if (_difficulty == Difficulty.HARD)
			{
				return IsMore(_pathSettings.HardShortcutPathChance.Good);
			}
			return false;
		case E_AILevel.AVERAGE:
			if (_difficulty == Difficulty.EASY)
			{
				return IsMore(_pathSettings.EasyShortcutPathChance.Average);
			}
			if (_difficulty == Difficulty.NORMAL)
			{
				return IsMore(_pathSettings.NormalShortcutPathChance.Average);
			}
			if (_difficulty == Difficulty.HARD)
			{
				return IsMore(_pathSettings.HardShortcutPathChance.Average);
			}
			return false;
		case E_AILevel.BAD:
			if (_difficulty == Difficulty.EASY)
			{
				return IsMore(_pathSettings.EasyShortcutPathChance.Bad);
			}
			if (_difficulty == Difficulty.NORMAL)
			{
				return IsMore(_pathSettings.NormalShortcutPathChance.Bad);
			}
			if (_difficulty == Difficulty.HARD)
			{
				return IsMore(_pathSettings.HardShortcutPathChance.Bad);
			}
			return false;
		default:
			return false;
		}
	}

	public E_PathType GetPathType(E_AILevel pLevel)
	{
		switch (pLevel)
		{
		case E_AILevel.GOOD:
			if (_difficulty == Difficulty.EASY)
			{
				return GetPathType(_pathSettings.EasyGoodPathChance);
			}
			if (_difficulty == Difficulty.NORMAL)
			{
				return GetPathType(_pathSettings.NormalGoodPathChance);
			}
			if (_difficulty == Difficulty.HARD)
			{
				return GetPathType(_pathSettings.HardGoodPathChance);
			}
			return E_PathType.NONE;
		case E_AILevel.AVERAGE:
			if (_difficulty == Difficulty.EASY)
			{
				return GetPathType(_pathSettings.EasyAveragePathChance);
			}
			if (_difficulty == Difficulty.NORMAL)
			{
				return GetPathType(_pathSettings.NormalAveragePathChance);
			}
			if (_difficulty == Difficulty.HARD)
			{
				return GetPathType(_pathSettings.HardAveragePathChance);
			}
			return E_PathType.NONE;
		case E_AILevel.BAD:
			if (_difficulty == Difficulty.EASY)
			{
				return GetPathType(_pathSettings.EasyBadPathChance);
			}
			if (_difficulty == Difficulty.NORMAL)
			{
				return GetPathType(_pathSettings.NormalBadPathChance);
			}
			if (_difficulty == Difficulty.HARD)
			{
				return GetPathType(_pathSettings.HardBadPathChance);
			}
			return E_PathType.NONE;
		default:
			return E_PathType.NONE;
		}
	}

	private E_PathType GetPathType(Chance pChance)
	{
		int num = Singleton<RandomManager>.Instance.Next(0, 99);
		int good = pChance.Good;
		int average = pChance.Average;
		if (num < good)
		{
			return E_PathType.GOOD;
		}
		if (num < good + average)
		{
			return E_PathType.AVERAGE;
		}
		return E_PathType.BAD;
	}

	public void SetBoostStart()
	{
		if (!GamePreferences.AIEnableStartBoost.Value)
		{
			return;
		}
		Chance chance = _behaviourSettings.BoostStart100ccChance;
		int probabilityPercent = _behaviourSettings.SuperBoost100ccChance;
		int num = _behaviourSettings.NbSuperBoostMax100cc;
		switch (Singleton<GameConfigurator>.Instance.Difficulty)
		{
		case Difficulty.EASY:
			chance = _behaviourSettings.BoostStart50ccChance;
			probabilityPercent = _behaviourSettings.SuperBoost50ccChance;
			num = _behaviourSettings.NbSuperBoostMax50cc;
			break;
		case Difficulty.NORMAL:
			chance = _behaviourSettings.BoostStart100ccChance;
			probabilityPercent = _behaviourSettings.SuperBoost100ccChance;
			num = _behaviourSettings.NbSuperBoostMax100cc;
			break;
		case Difficulty.HARD:
			chance = _behaviourSettings.BoostStart150ccChance;
			probabilityPercent = _behaviourSettings.SuperBoost150ccChance;
			num = _behaviourSettings.NbSuperBoostMax150cc;
			break;
		}
		int num2 = 0;
		for (int i = 0; i < 8; i++)
		{
			if (AIs[i] != null && AIs[i].Vehicle.GetControlType() == RcVehicle.ControlType.AI && IsMore(chance.GetChance(AIs[i].Level)))
			{
				Kart kart = (Kart)AIs[i].Vehicle;
				if (num2 < num && IsMore(probabilityPercent))
				{
					kart.BoostStartType = Kart.BoostType.SUPER;
					num2++;
				}
				else
				{
					kart.BoostStartType = Kart.BoostType.REGULAR;
				}
			}
		}
	}
}
