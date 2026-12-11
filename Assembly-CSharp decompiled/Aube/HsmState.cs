using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.Serialization;
using Aube.Relays;
using UnityEngine;

namespace Aube;

[Serializable]
public abstract class HsmState : PoolManager.IObject, IDeserializationCallback
{
	public class StateRelay : Relay<object, HsmState, HsmState>
	{
		public StateRelay()
			: base(1, 0)
		{
		}
	}

	[Serializable]
	public sealed class Machine : IDeserializationCallback
	{
		public delegate string LogFormatterDelegate(string message);

		public delegate Object LogContextDelegate();

		[Serializable]
		public class FriendProxy
		{
			[SerializeField]
			private Machine m_machine;

			public Machine Machine => m_machine;

			public FriendProxy(Machine machine)
			{
				m_machine = machine;
			}

			public void RemoveState(HsmState request)
			{
				m_machine.RemoveState(request);
			}

			public void ChangeState(HsmState request, Type state, InitParam param)
			{
				m_machine.ChangeState(request, state, param);
			}

			public void PopState(HsmState request)
			{
				m_machine.PopState(request);
			}

			public void PushState(HsmState request, Type state, InitParam param)
			{
				m_machine.PushState(request, state, param);
			}

			public void SwitchRootState(Type state, InitParam param)
			{
				m_machine.SwitchRootState(state, param);
			}
		}

		private class RequestEvent : PoolManager.IObject
		{
			public enum EventType
			{
				SWITCH,
				CHANGE,
				CLEAR,
				PUSH,
				POP
			}

			public EventType Event { get; private set; }

			public HsmState Request { get; private set; }

			public Type State { get; private set; }

			public InitParam Param { get; private set; }

			public void Setup(EventType evt, HsmState request = null, Type state = null, InitParam param = null)
			{
				Event = evt;
				Request = request;
				State = state;
				Param = param;
			}

			public void Reset()
			{
				Setup(EventType.SWITCH);
			}
		}

		[NonSerialized]
		private bool m_busy;

		[NonSerialized]
		private bool m_logEnabled;

		[SerializeField]
		private object m_owner;

		[NonSerialized]
		private Queue<RequestEvent> m_queuedEvent = new Queue<RequestEvent>();

		[NonSerialized]
		private Queue<HsmMessage> m_queuedMessage = new Queue<HsmMessage>();

		[SerializeField]
		private List<HsmState> m_stackedStates = new List<HsmState>();

		[NonSerialized]
		private StateRelay m_stateRelay;

		[NonSerialized]
		private FriendProxy m_proxy;

		[SerializeField]
		private LogFormatterDelegate m_logFormatter;

		[SerializeField]
		private LogContextDelegate m_logContext;

		public static bool PoolAllowed { get; set; } = true;

		public IRelayLink<object, HsmState, HsmState> StateRelay => m_stateRelay ?? (m_stateRelay = new StateRelay());

		public HsmState CurrentState
		{
			get
			{
				if (m_stackedStates.Count <= 0)
				{
					return null;
				}
				return m_stackedStates[m_stackedStates.Count - 1];
			}
		}

		public bool LogEnabled
		{
			get
			{
				return m_logEnabled;
			}
			set
			{
				m_logEnabled = value;
			}
		}

		public object Owner => m_owner;

		public void SetLogFormatter(LogFormatterDelegate method)
		{
			m_logFormatter = method;
		}

		public void SetLogContext(LogContextDelegate method)
		{
			m_logContext = method;
		}

		public Machine(object owner, LogFormatterDelegate logFormatter = null, LogContextDelegate logContext = null)
		{
			m_owner = owner;
			SetLogFormatter(logFormatter);
			SetLogContext(logContext);
		}

		public void Clear()
		{
			if (m_busy)
			{
				EnqueueEvent(RequestEvent.EventType.CLEAR);
			}
			else
			{
				ExecClear();
			}
		}

		public void OnDeserialization(object sender)
		{
			m_queuedEvent = new Queue<RequestEvent>();
			m_queuedMessage = new Queue<HsmMessage>();
		}

		public bool IsStateInStack<T>()
		{
			return IsStateInStack(typeof(T));
		}

		public bool IsStateInStack(Type state)
		{
			foreach (HsmState stackedState in m_stackedStates)
			{
				if (state.IsAssignableFrom(stackedState.GetType()))
				{
					return true;
				}
			}
			return false;
		}

		public HsmState FindStateInStack(Type stateType)
		{
			foreach (HsmState stackedState in m_stackedStates)
			{
				if (stateType.IsAssignableFrom(stackedState.GetType()))
				{
					return stackedState;
				}
			}
			return null;
		}

		public void ProcessMessage(HsmMessage message)
		{
			if (m_busy)
			{
				m_queuedMessage.Enqueue(message);
				return;
			}
			bool flag = false;
			if (CurrentState == null && message is HsmMessageState)
			{
				HsmMessageState hsmMessageState = message as HsmMessageState;
				if (hsmMessageState.State != null)
				{
					SwitchRootState(hsmMessageState.State, hsmMessageState.Param);
				}
				else
				{
					Clear();
				}
				flag = true;
			}
			else
			{
				for (int i = 0; i < m_stackedStates.Count - 1; i++)
				{
					if (flag)
					{
						break;
					}
					flag = m_stackedStates[i].InterceptMessage(message);
				}
				if (!flag && CurrentState != null)
				{
					int num = m_stackedStates.Count - 1;
					do
					{
						flag = m_stackedStates[num].OnMessage(message);
						num--;
					}
					while (!flag && num >= 0);
				}
			}
			if (!message.OnProcessed(m_owner, flag))
			{
				LogError("message not processed: state(" + LogStateName(CurrentState) + "), message(" + message.GetDescription() + ")");
			}
			PoolManager.Release(ref message);
		}

		public void SwitchRootState<t_State>(InitParam param = null) where t_State : HsmState, new()
		{
			SwitchRootState(typeof(t_State), param);
		}

		public void SwitchRootState(Type state, InitParam param = null)
		{
			if (m_busy)
			{
				EnqueueEvent(RequestEvent.EventType.SWITCH, null, state, param);
			}
			else
			{
				ExecSwitchRootState(state, param);
			}
		}

		public void Update(float deltaTime)
		{
			if (CurrentState != null)
			{
				CurrentState.Update(deltaTime);
			}
		}

		public void OnDrawGizmos()
		{
			if (m_stackedStates != null)
			{
				CurrentState?.OnDrawGizmos();
			}
		}

		public void OnDrawGizmosSelected()
		{
			if (m_stackedStates != null)
			{
				CurrentState?.OnDrawGizmosSelected();
			}
		}

		[Conditional("DEVELOPMENT_BUILD")]
		[Conditional("UNITY_EDITOR")]
		private void Assert(bool value, string message)
		{
		}

		private void CallStateListener(HsmState previous, HsmState current)
		{
			m_stateRelay?.Dispatch(m_owner, previous, current);
		}

		private void ChangeState(HsmState request, Type state, InitParam param)
		{
			if (m_busy)
			{
				EnqueueEvent(RequestEvent.EventType.CHANGE, request, state, param);
			}
			else
			{
				ExecChangeState(request, state, param);
			}
		}

		private string CreateLogMessage(string message)
		{
			if (m_logFormatter == null)
			{
				return string.Format("[{0}] {1}", (m_owner != null) ? m_owner.ToString() : "HSM", message);
			}
			return m_logFormatter(message);
		}

		private void ExecChangeState(HsmState request, Type state, InitParam param)
		{
			if (request != CurrentState)
			{
				ReleaseChildren(request, keepParent: false);
			}
			m_busy = true;
			HsmState hsmState = AcquireState(state);
			if (hsmState.Init(param))
			{
				HsmState hsmState2 = ((m_stackedStates.Count > 0) ? m_stackedStates[m_stackedStates.Count - 1] : null);
				if (hsmState2 != null)
				{
					hsmState2.Exit(hsmState);
					m_stackedStates.RemoveAt(m_stackedStates.Count - 1);
				}
				m_stackedStates.Add(hsmState);
				hsmState.Enter(hsmState2);
				CallStateListener(hsmState2, hsmState);
				ReleaseState(hsmState2);
			}
			else
			{
				LogError($"state {state.Name} failed to initialize with parameters ({LogParamDesc(param)})");
				ReleaseState(hsmState);
			}
			m_busy = false;
			ProcessEvents();
		}

		private void ExecClear()
		{
			if (CurrentState != null)
			{
				ReleaseChildren(null, keepParent: false);
				m_busy = true;
				HsmState hsmState = m_stackedStates[m_stackedStates.Count - 1];
				HsmState stateTo = ((m_stackedStates.Count >= 2) ? m_stackedStates[m_stackedStates.Count - 2] : null);
				hsmState.Exit(stateTo);
				m_stackedStates.RemoveAt(m_stackedStates.Count - 1);
				ReleaseState(hsmState);
				m_busy = false;
				m_queuedEvent.Clear();
			}
		}

		private void ExecPopState(HsmState request)
		{
			if (request != CurrentState)
			{
				ReleaseChildren(request, keepParent: false);
			}
			m_busy = true;
			HsmState hsmState = m_stackedStates[m_stackedStates.Count - 1];
			HsmState hsmState2 = ((m_stackedStates.Count >= 2) ? m_stackedStates[m_stackedStates.Count - 2] : null);
			hsmState.Exit(hsmState2);
			m_stackedStates.RemoveAt(m_stackedStates.Count - 1);
			hsmState2?.Enter(hsmState);
			CallStateListener(hsmState, hsmState2);
			ReleaseState(hsmState);
			m_busy = false;
			ProcessEvents();
		}

		private void ExecPushState(HsmState request, Type state, InitParam param)
		{
			if (request != CurrentState)
			{
				ReleaseChildren(request, keepParent: true);
				ExecChangeState(CurrentState, state, param);
				return;
			}
			m_busy = true;
			HsmState hsmState = AcquireState(state);
			if (hsmState.Init(param))
			{
				HsmState hsmState2 = ((m_stackedStates.Count > 0) ? m_stackedStates[m_stackedStates.Count - 1] : null);
				hsmState2?.Exit(hsmState);
				m_stackedStates.Add(hsmState);
				hsmState.Enter(hsmState2);
				CallStateListener(hsmState2, hsmState);
			}
			else
			{
				LogError($"state {state.Name} failed to initialize with parameters ({LogParamDesc(param)})");
				ReleaseState(hsmState);
			}
			m_busy = false;
			ProcessEvents();
		}

		private void ExecSwitchRootState(Type state, InitParam param)
		{
			ReleaseChildren(null, keepParent: false);
			ExecChangeState(null, state, param);
		}

		private void ReleaseChildren(HsmState parent, bool keepParent)
		{
			m_busy = true;
			int num = ((parent != null) ? (-1) : 0);
			if (parent != null)
			{
				for (int i = 0; i < m_stackedStates.Count; i++)
				{
					if (m_stackedStates[i] == parent)
					{
						num = (keepParent ? (i + 1) : i);
						break;
					}
				}
			}
			for (int num2 = m_stackedStates.Count - 2; num2 >= num; num2--)
			{
				RemoveState(m_stackedStates[num2]);
			}
			m_busy = false;
		}

		private HsmState AcquireState(Type state)
		{
			HsmState hsmState = (PoolAllowed ? PoolManager.Acquire<HsmState>(state) : CreateState(state));
			if (m_proxy == null)
			{
				m_proxy = new FriendProxy(this);
			}
			hsmState.SetController(m_proxy);
			return hsmState;
		}

		private void RemoveState(HsmState state)
		{
			m_stackedStates.Remove(state);
			ReleaseState(state);
		}

		private void ReleaseState(HsmState state)
		{
			if (state != null)
			{
				state.Release();
				if (PoolAllowed)
				{
					PoolManager.Release(ref state);
				}
			}
		}

		private HsmState CreateState(Type state)
		{
			return Activator.CreateInstance(state) as HsmState;
		}

		private bool HasQueuedEvent()
		{
			return m_queuedEvent.Count > 0;
		}

		private void LogError(string message)
		{
			Log.Error(CreateLogMessage(message), (m_logContext != null) ? m_logContext() : null);
		}

		[Conditional("DEVELOPMENT_BUILD")]
		[Conditional("UNITY_EDITOR")]
		private void LogInfo(string message)
		{
			_ = LogEnabled;
		}

		private string LogStateName(HsmState state)
		{
			if (state == null)
			{
				return "None";
			}
			return state.GetType().Name;
		}

		private string LogParamDesc(InitParam param)
		{
			string text = param?.GetDescription();
			if (text == null)
			{
				return "";
			}
			return $"({text})";
		}

		private void PopState(HsmState request)
		{
			if (m_busy)
			{
				EnqueueEvent(RequestEvent.EventType.POP, request);
			}
			else
			{
				ExecPopState(request);
			}
		}

		private void ProcessEvent()
		{
			RequestEvent requestEvent = m_queuedEvent.Dequeue();
			switch (requestEvent.Event)
			{
			case RequestEvent.EventType.SWITCH:
				ExecSwitchRootState(requestEvent.State, requestEvent.Param);
				break;
			case RequestEvent.EventType.CHANGE:
				ExecChangeState(requestEvent.Request, requestEvent.State, requestEvent.Param);
				break;
			case RequestEvent.EventType.CLEAR:
				ExecClear();
				break;
			case RequestEvent.EventType.PUSH:
				ExecPushState(requestEvent.Request, requestEvent.State, requestEvent.Param);
				break;
			case RequestEvent.EventType.POP:
				ExecPopState(requestEvent.Request);
				break;
			}
			ReleaseEvent(requestEvent);
		}

		private void ProcessEvents()
		{
			while (HasQueuedEvent())
			{
				ProcessEvent();
			}
			while (m_queuedMessage.Count > 0)
			{
				ProcessMessage(m_queuedMessage.Dequeue());
			}
		}

		private void EnqueueEvent(RequestEvent.EventType type, HsmState request = null, Type state = null, InitParam param = null)
		{
			RequestEvent requestEvent = PoolManager.Acquire<RequestEvent>();
			requestEvent.Setup(type, request, state, param);
			m_queuedEvent.Enqueue(requestEvent);
		}

		private void ReleaseEvent(RequestEvent evt)
		{
			PoolManager.Release(ref evt);
		}

		private void PushState(HsmState request, Type state, InitParam param)
		{
			if (m_busy)
			{
				EnqueueEvent(RequestEvent.EventType.PUSH, request, state, param);
			}
			else
			{
				ExecPushState(request, state, param);
			}
		}
	}

	public enum HsmStateEvent
	{
		ENTER,
		EXIT,
		INIT,
		RELEASED
	}

	public class InitParam : PoolManager.IObject, IDeserializationCallback
	{
		public virtual string GetDescription()
		{
			return null;
		}

		public virtual void Reset()
		{
		}

		public virtual void OnDeserialization(object sender)
		{
			PoolManager.OnDeserialized(this);
		}

		protected string GetFieldDescription(string name, object field)
		{
			return string.Format("[{0}:{1}]", name, (field != null) ? field.ToString() : "null");
		}
	}

	private enum Status
	{
		CREATED,
		INITIALIZED,
		ACTIVE,
		RELEASED
	}

	[SerializeField]
	private Machine.FriendProxy m_controller;

	[SerializeField]
	private Relay<HsmState, HsmStateEvent> m_eventRelay = new Relay<HsmState, HsmStateEvent>();

	[SerializeField]
	private InitParam m_param;

	public IRelayLink<HsmState, HsmStateEvent> EventRelay => m_eventRelay;

	public bool IsActive => m_controller.Machine.CurrentState == this;

	public object Owner => m_controller.Machine.Owner;

	protected InitParam Param => m_param;

	public bool IsStateInStack<T>() where T : HsmState
	{
		return m_controller.Machine.IsStateInStack<T>();
	}

	public bool IsStateInStack(Type state)
	{
		return m_controller.Machine.IsStateInStack(state);
	}

	public virtual void Reset()
	{
		SetDefaultValues();
	}

	public virtual void OnDeserialization(object sender)
	{
		PoolManager.OnDeserialized(this);
	}

	protected void SetController(Machine.FriendProxy controller)
	{
		m_controller = controller;
	}

	protected void ChangeState(HsmMessageState message)
	{
		ChangeState(message.State, message.Param);
	}

	protected void ChangeState<t_State>(InitParam param = null) where t_State : HsmState, new()
	{
		ChangeState(typeof(t_State), param);
	}

	protected void ChangeState(Type state, InitParam param)
	{
		m_controller.ChangeState(this, state, param);
	}

	protected void RemoveState()
	{
		m_controller.RemoveState(this);
	}

	protected virtual void SetDefaultValues()
	{
		m_controller = null;
		m_eventRelay.RemoveAll();
		PoolManager.Release(ref m_param);
	}

	protected virtual bool Init(InitParam param)
	{
		m_eventRelay.Dispatch(this, HsmStateEvent.INIT);
		m_param = param;
		return true;
	}

	protected virtual void Enter(HsmState stateFrom)
	{
		m_eventRelay.Dispatch(this, HsmStateEvent.ENTER);
	}

	protected virtual void Update(float deltaTime)
	{
	}

	protected virtual void OnDrawGizmos()
	{
	}

	protected virtual void OnDrawGizmosSelected()
	{
	}

	protected virtual void Exit(HsmState stateTo)
	{
		m_eventRelay.Dispatch(this, HsmStateEvent.EXIT);
	}

	protected virtual void Release()
	{
		m_eventRelay.Dispatch(this, HsmStateEvent.RELEASED);
	}

	protected virtual bool InterceptMessage(HsmMessage message)
	{
		return false;
	}

	protected virtual bool OnMessage(HsmMessage message)
	{
		if (message is HsmMessageState)
		{
			return OnStateMessage(message as HsmMessageState);
		}
		return false;
	}

	protected virtual bool OnStateMessage(HsmMessageState message)
	{
		return false;
	}

	protected virtual void PopState()
	{
		m_controller.PopState(this);
	}

	protected void PushState(HsmMessageState message)
	{
		PushState(message.State, message.Param);
	}

	protected void PushState<t_State>(InitParam param = null) where t_State : HsmState, new()
	{
		PushState(typeof(t_State), param);
	}

	protected void PushState(Type state, InitParam param)
	{
		m_controller.PushState(this, state, param);
	}

	protected void SwitchRootState(HsmMessageState message)
	{
		SwitchRootState(message.State, message.Param);
	}

	protected void SwitchRootState<t_State>(InitParam param = null) where t_State : HsmState, new()
	{
		m_controller.Machine.SwitchRootState<t_State>(param);
	}

	protected void SwitchRootState(Type state, InitParam param)
	{
		m_controller.SwitchRootState(state, param);
	}

	[Conditional("UNITY_EDITOR")]
	private void SetStatus(Status from, Status next)
	{
	}
}
