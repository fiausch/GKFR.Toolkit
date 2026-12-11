using System;

namespace Aube.Relays;

[Serializable]
public class Relay<T, U, V> : RelayBase<Action<T, U, V>>, IRelayLink<T, U, V>, IRelayLinkBase<Action<T, U, V>>
{
	public IRelayLink<T, U, V> Link => this;

	public Relay(int listenersCapacity = 1, int oneTimeListenersCapacity = 0)
		: base(listenersCapacity, oneTimeListenersCapacity)
	{
	}

	public void Dispatch(T t, U u, V v)
	{
		StartDispatch(out var listenersCopy, out var totalCount);
		for (int num = totalCount - 1; num >= 0; num--)
		{
			listenersCopy[num](t, u, v);
		}
		EndDispatch(totalCount);
	}
}
