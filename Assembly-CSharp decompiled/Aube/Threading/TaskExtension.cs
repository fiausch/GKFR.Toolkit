using System;

namespace Aube.Threading;

public static class TaskExtension
{
	public static Task<T> As<T>(this Task that)
	{
		return (Task<T>)that;
	}

	public static Task Await(this Task that, Task taskToWaitFor)
	{
		taskToWaitFor.Then(that);
		return that;
	}

	public static Task Await(this Task that, Task taskToWaitFor, DispatcherBase target)
	{
		taskToWaitFor.Then(that, target);
		return that;
	}

	public static IReadList<Task> ContinueWhenAllEnded(this IReadList<Task> tasks, Action action)
	{
		return tasks.ContinueWhenAllEnded((IReadList<Task> t) =>
		{
			action();
		});
	}

	public static IReadList<Task> ContinueWhenAllEnded(this IReadList<Task> tasks, Action<IReadList<Task>> action)
	{
		int count = tasks.Count;
		if (count == 0)
		{
			action(new AList<Task>());
		}
		AList<Task> finishedTasks = new AList<Task>();
		object syncRoot = new object();
		foreach (Task task in tasks)
		{
			task.WhenEnded((Task t) =>
			{
				lock (syncRoot)
				{
					finishedTasks.Add(task);
					if (finishedTasks.Count == count)
					{
						action(finishedTasks);
					}
				}
			});
		}
		return tasks;
	}

	public static IReadList<Task> ContinueWhenAnyEnded(this IReadList<Task> tasks, Action action)
	{
		return tasks.ContinueWhenAnyEnded((Task t) =>
		{
			action();
		});
	}

	public static IReadList<Task> ContinueWhenAnyEnded(this IReadList<Task> tasks, Action<Task> action)
	{
		object syncRoot = new object();
		bool done = false;
		foreach (Task task in tasks)
		{
			task.WhenEnded((Task t) =>
			{
				lock (syncRoot)
				{
					if (!done)
					{
						done = true;
						action(t);
					}
				}
			});
		}
		return tasks;
	}

	public static Task OnResult(this Task task, Action<object> action)
	{
		return task.OnResult(action, null);
	}

	public static Task OnResult(this Task task, Action<object> action, DispatcherBase target)
	{
		return task.WhenSucceeded((Task t) =>
		{
			action(t.RawResult);
		}, target);
	}

	public static Task OnResult<T>(this Task task, Action<T> action)
	{
		return task.OnResult(action, null);
	}

	public static Task OnResult<T>(this Task task, Action<T> action, DispatcherBase target)
	{
		return task.WhenSucceeded((Task t) =>
		{
			action((T)t.RawResult);
		}, target);
	}

	public static Task<T> OnResult<T>(this Task<T> task, Action<T> action)
	{
		return task.OnResult(action, null);
	}

	public static Task<T> OnResult<T>(this Task<T> task, Action<T> action, DispatcherBase actionTarget)
	{
		return task.WhenSucceeded((Task<T> t) =>
		{
			action(t.Result);
		}, actionTarget);
	}

	public static IReadList<Task> Then(this IReadList<Task> that, Task followingTask, DispatcherBase target)
	{
		int remaining = that.Count;
		object syncRoot = new object();
		foreach (Task item in that)
		{
			item.WhenFailed(() =>
			{
				if (!followingTask.ShouldAbort)
				{
					followingTask.Abort();
				}
			});
			item.WhenSucceeded(() =>
			{
				if (followingTask.ShouldAbort)
				{
					return;
				}
				lock (syncRoot)
				{
					remaining--;
					if (remaining == 0)
					{
						if (target != null)
						{
							followingTask.Run(target);
						}
						else if (ThreadBase.CurrentThread is TaskWorker)
						{
							followingTask.Run(((TaskWorker)ThreadBase.CurrentThread).TaskDistributor);
						}
						else
						{
							followingTask.Run();
						}
					}
				}
			});
		}
		return that;
	}

	public static Task Then(this Task that, Task followingTask)
	{
		TaskDistributor target = null;
		if (ThreadBase.CurrentThread is TaskWorker)
		{
			target = ((TaskWorker)ThreadBase.CurrentThread).TaskDistributor;
		}
		return that.Then(followingTask, target);
	}

	public static Task Then(this Task that, Task followingTask, DispatcherBase target)
	{
		that.WhenFailed(() =>
		{
			followingTask.Abort();
		});
		that.WhenSucceeded(() =>
		{
			if (target != null)
			{
				followingTask.Run(target);
			}
			else if (ThreadBase.CurrentThread is TaskWorker)
			{
				followingTask.Run(((TaskWorker)ThreadBase.CurrentThread).TaskDistributor);
			}
			else
			{
				followingTask.Run();
			}
		});
		return that;
	}

	public static void WaitAll(this IReadList<Task> tasks)
	{
		foreach (Task task in tasks)
		{
			task.Wait();
		}
	}

	public static Task<T> WhenEnded<T>(this Task<T> task, Action action)
	{
		return task.WhenEnded((Task<T> t) =>
		{
			action();
		}, null);
	}

	public static Task<T> WhenEnded<T>(this Task<T> task, Action<Task<T>> action)
	{
		return task.WhenEnded(action, null);
	}

	public static Task<T> WhenEnded<T>(this Task<T> task, Action<Task<T>> action, DispatcherBase target)
	{
		task.TaskEnded += (Task t) =>
		{
			if (target == null)
			{
				action(task);
			}
			else
			{
				target.Dispatch(() =>
				{
					action(task);
				});
			}
		};
		return task;
	}

	public static Task WhenEnded(this Task task, Action action)
	{
		return task.WhenEnded((Task t) =>
		{
			action();
		});
	}

	public static Task WhenEnded(this Task task, Action<Task> action)
	{
		return task.WhenEnded((Task t) =>
		{
			action(t);
		}, null);
	}

	public static Task WhenEnded(this Task task, Action<Task> action, DispatcherBase target)
	{
		task.TaskEnded += (Task t) =>
		{
			if (target == null)
			{
				action(task);
			}
			else
			{
				target.Dispatch(() =>
				{
					action(task);
				});
			}
		};
		return task;
	}

	public static IReadList<Task> WhenFailed(this IReadList<Task> that, Action action, DispatcherBase target)
	{
		bool hasFailed = false;
		object syncRoot = new object();
		foreach (Task item in that)
		{
			item.WhenFailed(() =>
			{
				lock (syncRoot)
				{
					if (!hasFailed)
					{
						hasFailed = true;
						if (target == null)
						{
							action();
						}
						else
						{
							target.Dispatch(() =>
							{
								action();
							});
						}
					}
				}
			});
		}
		return that;
	}

	public static Task<T> WhenFailed<T>(this Task<T> task, Action action)
	{
		return task.WhenFailed((Task<T> t) =>
		{
			action();
		}, null);
	}

	public static Task<T> WhenFailed<T>(this Task<T> task, Action<Task<T>> action)
	{
		return task.WhenFailed(action, null);
	}

	public static Task<T> WhenFailed<T>(this Task<T> task, Action<Task<T>> action, DispatcherBase target)
	{
		return task.WhenEnded((Task<T> t) =>
		{
			if (t.IsFailed)
			{
				action(t);
			}
		}, target);
	}

	public static Task WhenFailed(this Task task, Action action)
	{
		return task.WhenEnded((Task t) =>
		{
			if (t.IsFailed)
			{
				action();
			}
		});
	}

	public static Task WhenFailed(this Task task, Action<Task> action)
	{
		return task.WhenEnded((Task t) =>
		{
			if (t.IsFailed)
			{
				action(t);
			}
		});
	}

	public static Task WhenFailed(this Task task, Action<Task> action, DispatcherBase target)
	{
		return task.WhenEnded((Task t) =>
		{
			if (t.IsFailed)
			{
				action(t);
			}
		}, target);
	}

	public static IReadList<Task> WhenSucceeded(this IReadList<Task> that, Action action, DispatcherBase target)
	{
		int remaining = that.Count;
		object syncRoot = new object();
		foreach (Task item in that)
		{
			item.WhenSucceeded(() =>
			{
				lock (syncRoot)
				{
					remaining--;
					if (remaining == 0)
					{
						if (target == null)
						{
							action();
						}
						else
						{
							target.Dispatch(() =>
							{
								action();
							});
						}
					}
				}
			});
		}
		return that;
	}

	public static Task<T> WhenSucceeded<T>(this Task<T> task, Action action)
	{
		return task.WhenSucceeded((Task<T> t) =>
		{
			action();
		}, null);
	}

	public static Task<T> WhenSucceeded<T>(this Task<T> task, Action<Task<T>> action)
	{
		return task.WhenSucceeded(action, null);
	}

	public static Task<T> WhenSucceeded<T>(this Task<T> task, Action<Task<T>> action, DispatcherBase target)
	{
		Action<Task<T>> perform = (Task<T> t) =>
		{
			if (target == null)
			{
				action(t);
			}
			else
			{
				target.Dispatch(() =>
				{
					if (t.IsSucceeded)
					{
						action(t);
					}
				});
			}
		};
		return task.WhenEnded((Task<T> t) =>
		{
			if (t.IsSucceeded)
			{
				perform(t);
			}
		}, null);
	}

	public static Task WhenSucceeded(this Task task, Action action)
	{
		return task.WhenEnded((Task t) =>
		{
			if (t.IsSucceeded)
			{
				action();
			}
		});
	}

	public static Task WhenSucceeded(this Task task, Action<Task> action)
	{
		return task.WhenEnded((Task t) =>
		{
			if (t.IsSucceeded)
			{
				action(t);
			}
		});
	}

	public static Task WhenSucceeded(this Task task, Action<Task> action, DispatcherBase actiontargetTarget)
	{
		Action<Task> perform = (Task t) =>
		{
			if (actiontargetTarget == null)
			{
				action(t);
			}
			else
			{
				actiontargetTarget.Dispatch(() =>
				{
					if (t.IsSucceeded)
					{
						action(t);
					}
				});
			}
		};
		return task.WhenEnded((Task t) =>
		{
			if (t.IsSucceeded)
			{
				perform(t);
			}
		}, null);
	}

	public static Task WithName(this Task task, string name)
	{
		task.Name = name;
		return task;
	}

	public static Task<T> WithName<T>(this Task<T> task, string name)
	{
		task.Name = name;
		return task;
	}
}
