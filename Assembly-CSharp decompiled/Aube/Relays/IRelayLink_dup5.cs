using System;

namespace Aube.Relays;

public interface IRelayLink<T, U, V, W> : IRelayLinkBase<Action<T, U, V, W>>
{
}
