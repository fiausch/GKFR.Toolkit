using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class ChanceDispatcher
{
	private ChanceSettings _chanceSettings;

	private List<ECharacter> _availableCharacters = new List<ECharacter>
	{
		ECharacter.GARFIELD,
		ECharacter.HARRY,
		ECharacter.JON,
		ECharacter.ODIE,
		ECharacter.ARLENE,
		ECharacter.NERMAL,
		ECharacter.LIZ,
		ECharacter.SQUEAK
	};

	private ECharacter[] _availableKarts = new ECharacter[8]
	{
		ECharacter.GARFIELD,
		ECharacter.HARRY,
		ECharacter.JON,
		ECharacter.ODIE,
		ECharacter.ARLENE,
		ECharacter.NERMAL,
		ECharacter.LIZ,
		ECharacter.SQUEAK
	};

	private Dictionary<ECharacter, List<GameObject>> _kartCustoms = new Dictionary<ECharacter, List<GameObject>>();

	private Dictionary<ECharacter, GameObject> _defaultKartCustoms = new Dictionary<ECharacter, GameObject>();

	private List<GameObject> _allKartCustoms = new List<GameObject>();

	private Dictionary<ECharacter, List<GameObject>> _availableUniqueHats = new Dictionary<ECharacter, List<GameObject>>();

	private Dictionary<ECharacter, List<GameObject>> _availableHats = new Dictionary<ECharacter, List<GameObject>>();

	private Dictionary<ECharacter, GameObject> _heads = new Dictionary<ECharacter, GameObject>();

	private List<GameObject> _allHats = new List<GameObject>();

	public const int NB_GOOD_AIS = 2;

	public const int NB_AVRG_AIS = 3;

	public Action<PlayerData> OnCreatePlayer;

	public ChanceDispatcher()
	{
		_chanceSettings = Singleton<GameConfigurator>.Instance.AISettings.ChanceSettings;
		foreach (BonusCustom hat in PlayerGameEntities.HatList)
		{
			if (hat.Category == BonusCategory.NONE)
			{
				_heads.Add(hat.Character, ((Component)hat).gameObject);
			}
			else if (hat.Character == ECharacter.NONE)
			{
				if (!_availableHats.ContainsKey(hat.Character))
				{
					_availableHats.Add(hat.Character, new List<GameObject>());
				}
				_availableHats[hat.Character].Add(((Component)hat).gameObject);
				_allHats.Add(((Component)hat).gameObject);
			}
			else
			{
				if (!_availableUniqueHats.ContainsKey(hat.Character))
				{
					_availableUniqueHats.Add(hat.Character, new List<GameObject>());
				}
				_availableUniqueHats[hat.Character].Add(((Component)hat).gameObject);
			}
		}
		foreach (KartCustom kartCustom in PlayerGameEntities.KartCustomList)
		{
			if (kartCustom.Character != ECharacter.NONE)
			{
				_defaultKartCustoms.Add(kartCustom.Character, ((Component)kartCustom).gameObject);
				continue;
			}
			if (!_kartCustoms.ContainsKey(kartCustom.Owner))
			{
				_kartCustoms.Add(kartCustom.Owner, new List<GameObject>());
			}
			_kartCustoms[kartCustom.Owner].Add(((Component)kartCustom).gameObject);
			_allKartCustoms.Add(((Component)kartCustom).gameObject);
		}
	}

	public void DispatchAI(int driverId, E_AILevel level, out ECharacter vPerso, out ECharacter vKart, out GameObject vHat, out GameObject vKartCusto)
	{
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		if (Singleton<ChallengeManager>.Instance.IsActive && Singleton<ChallengeManager>.Instance.GetSomeoneToBeat() && _availableCharacters.Contains(Singleton<ChallengeManager>.Instance.GetCharacterToBeat()))
		{
			vPerso = Singleton<ChallengeManager>.Instance.GetCharacterToBeat();
			_availableCharacters.Remove(vPerso);
		}
		else
		{
			vPerso = GetRandomCharacter(_availableCharacters);
		}
		vKart = GenerateKart(level, vPerso);
		vHat = GenerateHat(level, vPerso);
		vKartCusto = GenerateCustom(level, vKart);
		OnCreatePlayer?.Invoke(new PlayerData(driverId, vPerso, vKart, ((Object)vKartCusto).name, ((Object)vHat).name, 0, "", Color.white));
	}

	public void AddPlayerData(ECharacter pPerso, ECharacter pKart, GameObject pKartCusto, GameObject pHat, int iNbStars, int driverId, PlayerConfig playerConfig)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		if (_availableCharacters.Contains(pPerso))
		{
			_availableCharacters.Remove(pPerso);
		}
		PlayerData playerData = new PlayerData(driverId, pPerso, pKart, ((Object)pKartCusto).name, ((Object)pHat).name, iNbStars, playerConfig.PlayerHandle.Nickname, playerConfig.PlayerColor);
		if (Singleton<GameConfigurator>.Instance.IsNetworkGame)
		{
			playerData.PlayerOnlineId = playerConfig.PlayerHandle.GetOnlineId();
		}
		OnCreatePlayer?.Invoke(playerData);
	}

	private ECharacter GetRandomCharacter(List<ECharacter> pCharacters)
	{
		ECharacter randomItem = GetRandomItem(pCharacters.ToArray());
		pCharacters.Remove(randomItem);
		return randomItem;
	}

	private ECharacter GetRandomItem(ECharacter[] pItems)
	{
		int num = Singleton<RandomManager>.Instance.Next(pItems.Length - 1);
		return pItems[num];
	}

	private GameObject GetRandomObject(List<GameObject> pGameObjects)
	{
		int index = Singleton<RandomManager>.Instance.Next(pGameObjects.Count - 1);
		return pGameObjects[index];
	}

	private ECharacter GenerateKart(E_AILevel pLevel, ECharacter pCharacter)
	{
		int chance = _chanceSettings.KartChance.GetChance(pLevel);
		if (ForceChoice(chance))
		{
			return pCharacter;
		}
		return GetRandomItem(_availableKarts);
	}

	private GameObject GenerateCustom(E_AILevel pLevel, ECharacter pCharacter)
	{
		int chance = _chanceSettings.HatChance.GetChance(pLevel);
		if (ForceChoice(chance))
		{
			List<GameObject> list = new List<GameObject>();
			if (_kartCustoms.ContainsKey(pCharacter))
			{
				list = _kartCustoms[pCharacter];
			}
			if (list.Count > 0)
			{
				return GetRandomObject(list);
			}
			if (_defaultKartCustoms.ContainsKey(pCharacter))
			{
				return _defaultKartCustoms[pCharacter];
			}
			return _defaultKartCustoms[ECharacter.GARFIELD];
		}
		if (IsNone(_chanceSettings.CustoChance.None))
		{
			if (_defaultKartCustoms.ContainsKey(pCharacter))
			{
				return _defaultKartCustoms[pCharacter];
			}
			return _defaultKartCustoms[ECharacter.GARFIELD];
		}
		return GetRandomObject(_allKartCustoms);
	}

	private List<GameObject> GetAll(List<GameObject> pLeftList, List<GameObject> pRightList)
	{
		List<GameObject> list = new List<GameObject>();
		foreach (GameObject pLeft in pLeftList)
		{
			list.Add(pLeft);
		}
		foreach (GameObject pRight in pRightList)
		{
			list.Add(pRight);
		}
		return list;
	}

	private GameObject GenerateHat(E_AILevel pLevel, ECharacter pCharacter)
	{
		int chance = _chanceSettings.HatChance.GetChance(pLevel);
		if (ForceChoice(chance))
		{
			List<GameObject> pLeftList = new List<GameObject>();
			if (_availableHats.ContainsKey(pCharacter))
			{
				pLeftList = _availableHats[pCharacter];
			}
			List<GameObject> pRightList = new List<GameObject>();
			if (_availableUniqueHats.ContainsKey(pCharacter))
			{
				pRightList = _availableUniqueHats[pCharacter];
			}
			List<GameObject> all = GetAll(pLeftList, pRightList);
			if (all.Count > 0)
			{
				return GetRandomObject(all);
			}
			return _heads[pCharacter];
		}
		if (IsNone(_chanceSettings.HatChance.None))
		{
			return _heads[pCharacter];
		}
		List<GameObject> pRightList2 = new List<GameObject>();
		if (_availableUniqueHats.ContainsKey(pCharacter))
		{
			pRightList2 = _availableUniqueHats[pCharacter];
		}
		List<GameObject> all2 = GetAll(_allHats, pRightList2);
		if (all2.Count > 0)
		{
			return GetRandomObject(all2);
		}
		return _heads[pCharacter];
	}

	private bool ForceChoice(int pValue)
	{
		int num = Singleton<RandomManager>.Instance.Next(1, 100);
		return pValue >= num;
	}

	private bool IsNone(int pValue)
	{
		int num = Singleton<RandomManager>.Instance.Next(1, 100);
		return pValue >= num;
	}
}
