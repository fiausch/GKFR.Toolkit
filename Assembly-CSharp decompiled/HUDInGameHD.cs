public class HUDInGameHD : Singleton<HUDInGameHD>
{
	private HUDMenuHDContainer m_soloHUDContainer;

	private HUDMenuHDContainer m_duoHUDContainer;

	private HUDMenuHDContainer m_multiHUDContainer;

	private MenuHDTrackPresentation m_trackPresentation;

	private MenuHDResultsTimeTrial m_timeTrialResults;

	private MenuHDGrandPrixCongrats m_grandPrixCongrats;

	private HUDMenuHDContainer m_raceHUD;

	private MenuHDCommonRaceHUD m_commonHUD;

	private MenuHDPlayerRaceHUD m_playerHUD;

	private MenuHDPlayerRaceHUD[] m_playersHUD = new MenuHDPlayerRaceHUD[4];

	public static PAGE HUDPage { get; set; } = PAGE.RACE_HUD_SOLO;

	public static HUDMenuHDContainer SoloHUDContainer
	{
		get
		{
			return Singleton<HUDInGameHD>.Instance.m_soloHUDContainer;
		}
		set
		{
			Singleton<HUDInGameHD>.Instance.m_soloHUDContainer = value;
		}
	}

	public static HUDMenuHDContainer DuoHUDContainer
	{
		get
		{
			return Singleton<HUDInGameHD>.Instance.m_duoHUDContainer;
		}
		set
		{
			Singleton<HUDInGameHD>.Instance.m_duoHUDContainer = value;
		}
	}

	public static HUDMenuHDContainer MultiHUDContainer
	{
		get
		{
			return Singleton<HUDInGameHD>.Instance.m_multiHUDContainer;
		}
		set
		{
			Singleton<HUDInGameHD>.Instance.m_multiHUDContainer = value;
		}
	}

	public static MenuHDTrackPresentation TrackPresentation
	{
		get
		{
			return Singleton<HUDInGameHD>.Instance.m_trackPresentation;
		}
		set
		{
			Singleton<HUDInGameHD>.Instance.m_trackPresentation = value;
		}
	}

	public static MenuHDResultsTimeTrial TimeTrialResults
	{
		get
		{
			return Singleton<HUDInGameHD>.Instance.m_timeTrialResults;
		}
		set
		{
			Singleton<HUDInGameHD>.Instance.m_timeTrialResults = value;
		}
	}

	public static MenuHDGrandPrixCongrats GrandPrixCongrats
	{
		get
		{
			return Singleton<HUDInGameHD>.Instance.m_grandPrixCongrats;
		}
		set
		{
			Singleton<HUDInGameHD>.Instance.m_grandPrixCongrats = value;
		}
	}

	public static HUDMenuHDContainer RaceHUD
	{
		get
		{
			return Singleton<HUDInGameHD>.Instance.m_raceHUD;
		}
		set
		{
			Singleton<HUDInGameHD>.Instance.m_raceHUD = value;
		}
	}

	public static MenuHDCommonRaceHUD CommonHUD
	{
		get
		{
			return Singleton<HUDInGameHD>.Instance.m_commonHUD;
		}
		set
		{
			Singleton<HUDInGameHD>.Instance.m_commonHUD = value;
		}
	}

	public static MenuHDPlayerRaceHUD PlayerRaceHUD
	{
		get
		{
			return Singleton<HUDInGameHD>.Instance.m_playerHUD;
		}
		set
		{
			Singleton<HUDInGameHD>.Instance.m_playerHUD = value;
		}
	}

	public static MenuHDPlayerRaceHUD[] PlayersHUD_split => Singleton<HUDInGameHD>.Instance.m_playersHUD;
}
