using System;
using System.Collections;
using System.Collections.Generic;
using AssetBundles;
using Aube;
using Aube.Relays;
using UnityEngine;

public static class PlayerGameEntities
{
	public class HatGroup : Dictionary<ERarity, BonusCustom>
	{
	}

	public class CustomGroup : Dictionary<ERarity, KartCustom>
	{
	}

	private static EnumArray<HAT_NAME, HatGroup> m_hatGroups = new EnumArray<HAT_NAME, HatGroup>();

	private static EnumArray<KART_CUSTOM_NAME, CustomGroup> m_customGroups = new EnumArray<KART_CUSTOM_NAME, CustomGroup>();

	private const string HAT_BUNDLE = "hat";

	private const string KART_BUNDLE = "kart";

	private const string CHARACTER_BUNDLE = "character";

	private const string SETTINGS_BUNDLE = "settings";

	private const string CHAMPIONSHIP_BUNDLE = "championship";

	private const string REWARD_BUNDLE = "reward";

	private const string LOCALIZATION_BUNDLE = "localization";

	private const string LOC_BASE_NAME = "LANG_DB_";

	private const string TRACKLIST_NAME = "Tracks";

	private const string PLAYER_NAME = "Player";

	private const string TUTORIAL_BUNDLE = "tutorial";

	private static Relay m_endingCallback = new Relay(2);

	private static bool m_locLoaded = false;

	private static bool m_isInit = false;

	private static bool initEnded = false;

	public static List<CharacterCarac> CharacterList { get; private set; }

	public static List<KartCarac> KartList { get; private set; }

	public static List<BonusCustom> HatList { get; private set; }

	public static List<KartCustom> KartCustomList { get; private set; }

	public static Dictionary<string, BonusCustom> HatDictionary { get; private set; }

	public static Dictionary<string, KartCustom> KartCustomDictionary { get; private set; }

	public static EnumArray<HAT_NAME, HatGroup> HatGroups => m_hatGroups;

	public static EnumArray<KART_CUSTOM_NAME, CustomGroup> CustomGroups => m_customGroups;

	public static List<ChampionShipData> ChampionShipDataList { get; private set; }

	public static List<RewardBase> RewardList { get; private set; }

	public static TrackList TrackList { get; private set; }

	public static Object PlayerObject { get; private set; }

	public static List<TextAsset> LocalizationtList { get; private set; }

	public static EnumArray<TutorialItem.CONTROLS_TYPE, TutorialItem> TutoControlsItems { get; private set; } = new EnumArray<TutorialItem.CONTROLS_TYPE, TutorialItem>();

	public static EnumArray<TutorialItem.BONUS_TYPE, TutorialItem> TutoBonusItems { get; private set; } = new EnumArray<TutorialItem.BONUS_TYPE, TutorialItem>();

	public static void Init(Action callback)
	{
		m_endingCallback.AddListener(callback);
		if (!m_isInit)
		{
			((MonoBehaviour)Aube.Singleton<EntryPoint>.Instance).StartCoroutine(LoadIconCaracAssets<CharacterCarac>("character", OnLoadCharacterFinished));
			((MonoBehaviour)Aube.Singleton<EntryPoint>.Instance).StartCoroutine(LoadIconCaracAssets<KartCarac>("kart", OnLoadKartFinished));
			((MonoBehaviour)Aube.Singleton<EntryPoint>.Instance).StartCoroutine(LoadIconCaracAssets<BonusCustom>("hat", OnLoadHatFinished));
			((MonoBehaviour)Aube.Singleton<EntryPoint>.Instance).StartCoroutine(LoadIconCaracAssets<KartCustom>("kart", OnLoadKartCustomFinished));
			((MonoBehaviour)Aube.Singleton<EntryPoint>.Instance).StartCoroutine(LoadMonoAssets<ChampionShipData>("championship", OnLoadChampionShipDataFinished));
			((MonoBehaviour)Aube.Singleton<EntryPoint>.Instance).StartCoroutine(LoadMonoAssets<RewardBase>("reward", OnLoadRewardFinished));
			((MonoBehaviour)Aube.Singleton<EntryPoint>.Instance).StartCoroutine(LoadLocalizationData("localization"));
			((MonoBehaviour)Aube.Singleton<EntryPoint>.Instance).StartCoroutine(LoadTrackList());
			((MonoBehaviour)Aube.Singleton<EntryPoint>.Instance).StartCoroutine(LoadPlayerObject());
			((MonoBehaviour)Aube.Singleton<EntryPoint>.Instance).StartCoroutine(LoadTutorialItems());
			initEnded = false;
			m_isInit = true;
		}
		else if (initEnded)
		{
			Relay relay = new Relay();
			m_endingCallback.CopyTo(relay, allowDuplicates: true);
			m_endingCallback.RemoveAll();
			relay.Dispatch();
		}
	}

	public static void Sort()
	{
		CharacterList.Sort(CharacterCarac.Compare);
		KartList.Sort(KartCarac.Compare);
		HatList.Sort(BonusCustom.Compare);
		KartCustomList.Sort(KartCustom.Compare);
	}

	public static GameObject GetHatObject(string hatName)
	{
		foreach (BonusCustom hat in HatList)
		{
			if (((Object)hat).name == hatName)
			{
				return ((Component)hat).gameObject;
			}
		}
		return null;
	}

	public static GameObject GetKartCustomObject(string kartCustomName)
	{
		foreach (KartCustom kartCustom in KartCustomList)
		{
			if (((Object)kartCustom).name == kartCustomName)
			{
				return ((Component)kartCustom).gameObject;
			}
		}
		return null;
	}

	public static GameObject GetKartObject(string kartName)
	{
		foreach (KartCarac kart in KartList)
		{
			if (((Object)kart).name == kartName)
			{
				return ((Component)kart).gameObject;
			}
		}
		return null;
	}

	public static GameObject GetCharacterObject(string characterName)
	{
		foreach (CharacterCarac character in CharacterList)
		{
			if (((Object)character).name == characterName)
			{
				return ((Component)character).gameObject;
			}
		}
		return null;
	}

	private static IEnumerator LoadPlayerObject()
	{
		AssetBundleLoadAssetOperation request = AssetBundleManager.LoadAssetAsync("settings", "Player", typeof(GameObject));
		yield return request;
		if (request != null)
		{
			PlayerObject = (Object)(object)request.GetAsset<GameObject>();
		}
		CheckLoad();
	}

	private static IEnumerator LoadTrackList()
	{
		AssetBundleLoadAssetOperation request = AssetBundleManager.LoadAssetAsync("settings", "Tracks", typeof(GameObject));
		yield return request;
		if (request != null)
		{
			TrackList = request.GetAsset<GameObject>().GetComponent<TrackList>();
		}
		CheckLoad();
	}

	private static IEnumerator LoadLocalizationData(string bundle)
	{
		LocalizationtList = new List<TextAsset>();
		string fileName = "";
		Array values = Enum.GetValues(typeof(GameOptionManager.ELangID));
		foreach (GameOptionManager.ELangID item in values)
		{
			switch (item)
			{
			case GameOptionManager.ELangID.English:
				fileName = "LANG_DB_UK";
				break;
			case GameOptionManager.ELangID.French:
				fileName = "LANG_DB_FR";
				break;
			case GameOptionManager.ELangID.German:
				fileName = "LANG_DB_GE";
				break;
			case GameOptionManager.ELangID.Italian:
				fileName = "LANG_DB_IT";
				break;
			case GameOptionManager.ELangID.Spanish:
				fileName = "LANG_DB_SP";
				break;
			case GameOptionManager.ELangID.Russian:
				fileName = "LANG_DB_RU";
				break;
			case GameOptionManager.ELangID.Chinese:
				fileName = "LANG_DB_CH";
				break;
			}
			AssetBundleLoadAssetOperation operation = AssetBundleManager.LoadAssetAsync(bundle, fileName, typeof(TextAsset));
			yield return operation;
			LocalizationtList.Add(operation.GetAsset<TextAsset>());
		}
		m_locLoaded = true;
		CheckLoad();
	}

	private static IEnumerator LoadIconCaracAssets<T>(string bundle, Action<List<T>> callback) where T : IconCarac
	{
		AssetBundleLoadAllAssetOperation operation = AssetBundleManager.LoadAllAssetAsync(bundle, typeof(T));
		yield return operation;
		Object[] array = operation?.GetAssets();
		List<T> list = new List<T>();
		Object[] array2 = array;
		foreach (Object val in array2)
		{
			if ((Object)(object)((GameObject)((val is GameObject) ? val : null)).GetComponent<T>() != (Object)null)
			{
				if (val.name.Contains("_Def"))
				{
					list.Insert(0, ((GameObject)((val is GameObject) ? val : null)).GetComponent<T>());
				}
				else
				{
					list.Add(((GameObject)((val is GameObject) ? val : null)).GetComponent<T>());
				}
			}
		}
		callback(list);
	}

	private static IEnumerator LoadMonoAssets<T>(string bundle, Action<List<T>> callback) where T : MonoBehaviour
	{
		AssetBundleLoadAllAssetOperation operation = AssetBundleManager.LoadAllAssetAsync(bundle, typeof(T));
		yield return operation;
		Object[] array = operation?.GetAssets();
		List<T> list = new List<T>();
		Object[] array2 = array;
		foreach (Object val in array2)
		{
			Object obj = ((val is GameObject) ? val : null);
			list.Add((obj != null) ? ((GameObject)obj).GetComponent<T>() : default(T));
		}
		callback(list);
	}

	private static IEnumerator LoadTutorialItems()
	{
		AssetBundleLoadAllAssetOperation operation = AssetBundleManager.LoadAllAssetAsync("tutorial", typeof(TutorialItem));
		yield return operation;
		Object[] array = operation?.GetAssets();
		for (int i = 0; i < array.Length; i++)
		{
			TutorialItem tutorialItem = array[i] as TutorialItem;
			if (tutorialItem.tutoType == TutorialItem.TUTORIAL_TYPE.CONTROLS)
			{
				TutoControlsItems[(int)tutorialItem.controlsType] = tutorialItem;
			}
			else if (tutorialItem.tutoType == TutorialItem.TUTORIAL_TYPE.BONUS)
			{
				TutoBonusItems[(int)tutorialItem.bonusType] = tutorialItem;
			}
		}
	}

	private static void SetUISpritesIcons<T>(List<T> list, Dictionary<string, Sprite> dictionary) where T : IconCarac
	{
		for (int i = 0; i < list.Count; i++)
		{
			T val = list[i];
			dictionary.Add(((Object)val).name, val.SpriteIcon);
		}
	}

	private static void InitHatGroups()
	{
		for (int i = 0; i < m_hatGroups.Length; i++)
		{
			m_hatGroups[i] = new HatGroup();
		}
		for (int j = 0; j < HatList.Count; j++)
		{
			BonusCustom bonusCustom = HatList[j];
			m_hatGroups[(int)bonusCustom.HatName][bonusCustom.Rarity] = bonusCustom;
		}
	}

	private static void InitCustomGroups()
	{
		for (int i = 0; i < m_customGroups.Length; i++)
		{
			m_customGroups[i] = new CustomGroup();
		}
		for (int j = 0; j < KartCustomList.Count; j++)
		{
			KartCustom kartCustom = KartCustomList[j];
			m_customGroups[(int)kartCustom.CustomName][kartCustom.Rarity] = kartCustom;
		}
	}

	private static void InitHatDictionary()
	{
		HatDictionary = new Dictionary<string, BonusCustom>();
		for (int i = 0; i < HatList.Count; i++)
		{
			HatDictionary.Add(((Object)HatList[i]).name, HatList[i]);
		}
	}

	private static void InitCustomDictionary()
	{
		KartCustomDictionary = new Dictionary<string, KartCustom>();
		for (int i = 0; i < KartCustomList.Count; i++)
		{
			KartCustomDictionary.Add(((Object)KartCustomList[i]).name, KartCustomList[i]);
		}
	}

	private static void CheckLoad()
	{
		if (CharacterList != null && KartList != null && HatList != null && KartCustomList != null && ChampionShipDataList != null && RewardList != null && m_locLoaded && (Object)(object)TrackList != (Object)null && PlayerObject != (Object)null)
		{
			SetUISpritesIcons(HatList, UISprites.HatIcons);
			SetUISpritesIcons(KartCustomList, UISprites.KartCustomIcons);
			InitHatGroups();
			InitHatDictionary();
			InitCustomGroups();
			InitCustomDictionary();
			initEnded = true;
			Relay relay = new Relay();
			m_endingCallback.CopyTo(relay, allowDuplicates: true);
			m_endingCallback.RemoveAll();
			relay.Dispatch();
		}
	}

	private static void OnLoadCharacterFinished(List<CharacterCarac> list)
	{
		CharacterList = list;
		CheckLoad();
	}

	private static void OnLoadKartFinished(List<KartCarac> list)
	{
		KartList = list;
		CheckLoad();
	}

	private static void OnLoadHatFinished(List<BonusCustom> list)
	{
		HatList = list;
		CheckLoad();
	}

	private static void OnLoadKartCustomFinished(List<KartCustom> list)
	{
		KartCustomList = list;
		CheckLoad();
	}

	private static void OnLoadChampionShipDataFinished(List<ChampionShipData> list)
	{
		ChampionShipDataList = list;
		CheckLoad();
	}

	private static void OnLoadRewardFinished(List<RewardBase> list)
	{
		RewardList = list;
		CheckLoad();
	}
}
