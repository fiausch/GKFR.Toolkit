using UnityEngine;

namespace Aube;

public class GameManager : Singleton<GameManager>
{
	private GameMode m_gameMode;

	private CustomUpdateManager m_customUpdateManager = new CustomUpdateManager();

	[SerializeField]
	private SceneLoader m_loading = new SceneLoader();

	private TimeManager m_time;

	[SerializeField]
	private SceneDesc m_startScene;

	public GameMode GameMode
	{
		get
		{
			return m_gameMode;
		}
		set
		{
			if ((Object)(object)m_gameMode != (Object)(object)value)
			{
				Singleton<ResourceManager>.Instance.ReleaseInstance<GameMode>(m_gameMode, ResourceManager.ReleaseOption.DESTROY);
				m_gameMode = (((Object)(object)value != (Object)null) ? Singleton<ResourceManager>.Instance.AcquireInstance<GameMode>(value, ((Component)this).transform, true, true) : null);
			}
		}
	}

	public bool IsLoading => m_loading.IsRunning;

	public ISceneDesc CurrentLevel => m_loading.LevelToLoad;

	public TimeManager Time => m_time;

	public CustomUpdateManager CustomUpdateManager => m_customUpdateManager;

	public ISceneDesc StartScene => m_startScene;

	public T GetGameMode<T>() where T : GameMode
	{
		return GameMode as T;
	}

	public void LoadLevel(ISceneDesc scene, GameMode.InitParam param = null)
	{
		if (scene == null)
		{
			Log.Error("no start scene found", (Object)(object)this);
		}
		else
		{
			((MonoBehaviour)this).StartCoroutine(m_loading.Load(scene, param));
		}
	}

	public void SetLoadingController(SceneLoader.EventDelegate method, bool register)
	{
		m_loading.SetController(method, register);
	}

	public void SetLoadingListener(SceneLoader.LoadingDelegate method, bool register)
	{
		m_loading.SetListener(method, register);
	}

	public void Clear()
	{
		GameMode = null;
		m_time.Reset();
	}

	protected override void Awake()
	{
		base.Awake();
		m_time = new TimeManager();
	}

	protected virtual void Update()
	{
		m_customUpdateManager.CallCustomUpdates(CustomUpdateManager.UpdateMode.DEFAULT);
	}

	protected virtual void FixedUpdate()
	{
		m_customUpdateManager.CallCustomUpdates(CustomUpdateManager.UpdateMode.FIXED);
	}

	protected virtual void LateUpdate()
	{
		m_customUpdateManager.CallCustomUpdates(CustomUpdateManager.UpdateMode.LATE);
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		Clear();
	}
}
