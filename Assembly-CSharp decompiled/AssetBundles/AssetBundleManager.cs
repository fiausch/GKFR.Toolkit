using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using Aube;
using UnityEngine;
using UnityEngine.Networking;

namespace AssetBundles;

public class AssetBundleManager : MonoBehaviour
{
	public enum LogMode
	{
		All,
		JustErrors
	}

	public enum LogType
	{
		Info,
		Warning,
		Error
	}

	public delegate string OverrideBaseDownloadingURLDelegate(string bundleName);

	public static readonly string AssetBundleManifestName = "AssetBundleManifest";

	private static LogMode m_LogMode = LogMode.JustErrors;

	private static string m_BaseDownloadingURL = "";

	private static string[] m_ActiveVariants = new string[0];

	private static AssetBundleManifest m_AssetBundleManifest = null;

	private static Dictionary<string, AssetBundleData> m_AssetBundles = new Dictionary<string, AssetBundleData>();

	private static List<AssetBundleLoadOperation> m_InProgressOperations = new List<AssetBundleLoadOperation>();

	private static Dictionary<string, string[]> m_Dependencies = new Dictionary<string, string[]>();

	private static Queue<string> m_DependenciesToProcess = new Queue<string>(64);

	private static List<string> m_DeferredBundlesUnload = new List<string>();

	private static bool m_LoadCache = false;

	private static Dictionary<string, AssetBundleLoadAssetOperation> m_CachedOperations = null;

	public static Dictionary<string, AssetBundleData>.KeyCollection AssetBundleNames => m_AssetBundles.Keys;

	public static LogMode logMode
	{
		get
		{
			return m_LogMode;
		}
		set
		{
			m_LogMode = value;
		}
	}

	public static bool loadCache
	{
		get
		{
			return m_LoadCache;
		}
		set
		{
			m_LoadCache = value;
		}
	}

	public static bool HasInProgressOperations => m_InProgressOperations.Count > 0;

	public static string BaseDownloadingURL
	{
		get
		{
			return m_BaseDownloadingURL;
		}
		set
		{
			m_BaseDownloadingURL = value;
		}
	}

	public static string[] ActiveVariants
	{
		get
		{
			return m_ActiveVariants;
		}
		set
		{
			m_ActiveVariants = value;
		}
	}

	public static AssetBundleManifest AssetBundleManifestObject
	{
		set
		{
			m_AssetBundleManifest = value;
		}
	}

	public static event OverrideBaseDownloadingURLDelegate overrideBaseDownloadingURL;

	private static void LogError(string text)
	{
		Log.Error("[AssetBundleManager] " + text);
	}

	private static void LogWarning(string text)
	{
		if (m_LogMode == LogMode.All)
		{
			Log.Warning("[AssetBundleManager] " + text);
		}
	}

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	private static void LogInfo(string text)
	{
		_ = m_LogMode;
	}

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	public static void LogLoadedBundles()
	{
		if (m_LogMode == LogMode.All)
		{
			StringBuilder stringBuilder = new StringBuilder(4096);
			List<string> list = new List<string>(m_AssetBundles.Keys);
			list.Sort((string a, string b) => string.Compare(a, b, StringComparison.OrdinalIgnoreCase));
			stringBuilder.AppendLine("[AssetBundleManager] Loaded Bundles Name;RefCount;Internal;External");
			for (int num = 0; num < list.Count; num++)
			{
				string text = list[num];
				AssetBundleData assetBundleData = m_AssetBundles[text];
				stringBuilder.AppendLine(string.Format("{0};{1};{2};{3}", new object[4]
				{
					text,
					assetBundleData.m_ReferencedCount,
					assetBundleData.m_InternalReferencedCount,
					assetBundleData.m_ReferencedCount - assetBundleData.m_InternalReferencedCount
				}));
			}
		}
	}

	public static void SetSourceAssetBundleDirectory(string relativePath)
	{
		BaseDownloadingURL = GetBaseDownloadUrlRoot() + relativePath;
	}

	public static void SetSourceAssetBundleURL(string absolutePath)
	{
		if (!absolutePath.EndsWith("/"))
		{
			absolutePath += "/";
		}
		BaseDownloadingURL = absolutePath + Utility.GetPlatformName() + "/";
	}

	public static void SetDevelopmentAssetBundleServer()
	{
		Object val = Resources.Load("AssetBundleServerURL");
		TextAsset val2 = (TextAsset)(object)((val is TextAsset) ? val : null);
		string text = (((Object)(object)val2 != (Object)null) ? val2.text.Trim() : null);
		if (text == null || text.Length == 0)
		{
			LogWarning("Development Server URL could not be found, fallback to StreamingAssetsPath.");
			SetSourceAssetBundleDirectory("/" + Utility.GetPlatformName());
		}
		else
		{
			SetSourceAssetBundleURL(text);
		}
	}

	public static AssetBundleData GetLoadedAssetBundle(string assetBundleName, out string error)
	{
		error = null;
		m_AssetBundles.TryGetValue(assetBundleName, out var value);
		if (!AssetBundleData.IsLoaded(value, out error))
		{
			return null;
		}
		if (value.m_IsFullyLoaded)
		{
			return value;
		}
		string[] value2 = null;
		if (!m_Dependencies.TryGetValue(assetBundleName, out value2))
		{
			value.m_IsFullyLoaded = true;
			return value;
		}
		string[] array = value2;
		foreach (string key in array)
		{
			m_AssetBundles.TryGetValue(key, out var value3);
			if (!AssetBundleData.IsLoaded(value3, out error))
			{
				return null;
			}
		}
		value.m_IsFullyLoaded = true;
		return value;
	}

	public static bool IsAssetBundleDownloaded(string assetBundleName)
	{
		return m_AssetBundles.ContainsKey(assetBundleName);
	}

	public static AssetBundleLoadManifestOperation Initialize()
	{
		return Initialize(Utility.GetPlatformName());
	}

	public static AssetBundleLoadManifestOperation Initialize(string manifestAssetBundleName)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected Obj, but got Unknown
		Object.DontDestroyOnLoad((Object)new GameObject("AssetBundleManager", new Type[1] { typeof(AssetBundleManager) }));
		LoadAssetBundle(manifestAssetBundleName, isLoadingAssetBundleManifest: true);
		AssetBundleLoadManifestOperation assetBundleLoadManifestOperation = new AssetBundleLoadManifestOperation(manifestAssetBundleName, AssetBundleManifestName, typeof(AssetBundleManifest));
		m_InProgressOperations.Add(assetBundleLoadManifestOperation);
		return assetBundleLoadManifestOperation;
	}

	public static void ReferenceLoadedAsset(string assetBundleName, string assetName)
	{
		assetBundleName = RemapVariantName(assetBundleName);
		LoadAssetBundle(assetBundleName, isLoadingAssetBundleManifest: false);
	}

	public static void LoadAssetBundle(string assetBundleName)
	{
		assetBundleName = RemapVariantName(assetBundleName);
		LoadAssetBundle(assetBundleName, isLoadingAssetBundleManifest: false);
	}

	protected static void LoadAssetBundle(string assetBundleName, bool isLoadingAssetBundleManifest)
	{
		if (!isLoadingAssetBundleManifest && (Object)(object)m_AssetBundleManifest == (Object)null)
		{
			LogError("Please initialize AssetBundleManifest by calling AssetBundleManager.Initialize()");
		}
		else if (!LoadAssetBundleInternal(assetBundleName, isLoadingAssetBundleManifest, isLoadingDependency: false) && !isLoadingAssetBundleManifest)
		{
			LoadDependencies(assetBundleName);
		}
	}

	protected static string GetAssetBundleBaseDownloadingURL(string bundleName)
	{
		if (overrideBaseDownloadingURL != null)
		{
			Delegate[] invocationList = overrideBaseDownloadingURL.GetInvocationList();
			for (int i = 0; i < invocationList.Length; i++)
			{
				string text = ((OverrideBaseDownloadingURLDelegate)invocationList[i])(bundleName);
				if (text != null)
				{
					return text;
				}
			}
		}
		return m_BaseDownloadingURL;
	}

	protected static bool UsesExternalBundleVariantResolutionMechanism(string baseAssetBundleName)
	{
		return false;
	}

	protected static string RemapVariantName(string assetBundleName)
	{
		string[] allAssetBundlesWithVariant = m_AssetBundleManifest.GetAllAssetBundlesWithVariant();
		int num = assetBundleName.IndexOf('.');
		string text = ((num == -1) ? assetBundleName : assetBundleName.Substring(0, num));
		if (UsesExternalBundleVariantResolutionMechanism(text))
		{
			return text;
		}
		int num2 = int.MaxValue;
		int num3 = -1;
		for (int i = 0; i < allAssetBundlesWithVariant.Length; i++)
		{
			string[] array = allAssetBundlesWithVariant[i].Split(new char[1] { '.' });
			string text2 = array[0];
			string value = array[1];
			if (!(text2 != text))
			{
				int num4 = Array.IndexOf(m_ActiveVariants, value);
				if (num4 == -1)
				{
					num4 = 2147483646;
				}
				if (num4 < num2)
				{
					num2 = num4;
					num3 = i;
				}
			}
		}
		if (num2 == 2147483646)
		{
			LogWarning("Ambigious asset bundle variant chosen because there was no matching active variant: " + allAssetBundlesWithVariant[num3]);
		}
		if (num3 != -1)
		{
			return allAssetBundlesWithVariant[num3];
		}
		return assetBundleName;
	}

	protected static string GetBaseDownloadUrlRoot()
	{
		return Application.streamingAssetsPath;
	}

	protected static bool LoadAssetBundleInternal(string assetBundleName, bool isLoadingAssetBundleManifest, bool isLoadingDependency)
	{
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Expected Obj, but got Unknown
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Expected Obj, but got Unknown
		AssetBundleData value = null;
		m_AssetBundles.TryGetValue(assetBundleName, out value);
		if (value != null)
		{
			value.m_ReferencedCount++;
			if (isLoadingDependency)
			{
				value.m_InternalReferencedCount++;
			}
			return true;
		}
		AssetBundleDownloadOperation assetBundleDownloadOperation = null;
		string text = GetAssetBundleBaseDownloadingURL(assetBundleName);
		if (text.ToLower().StartsWith("odr://"))
		{
			throw new ApplicationException("Can't load bundle " + assetBundleName + " through ODR: this Unity version or build target doesn't support it.");
		}
		if (text.ToLower().StartsWith("res://"))
		{
			throw new ApplicationException("Can't load bundle " + assetBundleName + " through asset catalog: this Unity version or build target doesn't support it.");
		}
		if (!text.EndsWith("/"))
		{
			text += "/";
		}
		string text2 = text + assetBundleName;
		AssetBundleCreateRequest val = null;
		if (BaseDownloadingURL.StartsWith(GetBaseDownloadUrlRoot()))
		{
			val = AssetBundle.LoadFromFileAsync(text2);
			assetBundleDownloadOperation = new AssetBundleDownloadFromFileOperation(assetBundleName, val);
		}
		else
		{
			UnityWebRequest val2 = new UnityWebRequest(text2, "GET");
			val2.downloadHandler = (DownloadHandler)new DownloadHandlerAssetBundle(text2, 0u);
			val2.SendWebRequest();
			assetBundleDownloadOperation = new AssetBundleDownloadFromHttpRequestOperation(assetBundleName, val2);
		}
		value = assetBundleDownloadOperation.assetBundle;
		if (isLoadingDependency)
		{
			value.m_InternalReferencedCount++;
		}
		m_InProgressOperations.Add(assetBundleDownloadOperation);
		m_AssetBundles.Add(assetBundleName, value);
		return false;
	}

	protected static void LoadDependencies(string assetBundleName)
	{
		if ((Object)(object)m_AssetBundleManifest == (Object)null)
		{
			LogError("Please initialize AssetBundleManifest by calling AssetBundleManager.Initialize()");
			return;
		}
		string[] allDependencies = m_AssetBundleManifest.GetAllDependencies(assetBundleName);
		if (allDependencies.Length == 0)
		{
			return;
		}
		for (int i = 0; i < allDependencies.Length; i++)
		{
			allDependencies[i] = RemapVariantName(allDependencies[i]);
		}
		m_Dependencies.Add(assetBundleName, allDependencies);
		for (int j = 0; j < allDependencies.Length; j++)
		{
			if (!LoadAssetBundleInternal(allDependencies[j], isLoadingAssetBundleManifest: false, isLoadingDependency: true))
			{
				m_DependenciesToProcess.Enqueue(allDependencies[j]);
			}
		}
		while (m_DependenciesToProcess.Count > 0)
		{
			LoadDependencies(m_DependenciesToProcess.Dequeue());
		}
	}

	public static void ReleaseAsset(string assetBundleName, string assetName)
	{
		UpdateCacheBeforeAssetReleased(assetBundleName, assetName);
		UnloadAssetBundle(assetBundleName);
	}

	public static void DeferredReleaseAsset(string assetBundleName, string assetName)
	{
		UpdateCacheBeforeAssetReleased(assetBundleName, assetName);
		DeferredUnloadAssetBundle(assetBundleName);
	}

	public static void DeferredUnloadAssetBundle(string assetBundleName)
	{
		lock (m_DeferredBundlesUnload)
		{
			m_DeferredBundlesUnload.Add(assetBundleName);
		}
	}

	public static void UnloadAssetBundle(string assetBundleName)
	{
		assetBundleName = RemapVariantName(assetBundleName);
		if (UnloadAssetBundleInternal(assetBundleName, isUnloadingDependency: false, force: false))
		{
			UnloadDependencies(assetBundleName);
		}
	}

	protected static void UnloadDependencies(string assetBundleName)
	{
		string[] value = null;
		if (!m_Dependencies.TryGetValue(assetBundleName, out value))
		{
			return;
		}
		string[] array = value;
		foreach (string assetBundleName2 in array)
		{
			if (UnloadAssetBundleInternal(assetBundleName2, isUnloadingDependency: true, force: false))
			{
				UnloadDependencies(assetBundleName2);
			}
		}
		m_Dependencies.Remove(assetBundleName);
	}

	protected static bool UnloadAssetBundleInternal(string assetBundleName, bool isUnloadingDependency, bool force)
	{
		AssetBundleData value = null;
		if (m_AssetBundles.TryGetValue(assetBundleName, out value))
		{
			if (isUnloadingDependency)
			{
				value.m_InternalReferencedCount--;
			}
			if (force || (--value.m_ReferencedCount == 0 && !value.m_IsLoading))
			{
				value.OnUnload();
				m_AssetBundles.Remove(assetBundleName);
				return true;
			}
			return false;
		}
		return false;
	}

	public static void UnloadCyclicAssetBundleReferences()
	{
		bool flag = false;
		m_DependenciesToProcess.Clear();
		foreach (KeyValuePair<string, AssetBundleData> assetBundle in m_AssetBundles)
		{
			if (assetBundle.Value.m_IsLoading)
			{
				LogError("Bundle " + assetBundle.Key + " is still loading, cannot process cyclic dependencies safely.");
				flag = true;
			}
			assetBundle.Value.m_KeepLoaded = assetBundle.Value.m_ReferencedCount > assetBundle.Value.m_InternalReferencedCount;
			if (assetBundle.Value.m_KeepLoaded)
			{
				m_DependenciesToProcess.Enqueue(assetBundle.Key);
			}
		}
		if (flag)
		{
			m_DependenciesToProcess.Clear();
			return;
		}
		while (m_DependenciesToProcess.Count > 0)
		{
			string key = m_DependenciesToProcess.Dequeue();
			if (!m_Dependencies.TryGetValue(key, out var value))
			{
				continue;
			}
			for (int i = 0; i < value.Length; i++)
			{
				if (m_AssetBundles.TryGetValue(value[i], out var value2) && !value2.m_KeepLoaded)
				{
					value2.m_KeepLoaded = true;
					m_DependenciesToProcess.Enqueue(value[i]);
				}
			}
		}
		foreach (KeyValuePair<string, AssetBundleData> assetBundle2 in m_AssetBundles)
		{
			if (!assetBundle2.Value.m_KeepLoaded)
			{
				m_DependenciesToProcess.Enqueue(assetBundle2.Key);
			}
		}
		while (m_DependenciesToProcess.Count > 0)
		{
			string assetBundleName = m_DependenciesToProcess.Dequeue();
			UnloadAssetBundleInternal(assetBundleName, isUnloadingDependency: true, force: true);
			UnloadDependencies(assetBundleName);
		}
	}

	private void Update()
	{
		int num = 0;
		while (num < m_InProgressOperations.Count)
		{
			AssetBundleLoadOperation assetBundleLoadOperation = m_InProgressOperations[num];
			if (assetBundleLoadOperation.Update())
			{
				num++;
				continue;
			}
			m_InProgressOperations.RemoveAt(num);
			ProcessFinishedOperation(assetBundleLoadOperation);
		}
		lock (m_DeferredBundlesUnload)
		{
			if (m_DeferredBundlesUnload.Count > 0)
			{
				for (int i = 0; i < m_DeferredBundlesUnload.Count; i++)
				{
					UnloadAssetBundle(m_DeferredBundlesUnload[i]);
				}
				m_DeferredBundlesUnload.Clear();
			}
		}
	}

	private void ProcessFinishedOperation(AssetBundleLoadOperation operation)
	{
		if (operation is AssetBundleDownloadOperation { assetBundleName: var assetBundleName, assetBundle: var assetBundle } assetBundleDownloadOperation)
		{
			assetBundle.m_IsLoading = false;
			if (!string.IsNullOrEmpty(assetBundleDownloadOperation.error))
			{
				assetBundle.m_DownloadError = $"Failed downloading bundle '{assetBundleName}' from '{assetBundleDownloadOperation.GetSourceURL()}: {assetBundleDownloadOperation.error}'";
				UnloadDependencies(assetBundleName);
			}
			if (assetBundle.m_ReferencedCount <= 0)
			{
				UnloadAssetBundleInternal(assetBundleName, isUnloadingDependency: false, force: true);
				UnloadDependencies(assetBundleName);
			}
		}
	}

	public static AssetBundleLoadAssetOperation LoadAssetAsync(string assetBundleName, string assetName, Type type)
	{
		assetBundleName = RemapVariantName(assetBundleName);
		LoadAssetBundle(assetBundleName, isLoadingAssetBundleManifest: false);
		AssetBundleLoadAssetOperation value = null;
		if (m_CachedOperations != null && m_CachedOperations.TryGetValue(assetName, out value))
		{
			return value;
		}
		value = new AssetBundleLoadAssetOperationFull(assetBundleName, assetName, type);
		m_InProgressOperations.Add(value);
		if (m_CachedOperations != null)
		{
			CacheLoadOperation(assetBundleName, assetName, value);
		}
		return value;
	}

	public static AssetBundleLoadAllAssetOperation LoadAllAssetAsync(string assetBundleName, Type type)
	{
		assetBundleName = RemapVariantName(assetBundleName);
		LoadAssetBundle(assetBundleName, isLoadingAssetBundleManifest: false);
		AssetBundleLoadAllAssetOperation assetBundleLoadAllAssetOperation = null;
		assetBundleLoadAllAssetOperation = new AssetBundleLoadAllAssetOperationFull(assetBundleName, type);
		m_InProgressOperations.Add(assetBundleLoadAllAssetOperation);
		return assetBundleLoadAllAssetOperation;
	}

	public static AssetBundleLoadOperation LoadLevelAsync(string assetBundleName, string levelName, bool isAdditive)
	{
		assetBundleName = RemapVariantName(assetBundleName);
		LoadAssetBundle(assetBundleName, isLoadingAssetBundleManifest: false);
		AssetBundleLoadOperation assetBundleLoadOperation = null;
		assetBundleLoadOperation = new AssetBundleLoadLevelOperation(assetBundleName, levelName, isAdditive);
		m_InProgressOperations.Add(assetBundleLoadOperation);
		return assetBundleLoadOperation;
	}

	public static string[] GetAssetPathes(string assetBundleName)
	{
		assetBundleName = RemapVariantName(assetBundleName);
		AssetBundleData loadedAssetBundle = GetLoadedAssetBundle(assetBundleName, out var _);
		if (loadedAssetBundle == null)
		{
			LoadAssetBundle(assetBundleName, isLoadingAssetBundleManifest: false);
			return null;
		}
		return loadedAssetBundle.m_AssetBundle.GetAllAssetNames();
	}

	public static void BeginLoadingSequence()
	{
		if (m_LoadCache && m_CachedOperations == null)
		{
			m_CachedOperations = new Dictionary<string, AssetBundleLoadAssetOperation>(4096);
		}
	}

	public static void EndLoadingSequence()
	{
		m_CachedOperations = null;
	}

	protected static void CacheLoadOperation(string assetBundleName, string assetName, AssetBundleLoadAssetOperation operation)
	{
		m_CachedOperations[assetName] = operation;
	}

	protected static void UpdateCacheBeforeAssetReleased(string assetBundleName, string assetName)
	{
		if (m_CachedOperations != null && (!m_AssetBundles.TryGetValue(assetBundleName, out var value) || value.m_ReferencedCount <= 1))
		{
			m_CachedOperations.Remove(assetName);
		}
	}
}
