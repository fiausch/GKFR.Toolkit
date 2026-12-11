namespace Aube.Threading;

public class NullDispatcher : DispatcherBase
{
	public static NullDispatcher Null = new NullDispatcher();

	internal override void AddTask(Task task)
	{
		task.DoInternal();
	}

	protected override void CheckAccessLimitation()
	{
	}
}
