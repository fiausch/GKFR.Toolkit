using System;
using System.IO;
using Rewired;
using UnityEngine;
using UnityEngine.UI;

public class VersionDisplay : MonoBehaviour
{
	[SerializeField]
	private int major;

	[SerializeField]
	private int minor;

	[SerializeField]
	private int build;

	[SerializeField]
	private int revision;

	[SerializeField]
	private string rewiredAction = "ToggleVersion";

	[SerializeField]
	private string rewiredActionMod1 = "ToggleVersionMod1";

	[SerializeField]
	private string rewiredActionMod2 = "ToggleVersionMod2";

	private GameObject m_textGo;

	private bool m_isMod1Pressed;

	private bool m_isMod2Pressed;

	private string m_version => string.Format("v {0}.{1:D2}<color=grey>.{2}.{3}</color>", new object[4] { major, minor, build, revision });

	private void Awake()
	{
		Object.DontDestroyOnLoad((Object)(object)this);
		TextAsset val = Resources.Load<TextAsset>("Version");
		if ((Object)(object)val != (Object)null)
		{
			using StringReader stringReader = new StringReader(val.text);
			string str;
			if ((str = stringReader.ReadLine()) != null)
			{
				major = str.ToInteger();
			}
			if ((str = stringReader.ReadLine()) != null)
			{
				minor = str.ToInteger();
			}
			if ((str = stringReader.ReadLine()) != null)
			{
				build = str.ToInteger();
			}
			if ((str = stringReader.ReadLine()) != null)
			{
				revision = str.ToInteger();
			}
		}
		Text componentInChildren = ((Component)this).GetComponentInChildren<Text>();
		m_textGo = ((Component)componentInChildren).gameObject;
		componentInChildren.text = m_version;
		m_textGo.SetActive(false);
	}

	private void OnDestroy()
	{
		if (ReInput.isReady)
		{
			Player player = ReInput.players.GetPlayer(0);
			player.RemoveInputEventDelegate((Action<InputActionEventData>)OnToggleVersionDisplay);
			player.RemoveInputEventDelegate((Action<InputActionEventData>)OnToggleVersionMod1JustPressed);
			player.RemoveInputEventDelegate((Action<InputActionEventData>)OnToggleVersionMod1JustReleased);
			player.RemoveInputEventDelegate((Action<InputActionEventData>)OnToggleVersionMod2JustPressed);
			player.RemoveInputEventDelegate((Action<InputActionEventData>)OnToggleVersionMod2JustReleased);
		}
	}

	private void Start()
	{
		Player player = ReInput.players.GetPlayer(0);
		player.AddInputEventDelegate((Action<InputActionEventData>)OnToggleVersionDisplay, (UpdateLoopType)0, (InputActionEventType)3, rewiredAction);
		player.AddInputEventDelegate((Action<InputActionEventData>)OnToggleVersionMod1JustPressed, (UpdateLoopType)0, (InputActionEventType)3, rewiredActionMod1);
		player.AddInputEventDelegate((Action<InputActionEventData>)OnToggleVersionMod1JustReleased, (UpdateLoopType)0, (InputActionEventType)4, rewiredActionMod1);
		player.AddInputEventDelegate((Action<InputActionEventData>)OnToggleVersionMod2JustPressed, (UpdateLoopType)0, (InputActionEventType)3, rewiredActionMod2);
		player.AddInputEventDelegate((Action<InputActionEventData>)OnToggleVersionMod2JustReleased, (UpdateLoopType)0, (InputActionEventType)4, rewiredActionMod2);
	}

	private void OnToggleVersionMod1JustPressed(InputActionEventData data)
	{
		m_isMod1Pressed = true;
	}

	private void OnToggleVersionMod1JustReleased(InputActionEventData data)
	{
		m_isMod1Pressed = false;
	}

	private void OnToggleVersionMod2JustPressed(InputActionEventData data)
	{
		m_isMod2Pressed = true;
	}

	private void OnToggleVersionMod2JustReleased(InputActionEventData data)
	{
		m_isMod2Pressed = false;
	}

	private void OnToggleVersionDisplay(InputActionEventData data)
	{
		if (m_isMod1Pressed && m_isMod2Pressed)
		{
			m_textGo.SetActive(!m_textGo.activeSelf);
		}
	}
}
