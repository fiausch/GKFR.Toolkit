using System;
using Aube.Relays;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class GkEventSystem : EventSystem
{
	private BaseEventData m_defaultEventData;

	private int[] m_moveInputsLocked = new int[4];

	private int[] m_buttonsInputsLocked = new int[4];

	private static Relay m_selectButtonRelay = new Relay();

	public static GkEventSystem Current => (GkEventSystem)(object)EventSystem.current;

	public PlayerSelection[] Selections { get; } = new PlayerSelection[4];

	public void ChangeSelections(PlayerSelection[] sel)
	{
		for (int i = 0; i < sel.Length; i++)
		{
			if ((Object)(object)sel[i].tab != (Object)null && ((Component)sel[i].tab).gameObject.activeSelf && ((Selectable)sel[i].tab).interactable)
			{
				SelectTab(sel[i].tab, i);
			}
			if ((Object)(object)sel[i].button != (Object)null && ((Component)sel[i].button).gameObject.activeSelf && sel[i].button.interactable)
			{
				SelectButton(sel[i].button, i);
			}
		}
	}

	public void DeselectAll()
	{
		BaseEventData defaultEventData = GetDefaultEventData();
		for (int i = 0; i < Selections.Length; i++)
		{
			if ((Object)(object)Selections[i].tab != (Object)null)
			{
				Selections[i].tab.isOn = false;
				Selections[i].tab = null;
			}
			if ((Object)(object)Selections[i].button != (Object)null)
			{
				ExecuteEvents.Execute<IDeselectHandler>(((Component)Selections[i].button).gameObject, defaultEventData, ExecuteEvents.deselectHandler);
				Selections[i].button = null;
			}
		}
	}

	public void SelectButton(Selectable button, int playerId = 0)
	{
		if (!((Object)(object)button == (Object)null))
		{
			BaseEventData defaultEventData = GetDefaultEventData();
			if (Object.op_Implicit((Object)(object)Selections[playerId].button))
			{
				Deselect(Selections[playerId].button, defaultEventData);
			}
			Selections[playerId].button = button;
			Select(Selections[playerId].button, defaultEventData);
		}
	}

	public void SelectTab(Toggle tab, int playerId = 0)
	{
		if (!((Object)(object)tab == (Object)null))
		{
			if ((Object)(object)Selections[playerId].tab != (Object)null)
			{
				Selections[playerId].tab.isOn = false;
			}
			Selections[playerId].tab = tab;
			Selections[playerId].tab.isOn = true;
		}
	}

	public bool IsButtonInputLocked(int playerId)
	{
		return m_buttonsInputsLocked[playerId] > 0;
	}

	public bool IsMoveInputLocked(int playerId)
	{
		return m_moveInputsLocked[playerId] > 0;
	}

	public void LockButtonInput(int playerId, bool lockState)
	{
		m_buttonsInputsLocked[playerId] += (lockState ? 1 : (-1));
		if (m_buttonsInputsLocked[playerId] < 0)
		{
			m_buttonsInputsLocked[playerId] = 0;
		}
	}

	public void LockAllButtonInputs(bool lockState)
	{
		for (int i = 0; i < m_buttonsInputsLocked.Length; i++)
		{
			LockButtonInput(i, lockState);
		}
	}

	public void LockMoveInput(int playerId, bool lockState)
	{
		m_moveInputsLocked[playerId] += (lockState ? 1 : (-1));
		if (m_moveInputsLocked[playerId] < 0)
		{
			m_moveInputsLocked[playerId] = 0;
		}
	}

	public void LockAllMoveInputs(bool lockState)
	{
		for (int i = 0; i < m_moveInputsLocked.Length; i++)
		{
			LockMoveInput(i, lockState);
		}
	}

	public static void RegisterOnChangeSelection(Action callback, bool value)
	{
		m_selectButtonRelay.RegisterListener(callback, value);
	}

	protected override void Awake()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
		((UIBehaviour)this).Awake();
		m_defaultEventData = new BaseEventData((EventSystem)(object)this);
	}

	protected override void Start()
	{
		((UIBehaviour)this).Start();
		GkInputModule component = ((Component)this).GetComponent<GkInputModule>();
		component.SubmitAction = (GkInputModule.ActionEvent)Delegate.Combine(component.SubmitAction, new GkInputModule.ActionEvent(OnSubmitAction));
		component.CancelAction = (GkInputModule.ActionEvent)Delegate.Combine(component.CancelAction, new GkInputModule.ActionEvent(OnCancelAction));
		component.PrimaryMove = (GkInputModule.MoveEvent)Delegate.Combine(component.PrimaryMove, new GkInputModule.MoveEvent(OnPrimaryMove));
		component.SecondaryMove = (GkInputModule.MoveEvent)Delegate.Combine(component.SecondaryMove, new GkInputModule.MoveEvent(OnSecondaryMove));
	}

	private void OnSubmitAction(int playerId, BaseEventData eventData)
	{
		if (!((AbstractEventData)eventData).used && m_buttonsInputsLocked[playerId] <= 0)
		{
			Selectable button = Selections[playerId].button;
			if ((Object)(object)button != (Object)null && button.IsInteractable() && ((UIBehaviour)button).IsActive())
			{
				ExecuteEvents.Execute<ISubmitHandler>(((Component)button).gameObject, eventData, ExecuteEvents.submitHandler);
			}
		}
	}

	private void OnCancelAction(int playerId, BaseEventData eventData)
	{
		if (!((AbstractEventData)eventData).used && m_buttonsInputsLocked[playerId] <= 0)
		{
			Selectable button = Selections[playerId].button;
			if ((Object)(object)button != (Object)null && button.IsInteractable() && ((UIBehaviour)button).IsActive())
			{
				ExecuteEvents.Execute<ICancelHandler>(((Component)button).gameObject, eventData, ExecuteEvents.cancelHandler);
			}
		}
	}

	private void OnPrimaryMove(int playerId, AxisEventData axisEventData)
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		if (m_moveInputsLocked[playerId] > 0)
		{
			return;
		}
		Selectable button = Selections[playerId].button;
		if ((Object)(object)button == (Object)null || !((UIBehaviour)button).IsActive())
		{
			return;
		}
		Selectable val = button;
		BetterSlider betterSlider = button as BetterSlider;
		ValueSelector valueSelector = button as ValueSelector;
		int num;
		if (!((Object)(object)betterSlider != (Object)null))
		{
			num = (((Object)(object)valueSelector != (Object)null) ? 1 : 0);
			if (num == 0)
			{
				goto IL_0068;
			}
		}
		else
		{
			num = 1;
		}
		ExecuteEvents.Execute<IMoveHandler>(((Component)button).gameObject, (BaseEventData)(object)axisEventData, ExecuteEvents.moveHandler);
		goto IL_0068;
		IL_0068:
		BetterSlider.Axis moveDirectionAxis = GetMoveDirectionAxis(axisEventData.moveDir);
		bool flag = (Object)(object)betterSlider != (Object)null && moveDirectionAxis != betterSlider.CurrentAxis;
		bool flag2 = (Object)(object)valueSelector != (Object)null && moveDirectionAxis == BetterSlider.Axis.Vertical;
		if ((num == 0) | flag | flag2)
		{
			do
			{
				val = FindNextButton(axisEventData.moveDir, val);
			}
			while ((Object)(object)val != (Object)null && (!val.IsInteractable() || !((UIBehaviour)val).IsActive()));
			if ((Object)(object)val != (Object)null && val.IsInteractable() && ((UIBehaviour)val).IsActive())
			{
				Deselect(button, (BaseEventData)(object)axisEventData);
				Select(val, (BaseEventData)(object)axisEventData);
				Selections[playerId].button = val;
				m_selectButtonRelay.Dispatch();
			}
		}
	}

	private void OnSecondaryMove(int playerId, AxisEventData axisEventData)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Expected Obj, but got Unknown
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected Obj, but got Unknown
		if (m_moveInputsLocked[playerId] > 0)
		{
			return;
		}
		Toggle val = Selections[playerId].tab;
		if (!((Object)(object)val == (Object)null))
		{
			do
			{
				val = (((int)axisEventData.moveDir != 0) ? ((Toggle)((Selectable)val).FindSelectableOnRight()) : ((Toggle)((Selectable)val).FindSelectableOnLeft()));
			}
			while ((Object)(object)val != (Object)null && !((Selectable)val).IsInteractable());
			if ((Object)(object)val != (Object)null && ((Selectable)val).IsInteractable())
			{
				ExecuteEvents.Execute<ISubmitHandler>(((Component)val).gameObject, (BaseEventData)(object)axisEventData, ExecuteEvents.submitHandler);
				Selections[playerId].tab = val;
				m_selectButtonRelay.Dispatch();
			}
		}
	}

	private void Deselect(Selectable sel, BaseEventData eventData)
	{
		ExecuteEvents.Execute<IDeselectHandler>(((Component)sel).gameObject, eventData, ExecuteEvents.deselectHandler);
	}

	private void Select(Selectable sel, BaseEventData eventData)
	{
		ExecuteEvents.Execute<ISelectHandler>(((Component)sel).gameObject, eventData, ExecuteEvents.selectHandler);
	}

	private BetterSlider.Axis GetMoveDirectionAxis(MoveDirection direction)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Invalid comparison between Unknown and I4
		if ((int)direction == 0 || (int)direction == 2)
		{
			return BetterSlider.Axis.Horizontal;
		}
		return BetterSlider.Axis.Vertical;
	}

	private Selectable FindNextButton(MoveDirection moveDir, Selectable button)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected I4, but got Unknown
		return ((int)moveDir) switch
		{
			2 => button.FindSelectableOnRight(), 
			1 => button.FindSelectableOnUp(), 
			0 => button.FindSelectableOnLeft(), 
			3 => button.FindSelectableOnDown(), 
			_ => (Selectable)null, 
		};
	}

	private BaseEventData GetDefaultEventData()
	{
		((AbstractEventData)m_defaultEventData).Reset();
		return m_defaultEventData;
	}
}
