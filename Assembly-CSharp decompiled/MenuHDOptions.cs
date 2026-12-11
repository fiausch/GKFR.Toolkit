using System;
using System.Collections.Generic;
using Aube;
using Rewired.UI.ControlMapper;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class MenuHDOptions : AbstractMenuHD
{
	private enum ITEM
	{
		LANGUAGE,
		GLOBAL_VOLUME,
		MUSIC_VOLUME,
		FX_VOLUME,
		VIBRATION,
		KEYBOARD_MAPPING,
		GRAPHICS
	}

	[Serializable]
	private class OptionItems : EnumArray<ITEM, OptionsItem>
	{
	}

	[Header("Text colors")]
	[SerializeField]
	[Range(0f, 1f)]
	private float m_selectedOpacity = 1f;

	[SerializeField]
	[Range(0f, 1f)]
	private float m_normalOpacity = 0.3f;

	[Header("Category texts")]
	[SerializeField]
	private TextMeshProUGUI m_gameCategory;

	[SerializeField]
	private TextMeshProUGUI m_audioCategory;

	[SerializeField]
	private TextMeshProUGUI m_controlsCategory;

	[SerializeField]
	private TextMeshProUGUI m_videoCategory;

	[Header("Other texts")]
	[SerializeField]
	private TextMeshProUGUI m_headerText;

	[SerializeField]
	private TextMeshProUGUI m_language;

	[SerializeField]
	private TextMeshProUGUI m_changeKeyMapping;

	[SerializeField]
	private TextMeshProUGUI m_quality;

	[Header("Selectables")]
	[SerializeField]
	private OptionItems m_items;

	[Header("Filters for in-game")]
	[SerializeField]
	private GameObject[] m_filters;

	[Header("PC specific")]
	[SerializeField]
	private InputBarButton m_validateButton;

	[SerializeField]
	private GameObject[] m_computerSpecificGameObjects;

	[SerializeField]
	private GameObject m_rootOptions;

	[SerializeField]
	private LanguageData m_customLanguageData;

	private ControlMapper m_controlMapper;

	private bool m_mappingInputs;

	private bool m_popupInput;

	private ValueSelector LanguageSelector => (ValueSelector)(object)m_items[0].UISelectable;

	private ValueSelector QualitySelector => (ValueSelector)(object)m_items[6].UISelectable;

	private UIEventHandler KeyboardMappingEventHandler => m_items[5].UIEventHandler;

	private Slider GlobalSlider
	{
		get
		{
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Expected Obj, but got Unknown
			return (Slider)m_items[1].UISelectable;
		}
	}

	private Slider MusicSlider
	{
		get
		{
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Expected Obj, but got Unknown
			return (Slider)m_items[2].UISelectable;
		}
	}

	private Slider FXSlider
	{
		get
		{
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Expected Obj, but got Unknown
			return (Slider)m_items[3].UISelectable;
		}
	}

	private Slider VibrationSlider
	{
		get
		{
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Expected Obj, but got Unknown
			return (Slider)m_items[4].UISelectable;
		}
	}

	public override void Init(int playerId, Camera cam)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Expected Obj, but got Unknown
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Expected Obj, but got Unknown
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		base.Init(playerId, cam);
		Navigation navigation = default;
		navigation.mode = (Mode)4;
		for (int i = 0; i < m_items.Length; i++)
		{
			m_items[i].Init(m_normalOpacity, m_selectedOpacity);
			navigation.selectOnUp = ((i > 0) ? m_items[i - 1].UISelectable : null);
			navigation.selectOnDown = ((i < m_items.Length - 1) ? m_items[i + 1].UISelectable : null);
			m_items[i].UISelectable.navigation = navigation;
		}
		m_controlMapper = GameObject.Find("GkControlMapper").GetComponent<ControlMapper>();
		m_controlMapper.onPopupWindowOpened += OnPopupStarted;
		m_controlMapper.onPopupWindowClosed += OnPopupClosed;
		LanguageSelector.Init(playerId, GetLanguagesNames());
		QualitySelector.Init(playerId, GetQualitySettingsNames());
	}

	public override void Enter(bool useLastSelection)
	{
		base.Enter(useLastSelection);
		for (int i = 0; i < m_items.Length; i++)
		{
			m_items[i].Enter();
		}
		EnterLanguageSelector();
		LanguageSelector.RegisterOnValueChanged(ChangeSelectedLanguage, state: true);
		EnterQualitySelector();
		QualitySelector.RegisterOnValueChanged(ChangeSelectedQuality, state: true);
		KeyboardMappingEventHandler.RegisterOnSelect(OnSelectKeyboardMapping, register: true);
		KeyboardMappingEventHandler.RegisterOnDeselect(OnDeselectKeyboardMapping, register: true);
		KeyboardMappingEventHandler.RegisterOnSubmit(OnSubmitKeyboardMapping, register: true);
		EnterVolumeSliders();
		EnterVibrationSlider();
		bool active = Singleton<GameManager>.Instance.GameMode is InGameGameMode;
		for (int j = 0; j < m_filters.Length; j++)
		{
			m_filters[j].SetActive(active);
		}
		SetLocalization();
		SelectButtonOnEnter(m_items[0].UISelectable, useLastSelection);
	}

	public override void Exit()
	{
		base.Exit();
		ExitVolumeSliders();
		ExitVibrationSlider();
		Singleton<GameOptionManager>.Instance.Save();
		LanguageSelector.RegisterOnValueChanged(ChangeSelectedLanguage, state: false);
		QualitySelector.RegisterOnValueChanged(ChangeSelectedQuality, state: false);
		KeyboardMappingEventHandler.RegisterOnSelect(OnSelectKeyboardMapping, register: false);
		KeyboardMappingEventHandler.RegisterOnDeselect(OnDeselectKeyboardMapping, register: false);
		KeyboardMappingEventHandler.RegisterOnSubmit(OnSubmitKeyboardMapping, register: false);
		for (int i = 0; i < m_items.Length; i++)
		{
			m_items[i].Exit();
		}
	}

	public override void OnCancelAction()
	{
		if (!m_popupInput)
		{
			if (!m_mappingInputs)
			{
				AskPreviousMenu(this);
			}
			else
			{
				m_controlMapper.Close(save: true);
			}
		}
	}

	private void OnPopupStarted()
	{
		m_popupInput = true;
	}

	private void OnPopupClosed()
	{
		m_popupInput = false;
	}

	private void EnterLanguageSelector()
	{
		int currentLangId = (int)Singleton<GameOptionManager>.Instance.GetCurrentLangId();
		LanguageSelector.Value = currentLangId;
		ChangeSelectedLanguage(currentLangId);
	}

	private List<string> GetLanguagesNames()
	{
		List<string> list = new List<string>();
		foreach (GameOptionManager.ELangID value in Enum.GetValues(typeof(GameOptionManager.ELangID)))
		{
			list.Add(Singleton<GameOptionManager>.Instance.GetGameLanguage(value));
		}
		return list;
	}

	private void ChangeSelectedLanguage(int languageId)
	{
		Singleton<GameOptionManager>.Instance.SetLanguage((GameOptionManager.ELangID)languageId, pSave: false);
		SetLocalization();
	}

	private void EnterQualitySelector()
	{
		int qualityLevel = QualitySettings.GetQualityLevel();
		QualitySelector.Value = GetConvertedQualityLevel(qualityLevel);
	}

	private List<string> GetQualitySettingsNames()
	{
		List<string> list = new List<string>();
		list.Resize(QualitySettings.names.Length);
		for (int i = 0; i < QualitySettings.names.Length; i++)
		{
			list[list.Count - 1 - i] = QualitySettings.names[i];
		}
		return list;
	}

	private void ChangeSelectedQuality(int qualityLevel)
	{
		QualitySettings.SetQualityLevel(GetConvertedQualityLevel(qualityLevel));
		SetQualityLocalization(qualityLevel);
	}

	private int GetConvertedQualityLevel(int qualityLevel)
	{
		return QualitySettings.names.Length - 1 - qualityLevel;
	}

	private void SetLocalization()
	{
		Localization instance = Localization.instance;
		((TMP_Text)m_headerText).text = instance.Get("MENU_OPTION");
		((TMP_Text)m_language).text = instance.Get("MENU_OPTIONS_LANGUAGE");
		((TMP_Text)m_changeKeyMapping).text = instance.Get("MENU_OPTIONS_CHANGE_KEY_MAPPING");
		SetQualityLocalization(GetConvertedQualityLevel(QualitySettings.GetQualityLevel()));
		((TMP_Text)m_gameCategory).text = instance.Get("MENU_OPTIONS_GAME_CATEGORY");
		((TMP_Text)m_audioCategory).text = instance.Get("MENU_OPTIONS_AUDIO_CATEGORY");
		((TMP_Text)m_controlsCategory).text = instance.Get("MENU_OPTIONS_CONTROLS_CATEGORY");
		((TMP_Text)m_videoCategory).text = instance.Get("MENU_OPTIONS_VIDEO_CATEGORY");
		((TMP_Text)m_items[0].TitleText).text = instance.Get("MENU_OPTIONS_LANGUAGE_TITLE");
		((TMP_Text)m_items[1].TitleText).text = instance.Get("MENU_OPTIONS_GLOBAL_VOLUME_TITLE");
		((TMP_Text)m_items[2].TitleText).text = instance.Get("MENU_OPTIONS_MUSIC_VOLUME_TITLE");
		((TMP_Text)m_items[3].TitleText).text = instance.Get("MENU_OPTIONS_FX_VOLUME_TITLE");
		((TMP_Text)m_items[4].TitleText).text = instance.Get("MENU_OPTIONS_VIBRATION_TITLE");
		((TMP_Text)m_items[5].TitleText).text = instance.Get("MENU_OPTIONS_KEY_MAPPING");
		((TMP_Text)m_items[6].TitleText).text = instance.Get("MENU_OPTIONS_GRAPHIC_QUALITY");
	}

	private void SetQualityLocalization(int qualityLevel)
	{
		Localization instance = Localization.instance;
		switch (qualityLevel)
		{
		case 0:
			((TMP_Text)m_quality).text = instance.Get("MENU_OPTIONS_GRAPHIC_VERY_LOW");
			break;
		case 1:
			((TMP_Text)m_quality).text = instance.Get("MENU_OPTIONS_GRAPHIC_LOW");
			break;
		case 2:
			((TMP_Text)m_quality).text = instance.Get("MENU_OPTIONS_GRAPHIC_MEDIUM");
			break;
		case 3:
			((TMP_Text)m_quality).text = instance.Get("MENU_OPTIONS_GRAPHIC_HIGH");
			break;
		case 4:
			((TMP_Text)m_quality).text = instance.Get("MENU_OPTIONS_GRAPHIC_VERY_HIGH");
			break;
		case 5:
			((TMP_Text)m_quality).text = instance.Get("MENU_OPTIONS_GRAPHIC_ULTRA");
			break;
		default:
			((TMP_Text)m_quality).text = QualitySettings.names[GetConvertedQualityLevel(qualityLevel)];
			break;
		}
	}

	private void EnterVolumeSliders()
	{
		GlobalSlider.value = Singleton<GameOptionManager>.Instance.GetMasterVolume();
		MusicSlider.value = Singleton<GameOptionManager>.Instance.GetMusicVolume();
		FXSlider.value = Singleton<GameOptionManager>.Instance.GetSfxVolume();
		((UnityEvent<float>)(object)GlobalSlider.onValueChanged).AddListener((UnityAction<float>)OnChangeVolumeSliders);
		((UnityEvent<float>)(object)MusicSlider.onValueChanged).AddListener((UnityAction<float>)OnChangeVolumeSliders);
		((UnityEvent<float>)(object)FXSlider.onValueChanged).AddListener((UnityAction<float>)OnChangeVolumeSliders);
	}

	private void EnterVibrationSlider()
	{
		VibrationSlider.value = Singleton<GameOptionManager>.Instance.GetVibrationIntensity();
		((UnityEvent<float>)(object)VibrationSlider.onValueChanged).AddListener((UnityAction<float>)OnChangeVibrationSlider);
	}

	private void ExitVolumeSliders()
	{
		Singleton<GameOptionManager>.Instance.SetMasterVolume(GlobalSlider.value, pSave: false);
		Singleton<GameOptionManager>.Instance.SetMusicVolume(MusicSlider.value, pSave: false);
		Singleton<GameOptionManager>.Instance.SetSfxVolume(FXSlider.value, pSave: false);
		((UnityEvent<float>)(object)GlobalSlider.onValueChanged).RemoveListener((UnityAction<float>)OnChangeVolumeSliders);
		((UnityEvent<float>)(object)MusicSlider.onValueChanged).RemoveListener((UnityAction<float>)OnChangeVolumeSliders);
		((UnityEvent<float>)(object)FXSlider.onValueChanged).RemoveListener((UnityAction<float>)OnChangeVolumeSliders);
	}

	private void ExitVibrationSlider()
	{
		Singleton<GameOptionManager>.Instance.SetVibrationIntensity(VibrationSlider.value, pSave: false);
		((UnityEvent<float>)(object)VibrationSlider.onValueChanged).RemoveListener((UnityAction<float>)OnChangeVibrationSlider);
	}

	private void OnChangeVolumeSliders(float value)
	{
		Singleton<GameOptionManager>.Instance.SetMasterVolume(GlobalSlider.value, pSave: false);
		Singleton<GameOptionManager>.Instance.SetMusicVolume(MusicSlider.value, pSave: false);
		Singleton<GameOptionManager>.Instance.SetSfxVolume(FXSlider.value, pSave: false);
	}

	private void OnChangeVibrationSlider(float value)
	{
		Singleton<GameOptionManager>.Instance.SetVibrationIntensity(VibrationSlider.value, pSave: false);
		Singleton<InputManager>.Instance.SetVibration(0, VibrationSlider.value, 0.1f);
	}

	private void OnSelectKeyboardMapping()
	{
		((Component)m_validateButton).gameObject.SetActive(true);
	}

	private void OnDeselectKeyboardMapping()
	{
		((Component)m_validateButton).gameObject.SetActive(false);
	}

	private void OnSubmitKeyboardMapping()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		m_mappingInputs = true;
		m_rootOptions.SetActive(false);
		SetControlMapperLocalization();
		m_controlMapper.onScreenClosed += OnControlMapperClosed;
		m_controlMapper.Open();
	}

	private void DisableComputerSpecificObjects()
	{
		for (int i = 0; i < m_computerSpecificGameObjects.Length; i++)
		{
			m_computerSpecificGameObjects[i].SetActive(false);
		}
	}

	private void OnControlMapperClosed()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		m_mappingInputs = false;
		m_rootOptions.SetActive(true);
		m_controlMapper.onScreenClosed -= OnControlMapperClosed;
		GkEventSystem.Current.SelectButton(m_items[5].UISelectable);
	}

	private void SetControlMapperLocalization()
	{
		Localization instance = Localization.instance;
		m_customLanguageData.yes = instance.Get("MENU_POPUP_YES");
		m_customLanguageData.no = instance.Get("MENU_POPUP_NO");
		m_customLanguageData.add = instance.Get("CONTROL_MAPPER_ADD");
		m_customLanguageData.replace = instance.Get("CONTROL_MAPPER_REPLACE");
		m_customLanguageData.remove = instance.Get("CONTROL_MAPPER_REMOVE");
		m_customLanguageData.removeControllerButtonLabel = instance.Get("CONTROL_MAPPER_REMOVE");
		m_customLanguageData.swap = instance.Get("CONTROL_MAPPER_SWAP");
		m_customLanguageData.cancel = instance.Get("MENU_INPUTBAR_CANCEL");
		m_customLanguageData.none = instance.Get("CONTROL_MAPPER_NONE");
		m_customLanguageData.okay = instance.Get("CONTROL_MAPPER_OKAY");
		m_customLanguageData.done = instance.Get("CONTROL_MAPPER_DONE");
		m_customLanguageData.doneButtonLabel = instance.Get("CONTROL_MAPPER_DONE");
		m_customLanguageData.default_ = instance.Get("CONTROL_MAPPER_DEFAULT");
		m_customLanguageData.assignControllerWindowTitle = instance.Get("CONTROL_MAPPER_ASSIGN_CONTROLLER_WINDOW_TITLE");
		m_customLanguageData.assignControllerWindowMessage = instance.Get("CONTROL_MAPPER_ASSIGN_CONTROLLER_WINDOW_MESSAGE");
		m_customLanguageData.controllerAssignmentConflictWindowTitle = instance.Get("CONTROL_MAPPER_CONTROLLER_ASSIGNEMENT_CONFLICT_TITLE");
		m_customLanguageData.controllerAssignmentConflictWindowMessage = instance.Get("CONTROL_MAPPER_CONTROLLER_ASSIGNEMENT_CONFLICT_MESSAGE");
		m_customLanguageData.elementAssignmentPrePollingWindowMessage = instance.Get("CONTROL_MAPPER_ELEMENT_ASSIGNEMENT_PRE_POLLING_MESSAGE");
		m_customLanguageData.joystickElementAssignmentPollingWindowMessage = instance.Get("CONTROL_MAPPER_JOYSTICK_ELEMENT_ASSIGNEMENT_MESSAGE");
		m_customLanguageData.keyboardElementAssignmentPollingWindowMessage = instance.Get("CONTROL_MAPPER_KEYBOARD_ELEMENT_ASSIGNEMENT_MESSAGE");
		m_customLanguageData.elementAssignmentConflictWindowMessage = instance.Get("CONTROL_MAPPER_ELEMENT_ASSIGNEMENT_CONFLICT_MESSAGE");
		m_customLanguageData.elementAlreadyInUseCanReplace = instance.Get("CONTROL_MAPPER_ELEMENT_ALREADY_IN_USE_CAN_REPLACE");
		m_customLanguageData.restoreDefaultsButtonLabel = instance.Get("CONTROL_MAPPER_RESTORE_DEFAULT_TITLE");
		m_customLanguageData.restoreDefaultsWindowTitle = instance.Get("CONTROL_MAPPER_RESTORE_DEFAULT_TITLE");
		m_customLanguageData.restoreDefaultsWindowMessage = instance.Get("CONTROL_MAPPER_RESTORE_DEFAULT_MESSAGE");
		m_customLanguageData.actionColumnLabel = instance.Get("CONTROL_MAPPER_ACTIONS_COLUMN");
		m_customLanguageData.keyboardColumnLabel = instance.Get("CONTROL_MAPPER_KEYBOARD_COLUMN");
		m_customLanguageData.controllerColumnLabel = instance.Get("CONTROL_MAPPER_CONTROLLER_COLUMN");
		m_customLanguageData.assignControllerButtonLabel = instance.Get("CONTROL_MAPPER_ASSIGN_CONTROLLER_BUTTON");
		m_controlMapper.language = m_customLanguageData;
	}
}
