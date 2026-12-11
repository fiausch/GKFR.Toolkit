using System;
using System.Collections.Generic;
using Aube;
using UnityEngine;

public class GkAchievementChecker : Aube.Singleton<GkAchievementChecker>
{
	[Serializable]
	private class AchievementList : EnumArray<AllAchievements, Achievement>
	{
	}

	private const string SAVE_TYPE = "progession";

	private const string PUZZLE_PIECE = "pp_";

	private const int HAT_COUNT = 16;

	private const int CUSTOM_COUNT = 8;

	[SerializeField]
	private AchievementList m_achievements = new AchievementList();

	public bool CheckUnlock(AllAchievements achievement)
	{
		if (Singleton<GameSaveManager>.Instance.GetAchievementUnlock(achievement))
		{
			return false;
		}
		bool flag = false;
		if (achievement switch
		{
			AllAchievements.ACHIEVEMENT01 => CheckAllGoldenHats(), 
			AllAchievements.ACHIEVEMENT02 => CheckAllGoldenCustoms(), 
			AllAchievements.ACHIEVEMENT05 => CheckAllHats(), 
			AllAchievements.ACHIEVEMENT07 => CheckAllCustoms(), 
			AllAchievements.ACHIEVEMENT09 => CheckFirstArtwork(), 
			AllAchievements.ACHIEVEMENT04 => CheckFirstPerfectCombination(), 
			_ => CheckSingleProgression(achievement), 
		})
		{
			SetAchievementComplete(achievement);
			return true;
		}
		return false;
	}

	private void SetAchievementComplete(AllAchievements achievement)
	{
		Singleton<GameSaveManager>.Instance.SetAchievementUnlock(achievement, unlock: true, save: false);
		if (Object.op_Implicit((Object)(object)Aube.Singleton<AchievementManager>.Instance))
		{
			Aube.Singleton<AchievementManager>.Instance.UnlockAchievement("ACH_" + (int)achievement, Singleton<GameConfigurator>.Instance.GetPlayerConfig().PlayerId);
		}
	}

	private bool CheckSingleProgression(AllAchievements achievement)
	{
		Singleton<GameSaveManager>.Instance.SetAchievementProgression(achievement, Singleton<GameSaveManager>.Instance.GetAchievementProgression(achievement) + 1, save: false);
		if (Singleton<GameSaveManager>.Instance.GetAchievementProgression(achievement) >= m_achievements[(int)achievement].TotalProgression)
		{
			Singleton<GameSaveManager>.Instance.SetAchievementUnlock(achievement, unlock: true, save: false);
			return true;
		}
		return false;
	}

	private bool CheckAllGoldenHats()
	{
		return Singleton<GameSaveManager>.Instance.GetUnlockedHats(ERarity.Unique, includeDefault: false).Count >= 16;
	}

	private bool CheckAllGoldenCustoms()
	{
		return Singleton<GameSaveManager>.Instance.GetUnlockedCustoms(ERarity.Unique, includeDefault: false).Count >= 8;
	}

	private bool CheckAllHats()
	{
		bool[] array = new bool[16];
		for (int i = 0; i < 3; i++)
		{
			List<string> hats = GkUtils.GetHats((ERarity)Enum.GetValues(typeof(ERarity)).GetValue(i), includeDefault: false);
			for (int j = 0; j < 16; j++)
			{
				string hat = hats[j];
				if (Singleton<GameSaveManager>.Instance.GetHatState(hat) >= UnlockableItemSate.NEWUNLOCKED)
				{
					array[j] = true;
				}
			}
		}
		for (int k = 0; k < array.Length; k++)
		{
			if (!array[k])
			{
				return false;
			}
		}
		return true;
	}

	private bool CheckAllCustoms()
	{
		bool[] array = new bool[8];
		for (int i = 0; i < 3; i++)
		{
			List<string> customs = GkUtils.GetCustoms((ERarity)Enum.GetValues(typeof(ERarity)).GetValue(i), includeDefault: false);
			for (int j = 0; j < array.Length; j++)
			{
				string custom = customs[j];
				if (Singleton<GameSaveManager>.Instance.GetCustomState(custom) >= UnlockableItemSate.NEWUNLOCKED)
				{
					array[j] = true;
				}
			}
		}
		for (int k = 0; k < array.Length; k++)
		{
			if (!array[k])
			{
				return false;
			}
		}
		return true;
	}

	private bool CheckFirstArtwork()
	{
		string[] tracks = PlayerGameEntities.TrackList.Tracks;
		foreach (string text in tracks)
		{
			bool flag = true;
			for (int j = 0; j < 3; j++)
			{
				string piece = text + "_" + j;
				flag = flag && Singleton<GameSaveManager>.Instance.IsPuzzlePieceUnlocked(piece);
			}
			if (flag)
			{
				return true;
			}
		}
		return false;
	}

	private bool CheckFirstPerfectCombination()
	{
		for (int i = 0; i < 8; i++)
		{
			if (!Singleton<GameSaveManager>.Instance.IsCombinationAlreadyUsed(i))
			{
				return false;
			}
		}
		return true;
	}
}
