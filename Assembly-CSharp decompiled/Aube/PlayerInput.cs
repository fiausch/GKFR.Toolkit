using System;
using Aube.Relays;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Aube;

public class PlayerInput
{
	public enum ButtonEvent
	{
		PRESSED,
		DOWN,
		RELEASED
	}

	public enum Flag
	{
		ENABLED = 1,
		MUST_IGNORE_PRESSES_ON_UI = 2,
		HAS_BEEN_PRESSED_ON_UI = 4,
		IS_KEYCODE = 8
	}

	public interface IExternalInput
	{
		bool IsButtonDown(string inputKey);

		bool WasButtonJustReleased(string inputKey);

		bool WasButtonJustPressed(string inputKey);

		float GetAxis(string inputKey);

		string GetDeviceName(string inputKey);
	}

	public class FriendProxy
	{
		public static void SetEnabled(PlayerInput input, bool value)
		{
			input.SetFlag(Flag.ENABLED, value);
		}

		public static void DisablePressesOnUi(PlayerInput input, EventSystem eventSystem)
		{
			input.m_eventSystem = eventSystem;
			input.SetFlag(Flag.MUST_IGNORE_PRESSES_ON_UI, value: true);
		}

		public static void Update(PlayerInput input, float deltaTime)
		{
			input.Update(deltaTime);
		}
	}

	protected class ButtonEventList
	{
		private Relay<PlayerInput>[] m_relays = new Relay<PlayerInput>[Enum.GetValues(typeof(ButtonEvent)).Length];

		public Relay<PlayerInput> this[ButtonEvent evt] => m_relays[(int)evt];

		public ButtonEventList()
		{
			for (int i = 0; i < m_relays.Length; i++)
			{
				m_relays[i] = new Relay<PlayerInput>();
			}
		}
	}

	private Relay<PlayerInput> m_axisRelay = new Relay<PlayerInput>();

	private ButtonEventList m_buttonRelays = new ButtonEventList();

	private int m_flags;

	private EventSystem m_eventSystem;

	private string m_inputKey;

	private string m_deviceName;

	private IExternalInput m_externalInput;

	public string InputKey => m_inputKey;

	public PlayerInput(string inputKey, bool isKeyCode, IExternalInput externalInput = null)
	{
		m_inputKey = inputKey;
		m_externalInput = externalInput;
		SetFlag(Flag.ENABLED, value: true);
		SetFlag(Flag.IS_KEYCODE, isKeyCode);
	}

	public float GetAxis()
	{
		float num = 0f;
		string deviceName = null;
		if (HasFlag(Flag.ENABLED))
		{
			if (!HasFlag(Flag.IS_KEYCODE))
			{
				num = Input.GetAxis(m_inputKey);
			}
			if (num == 0f && m_externalInput != null)
			{
				num = m_externalInput.GetAxis(m_inputKey);
				deviceName = m_externalInput.GetDeviceName(m_inputKey);
			}
		}
		if (num != 0f)
		{
			m_deviceName = deviceName;
		}
		return num;
	}

	public string GetDeviceName()
	{
		return m_deviceName;
	}

	public void RegisterAxis(Action<PlayerInput> method, bool register)
	{
		m_axisRelay.RegisterListener(method, register);
	}

	public void RegisterButton(Action<PlayerInput> method, bool register, ButtonEvent evt = ButtonEvent.PRESSED)
	{
		m_buttonRelays[evt].RegisterListener(method, register);
	}

	protected void SetFlag(Flag flag, bool value)
	{
		if (value)
		{
			m_flags |= (int)flag;
		}
		else
		{
			m_flags &= (int)(~flag);
		}
	}

	protected bool HasFlag(Flag flag)
	{
		return ((uint)m_flags & (uint)flag) != 0;
	}

	protected void Update(float deltaTime)
	{
		if (HasFlag(Flag.ENABLED))
		{
			if (WasButtonJustReleased())
			{
				m_buttonRelays[ButtonEvent.RELEASED].Dispatch(this);
			}
			if (WasButtonJustPressed())
			{
				m_buttonRelays[ButtonEvent.PRESSED].Dispatch(this);
			}
			if (IsButtonDown())
			{
				m_buttonRelays[ButtonEvent.DOWN].Dispatch(this);
			}
			if (!Mathf.Approximately(GetAxis(), 0f))
			{
				m_axisRelay.Dispatch(this);
			}
		}
	}

	private bool IsButtonDown()
	{
		bool result = false;
		if (HasFlag(Flag.ENABLED) && !HasFlag(Flag.HAS_BEEN_PRESSED_ON_UI))
		{
			if (HasFlag(Flag.IS_KEYCODE) ? Input.GetKey(m_inputKey) : Input.GetButton(m_inputKey))
			{
				result = true;
			}
			else if (m_externalInput != null)
			{
				result = m_externalInput.IsButtonDown(m_inputKey);
			}
		}
		return result;
	}

	private bool WasButtonJustPressed()
	{
		bool flag = false;
		string deviceName = null;
		if (HasFlag(Flag.ENABLED))
		{
			if (HasFlag(Flag.IS_KEYCODE) ? Input.GetKeyDown(m_inputKey) : Input.GetButtonDown(m_inputKey))
			{
				flag = true;
			}
			else if (m_externalInput != null)
			{
				flag = m_externalInput.WasButtonJustPressed(m_inputKey);
				deviceName = m_externalInput.GetDeviceName(m_inputKey);
			}
			if (flag)
			{
				if (HasFlag(Flag.MUST_IGNORE_PRESSES_ON_UI))
				{
					SetFlag(Flag.HAS_BEEN_PRESSED_ON_UI, m_eventSystem.IsPointerOverGameObject());
				}
				if (HasFlag(Flag.HAS_BEEN_PRESSED_ON_UI))
				{
					flag = false;
				}
			}
		}
		if (flag)
		{
			m_deviceName = deviceName;
		}
		return flag;
	}

	private bool WasButtonJustReleased()
	{
		bool flag = false;
		if (HasFlag(Flag.ENABLED))
		{
			if (HasFlag(Flag.IS_KEYCODE) ? Input.GetKeyUp(m_inputKey) : Input.GetButtonUp(m_inputKey))
			{
				flag = true;
			}
			else if (m_externalInput != null)
			{
				flag = m_externalInput.WasButtonJustReleased(m_inputKey);
			}
			if (flag && HasFlag(Flag.HAS_BEEN_PRESSED_ON_UI))
			{
				SetFlag(Flag.HAS_BEEN_PRESSED_ON_UI, value: false);
				flag = false;
			}
		}
		return flag;
	}
}
