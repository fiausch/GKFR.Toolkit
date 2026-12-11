using System;
using System.Collections;
using Aube;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class MenuHDTutorial : AbstractMenuHD
{
	private enum STATE
	{
		LIST,
		TUTO_DETAIL
	}

	[Serializable]
	private class TutorialTabs : EnumArray<TutorialItem.TUTORIAL_TYPE, Toggle>
	{
	}

	[Serializable]
	private class TutorialTabsTexts : EnumArray<TutorialItem.TUTORIAL_TYPE, TextMeshProUGUI>
	{
	}

	[Serializable]
	private class ControlsButtons : EnumArray<TutorialItem.CONTROLS_TYPE, TutorialControlsButton>
	{
	}

	[Serializable]
	private class BonusButtons : EnumArray<TutorialItem.BONUS_TYPE, TutorialBonusButton>
	{
	}

	private const int NB_BONUS_TYPE = 12;

	private const int WINDOW_SIZE = 3;

	[SerializeField]
	private TutorialTabs m_tabs;

	[SerializeField]
	private TutorialTabsTexts m_tabsTexts;

	[Header("Content")]
	[SerializeField]
	private ScrollRect m_controlsScrollRect;

	[SerializeField]
	private Canvas m_controlsListCanvas;

	[SerializeField]
	private Canvas m_bonusListCanvas;

	[SerializeField]
	private TutorialItemContainer m_tutoContainer;

	[Header("Buttons")]
	[SerializeField]
	private ControlsButtons m_controlsButtons;

	[SerializeField]
	private BonusButtons m_bonusButtons;

	[Header("Footer")]
	[SerializeField]
	private GameObject m_submitButton;

	[SerializeField]
	private InfoBox m_infoBox;

	[Header("Filters for in-game")]
	[SerializeField]
	private GameObject[] m_filters;

	private STATE m_state;

	private TutorialItem.TUTORIAL_TYPE m_tutoType;

	private TutorialItem.CONTROLS_TYPE m_selectedControls;

	private TutorialItem.BONUS_TYPE m_selectedBonus;

	private Navigation[] m_bonusListNavigations = new Navigation[12];

	private int m_centeredIndex = 3;

	public override void Init(int playerId, Camera cam)
	{
		base.Init(playerId, cam);
		m_tutoContainer.Init(this);
		InitControlsList();
		InitBonusList();
	}

	public override void Enter(bool useLastSelection)
	{
		base.Enter(useLastSelection);
		SetLocalizationTexts();
		bool active = Singleton<GameManager>.Instance.GameMode is InGameGameMode;
		for (int i = 0; i < m_filters.Length; i++)
		{
			m_filters[i].SetActive(active);
		}
		SelectButtonOnEnter((Selectable)(object)m_controlsButtons[0].Button, useLastSelection);
		SelectTabOnEnter(m_tabs[0], useLastSelection);
		((TMP_Text)m_tabsTexts[0]).text = Localization.instance.Get("MENU_TUTO_CONTROLS_TITLE");
		((TMP_Text)m_tabsTexts[1]).text = Localization.instance.Get("MENU_TUTO_BONUS_TITLE");
		((UnityEvent<bool>)(object)m_tabs[0].onValueChanged).AddListener((UnityAction<bool>)OnSelectControlsTab);
		((UnityEvent<bool>)(object)m_tabs[1].onValueChanged).AddListener((UnityAction<bool>)OnSelectBonusTab);
		m_selectedControls = TutorialItem.CONTROLS_TYPE.STEER;
		m_selectedBonus = TutorialItem.BONUS_TYPE.LASAGNA;
		SetState(STATE.LIST, TutorialItem.TUTORIAL_TYPE.CONTROLS);
		((MonoBehaviour)this).StartCoroutine(FinishEnter());
	}

	public IEnumerator FinishEnter()
	{
		yield return null;
		if (((Component)this).gameObject.activeSelf)
		{
			UpdateScrollRect();
		}
	}

	public override void Exit()
	{
		base.Exit();
		((UnityEvent<bool>)(object)m_tabs[0].onValueChanged).RemoveListener((UnityAction<bool>)OnSelectControlsTab);
		((UnityEvent<bool>)(object)m_tabs[1].onValueChanged).RemoveListener((UnityAction<bool>)OnSelectBonusTab);
	}

	public override void OnCancelAction()
	{
		if (m_state == STATE.LIST)
		{
			AskPreviousMenu(this);
		}
		else
		{
			DelayBackToList();
		}
	}

	public void OnSelectControlsItem(TutorialItem.CONTROLS_TYPE controlsType)
	{
		m_selectedControls = controlsType;
		if (m_state == STATE.TUTO_DETAIL)
		{
			m_tutoContainer.Show(PlayerGameEntities.TutoControlsItems[(int)controlsType]);
		}
		UpdateScrollRect();
	}

	public void OnSelectBonusItem(TutorialItem.BONUS_TYPE bonusType)
	{
		m_selectedBonus = bonusType;
		TutorialItem tutorialItem = PlayerGameEntities.TutoBonusItems[(int)bonusType];
		if (m_state == STATE.TUTO_DETAIL)
		{
			m_tutoContainer.Show(tutorialItem);
		}
		else
		{
			m_infoBox.SetText(Localization.instance.Get(tutorialItem.titleLocalizationKey));
		}
	}

	public void OnSubmitControls()
	{
		if (m_state != STATE.TUTO_DETAIL)
		{
			SetState(STATE.TUTO_DETAIL, TutorialItem.TUTORIAL_TYPE.CONTROLS);
			m_tutoContainer.Show(PlayerGameEntities.TutoControlsItems[(int)m_selectedControls]);
		}
	}

	public void OnSubmitBonus()
	{
		if (m_state != STATE.TUTO_DETAIL)
		{
			SetState(STATE.TUTO_DETAIL, TutorialItem.TUTORIAL_TYPE.BONUS);
			m_tutoContainer.Show(PlayerGameEntities.TutoBonusItems[(int)m_selectedBonus]);
		}
	}

	public void OnFinishHidingDetails()
	{
		SetState(STATE.LIST, m_tutoType);
	}

	private void InitControlsList()
	{
		for (int i = 0; i < m_controlsButtons.Length; i++)
		{
			m_controlsButtons[i].Init(this);
			m_controlsButtons[i].Type = (TutorialItem.CONTROLS_TYPE)i;
		}
		SetControlsListNavigation();
	}

	private void InitBonusList()
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < m_bonusListNavigations.Length; i++)
		{
			m_bonusButtons[i].Init(this);
			m_bonusButtons[i].Type = (TutorialItem.BONUS_TYPE)i;
			m_bonusListNavigations[i] = ((Selectable)m_bonusButtons[i].Button).navigation;
		}
	}

	private void SetLocalizationTexts()
	{
		for (int i = 0; i < m_controlsButtons.Length; i++)
		{
			string text = Localization.instance.Get(PlayerGameEntities.TutoControlsItems[i].titleLocalizationKey);
			((TMP_Text)m_controlsButtons[i].Label).text = text;
		}
	}

	private void SetState(STATE newState, TutorialItem.TUTORIAL_TYPE newTutoType)
	{
		bool flag = newState == STATE.LIST;
		bool flag2 = newTutoType == TutorialItem.TUTORIAL_TYPE.CONTROLS;
		((Behaviour)m_controlsListCanvas).enabled = flag & flag2;
		((Behaviour)m_bonusListCanvas).enabled = flag && !flag2;
		((Component)m_tutoContainer).gameObject.SetActive(!flag);
		m_submitButton.gameObject.SetActive(flag);
		((Component)m_infoBox).gameObject.SetActive(flag && !flag2);
		if (flag)
		{
			if (flag2)
			{
				SetControlsListNavigation();
			}
			else
			{
				SetBonusListNavigation();
				m_infoBox.SetText(Localization.instance.Get(PlayerGameEntities.TutoBonusItems[(int)m_selectedBonus].titleLocalizationKey));
			}
		}
		else if (flag2)
		{
			SetControlsDetailNavigation();
		}
		else
		{
			SetBonusDetailNavigation();
		}
		if (newTutoType != m_tutoType)
		{
			if (newTutoType == TutorialItem.TUTORIAL_TYPE.CONTROLS)
			{
				GkEventSystem.Current.SelectButton((Selectable)(object)m_controlsButtons[(int)m_selectedControls].Button);
			}
			else
			{
				GkEventSystem.Current.SelectButton((Selectable)(object)m_bonusButtons[(int)m_selectedBonus].Button);
			}
		}
		m_state = newState;
		m_tutoType = newTutoType;
	}

	private void SetControlsListNavigation()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < m_controlsButtons.Length; i++)
		{
			Navigation navigation = default;
			navigation.mode = (Mode)4;
			navigation.selectOnUp = (Selectable)(object)((i != 0) ? m_controlsButtons[i - 1].Button : m_controlsButtons[m_controlsButtons.Length - 1].Button);
			navigation.selectOnDown = (Selectable)(object)((i != m_controlsButtons.Length - 1) ? m_controlsButtons[i + 1].Button : m_controlsButtons[0].Button);
			((Selectable)m_controlsButtons[i].Button).navigation = navigation;
		}
	}

	private void SetBonusListNavigation()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < m_bonusListNavigations.Length; i++)
		{
			((Selectable)m_bonusButtons[i].Button).navigation = m_bonusListNavigations[i];
		}
	}

	private void SetControlsDetailNavigation()
	{
		SetDetailNavigation(m_controlsButtons.RawArray);
	}

	private void SetBonusDetailNavigation()
	{
		SetDetailNavigation(m_bonusButtons.RawArray);
	}

	private void SetDetailNavigation<T>(T[] buttons) where T : TutorialAbstractButton
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < buttons.Length; i++)
		{
			Navigation val = default;
			val.mode = (Mode)4;
			val.selectOnLeft = (Selectable)(object)((i != 0) ? buttons[i - 1].Button : buttons[^1].Button);
			val.selectOnRight = (Selectable)(object)((i != buttons.Length - 1) ? buttons[i + 1].Button : buttons[0].Button);
			Navigation navigation = val;
			((Selectable)buttons[i].Button).navigation = navigation;
		}
	}

	private void OnSelectControlsTab(bool value)
	{
		if (value)
		{
			SetState(m_state, TutorialItem.TUTORIAL_TYPE.CONTROLS);
		}
	}

	private void OnSelectBonusTab(bool value)
	{
		if (value)
		{
			SetState(m_state, TutorialItem.TUTORIAL_TYPE.BONUS);
		}
	}

	private void DelayBackToList()
	{
		m_tutoContainer.Hide();
	}

	private void UpdateScrollRect()
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		m_centeredIndex = ScrollRectExtensions.GetNewCenteredIndex((int)m_selectedControls, m_centeredIndex, 3);
		if (m_centeredIndex < m_controlsButtons.Length)
		{
			Vector2 localPosition = Vector2.op_Implicit(((Transform)((Component)m_controlsButtons[m_centeredIndex]).GetComponent<RectTransform>()).localPosition);
			((Transform)m_controlsScrollRect.content).localPosition = Vector2.op_Implicit(m_controlsScrollRect.GetSnapToPositionToBringChildIntoView(localPosition));
		}
	}
}
