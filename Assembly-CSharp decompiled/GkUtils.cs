using System;
using System.Collections.Generic;
using Aube;
using UnityEngine;

public static class GkUtils
{
	public struct ComputedStatsModifiers
	{
		public float TopSpeed;

		public float Acceleration;

		public float Handling;
	}

	private const float PERCENTAGE = 0.01f;

	private const int ENCODED_INFO_SIZE = 6;

	private const int ENCODED_RARITY_SIZE = 2;

	public static List<string> GetHats(ERarity rarity, bool includeDefault)
	{
		List<string> list = new List<string>();
		foreach (BonusCustom hat in PlayerGameEntities.HatList)
		{
			if ((includeDefault || !((Object)hat).name.Contains("Default")) && (rarity & hat.Rarity) != 0)
			{
				list.Add(((Object)hat).name);
			}
		}
		return list;
	}

	public static string[] GetTracks()
	{
		return Enum.GetNames(typeof(TrackId));
	}

	public static List<string> GetHats(bool pIncludeDefault)
	{
		List<string> list = new List<string>();
		foreach (BonusCustom hat in PlayerGameEntities.HatList)
		{
			if (pIncludeDefault || !((Object)hat).name.Contains("Default"))
			{
				list.Add(((Object)hat).name);
			}
		}
		return list;
	}

	public static List<string> GetCustoms(ERarity rarity, bool includeDefault)
	{
		List<string> list = new List<string>();
		foreach (KartCustom kartCustom in PlayerGameEntities.KartCustomList)
		{
			if ((includeDefault || !((Object)kartCustom).name.Contains("Default")) && (rarity & kartCustom.Rarity) != 0)
			{
				list.Add(((Object)kartCustom).name);
			}
		}
		return list;
	}

	public static List<string> GetChampionShips()
	{
		List<string> list = new List<string>();
		foreach (ChampionShipData championShipData in PlayerGameEntities.ChampionShipDataList)
		{
			if (championShipData is ChampionShipData)
			{
				list.Add(((Object)championShipData).name);
			}
		}
		return list;
	}

	public static List<string> GetCustoms(bool includeDefault)
	{
		List<string> list = new List<string>();
		foreach (KartCustom kartCustom in PlayerGameEntities.KartCustomList)
		{
			if (includeDefault || !((Object)kartCustom).name.Contains("Default"))
			{
				list.Add(((Object)kartCustom).name);
			}
		}
		return list;
	}

	public static List<ECharacter> GetKarts()
	{
		List<ECharacter> list = new List<ECharacter>();
		foreach (KartCarac kart in PlayerGameEntities.KartList)
		{
			list.Add(kart.Owner);
		}
		return list;
	}

	public static List<ECharacter> GetCharacters()
	{
		List<ECharacter> list = new List<ECharacter>();
		foreach (CharacterCarac character in PlayerGameEntities.CharacterList)
		{
			list.Add(character.Owner);
		}
		return list;
	}

	public static void UnlockAll()
	{
		foreach (string hat in GetHats(pIncludeDefault: true))
		{
			Singleton<GameSaveManager>.Instance.SetHatState(hat, UnlockableItemSate.UNLOCKED, save: false);
		}
		foreach (string custom in GetCustoms(includeDefault: true))
		{
			Singleton<GameSaveManager>.Instance.SetCustomState(custom, UnlockableItemSate.UNLOCKED, save: false);
		}
		foreach (ECharacter kart in GetKarts())
		{
			Singleton<GameSaveManager>.Instance.SetKartState(kart, UnlockableItemSate.UNLOCKED, save: false);
		}
		foreach (string championShip in GetChampionShips())
		{
			Singleton<GameSaveManager>.Instance.SetChampionShipState(championShip, Difficulty.EASY, UnlockableItemSate.UNLOCKED, save: false);
			Singleton<GameSaveManager>.Instance.SetChampionShipState(championShip, Difficulty.NORMAL, UnlockableItemSate.UNLOCKED, save: false);
			Singleton<GameSaveManager>.Instance.SetChampionShipState(championShip, Difficulty.HARD, UnlockableItemSate.UNLOCKED, save: false);
		}
		foreach (ECharacter character in GetCharacters())
		{
			Singleton<GameSaveManager>.Instance.SetCharacterState(character, UnlockableItemSate.UNLOCKED, save: false);
		}
		Singleton<GameSaveManager>.Instance.Save();
	}

	public static OSPlatform GetOSPlatform()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Invalid comparison between Unknown and I4
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Invalid comparison between Unknown and I4
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected I4, but got Unknown
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Invalid comparison between Unknown and I4
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Invalid comparison between Unknown and I4
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Invalid comparison between Unknown and I4
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Invalid comparison between Unknown and I4
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Invalid comparison between Unknown and I4
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Invalid comparison between Unknown and I4
		RuntimePlatform platform = Application.platform;
		if ((int)platform <= 13)
		{
			switch ((int)platform)
			{
			case 0:
			case 1:
			case 2:
			case 7:
				goto IL_005e;
			case 8:
				return OSPlatform.iOS;
			case 3:
			case 4:
			case 5:
			case 6:
				goto IL_006a;
			}
			if ((int)platform == 11)
			{
				return OSPlatform.Android;
			}
			if ((int)platform == 13)
			{
				goto IL_005e;
			}
		}
		else if ((int)platform <= 25)
		{
			if ((int)platform == 16)
			{
				goto IL_005e;
			}
			if ((int)platform == 25)
			{
				return OSPlatform.PS4;
			}
		}
		else
		{
			if ((int)platform == 27)
			{
				return OSPlatform.XBoxOne;
			}
			if ((int)platform == 32)
			{
				return OSPlatform.Switch;
			}
		}
		goto IL_006a;
		IL_006a:
		return OSPlatform.None;
		IL_005e:
		return OSPlatform.Windows;
	}

	public static ComputedStatsModifiers ComputeStatsModifiers(KartCarac kartCarac, CharacterCarac characterCarac, KartCustom spoilerCarac, BonusCustom hatCarac)
	{
		ComputedStatsModifiers result = default;
		((Component)PlayerGameEntities.KartList[0]).GetComponent<StatsModifiers>();
		result.TopSpeed = kartCarac.Speed + characterCarac.Speed + spoilerCarac.Speed;
		result.Acceleration = kartCarac.Acceleration + characterCarac.Acceleration + spoilerCarac.Acceleration;
		result.Handling = kartCarac.Maniability + characterCarac.Maniability + spoilerCarac.Maniability;
		if (IsPerfectCombination(characterCarac, kartCarac, hatCarac, spoilerCarac))
		{
			switch (kartCarac.BonusCaracteristic)
			{
			case DrivingCaracteristics.SPEED:
				result.TopSpeed += kartCarac.Bonus;
				break;
			case DrivingCaracteristics.ACCELERATION:
				result.Acceleration += kartCarac.Bonus;
				break;
			case DrivingCaracteristics.MANIABILITY:
				result.Handling += kartCarac.Bonus;
				break;
			}
			switch (spoilerCarac.BonusCaracteristic)
			{
			case DrivingCaracteristics.SPEED:
				result.TopSpeed += spoilerCarac.Bonus;
				break;
			case DrivingCaracteristics.ACCELERATION:
				result.Acceleration += spoilerCarac.Bonus;
				break;
			case DrivingCaracteristics.MANIABILITY:
				result.Handling += spoilerCarac.Bonus;
				break;
			}
		}
		result.TopSpeed *= 0.01f;
		result.Acceleration *= 0.01f;
		result.Handling *= 0.01f;
		return result;
	}

	public static uint EncodeCombination(PlayerConfig config)
	{
		return (uint)(((int)((((int)(((int)(((int)config.Character << 6) + config.Kart) << 6) + config.m_oHat.HatName) << 2) + GetRarityValue(config.m_oHat.Rarity) << 6) + config.m_oKartCustom.CustomName) << 2) + GetRarityValue(config.m_oKartCustom.Rarity));
	}

	public static void DecodeCombination(uint encodedCombination, out CharacterCarac character, out KartCarac kart, out BonusCustom hat, out KartCustom spoiler)
	{
		ERarity rarityEnum = GetRarityEnum((int)(encodedCombination & 3));
		encodedCombination >>= 2;
		uint num = encodedCombination & 0x3F;
		if (num > 15)
		{
			num = 0u;
		}
		spoiler = PlayerGameEntities.CustomGroups[num][rarityEnum];
		encodedCombination >>= 6;
		ERarity rarityEnum2 = GetRarityEnum((int)(encodedCombination & 3));
		encodedCombination >>= 2;
		uint num2 = encodedCombination & 0x3F;
		if (num2 > 23)
		{
			num2 = 0u;
		}
		hat = PlayerGameEntities.HatGroups[num2][rarityEnum2];
		encodedCombination >>= 6;
		kart = PlayerGameEntities.KartList[0];
		ECharacter eCharacter = (ECharacter)(encodedCombination & 0x3F);
		for (int i = 0; i < PlayerGameEntities.KartList.Count; i++)
		{
			if (eCharacter == PlayerGameEntities.KartList[i].Owner)
			{
				kart = PlayerGameEntities.KartList[i];
			}
		}
		encodedCombination >>= 6;
		character = PlayerGameEntities.CharacterList[0];
		ECharacter eCharacter2 = (ECharacter)(encodedCombination & 0x3F);
		for (int j = 0; j < PlayerGameEntities.CharacterList.Count; j++)
		{
			if (eCharacter2 == PlayerGameEntities.CharacterList[j].Owner)
			{
				character = PlayerGameEntities.CharacterList[j];
			}
		}
	}

	public static bool IsPerfectCombination(CharacterCarac character, KartCarac kart, BonusCustom hat, KartCustom spoiler)
	{
		if (character.Owner == kart.Owner && kart.Owner == hat.GetOwner())
		{
			return hat.GetOwner() == spoiler.GetOwner();
		}
		return false;
	}

	public static float GetHatBonusValue(CharacterCarac character, KartCarac kart, BonusCustom hat, KartCustom spoiler)
	{
		if (!IsPerfectCombination(character, kart, hat, spoiler))
		{
			return hat.Value;
		}
		float num = 0f;
		num = ((hat.Effect != EBonusCustomEffect.QUANTITY && hat.Effect != EBonusCustomEffect.STICK) ? (hat.MegaValue * hat.Value / 100f) : hat.MegaValue);
		return hat.Value + num;
	}

	public static void GetChampionshipAndTrackFromTrackId(TrackId trackId, out int championshipIndex, out int trackIndex)
	{
		string text = trackId.ToString();
		championshipIndex = -1;
		foreach (ChampionShipData championShipData in PlayerGameEntities.ChampionShipDataList)
		{
			championshipIndex++;
			trackIndex = -1;
			string[] tracks = championShipData.Tracks;
			foreach (string obj in tracks)
			{
				trackIndex++;
				if (obj == text)
				{
					return;
				}
			}
		}
		Log.Error("Unknown track id: " + trackId);
		championshipIndex = -1;
		trackIndex = -1;
	}

	public static void GetTrackIdFromChampionshipAndTrack(int championshipIndex, int trackIndex, out TrackId trackId)
	{
		string text = PlayerGameEntities.ChampionShipDataList[championshipIndex].Tracks[trackIndex];
		string[] names = Enum.GetNames(typeof(TrackId));
		foreach (string text2 in names)
		{
			if (text2 == text)
			{
				trackId = GameConfigurator.ToTrackEnum(text2);
				return;
			}
		}
		trackId = TrackId.NONE;
	}

	public static int GetRarityValue(ERarity rarity)
	{
		return rarity switch
		{
			ERarity.Base => 0, 
			ERarity.Rare => 1, 
			_ => 2, 
		};
	}

	public static ERarity GetRarityEnum(int rarity)
	{
		return rarity switch
		{
			0 => ERarity.Base, 
			1 => ERarity.Rare, 
			_ => ERarity.Unique, 
		};
	}

	public static void DisplayUserPrivilegesErrorPopup(BasePlayerHandle.UserAccountErrorType privilegeErrorFlags)
	{
		string content = Localization.instance.Get("MENU_POPUP_ERROR_FAIL_CONNECTION");
		if (!privilegeErrorFlags.HasFlag(BasePlayerHandle.UserAccountErrorType.AccountTypeFailure))
		{
			if (privilegeErrorFlags.HasFlag(BasePlayerHandle.UserAccountErrorType.RequirePatch))
			{
				content = Localization.instance.Get("MENU_POPUP_ERROR_REQUIRE_PATCH");
			}
			else if (privilegeErrorFlags.HasFlag(BasePlayerHandle.UserAccountErrorType.RequireSystemUpdate))
			{
				content = Localization.instance.Get("MENU_POPUP_ERROR_REQUIRE_SYSTEM_UPDATE");
			}
			else if (privilegeErrorFlags.HasFlag(BasePlayerHandle.UserAccountErrorType.AgeRestriction))
			{
				content = Localization.instance.Get("MENU_POPUP_ERROR_AGE_RESTRICTION");
			}
			else if (privilegeErrorFlags.HasFlag(BasePlayerHandle.UserAccountErrorType.UserNotFound))
			{
				content = Localization.instance.Get("MENU_POPUP_ERROR_USER_NOT_FOUND");
			}
			else if (privilegeErrorFlags.HasFlag(BasePlayerHandle.UserAccountErrorType.UserNotLoggedIn))
			{
				content = Localization.instance.Get("MENU_POPUP_ERROR_USER_NOT_LOGGED_IN");
			}
			PopupManager.OpenPopup(content, PopupHD.POPUP_TYPE.ERROR, PopupHD.POPUP_PRIORITY.NETWORK);
		}
	}
}
