using System;

namespace Aube.Relays;

public interface IRelayLink<T, U> : IRelayLinkBase<Action<T, U>>
{
}
