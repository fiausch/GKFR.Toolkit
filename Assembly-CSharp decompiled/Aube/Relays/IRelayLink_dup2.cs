using System;

namespace Aube.Relays;

public interface IRelayLink<T> : IRelayLinkBase<Action<T>>
{
}
