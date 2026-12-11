using UnityEngine;

public class TutorialGameState : GameState
{
	public float MinDisplayTime = 2f;

	private bool m_bShowNextTime;

	public void Awake()
	{
	}

	public override void Enter()
	{
		((Component)Camera.main).GetComponent<CameraBase>().SwitchCamera(ECamState.Follow, ECamState.TransCut);
	}

	public override void Exit()
	{
		Singleton<GameSaveManager>.Instance.SetShowTutorial(m_bShowNextTime, save: true);
	}

	public override void Update()
	{
	}

	public void Next(bool ShowNextTime)
	{
		m_bShowNextTime = ShowNextTime;
		GameMode.SetGameState(E_GameState.Start);
	}
}
