using System;
using System.Collections.Generic;
using System.Threading;

namespace Aube.Threading;

public class Dispatcher : DispatcherBase
{
	[ThreadStatic]
	internal static Dispatcher currentDispatcher;

	protected static Dispatcher mainDispatcher;

	[ThreadStatic]
	private static Task currentTask;

	public static Dispatcher Current
	{
		get
		{
			if (currentDispatcher == null)
			{
				throw new InvalidOperationException("No Dispatcher found for the current thread, please create a new Dispatcher instance before calling this property.");
			}
			return currentDispatcher;
		}
		set
		{
			if (currentDispatcher != null)
			{
				currentDispatcher.Dispose();
			}
			currentDispatcher = value;
		}
	}

	public static Dispatcher CurrentNoThrow => currentDispatcher;

	public static Task CurrentTask
	{
		get
		{
			if (currentTask == null)
			{
				throw new InvalidOperationException("No task is currently running.");
			}
			return currentTask;
		}
	}

	public static Dispatcher Main
	{
		get
		{
			if (mainDispatcher == null)
			{
				throw new InvalidOperationException("No Dispatcher found for the main thread, please create a new Dispatcher instance before calling this property.");
			}
			return mainDispatcher;
		}
	}

	public static Dispatcher MainNoThrow => mainDispatcher;

	public Dispatcher()
		: this(setThreadDefaults: true)
	{
	}

	public Dispatcher(bool setThreadDefaults)
	{
		if (setThreadDefaults)
		{
			if (currentDispatcher != null)
			{
				throw new InvalidOperationException("Only one Dispatcher instance allowed per thread.");
			}
			currentDispatcher = this;
			if (mainDispatcher == null)
			{
				mainDispatcher = this;
			}
		}
	}

	public static Action CreateSafeAction<T>(Action action)
	{
		return () =>
		{
			try
			{
				action();
			}
			catch
			{
				CurrentTask.Abort();
			}
		};
	}

	public static Func<T> CreateSafeFunction<T>(Func<T> function)
	{
		return () =>
		{
			try
			{
				return function();
			}
			catch
			{
				CurrentTask.Abort();
				return default;
			}
		};
	}

	public override void Dispose()
	{
		while (true)
		{
			lock (m_taskListSyncRoot)
			{
				if (m_taskList.Count != 0)
				{
					currentTask = m_taskList.Dequeue();
					goto IL_003c;
				}
			}
			break;
			IL_003c:
			currentTask.Dispose();
		}
		m_dataEvent.Close();
		m_dataEvent = null;
		if (currentDispatcher == this)
		{
			currentDispatcher = null;
		}
		if (mainDispatcher == this)
		{
			mainDispatcher = null;
		}
	}

	public bool ProcessNextTask()
	{
		Task task;
		lock (m_taskListSyncRoot)
		{
			if (m_taskList.Count == 0)
			{
				return false;
			}
			task = m_taskList.Dequeue();
		}
		ProcessSingleTask(task);
		if (TaskCount == 0 && m_dataEvent != null)
		{
			m_dataEvent.Reset();
		}
		return true;
	}

	public bool ProcessNextTask(WaitHandle exitHandle)
	{
		if (WaitHandle.WaitAny(new WaitHandle[2] { exitHandle, m_dataEvent }) == 0)
		{
			return false;
		}
		Task task;
		lock (m_taskListSyncRoot)
		{
			if (m_taskList.Count == 0)
			{
				return false;
			}
			task = m_taskList.Dequeue();
		}
		ProcessSingleTask(task);
		if (TaskCount == 0 && m_dataEvent != null)
		{
			m_dataEvent.Reset();
		}
		return true;
	}

	public void ProcessTasks()
	{
		if (m_dataEvent.InterWaitOne(0))
		{
			ProcessTasksInternal();
		}
	}

	public bool ProcessTasks(WaitHandle exitHandle)
	{
		if (WaitHandle.WaitAny(new WaitHandle[2] { exitHandle, m_dataEvent }) == 0)
		{
			return false;
		}
		ProcessTasksInternal();
		return true;
	}

	internal void RunTask(Task task)
	{
		Task task2 = currentTask;
		currentTask = task;
		currentTask.DoInternal();
		currentTask = task2;
	}

	protected override void CheckAccessLimitation()
	{
		if (AllowAccessLimitationChecks && currentDispatcher == this)
		{
			throw new InvalidOperationException("Dispatching a Task with the Dispatcher associated to the current thread is prohibited. You can run these Tasks without the need of a Dispatcher.");
		}
	}

	private void ProcessSingleTask(Task task)
	{
		RunTask(task);
		if (TaskSortingSystem == TaskSortingSystem.ReorderWhenExecuted)
		{
			lock (m_taskListSyncRoot)
			{
				ReorderTasks();
			}
		}
	}

	private void ProcessTasksInternal()
	{
		List<Task> list;
		lock (m_taskListSyncRoot)
		{
			list = new List<Task>(m_taskList);
			m_taskList.Clear();
		}
		while (list.Count != 0)
		{
			Task task = list[0];
			list.RemoveAt(0);
			ProcessSingleTask(task);
		}
		if (TaskCount == 0 && m_dataEvent != null)
		{
			m_dataEvent.Reset();
		}
	}
}
