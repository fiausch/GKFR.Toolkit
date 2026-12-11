using System;
using Aube.Relays;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MenuHDTrackPresentation : AbstractMenuHD
{
	[SerializeField]
	private InputBarButton m_startRaceButton;

	[Header("Track title")]
	[SerializeField]
	private CommonMenuHeaderInfos m_trackTitle;

	[Header("Puzzle pieces")]
	[SerializeField]
	private Image[] m_puzzlePieceImages = new Image[3];

	[Header("Time trial")]
	[SerializeField]
	private HUDTimeTrialMedalsHD m_timeTrialMedals;

	[Header("Online")]
	[SerializeField]
	private TextMeshProUGUI m_timerLabel;

	[SerializeField]
	private TextMeshProUGUI m_networkSynchroLabel;

	private GameObject m_timerLabelParent;

	private Relay m_startRaceButtonPressedRelay = new Relay();

	private bool m_hasStartRaceBeenPressed;

	public static void InitPuzzlePieces(Image[] puzzlePiecesImages, string trackName, bool isTimeTrial)
	{
		if (GkNetMgr.Instance.IsConnected)
		{
			((Component)((Component)puzzlePiecesImages[0]).transform.parent).gameObject.SetActive(false);
			return;
		}
		((Component)((Component)puzzlePiecesImages[0]).transform.parent).gameObject.SetActive(true);
		for (int i = 0; i < puzzlePiecesImages.Length; i++)
		{
			((Component)puzzlePiecesImages[i]).gameObject.SetActive(!isTimeTrial);
			string piece = trackName + "_" + i;
			bool flag = Singleton<GameSaveManager>.Instance.IsPuzzlePieceUnlocked(piece);
			puzzlePiecesImages[i].sprite = (flag ? UISprites.PuzzlePieceIcon : UISprites.PuzzlePieceSlotIcon);
		}
	}

	public override void Init(int playerId, Camera cam)
	{
		base.Init(playerId, cam);
		HUDInGameHD.TrackPresentation = this;
	}

	public override void Enter(bool useLastSelection)
	{
		base.Enter(useLastSelection);
		m_startRaceButton.ShowNormal();
		m_hasStartRaceBeenPressed = false;
		string startScene = Singleton<GameConfigurator>.Instance.StartScene;
		bool isTimeTrial = Singleton<GameConfigurator>.Instance.GameModeType == E_GameModeType.TIME_TRIAL;
		m_trackTitle.InitHeaderInfos();
		m_trackTitle.SetTitleText(GetTrackTitleText());
		InitPuzzlePieces(m_puzzlePieceImages, startScene, isTimeTrial);
		int index = Singleton<GameConfigurator>.Instance.ChampionShipData.Index;
		int currentTrackIndex = Singleton<GameConfigurator>.Instance.CurrentTrackIndex;
		m_timeTrialMedals.Init(index, currentTrackIndex, startScene, isTimeTrial, getOnlineWorldRecord: true);
		m_timerLabelParent = ((Component)((TMP_Text)m_timerLabel).transform.parent).gameObject;
		m_timerLabelParent.SetActive(false);
		((Component)m_networkSynchroLabel).gameObject.SetActive(false);
		if (!Singleton<GameConfigurator>.Instance.IsNetworkGame || GkNetMgr.Instance.Network != GkNetMgr.NetworkType.PHOTON_CLOUD)
		{
			return;
		}
		foreach (GkNetMgr.Player value in GkNetMgr.Instance.Players.Values)
		{
			if (!string.IsNullOrEmpty(value.OnlineId))
			{
				int multiplayerRankScore = (value.MultiplayerRankScore = GkLeaderboardManager.MultiplayerRankScore.GetIncrementedCombinedRank(value.MultiplayerRankScore, 0));
				if (value.OnlineId == Singleton<GameConfigurator>.Instance.GetPlayerConfig().PlayerHandle.GetOnlineId())
				{
					Singleton<GameConfigurator>.Instance.GetPlayerConfig().MultiplayerRankScore = multiplayerRankScore;
					GkLeaderboardManager.SetMultiplayerRankScore(multiplayerRankScore);
				}
			}
		}
	}

	public override void OnSubmitAction()
	{
		OnStartRaceSubmit();
	}

	public void OnStartRaceSubmit()
	{
		if (!m_hasStartRaceBeenPressed && ((Component)m_startRaceButton).gameObject.activeInHierarchy)
		{
			m_hasStartRaceBeenPressed = true;
			m_startRaceButtonPressedRelay.Dispatch();
		}
	}

	public void ShowStartRaceButton(bool show)
	{
		((Component)((Component)m_startRaceButton).transform.parent).gameObject.SetActive(show);
	}

	public void SetTimer(int time)
	{
		m_timerLabelParent.SetActive(true);
		((TMP_Text)m_timerLabel).text = time.ToString();
	}

	public void RegisterStartRaceButtonClick(Action callback, bool register)
	{
		m_startRaceButtonPressedRelay.RegisterListener(callback, register);
	}

	private string GetTrackTitleText()
	{
		ChampionShipData championShipData = Singleton<GameConfigurator>.Instance.ChampionShipData;
		if ((Object)(object)championShipData == (Object)null)
		{
			return "";
		}
		if (Singleton<GameConfigurator>.Instance.GameModeType == E_GameModeType.CHAMPIONSHIP)
		{
			return string.Format(Localization.instance.Get("HUD_DYN_CHAMPIONSHIP_ROUND"), championShipData.ChampionShipName, Singleton<GameConfigurator>.Instance.CurrentTrackIndex + 1);
		}
		return championShipData.TracksName[Singleton<GameConfigurator>.Instance.CurrentTrackIndex];
	}
}
