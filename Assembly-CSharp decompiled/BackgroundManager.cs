using UnityEngine;

public class BackgroundManager : MonoBehaviour
{
	[Header("General menu")]
	[SerializeField]
	private GameObject m_menuBackground;

	[SerializeField]
	private GameObject m_menuLights;

	[Header("Kart selection")]
	[SerializeField]
	private GameObject m_kartSelectionBackground;

	[SerializeField]
	private GameObject m_kartSelectionSoloBackground;

	[SerializeField]
	private GameObject[] m_kartSelectionSplitBackgrounds = new GameObject[4];

	private void Start()
	{
		MenuManager.RegisterOnChangeMenu(OnChangeMenu, value: true);
		OnChangeMenu(MenuManager.CurrentPage);
	}

	private void OnDestroy()
	{
		MenuManager.RegisterOnChangeMenu(OnChangeMenu, value: false);
	}

	private void OnChangeMenu(PAGE page)
	{
		if ((uint)(page - 15) <= 2u)
		{
			SwitchToKartSelection();
		}
		else
		{
			SwitchToMenu();
		}
	}

	private void SwitchToKartSelection()
	{
		m_menuLights.SetActive(false);
		m_kartSelectionBackground.SetActive(true);
		MenuAnimMute(mute: true);
		m_kartSelectionSoloBackground.SetActive(false);
		for (int i = 0; i < m_kartSelectionSplitBackgrounds.Length; i++)
		{
			m_kartSelectionSplitBackgrounds[i].SetActive(false);
		}
		int nbLocalPlayers = Singleton<GameConfigurator>.Instance.NbLocalPlayers;
		if (nbLocalPlayers == 1)
		{
			m_kartSelectionSoloBackground.SetActive(true);
			return;
		}
		for (int j = 0; j < nbLocalPlayers; j++)
		{
			m_kartSelectionSplitBackgrounds[j].SetActive(true);
		}
	}

	private void MenuAnimMute(bool mute)
	{
		AudioSource[] componentsInChildren = m_menuBackground.GetComponentsInChildren<AudioSource>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].mute = mute;
		}
	}

	private void SwitchToMenu()
	{
		MenuAnimMute(mute: false);
		m_menuLights.SetActive(true);
		m_kartSelectionBackground.SetActive(false);
	}
}
