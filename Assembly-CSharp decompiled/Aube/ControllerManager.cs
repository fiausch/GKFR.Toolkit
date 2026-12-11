using System;

namespace Aube;

public abstract class ControllerManager : Singleton<ControllerManager>
{
	public class ControllerArg
	{
		public enum JoyconStyle
		{
			None = 0,
			FullKey = 1,
			Handheld = 2,
			JoyDual = 4,
			JoyLeft = 8,
			JoyRight = 0x10,
			Invalid = 0x20
		}

		private bool m_lockUnityThreads;

		public bool LockUnityThreads
		{
			get
			{
				return m_lockUnityThreads;
			}
			set
			{
				m_lockUnityThreads = value;
			}
		}

		public ControllerArg(bool enableExplainText = false, bool enableIdentificationColor = false, bool enableLeftJustify = true, bool enablePermitJoyDual = true, bool enableSingleMode = false, bool enableTakeOverConnection = true, byte[,] identificationColors = null, byte playerCountMax = 4, byte playerCountMin = 1, JoyconStyle npadStyle = JoyconStyle.JoyDual, bool lockUnityThreads = true, Tuple<string, int>[] explainText = null)
		{
		}

		public ControllerArg(byte playerCountMax, byte playerCountMin, JoyconStyle npadStyle, bool lockUnityThreads)
		{
		}
	}

	protected bool m_lockUnityThreadsForSwitchApplet = true;

	protected bool m_enableSingleModeForSwitchApplet;

	private bool m_npadStyleSupportedForSwitchApplet = true;

	private bool m_cancelledByUser;

	public bool CancelledByUser
	{
		get
		{
			return m_cancelledByUser;
		}
		set
		{
			m_cancelledByUser = value;
		}
	}

	public bool NpadStyleSupportedForSwitchApplet
	{
		get
		{
			return m_npadStyleSupportedForSwitchApplet;
		}
		set
		{
			m_npadStyleSupportedForSwitchApplet = value;
		}
	}

	public bool LockUnityThreadsForSwitchApplet
	{
		get
		{
			return m_lockUnityThreadsForSwitchApplet;
		}
		set
		{
			m_lockUnityThreadsForSwitchApplet = value;
		}
	}

	public bool EnableSingleModeForSwitchApplet
	{
		get
		{
			return m_enableSingleModeForSwitchApplet;
		}
		set
		{
			m_enableSingleModeForSwitchApplet = value;
		}
	}

	public abstract void Initialize(Action<bool> initCallback);

	public abstract void ShowControllerPrompt(ControllerArg arg);

	public abstract void OnControllerDisconnected(object obj);

	public void SetSwitchArgs(bool lockUnityThreads = true, bool enableSingleMode = false)
	{
		m_lockUnityThreadsForSwitchApplet = lockUnityThreads;
		m_enableSingleModeForSwitchApplet = enableSingleMode;
	}
}
