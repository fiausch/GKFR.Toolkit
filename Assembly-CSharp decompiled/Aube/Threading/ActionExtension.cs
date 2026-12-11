using System;

namespace Aube.Threading;

public static class ActionExtension
{
	public static Task AsTask(this Action that)
	{
		return Task.Create(that);
	}

	public static Task<T> AsTask<T>(this Func<T> that)
	{
		return new Task<T>(that);
	}

	public static Task RunAsync(this Action that)
	{
		return that.RunAsync(Singleton<ThreadManager>.Instance.TaskDistributor);
	}

	public static Task RunAsync(this Action that, TaskDistributor target)
	{
		return target.Dispatch(that);
	}

	public static Task<T> RunAsync<T>(this Func<T> that)
	{
		return that.RunAsync(Singleton<ThreadManager>.Instance.TaskDistributor);
	}

	public static Task<T> RunAsync<T>(this Func<T> that, TaskDistributor target)
	{
		return target.Dispatch(that);
	}
}
