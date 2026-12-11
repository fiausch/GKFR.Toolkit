namespace Aube.Relays;

public interface IRelayBinding
{
	bool Enabled { get; }

	bool AllowDuplicates { get; set; }

	int ListenerCount { get; }

	bool Enable(bool enable);
}
