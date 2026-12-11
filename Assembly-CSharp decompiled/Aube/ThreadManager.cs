using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using Aube.Threading;
using UnityEngine;

namespace Aube;

public class ThreadManager : Singleton<ThreadManager>
{
	private Dispatcher m_dispatcher;

	private Thread m_mainThread;

	private List<ThreadBase> m_registeredThreads = new List<ThreadBase>();

	private TaskDistributor m_taskDistributor;

	public static bool IsInMainThread
	{
		get
		{
			if (Singleton<ThreadManager>.IsInstanced && Singleton<ThreadManager>.Instance.m_mainThread != null)
			{
				return Singleton<ThreadManager>.Instance.m_mainThread == Thread.CurrentThread;
			}
			return true;
		}
	}

	public Dispatcher Dispatcher => m_dispatcher;

	public TaskDistributor TaskDistributor => m_taskDistributor;

	public ActionThread CreateThread(Action<ActionThread> action, bool autoStartThread)
	{
		ActionThread actionThread = new ActionThread((ActionThread currentThread) =>
		{
			try
			{
				action(currentThread);
			}
			catch (Exception ex)
			{
				Debug.LogError((object)ex);
			}
		}, autoStartThread);
		Singleton<ThreadManager>.Instance.RegisterThread(actionThread);
		return actionThread;
	}

	public ActionThread CreateThread(Action<ActionThread> action)
	{
		return CreateThread(action, autoStartThread: true);
	}

	public ActionThread CreateThread(Action action, bool autoStartThread)
	{
		return CreateThread((ActionThread thread) =>
		{
			action();
		}, autoStartThread);
	}

	public ActionThread CreateThread(Action action)
	{
		return CreateThread((ActionThread thread) =>
		{
			action();
		}, autoStartThread: true);
	}

	public ThreadBase CreateThread(Func<ThreadBase, IEnumerator> action, bool autoStartThread)
	{
		EnumeratableActionThread enumeratableActionThread = new EnumeratableActionThread(action, autoStartThread);
		Singleton<ThreadManager>.Instance.RegisterThread(enumeratableActionThread);
		return enumeratableActionThread;
	}

	public ThreadBase CreateThread(Func<ThreadBase, IEnumerator> action)
	{
		return CreateThread(action, autoStartThread: true);
	}

	public ThreadBase CreateThread(Func<IEnumerator> action, bool autoStartThread)
	{
		Func<ThreadBase, IEnumerator> action2 = (ThreadBase thread) => action();
		return CreateThread(action2, autoStartThread);
	}

	public ThreadBase CreateThread(Func<IEnumerator> action)
	{
		Func<ThreadBase, IEnumerator> action2 = (ThreadBase thread) => action();
		return CreateThread(action2, autoStartThread: true);
	}

	protected override void Awake()
	{
		base.Awake();
		if ((Object)(object)Singleton<ThreadManager>.Instance == (Object)(object)this)
		{
			m_mainThread = Thread.CurrentThread;
			m_dispatcher = new Dispatcher();
			m_taskDistributor = new TaskDistributor("TaskDistributor");
			((Behaviour)this).enabled = true;
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		foreach (ThreadBase registeredThread in m_registeredThreads)
		{
			registeredThread.Dispose();
		}
		if (m_dispatcher != null)
		{
			m_dispatcher.Dispose();
			m_dispatcher = null;
		}
		if (m_taskDistributor != null)
		{
			m_taskDistributor.Dispose();
			m_taskDistributor = null;
		}
	}

	protected void Update()
	{
		if (m_dispatcher != null)
		{
			m_dispatcher.ProcessTasks();
		}
		for (int i = 0; i < m_registeredThreads.Count; i++)
		{
			if (!m_registeredThreads[i].IsAlive)
			{
				m_registeredThreads[i].Dispose();
				m_registeredThreads.RemoveAt(i--);
			}
		}
	}

	private void RegisterThread(ThreadBase thread)
	{
		if (!m_registeredThreads.Contains(thread))
		{
			m_registeredThreads.Add(thread);
		}
	}
}
