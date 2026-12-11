using System;

namespace Aube.Relays;

[Serializable]
public class Relay<T, U> : RelayBase<Action<T, U>>, IRelayLink<T, U>, IRelayLinkBase<Action<T, U>>
{
	public IRelayLink<T, U> Link => this;

	public Relay(int listenersCapacity = 1, int oneTimeListenersCapacity = 0)
		: base(listenersCapacity, oneTimeListenersCapacity)
	{
	}

	public void Dispatch(T t, U u)
	{
		StartDispatch(out var listenersCopy, out var totalCount);
		for (int num = totalCount - 1; num >= 0; num--)
		{
			listenersCopy[num](t, u);
		}
		EndDispatch(totalCount);
	}
}
