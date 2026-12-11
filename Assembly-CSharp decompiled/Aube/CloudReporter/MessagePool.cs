using System.Collections.Concurrent;

namespace Aube.CloudReporter;

public class MessagePool
{
	private ConcurrentStack<Message> m_pool = new ConcurrentStack<Message>();

	public MessagePool(int maxMessageSize, int messageCount)
	{
		for (int i = 0; i < messageCount; i++)
		{
			m_pool.Push(new Message(maxMessageSize));
		}
	}

	public Message FetchNewMessage(string id)
	{
		if (m_pool.TryPop(out var result))
		{
			result.ResetContent(id);
			return result;
		}
		return null;
	}

	public void RecycleMessage(Message m)
	{
		m_pool.Push(m);
	}
}
