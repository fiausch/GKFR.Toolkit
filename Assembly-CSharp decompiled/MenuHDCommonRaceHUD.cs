using System;
using Aube.Relays;
using TMPro;
using UnityEngine;

public class MenuHDCommonRaceHUD : AbstractMenuHD
{
	[SerializeField]
	private HUDMiniMapHD m_miniMap;

	[SerializeField]
	private GameObject m_nextButtonContainer;

	[SerializeField]
	private TextMeshProUGUI m_nextButtonLabel;

	private Relay m_toResultsButtonPressedRelay = new Relay();

	public bool WaitForOtherPlayers { get; set; }

	public override void Enter(bool useLastSelection)
	{
		base.Enter(useLastSelection);
		m_miniMap.UpdateLocalization();
		for (int i = 0; i < Singleton<GameConfigurator>.Instance.NbLocalPlayers; i++)
		{
			Singleton<InputManager>.Instance.SetPlayerInputsEnabled(i, enabled: true);
		}
	}

	public override void OnSubmitAction()
	{
		if (!WaitForOtherPlayers)
		{
			m_toResultsButtonPressedRelay.Dispatch();
		}
	}

	public override void OnPauseAction()
	{
		AskNextMenu(PAGE.PAUSE, this);
	}

	public void StartRace()
	{
		m_toResultsButtonPressedRelay.RemoveAll();
		m_nextButtonContainer.SetActive(false);
		m_miniMap.StartRace();
	}

	public void EnterFinishRace()
	{
		((TMP_Text)m_nextButtonLabel).text = Localization.instance.Get("HUD_QUITCHAMPIONSHIP_RESULTS");
		if (!GkNetMgr.Instance.IsConnected)
		{
			m_miniMap.Hide();
			m_nextButtonContainer.SetActive(true);
		}
	}

	public void RegisterToResultsButtonPressed(Action callback, bool register)
	{
		m_toResultsButtonPressedRelay.RegisterListener(callback, register);
	}
}
