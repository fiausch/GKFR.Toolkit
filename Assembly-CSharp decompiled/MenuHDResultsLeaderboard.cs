using System;
using System.Collections;
using Aube;
using TMPro;
using UnityEngine;

public class MenuHDResultsLeaderboard : AbstractMenuHD
{
	private enum STATE
	{
		NONE,
		RACE,
		GRAND_PRIX
	}

	private enum PLAYER_TYPE
	{
		SINGLE,
		PLAYER1,
		PLAYER2,
		PLAYER3,
		PLAYER4,
		AI_EVEN,
		AI_ODD
	}

	private enum RANK
	{
		FIRST,
		SECOND,
		THIRD,
		OTHER
	}

	[Serializable]
	private class PlayerTypeSprites : EnumArray<PLAYER_TYPE, Sprite>
	{
	}

	[Serializable]
	private class RankTextMaterials : EnumArray<RANK, Material>
	{
	}

	[SerializeField]
	private float m_playerShownDelay = 0.1f;

	[SerializeField]
	private CommonMenuHeaderInfos m_trackTitle;

	[Header("Leaderboard objects")]
	[SerializeField]
	private GameObject m_leaderboardPlayerPrefab;

	[SerializeField]
	private Transform m_rootLeaderboard;

	[SerializeField]
	private PlayerTypeSprites m_backgroundsSprites;

	[SerializeField]
	private PlayerTypeSprites m_slotsBackgroundsSprites;

	[SerializeField]
	private RankTextMaterials m_rankTextMaterials;

	[Header("Congratulation title")]
	[SerializeField]
	private GameObject m_congratulationRoot;

	[SerializeField]
	private TextMeshProUGUI m_congratulationText;

	[Header("Other")]
	[SerializeField]
	private InputBarButton m_nextButton;

	[SerializeField]
	private InputBarButton m_showGamerCardButton;

	[Header("Network")]
	[SerializeField]
	private TimerDisplay m_networkTimerDisplay;

	private LeaderboardPlayer[] m_players = new LeaderboardPlayer[8];

	private E_GameModeType m_gameMode;

	private STATE m_currentState;

	private bool m_appearing;

	private Coroutine m_showResultsCo;

	private int m_lastShownPlayerScore = -1;

	private int m_lastShownPlayerRank = -1;

	public override void Init(int playerId, Camera cam)
	{
		base.Init(playerId, cam);
		for (int i = 0; i < m_players.Length; i++)
		{
			m_players[i] = Object.Instantiate<GameObject>(m_leaderboardPlayerPrefab, m_rootLeaderboard).GetComponent<LeaderboardPlayer>();
		}
	}

	public override void Enter(bool useLastSelection)
	{
		base.Enter(useLastSelection);
		m_gameMode = Singleton<GameConfigurator>.Instance.GameModeType;
		m_trackTitle.InitHeaderInfos();
		((TMP_Text)m_congratulationText).text = Localization.instance.Get("HUD_SUCCESS");
		m_congratulationRoot.SetActive(false);
		ActivateInputBarButton(m_nextButton, state: true);
		ActivateInputBarButton(m_showGamerCardButton, state: false);
		m_networkTimerDisplay.StopNetworkDisplay();
		GkNetMgr.Instance.StartTimer(GkNetMgr.TimerState.RESULTS);
		if (GkNetMgr.Instance.IsConnected)
		{
			m_networkTimerDisplay.StartNetworkDisplay();
		}
		ChangeState(STATE.RACE);
	}

	public override void Exit()
	{
		base.Exit();
		m_networkTimerDisplay.StopNetworkDisplay();
	}

	public override void OnSubmitAction()
	{
		switch (m_currentState)
		{
		case STATE.RACE:
			OnSubmitRace();
			break;
		case STATE.GRAND_PRIX:
			OnSubmitGrandPrix();
			break;
		}
	}

	protected override void OnNetworkEvent(GkNetMgr.Event evt)
	{
		switch (evt)
		{
		case GkNetMgr.Event.MASTER_CLIENT_SWITCHED:
			GkNetMgr.Instance.StopTimer();
			if (m_showResultsCo != null)
			{
				((MonoBehaviour)this).StopCoroutine(m_showResultsCo);
			}
			if (m_gameMode == E_GameModeType.CHAMPIONSHIP)
			{
				GameManager.StartNextChampionshipRace();
			}
			else
			{
				MenuManager.GoToMenuFromRace(PAGE.TRACKSELECTION_MENU);
			}
			break;
		case GkNetMgr.Event.MUST_EXIT_RESULTS:
			if (m_showResultsCo != null)
			{
				((MonoBehaviour)this).StopCoroutine(m_showResultsCo);
			}
			if (m_gameMode == E_GameModeType.CHAMPIONSHIP)
			{
				GameManager.StartNextChampionshipRace();
			}
			else
			{
				MenuManager.GoToMenuFromRace(PAGE.TRACKSELECTION_MENU);
			}
			break;
		}
	}

	private void OnSubmitRace()
	{
		if (m_appearing)
		{
			SkipAppearing();
		}
		else if (m_gameMode == E_GameModeType.CHAMPIONSHIP)
		{
			ChangeState(STATE.GRAND_PRIX);
		}
		else if (GkNetMgr.Instance.IsDisconnected)
		{
			AskNextMenu(PAGE.REWARDS, this);
		}
	}

	private void OnSubmitGrandPrix()
	{
		if (m_appearing)
		{
			SkipAppearing();
		}
		else if (GkNetMgr.Instance.IsDisconnected)
		{
			AskNextMenu(PAGE.REWARDS, this);
		}
	}

	private void SkipAppearing()
	{
		if (m_showResultsCo != null)
		{
			((MonoBehaviour)this).StopCoroutine(m_showResultsCo);
		}
		m_showResultsCo = ((MonoBehaviour)this).StartCoroutine(ShowResults(instant: true));
	}

	private void ChangeState(STATE newState)
	{
		m_currentState = newState;
		if (GkNetMgr.Instance.IsConnected && (Singleton<GameConfigurator>.Instance.GameModeType == E_GameModeType.SINGLE || m_currentState == STATE.GRAND_PRIX))
		{
			ActivateInputBarButton(m_nextButton, state: false);
		}
		for (int i = 0; i < m_players.Length; i++)
		{
			m_players[i].Show(value: false);
		}
		m_trackTitle.SetTitleText(GetTrackTitleText(newState));
		m_showResultsCo = ((MonoBehaviour)this).StartCoroutine(ShowResults());
	}

	private string GetTrackTitleText(STATE state)
	{
		Localization instance = Localization.instance;
		if (state == STATE.RACE)
		{
			if (m_gameMode == E_GameModeType.SINGLE)
			{
				string format = instance.Get("HUD_DYN_SINGLE_RACE_RESULTS");
				string arg = instance.Get("MENU_BT_SINGLERACE");
				return string.Format(format, arg);
			}
			string format2 = instance.Get("HUD_DYN_CHAMPIONSHIP_ROUND");
			string championShipName = Singleton<GameConfigurator>.Instance.ChampionShipData.ChampionShipName;
			string arg2 = (Singleton<GameConfigurator>.Instance.CurrentTrackIndex + 1).ToString();
			return string.Format(format2, championShipName, arg2);
		}
		string format3 = instance.Get("HUD_DYN_CHAMPIONSHIP_GENERAL");
		string championShipName2 = Singleton<GameConfigurator>.Instance.ChampionShipData.ChampionShipName;
		return string.Format(format3, championShipName2);
	}

	private IEnumerator ShowResults(bool instant = false)
	{
		m_appearing = true;
		RankingManager rankManager = Singleton<GameConfigurator>.Instance.RankingManager;
		WaitForSeconds waitBetweenPlayers = new WaitForSeconds(m_playerShownDelay);
		Action<int, RankingManager> SetPlayerValues = ((m_currentState != STATE.GRAND_PRIX) ? new Action<int, RankingManager>(SetPlayerValuesSingleRace) : new Action<int, RankingManager>(SetPlayerValuesGrandPrix));
		m_lastShownPlayerRank = -1;
		m_lastShownPlayerScore = -1;
		int i = 0;
		while (i < m_players.Length)
		{
			m_players[i].Show(value: true);
			SetPlayerValues(i, rankManager);
			if (!instant)
			{
				yield return waitBetweenPlayers;
			}
			int num = i + 1;
			i = num;
		}
		m_appearing = false;
		m_showResultsCo = null;
	}

	private void SetPlayerValuesSingleRace(int i, RankingManager rankManager)
	{
		RaceScoreData raceScoreData = rankManager.GetRaceScoreData(i);
		SetPlayerValues(i, raceScoreData.Rank, raceScoreData.RaceScore, raceScoreData, isGrandprixRankingDisplay: false);
	}

	private void SetPlayerValuesGrandPrix(int i, RankingManager rankManager)
	{
		ChampionShipScoreData championshipScoreData = rankManager.GetChampionshipScoreData(i);
		SetPlayerValues(i, championshipScoreData.ChampionshipPosition, championshipScoreData.ChampionshipScore, championshipScoreData, isGrandprixRankingDisplay: true);
	}

	private void SetPlayerValues(int i, int rank, int scorePoints, RaceScoreData scoreData, bool isGrandprixRankingDisplay)
	{
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		Kart kart = Singleton<GameManager>.Instance.GameMode.GetKart(scoreData.DriverId);
		PlayerData playerData = Singleton<GameConfigurator>.Instance.PlayerDataList[kart.DriverId];
		if (scorePoints == m_lastShownPlayerScore)
		{
			rank = m_lastShownPlayerRank;
		}
		m_players[i].Index = i;
		m_players[i].PlayerUniqueId = GetPlayerUniqueId(kart.Driver, playerData);
		m_players[i].SetRank(rank);
		m_players[i].SetName(GetPlayerName(kart, playerData, scoreData.IsAI), scoreData.IsAI);
		m_players[i].SetSlots(playerData);
		m_players[i].SetPoints(scorePoints, GetTextMaterial(rank));
		if (Singleton<GameConfigurator>.Instance.IsNetworkGame && GkNetMgr.Instance.Network == GkNetMgr.NetworkType.PHOTON_CLOUD && !m_players[i].IsAI)
		{
			if (isGrandprixRankingDisplay)
			{
				m_players[i].SetMultiplayerRank(playerData, rank, m_gameMode == E_GameModeType.SINGLE, grandPrixResultScreen: true);
			}
			else
			{
				m_players[i].SetMultiplayerRankIconSetActive(enabled: true);
				m_players[i].SetMultiplayerRank(playerData, rank, m_gameMode == E_GameModeType.SINGLE);
			}
		}
		else
		{
			m_players[i].SetMultiplayerRankIconSetActive(enabled: false);
		}
		bool flag = rank == 0 && !scoreData.IsAI && m_gameMode == E_GameModeType.SINGLE;
		m_players[i].SetCongrats(flag, GetPlayerColor(playerData, scoreData.IsAI));
		if (flag)
		{
			m_congratulationRoot.SetActive(true);
		}
		PLAYER_TYPE playerType = GetPlayerType(rank, kart.Driver.LocalHumanId, kart.GetControlType());
		m_players[i].SetBackgrounds(m_backgroundsSprites[(int)playerType], m_slotsBackgroundsSprites[(int)playerType]);
		m_lastShownPlayerScore = scorePoints;
		m_lastShownPlayerRank = rank;
	}

	private string GetPlayerName(Kart kart, PlayerData playerData, bool isAi)
	{
		string result = "";
		if (isAi)
		{
			result = playerData.Character.ToString();
		}
		else if (kart.GetControlType() == RcVehicle.ControlType.Net)
		{
			result = playerData.Pseudo;
		}
		else if (kart.GetControlType() == RcVehicle.ControlType.Human)
		{
			result = ((Singleton<GameConfigurator>.Instance.NbLocalPlayers != 1) ? PlayersNames.GetDriverNameSplitScreen(kart.Driver, playerData) : Singleton<GameConfigurator>.Instance.GetPlayerConfig().PlayerHandle.Nickname);
		}
		return result;
	}

	private string GetPlayerUniqueId(Driver driver, PlayerData playerData)
	{
		string result = "";
		if (Singleton<GameConfigurator>.Instance.IsNetworkGame && GkNetMgr.Instance.Network == GkNetMgr.NetworkType.PHOTON_CLOUD && driver.IsHuman)
		{
			result = playerData.PlayerOnlineId;
		}
		return result;
	}

	private RANK GetRankEnum(int rank)
	{
		return rank switch
		{
			0 => RANK.FIRST, 
			1 => RANK.SECOND, 
			2 => RANK.THIRD, 
			_ => RANK.OTHER, 
		};
	}

	private Color GetPlayerColor(PlayerData playerData, bool isAi)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		if (isAi)
		{
			return Color.black;
		}
		return playerData.Color;
	}

	private Material GetTextMaterial(int rank)
	{
		RANK rankEnum = GetRankEnum(rank);
		return m_rankTextMaterials[(int)rankEnum];
	}

	private PLAYER_TYPE GetPlayerType(int rank, int localHumanId, RcVehicle.ControlType controlType)
	{
		if (controlType == RcVehicle.ControlType.Human)
		{
			if (Singleton<GameConfigurator>.Instance.NbLocalPlayers == 1)
			{
				return PLAYER_TYPE.SINGLE;
			}
			return localHumanId switch
			{
				0 => PLAYER_TYPE.PLAYER1, 
				1 => PLAYER_TYPE.PLAYER2, 
				2 => PLAYER_TYPE.PLAYER3, 
				_ => PLAYER_TYPE.PLAYER4, 
			};
		}
		if ((rank + 1) % 2 == 0)
		{
			return PLAYER_TYPE.AI_EVEN;
		}
		return PLAYER_TYPE.AI_ODD;
	}

	private void ActivateInputBarButton(InputBarButton button, bool state)
	{
		((Component)button).gameObject.SetActive(state);
		bool flag = ((Component)m_nextButton).gameObject.activeSelf || ((Component)m_showGamerCardButton).gameObject.activeSelf;
		GameObject gameObject = ((Component)((Component)m_nextButton).transform.parent).gameObject;
		if (gameObject.activeSelf != flag)
		{
			gameObject.SetActive(flag);
		}
	}
}
