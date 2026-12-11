namespace Aube;

public class HsmMessage : PoolManager.IObject
{
	public delegate void ResultDelegate(HsmMessage message, object receiver, bool processed);

	public enum MessageOptions
	{
		REQUIRE_RECEIVER,
		NO_NOT_REQUIRE_RECEIVER
	}

	protected MessageOptions m_options = MessageOptions.NO_NOT_REQUIRE_RECEIVER;

	protected ResultDelegate m_resultCallback;

	public MessageOptions Options
	{
		get
		{
			return m_options;
		}
		protected set
		{
			m_options = value;
		}
	}

	public HsmMessage()
		: this(MessageOptions.NO_NOT_REQUIRE_RECEIVER, null)
	{
	}

	public HsmMessage(MessageOptions options = MessageOptions.NO_NOT_REQUIRE_RECEIVER, ResultDelegate resultCallback = null)
	{
		Options = options;
		m_resultCallback = resultCallback;
	}

	public virtual string GetDescription()
	{
		return GetType().Name;
	}

	public virtual bool OnProcessed(object receiver, bool processed)
	{
		m_resultCallback?.Invoke(this, receiver, processed);
		if (!((m_resultCallback != null) | processed))
		{
			return Options != MessageOptions.REQUIRE_RECEIVER;
		}
		return true;
	}

	public virtual void Reset()
	{
		m_options = MessageOptions.NO_NOT_REQUIRE_RECEIVER;
		m_resultCallback = null;
	}
}
