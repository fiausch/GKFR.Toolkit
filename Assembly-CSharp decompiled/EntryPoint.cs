using System;
using System.Collections.Generic;
using System.Globalization;
using Aube;
using Photon.Pun;
using Rewired.Data;
using UnityEngine;

public class EntryPoint : Aube.Singleton<EntryPoint>
{
	public enum eFacebookState
	{
		None,
		Login,
		Logged,
		SharingAsked,
		PublishAsked
	}

	public string StartScene = "MenuRoot";

	private List<InAppProductData> m_pInAppProduct = new List<InAppProductData>();

	public string ChartBoostAppIDIOS = "YOUR_APP_ID";

	public string ChartBoostAppSignatureIOS = "YOUR_APP_SIGNATURE";

	public string ChartBoostAppIDAndroid = "YOUR_APP_ID";

	public string ChartBoostAppSignatureAndroid = "YOUR_APP_SIGNATURE";

	public string ChartBoostAppIDAmazon = "YOUR_APP_ID";

	public string ChartBoostAppSignatureAmazon = "YOUR_APP_SIGNATURE";

	public string FacebookAppID = "YOUR_FACEBOOK_ID";

	public string FlurryAndroidApiID = "YOUR_FLURRY_ANDROID_API_KEY";

	public string FlurryIosApiID = "YOUR_FLURRY_IOS_API_KEY";

	public string FlurryAmazonApiID = "YOUR_FLURRY_AMAZON_API_KEY";

	public string AdMobPublisherID = "YOUR_ADMOB_PUBLISHER_ID";

	public string AdMobAndroidID = "YOUR_ADMOB_ANDROID_API_KEY";

	public string AdMobIosID = "YOUR_ADMOB_IOS_API_KEY";

	private bool m_bDisplayHighlightTutorial;

	private eFacebookState m_eFacebookState;

	private string m_sFacebookTitle;

	private string m_sFacebookDescription;

	private LevelsConfig m_levelConfig;

	[SerializeField]
	private ResourcePointer m_aiSettings;

	[SerializeField]
	private ResourcePointer m_gameSettings;

	[SerializeField]
	private ResourcePointer m_eventSystem;

	[SerializeField]
	private ResourcePointer m_soundManager;

	[SerializeField]
	private UserDataStore_PlayerPrefs m_rewiredPlayerPref;

	private bool m_isReady;

	private float m_previousMasterVolume = -1f;

	public bool DisplayHighlightTutorial
	{
		get
		{
			return m_bDisplayHighlightTutorial;
		}
		set
		{
			m_bDisplayHighlightTutorial = value;
		}
	}

	public eFacebookState FacebookState
	{
		get
		{
			return m_eFacebookState;
		}
		set
		{
			m_eFacebookState = value;
		}
	}

	public LevelsConfig LevelsConfig => m_levelConfig;

	public bool IsReady => m_isReady;

	public string BestRegionPhoton { get; set; }

	public bool AskForRating
	{
		get
		{
			return false;
		}
		set
		{
			if (value)
			{
				Singleton<GameSaveManager>.Instance.AddAskRating(save: true);
			}
		}
	}

	public bool AskForSharing
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool ShowInterstitial
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	protected override void Awake()
	{
		base.Awake();
		_ = LogManager.Instance;
		if (!Debug.isDebugBuild)
		{
			StartScene = "MenuRoot";
		}
		InAppManager instance = Singleton<InAppManager>.Instance;
		instance.OnProductDataReceived = (Action<List<InAppProductData>>)Delegate.Combine(instance.OnProductDataReceived, new Action<List<InAppProductData>>(InAppProductDataReceived));
		Object.DontDestroyOnLoad((Object)(object)this);
		ActivatedRewired();
	}

	private void DoDestroy()
	{
		InAppManager instance = Singleton<InAppManager>.Instance;
		instance.OnProductDataReceived = (Action<List<InAppProductData>>)Delegate.Remove(instance.OnProductDataReceived, new Action<List<InAppProductData>>(InAppProductDataReceived));
	}

	private void ActivatedRewired()
	{
		if ((Object)(object)m_rewiredPlayerPref != (Object)null)
		{
			m_rewiredPlayerPref.IsEnabled = true;
		}
	}

	public void Start()
	{
		Screen.sleepTimeout = -1;
		CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
		CultureInfo.CurrentUICulture = CultureInfo.InvariantCulture;
		m_levelConfig = ((Component)this).GetComponent<LevelsConfig>();
		m_isReady = false;
		Singleton<GameConfigurator>.Instance.Init();
		ConsoleCommands.RegisterCommands(register: true);
		Singleton<GameConfigurator>.Instance.FacebookAppID = FacebookAppID;
		PlayerGameEntities.Init(OnPlayerGameEntitiesInit);
	}

	public void LateUpdate()
	{
		Singleton<InputManager>.Instance.Update();
	}

	public void InAppProductDataReceived(List<InAppProductData> pList)
	{
		m_pInAppProduct = pList;
	}

	public InAppProductData GetInAppData(string sProductID)
	{
		if (m_pInAppProduct.Count == 0)
		{
			return null;
		}
		foreach (InAppProductData item in m_pInAppProduct)
		{
			if (item.ProductID == sProductID)
			{
				return item;
			}
		}
		return null;
	}

	private void AutoChooseQualityLevel()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Invalid comparison between Unknown and I4
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Invalid comparison between Unknown and I4
		if ((int)Application.platform != 11 && (int)Application.platform != 8)
		{
			return;
		}
		float[] array = new float[6] { 0.4f, 0.5f, 0.6f, 0.7f, 1.5f, 2f };
		if ((int)Application.platform == 8)
		{
			QualitySettings.lodBias = array[4];
			return;
		}
		int graphicsShaderLevel = SystemInfo.graphicsShaderLevel;
		int num = -1;
		int graphicsMemorySize = SystemInfo.graphicsMemorySize;
		int processorCount = SystemInfo.processorCount;
		if (num < 0)
		{
			if (graphicsShaderLevel < 10)
			{
				num = 1000;
			}
			else if (graphicsShaderLevel < 20)
			{
				num = 1300;
			}
			else
			{
				num = ((graphicsShaderLevel >= 30) ? 3000 : 2000);
			}
			if (processorCount >= 6)
			{
				num *= 3;
			}
			else if (processorCount >= 3)
			{
				num *= 2;
			}
			if (graphicsMemorySize >= 512)
			{
				num *= 2;
			}
			else if (graphicsMemorySize <= 128)
			{
				num /= 2;
			}
		}
		int width = Screen.width;
		int height = Screen.height;
		float num2 = (float)(width * height + 120000) * 3E-05f;
		float[] array2 = new float[6] { 5f, 30f, 80f, 130f, 200f, 320f };
		int i = 0;
		for (string[] names = QualitySettings.names; i < names.Length && (float)num > num2 * array2[i + 1]; i++)
		{
		}
		QualitySettings.lodBias = array[i];
	}

	public void OnFacebook(string sTitle, string sDescription)
	{
	}

	public void DoSharing()
	{
		OnFacebook("", "");
	}

	public void FacebookLogin()
	{
	}

	public void FacebookOperations()
	{
	}

	private void OnPlayerGameEntitiesInit()
	{
		((Component)this).GetComponent<PlatformLoader>().Load();
		Singleton<GameOptionManager>.Instance.InitLanguage();
		if ((Object)(object)Aube.Singleton<LeaderboardManager>.Instance != (Object)null)
		{
			Aube.Singleton<LeaderboardManager>.Instance.Init();
		}
		if ((Object)(object)Aube.Singleton<AchievementManager>.Instance != (Object)null)
		{
			Aube.Singleton<AchievementManager>.Instance.Init();
		}
		m_soundManager.LoadAsync(OnLoadSoundManager);
	}

	private void OnLoadSoundManager(ResourcePointer resource)
	{
		Object val = Object.Instantiate(resource.Resource);
		GameObject val2 = (GameObject)(object)((val is GameObject) ? val : null);
		if (Object.op_Implicit((Object)(object)val2))
		{
			Object.DontDestroyOnLoad((Object)(object)val2);
			Singleton<GameManager>.Instance.SoundManager = val2.GetComponent<SoundManager>();
		}
		Aube.Singleton<PlayerManager>.Instance.RegisterPlayer(Singleton<GameConfigurator>.Instance.GetPlayerConfig().PlayerHandle, register: true);
		Singleton<GameConfigurator>.Instance.GetPlayerConfig().PlayerHandle.Init();
		Aube.Singleton<EntryPoint>.Instance.OnGameOptionManagerInit();
	}

	public void OnGameOptionManagerInit()
	{
		Singleton<GameOptionManager>.Instance.Init(OnGameOptionInit);
	}

	protected void OnApplicationFocus(bool hasFocus)
	{
		if (Singleton<GameOptionManager>.Instance != null && Singleton<GameManager>.Instance != null)
		{
			if (!hasFocus)
			{
				m_previousMasterVolume = Singleton<GameOptionManager>.Instance.GetMasterVolume();
				Singleton<GameOptionManager>.Instance.SetMasterVolume(0.0001f, pSave: false);
			}
			else if (m_previousMasterVolume >= 0f)
			{
				Singleton<GameOptionManager>.Instance.SetMasterVolume(m_previousMasterVolume, pSave: false);
			}
		}
	}

	private void OnGameOptionInit()
	{
		Singleton<GameSaveManager>.Instance.Init(OnGameSaveInit);
	}

	private void OnGameSaveInit()
	{
		Singleton<InputManager>.Instance.Init();
		Singleton<RandomManager>.Instance.Init();
		Singleton<RewardManager>.Instance.Reset();
		Singleton<RewardManager>.Instance.InitHatRewards();
		Singleton<RewardManager>.Instance.InitCustomRewards();
		Singleton<GameConfigurator>.Instance.StartScene = StartScene;
		m_aiSettings.LoadAsync(OnLoadAISettings);
	}

	private void OnLoadAISettings(ResourcePointer resource)
	{
		Object.DontDestroyOnLoad(resource.Resource);
		Object resource2 = resource.Resource;
		AISettings component = ((GameObject)((resource2 is GameObject) ? resource2 : null)).GetComponent<AISettings>();
		Singleton<GameConfigurator>.Instance.AISettings = component;
		m_gameSettings.LoadAsync(OnLoadGameSettings);
	}

	private void OnLoadGameSettings(ResourcePointer resource)
	{
		Object.DontDestroyOnLoad(resource.Resource);
		Object resource2 = resource.Resource;
		GameObject val = (GameObject)(object)((resource2 is GameObject) ? resource2 : null);
		Singleton<GameConfigurator>.Instance.GameSettings = val.GetComponent<GameSettings>();
		Singleton<GameConfigurator>.Instance.GraphicsSettings = val.GetComponent<GraphicsSettings>();
		Singleton<GameConfigurator>.Instance.GraphicsSettings.Init();
		m_eFacebookState = eFacebookState.None;
		GkNetMgr.Instance.RegisterEventListener(OnNetworkEvent, register: true);
		GkNetMgr.Instance.Connect(GkNetMgr.NetworkType.PHOTON_CLOUD, findBestServer: true);
	}

	private void OnBestRegionDone()
	{
		m_eventSystem.LoadAsync(OnLoadMenu);
	}

	private void OnLoadMenu(ResourcePointer resource)
	{
		Object resource2 = resource.Resource;
		Object.DontDestroyOnLoad((Object)(object)Object.Instantiate<GameObject>((GameObject)(object)((resource2 is GameObject) ? resource2 : null)));
		m_isReady = true;
	}

	protected void OnNetworkEvent(GkNetMgr.Event evt)
	{
		switch (evt)
		{
		case GkNetMgr.Event.CONNECTION_SUCCEEDED:
			BestRegionPhoton = PhotonNetwork.CloudRegion;
			GkNetMgr.Instance.Disconnect();
			break;
		case GkNetMgr.Event.CONNECTION_FAILED:
			BestRegionPhoton = "";
			GkNetMgr.Instance.RegisterEventListener(OnNetworkEvent, register: false);
			OnBestRegionDone();
			break;
		case GkNetMgr.Event.DISCONNECTION_SUCCEEDED:
			GkNetMgr.Instance.RegisterEventListener(OnNetworkEvent, register: false);
			OnBestRegionDone();
			break;
		}
	}

	private void SetupScreen()
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Invalid comparison between Unknown and I4
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Invalid comparison between Unknown and I4
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Invalid comparison between Unknown and I4
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Invalid comparison between Unknown and I4
		if (SystemInfo.deviceModel == "Amazon KFAPWA" || SystemInfo.deviceModel == "Amazon KFAPWI" || SystemInfo.deviceModel == "Amazon KFTHWA" || SystemInfo.deviceModel == "Amazon KFTHWI" || SystemInfo.deviceModel == "Amazon KFSOWI")
		{
			if ((int)Input.deviceOrientation == 3)
			{
				Screen.orientation = (ScreenOrientation)4;
			}
			else if ((int)Input.deviceOrientation == 4)
			{
				Screen.orientation = (ScreenOrientation)3;
			}
		}
		else if ((int)Input.deviceOrientation == 3)
		{
			Screen.orientation = (ScreenOrientation)3;
		}
		else if ((int)Input.deviceOrientation == 4)
		{
			Screen.orientation = (ScreenOrientation)4;
		}
	}
}
