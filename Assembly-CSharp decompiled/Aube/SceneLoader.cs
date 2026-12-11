using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Aube;

[Serializable]
public class SceneLoader
{
	public enum Event
	{
		STARTED,
		UNLOAD,
		SCENE_LOADED,
		GAME_LOADED,
		LOADING_FINISHED,
		GAME_STARTED
	}

	public delegate bool EventDelegate(Event evt);

	public delegate void LoadingDelegate(Event evt);

	private HashSet<EventDelegate> m_controllers = new HashSet<EventDelegate>();

	private LoadingDelegate m_listeners;

	[SerializeField]
	private float m_minDuration = 1f;

	public GameMode.InitParam GameModeParam { get; private set; }

	public bool IsRunning { get; protected set; }

	public ISceneDesc LevelToLoad { get; private set; }

	public IEnumerator Load(ISceneDesc sceneDesc, GameMode.InitParam param)
	{
		_ = sceneDesc?.Name;
		if (sceneDesc.GameMode != null)
		{
			sceneDesc.GameMode.ToString();
		}
		EnableInputs(value: false);
		IsRunning = true;
		LevelToLoad = sceneDesc;
		GameModeParam = param;
		yield return WaitEvent(Event.STARTED);
		Singleton<GameManager>.Instance.GameMode?.StopGame();
		yield return sceneDesc.Loading.LoadSceneAsync((LoadSceneMode)0);
		float startTime = Time.realtimeSinceStartup;
		Singleton<GameManager>.Instance.Clear();
		PoolManager.Clear();
		yield return null;
		yield return WaitEvent(Event.UNLOAD);
		if (sceneDesc.GameMode.IsValid)
		{
			yield return sceneDesc.GameMode.LoadAsyncCoroutine();
			Singleton<GameManager>.Instance.GameMode = sceneDesc.GameMode.Resource;
			Singleton<GameManager>.Instance.GameMode.Param = GameModeParam;
			sceneDesc.GameMode.Unload();
			yield return Singleton<ResourceManager>.Instance.StartJob(Singleton<GameManager>.Instance.GameMode.OnLoadStarted(LevelToLoad, GameModeParam));
		}
		bool activeScene = true;
		int i = 0;
		while (i < sceneDesc.ScenesCount)
		{
			_ = Time.realtimeSinceStartup;
			yield return sceneDesc.GetScene(i).LoadSceneAsync((LoadSceneMode)1);
			if (activeScene)
			{
				SceneManager.SetActiveScene(SceneManager.GetSceneByName((string)sceneDesc.GetScene(i)));
				activeScene = false;
			}
			int num = i + 1;
			i = num;
		}
		yield return WaitEvent(Event.SCENE_LOADED);
		if (Object.op_Implicit((Object)(object)Singleton<GameManager>.Instance.GameMode))
		{
			yield return Singleton<ResourceManager>.Instance.StartJob(Singleton<GameManager>.Instance.GameMode.OnSceneLoaded(LevelToLoad, GameModeParam));
		}
		yield return (object)new WaitUntil((Func<bool>)(() => m_minDuration <= Time.realtimeSinceStartup - startTime));
		yield return WaitEvent(Event.GAME_LOADED);
		AsyncOperation unloadOp = SceneManager.UnloadSceneAsync((string)sceneDesc.Loading);
		yield return (object)new WaitUntil((Func<bool>)(() => unloadOp == null || unloadOp.isDone));
		EnableInputs(value: true);
		IsRunning = false;
		yield return WaitEvent(Event.LOADING_FINISHED);
		if (Object.op_Implicit((Object)(object)Singleton<GameManager>.Instance.GameMode))
		{
			Singleton<GameManager>.Instance.GameMode.StartGame(LevelToLoad, GameModeParam);
		}
		yield return WaitEvent(Event.GAME_STARTED);
		LevelToLoad = null;
		GameModeParam = null;
	}

	public void SetController(EventDelegate method, bool register)
	{
		if (register)
		{
			m_controllers.Add(method);
		}
		else
		{
			m_controllers.Remove(method);
		}
	}

	public void SetListener(LoadingDelegate method, bool register)
	{
		DelegateExtensions.Register(ref m_listeners, method, register);
	}

	private void EnableInputs(bool value)
	{
		Singleton<PlayerManager>.Instance.SetEnabled(value, this);
	}

	private bool MustWait(Event evt)
	{
		foreach (EventDelegate controller in m_controllers)
		{
			if (!controller(evt))
			{
				return true;
			}
		}
		return false;
	}

	private IEnumerator WaitEvent(Event evt)
	{
		yield return (object)new WaitUntil((Func<bool>)(() => !MustWait(evt)));
		m_listeners?.Invoke(evt);
	}
}
