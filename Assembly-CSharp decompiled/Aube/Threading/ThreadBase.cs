using System;
using System.Collections;
using System.Threading;
using UnityEngine;

namespace Aube.Threading;

public abstract class ThreadBase : IDisposable
{
	protected ManualResetEvent m_exitEvent = new ManualResetEvent(initialState: false);

	protected Dispatcher m_targetDispatcher;

	protected Thread m_thread;

	[ThreadStatic]
	private static ThreadBase currentThread;

	private ThreadPriority priority = ThreadPriority.BelowNormal;

	private string threadName;

	public static int AvailableProcessors => SystemInfo.processorCount;

	public static ThreadBase CurrentThread => currentThread;

	public bool IsAlive
	{
		get
		{
			if (m_thread != null)
			{
				return m_thread.IsAlive;
			}
			return false;
		}
	}

	public ThreadPriority Priority
	{
		get
		{
			return priority;
		}
		set
		{
			priority = value;
			if (m_thread != null)
			{
				m_thread.Priority = priority;
			}
		}
	}

	public bool ShouldStop => m_exitEvent.InterWaitOne(0);

	public ThreadBase(string threadName)
		: this(threadName, autoStartThread: true)
	{
	}

	public ThreadBase(string threadName, bool autoStartThread)
		: this(threadName, Dispatcher.CurrentNoThrow, autoStartThread)
	{
	}

	public ThreadBase(string threadName, Dispatcher targetDispatcher)
		: this(threadName, targetDispatcher, autoStartThread: true)
	{
	}

	public ThreadBase(string threadName, Dispatcher targetDispatcher, bool autoStartThread)
	{
		this.threadName = threadName;
		m_targetDispatcher = targetDispatcher;
		if (autoStartThread)
		{
			Start();
		}
	}

	public void Abort()
	{
		Exit();
		if (m_thread != null)
		{
			m_thread.Join();
		}
	}

	public void AbortWaitForSeconds(float seconds)
	{
		Exit();
		if (m_thread != null)
		{
			m_thread.Join((int)(seconds * 1000f));
			if (m_thread.IsAlive)
			{
				m_thread.Abort();
			}
		}
	}

	public Task<T> Dispatch<T>(Func<T> function)
	{
		return m_targetDispatcher.Dispatch(function);
	}

	public Task Dispatch(Action action)
	{
		return m_targetDispatcher.Dispatch(action);
	}

	public Task Dispatch(Task taskBase)
	{
		return m_targetDispatcher.Dispatch(taskBase);
	}

	public T DispatchAndWait<T>(Func<T> function)
	{
		Task<T> task = Dispatch(function);
		task.Wait();
		return task.Result;
	}

	public T DispatchAndWait<T>(Func<T> function, float timeOutSeconds)
	{
		Task<T> task = Dispatch(function);
		task.WaitForSeconds(timeOutSeconds);
		return task.Result;
	}

	public void DispatchAndWait(Action action)
	{
		Dispatch(action).Wait();
	}

	public void DispatchAndWait(Action action, float timeOutSeconds)
	{
		Dispatch(action).WaitForSeconds(timeOutSeconds);
	}

	public void DispatchAndWait(Task taskBase)
	{
		Dispatch(taskBase).Wait();
	}

	public void DispatchAndWait(Task taskBase, float timeOutSeconds)
	{
		Dispatch(taskBase).WaitForSeconds(timeOutSeconds);
	}

	public virtual void Dispose()
	{
		AbortWaitForSeconds(1f);
	}

	public void Exit()
	{
		if (m_thread != null)
		{
			m_exitEvent.Set();
		}
	}

	public void Start()
	{
		if (m_thread != null)
		{
			Abort();
		}
		m_exitEvent.Reset();
		m_thread = new Thread(DoInternal);
		m_thread.Name = threadName;
		m_thread.Priority = priority;
		m_thread.Start();
	}

	protected abstract IEnumerator Do();

	protected void DoInternal()
	{
		currentThread = this;
		IEnumerator enumerator = Do();
		if (enumerator != null)
		{
			RunEnumerator(enumerator);
		}
	}

	private void RunEnumerator(IEnumerator enumerator)
	{
		do
		{
			if (enumerator.Current is Task)
			{
				Task taskBase = (Task)enumerator.Current;
				DispatchAndWait(taskBase);
			}
			else
			{
				if (!(enumerator.Current is SwitchTo))
				{
					continue;
				}
				SwitchTo switchTo = (SwitchTo)enumerator.Current;
				if (switchTo.Target == SwitchTo.TargetType.Main && CurrentThread != null)
				{
					Task taskBase2 = Task.Create(() =>
					{
						if (enumerator.MoveNext() && !ShouldStop)
						{
							RunEnumerator(enumerator);
						}
					});
					DispatchAndWait(taskBase2);
				}
				else if (switchTo.Target == SwitchTo.TargetType.Thread && CurrentThread == null)
				{
					break;
				}
			}
		}
		while (enumerator.MoveNext() && !ShouldStop);
	}
}
