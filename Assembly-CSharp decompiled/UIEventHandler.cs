using System;
using Aube.Relays;
using UnityEngine;
using UnityEngine.EventSystems;

public class UIEventHandler : MonoBehaviour, ISelectHandler, IEventSystemHandler, IDeselectHandler, ISubmitHandler, ICancelHandler
{
	private Relay m_onSelectRelay = new Relay();

	private Relay m_onDeselectRelay = new Relay();

	private Relay m_onSubmitRelay = new Relay();

	private Relay m_onCancelRelay = new Relay();

	public void RegisterOnSelect(Action callback, bool register)
	{
		m_onSelectRelay.RegisterListener(callback, register);
	}

	public void RegisterOnDeselect(Action callback, bool register)
	{
		m_onDeselectRelay.RegisterListener(callback, register);
	}

	public void RegisterOnSubmit(Action callback, bool register)
	{
		m_onSubmitRelay.RegisterListener(callback, register);
	}

	public void RegisterOnCancel(Action callback, bool register)
	{
		m_onCancelRelay.RegisterListener(callback, register);
	}

	public void OnSelect(BaseEventData eventData)
	{
		m_onSelectRelay.Dispatch();
	}

	public void OnDeselect(BaseEventData eventData)
	{
		m_onDeselectRelay.Dispatch();
	}

	public void OnSubmit(BaseEventData eventData)
	{
		m_onSubmitRelay.Dispatch();
	}

	public void OnCancel(BaseEventData eventData)
	{
		m_onCancelRelay.Dispatch();
	}
}
