using System;
using System.Collections.Generic;
using Aube.AnimatorData;
using Aube.Relays;
using UnityEngine;

namespace Aube;

public class AnimatorHandle<FLOAT_PARAM, INTEGER_PARAM, BOOL_PARAM, TRIGGER_PARAM, STATE> : IAnimatorHandle where FLOAT_PARAM : FloatParam where INTEGER_PARAM : IntegerParam where BOOL_PARAM : BoolParam where TRIGGER_PARAM : TriggerParam where STATE : State
{
	private class StateInfo
	{
		public Relay<StateAnimEvent.Event, Animator, AnimatorStateInfo, int> EventRelay { get; set; } = new Relay<StateAnimEvent.Event, Animator, AnimatorStateInfo, int>();
	}

	private Animator m_animator;

	private Dictionary<int, StateInfo> m_states = new Dictionary<int, StateInfo>();

	private StateAnimEvent[] m_behaviours;

	public AnimEventHandler AnimEventHandler { get; private set; }

	public float Speed
	{
		get
		{
			if (!((Object)(object)m_animator != (Object)null))
			{
				return 0f;
			}
			return m_animator.speed;
		}
		set
		{
			if ((Object)(object)m_animator != (Object)null)
			{
				m_animator.speed = value;
			}
		}
	}

	public AnimatorUpdateMode UpdateType
	{
		get
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			if (!((Object)(object)m_animator != (Object)null))
			{
				return (AnimatorUpdateMode)0;
			}
			return m_animator.updateMode;
		}
		set
		{
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			if ((Object)(object)m_animator != (Object)null)
			{
				m_animator.updateMode = value;
			}
		}
	}

	public Animator Animator
	{
		get
		{
			return m_animator;
		}
		set
		{
			if ((Object)(object)m_animator != (Object)(object)value)
			{
				RegisterStateListener(register: false);
				m_animator = value;
				AnimEventHandler = null;
				if (!((Object)(object)value == (Object)null))
				{
					RegisterStateListener(register: true);
					AnimEventHandler = ((Component)m_animator).GetComponent<AnimEventHandler>() ?? ((Component)m_animator).gameObject.AddComponent<AnimEventHandler>();
				}
			}
		}
	}

	public AnimatorHandle(Animator animator = null)
	{
		foreach (AEnum.Info @enum in AEnum.GetEnums(typeof(STATE)))
		{
			State state = @enum.Enum as State;
			m_states.Add(state.NameHash, new StateInfo());
		}
		Animator = animator;
	}

	public void Release()
	{
		RegisterStateListener(register: false);
		foreach (StateInfo value in m_states.Values)
		{
			value.EventRelay.RemoveAll();
		}
	}

	public bool GetBool(BoolParam param)
	{
		if (!((Object)(object)m_animator != (Object)null))
		{
			return false;
		}
		return m_animator.GetBool(param.NameHash);
	}

	public float GetFloat(FloatParam param)
	{
		if (!((Object)(object)m_animator != (Object)null))
		{
			return 0f;
		}
		return m_animator.GetFloat(param.NameHash);
	}

	public int GetInteger(IntegerParam param)
	{
		if (!((Object)(object)m_animator != (Object)null))
		{
			return 0;
		}
		return m_animator.GetInteger(param.NameHash);
	}

	public bool IsPlaying(State state)
	{
		CheckBehaviours();
		int i = 0;
		for (int num = ((m_behaviours != null) ? m_behaviours.Length : 0); i < num; i++)
		{
			if (m_behaviours[i].IsStateTag(state.NameHash) && m_behaviours[i].IsActive)
			{
				return true;
			}
		}
		if (!((Object)(object)m_animator != (Object)null))
		{
			return false;
		}
		return m_animator.IsAnimPlaying(state.NameHash);
	}

	public void SetBool(BoolParam param, bool value)
	{
		Animator animator = m_animator;
		if (animator != null)
		{
			animator.SetBool(param.NameHash, value);
		}
	}

	public void SetFloat(FloatParam param, float value)
	{
		Animator animator = m_animator;
		if (animator != null)
		{
			animator.SetFloat(param.NameHash, value);
		}
	}

	public void SetInteger(IntegerParam param, int value)
	{
		Animator animator = m_animator;
		if (animator != null)
		{
			animator.SetInteger(param.NameHash, value);
		}
	}

	public void SetTrigger(TriggerParam param)
	{
		Animator animator = m_animator;
		if (animator != null)
		{
			animator.SetTrigger(param.NameHash);
		}
	}

	public void ResetTrigger(TriggerParam param)
	{
		Animator animator = m_animator;
		if (animator != null)
		{
			animator.ResetTrigger(param.NameHash);
		}
	}

	public RuntimeAnimatorController GetController()
	{
		Animator animator = m_animator;
		if (animator == null)
		{
			return null;
		}
		return animator.runtimeAnimatorController;
	}

	public void SetController(RuntimeAnimatorController controller)
	{
		if ((Object)(object)m_animator != (Object)null)
		{
			m_animator.runtimeAnimatorController = controller;
		}
	}

	public void RegisterStateEventListener(Action<StateAnimEvent.Event, Animator, AnimatorStateInfo, int> method, State stateTag, bool register)
	{
		CheckBehaviours();
		StateInfo value = null;
		if (!m_states.TryGetValue(stateTag.NameHash, out value))
		{
			value = new StateInfo();
			m_states.Add(stateTag.NameHash, value);
		}
		value.EventRelay.RegisterListener(method, register);
	}

	private void RegisterStateListener(bool register)
	{
		if (register)
		{
			m_behaviours = (((Object)(object)m_animator != (Object)null && ((Behaviour)m_animator).isActiveAndEnabled) ? m_animator.GetBehaviours<StateAnimEvent>() : null);
		}
		int i = 0;
		for (int num = ((m_behaviours != null) ? m_behaviours.Length : 0); i < num; i++)
		{
			m_behaviours[i]?.EventRelay.RegisterListener(OnAnimState, register);
			m_behaviours[i]?.DestroyRelay.RegisterListener(OnAnimDestroy, register);
		}
		if (!register)
		{
			m_behaviours = null;
		}
	}

	private void OnAnimState(StateAnimEvent.EventInfo evt)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		StateInfo value = null;
		if ((Object)(object)evt.Animator == (Object)(object)m_animator && m_states.TryGetValue(evt.State.NameHash, out value))
		{
			value.EventRelay.Dispatch(evt.Event, evt.Animator, evt.StateInfo, evt.LayerIndex);
		}
	}

	private void OnAnimDestroy()
	{
		RegisterStateListener(register: false);
		CheckBehaviours();
	}

	private void Log(string message, Log.Verbosity verbosity)
	{
		Animator animator = m_animator;
		string arg;
		if ((Object)(object)((animator != null) ? animator.runtimeAnimatorController : null) != (Object)null)
		{
			arg = ((Object)m_animator.runtimeAnimatorController).name;
		}
		else
		{
			arg = (((Object)(object)m_animator != (Object)null) ? ((Object)m_animator).name : "null");
		}
		Aube.Log.Message(verbosity, $"({arg}): {message}", LogTag.Animation, (Object)(object)m_animator);
	}

	private void CheckBehaviours()
	{
		if (m_behaviours == null)
		{
			RegisterStateListener(register: true);
			return;
		}
		int i = 0;
		for (int num = ((m_behaviours != null) ? m_behaviours.Length : 0); i < num; i++)
		{
			if ((Object)(object)m_behaviours[i] == (Object)null)
			{
				RegisterStateListener(register: false);
				RegisterStateListener(register: true);
				break;
			}
		}
	}
}
