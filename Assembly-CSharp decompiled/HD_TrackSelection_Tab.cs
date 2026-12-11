using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class HD_TrackSelection_Tab : MonoBehaviour
{
	[SerializeField]
	private BetterToggle m_toggle;

	[SerializeField]
	private MenuHDTrackSelection m_ownerMenu;

	[SerializeField]
	private MenuHDTrackSelection.TAB m_cup;

	public void OnValueChanged(bool value)
	{
		if (!value)
		{
			return;
		}
		if (m_cup == MenuHDTrackSelection.TAB.RANDOMCUP)
		{
			m_ownerMenu.ChampionshipCup.SetRandomBackground();
			m_ownerMenu.ChampionshipCup.ChangeRarity(-1, (int)m_cup);
			m_ownerMenu.IsRandomChampionship = true;
			m_ownerMenu.SetChampionshipInfoText(m_cup);
			return;
		}
		m_ownerMenu.IsRandomChampionship = false;
		m_ownerMenu.OnSelectChampionship((int)m_cup);
		if (Singleton<GameConfigurator>.Instance.GameModeType == E_GameModeType.CHAMPIONSHIP)
		{
			m_ownerMenu.ChampionshipCup.ChangeBackground(PlayerGameEntities.ChampionShipDataList[(int)m_cup].ChampionshipBackgroundSprite);
			m_ownerMenu.RefreshRarityCup((int)m_cup);
			m_ownerMenu.SetChampionshipInfoText(m_cup);
		}
		else
		{
			m_ownerMenu.UpdateRacesButtons((int)m_cup);
		}
	}

	public void Init()
	{
		((UnityEvent<bool>)(object)((Toggle)m_toggle).onValueChanged).AddListener((UnityAction<bool>)OnValueChanged);
	}
}
