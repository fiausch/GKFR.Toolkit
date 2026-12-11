using System.Collections;

namespace Aube.Threading;

public static class EnumeratorExtension
{
	public static Task RunAsync(this IEnumerator that)
	{
		return that.RunAsync(Singleton<ThreadManager>.Instance.TaskDistributor);
	}

	public static Task RunAsync(this IEnumerator that, TaskDistributor target)
	{
		return target.Dispatch(Task.Create(that));
	}
}
