using System;
using UnityEngine;

namespace Aube;

public class PlatformLoader : MonoBehaviour
{
	public enum PlatformType
	{
		STEAM,
		SWITCH,
		PS4,
		XBOXONE,
		IOS,
		ANDROID,
		EDITOR_CONSOLE
	}

	[Serializable]
	private class PlatformConfig : EnumArray<PlatformType, GameObject>
	{
	}

	[SerializeField]
	private PlatformConfig m_platformConfig = new PlatformConfig();

	[SerializeField]
	private bool m_loadAtAwake;

	public void Load()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Invalid comparison between Unknown and I4
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected I4, but got Unknown
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Invalid comparison between Unknown and I4
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Invalid comparison between Unknown and I4
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Invalid comparison between Unknown and I4
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Invalid comparison between Unknown and I4
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Invalid comparison between Unknown and I4
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Invalid comparison between Unknown and I4
		GameObject val = null;
		RuntimePlatform platform = Application.platform;
		if ((int)platform <= 13)
		{
			switch ((int)platform)
			{
			case 0:
			case 1:
			case 2:
			case 7:
				goto IL_0060;
			case 8:
				val = m_platformConfig[4];
				goto IL_00b8;
			case 3:
			case 4:
			case 5:
			case 6:
				goto IL_00b8;
			}
			if ((int)platform != 11)
			{
				if ((int)platform == 13)
				{
					goto IL_0060;
				}
			}
			else
			{
				val = m_platformConfig[5];
			}
		}
		else if ((int)platform <= 25)
		{
			if ((int)platform == 16)
			{
				goto IL_0060;
			}
			if ((int)platform == 25)
			{
				val = m_platformConfig[2];
			}
		}
		else if ((int)platform != 27)
		{
			if ((int)platform == 32)
			{
				val = m_platformConfig[1];
			}
		}
		else
		{
			val = m_platformConfig[3];
		}
		goto IL_00b8;
		IL_00b8:
		Object.Instantiate<GameObject>(val);
		return;
		IL_0060:
		val = m_platformConfig[0];
		goto IL_00b8;
	}

	protected void Awake()
	{
		if (m_loadAtAwake)
		{
			Load();
		}
	}
}
