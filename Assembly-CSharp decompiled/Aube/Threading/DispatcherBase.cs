using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace Aube.Threading;

public abstract class DispatcherBase : IDisposable
{
	public bool AllowAccessLimitationChecks;

	public TaskSortingSystem TaskSortingSystem;

	protected ManualResetEvent m_dataEvent = new ManualResetEvent(initialState: false);

	protected Queue<Task> m_delayedTaskList = new Queue<Task>();

	protected int m_lockCount;

	protected Queue<Task> m_taskList = new Queue<Task>();

	protected object m_taskListSyncRoot = new object();

	public bool IsWorking => m_dataEvent.InterWaitOne(0);

	public virtual int TaskCount
	{
		get
		{
			lock (m_taskListSyncRoot)
			{
				return m_taskList.Count;
			}
		}
	}

	public DispatcherBase()
	{
	}

	public Task<T> Dispatch<T>(Func<T> function)
	{
		CheckAccessLimitation();
		Task<T> task = new Task<T>(function);
		AddTask(task);
		return task;
	}

	public Task Dispatch(Action action)
	{
		CheckAccessLimitation();
		Task task = Task.Create(action);
		AddTask(task);
		return task;
	}

	public Task Dispatch(Task task)
	{
		CheckAccessLimitation();
		AddTask(task);
		return task;
	}

	public virtual void Dispose()
	{
		while (true)
		{
			Task task;
			lock (m_taskListSyncRoot)
			{
				if (m_taskList.Count != 0)
				{
					task = m_taskList.Dequeue();
					goto IL_0038;
				}
			}
			break;
			IL_0038:
			task.Dispose();
		}
		m_dataEvent.Close();
		m_dataEvent = null;
	}

	public void Lock()
	{
		lock (m_taskListSyncRoot)
		{
			m_lockCount++;
		}
	}

	public void Unlock()
	{
		lock (m_taskListSyncRoot)
		{
			m_lockCount--;
			if (m_lockCount == 0 && m_delayedTaskList.Count > 0)
			{
				while (m_delayedTaskList.Count > 0)
				{
					m_taskList.Enqueue(m_delayedTaskList.Dequeue());
				}
				if (TaskSortingSystem == TaskSortingSystem.ReorderWhenAdded || TaskSortingSystem == TaskSortingSystem.ReorderWhenExecuted)
				{
					ReorderTasks();
				}
				TasksAdded();
			}
		}
	}

	internal virtual void AddTask(Task task)
	{
		lock (m_taskListSyncRoot)
		{
			if (m_lockCount > 0)
			{
				m_delayedTaskList.Enqueue(task);
				return;
			}
			m_taskList.Enqueue(task);
			if (TaskSortingSystem == TaskSortingSystem.ReorderWhenAdded || TaskSortingSystem == TaskSortingSystem.ReorderWhenExecuted)
			{
				ReorderTasks();
			}
		}
		TasksAdded();
	}

	internal void AddTasks(IReadList<Task> tasks)
	{
		lock (m_taskListSyncRoot)
		{
			if (m_lockCount > 0)
			{
				{
					foreach (Task task in tasks)
					{
						m_delayedTaskList.Enqueue(task);
					}
					return;
				}
			}
			foreach (Task task2 in tasks)
			{
				m_taskList.Enqueue(task2);
			}
			if (TaskSortingSystem == TaskSortingSystem.ReorderWhenAdded || TaskSortingSystem == TaskSortingSystem.ReorderWhenExecuted)
			{
				ReorderTasks();
			}
		}
		TasksAdded();
	}

	internal IReadList<Task> IsolateTasks(int count)
	{
		AList<Task> aList = new AList<Task>();
		if (count == 0)
		{
			count = m_taskList.Count;
		}
		lock (m_taskListSyncRoot)
		{
			for (int i = 0; i < count && i < m_taskList.Count; i++)
			{
				aList.Add(m_taskList.Dequeue());
			}
			if (TaskCount == 0 && m_dataEvent != null)
			{
				m_dataEvent.Reset();
			}
		}
		return aList;
	}

	internal IReadList<Task> SplitTasks(int divisor)
	{
		if (divisor == 0)
		{
			divisor = 2;
		}
		int count = TaskCount / divisor;
		return IsolateTasks(count);
	}

	internal virtual void TasksAdded()
	{
		m_dataEvent.Set();
	}

	protected abstract void CheckAccessLimitation();

	protected void ReorderTasks()
	{
		m_taskList = new Queue<Task>(m_taskList.OrderBy((Task t) => t.Priority));
	}
}
