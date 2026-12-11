using System;
using System.Collections.Generic;
using Aube;
using Rewired;
using Rewired.Data.Mapping;
using TMPro;
using UnityEngine;

public class ControllerGlyph : Aube.Singleton<ControllerGlyph>
{
	[Serializable]
	private class XboxActionsGlyphEntries : EnumArray<InputEnums.XBOX_ELEMENTS, GlyphEntry>
	{
	}

	[Serializable]
	private class PS4ActionsGlyphEntries : EnumArray<InputEnums.PS4_ELEMENTS, GlyphEntry>
	{
	}

	[Serializable]
	private class JoyConLeftActionsGlyphEntries : EnumArray<InputEnums.LEFT_JOYCON_ELEMENTS, GlyphEntry>
	{
	}

	[Serializable]
	private class JoyConRightActionsGlyphEntries : EnumArray<InputEnums.RIGHT_JOYCON_ELEMENTS, GlyphEntry>
	{
	}

	[Serializable]
	private class JoyConDualActionsGlyphEntries : EnumArray<InputEnums.DUAL_JOYCON_ELEMENTS, GlyphEntry>
	{
	}

	[Serializable]
	private class KeyboardActionsLocalizationEntries : EnumArray<InputEnums.KEYBOARD_ELEMENTS, string>
	{
	}

	[Serializable]
	private class GlyphEntry
	{
		public Sprite glyph;

		public Sprite glyphPos;

		public Sprite glyphNeg;

		public Sprite GetGlyph(AxisRange axisRange)
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected I4, but got Unknown
			switch ((int)axisRange)
			{
			case 0:
				return glyph;
			case 1:
				if (!((Object)(object)glyphPos != (Object)null))
				{
					return glyph;
				}
				return glyphPos;
			case 2:
				if (!((Object)(object)glyphNeg != (Object)null))
				{
					return glyph;
				}
				return glyphNeg;
			default:
				return null;
			}
		}
	}

	private abstract class ControllerEntry
	{
		public Controller controller;
	}

	[Serializable]
	private abstract class JoystickEntry : ControllerEntry
	{
		public TMP_SpriteAsset spriteAsset;

		public HardwareJoystickMap joystick;

		public abstract GlyphEntry[] GlyphEntries { get; }
	}

	[Serializable]
	private class XboxControllerEntry : JoystickEntry
	{
		public XboxActionsGlyphEntries glyphEntries;

		public override GlyphEntry[] GlyphEntries => glyphEntries.RawArray;
	}

	[Serializable]
	private class PS4ControllerEntry : JoystickEntry
	{
		public PS4ActionsGlyphEntries glyphEntries;

		public override GlyphEntry[] GlyphEntries => glyphEntries.RawArray;
	}

	[Serializable]
	private class JoyConLeftControllerEntry : JoystickEntry
	{
		public JoyConLeftActionsGlyphEntries glyphEntries;

		public override GlyphEntry[] GlyphEntries => glyphEntries.RawArray;
	}

	[Serializable]
	private class JoyConRightControllerEntry : JoystickEntry
	{
		public JoyConRightActionsGlyphEntries glyphEntries;

		public override GlyphEntry[] GlyphEntries => glyphEntries.RawArray;
	}

	[Serializable]
	private class JoyConDualControllerEntry : JoystickEntry
	{
		public HardwareJoystickMap handheld;

		public JoyConDualActionsGlyphEntries glyphEntries;

		public override GlyphEntry[] GlyphEntries => glyphEntries.RawArray;
	}

	[Serializable]
	private class SwitchProControllerEntry : JoystickEntry
	{
		public JoyConDualActionsGlyphEntries glyphEntries;

		public override GlyphEntry[] GlyphEntries => glyphEntries.RawArray;
	}

	[Serializable]
	private class KeyboardControllerEntry : ControllerEntry
	{
		public KeyboardActionsLocalizationEntries localizationEntries;

		public KeyboardActionsLocalizationEntries LocalizationEntries => localizationEntries;
	}

	[Serializable]
	private class ActionEnumToRewired : EnumArray<InputEnums.INPUT_ACTION, string>
	{
	}

	[Serializable]
	private class ActionEnumToAxisRange : EnumArray<InputEnums.INPUT_ACTION, AxisRange>
	{
	}

	protected const string INGAME_CATEGORY = "InGame";

	protected const string MENU_CATEGORY = "Menu";

	protected const string DEFAULT_LAYOUT = "Default";

	[Header("Actions -> RewiredAction ( -> Controllers buttons)")]
	[SerializeField]
	private ActionEnumToRewired m_actionsRewired;

	[SerializeField]
	private ActionEnumToAxisRange m_actionsAxisRange;

	[Header("Controllers buttons -> Sprites")]
	[SerializeField]
	private XboxControllerEntry m_xbox;

	[SerializeField]
	private PS4ControllerEntry m_PS4;

	[SerializeField]
	private JoyConLeftControllerEntry m_joyconLeft;

	[SerializeField]
	private JoyConRightControllerEntry m_joyconRight;

	[SerializeField]
	private JoyConDualControllerEntry m_joyconDual;

	[SerializeField]
	private SwitchProControllerEntry m_switchPro;

	[SerializeField]
	private KeyboardControllerEntry m_keyboard;

	private Controller[] m_lastActiveController = new Controller[4];

	private ControllerEntry[] m_lastControllerEntry = new ControllerEntry[4];

	private ControllerMap[] m_lastIngameControllerMap = new ControllerMap[4];

	private ControllerMap[] m_lastMenuControllerMap = new ControllerMap[4];

	public string GetTextMeshProSprite(InputEnums.INPUT_ACTION action, int playerId, out ControllerType type)
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		type = (ControllerType)2;
		if (playerId >= 4)
		{
			return "";
		}
		Player player = ReInput.players.GetPlayer(playerId);
		Controller controller = m_lastActiveController[player.id];
		ActionElementMap actionElementMap = GetActionElementMap(controller, player, action);
		if (m_lastControllerEntry[playerId] is JoystickEntry)
		{
			type = (ControllerType)2;
			JoystickEntry joystickEntry = (JoystickEntry)m_lastControllerEntry[playerId];
			Sprite glyph = joystickEntry.GlyphEntries[actionElementMap.elementIdentifierId].GetGlyph(m_actionsAxisRange[(int)action]);
			if ((Object)(object)glyph == (Object)null || (Object)(object)joystickEntry.spriteAsset == (Object)null)
			{
				return "";
			}
			return "<sprite=\"" + ((Object)joystickEntry.spriteAsset).name + "\" name=\"" + ((Object)glyph).name + "\">";
		}
		if (m_lastControllerEntry[playerId] is KeyboardControllerEntry)
		{
			type = (ControllerType)0;
			KeyboardControllerEntry keyboardControllerEntry = (KeyboardControllerEntry)m_lastControllerEntry[playerId];
			return Localization.instance.Get(keyboardControllerEntry.LocalizationEntries[actionElementMap.elementIdentifierId]);
		}
		return "";
	}

	public string GetKeyboardKeyName(int elementIdentifierId)
	{
		return Localization.instance.Get(m_keyboard.LocalizationEntries[elementIdentifierId]);
	}

	public string GetKeyboardKeyName(InputEnums.KEYBOARD_ELEMENTS keyboardElement)
	{
		return GetKeyboardKeyName((int)keyboardElement);
	}

	protected override void Awake()
	{
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0245: Expected Obj, but got Unknown
		base.Awake();
		for (int i = 0; i < 4; i++)
		{
			switch (GkUtils.GetOSPlatform())
			{
			case OSPlatform.XBoxOne:
				m_lastControllerEntry[i] = m_xbox;
				m_lastIngameControllerMap[i] = (ControllerMap)(object)ReInput.mapping.GetJoystickMapInstance(m_xbox.joystick.Guid, "InGame", "Default");
				m_lastMenuControllerMap[i] = (ControllerMap)(object)ReInput.mapping.GetJoystickMapInstance(m_xbox.joystick.Guid, "Menu", "Default");
				break;
			case OSPlatform.PS4:
				m_lastControllerEntry[i] = m_PS4;
				m_lastIngameControllerMap[i] = (ControllerMap)(object)ReInput.mapping.GetJoystickMapInstance(m_PS4.joystick.Guid, "InGame", "Default");
				m_lastMenuControllerMap[i] = (ControllerMap)(object)ReInput.mapping.GetJoystickMapInstance(m_PS4.joystick.Guid, "Menu", "Default");
				break;
			case OSPlatform.Switch:
				m_lastControllerEntry[i] = m_switchPro;
				m_lastIngameControllerMap[i] = (ControllerMap)(object)ReInput.mapping.GetJoystickMapInstance(m_switchPro.joystick.Guid, "InGame", "Default");
				m_lastMenuControllerMap[i] = (ControllerMap)(object)ReInput.mapping.GetJoystickMapInstance(m_switchPro.joystick.Guid, "Menu", "Default");
				break;
			default:
				if (i == 0)
				{
					m_lastControllerEntry[i] = m_keyboard;
					m_lastIngameControllerMap[i] = (ControllerMap)(object)ReInput.mapping.GetKeyboardMapInstance("InGame", "Default");
					m_lastMenuControllerMap[i] = (ControllerMap)(object)ReInput.mapping.GetKeyboardMapInstance("Menu", "Default");
				}
				else
				{
					m_lastControllerEntry[i] = m_xbox;
					m_lastIngameControllerMap[i] = (ControllerMap)(object)ReInput.mapping.GetJoystickMapInstance(m_xbox.joystick.Guid, "InGame", "Default");
					m_lastMenuControllerMap[i] = (ControllerMap)(object)ReInput.mapping.GetJoystickMapInstance(m_xbox.joystick.Guid, "Menu", "Default");
				}
				break;
			}
			ReInput.players.GetPlayer(i).controllers.AddLastActiveControllerChangedDelegate((PlayerActiveControllerChangedDelegate)OnLastActiveControllerChanged);
		}
		ReInput.ControllerConnectedEvent += OnControllerConnectedEvent;
	}

	private ActionElementMap GetActionElementMap(Controller controller, Player player, InputEnums.INPUT_ACTION action)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Invalid comparison between Unknown and I4
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		InputAction action2 = ReInput.mapping.GetAction(m_actionsRewired[(int)action]);
		AxisRange val = m_actionsAxisRange[(int)action];
		if ((int)val != 0)
		{
			Pole val2 = (Pole)((int)val != 1);
			foreach (ActionElementMap item in GetActionElementMapsForController(action2.id, controller, player))
			{
				if (item.axisContribution == val2)
				{
					return item;
				}
			}
		}
		return GetFirstActionElementMapForController(action2.id, controller, player);
	}

	private Controller GetCurrentController(Player player)
	{
		return player.controllers.GetLastActiveController((ControllerType)2);
	}

	private ControllerEntry GetCurrentControllerEntry(Controller controller, int playerId)
	{
		if (controller == null)
		{
			return m_lastControllerEntry[playerId];
		}
		if ((object)controller == ReInput.controllers.Keyboard)
		{
			return m_keyboard;
		}
		if (controller.hardwareTypeGuid == m_PS4.joystick.Guid)
		{
			return m_PS4;
		}
		if (controller.hardwareTypeGuid == m_joyconLeft.joystick.Guid)
		{
			return m_joyconLeft;
		}
		if (controller.hardwareTypeGuid == m_joyconRight.joystick.Guid)
		{
			return m_joyconRight;
		}
		if (controller.hardwareTypeGuid == m_joyconDual.joystick.Guid || controller.hardwareTypeGuid == m_joyconDual.handheld.Guid)
		{
			return m_joyconDual;
		}
		if (controller.hardwareTypeGuid == m_switchPro.joystick.Guid)
		{
			return m_switchPro;
		}
		return m_xbox;
	}

	private IEnumerable<ActionElementMap> GetActionElementMapsForController(int actionId, Controller controller, Player player)
	{
		if (controller != null)
		{
			IEnumerable<ActionElementMap> enumerable = player.controllers.maps.ElementMapsWithAction(controller, actionId, true);
			if (enumerable != null)
			{
				return enumerable;
			}
		}
		ActionElementMap[] elementMapsWithAction = m_lastIngameControllerMap[player.id].GetElementMapsWithAction(actionId);
		if (elementMapsWithAction != null && elementMapsWithAction.Length != 0)
		{
			return elementMapsWithAction;
		}
		return m_lastMenuControllerMap[player.id].GetElementMapsWithAction(actionId);
	}

	private ActionElementMap GetFirstActionElementMapForController(int actionId, Controller controller, Player player)
	{
		if (controller != null)
		{
			ActionElementMap firstElementMapWithAction = player.controllers.maps.GetFirstElementMapWithAction(controller, actionId, true);
			if (firstElementMapWithAction != null)
			{
				return firstElementMapWithAction;
			}
		}
		return m_lastIngameControllerMap[player.id].GetFirstElementMapWithAction(actionId) ?? m_lastMenuControllerMap[player.id].GetFirstElementMapWithAction(actionId);
	}

	private void OnLastActiveControllerChanged(Player player, Controller controller)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Invalid comparison between Unknown and I4
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Invalid comparison between Unknown and I4
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		if (controller != null && (int)controller.type != 1)
		{
			m_lastActiveController[player.id] = controller;
			m_lastControllerEntry[player.id] = GetCurrentControllerEntry(controller, player.id);
			if ((int)controller.type == 2)
			{
				Guid guid = ((JoystickEntry)m_lastControllerEntry[player.id]).joystick.Guid;
				m_lastIngameControllerMap[player.id] = (ControllerMap)(object)ReInput.mapping.GetJoystickMapInstance(guid, "InGame", "Default");
				m_lastMenuControllerMap[player.id] = (ControllerMap)(object)ReInput.mapping.GetJoystickMapInstance(guid, "Menu", "Default");
			}
			else if ((int)controller.type == 0)
			{
				m_lastIngameControllerMap[player.id] = (ControllerMap)(object)ReInput.mapping.GetKeyboardMapInstance("InGame", "Default");
				m_lastMenuControllerMap[player.id] = (ControllerMap)(object)ReInput.mapping.GetKeyboardMapInstance("Menu", "Default");
			}
		}
	}

	private void OnControllerConnectedEvent(ControllerStatusChangedEventArgs args)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)args.controllerType != 2)
		{
			return;
		}
		for (int i = 0; i < 4; i++)
		{
			if (ReInput.controllers.IsControllerAssignedToPlayer((ControllerType)2, args.controllerId, i))
			{
				OnLastActiveControllerChanged(ReInput.players.GetPlayer(i), args.controller);
				break;
			}
		}
	}
}
