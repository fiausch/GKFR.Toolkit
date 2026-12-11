using System;
using System.Collections.Generic;
using Aube.Relays;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ValueSelector : Selectable
{
	private static readonly Color ACTIVE_COLOR = new Color(1f, 1f, 1f, 1f);

	private static readonly Color INACTIVE_COLOR = new Color(1f, 1f, 1f, 0.3f);

	[Header("Value selector")]
	[SerializeField]
	[Tooltip("WARNING: only activate this boolean, if this value selector is used with secondary move")]
	protected bool m_useSecondaryMove;

	[SerializeField]
	protected bool m_autoUpdateLabel = true;

	[SerializeField]
	protected TextMeshProUGUI m_valueLabel;

	[SerializeField]
	protected Animator m_anim;

	[Header("Arrows (optional)")]
	[SerializeField]
	protected Image m_leftArrow;

	[SerializeField]
	protected Image m_rightArrow;

	protected int m_playerId = -1;

	protected int m_currentValue;

	protected List<string> m_valueTexts;

	protected Relay<int> m_valueChangedRelay = new Relay<int>();

	private bool m_frozen;

	public int Value
	{
		get
		{
			return m_currentValue;
		}
		set
		{
			m_currentValue = value;
			((TMP_Text)m_valueLabel).text = m_valueTexts[m_currentValue];
		}
	}

	public void Init(int playerId, List<string> valueTexts)
	{
		m_playerId = playerId;
		m_valueTexts = valueTexts;
		if (Value >= valueTexts.Count)
		{
			Value = 0;
		}
	}

	public void Enter()
	{
		if (m_useSecondaryMove)
		{
			GkInputModule instance = GkInputModule.Instance;
			instance.SecondaryMove = (GkInputModule.MoveEvent)Delegate.Combine(instance.SecondaryMove, new GkInputModule.MoveEvent(OnSecondaryMove));
		}
	}

	public void Exit()
	{
		if (m_useSecondaryMove)
		{
			GkInputModule instance = GkInputModule.Instance;
			instance.SecondaryMove = (GkInputModule.MoveEvent)Delegate.Remove(instance.SecondaryMove, new GkInputModule.MoveEvent(OnSecondaryMove));
		}
	}

	public override void OnSelect(BaseEventData eventData)
	{
		((Selectable)this).OnSelect(eventData);
		UpdateArrowsColors();
	}

	public override void OnDeselect(BaseEventData eventData)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		((Selectable)this).OnDeselect(eventData);
		if ((Object)(object)m_leftArrow != (Object)null)
		{
			((Graphic)m_leftArrow).color = INACTIVE_COLOR;
		}
		if ((Object)(object)m_rightArrow != (Object)null)
		{
			((Graphic)m_rightArrow).color = INACTIVE_COLOR;
		}
	}

	public override void OnMove(AxisEventData eventData)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Invalid comparison between Unknown and I4
		if (m_frozen)
		{
			return;
		}
		MoveDirection moveDir = eventData.moveDir;
		if ((int)moveDir != 0)
		{
			if ((int)moveDir == 2)
			{
				OnMoveRight();
			}
		}
		else
		{
			OnMoveLeft();
		}
	}

	public void RegisterOnValueChanged(Action<int> callback, bool state)
	{
		m_valueChangedRelay.RegisterListener(callback, state);
	}

	public void SetFrozenStatus(bool b)
	{
		m_frozen = b;
	}

	protected void OnSecondaryMove(int playerId, AxisEventData eventData)
	{
		if (playerId == m_playerId)
		{
			((Selectable)this).OnMove(eventData);
		}
	}

	protected void OnMoveLeft()
	{
		if (Value > 0)
		{
			Value--;
			UpdateArrowsColors();
			Animator anim = m_anim;
			if (anim != null)
			{
				anim.SetTrigger("BounceEffect");
			}
			m_valueChangedRelay.Dispatch(m_currentValue);
		}
	}

	protected void OnMoveRight()
	{
		if (Value < m_valueTexts.Count - 1)
		{
			Value++;
			UpdateArrowsColors();
			Animator anim = m_anim;
			if (anim != null)
			{
				anim.SetTrigger("BounceEffect");
			}
			m_valueChangedRelay.Dispatch(Value);
		}
	}

	protected void UpdateArrowsColors()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)m_leftArrow != (Object)null)
		{
			((Graphic)m_leftArrow).color = ((Value == 0) ? INACTIVE_COLOR : ACTIVE_COLOR);
		}
		if ((Object)(object)m_rightArrow != (Object)null)
		{
			((Graphic)m_rightArrow).color = ((Value == m_valueTexts.Count - 1) ? INACTIVE_COLOR : ACTIVE_COLOR);
		}
	}

	static ValueSelector()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
	}
}
