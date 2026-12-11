using System.Collections.Concurrent;

namespace Aube.CloudReporter;

public class MessageQueue
{
	private ConcurrentQueue<Message> m_messages = new ConcurrentQueue<Message>();

	public void EnqueueMessage(Message m)
	{
		m_messages.Enqueue(m);
	}

	public Message TryDequeueMessage()
	{
		if (m_messages.TryDequeue(out var result))
		{
			return result;
		}
		return null;
	}
}
