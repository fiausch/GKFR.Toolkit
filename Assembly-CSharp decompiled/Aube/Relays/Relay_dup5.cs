using System;

namespace Aube.Relays;

[Serializable]
public class Relay<T, U, V, W> : RelayBase<Action<T, U, V, W>>, IRelayLink<T, U, V, W>, IRelayLinkBase<Action<T, U, V, W>>
{
	public IRelayLink<T, U, V, W> Link => this;

	public Relay(int listenersCapacity = 1, int oneTimeListenersCapacity = 0)
		: base(listenersCapacity, oneTimeListenersCapacity)
	{
	}

	public void Dispatch(T t, U u, V v, W w)
	{
		StartDispatch(out var listenersCopy, out var totalCount);
		for (int num = totalCount - 1; num >= 0; num--)
		{
			listenersCopy[num](t, u, v, w);
		}
		EndDispatch(totalCount);
	}
}
