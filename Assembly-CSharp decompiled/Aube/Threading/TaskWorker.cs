using System.Collections;
using System.Threading;

namespace Aube.Threading;

internal sealed class TaskWorker : ThreadBase
{
	public Dispatcher Dispatcher;

	public bool IsWorking => Dispatcher.IsWorking;

	public TaskDistributor TaskDistributor { get; private set; }

	public TaskWorker(string name, TaskDistributor taskDistributor)
		: base(name, autoStartThread: false)
	{
		TaskDistributor = taskDistributor;
		Dispatcher = new Dispatcher(setThreadDefaults: false);
	}

	public override void Dispose()
	{
		base.Dispose();
		if (Dispatcher != null)
		{
			Dispatcher.Dispose();
		}
		Dispatcher = null;
	}

	protected override IEnumerator Do()
	{
		while (!m_exitEvent.InterWaitOne(0))
		{
			if (Dispatcher.ProcessNextTask())
			{
				continue;
			}
			TaskDistributor.FillTasks(Dispatcher);
			if (Dispatcher.TaskCount == 0)
			{
				if (WaitHandle.WaitAny(new WaitHandle[2] { m_exitEvent, TaskDistributor.NewDataWaitHandle }) == 0)
				{
					return null;
				}
				TaskDistributor.FillTasks(Dispatcher);
			}
		}
		return null;
	}
}
