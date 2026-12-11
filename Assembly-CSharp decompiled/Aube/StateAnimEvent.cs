using System;
using System.Runtime.CompilerServices;
using Aube.Relays;
using UnityEngine;

namespace Aube;

public class StateAnimEvent : StateMachineBehaviour
{
	public enum Event
	{
		ENTER,
		EXIT
	}

	public class EventInfo : PoolManager.IObject
	{
		public StateAnimEvent State { get; private set; }

		public Event Event { get; private set; }

		public Animator Animator { get; private set; }

		public AnimatorStateInfo StateInfo
		{
			[CompilerGenerated]
			get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return field;
			}
			[CompilerGenerated]
			private set
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				field = value;
			}
		}

		public int LayerIndex { get; private set; }

		public static EventInfo Create(StateAnimEvent state, Event evt, Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			EventInfo eventInfo = PoolManager.Acquire<EventInfo>();
			eventInfo.State = state;
			eventInfo.Event = evt;
			eventInfo.Animator = animator;
			eventInfo.StateInfo = stateInfo;
			eventInfo.LayerIndex = layerIndex;
			return eventInfo;
		}

		public static void Release(ref EventInfo info)
		{
			PoolManager.Release(ref info);
		}

		public void Reset()
		{
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			State = null;
			Event = Event.ENTER;
			Animator = null;
			StateInfo = default;
			LayerIndex = 0;
		}
	}

	[SerializeField]
	private string m_stateTag = "";

	[NonSerialized]
	private int m_nameHash;

	[NonSerialized]
	private bool m_active;

	[NonSerialized]
	private Relay<EventInfo> m_eventRelay = new Relay<EventInfo>();

	[NonSerialized]
	private Relay m_destroyRelay = new Relay();

	public IRelayLink<EventInfo> EventRelay => m_eventRelay;

	public IRelayLink DestroyRelay => m_destroyRelay;

	public int NameHash
	{
		get
		{
			if (m_nameHash == 0 && !string.IsNullOrEmpty(m_stateTag))
			{
				m_nameHash = Animator.StringToHash(m_stateTag);
			}
			return m_nameHash;
		}
	}

	public bool IsActive => m_active;

	public bool IsStateTag(int nameHash)
	{
		return nameHash == NameHash;
	}

	public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		((StateMachineBehaviour)this).OnStateEnter(animator, stateInfo, layerIndex);
		m_active = true;
		EventInfo info = EventInfo.Create(this, Event.ENTER, animator, stateInfo, layerIndex);
		m_eventRelay.Dispatch(info);
		EventInfo.Release(ref info);
	}

	public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		((StateMachineBehaviour)this).OnStateExit(animator, stateInfo, layerIndex);
		m_active = false;
		EventInfo info = EventInfo.Create(this, Event.EXIT, animator, stateInfo, layerIndex);
		m_eventRelay.Dispatch(info);
		EventInfo.Release(ref info);
	}

	private void OnDestroy()
	{
		m_destroyRelay.Dispatch();
	}
}
