using System;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Aube;

public class PlayerInputs<INPUT_ENUM> where INPUT_ENUM : struct, IConvertible
{
	public class FriendProxy
	{
		public static void Update(PlayerInputs<INPUT_ENUM> inputs, float deltaTime)
		{
			inputs.Update(deltaTime);
		}
	}

	private class InputList : EnumArray<INPUT_ENUM, PlayerInput>
	{
	}

	private List<string> m_inputsToIgnoreWhenMouseIsOnUi = new List<string> { "Mouse Left" };

	private List<GroupInputs<INPUT_ENUM>> m_groupInput = new List<GroupInputs<INPUT_ENUM>>();

	private HashSet<object> m_inputLock = new HashSet<object>();

	private InputList m_inputs = new InputList();

	private EventSystem m_eventSystem;

	private InputModeDetector m_inputModeDetector;

	private Dictionary<INPUT_ENUM, int> m_keyValue = new Dictionary<INPUT_ENUM, int>();

	public bool Enabled => m_inputLock.Count == 0;

	public EventSystem EventSystem
	{
		get
		{
			EventSystem val = m_eventSystem;
			if (val == null)
			{
				EventSystem val2 = EventSystem.current ?? Object.FindObjectOfType<EventSystem>();
				EventSystem val3 = val2;
				m_eventSystem = val2;
				val = val3;
			}
			return val;
		}
	}

	public InputModeDetector InputModeDetector => m_inputModeDetector;

	public bool IsMouseOnUi
	{
		get
		{
			if (!((Object)(object)EventSystem != (Object)null))
			{
				return false;
			}
			return EventSystem.IsPointerOverGameObject();
		}
	}

	public Vector3 MousePosition
	{
		get
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			return Input.mousePosition;
		}
	}

	public Vector3 ScreenMousePosition
	{
		get
		{
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			float num = ((Screen.width - 1 != 0) ? (MousePosition.x / (float)(Screen.width - 1)) : 0f);
			float num2 = ((Screen.height - 1 != 0) ? (MousePosition.y / (float)(Screen.height - 1)) : 0f);
			return new Vector3(num, num2, 0f);
		}
	}

	public Dictionary<INPUT_ENUM, int>.KeyCollection Keys => m_keyValue.Keys;

	public PlayerInputs(string[] inputKeys)
	{
		for (int i = 0; i < m_inputs.Length; i++)
		{
			m_inputs[i] = new PlayerInput(inputKeys[i], isKeyCode: true);
		}
		InitKeyValue();
	}

	public PlayerInputs(string prefix, PlayerInput.IExternalInput externalInput = null)
	{
		for (int i = 0; i < m_inputs.Length; i++)
		{
			m_inputs[i] = new PlayerInput(prefix + Enum.GetNames(typeof(INPUT_ENUM))[i].ToPascalCase(withSpace: true), isKeyCode: false, externalInput);
		}
		InitKeyValue();
		InitInputModeDetector();
	}

	public PlayerInput GetInput(INPUT_ENUM key)
	{
		return m_inputs[ConvertToInt(key)];
	}

	public void RegisterInputGroup(List<INPUT_ENUM> list, GroupInputs<INPUT_ENUM>.GroupDelegate method, bool register)
	{
		bool flag = false;
		foreach (GroupInputs<INPUT_ENUM> item in m_groupInput)
		{
			bool flag2 = false;
			foreach (INPUT_ENUM inputType in item.getInputTypeList())
			{
				flag2 = false;
				foreach (INPUT_ENUM item2 in list)
				{
					if (inputType.Equals(item2))
					{
						flag2 = true;
						break;
					}
				}
				if (!flag2)
				{
					break;
				}
			}
			if (flag2)
			{
				item.RegisterGroup(method, register);
				flag = true;
				break;
			}
		}
		if (flag)
		{
			return;
		}
		Dictionary<INPUT_ENUM, PlayerInput> dictionary = new Dictionary<INPUT_ENUM, PlayerInput>();
		foreach (INPUT_ENUM item3 in list)
		{
			dictionary.Add(item3, m_inputs[Convert.ToInt32(item3)]);
		}
		GroupInputs<INPUT_ENUM> groupInputs = new GroupInputs<INPUT_ENUM>(dictionary);
		groupInputs.RegisterGroup(method, register);
		m_groupInput.Add(groupInputs);
	}

	public void SetInputsToIgnoreOnUi(List<string> inputs)
	{
		m_inputsToIgnoreWhenMouseIsOnUi = inputs;
	}

	public void SetEnabled(bool value, object owner)
	{
		bool flag = !Enabled;
		if (value)
		{
			m_inputLock.Remove(owner);
		}
		else
		{
			m_inputLock.Add(owner);
		}
		if ((Object)(object)EventSystem != (Object)null)
		{
			((Behaviour)EventSystem).enabled = Enabled;
			DisablePressesOnUi();
		}
		for (int i = 0; i < m_inputs.Length; i++)
		{
			PlayerInput.FriendProxy.SetEnabled(m_inputs[i], Enabled);
		}
		if (flag & Enabled)
		{
			InputModeDetector?.RefreshListeners();
		}
	}

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	protected void CheckEnable()
	{
		foreach (object item in m_inputLock)
		{
			_ = item;
		}
	}

	protected virtual void Update(float deltaTime)
	{
		if (!Enabled)
		{
			return;
		}
		for (int i = 0; i < m_inputs.Length; i++)
		{
			PlayerInput.FriendProxy.Update(m_inputs[i], deltaTime);
		}
		foreach (GroupInputs<INPUT_ENUM> item in m_groupInput)
		{
			item.Update();
		}
	}

	private void InitInputModeDetector()
	{
		m_inputModeDetector = ((Component)Singleton<GameManager>.Instance).gameObject.AddComponent<InputModeDetector>();
		m_inputModeDetector.SetInputs(m_inputs.RawArray);
	}

	private void DisablePressesOnUi()
	{
		for (int i = 0; i < m_inputs.Length; i++)
		{
			if (m_inputsToIgnoreWhenMouseIsOnUi.Contains(m_inputs[i].InputKey))
			{
				PlayerInput.FriendProxy.DisablePressesOnUi(m_inputs[i], EventSystem);
			}
		}
	}

	private int ConvertToInt(INPUT_ENUM key)
	{
		return m_keyValue[key];
	}

	private void InitKeyValue()
	{
		foreach (INPUT_ENUM value in Enum.GetValues(typeof(INPUT_ENUM)))
		{
			m_keyValue.Add(value, Convert.ToInt32(value));
		}
	}
}
