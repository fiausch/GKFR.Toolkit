using System;

namespace Aube;

public static class DelegateExtensions
{
	public static T Register<T>(ref T target, Delegate method, bool register, bool checkDuplicate = true) where T : class
	{
		Delegate source = target as Delegate;
		source = Delegate.RemoveAll(source, method);
		if (register)
		{
			source = Delegate.Combine(source, method);
		}
		target = source as T;
		return target;
	}
}
