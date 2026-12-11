using System;
using System.Collections.Generic;
using Aube;
using UnityEngine;

public class UISprites : Aube.Singleton<UISprites>
{
	public enum GAME_TYPE
	{
		SOLO,
		SPLIT,
		ONLINE,
		WIRELESS_LOCAL
	}

	public enum GRAND_PRIX
	{
		LASAGNA,
		PIZZA,
		BURGER,
		ICE_CREAM
	}

	public enum GRAND_PRIX_REWARD
	{
		GOLD,
		SILVER,
		BRONZE
	}

	[Serializable]
	public class CharactersSprites : EnumArray<ECharacter, Sprite>
	{
	}

	[Serializable]
	public class GameTypeSprites : EnumArray<GAME_TYPE, Sprite>
	{
	}

	[Serializable]
	public class DifficultySprites : EnumArray<Difficulty, Sprite>
	{
	}

	[Serializable]
	public class GameModeSprites : EnumArray<E_GameModeType, Sprite>
	{
	}

	[Serializable]
	public class GrandPrixSprites : EnumArray<GRAND_PRIX, Sprite>
	{
	}

	[Serializable]
	public class GrandPrixBackGroundSprites : EnumArray<GRAND_PRIX, Sprite>
	{
	}

	[Serializable]
	public class GrandPrixRewardSprites : EnumArray<GRAND_PRIX_REWARD, Sprite>
	{
	}

	[Serializable]
	public class MedalSprites : EnumArray<E_TimeTrialMedal, Sprite>
	{
	}

	[Serializable]
	public class RaritySprites : EnumArray<ERarity, Sprite>
	{
	}

	[Serializable]
	public class TutoBonusSprites : EnumArray<TutorialItem.BONUS_TYPE, Sprite>
	{
	}

	[Serializable]
	public class MultiplayerRankSprites : EnumArray<GkLeaderboardManager.MultiplayerRankScore.MultiplayerRankLetter, Sprite>
	{
	}

	[Serializable]
	public class MultiplayerLaurelSprites : EnumArray<GkLeaderboardManager.MultiplayerRankScore.MultiplayerRankLaurel, Sprite>
	{
	}

	[Header("Player sprites")]
	[SerializeField]
	private CharactersSprites m_charactersFaces;

	[SerializeField]
	private CharactersSprites m_kartIcons;

	[SerializeField]
	private RaritySprites m_hatRarityIcons;

	[SerializeField]
	private RaritySprites m_customRarityIcons;

	[SerializeField]
	[Tooltip("Element 0 = 1st, element 1 = 2nd, etc.")]
	private Sprite[] m_playersRanks = new Sprite[8];

	[SerializeField]
	private MultiplayerRankSprites m_multiplayerRankIcons;

	[SerializeField]
	private MultiplayerLaurelSprites m_multiplayerLaurelIcons;

	[Header("Game icons")]
	[SerializeField]
	private GameTypeSprites m_gameTypeIcons;

	[SerializeField]
	private DifficultySprites m_difficultyIcons;

	[SerializeField]
	private GameModeSprites m_gameModeIcons;

	[SerializeField]
	private GrandPrixSprites m_grandPrixIcons;

	[SerializeField]
	private GrandPrixBackGroundSprites m_grandPrixBackground;

	[SerializeField]
	private List<GrandPrixRewardSprites> m_grandPrixRewardIcons = new List<GrandPrixRewardSprites>();

	[SerializeField]
	private TutoBonusSprites m_tutoBonusIcons;

	[SerializeField]
	private Sprite m_puzzlePieceIcon;

	[SerializeField]
	private Sprite m_puzzlePieceSlotIcon;

	[Header("Time trial")]
	[SerializeField]
	private MedalSprites m_medalIcons;

	public static CharactersSprites CharactersFaces => Aube.Singleton<UISprites>.Instance.m_charactersFaces;

	public static Sprite[] RankIcons => Aube.Singleton<UISprites>.Instance.m_playersRanks;

	public static GameTypeSprites GameTypeIcons => Aube.Singleton<UISprites>.Instance.m_gameTypeIcons;

	public static DifficultySprites DifficultyIcons => Aube.Singleton<UISprites>.Instance.m_difficultyIcons;

	public static GameModeSprites GameModeIcons => Aube.Singleton<UISprites>.Instance.m_gameModeIcons;

	public static GrandPrixSprites GrandPrixIcons => Aube.Singleton<UISprites>.Instance.m_grandPrixIcons;

	public static GrandPrixBackGroundSprites GrandPrixBackGround => Aube.Singleton<UISprites>.Instance.m_grandPrixBackground;

	public static List<GrandPrixRewardSprites> GrandPrixRewardIcons => Aube.Singleton<UISprites>.Instance.m_grandPrixRewardIcons;

	public static Sprite PuzzlePieceIcon => Aube.Singleton<UISprites>.Instance.m_puzzlePieceIcon;

	public static Sprite PuzzlePieceSlotIcon => Aube.Singleton<UISprites>.Instance.m_puzzlePieceSlotIcon;

	public static MedalSprites MedalIcons => Aube.Singleton<UISprites>.Instance.m_medalIcons;

	public static CharactersSprites KartIcons => Aube.Singleton<UISprites>.Instance.m_kartIcons;

	public static RaritySprites HatRarityIcons => Aube.Singleton<UISprites>.Instance.m_hatRarityIcons;

	public static RaritySprites CustomRarityIcons => Aube.Singleton<UISprites>.Instance.m_customRarityIcons;

	public static Dictionary<string, Sprite> HatIcons { get; } = new Dictionary<string, Sprite>();

	public static Dictionary<string, Sprite> KartCustomIcons { get; } = new Dictionary<string, Sprite>();

	public static TutoBonusSprites TutoBonusIcons => Aube.Singleton<UISprites>.Instance.m_tutoBonusIcons;

	public static MultiplayerRankSprites MultiplayerRank => Aube.Singleton<UISprites>.Instance.m_multiplayerRankIcons;

	public static MultiplayerLaurelSprites MultiplayerLaurel => Aube.Singleton<UISprites>.Instance.m_multiplayerLaurelIcons;
}
