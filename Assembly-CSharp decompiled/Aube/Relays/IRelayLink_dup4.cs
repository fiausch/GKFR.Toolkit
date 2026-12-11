using System;

namespace Aube.Relays;

public interface IRelayLink<T, U, V> : IRelayLinkBase<Action<T, U, V>>
{
}
