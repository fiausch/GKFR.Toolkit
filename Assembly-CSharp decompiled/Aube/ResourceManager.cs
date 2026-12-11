using System;
using System.Collections;
using System.Collections.Generic;
using AssetBundles;
using UnityEngine;

namespace Aube;

public class ResourceManager : Singleton<ResourceManager>
{
	public enum ReleaseOption
	{
		KEEP,
		DESTROY
	}

	public delegate void PoolDelegate(GameObject prefab);

	public class LoadContext : PoolManager.IObject
	{
		private HashSet<ResourceCoroutine> m_coroutines = new HashSet<ResourceCoroutine>();

		public bool IsLoading
		{
			get
			{
				if (Singleton<ResourceManager>.IsInstanced)
				{
					foreach (ResourceCoroutine coroutine in Singleton<ResourceManager>.Instance.m_coroutines)
					{
						if (!m_coroutines.Contains(coroutine))
						{
							return true;
						}
					}
				}
				return false;
			}
		}

		public static LoadContext Create()
		{
			LoadContext loadContext = PoolManager.Acquire<LoadContext>();
			if (Singleton<ResourceManager>.IsInstanced)
			{
				foreach (ResourceCoroutine coroutine in Singleton<ResourceManager>.Instance.m_coroutines)
				{
					loadContext.m_coroutines.Add(coroutine);
				}
			}
			return loadContext;
		}

		public static void Release(ref LoadContext instance)
		{
			PoolManager.Release(ref instance);
		}

		public void Reset()
		{
			m_coroutines.Clear();
		}

		public void IgnoreCoroutine(Coroutine coroutine)
		{
			foreach (ResourceCoroutine coroutine2 in Singleton<ResourceManager>.Instance.m_coroutines)
			{
				if (coroutine == coroutine2.Coroutine)
				{
					m_coroutines.Add(coroutine2);
					break;
				}
			}
		}
	}

	private class PoolData
	{
		private Transform m_container;

		private AHashSet<GameObject> m_pool = new AHashSet<GameObject>();

		private AHashSet<GameObject> m_used = new AHashSet<GameObject>();

		private Transform m_parent;

		private GameObject m_prefab;

		public PoolData(Transform parent, GameObject prefab)
		{
			m_parent = parent;
			m_prefab = prefab;
		}

		public GameObject AcquireInstance(bool create, Transform parent, bool activate)
		{
			if (create && m_pool.Count <= 0)
			{
				CreateInstance();
				return AcquireInstance(create: false, parent, activate);
			}
			GameObject val = m_pool.Peek();
			if ((Object)(object)val != (Object)null)
			{
				m_pool.Remove(val);
				m_used.Add(val);
				val.SetActive(activate);
				SetParent(val, parent);
			}
			else
			{
				Log.Warning($"{typeof(ResourceManager).Name}: instance not found for '{((Object)m_prefab).name}'", (Object)(object)m_container);
			}
			return val;
		}

		public void Destroy()
		{
			DestroyContainer();
			HashSet<GameObject>.Enumerator enumerator = m_used.GetEnumerator();
			while (enumerator.MoveNext())
			{
				GameObject current = enumerator.Current;
				if ((Object)(object)current != (Object)null && ((Object)(object)current.transform.parent == (Object)null || (Object)(object)current.GetComponentInParent<ResourceManager>() != (Object)null))
				{
					Log.Warning($"{typeof(ResourceManager).Name}: instance '{((Object)current).name}' was not released", (Object)(object)m_container);
					ReleaseInstance(current, ReleaseOption.DESTROY);
					enumerator = m_used.GetEnumerator();
				}
			}
			m_pool = null;
			m_used = null;
		}

		public IEnumerator IncreaseSize(int size, PoolDelegate callback)
		{
			while (m_pool.Count < size)
			{
				GameObject instance = CreateInstance();
				ReleaseInstance(instance, ReleaseOption.KEEP);
				while (GameNeedsUpdate)
				{
					yield return null;
				}
			}
			callback?.Invoke(m_prefab);
		}

		public bool ReleaseInstance(GameObject instance, ReleaseOption option)
		{
			if (m_used.Remove(instance))
			{
				switch (option)
				{
				case ReleaseOption.DESTROY:
					Object.Destroy((Object)(object)instance);
					break;
				case ReleaseOption.KEEP:
					CreateContainer();
					m_pool.Add(instance);
					instance.SetActive(false);
					SetParent(instance, m_container);
					break;
				}
				return true;
			}
			return false;
		}

		private void CreateContainer()
		{
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			if ((Object)(object)m_container == (Object)null)
			{
				m_container = new GameObject(((Object)m_prefab).name).transform;
				((Component)m_container).transform.SetParent(m_parent);
				((Component)m_container).gameObject.SetActive(false);
			}
		}

		private GameObject CreateInstance()
		{
			GameObject val = Object.Instantiate<GameObject>(m_prefab, Singleton<ResourceManager>.Instance.m_containers.transform);
			val.SetActive(false);
			m_pool.Add(val);
			return val;
		}

		private void DestroyContainer()
		{
			if ((Object)(object)m_container != (Object)null)
			{
				Object.Destroy((Object)(object)((Component)m_container).gameObject);
				m_container = null;
			}
		}

		private void SetParent(GameObject instance, Transform parent)
		{
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			instance.transform.SetParent(parent);
			instance.transform.localPosition = m_prefab.transform.localPosition;
			instance.transform.localRotation = m_prefab.transform.localRotation;
			instance.transform.localScale = m_prefab.transform.localScale;
		}
	}

	private HashSet<ResourceCoroutine> m_coroutines = new HashSet<ResourceCoroutine>();

	private Dictionary<GameObject, PoolData> m_pools = new Dictionary<GameObject, PoolData>();

	private HashSet<GameObject> m_objectsBeingDestroyed = new HashSet<GameObject>();

	private const float DEFAULT_MAX_DELTA_TIME = 1f / 15f;

	private static float s_maxGameDeltaTime = 1f / 15f;

	[SerializeField]
	private bool m_useAssetBundles = true;

	[SerializeField]
	private float m_maxGameDeltaTime = 1f / 15f;

	[NonSerialized]
	private GameObject m_containers;

	public static bool GameNeedsUpdate
	{
		get
		{
			if (s_maxGameDeltaTime > 0f)
			{
				return Time.realtimeSinceStartup - Time.unscaledTime >= s_maxGameDeltaTime;
			}
			return false;
		}
	}

	public bool IsRunning => m_coroutines.Count > 0;

	public bool IsInitialized { get; private set; }

	public GameObject AcquireInstance(GameObject prefab, Transform parent, bool create = true, bool activate = true)
	{
		return FindPool(prefab, create)?.AcquireInstance(create, ((Object)(object)parent != (Object)null) ? parent : ((Component)this).transform, activate);
	}

	public T AcquireInstance<T>(GameObject prefab, Transform parent, bool create = true, bool activate = true) where T : Component
	{
		if ((Object)(object)(((Object)(object)prefab != (Object)null) ? prefab.GetComponent<T>() : default(T)) == (Object)null)
		{
			Log.Error(string.Format("{0}: no component '{1}' found in prefab '{2}'", typeof(ResourceManager).Name, typeof(T).Name, ((Object)(object)prefab != (Object)null) ? ((Object)prefab).name : "null"), (Object)(object)this);
			return default;
		}
		return AcquireInstance(prefab.GetComponent<T>(), parent, create, activate);
	}

	public T AcquireInstance<T>(T prefab, Transform parent, bool create = true, bool activate = true) where T : Component
	{
		if ((Object)(object)prefab == (Object)null)
		{
			Log.Error($"{typeof(ResourceManager).Name}: invalid prefab", (Object)(object)this);
			return default;
		}
		GameObject val = AcquireInstance(((Component)prefab).gameObject, parent, create, activate);
		T val2 = (((Object)(object)val != (Object)null) ? val.GetComponent<T>() : default(T));
		if ((Object)(object)val != (Object)null && (Object)(object)val2 == (Object)null)
		{
			Log.Error($"{typeof(ResourceManager).Name}: no behaviour '{typeof(T).Name}' found in '{((Object)val).name}'", (Object)(object)this);
			ReleaseInstance(val, create ? ReleaseOption.DESTROY : ReleaseOption.KEEP);
		}
		return val2;
	}

	public GameObject AcquireInstance(GameObject prefab, Transform parent, Vector3 position, Quaternion rotation, bool create = true, bool activate = true)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		GameObject val = AcquireInstance(prefab, parent, create, activate: false);
		if ((Object)(object)val != (Object)null)
		{
			val.transform.position = position;
			val.transform.rotation = rotation;
			if (activate)
			{
				val.SetActive(activate);
			}
		}
		return val;
	}

	public T AcquireInstance<T>(GameObject prefab, Transform parent, Vector3 position, Quaternion rotation, bool create = true, bool activate = true) where T : Component
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		T val = AcquireInstance<T>(prefab, parent, create, activate);
		if ((Object)(object)val != (Object)null)
		{
			((Component)val).transform.position = position;
			((Component)val).transform.rotation = rotation;
			if (activate)
			{
				((Component)val).gameObject.SetActive(activate);
			}
		}
		return val;
	}

	public void Clear()
	{
		foreach (PoolData value in m_pools.Values)
		{
			value.Destroy();
		}
		m_pools.Clear();
	}

	public static void OnAssetBundleLog(ConsoleCommand.Parameters parameters)
	{
		UpdateAssetBundleLog();
	}

	public IEnumerator Initialize()
	{
		if (!IsInitialized)
		{
			UpdateAssetBundleLog();
			AssetBundleManager.SetSourceAssetBundleDirectory("/" + Utility.GetPlatformName());
			AssetBundleLoadManifestOperation operation = AssetBundleManager.Initialize();
			yield return (object)new WaitUntil((Func<bool>)(() => operation == null || (operation.IsDone() && !operation.Update())));
			IsInitialized = true;
		}
	}

	public IEnumerator Load(GameObject prefab, int poolSize, PoolDelegate callback = null)
	{
		PoolData poolData = FindPool(prefab, create: true);
		yield return StartJob(poolData.IncreaseSize(poolSize, callback));
	}

	public IEnumerator Load(Component component, int poolSize, PoolDelegate callback = null)
	{
		PoolData poolData = FindPool(component.gameObject, create: true);
		yield return StartJob(poolData.IncreaseSize(poolSize, callback));
	}

	public void ReleaseInstance(GameObject instance, ReleaseOption option = ReleaseOption.KEEP)
	{
		if ((Object)(object)instance == (Object)null)
		{
			return;
		}
		foreach (PoolData value in m_pools.Values)
		{
			if (value.ReleaseInstance(instance, option))
			{
				if (option == ReleaseOption.DESTROY)
				{
					m_objectsBeingDestroyed.Add(instance);
				}
				return;
			}
		}
		Object.Destroy((Object)(object)instance);
	}

	public void ReleaseInstance<T>(T instance, ReleaseOption option = ReleaseOption.KEEP) where T : Component
	{
		if ((Object)(object)instance != (Object)null)
		{
			ReleaseInstance(((Component)instance).gameObject, option);
		}
	}

	public bool IsJobRunning(Coroutine coroutine)
	{
		return FindJob(coroutine) != null;
	}

	public Coroutine StartJob(IEnumerator routine, Action onFinishCallback = null)
	{
		return new ResourceCoroutine(routine, onFinishCallback).Start();
	}

	public void StopJob(Coroutine coroutine)
	{
		FindJob(coroutine)?.Stop();
	}

	public void RegisterCoroutine(ResourceCoroutine coroutine, bool register)
	{
		if (coroutine != null)
		{
			if (register)
			{
				m_coroutines.Add(coroutine);
			}
			else
			{
				m_coroutines.Remove(coroutine);
			}
		}
	}

	protected static void UpdateAssetBundleLog()
	{
		AssetBundleManager.logMode = ((!GamePreferences.LogAssetBundle.Value) ? AssetBundleManager.LogMode.JustErrors : AssetBundleManager.LogMode.All);
	}

	protected ResourceCoroutine FindJob(Coroutine coroutine)
	{
		foreach (ResourceCoroutine coroutine2 in m_coroutines)
		{
			if (coroutine2.Coroutine == coroutine)
			{
				return coroutine2;
			}
		}
		return null;
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		if (Singleton<GameManager>.IsInstanced)
		{
			OnGameManagerInstanced(instanced: false);
		}
		Singleton<GameManager>.InstantiateRelay.RemoveListener(OnGameManagerInstanced);
	}

	protected override void Awake()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected Obj, but got Unknown
		base.Awake();
		m_containers = new GameObject("Pool");
		m_containers.SetActive(false);
		m_containers.transform.SetParent(((Component)this).transform);
		if (m_useAssetBundles)
		{
			Singleton<ResourceManager>.Instance.StartJob(Singleton<ResourceManager>.Instance.Initialize());
		}
		if (Singleton<GameManager>.IsInstanced)
		{
			OnGameManagerInstanced(instanced: true);
		}
		Singleton<GameManager>.InstantiateRelay.AddListener(OnGameManagerInstanced);
	}

	protected void Start()
	{
		s_maxGameDeltaTime = m_maxGameDeltaTime;
	}

	protected void OnGameManagerInstanced(bool instanced)
	{
		Singleton<GameManager>.Instance.SetLoadingListener(OnLoading, instanced);
		Singleton<GameManager>.Instance.SetLoadingController(OnLoadingCheck, instanced);
	}

	private PoolData FindPool(GameObject prefab, bool create)
	{
		PoolData value = null;
		if (!m_pools.TryGetValue(prefab, out value) & create)
		{
			value = new PoolData(m_containers.transform, prefab);
			m_pools.Add(prefab, value);
		}
		return value;
	}

	private void OnLoading(SceneLoader.Event evt)
	{
		if (evt == SceneLoader.Event.UNLOAD)
		{
			Clear();
			Resources.UnloadUnusedAssets();
			GC.Collect();
		}
	}

	private bool OnLoadingCheck(SceneLoader.Event evt)
	{
		return evt switch
		{
			SceneLoader.Event.UNLOAD => AreAllObjectsDestroyed(), 
			SceneLoader.Event.SCENE_LOADED => !IsRunning, 
			SceneLoader.Event.GAME_LOADED => !IsRunning, 
			_ => true, 
		};
	}

	private bool AreAllObjectsDestroyed()
	{
		HashSet<GameObject>.Enumerator enumerator = m_objectsBeingDestroyed.GetEnumerator();
		while (enumerator.MoveNext())
		{
			if ((Object)(object)enumerator.Current == (Object)null)
			{
				m_objectsBeingDestroyed.Remove(enumerator.Current);
				enumerator = m_objectsBeingDestroyed.GetEnumerator();
			}
		}
		return m_objectsBeingDestroyed.Count == 0;
	}
}
