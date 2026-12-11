using System;
using System.Collections;
using Aube.Relays;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MenuHDGrandPrixCongrats : AbstractMenuHD
{
	[SerializeField]
	private CommonMenuHeaderInfos m_trackTitle;

	[SerializeField]
	private Image m_rankImage;

	[SerializeField]
	private AnimationClip m_podiumCameraAnim;

	[SerializeField]
	private GameObject m_InputBarRight;

	[Header("Easter egg")]
	[SerializeField]
	private TextMeshProUGUI m_imSorryJonText;

	private Relay m_nextPressedRelay = new Relay();

	private WaitForSeconds m_waitForCameraAnim;

	private bool m_lockedInput = true;

	public override void Init(int playerId, Camera cam)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		base.Init(playerId, cam);
		HUDInGameHD.GrandPrixCongrats = this;
		m_waitForCameraAnim = new WaitForSeconds(m_podiumCameraAnim.length);
	}

	public override void Enter(bool useLastSelection)
	{
		base.Enter(useLastSelection);
		m_lockedInput = true;
		m_InputBarRight.SetActive(false);
		((MonoBehaviour)this).StartCoroutine(UnlockInputAfterCameraAnimation());
		m_trackTitle.InitHeaderInfos();
		m_trackTitle.SetTitleText(GetTrackTitleText());
		int playerRank = GetPlayerRank();
		((Component)m_rankImage).gameObject.SetActive(Singleton<GameConfigurator>.Instance.NbLocalPlayers == 1);
		m_rankImage.sprite = UISprites.RankIcons[playerRank];
		if (GkNetMgr.Instance.IsConnected)
		{
			UpdateMultiplayerRankScore();
		}
	}

	private void UpdateMultiplayerRankScore()
	{
		for (int i = 0; i < 8; i++)
		{
			ChampionShipScoreData championshipScoreData = Singleton<GameConfigurator>.Instance.RankingManager.GetChampionshipScoreData(i);
			if (!championshipScoreData.IsAI)
			{
				Driver driver = Singleton<GameManager>.Instance.GameMode.Drivers[championshipScoreData.DriverId];
				int championshipPosition = championshipScoreData.ChampionshipPosition;
				GkNetMgr.Player player = GkNetMgr.Instance.Players[driver.Id];
				int multiplayerRankScore = (player.MultiplayerRankScore = GkLeaderboardManager.MultiplayerRankScore.GetIncrementedCombinedRank(player.MultiplayerRankScore, GkLeaderboardManager.MultiplayerRankScore.RankValue[championshipPosition], incrementRacesFinished: false));
				if (player.OnlineId == Singleton<GameConfigurator>.Instance.GetPlayerConfig().PlayerHandle.GetOnlineId())
				{
					Singleton<GameConfigurator>.Instance.GetPlayerConfig().MultiplayerRankScore = multiplayerRankScore;
					GkLeaderboardManager.SetMultiplayerRankScore(multiplayerRankScore);
				}
			}
		}
	}

	public override void OnSubmitAction()
	{
		if (!m_lockedInput)
		{
			m_nextPressedRelay.Dispatch();
		}
	}

	public void RegisterNextPressed(Action callback, bool register)
	{
		m_nextPressedRelay.RegisterListener(callback, register);
	}

	private string GetTrackTitleText()
	{
		ChampionShipData championShipData = Singleton<GameConfigurator>.Instance.ChampionShipData;
		if ((Object)(object)championShipData == (Object)null)
		{
			return "";
		}
		return championShipData.ChampionShipName;
	}

	private int GetPlayerRank()
	{
		RankingManager rankingManager = Singleton<GameConfigurator>.Instance.RankingManager;
		for (int i = 0; i < 8; i++)
		{
			ChampionShipScoreData championshipScoreData = rankingManager.GetChampionshipScoreData(i);
			if (Singleton<GameManager>.Instance.GameMode.Drivers[championshipScoreData.DriverId].LocalHumanId == 0)
			{
				return championshipScoreData.ChampionshipPosition;
			}
		}
		return -1;
	}

	private int GetPlayerRank(int i)
	{
		if (i < 0 || i >= 8)
		{
			return -1;
		}
		return Singleton<GameConfigurator>.Instance.RankingManager.GetChampionshipScoreData(i).ChampionshipPosition;
	}

	private IEnumerator UnlockInputAfterCameraAnimation()
	{
		yield return m_waitForCameraAnim;
		m_lockedInput = false;
		m_InputBarRight.SetActive(true);
		InitEasterEgg();
	}

	private void InitEasterEgg()
	{
		RankingManager rankingManager = Singleton<GameConfigurator>.Instance.RankingManager;
		Driver driver = Singleton<GameManager>.Instance.GameMode.Drivers[rankingManager.GetChampionshipScoreData(0).DriverId];
		Driver driver2 = Singleton<GameManager>.Instance.GameMode.Drivers[rankingManager.GetChampionshipScoreData(1).DriverId];
		ECharacter owner = ((Component)driver).GetComponentInChildren<CharacterCarac>().Owner;
		ECharacter owner2 = ((Component)driver2).GetComponentInChildren<CharacterCarac>().Owner;
		bool flag = Random.Range(0, 4) == 0;
		TextMeshProUGUI imSorryJonText = m_imSorryJonText;
		if (imSorryJonText != null)
		{
			((Component)imSorryJonText).gameObject.SetActive(flag && owner == ECharacter.GARFIELD && owner2 == ECharacter.JON);
		}
	}
}
