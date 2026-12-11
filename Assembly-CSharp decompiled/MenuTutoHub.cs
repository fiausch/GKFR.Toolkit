using UnityEngine;

public class MenuTutoHub : AbstractMenu
{
	public void OnClickDriving()
	{
		Singleton<GameSaveManager>.Instance.SetShowTutorial(showTuto: false, save: true);
		Singleton<GameConfigurator>.Instance.GameModeType = E_GameModeType.TUTORIAL;
		Singleton<GameConfigurator>.Instance.StartScene = Singleton<GameConfigurator>.Instance.ChampionShipData.Tracks[0];
		Singleton<GameConfigurator>.Instance.CurrentTrackIndex = 0;
		LoadLevel(Singleton<GameConfigurator>.Instance.StartScene);
	}

	public void OnClickBonus()
	{
		if (Object.op_Implicit((Object)(object)m_pMenuEntryPoint))
		{
			m_pMenuEntryPoint.SetState(EMenus.MENU_TUTORIAL, 0);
		}
	}

	public void OnClickCustom()
	{
		if (Object.op_Implicit((Object)(object)m_pMenuEntryPoint))
		{
			m_pMenuEntryPoint.SetState(EMenus.MENU_TUTORIAL, 2);
		}
	}
}
