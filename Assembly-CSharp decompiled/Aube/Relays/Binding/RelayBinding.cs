using System;
using UnityEngine;

namespace Aube.Relays.Binding;

[Serializable]
public class RelayBinding<TDelegate> : IRelayBinding where TDelegate : class
{
	[SerializeField]
	protected IRelayLinkBase<TDelegate> m_relay;

	[SerializeField]
	protected TDelegate m_listener;

	[SerializeField]
	protected bool m_allowDuplicates;

	[SerializeField]
	protected bool m_enabled;

	public bool Enabled
	{
		get
		{
			return m_enabled;
		}
		private set
		{
			m_enabled = value;
		}
	}

	public bool AllowDuplicates
	{
		get
		{
			return m_allowDuplicates;
		}
		set
		{
			m_allowDuplicates = value;
		}
	}

	public int ListenerCount => m_relay.ListenerCount;

	public RelayBinding(IRelayLinkBase<TDelegate> relay, TDelegate listener, bool allowDuplicates, bool isListening)
		: this()
	{
		m_relay = relay;
		m_listener = listener;
		AllowDuplicates = allowDuplicates;
		Enabled = isListening;
	}

	public bool Enable(bool enable)
	{
		if (enable)
		{
			if (!Enabled && m_relay.AddListener(m_listener, AllowDuplicates))
			{
				Enabled = true;
				return true;
			}
		}
		else if (Enabled && m_relay.RemoveListener(m_listener))
		{
			Enabled = false;
			return true;
		}
		return false;
	}

	private RelayBinding()
	{
	}
}
