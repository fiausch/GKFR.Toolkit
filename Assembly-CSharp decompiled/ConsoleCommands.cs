using System;
using Aube;
using UnityEngine;

public static class ConsoleCommands
{
	public static void RegisterCommands(bool register)
	{
	}

	private static void GiveItem(ConsoleCommand.Parameters parameters)
	{
		Kart kart = Singleton<GameManager>.Instance.GameMode.GetLocalHumanDriver(0).Kart;
		if (parameters.Count < 2 || !parameters.GetValue<string>(1, out var value))
		{
			Aube.Singleton<ConsoleCommand>.Instance.WriteLine("Invalid parameters");
			return;
		}
		value.ToLower();
		if (parameters.Count < 3 || !parameters.GetValue<int>(2, out var value2))
		{
			value2 = 999;
		}
		if (value2 == 0)
		{
			value2 = 999;
		}
		if (parameters.Count < 4 || !parameters.GetValue<int>(3, out var value3))
		{
			value3 = 1;
		}
		value3 = ((value3 == 2) ? 1 : 0);
		switch (value)
		{
		case "lasagna":
		case "1":
			kart.GetBonusMgr().SetItem(BonusCategory.LASAGNA, value2, value3, isFromCheat: true);
			break;
		case "spring":
		case "2":
			kart.GetBonusMgr().SetItem(BonusCategory.SPRING, value2, value3, isFromCheat: true);
			break;
		case "pie":
		case "3":
			kart.GetBonusMgr().SetItem(BonusCategory.PIE, value2, value3, isFromCheat: true);
			break;
		case "auto":
		case "autopie":
		case "autolockpie":
		case "4":
			kart.GetBonusMgr().SetItem(BonusCategory.AUTOLOCK_PIE, value2, value3, isFromCheat: true);
			break;
		case "diamond":
		case "5":
			kart.GetBonusMgr().SetItem(BonusCategory.DIAMOND, value2, value3, isFromCheat: true);
			break;
		case "perfume":
		case "6":
			kart.GetBonusMgr().SetItem(BonusCategory.PARFUME, value2, value3, isFromCheat: true);
			break;
		case "ufo":
		case "7":
			if (!Singleton<BonusMgr>.Instance.IsUfoInUse)
			{
				kart.GetBonusMgr().SetItem(BonusCategory.UFO, 0, value3, isFromCheat: true);
			}
			else
			{
				kart.GetBonusMgr().SetItem(BonusCategory.PARFUME, 0, value3, isFromCheat: true);
			}
			break;
		case "nap":
		case "8":
			kart.GetBonusMgr().SetItem(BonusCategory.NAP, value2, value3, isFromCheat: true);
			break;
		case "magic":
		case "9":
			kart.GetBonusMgr().SetItem(BonusCategory.MAGIC, value2, value3, isFromCheat: true);
			break;
		default:
			Aube.Singleton<ConsoleCommand>.Instance.WriteLine("Item not found");
			break;
		}
	}

	private static void SetLaps(ConsoleCommand.Parameters parameters)
	{
		if (parameters.Count < 2 || !parameters.GetValue<int>(1, out var value))
		{
			Aube.Singleton<ConsoleCommand>.Instance.WriteLine("Invalid parameters");
			return;
		}
		GameObject val = GameObject.Find("Race");
		if ((Object)(object)val != (Object)null)
		{
			val.GetComponent<RcRace>().SetRaceNbLap(value);
		}
		for (int i = 0; i < Singleton<GameConfigurator>.Instance.NbLocalPlayers; i++)
		{
			int nbLapCompleted = Singleton<GameManager>.Instance.GameMode.GetLocalHumanDriver(i).Kart.RaceStats.GetNbLapCompleted();
			Singleton<GameManager>.Instance.GameMode.GetLocalHumanDriver(i).Hud.Position.UpdateRaceLaps(nbLapCompleted, value);
		}
	}

	private static void ReadyPlayers(ConsoleCommand.Parameters parameters)
	{
		if (Aube.Singleton<UIManagerBase<PAGE, MenuArray>>.IsInstanced && MenuManager.CurrentPage == MenuManager.GetCurrentKartSelection())
		{
			Aube.Singleton<UIManagerBase<PAGE, MenuArray>>.Instance.GetPage<KartSelectionMenuHDContainer>(MenuManager.GetCurrentKartSelection()).SetAllPlayersReady();
		}
	}

	private static void ResetAchievements(ConsoleCommand.Parameters parameters)
	{
		for (int i = 0; i < Enum.GetValues(typeof(AllAchievements)).Length; i++)
		{
			(Aube.Singleton<AchievementManager>.Instance as AchievementManagerSteam).ResetAchievement("ACH_" + i);
		}
	}
}
