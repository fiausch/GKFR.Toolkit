using UnityEngine;

public class MenuHDEmptyPlayer4 : AbstractMenuHD
{
	[SerializeField]
	private GameObject m_garfieldBanner;

	public override void Init(int playerId, Camera cam)
	{
		base.Init(playerId, cam);
		MenuManager.RegisterOnChangeMenu(OnChangeMenu, value: true);
	}

	private void OnChangeMenu(PAGE page)
	{
		bool flag = Singleton<GameConfigurator>.Instance.NbLocalPlayers == 3 && ((Singleton<GameManager>.Instance.GameMode is InGameGameMode && page != PAGE.NONE && page != PAGE.TRACK_PRESENTATION) || page == PAGE.KART_SELECTION_SPLIT_MULTI);
		if (flag)
		{
			if (!((Component)this).gameObject.activeSelf)
			{
				MenuManager.ShowPage(PAGE.EMPTY_FOUR, state: true);
			}
			MenuManager.ShowSplitCamera(3, show: true);
		}
		else if (!flag)
		{
			if (((Component)this).gameObject.activeSelf)
			{
				MenuManager.ShowPage(PAGE.EMPTY_FOUR, state: false);
			}
			MenuManager.ShowSplitCamera(3, show: false);
		}
		UpdateShowGarfieldBanner(page);
	}

	private void UpdateShowGarfieldBanner(PAGE newPage)
	{
		bool flag = newPage == PAGE.RACE_RESULTS || newPage == PAGE.PAUSE;
		m_garfieldBanner.gameObject.SetActive(!flag);
	}
}
