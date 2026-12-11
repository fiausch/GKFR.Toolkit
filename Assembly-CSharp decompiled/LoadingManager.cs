using System;
using System.Collections;
using Aube;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;

public class LoadingManager : MonoBehaviour
{
	private const float MINIMUM_LOADING_DURATION = 1f;

	private const string LOADING_SCENE_NAME = "LoadingScreen";

	private const float AUDIO_LISTENER_FADE_DURATION = 0.35f;

	[SerializeField]
	private LoadingTips m_tipsManager;

	[SerializeField]
	[FormerlySerializedAs("Label")]
	private TextMeshProUGUI m_label;

	[SerializeField]
	[FormerlySerializedAs("Sprites")]
	private UISprite[] m_sprites;

	private static bool s_isLoadingInProgress = false;

	private static bool s_isLoadingScenes = false;

	private static string s_levelToLoad = "";

	private static string s_nextLevelToLoad = "";

	private static bool s_mustWait = false;

	private static bool s_nextLevelMustWait = false;

	private static Action s_startLoadingCallback = null;

	private static Action s_nextLevelStartLoadingCallback = null;

	private static Action s_stopLoadingCallback = null;

	private static Action s_nextLevelStopLoadingCallback = null;

	private static string[] s_sceneNames = null;

	private static Coroutine s_fadeAudioCo = null;

	private float m_fElapsedTime;

	public static string LevelToLoad => s_levelToLoad;

	public static bool IsLoadingScenes()
	{
		return s_isLoadingScenes;
	}

	public static bool IsLoading()
	{
		return s_isLoadingInProgress;
	}

	public static void FirstLoad(SceneField sceneLoading, string levelName, MonoBehaviour coroutineLauncher)
	{
		s_mustWait = true;
		s_levelToLoad = levelName;
		coroutineLauncher.StartCoroutine(sceneLoading.LoadSceneAsync((LoadSceneMode)1));
		AudioListener.volume = 0f;
		GC.Collect();
	}

	public static void LoadLevel(string levelName, bool mustWait = false, Action startLoadingCallback = null, Action stopLoadingCallback = null)
	{
		if (Time.timeScale == 0f)
		{
			Log.Warning("Timescale is set to 0 before loading, setting to 1.");
			Time.timeScale = 1f;
		}
		if (s_isLoadingInProgress)
		{
			s_nextLevelToLoad = levelName;
			s_nextLevelMustWait = mustWait;
			s_nextLevelStartLoadingCallback = startLoadingCallback;
			s_nextLevelStopLoadingCallback = stopLoadingCallback;
			return;
		}
		s_levelToLoad = levelName;
		s_mustWait = mustWait;
		s_startLoadingCallback = startLoadingCallback;
		s_stopLoadingCallback = stopLoadingCallback;
		s_nextLevelToLoad = "";
		if (s_levelToLoad != "MenuRoot")
		{
			GkNetMgr.Instance.LoadLevelPreparation();
		}
		Singleton<GameManager>.Instance.Reset();
		((MonoBehaviour)Aube.Singleton<EntryPoint>.Instance).StartCoroutine(Aube.Singleton<EntryPoint>.Instance.LevelsConfig.GetSceneToLoad(LevelsConfig.LEVEL.LoadingScreen).LoadSceneAsync((LoadSceneMode)1));
		FadeAudioListener(0.35f, fadeIn: false);
		GC.Collect();
	}

	public static void MustWait(bool mustWait)
	{
		s_mustWait = mustWait;
	}

	private void Awake()
	{
		FillSceneNames();
	}

	private void Start()
	{
		m_tipsManager.DisplayRandomTip();
		s_isLoadingInProgress = true;
		m_fElapsedTime = 0f;
		s_isLoadingScenes = false;
		((TMP_Text)m_label).text = "";
		if (s_levelToLoad != "MenuRoot" && (Object)(object)Singleton<GameConfigurator>.Instance.ChampionShipData != (Object)null)
		{
			((TMP_Text)m_label).text = Singleton<GameConfigurator>.Instance.ChampionShipData.TracksName[Singleton<GameConfigurator>.Instance.CurrentTrackIndex];
		}
		((MonoBehaviour)this).StartCoroutine(LoadScenes());
	}

	private IEnumerator LoadScenes()
	{
		yield return (object)new WaitWhile((Func<bool>)(() => (Object)(object)Aube.Singleton<EntryPoint>.Instance == (Object)null));
		yield return (object)new WaitWhile((Func<bool>)(() => !Aube.Singleton<EntryPoint>.Instance.IsReady));
		yield return (object)new WaitWhile((Func<bool>)(() =>
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			Scene sceneByName = SceneManager.GetSceneByName("LoadingScreen");
			return !sceneByName.isLoaded;
		}));
		for (int num = 0; num < SceneManager.sceneCount; num++)
		{
			Scene sceneAt = SceneManager.GetSceneAt(num);
			if (!(sceneAt.name != "LoadingScreen"))
			{
				sceneAt = SceneManager.GetSceneAt(num);
				if (sceneAt.rootCount != 0)
				{
					continue;
				}
			}
			SceneManager.UnloadSceneAsync(SceneManager.GetSceneAt(num));
		}
		Resources.UnloadUnusedAssets();
		GC.Collect();
		s_startLoadingCallback?.Invoke();
		s_isLoadingScenes = true;
		if (s_levelToLoad == "MenuRoot")
		{
			yield return SafeAddSceneAsync(s_levelToLoad, setActive: true);
		}
		else
		{
			yield return SafeAddSceneAsync(s_levelToLoad + "_RENDERER", setActive: true);
			yield return SafeAddSceneAsync(s_levelToLoad + "_GRAPH");
			yield return SafeAddSceneAsync(s_levelToLoad + "_LD");
			yield return SafeAddSceneAsync(s_levelToLoad);
			GkNetMgr.Instance.LoadLevelFinalization();
		}
		s_isLoadingScenes = false;
	}

	private IEnumerator SafeAddSceneAsync(string sceneName, bool setActive = false)
	{
		SceneField sceneToLoad = Aube.Singleton<EntryPoint>.Instance.LevelsConfig.GetSceneToLoad(sceneName);
		if (sceneToLoad == null)
		{
			yield break;
		}
		yield return sceneToLoad.LoadSceneAsync((LoadSceneMode)1);
		if (setActive)
		{
			Scene sceneByName = SceneManager.GetSceneByName(sceneName);
			if (sceneByName.IsValid())
			{
				SceneManager.SetActiveScene(sceneByName);
			}
		}
	}

	private void FillSceneNames()
	{
		if (s_sceneNames == null)
		{
			s_sceneNames = new string[SceneManager.sceneCountInBuildSettings];
			for (int i = 0; i < SceneManager.sceneCountInBuildSettings; i++)
			{
				string scenePathByBuildIndex = SceneUtility.GetScenePathByBuildIndex(i);
				int num = scenePathByBuildIndex.LastIndexOf("/");
				string text = scenePathByBuildIndex.Substring(num + 1, scenePathByBuildIndex.LastIndexOf(".") - num - 1);
				s_sceneNames[i] = text;
			}
		}
	}

	private void OnDestroy()
	{
		UISprite[] sprites = m_sprites;
		for (int i = 0; i < sprites.Length; i++)
		{
			Resources.UnloadAsset((Object)(object)sprites[i].atlas.spriteMaterial.mainTexture);
		}
	}

	private void Update()
	{
		if (!s_isLoadingInProgress)
		{
			return;
		}
		m_fElapsedTime += Time.deltaTime;
		if (!s_isLoadingScenes && m_fElapsedTime >= 1f && !s_mustWait && (Object)(object)Object.FindObjectOfType<Camera>() != (Object)null)
		{
			s_isLoadingInProgress = false;
			s_stopLoadingCallback?.Invoke();
			SceneManager.UnloadSceneAsync("LoadingScreen");
			FadeAudioListener(0.35f, fadeIn: true);
			if (s_nextLevelToLoad != "")
			{
				LoadLevel(s_nextLevelToLoad, s_nextLevelMustWait, s_nextLevelStartLoadingCallback, s_nextLevelStopLoadingCallback);
			}
		}
	}

	private static void FadeAudioListener(float duration, bool fadeIn)
	{
		if (s_fadeAudioCo != null)
		{
			((MonoBehaviour)Aube.Singleton<EntryPoint>.Instance).StopCoroutine(s_fadeAudioCo);
		}
		s_fadeAudioCo = ((MonoBehaviour)Aube.Singleton<EntryPoint>.Instance).StartCoroutine(FadeAudioListenerCo(duration, fadeIn));
	}

	private static IEnumerator FadeAudioListenerCo(float duration, bool fadeIn)
	{
		float startVolume = ((!fadeIn) ? 1 : 0);
		float targetVolume = (fadeIn ? 1 : 0);
		AudioListener.volume = startVolume;
		float elapsedTime = 0f;
		while (AudioListener.volume != targetVolume)
		{
			elapsedTime += Time.deltaTime;
			AudioListener.volume = Mathf.Lerp(startVolume, targetVolume, Mathf.Clamp01(elapsedTime / duration));
			yield return null;
		}
		s_fadeAudioCo = null;
	}
}
