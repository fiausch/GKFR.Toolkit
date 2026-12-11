using System;

namespace Aube.Relays;

[Serializable]
public class Relay<T> : RelayBase<Action<T>>, IRelayLink<T>, IRelayLinkBase<Action<T>>
{
	public IRelayLink<T> Link => this;

	public Relay(int listenersCapacity = 1, int oneTimeListenersCapacity = 0)
		: base(listenersCapacity, oneTimeListenersCapacity)
	{
	}

	public void Dispatch(T t)
	{
		StartDispatch(out var listenersCopy, out var totalCount);
		for (int num = totalCount - 1; num >= 0; num--)
		{
			listenersCopy[num](t);
		}
		EndDispatch(totalCount);
	}
}
