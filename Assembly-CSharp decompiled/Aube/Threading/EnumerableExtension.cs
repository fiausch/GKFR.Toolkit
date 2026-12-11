using System;

namespace Aube.Threading;

public static class EnumerableExtension
{
	public static IReadList<Task> ParallelForEach<T>(this IReadList<T> that, Action<T> action)
	{
		return that.ParallelForEach(action, null);
	}

	public static IReadList<Task> ParallelForEach<T>(this IReadList<T> that, Action<T> action, TaskDistributor target)
	{
		return (IReadList<Task>)that.ParallelForEach((Func<T, Task.Unit>)((T element) =>
		{
			action(element);
			return default;
		}), target);
	}

	public static IReadList<Task<TResult>> ParallelForEach<TResult, T>(this IReadList<T> that, Func<T, TResult> action)
	{
		return that.ParallelForEach(action);
	}

	public static IReadList<Task<TResult>> ParallelForEach<TResult, T>(this IReadList<T> that, Func<T, TResult> action, TaskDistributor target)
	{
		AList<Task<TResult>> aList = new AList<Task<TResult>>();
		foreach (T item2 in that)
		{
			T tmp = item2;
			Task<TResult> item = Task.Create(() => action(tmp)).Run(target);
			aList.Add(item);
		}
		return aList;
	}

	public static IReadList<Task> SequentialForEach<T>(this IReadList<T> that, Action<T> action)
	{
		return that.SequentialForEach(action, null);
	}

	public static IReadList<Task> SequentialForEach<T>(this IReadList<T> that, Action<T> action, TaskDistributor target)
	{
		return (IReadList<Task>)that.SequentialForEach((Func<T, Task.Unit>)((T element) =>
		{
			action(element);
			return default;
		}), target);
	}

	public static IReadList<Task<TResult>> SequentialForEach<TResult, T>(this IReadList<T> that, Func<T, TResult> action)
	{
		return that.SequentialForEach(action);
	}

	public static IReadList<Task<TResult>> SequentialForEach<TResult, T>(this IReadList<T> that, Func<T, TResult> action, TaskDistributor target)
	{
		AList<Task<TResult>> aList = new AList<Task<TResult>>();
		Task task = null;
		foreach (T item in that)
		{
			T tmp = item;
			Task<TResult> task2 = Task.Create(() => action(tmp));
			if (task == null)
			{
				task2.Run(target);
			}
			else
			{
				task.WhenEnded(() =>
				{
					task2.Run(target);
				});
			}
			task = task2;
			aList.Add(task2);
		}
		return aList;
	}
}
