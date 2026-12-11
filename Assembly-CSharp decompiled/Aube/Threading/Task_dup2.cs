using System;
using System.Collections;
using System.Reflection;

namespace Aube.Threading;

public class Task<T> : Task
{
	private Func<Task, T> function;

	private T result;

	public override object RawResult
	{
		get
		{
			if (!IsEnding)
			{
				Wait();
			}
			return result;
		}
	}

	public T Result
	{
		get
		{
			if (!IsEnding)
			{
				Wait();
			}
			return result;
		}
	}

	public Task(Func<Task, T> function)
	{
		this.function = function;
	}

	public Task(Func<T> function)
	{
		this.function = (Task t) => function();
	}

	public Task(Action<Task> action)
	{
		function = (Task t) =>
		{
			action(t);
			return default;
		};
	}

	public Task(Action action)
	{
		function = (Task t) =>
		{
			action();
			return default;
		};
	}

	public Task(IEnumerator enumerator)
	{
		function = (Task t) => (T)enumerator;
	}

	public Task(Type type, string methodName, params object[] args)
	{
		MethodInfo methodInfo = type.GetMethod(methodName, BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.InvokeMethod);
		if (methodInfo == null)
		{
			throw new ArgumentException("methodName", "Fitting method with the given name was not found.");
		}
		function = (Task t) => (T)methodInfo.Invoke(null, args);
	}

	public Task(object that, string methodName, params object[] args)
	{
		MethodInfo methodInfo = that.GetType().GetMethod(methodName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.InvokeMethod);
		if (methodInfo == null)
		{
			throw new ArgumentException("methodName", "Fitting method with the given name was not found.");
		}
		function = (Task t) => (T)methodInfo.Invoke(that, args);
	}

	public new Task<T> Run(DispatcherBase target)
	{
		base.Run(target);
		return this;
	}

	public new Task<T> Run()
	{
		base.Run();
		return this;
	}

	public override TResult Wait<TResult>()
	{
		Priority--;
		return (TResult)(object)Result;
	}

	public override TResult WaitForSeconds<TResult>(float seconds)
	{
		Priority--;
		return ((Task)this).WaitForSeconds(seconds, default(TResult));
	}

	public override TResult WaitForSeconds<TResult>(float seconds, TResult defaultReturnValue)
	{
		if (!HasEnded)
		{
			WaitForSeconds(seconds);
		}
		if (IsSucceeded)
		{
			return (TResult)(object)result;
		}
		return defaultReturnValue;
	}

	protected override IEnumerator Do()
	{
		result = function(this);
		if (result is IEnumerator)
		{
			return (IEnumerator)(object)result;
		}
		return null;
	}
}
