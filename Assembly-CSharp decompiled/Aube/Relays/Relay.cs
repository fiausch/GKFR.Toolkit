using System;

namespace Aube.Relays;

[Serializable]
public class Relay : RelayBase<Action>, IRelayLink, IRelayLinkBase<Action>
{
	public IRelayLink Link => this;

	public Relay(int listenersCapacity = 1, int oneTimeListenersCapacity = 0)
		: base(listenersCapacity, oneTimeListenersCapacity)
	{
	}

	public void Dispatch()
	{
		StartDispatch(out var listenersCopy, out var totalCount);
		for (int num = totalCount - 1; num >= 0; num--)
		{
			listenersCopy[num]();
		}
		EndDispatch(totalCount);
	}
}
