using System;
using System.Linq;
using System.Threading;

namespace Aube.Threading;

public class TaskDistributor : DispatcherBase
{
	public int MaxAdditionalWorkerThreads;

	private static TaskDistributor m_mainTaskDistributor;

	private bool m_isDisposed;

	private string m_name;

	private ThreadPriority m_priority = ThreadPriority.BelowNormal;

	private TaskWorker[] m_workerThreads;

	public static TaskDistributor Main
	{
		get
		{
			if (m_mainTaskDistributor == null)
			{
				throw new InvalidOperationException("No default TaskDistributor found, please create a new TaskDistributor instance before calling this property.");
			}
			return m_mainTaskDistributor;
		}
	}

	public static TaskDistributor MainNoThrow => m_mainTaskDistributor;

	public ThreadPriority Priority
	{
		get
		{
			return m_priority;
		}
		set
		{
			m_priority = value;
			TaskWorker[] workerThreads = m_workerThreads;
			for (int i = 0; i < workerThreads.Length; i++)
			{
				workerThreads[i].Priority = value;
			}
		}
	}

	public override int TaskCount
	{
		get
		{
			int num = base.TaskCount;
			lock (m_workerThreads)
			{
				for (int i = 0; i < m_workerThreads.Length; i++)
				{
					num += m_workerThreads[i].Dispatcher.TaskCount;
				}
				return num;
			}
		}
	}

	internal WaitHandle NewDataWaitHandle => m_dataEvent;

	public TaskDistributor(string name)
		: this(name, 0)
	{
	}

	public TaskDistributor(string name, int workerThreadCount)
		: this(name, workerThreadCount, autoStart: true)
	{
	}

	public TaskDistributor(string name, int workerThreadCount, bool autoStart)
	{
		m_name = name;
		if (workerThreadCount <= 0)
		{
			workerThreadCount = ThreadBase.AvailableProcessors * 2;
		}
		m_workerThreads = new TaskWorker[workerThreadCount];
		lock (m_workerThreads)
		{
			for (int i = 0; i < workerThreadCount; i++)
			{
				m_workerThreads[i] = new TaskWorker(name, this);
			}
		}
		if (m_mainTaskDistributor == null)
		{
			m_mainTaskDistributor = this;
		}
		if (autoStart)
		{
			Start();
		}
	}

	public override void Dispose()
	{
		if (m_isDisposed)
		{
			return;
		}
		while (true)
		{
			Task task;
			lock (m_taskListSyncRoot)
			{
				if (m_taskList.Count != 0)
				{
					task = m_taskList.Dequeue();
					goto IL_0041;
				}
			}
			break;
			IL_0041:
			task.Dispose();
		}
		lock (m_workerThreads)
		{
			for (int i = 0; i < m_workerThreads.Length; i++)
			{
				m_workerThreads[i].Dispose();
			}
			m_workerThreads = new TaskWorker[0];
		}
		m_dataEvent.Close();
		m_dataEvent = null;
		if (m_mainTaskDistributor == this)
		{
			m_mainTaskDistributor = null;
		}
		m_isDisposed = true;
	}

	public void SpawnAdditionalWorkerThread()
	{
		lock (m_workerThreads)
		{
			Array.Resize(ref m_workerThreads, m_workerThreads.Length + 1);
			m_workerThreads[m_workerThreads.Length - 1] = new TaskWorker(m_name, this);
			m_workerThreads[m_workerThreads.Length - 1].Priority = m_priority;
			m_workerThreads[m_workerThreads.Length - 1].Start();
		}
	}

	public void Start()
	{
		lock (m_workerThreads)
		{
			for (int i = 0; i < m_workerThreads.Length; i++)
			{
				if (!m_workerThreads[i].IsAlive)
				{
					m_workerThreads[i].Start();
				}
			}
		}
	}

	internal void FillTasks(Dispatcher target)
	{
		target.AddTasks(IsolateTasks(1));
	}

	internal override void TasksAdded()
	{
		if (MaxAdditionalWorkerThreads > 0 && (m_workerThreads.All((TaskWorker worker) => worker.Dispatcher.TaskCount > 0 || worker.IsWorking) || m_taskList.Count > m_workerThreads.Length))
		{
			Interlocked.Decrement(ref MaxAdditionalWorkerThreads);
			SpawnAdditionalWorkerThread();
		}
		base.TasksAdded();
	}

	protected override void CheckAccessLimitation()
	{
		if (MaxAdditionalWorkerThreads > 0 || !AllowAccessLimitationChecks || ThreadBase.CurrentThread == null || !(ThreadBase.CurrentThread is TaskWorker) || ((TaskWorker)ThreadBase.CurrentThread).TaskDistributor != this)
		{
			return;
		}
		throw new InvalidOperationException("Access to TaskDistributor prohibited when called from inside a TaskDistributor thread. Dont dispatch new Tasks through the same TaskDistributor. If you want to distribute new tasks create a new TaskDistributor and use the new created instance. Remember to dispose the new instance to prevent thread spamming.");
	}
}
