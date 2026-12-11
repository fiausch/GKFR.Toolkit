using System;
using System.Collections.Generic;

namespace Aube;

public class GroupInputs<INPUT_ENUM> where INPUT_ENUM : struct, IConvertible
{
	public delegate void GroupDelegate(Dictionary<INPUT_ENUM, PlayerInput> inputs);

	private GroupDelegate m_groupDelegate;

	private Dictionary<INPUT_ENUM, PlayerInput> m_inputType;

	public GroupInputs(Dictionary<INPUT_ENUM, PlayerInput> InputsToTest)
	{
		m_inputType = InputsToTest;
	}

	public List<INPUT_ENUM> getInputTypeList()
	{
		List<INPUT_ENUM> list = new List<INPUT_ENUM>();
		foreach (KeyValuePair<INPUT_ENUM, PlayerInput> item in m_inputType)
		{
			list.Add(item.Key);
		}
		return list;
	}

	public void RegisterGroup(GroupDelegate method, bool register)
	{
		DelegateExtensions.Register(ref m_groupDelegate, method, register);
	}

	public void Update()
	{
		foreach (KeyValuePair<INPUT_ENUM, PlayerInput> item in m_inputType)
		{
			if (item.Value.GetAxis() != 0f)
			{
				m_groupDelegate?.Invoke(m_inputType);
				break;
			}
		}
	}
}
