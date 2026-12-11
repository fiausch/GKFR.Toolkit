using System;
using System.Collections.Generic;
using UnityEngine;

namespace Rewired.UI.ControlMapper;

public class LanguageData : ScriptableObject
{
	[Serializable]
	private class CustomEntry
	{
		public string key;

		public string value;

		public CustomEntry()
		{
		}

		public CustomEntry(string key, string value)
		{
			this.key = key;
			this.value = value;
		}

		public static Dictionary<string, string> ToDictionary(CustomEntry[] array)
		{
			if (array == null)
			{
				return new Dictionary<string, string>();
			}
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i] != null && !string.IsNullOrEmpty(array[i].key) && !string.IsNullOrEmpty(array[i].value))
				{
					if (dictionary.ContainsKey(array[i].key))
					{
						Debug.LogError((object)("Key \"" + array[i].key + "\" is already in dictionary!"));
					}
					else
					{
						dictionary.Add(array[i].key, array[i].value);
					}
				}
			}
			return dictionary;
		}
	}

	[SerializeField]
	private string _yes = "Yes";

	[SerializeField]
	private string _no = "No";

	[SerializeField]
	private string _add = "Add";

	[SerializeField]
	private string _replace = "Replace";

	[SerializeField]
	private string _remove = "Remove";

	[SerializeField]
	private string _swap = "Swap";

	[SerializeField]
	private string _cancel = "Cancel";

	[SerializeField]
	private string _none = "None";

	[SerializeField]
	private string _okay = "Okay";

	[SerializeField]
	private string _done = "Done";

	[SerializeField]
	private string _default = "Default";

	[SerializeField]
	private string _assignControllerWindowTitle = "Choose Controller";

	[SerializeField]
	private string _assignControllerWindowMessage = "Press any button or move an axis on the controller you would like to use.";

	[SerializeField]
	private string _controllerAssignmentConflictWindowTitle = "Controller Assignment";

	[SerializeField]
	[Tooltip("{0} = Joystick Name\n{1} = Other Player Name\n{2} = This Player Name")]
	private string _controllerAssignmentConflictWindowMessage = "{0} is already assigned to {1}. Do you want to assign this controller to {2} instead?";

	[SerializeField]
	private string _elementAssignmentPrePollingWindowMessage = "First center or zero all sticks and axes and press any button or wait for the timer to finish.";

	[SerializeField]
	[Tooltip("{0} = Action Name")]
	private string _joystickElementAssignmentPollingWindowMessage = "Now press a button or move an axis to assign it to {0}.";

	[SerializeField]
	[Tooltip("This text is only displayed when split-axis fields have been disabled and the user clicks on the full-axis field. Button/key/D-pad input cannot be assigned to a full-axis field.\n{0} = Action Name")]
	private string _joystickElementAssignmentPollingWindowMessage_fullAxisFieldOnly = "Now move an axis to assign it to {0}.";

	[SerializeField]
	[Tooltip("{0} = Action Name")]
	private string _keyboardElementAssignmentPollingWindowMessage = "Press a key to assign it to {0}. Modifier keys may also be used. To assign a modifier key alone, hold it down for 1 second.";

	[SerializeField]
	[Tooltip("{0} = Action Name")]
	private string _mouseElementAssignmentPollingWindowMessage = "Press a mouse button or move an axis to assign it to {0}.";

	[SerializeField]
	[Tooltip("This text is only displayed when split-axis fields have been disabled and the user clicks on the full-axis field. Button/key/D-pad input cannot be assigned to a full-axis field.\n{0} = Action Name")]
	private string _mouseElementAssignmentPollingWindowMessage_fullAxisFieldOnly = "Move an axis to assign it to {0}.";

	[SerializeField]
	private string _elementAssignmentConflictWindowMessage = "Assignment Conflict";

	[SerializeField]
	[Tooltip("{0} = Element Name")]
	private string _elementAlreadyInUseBlocked = "{0} is already in use cannot be replaced.";

	[SerializeField]
	[Tooltip("{0} = Element Name")]
	private string _elementAlreadyInUseCanReplace = "{0} is already in use. Do you want to replace it?";

	[SerializeField]
	[Tooltip("{0} = Element Name")]
	private string _elementAlreadyInUseCanReplace_conflictAllowed = "{0} is already in use. Do you want to replace it? You may also choose to add the assignment anyway.";

	[SerializeField]
	private string _mouseAssignmentConflictWindowTitle = "Mouse Assignment";

	[SerializeField]
	[Tooltip("{0} = Other Player Name\n{1} = This Player Name")]
	private string _mouseAssignmentConflictWindowMessage = "The mouse is already assigned to {0}. Do you want to assign the mouse to {1} instead?";

	[SerializeField]
	private string _calibrateControllerWindowTitle = "Calibrate Controller";

	[SerializeField]
	private string _calibrateAxisStep1WindowTitle = "Calibrate Zero";

	[SerializeField]
	[Tooltip("{0} = Axis Name")]
	private string _calibrateAxisStep1WindowMessage = "Center or zero {0} and press any button or wait for the timer to finish.";

	[SerializeField]
	private string _calibrateAxisStep2WindowTitle = "Calibrate Range";

	[SerializeField]
	[Tooltip("{0} = Axis Name")]
	private string _calibrateAxisStep2WindowMessage = "Move {0} through its entire range then press any button or wait for the timer to finish.";

	[SerializeField]
	private string _inputBehaviorSettingsWindowTitle = "Sensitivity Settings";

	[SerializeField]
	private string _restoreDefaultsWindowTitle = "Restore Defaults";

	[SerializeField]
	[Tooltip("Message for a single player game.")]
	private string _restoreDefaultsWindowMessage_onePlayer = "This will restore the default input configuration. Are you sure you want to do this?";

	[SerializeField]
	[Tooltip("Message for a multi-player game.")]
	private string _restoreDefaultsWindowMessage_multiPlayer = "This will restore the default input configuration for all players. Are you sure you want to do this?";

	[SerializeField]
	private string _actionColumnLabel = "Actions";

	[SerializeField]
	private string _keyboardColumnLabel = "Keyboard";

	[SerializeField]
	private string _mouseColumnLabel = "Mouse";

	[SerializeField]
	private string _controllerColumnLabel = "Controller";

	[SerializeField]
	private string _removeControllerButtonLabel = "Remove";

	[SerializeField]
	private string _calibrateControllerButtonLabel = "Calibrate";

	[SerializeField]
	private string _assignControllerButtonLabel = "Assign Controller";

	[SerializeField]
	private string _inputBehaviorSettingsButtonLabel = "Sensitivity";

	[SerializeField]
	private string _doneButtonLabel = "Done";

	[SerializeField]
	private string _restoreDefaultsButtonLabel = "Restore Defaults";

	[SerializeField]
	private string _playersGroupLabel = "Players:";

	[SerializeField]
	private string _controllerSettingsGroupLabel = "Controller:";

	[SerializeField]
	private string _assignedControllersGroupLabel = "Assigned Controllers:";

	[SerializeField]
	private string _settingsGroupLabel = "Settings:";

	[SerializeField]
	private string _mapCategoriesGroupLabel = "Categories:";

	[SerializeField]
	private string _calibrateWindow_deadZoneSliderLabel = "Dead Zone:";

	[SerializeField]
	private string _calibrateWindow_zeroSliderLabel = "Zero:";

	[SerializeField]
	private string _calibrateWindow_sensitivitySliderLabel = "Sensitivity:";

	[SerializeField]
	private string _calibrateWindow_invertToggleLabel = "Invert";

	[SerializeField]
	private string _calibrateWindow_calibrateButtonLabel = "Calibrate";

	[SerializeField]
	private CustomEntry[] _customEntries;

	private bool _initialized;

	private Dictionary<string, string> customDict;

	public string yes
	{
		get
		{
			return _yes;
		}
		set
		{
			_yes = value;
		}
	}

	public string no
	{
		get
		{
			return _no;
		}
		set
		{
			_no = value;
		}
	}

	public string add
	{
		get
		{
			return _add;
		}
		set
		{
			_add = value;
		}
	}

	public string replace
	{
		get
		{
			return _replace;
		}
		set
		{
			_replace = value;
		}
	}

	public string remove
	{
		get
		{
			return _remove;
		}
		set
		{
			_remove = value;
		}
	}

	public string swap
	{
		get
		{
			return _swap;
		}
		set
		{
			_swap = value;
		}
	}

	public string cancel
	{
		get
		{
			return _cancel;
		}
		set
		{
			_cancel = value;
		}
	}

	public string none
	{
		get
		{
			return _none;
		}
		set
		{
			_none = value;
		}
	}

	public string okay
	{
		get
		{
			return _okay;
		}
		set
		{
			_okay = value;
		}
	}

	public string done
	{
		get
		{
			return _done;
		}
		set
		{
			_done = value;
		}
	}

	public string default_
	{
		get
		{
			return _default;
		}
		set
		{
			_default = value;
		}
	}

	public string assignControllerWindowTitle
	{
		get
		{
			return _assignControllerWindowTitle;
		}
		set
		{
			_assignControllerWindowTitle = value;
		}
	}

	public string assignControllerWindowMessage
	{
		get
		{
			return _assignControllerWindowMessage;
		}
		set
		{
			_assignControllerWindowMessage = value;
		}
	}

	public string controllerAssignmentConflictWindowTitle
	{
		get
		{
			return _controllerAssignmentConflictWindowTitle;
		}
		set
		{
			_controllerAssignmentConflictWindowTitle = value;
		}
	}

	public string controllerAssignmentConflictWindowMessage
	{
		get
		{
			return _controllerAssignmentConflictWindowMessage;
		}
		set
		{
			_controllerAssignmentConflictWindowMessage = value;
		}
	}

	public string elementAssignmentPrePollingWindowMessage
	{
		get
		{
			return _elementAssignmentPrePollingWindowMessage;
		}
		set
		{
			_elementAssignmentPrePollingWindowMessage = value;
		}
	}

	public string elementAssignmentConflictWindowMessage
	{
		get
		{
			return _elementAssignmentConflictWindowMessage;
		}
		set
		{
			_elementAssignmentConflictWindowMessage = value;
		}
	}

	public string mouseAssignmentConflictWindowTitle
	{
		get
		{
			return _mouseAssignmentConflictWindowTitle;
		}
		set
		{
			_mouseAssignmentConflictWindowTitle = value;
		}
	}

	public string calibrateControllerWindowTitle
	{
		get
		{
			return _calibrateControllerWindowTitle;
		}
		set
		{
			_calibrateControllerWindowTitle = value;
		}
	}

	public string calibrateAxisStep1WindowTitle
	{
		get
		{
			return _calibrateAxisStep1WindowTitle;
		}
		set
		{
			_calibrateAxisStep1WindowTitle = value;
		}
	}

	public string calibrateAxisStep2WindowTitle
	{
		get
		{
			return _calibrateAxisStep2WindowTitle;
		}
		set
		{
			_calibrateAxisStep2WindowTitle = value;
		}
	}

	public string inputBehaviorSettingsWindowTitle
	{
		get
		{
			return _inputBehaviorSettingsWindowTitle;
		}
		set
		{
			_inputBehaviorSettingsWindowTitle = value;
		}
	}

	public string restoreDefaultsWindowTitle
	{
		get
		{
			return _restoreDefaultsWindowTitle;
		}
		set
		{
			_restoreDefaultsWindowTitle = value;
		}
	}

	public string actionColumnLabel
	{
		get
		{
			return _actionColumnLabel;
		}
		set
		{
			_actionColumnLabel = value;
		}
	}

	public string keyboardColumnLabel
	{
		get
		{
			return _keyboardColumnLabel;
		}
		set
		{
			_keyboardColumnLabel = value;
		}
	}

	public string mouseColumnLabel
	{
		get
		{
			return _mouseColumnLabel;
		}
		set
		{
			_mouseColumnLabel = value;
		}
	}

	public string controllerColumnLabel
	{
		get
		{
			return _controllerColumnLabel;
		}
		set
		{
			_controllerColumnLabel = value;
		}
	}

	public string removeControllerButtonLabel
	{
		get
		{
			return _removeControllerButtonLabel;
		}
		set
		{
			_removeControllerButtonLabel = value;
		}
	}

	public string calibrateControllerButtonLabel
	{
		get
		{
			return _calibrateControllerButtonLabel;
		}
		set
		{
			_calibrateControllerButtonLabel = value;
		}
	}

	public string assignControllerButtonLabel
	{
		get
		{
			return _assignControllerButtonLabel;
		}
		set
		{
			_assignControllerButtonLabel = value;
		}
	}

	public string inputBehaviorSettingsButtonLabel
	{
		get
		{
			return _inputBehaviorSettingsButtonLabel;
		}
		set
		{
			_inputBehaviorSettingsButtonLabel = value;
		}
	}

	public string doneButtonLabel
	{
		get
		{
			return _doneButtonLabel;
		}
		set
		{
			_doneButtonLabel = value;
		}
	}

	public string restoreDefaultsButtonLabel
	{
		get
		{
			return _restoreDefaultsButtonLabel;
		}
		set
		{
			_restoreDefaultsButtonLabel = value;
		}
	}

	public string controllerSettingsGroupLabel
	{
		get
		{
			return _controllerSettingsGroupLabel;
		}
		set
		{
			_controllerSettingsGroupLabel = value;
		}
	}

	public string playersGroupLabel
	{
		get
		{
			return _playersGroupLabel;
		}
		set
		{
			_playersGroupLabel = value;
		}
	}

	public string assignedControllersGroupLabel
	{
		get
		{
			return _assignedControllersGroupLabel;
		}
		set
		{
			_assignedControllersGroupLabel = value;
		}
	}

	public string settingsGroupLabel
	{
		get
		{
			return _settingsGroupLabel;
		}
		set
		{
			_settingsGroupLabel = value;
		}
	}

	public string mapCategoriesGroupLabel
	{
		get
		{
			return _mapCategoriesGroupLabel;
		}
		set
		{
			_mapCategoriesGroupLabel = value;
		}
	}

	public string joystickElementAssignmentPollingWindowMessage
	{
		get
		{
			return _joystickElementAssignmentPollingWindowMessage;
		}
		set
		{
			_joystickElementAssignmentPollingWindowMessage = value;
		}
	}

	public string keyboardElementAssignmentPollingWindowMessage
	{
		get
		{
			return _keyboardElementAssignmentPollingWindowMessage;
		}
		set
		{
			_keyboardElementAssignmentPollingWindowMessage = value;
		}
	}

	public string elementAlreadyInUseCanReplace
	{
		get
		{
			return _elementAlreadyInUseCanReplace;
		}
		set
		{
			_elementAlreadyInUseCanReplace = value;
		}
	}

	public string restoreDefaultsWindowMessage
	{
		get
		{
			if (ReInput.players.playerCount > 1)
			{
				return _restoreDefaultsWindowMessage_multiPlayer;
			}
			return _restoreDefaultsWindowMessage_onePlayer;
		}
		set
		{
			_restoreDefaultsWindowMessage_multiPlayer = value;
			_restoreDefaultsWindowMessage_onePlayer = value;
		}
	}

	public string calibrateWindow_deadZoneSliderLabel => _calibrateWindow_deadZoneSliderLabel;

	public string calibrateWindow_zeroSliderLabel => _calibrateWindow_zeroSliderLabel;

	public string calibrateWindow_sensitivitySliderLabel => _calibrateWindow_sensitivitySliderLabel;

	public string calibrateWindow_invertToggleLabel => _calibrateWindow_invertToggleLabel;

	public string calibrateWindow_calibrateButtonLabel => _calibrateWindow_calibrateButtonLabel;

	public void Initialize()
	{
		if (!_initialized)
		{
			customDict = CustomEntry.ToDictionary(_customEntries);
			_initialized = true;
		}
	}

	public string GetCustomEntry(string key)
	{
		if (string.IsNullOrEmpty(key))
		{
			return string.Empty;
		}
		if (!customDict.TryGetValue(key, out var value))
		{
			return string.Empty;
		}
		return value;
	}

	public bool ContainsCustomEntryKey(string key)
	{
		if (string.IsNullOrEmpty(key))
		{
			return false;
		}
		return customDict.ContainsKey(key);
	}

	public string GetControllerAssignmentConflictWindowMessage(string joystickName, string otherPlayerName, string currentPlayerName)
	{
		return string.Format(_controllerAssignmentConflictWindowMessage, joystickName, otherPlayerName, currentPlayerName);
	}

	public string GetJoystickElementAssignmentPollingWindowMessage(string actionName)
	{
		return string.Format(_joystickElementAssignmentPollingWindowMessage, actionName);
	}

	public string GetJoystickElementAssignmentPollingWindowMessage_FullAxisFieldOnly(string actionName)
	{
		return string.Format(_joystickElementAssignmentPollingWindowMessage_fullAxisFieldOnly, actionName);
	}

	public string GetKeyboardElementAssignmentPollingWindowMessage(string actionName)
	{
		return string.Format(_keyboardElementAssignmentPollingWindowMessage, actionName);
	}

	public string GetMouseElementAssignmentPollingWindowMessage(string actionName)
	{
		return string.Format(_mouseElementAssignmentPollingWindowMessage, actionName);
	}

	public string GetMouseElementAssignmentPollingWindowMessage_FullAxisFieldOnly(string actionName)
	{
		return string.Format(_mouseElementAssignmentPollingWindowMessage_fullAxisFieldOnly, actionName);
	}

	public string GetElementAlreadyInUseBlocked(string elementName)
	{
		return string.Format(_elementAlreadyInUseBlocked, elementName);
	}

	public string GetElementAlreadyInUseCanReplace(string elementName, bool allowConflicts)
	{
		if (!allowConflicts)
		{
			return string.Format(_elementAlreadyInUseCanReplace, elementName);
		}
		return string.Format(_elementAlreadyInUseCanReplace_conflictAllowed, elementName);
	}

	public string GetMouseAssignmentConflictWindowMessage(string otherPlayerName, string thisPlayerName)
	{
		return string.Format(_mouseAssignmentConflictWindowMessage, otherPlayerName, thisPlayerName);
	}

	public string GetCalibrateAxisStep1WindowMessage(string axisName)
	{
		return string.Format(_calibrateAxisStep1WindowMessage, axisName);
	}

	public string GetCalibrateAxisStep2WindowMessage(string axisName)
	{
		return string.Format(_calibrateAxisStep2WindowMessage, axisName);
	}
}
