using System;
using System.Text;
using Rewired;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Canvas))]
public class FpsDisplayController : MonoBehaviour
{
	private const float FPS_DURATION = 0.5f;

	[SerializeField]
	private Text m_fpsText;

	[Header("Rewired actions")]
	[SerializeField]
	private string m_rewiredActionMod1 = "ToggleFpsMod1";

	[SerializeField]
	private string m_rewiredActionMod2 = "ToggleFpsMod2";

	[SerializeField]
	private string m_rewiredActionMod3 = "ToggleFpsMod3";

	private Canvas m_canvas;

	private bool m_displayState;

	private bool m_isMod1Pressed;

	private bool m_isMod2Pressed;

	private bool m_isMod3Pressed;

	private StringBuilder m_statText = new StringBuilder();

	private float m_frames;

	private float m_frameLastInterval;

	private float m_framesAverageTick;

	private float m_framesAverage;

	private void Awake()
	{
		Object.DontDestroyOnLoad((Object)(object)this);
		m_canvas = ((Component)this).GetComponent<Canvas>();
		((Behaviour)m_canvas).enabled = false;
	}

	private void Start()
	{
		Player player = ReInput.players.GetPlayer(0);
		player.AddInputEventDelegate((Action<InputActionEventData>)OnToggleFpsMod1JustPressed, (UpdateLoopType)0, (InputActionEventType)3, m_rewiredActionMod1);
		player.AddInputEventDelegate((Action<InputActionEventData>)OnToggleFpsMod1JustReleased, (UpdateLoopType)0, (InputActionEventType)4, m_rewiredActionMod1);
		player.AddInputEventDelegate((Action<InputActionEventData>)OnToggleFpsMod2JustPressed, (UpdateLoopType)0, (InputActionEventType)3, m_rewiredActionMod2);
		player.AddInputEventDelegate((Action<InputActionEventData>)OnToggleFpsMod2JustReleased, (UpdateLoopType)0, (InputActionEventType)4, m_rewiredActionMod2);
		player.AddInputEventDelegate((Action<InputActionEventData>)OnToggleFpsMod3JustPressed, (UpdateLoopType)0, (InputActionEventType)3, m_rewiredActionMod3);
		player.AddInputEventDelegate((Action<InputActionEventData>)OnToggleFpsMod3JustReleased, (UpdateLoopType)0, (InputActionEventType)4, m_rewiredActionMod3);
	}

	private void Update()
	{
		if (m_displayState)
		{
			m_frames++;
			float realtimeSinceStartup = Time.realtimeSinceStartup;
			if (realtimeSinceStartup > m_frameLastInterval + 0.5f)
			{
				float num = m_frames / (realtimeSinceStartup - m_frameLastInterval);
				m_framesAverageTick++;
				m_framesAverage += num;
				float num2 = m_framesAverage / m_framesAverageTick;
				m_statText.Length = 0;
				m_statText.AppendFormat("Fps: (Current: {0:n1}, Average: {1:n1})", num, num2);
				m_fpsText.text = m_statText.ToString();
				m_frames = 0f;
				m_frameLastInterval = realtimeSinceStartup;
			}
		}
	}

	private void CheckAndToggleFpsDisplay()
	{
		if (m_isMod1Pressed && m_isMod2Pressed && m_isMod3Pressed)
		{
			m_frames = 0f;
			m_frameLastInterval = 0f;
			m_framesAverageTick = 0f;
			m_framesAverage = 0f;
			m_displayState = !m_displayState;
			((Behaviour)m_canvas).enabled = m_displayState;
		}
	}

	private void OnToggleFpsMod1JustPressed(InputActionEventData data)
	{
		m_isMod1Pressed = true;
		CheckAndToggleFpsDisplay();
	}

	private void OnToggleFpsMod2JustPressed(InputActionEventData data)
	{
		m_isMod2Pressed = true;
		CheckAndToggleFpsDisplay();
	}

	private void OnToggleFpsMod3JustPressed(InputActionEventData data)
	{
		m_isMod3Pressed = true;
		CheckAndToggleFpsDisplay();
	}

	private void OnToggleFpsMod1JustReleased(InputActionEventData data)
	{
		m_isMod1Pressed = false;
	}

	private void OnToggleFpsMod2JustReleased(InputActionEventData data)
	{
		m_isMod2Pressed = false;
	}

	private void OnToggleFpsMod3JustReleased(InputActionEventData data)
	{
		m_isMod3Pressed = false;
	}
}
