using System;
using Aube.Relays;
using UnityEngine;

namespace Aube;

public class InputModeDetector : MonoBehaviour
{
	public delegate void InputModeDelegate(InputMode mode, string deviceName);

	private const float MOUSE_DEAD_ZONE = 3f;

	private const int MINIMUM_FRAME_DELAY_FOR_GAMEPAD = 2;

	private Vector3 m_previousMousePos;

	private int m_timeOfLastNonGamepadEvent;

	private PlayerInput[] m_inputs;

	private Relay<InputMode, string> m_listeners = new Relay<InputMode, string>();

	private InputMode m_inputMode = InputMode.GAMEPAD;

	private string m_deviceName;

	public InputMode InputMode => m_inputMode;

	public string DeviceName => m_deviceName;

	public void RegisterListener(Action<InputMode, string> method, bool register)
	{
		m_listeners.RegisterListener(method, register);
	}

	public void RefreshListeners()
	{
		m_listeners.Dispatch(m_inputMode, m_deviceName);
	}

	public void SetInputs(PlayerInput[] inputs)
	{
		m_inputs = inputs;
		((Behaviour)this).enabled = true;
	}

	protected void Awake()
	{
		((Behaviour)this).enabled = false;
	}

	protected void OnEnable()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		m_previousMousePos = Input.mousePosition;
		RegisterButtonsPressed(register: true);
	}

	protected void OnDisable()
	{
		RegisterButtonsPressed(register: false);
	}

	protected void Update()
	{
		DetectMouseMovement();
	}

	protected void OnGUI()
	{
		Event current = Event.current;
		if (current == null)
		{
			Log.Warning("null event");
		}
		else if (current.isKey)
		{
			SetMode(InputMode.KEYBOARD);
		}
		else if (current.isMouse || current.isScrollWheel)
		{
			SetMode(InputMode.MOUSE);
		}
	}

	private void DetectMouseMovement()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		Vector3 mousePosition = Input.mousePosition;
		if (Vector3.Distance(mousePosition, m_previousMousePos) > 3f)
		{
			SetMode(InputMode.MOUSE);
		}
		m_previousMousePos = mousePosition;
	}

	private void RegisterButtonsPressed(bool register)
	{
		if (m_inputs != null)
		{
			PlayerInput[] inputs = m_inputs;
			for (int i = 0; i < inputs.Length; i++)
			{
				inputs[i].RegisterButton(OnButtonPressed, register);
			}
		}
	}

	private void OnButtonPressed(PlayerInput input)
	{
		DetectMouseMovement();
		if (m_timeOfLastNonGamepadEvent <= Time.frameCount - 2)
		{
			SetMode(InputMode.GAMEPAD, input.GetDeviceName());
		}
	}

	private void SetMode(InputMode mode, string deviceName = null)
	{
		if (mode != m_inputMode || deviceName != m_deviceName)
		{
			m_inputMode = mode;
			m_deviceName = deviceName;
			m_listeners.Dispatch(mode, deviceName);
		}
		if (mode != InputMode.GAMEPAD)
		{
			m_timeOfLastNonGamepadEvent = Time.frameCount;
		}
	}
}
