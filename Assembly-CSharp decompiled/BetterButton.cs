using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class BetterButton : Button
{
	[Serializable]
	public class ButtonSelectedEvent : UnityEvent
	{
	}

	[SerializeField]
	private ButtonSelectedEvent m_selectAction = new ButtonSelectedEvent();

	public ButtonSelectedEvent SelectAction
	{
		get
		{
			return m_selectAction;
		}
		set
		{
			m_selectAction = value;
		}
	}

	public override void OnSelect(BaseEventData eventData)
	{
		((Selectable)this).OnSelect(eventData);
		((UnityEvent)m_selectAction).Invoke();
	}

	protected BetterButton()
	{
	}
}
