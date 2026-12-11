namespace Aube.Relays;

public interface IRelayLinkBase<TDelegate> where TDelegate : class
{
	int ListenerCount { get; }

	int OneTimeListenerCount { get; }

	bool Contains(TDelegate listener);

	bool AddListener(TDelegate listener, bool allowDuplicates = false);

	IRelayBinding BindListener(TDelegate listener, bool allowDuplicates = false);

	bool AddOnce(TDelegate listener, bool allowDuplicates = false);

	bool RegisterListener(TDelegate listener, bool register, bool allowDuplicates = false);

	bool RemoveListener(TDelegate listener);

	bool RemoveOnce(TDelegate listener);

	void RemoveAll(bool removePersistentListeners = true, bool removeOneTimeListeners = true);
}
