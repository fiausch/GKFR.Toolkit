using System;
using Aube;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class MenuHDModeSelect : AbstractMenuHD
{
	private enum BUTTON
	{
		SINGLE_RACE,
		GRAND_PRIX,
		TIME_TRIAL
	}

	private enum TAB
	{
		EASY,
		MEDIUM,
		HARD
	}

	[Serializable]
	private class ButtonsArray : EnumArray<BUTTON, Button>
	{
	}

	[Serializable]
	private class TabArray : EnumArray<TAB, Toggle>
	{
	}

	[SerializeField]
	private ButtonsArray m_buttons;

	[SerializeField]
	private TabArray m_tabs;

	private bool m_timeTrialLock;

	private Toggle m_lastTabOn;

	public void OnSelect50cc(bool on)
	{
		if (on)
		{
			Singleton<GameConfigurator>.Instance.Difficulty = Difficulty.EASY;
		}
	}

	public void OnSelect100cc(bool on)
	{
		if (on)
		{
			Singleton<GameConfigurator>.Instance.Difficulty = Difficulty.NORMAL;
		}
	}

	public void OnSelect150cc(bool on)
	{
		if (on)
		{
			Singleton<GameConfigurator>.Instance.Difficulty = Difficulty.HARD;
		}
	}

	public void OnSelectSingleRace()
	{
		if (m_timeTrialLock)
		{
			TimeTrialUnlock();
		}
		Singleton<GameConfigurator>.Instance.GameModeType = E_GameModeType.SINGLE;
	}

	public void OnSelectGrandPrix()
	{
		if (m_timeTrialLock)
		{
			TimeTrialUnlock();
		}
		Singleton<GameConfigurator>.Instance.GameModeType = E_GameModeType.CHAMPIONSHIP;
	}

	public void OnSelectTimeTrial()
	{
		TimeTrialLock();
		Singleton<GameConfigurator>.Instance.GameModeType = E_GameModeType.TIME_TRIAL;
	}

	public override void Init(int playerId, Camera cam)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Expected Obj, but got Unknown
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Expected Obj, but got Unknown
		base.Init(playerId, cam);
		((UnityEvent)m_buttons[0].onClick).AddListener((UnityAction)OnSelectSingleRace);
		((UnityEvent)m_buttons[1].onClick).AddListener((UnityAction)OnSelectGrandPrix);
		((UnityEvent)m_buttons[2].onClick).AddListener((UnityAction)OnSelectTimeTrial);
		((UnityEvent<bool>)(object)m_tabs[0].onValueChanged).AddListener((UnityAction<bool>)OnSelect50cc);
		((UnityEvent<bool>)(object)m_tabs[1].onValueChanged).AddListener((UnityAction<bool>)OnSelect100cc);
		((UnityEvent<bool>)(object)m_tabs[2].onValueChanged).AddListener((UnityAction<bool>)OnSelect150cc);
	}

	private void TimeTrialLock()
	{
		for (int i = 0; i < m_tabs.Length; i++)
		{
			Toggle val = m_tabs[i];
			((Selectable)val).interactable = false;
			if (val.isOn)
			{
				m_lastTabOn = val;
			}
		}
		GkEventSystem.Current.SelectTab(m_tabs[2]);
		m_timeTrialLock = true;
	}

	private void TimeTrialUnlock()
	{
		for (int i = 0; i < m_tabs.Length; i++)
		{
			((Selectable)m_tabs[i]).interactable = true;
		}
		GkEventSystem.Current.SelectTab(m_lastTabOn);
		m_timeTrialLock = false;
	}
}
