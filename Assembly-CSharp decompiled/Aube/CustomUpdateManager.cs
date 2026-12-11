using System;
using System.Collections.Generic;

namespace Aube;

public class CustomUpdateManager
{
	public enum UpdateMode
	{
		DEFAULT,
		FIXED,
		LATE
	}

	public interface ICustomUpdate
	{
		bool HasCustomUpdate(UpdateMode mode);

		void CustomUpdate();

		void CustomFixedUpdate();

		void CustomLateUpdate();
	}

	public interface ICustomUpdateHandle
	{
	}

	private class CustomUpdateHandle : ICustomUpdateHandle
	{
		public LinkedListNode<CustomUpdatable> m_node;

		public bool m_isRegistered;

		public CustomUpdateHandle(CustomUpdatable updatable)
		{
			m_node = new LinkedListNode<CustomUpdatable>(updatable);
			m_isRegistered = false;
		}
	}

	private class CustomUpdatable
	{
		public ICustomUpdate m_callable;

		public CustomUpdatable(ICustomUpdate callable)
		{
			m_callable = callable;
		}
	}

	private LinkedList<CustomUpdatable>[] m_customUpdates = new LinkedList<CustomUpdatable>[Enum.GetValues(typeof(UpdateMode)).Length];

	public CustomUpdateManager()
	{
		for (int i = 0; i < m_customUpdates.Length; i++)
		{
			m_customUpdates[i] = new LinkedList<CustomUpdatable>();
		}
	}

	public ICustomUpdateHandle CreateCustomUpdate(ICustomUpdate callable)
	{
		return new CustomUpdateHandle(new CustomUpdatable(callable));
	}

	public void RegisterCustomUpdate(ICustomUpdateHandle handle)
	{
		CustomUpdateHandle customUpdateHandle = (CustomUpdateHandle)handle;
		for (int i = 0; i < m_customUpdates.Length; i++)
		{
			if (customUpdateHandle.m_node.Value.m_callable.HasCustomUpdate((UpdateMode)i))
			{
				m_customUpdates[i].AddLast(customUpdateHandle.m_node);
			}
		}
		customUpdateHandle.m_isRegistered = true;
	}

	public void UnregisterCustomUpdate(ICustomUpdateHandle handle)
	{
		CustomUpdateHandle customUpdateHandle = (CustomUpdateHandle)handle;
		for (int i = 0; i < m_customUpdates.Length; i++)
		{
			if (customUpdateHandle.m_node.Value.m_callable.HasCustomUpdate((UpdateMode)i))
			{
				m_customUpdates[i].Remove(customUpdateHandle.m_node);
			}
		}
		customUpdateHandle.m_isRegistered = false;
	}

	public void CallCustomUpdates(UpdateMode mode)
	{
		for (LinkedListNode<CustomUpdatable> linkedListNode = m_customUpdates[(int)mode].First; linkedListNode != null; linkedListNode = linkedListNode.Next)
		{
			linkedListNode.Value.m_callable.CustomUpdate();
		}
	}

	private string GetProfilingName(UpdateMode mode)
	{
		return mode switch
		{
			UpdateMode.DEFAULT => "CustomUpdateManager.CallCustomUpdates(Default)", 
			UpdateMode.LATE => "CustomUpdateManager.CallCustomUpdates(Late)", 
			UpdateMode.FIXED => "CustomUpdateManager.CallCustomUpdates(Fixed)", 
			_ => null, 
		};
	}
}
