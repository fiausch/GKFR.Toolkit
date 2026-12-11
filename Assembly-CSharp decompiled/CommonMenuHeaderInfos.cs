using Aube;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CommonMenuHeaderInfos : MonoBehaviour
{
	public enum MENU_DEPTH
	{
		GAMETYPE,
		GAME_MODE,
		DIFFICULTY,
		GRAND_PRIX
	}

	[SerializeField]
	private TextMeshProUGUI m_trackTitleLabel;

	[SerializeField]
	private Image m_nbPlayersImage;

	[SerializeField]
	private Image m_difficultyImage;

	[SerializeField]
	private Image m_gameModeImage;

	[SerializeField]
	private Image m_grandPrixImage;

	private EnumArray<MENU_DEPTH, GameObject> m_parentsGameObjects = new EnumArray<MENU_DEPTH, GameObject>();

	public void InitHeaderInfos(MENU_DEPTH menuDepth = MENU_DEPTH.GRAND_PRIX)
	{
		if (((Component)this).gameObject.activeInHierarchy)
		{
			GameConfigurator instance = Singleton<GameConfigurator>.Instance;
			for (int i = 0; i < m_parentsGameObjects.Length; i++)
			{
				m_parentsGameObjects[i].SetActive(false);
			}
			if (menuDepth >= MENU_DEPTH.GAMETYPE)
			{
				m_nbPlayersImage.sprite = UISprites.GameTypeIcons[(int)GetGameType()];
				m_parentsGameObjects[0].SetActive(true);
			}
			if (menuDepth >= MENU_DEPTH.GAME_MODE)
			{
				m_gameModeImage.sprite = UISprites.GameModeIcons[(int)instance.GameModeType];
				m_parentsGameObjects[1].SetActive(true);
			}
			if (menuDepth >= MENU_DEPTH.DIFFICULTY)
			{
				m_difficultyImage.sprite = UISprites.DifficultyIcons[(int)instance.Difficulty];
				m_parentsGameObjects[2].SetActive(true);
			}
			if (menuDepth >= MENU_DEPTH.GRAND_PRIX && Object.op_Implicit((Object)(object)Singleton<GameConfigurator>.Instance.ChampionShipData))
			{
				m_grandPrixImage.sprite = UISprites.GrandPrixIcons[Singleton<GameConfigurator>.Instance.ChampionShipData.Index];
				m_parentsGameObjects[3].SetActive(true);
			}
		}
	}

	public void SetTitleText(string text)
	{
		((TMP_Text)m_trackTitleLabel).text = text;
	}

	private UISprites.GAME_TYPE GetGameType()
	{
		if (GkNetMgr.Instance.IsConnected)
		{
			return UISprites.GAME_TYPE.ONLINE;
		}
		if (Singleton<GameConfigurator>.Instance.NbLocalPlayers == 1)
		{
			return UISprites.GAME_TYPE.SOLO;
		}
		return UISprites.GAME_TYPE.SPLIT;
	}

	private void Awake()
	{
		m_parentsGameObjects[0] = ((Component)((Component)m_nbPlayersImage).transform.parent).gameObject;
		m_parentsGameObjects[1] = ((Component)((Component)m_gameModeImage).transform.parent).gameObject;
		m_parentsGameObjects[2] = ((Component)((Component)m_difficultyImage).transform.parent).gameObject;
		m_parentsGameObjects[3] = ((Component)((Component)m_grandPrixImage).transform.parent).gameObject;
	}
}
