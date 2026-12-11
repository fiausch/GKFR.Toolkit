using System;
using System.Collections;
using System.Runtime.InteropServices;
using System.Threading;
using UnityEngine;

namespace Aube.Threading;

public abstract class Task
{
	[StructLayout(LayoutKind.Sequential, Size = 1)]
	public struct Unit
	{
	}

	public string Name;

	public volatile int Priority;

	[ThreadStatic]
	private static Task current;

	private ManualResetEvent abortEvent = new ManualResetEvent(initialState: false);

	private bool disposed;

	private ManualResetEvent endedEvent = new ManualResetEvent(initialState: false);

	private ManualResetEvent endingEvent = new ManualResetEvent(initialState: false);

	private bool hasStarted;

	private bool m_hasEnded;

	private object m_syncRoot = new object();

	public static Task Current => current;

	public bool HasEnded
	{
		get
		{
			if (!m_hasEnded)
			{
				return endedEvent.InterWaitOne(0);
			}
			return true;
		}
	}

	public bool IsEnding => endingEvent.InterWaitOne(0);

	public bool IsFailed
	{
		get
		{
			if (endingEvent.InterWaitOne(0))
			{
				return abortEvent.InterWaitOne(0);
			}
			return false;
		}
	}

	public bool IsSucceeded
	{
		get
		{
			if (endingEvent.InterWaitOne(0))
			{
				return !abortEvent.InterWaitOne(0);
			}
			return false;
		}
	}

	public abstract object RawResult { get; }

	public bool ShouldAbort => abortEvent.InterWaitOne(0);

	public event TaskEndedEventHandler TaskEnded
	{
		add
		{
			lock (m_syncRoot)
			{
				if (endingEvent.InterWaitOne(0))
				{
					value(this);
				}
				else
				{
					m_taskEnded += value;
				}
			}
		}
		remove
		{
			lock (m_syncRoot)
			{
				m_taskEnded -= value;
			}
		}
	}

	private event TaskEndedEventHandler m_taskEnded;

	public Task()
	{
	}

	public static Task Create(Action<Task> action)
	{
		return new Task<Unit>(action);
	}

	public static Task Create(Action action)
	{
		return new Task<Unit>(action);
	}

	public static Task<T> Create<T>(Func<Task, T> func)
	{
		return new Task<T>(func);
	}

	public static Task<T> Create<T>(Func<T> func)
	{
		return new Task<T>(func);
	}

	public static Task Create(IEnumerator enumerator)
	{
		return new Task<IEnumerator>(enumerator);
	}

	public static Task<T> Create<T>(Type type, string methodName, params object[] args)
	{
		return new Task<T>(type, methodName, args);
	}

	public static Task<T> Create<T>(object that, string methodName, params object[] args)
	{
		return new Task<T>(that, methodName, args);
	}

	public void Abort()
	{
		abortEvent.Set();
		if (!hasStarted)
		{
			End();
		}
	}

	public void AbortWait()
	{
		Abort();
		if (hasStarted)
		{
			Wait();
		}
	}

	public void AbortWaitForSeconds(float seconds)
	{
		Abort();
		if (hasStarted)
		{
			WaitForSeconds(seconds);
		}
	}

	public void Dispose()
	{
		if (!disposed)
		{
			disposed = true;
			if (hasStarted)
			{
				Wait();
			}
			endingEvent.Close();
			endedEvent.Close();
			abortEvent.Close();
		}
	}

	public Task Run(DispatcherBase target)
	{
		if (target == null)
		{
			return Run();
		}
		target.Dispatch(this);
		return this;
	}

	public Task Run()
	{
		Run(Singleton<ThreadManager>.Instance.TaskDistributor);
		return this;
	}

	public void Wait()
	{
		if (!m_hasEnded)
		{
			Priority--;
			endedEvent.WaitOne();
		}
	}

	public abstract TResult Wait<TResult>();

	public void WaitForSeconds(float seconds)
	{
		if (!m_hasEnded)
		{
			Priority--;
			endedEvent.InterWaitOne(TimeSpan.FromSeconds(seconds));
		}
	}

	public abstract TResult WaitForSeconds<TResult>(float seconds);

	public abstract TResult WaitForSeconds<TResult>(float seconds, TResult defaultReturnValue);

	internal void DoInternal()
	{
		current = this;
		hasStarted = true;
		if (!ShouldAbort)
		{
			try
			{
				IEnumerator enumerator = Do();
				if (enumerator == null)
				{
					End();
					return;
				}
				RunEnumerator(enumerator);
			}
			catch (Exception ex)
			{
				Abort();
				if (string.IsNullOrEmpty(Name))
				{
					Debug.LogError((object)("Error while processing task:\n" + ex.ToString()));
				}
				else
				{
					Debug.LogError((object)("Error while processing task '" + Name + "':\n" + ex.ToString()));
				}
			}
		}
		End();
	}

	protected abstract IEnumerator Do();

	~Task()
	{
		Dispose();
	}

	private void End()
	{
		lock (m_syncRoot)
		{
			endingEvent.Set();
			if (m_taskEnded != null)
			{
				m_taskEnded(this);
			}
			endedEvent.Set();
			if (current == this)
			{
				current = null;
			}
			m_hasEnded = true;
		}
	}

	private void RunEnumerator(IEnumerator enumerator)
	{
		ThreadBase currentThread = ThreadBase.CurrentThread;
		do
		{
			if (enumerator.Current is Task)
			{
				Task taskBase = (Task)enumerator.Current;
				currentThread.DispatchAndWait(taskBase);
			}
			else
			{
				if (!(enumerator.Current is SwitchTo))
				{
					continue;
				}
				SwitchTo switchTo = (SwitchTo)enumerator.Current;
				if (switchTo.Target == SwitchTo.TargetType.Main && currentThread != null)
				{
					Task taskBase2 = Create(() =>
					{
						if (enumerator.MoveNext() && !ShouldAbort)
						{
							RunEnumerator(enumerator);
						}
					});
					currentThread.DispatchAndWait(taskBase2);
				}
				else if (switchTo.Target == SwitchTo.TargetType.Thread && currentThread == null)
				{
					break;
				}
			}
		}
		while (enumerator.MoveNext() && !ShouldAbort);
	}
}
