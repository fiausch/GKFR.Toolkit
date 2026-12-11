using System;
using System.Collections;
using System.Collections.Generic;
using Aube;
using Aube.Relays;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class MenuHDTrackSelection : AbstractMenuHD
{
	public enum TAB
	{
		LASAGNACUP,
		PIZZACUP,
		BURGERCUP,
		SORBETCUP,
		RANDOMCUP
	}

	[Serializable]
	private class ButtonsArray : EnumArray<BUTTON, BetterButton>
	{
	}

	[Serializable]
	private class TabsArray : EnumArray<TAB, BetterToggle>
	{
	}

	private enum BUTTON
	{
		TRACKONE,
		TRACKTWO,
		TRACKTHREE,
		TRACKFOUR,
		TRACKRANDOM
	}

	private const float DELAY_BEFORE_CALLING_LEADERBOARD = 0.75f;

	private static readonly WaitForSeconds WAIT_DELAY_BEFORE_CALLING_LEADERBOARD = new WaitForSeconds(0.75f);

	private static Random rng = new Random();

	private int m_currentChampionshipIndex;

	private int m_currentSelectedButton;

	private bool m_isRandomChampionship;

	private bool m_isTimeTrial;

	private List<HD_TrackSelection_Item> m_itemsButtons = new List<HD_TrackSelection_Item>();

	private EnumArray<BUTTON, TextMeshProUGUI> m_buttonsLabels = new EnumArray<BUTTON, TextMeshProUGUI>();

	private int m_maxPuzzleNumber = 3;

	private bool m_hasAskedToLeaveRoom;

	private Relay m_popupRelay = new Relay();

	private string[] m_worldRecords = new string[16];

	private uint m_awaitingBoard;

	private bool m_isPhotonOrSessionXboxLeave;

	[SerializeField]
	private ButtonsArray m_buttons;

	[SerializeField]
	private TabsArray m_tabs;

	[SerializeField]
	private TextMeshProUGUI m_textCupCircuit;

	[SerializeField]
	private GameObject m_championShipUIToShow;

	[SerializeField]
	private HD_TrackSelection_Championship m_championshipCup;

	[SerializeField]
	private HUDTimeTrialMedalsHD m_timeTrialValues;

	[SerializeField]
	private CommonMenuHeaderInfos m_header;

	[SerializeField]
	private GameObject m_soloContainer;

	[SerializeField]
	private GameObject m_multiContainer;

	[SerializeField]
	private TextMeshProUGUI m_multiDescriptionTitle;

	[Header("Network")]
	[EditorUnit("sec")]
	[SerializeField]
	private TimerDisplay m_networkTimerDisplay;

	[SerializeField]
	private InputBarButton m_showGamerCardButton;

	[SerializeField]
	private InputBarButton m_InvitPlayerButton;

	private bool m_hasFinishedEntering;

	private Coroutine m_delayGetWorldRecordCo;

	private List<string> m_listCurrentLeaderboard = new List<string>(5);

	public HD_TrackSelection_Championship ChampionshipCup => m_championshipCup;

	public bool IsRandomChampionship
	{
		get
		{
			return m_isRandomChampionship;
		}
		set
		{
			m_isRandomChampionship = value;
		}
	}

	public void OnSubmitTrackOne()
	{
		OnSubmitTrack(0);
	}

	public void OnSubmitTrackTwo()
	{
		OnSubmitTrack(1);
	}

	public void OnSubmitTrackThree()
	{
		OnSubmitTrack(2);
	}

	public void OnSubmitTrackFour()
	{
		OnSubmitTrack(3);
	}

	public void OnSelectedTrackOne()
	{
		OnSelectedTrack(0);
	}

	public void OnSelectedTrackTwo()
	{
		OnSelectedTrack(1);
	}

	public void OnSelectedTrackThree()
	{
		OnSelectedTrack(2);
	}

	public void OnSelectedTrackFour()
	{
		OnSelectedTrack(3);
	}

	public void OnSelectedTrack(int button)
	{
		if (GkNetMgr.Instance.IsConnected)
		{
			PlayerGameEntities.ChampionShipDataList[m_itemsButtons[button].ChampionShipIndex].Localize();
			if (Singleton<GameConfigurator>.Instance.GameModeType == E_GameModeType.CHAMPIONSHIP)
			{
				((TMP_Text)m_textCupCircuit).text = PlayerGameEntities.ChampionShipDataList[button].ChampionShipName;
			}
			else
			{
				((TMP_Text)m_textCupCircuit).text = PlayerGameEntities.ChampionShipDataList[m_itemsButtons[button].ChampionShipIndex].TracksName[m_itemsButtons[button].TrackIndex];
			}
		}
		else if ((Object)(object)Singleton<GameConfigurator>.Instance.ChampionShipData != (Object)null)
		{
			UpdateTimeTrialValues(button);
			((TMP_Text)m_textCupCircuit).text = Singleton<GameConfigurator>.Instance.ChampionShipData.ChampionShipName + " - " + Singleton<GameConfigurator>.Instance.ChampionShipData.TracksName[button];
		}
		m_currentSelectedButton = button;
	}

	public void OnSelectedTrackRandom()
	{
		((Component)m_timeTrialValues).gameObject.SetActive(false);
		m_currentSelectedButton = 4;
		if (GkNetMgr.Instance.IsConnected)
		{
			if (Singleton<GameConfigurator>.Instance.GameModeType == E_GameModeType.CHAMPIONSHIP)
			{
				((TMP_Text)m_textCupCircuit).text = Localization.instance.Get("MENU_TRACK_SELECTION_GRAND_PRIX_RANDOM");
			}
			else
			{
				((TMP_Text)m_textCupCircuit).text = Localization.instance.Get("MENU_TRACK_SELECTION_SINGLE_RACE_RANDOM");
			}
		}
		else
		{
			((TMP_Text)m_textCupCircuit).text = Localization.instance.Get("MENU_TRACK_SELECTION_SINGLE_RACE_RANDOM");
		}
	}

	public void SetChampionshipInfoText(TAB cup)
	{
		if (cup == TAB.RANDOMCUP)
		{
			((TMP_Text)m_textCupCircuit).text = Localization.instance.Get("MENU_TRACK_SELECTION_GRAND_PRIX_RANDOM");
		}
		else
		{
			((TMP_Text)m_textCupCircuit).text = Singleton<GameConfigurator>.Instance.ChampionShipData.ChampionShipName;
		}
	}

	public void OnSelectChampionship(int iId)
	{
		m_currentChampionshipIndex = iId;
		Singleton<GameConfigurator>.Instance.SetChampionshipData(PlayerGameEntities.ChampionShipDataList[m_currentChampionshipIndex], _WithPass: false);
		Singleton<GameConfigurator>.Instance.CurrentTrackIndex = 0;
	}

	public void OnSubmitTrackRandom()
	{
		if (GkNetMgr.Instance.IsConnected)
		{
			OnSubmitTrack(4);
		}
		else if (Singleton<GameConfigurator>.Instance.GameModeType != E_GameModeType.CHAMPIONSHIP)
		{
			OnSelectChampionship(Random.Range(0, PlayerGameEntities.ChampionShipDataList.Count));
			OnSubmitTrack(Random.Range(0, 4));
		}
	}

	public void OnSubmitChampionshipRandom()
	{
		OnSelectChampionship(Random.Range(0, PlayerGameEntities.ChampionShipDataList.Count));
		OnSubmitTrack(0);
	}

	public void OnSubmitTrack(int track)
	{
		if (GkNetMgr.Instance.IsConnected)
		{
			GkNetMgr.Instance.VoteForTrack(track);
		}
		else
		{
			Singleton<GameConfigurator>.Instance.StartScene = Singleton<GameConfigurator>.Instance.ChampionShipData.Tracks[track];
			Singleton<GameConfigurator>.Instance.CurrentTrackIndex = track;
		}
		GoToKartSelection();
	}

	public override void OnSubmitAction()
	{
		if (Singleton<GameConfigurator>.Instance.GameModeType == E_GameModeType.CHAMPIONSHIP)
		{
			if (IsRandomChampionship)
			{
				OnSubmitChampionshipRandom();
			}
			else
			{
				OnSubmitTrack(0);
			}
		}
	}

	public int AvailableChampionships()
	{
		int num = 0;
		foreach (ChampionShipData championShipData in PlayerGameEntities.ChampionShipDataList)
		{
			if (Singleton<GameSaveManager>.Instance.GetChampionShipState(((Object)championShipData).name, Singleton<GameConfigurator>.Instance.Difficulty) == UnlockableItemSate.NEWUNLOCKED || Singleton<GameSaveManager>.Instance.GetChampionShipState(((Object)championShipData).name, Singleton<GameConfigurator>.Instance.Difficulty) == UnlockableItemSate.UNLOCKED)
			{
				num++;
			}
		}
		return num;
	}

	public void UpdateRacesButtons(int cup)
	{
		string text = "";
		for (int i = 0; i < m_itemsButtons.Count - 1; i++)
		{
			m_itemsButtons[i].ChangeBackground(PlayerGameEntities.ChampionShipDataList[cup].Sprites[i]);
			text = Singleton<GameConfigurator>.Instance.ChampionShipData.Tracks[i];
			int num = 0;
			for (int j = 0; j < m_maxPuzzleNumber; j++)
			{
				if (Singleton<GameSaveManager>.Instance.IsPuzzlePieceUnlocked(text + "_" + j))
				{
					num++;
				}
			}
			m_itemsButtons[i].UpdatePuzzleText(num);
			m_itemsButtons[i].UpdateTimeTrialText(text);
		}
		if (m_currentSelectedButton != 4 && m_hasFinishedEntering)
		{
			UpdateTimeTrialValues(m_currentSelectedButton);
		}
		if (m_currentSelectedButton < Singleton<GameConfigurator>.Instance.ChampionShipData.TracksName.Length)
		{
			((TMP_Text)m_textCupCircuit).text = Singleton<GameConfigurator>.Instance.ChampionShipData.ChampionShipName + " - " + Singleton<GameConfigurator>.Instance.ChampionShipData.TracksName[m_currentSelectedButton];
		}
	}

	public void ShowChampionShipUi(bool isChampionShip)
	{
		m_championShipUIToShow.SetActive(isChampionShip);
		((Component)m_tabs[4]).gameObject.SetActive(isChampionShip);
		for (int i = 0; i < m_buttons.Length; i++)
		{
			((Component)m_buttons[i]).gameObject.SetActive(!isChampionShip);
		}
	}

	public override void Init(int playerId, Camera cam)
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		base.Init(playerId, cam);
		for (int i = 0; i < m_tabs.Length; i++)
		{
			((Component)m_tabs[i]).gameObject.GetComponent<HD_TrackSelection_Tab>().Init();
		}
		for (int j = 0; j < m_buttons.Length; j++)
		{
			((Selectable)m_buttons[j]).navigation = GetSelectableNavigation<BetterButton>(m_buttons.RawArray, j);
			m_buttonsLabels[j] = ((Component)((Component)m_buttons[j]).transform.GetChild(0)).GetComponent<TextMeshProUGUI>();
			m_itemsButtons.Add(((Component)m_buttons[j]).GetComponent<HD_TrackSelection_Item>());
		}
	}

	public override void Enter(bool useLastSelection)
	{
		//IL_02cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d7: Expected Obj, but got Unknown
		//IL_02ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f9: Expected Obj, but got Unknown
		//IL_0311: Unknown result type (might be due to invalid IL or missing references)
		//IL_031b: Expected Obj, but got Unknown
		//IL_0333: Unknown result type (might be due to invalid IL or missing references)
		//IL_033d: Expected Obj, but got Unknown
		//IL_0355: Unknown result type (might be due to invalid IL or missing references)
		//IL_035f: Expected Obj, but got Unknown
		//IL_0377: Unknown result type (might be due to invalid IL or missing references)
		//IL_0381: Expected Obj, but got Unknown
		//IL_0399: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a3: Expected Obj, but got Unknown
		//IL_03bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c5: Expected Obj, but got Unknown
		//IL_03dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e7: Expected Obj, but got Unknown
		//IL_03ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0409: Expected Obj, but got Unknown
		base.Enter(useLastSelection);
		m_hasFinishedEntering = false;
		if (GkNetMgr.Instance.IsDisconnected)
		{
			m_header.InitHeaderInfos(CommonMenuHeaderInfos.MENU_DEPTH.DIFFICULTY);
		}
		else
		{
			m_header.InitHeaderInfos(CommonMenuHeaderInfos.MENU_DEPTH.GAME_MODE);
		}
		if (GkNetMgr.Instance.CheckForDisconnectOrKickAfterLoading(isInMenu: true))
		{
			return;
		}
		m_hasAskedToLeaveRoom = false;
		m_networkTimerDisplay.StopNetworkDisplay();
		for (int i = 0; i < m_worldRecords.Length; i++)
		{
			m_worldRecords[i] = null;
		}
		m_listCurrentLeaderboard.Clear();
		((Component)m_showGamerCardButton).gameObject.SetActive(false);
		((Component)m_InvitPlayerButton).gameObject.SetActive(false);
		if (GkNetMgr.Instance.IsConnected)
		{
			m_soloContainer.SetActive(false);
			m_multiContainer.SetActive(true);
			if (Singleton<GameConfigurator>.Instance.GameModeType == E_GameModeType.SINGLE)
			{
				((TMP_Text)m_multiDescriptionTitle).text = Localization.instance.Get("MENU_TRACK_SELECTION_MULTI_SINGLE_RACE_TITLE");
			}
			else
			{
				((TMP_Text)m_multiDescriptionTitle).text = Localization.instance.Get("MENU_TRACK_SELECTION_MULTI_GRAND_PRIX_TITLE");
			}
			MenuManager.ShowPage(PAGE.MULTIPLAYER_ROOM, state: true);
			GkNetMgr.Instance.RegisterSynchronizationEndedListener(OnEndSynchronization, register: true);
			if (GkNetMgr.Instance.IsMasterClient)
			{
				SetShuffledTracksOnline();
			}
			SetButtonBackgroundOnline();
			UpdateVotes();
			((Component)m_timeTrialValues).gameObject.SetActive(false);
			for (int j = 0; j < m_itemsButtons.Count; j++)
			{
				m_itemsButtons[j].ManageShowPuzzlesAndDeactivateTimeTrial();
			}
			ShowChampionShipUi(isChampionShip: false);
			GkNetMgr.Instance.StartTimer(GkNetMgr.TimerState.TRACK_KART_SELECTION);
			m_networkTimerDisplay.StartNetworkDisplay();
		}
		else
		{
			m_soloContainer.SetActive(true);
			m_multiContainer.SetActive(false);
			if (Singleton<GameConfigurator>.Instance.GameModeType == E_GameModeType.SINGLE)
			{
				if (((Component)m_timeTrialValues).gameObject.activeSelf)
				{
					((Component)m_timeTrialValues).gameObject.SetActive(false);
				}
				for (int k = 0; k < m_itemsButtons.Count - 1; k++)
				{
					m_itemsButtons[k].ManageShowPuzzlesAndDeactivateTimeTrial();
				}
				ShowChampionShipUi(isChampionShip: false);
			}
			else if (Singleton<GameConfigurator>.Instance.GameModeType == E_GameModeType.CHAMPIONSHIP)
			{
				ShowChampionShipUi(isChampionShip: true);
				if (((Component)m_timeTrialValues).gameObject.activeSelf)
				{
					((Component)m_timeTrialValues).gameObject.SetActive(false);
				}
			}
			else if (Singleton<GameConfigurator>.Instance.GameModeType == E_GameModeType.TIME_TRIAL)
			{
				((Component)m_timeTrialValues).gameObject.SetActive(true);
				for (int l = 0; l < m_itemsButtons.Count - 1; l++)
				{
					m_itemsButtons[l].ManageShowTimeTrialAndDeactivatePuzzles();
				}
				ShowChampionShipUi(isChampionShip: false);
			}
			SelectTabOnEnter((Toggle)(object)m_tabs[0], useLastSelection);
		}
		((UnityEvent)((Button)m_buttons[0]).onClick).AddListener((UnityAction)OnSubmitTrackOne);
		((UnityEvent)((Button)m_buttons[1]).onClick).AddListener((UnityAction)OnSubmitTrackTwo);
		((UnityEvent)((Button)m_buttons[2]).onClick).AddListener((UnityAction)OnSubmitTrackThree);
		((UnityEvent)((Button)m_buttons[3]).onClick).AddListener((UnityAction)OnSubmitTrackFour);
		((UnityEvent)((Button)m_buttons[4]).onClick).AddListener((UnityAction)OnSubmitTrackRandom);
		((UnityEvent)m_buttons[0].SelectAction).AddListener((UnityAction)OnSelectedTrackOne);
		((UnityEvent)m_buttons[1].SelectAction).AddListener((UnityAction)OnSelectedTrackTwo);
		((UnityEvent)m_buttons[2].SelectAction).AddListener((UnityAction)OnSelectedTrackThree);
		((UnityEvent)m_buttons[3].SelectAction).AddListener((UnityAction)OnSelectedTrackFour);
		((UnityEvent)m_buttons[4].SelectAction).AddListener((UnityAction)OnSelectedTrackRandom);
		SelectButtonOnEnter((Selectable)(object)m_buttons[0], useLastSelection);
		m_hasFinishedEntering = true;
	}

	public override void Exit()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected Obj, but got Unknown
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected Obj, but got Unknown
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Expected Obj, but got Unknown
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Expected Obj, but got Unknown
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Expected Obj, but got Unknown
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Expected Obj, but got Unknown
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Expected Obj, but got Unknown
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Expected Obj, but got Unknown
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Expected Obj, but got Unknown
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Expected Obj, but got Unknown
		((UnityEvent)((Button)m_buttons[0]).onClick).RemoveListener((UnityAction)OnSubmitTrackOne);
		((UnityEvent)((Button)m_buttons[1]).onClick).RemoveListener((UnityAction)OnSubmitTrackTwo);
		((UnityEvent)((Button)m_buttons[2]).onClick).RemoveListener((UnityAction)OnSubmitTrackThree);
		((UnityEvent)((Button)m_buttons[3]).onClick).RemoveListener((UnityAction)OnSubmitTrackFour);
		((UnityEvent)((Button)m_buttons[4]).onClick).RemoveListener((UnityAction)OnSubmitTrackRandom);
		((UnityEvent)m_buttons[0].SelectAction).RemoveListener((UnityAction)OnSelectedTrackOne);
		((UnityEvent)m_buttons[1].SelectAction).RemoveListener((UnityAction)OnSelectedTrackTwo);
		((UnityEvent)m_buttons[2].SelectAction).RemoveListener((UnityAction)OnSelectedTrackThree);
		((UnityEvent)m_buttons[3].SelectAction).RemoveListener((UnityAction)OnSelectedTrackFour);
		((UnityEvent)m_buttons[4].SelectAction).RemoveListener((UnityAction)OnSelectedTrackRandom);
		MenuManager.ShowPage(PAGE.MULTIPLAYER_ROOM, state: false);
		GkNetMgr.Instance.RegisterSynchronizationEndedListener(OnEndSynchronization, register: false);
		base.Exit();
		m_networkTimerDisplay.StopNetworkDisplay();
	}

	private void SetShuffledTracksOnline()
	{
		if (GkNetMgr.Instance.CurrentRoom.MenuTracks != null)
		{
			return;
		}
		TrackId[] array = new TrackId[m_buttons.Length];
		if (Singleton<GameConfigurator>.Instance.GameModeType == E_GameModeType.CHAMPIONSHIP)
		{
			for (int i = 0; i < m_itemsButtons.Count - 1; i++)
			{
				GkUtils.GetTrackIdFromChampionshipAndTrack(i, 0, out array[i]);
			}
			GkUtils.GetTrackIdFromChampionshipAndTrack(Random.Range(0, 4), 0, out array[m_buttons.Length - 1]);
		}
		else
		{
			List<TrackId> list = new List<TrackId>();
			foreach (TrackId value in Enum.GetValues(typeof(TrackId)))
			{
				if (value != TrackId.NONE && value != TrackId.COUNT)
				{
					list.Add(value);
				}
			}
			list = Shuffle(list);
			for (int j = 0; j < m_itemsButtons.Count - 1; j++)
			{
				array[j] = list[j];
			}
			array[m_buttons.Length - 1] = (TrackId)Random.Range(0, 16);
		}
		GkNetMgr.Instance.SetMenuTracks(array, OnSetMenuTracksCompleted);
	}

	private void OnSetMenuTracksCompleted()
	{
		GkNetMgr.Instance.OpenRoomToNewPlayers(open: true);
	}

	private void SetButtonBackgroundOnline()
	{
		if (GkNetMgr.Instance.CurrentRoom.MenuTracks == null)
		{
			return;
		}
		if (Singleton<GameConfigurator>.Instance.GameModeType == E_GameModeType.SINGLE)
		{
			for (int i = 0; i < m_itemsButtons.Count - 1; i++)
			{
				GkUtils.GetChampionshipAndTrackFromTrackId(GkNetMgr.Instance.CurrentRoom.MenuTracks[i], out var championshipIndex, out var trackIndex);
				m_itemsButtons[i].ChangeBackground(PlayerGameEntities.ChampionShipDataList[championshipIndex].Sprites[trackIndex]);
				m_itemsButtons[i].SetTrackIdChampionShipIndexTrackIndex(GkNetMgr.Instance.CurrentRoom.MenuTracks[i], championshipIndex, trackIndex);
			}
		}
		else if (Singleton<GameConfigurator>.Instance.GameModeType == E_GameModeType.CHAMPIONSHIP)
		{
			for (int j = 0; j < m_itemsButtons.Count - 1; j++)
			{
				m_itemsButtons[j].ChangeBackground(UISprites.GrandPrixBackGround[j]);
				m_itemsButtons[j].SetTrackIdChampionShipIndexTrackIndex(GkNetMgr.Instance.CurrentRoom.MenuTracks[j], j, 0);
			}
		}
		GkEventSystem.Current.SelectButton((Selectable)(object)m_buttons[0]);
	}

	public List<T> Shuffle<T>(List<T> list)
	{
		int num = list.Count;
		List<T> list2 = new List<T>(num);
		list2.AddRange(list);
		while (num > 1)
		{
			num--;
			int index = rng.Next(num + 1);
			T value = list2[index];
			list2[index] = list2[num];
			list2[num] = value;
		}
		return list2;
	}

	public override void OnCancelAction()
	{
		if (GkNetMgr.Instance.IsConnected)
		{
			PopupManager.OpenPopup(Localization.instance.Get("POPUP_LEAVING_ROOM"), PopupHD.POPUP_TYPE.LOADING, PopupHD.POPUP_PRIORITY.NORMAL, m_popupRelay);
			m_hasAskedToLeaveRoom = true;
			m_isPhotonOrSessionXboxLeave = false;
			GkNetMgr.Instance.LeaveRoom(OnLeaveCallback);
		}
		else
		{
			AskPreviousMenu(this);
		}
	}

	public override void OnPopupAction()
	{
		if (GkNetMgr.Instance.IsConnected)
		{
			PopupManager.OpenPopup("", PopupHD.POPUP_TYPE.HACK_RANKING, PopupHD.POPUP_PRIORITY.NORMAL, null, OnCloseNewsPopupPage1);
		}
	}

	private void OnCloseNewsPopupPage1(PopupHD.CLOSE_REASON reason)
	{
		if (reason == PopupHD.CLOSE_REASON.VALIDATE)
		{
			PopupManager.OpenPopup("", PopupHD.POPUP_TYPE.HACK_RANKING, PopupHD.POPUP_PRIORITY.NORMAL, null, OnCloseNewsPopupPage2, 1f);
		}
	}

	private void OnCloseNewsPopupPage2(PopupHD.CLOSE_REASON reason)
	{
		if (reason == PopupHD.CLOSE_REASON.VALIDATE)
		{
			PopupManager.OpenPopup("", PopupHD.POPUP_TYPE.HACK_RANKING, PopupHD.POPUP_PRIORITY.NORMAL, null, null, 2f);
		}
	}

	public void RefreshRarityCup(int cup)
	{
		int rank = Singleton<GameSaveManager>.Instance.GetRank(((Object)PlayerGameEntities.ChampionShipDataList[cup]).name, Singleton<GameConfigurator>.Instance.Difficulty);
		m_championshipCup.ChangeRarity(rank, cup);
	}

	public void RefreshChampionship()
	{
		for (int i = 0; i < m_buttons.Length; i++)
		{
			UnlockableItemSate unlockableItemSate;
			if (Singleton<GameConfigurator>.Instance.GameModeType != E_GameModeType.TIME_TRIAL)
			{
				unlockableItemSate = ((Singleton<GameConfigurator>.Instance.ChampionshipPass == null || !((Object)(object)Singleton<GameConfigurator>.Instance.ChampionshipPass.ChampionshipSelectionned == (Object)(object)PlayerGameEntities.ChampionShipDataList[i]) || Singleton<GameConfigurator>.Instance.ChampionshipPass.State == EChampionshipPassState.None || Singleton<GameConfigurator>.Instance.ChampionshipPass.Difficulty != Singleton<GameConfigurator>.Instance.Difficulty) ? Singleton<GameSaveManager>.Instance.GetChampionShipState(((Object)PlayerGameEntities.ChampionShipDataList[i]).name, Singleton<GameConfigurator>.Instance.Difficulty) : UnlockableItemSate.UNLOCKED);
			}
			else if (Singleton<GameConfigurator>.Instance.ChampionshipPass != null && (Object)(object)Singleton<GameConfigurator>.Instance.ChampionshipPass.ChampionshipSelectionned == (Object)(object)PlayerGameEntities.ChampionShipDataList[i] && Singleton<GameConfigurator>.Instance.ChampionshipPass.State != EChampionshipPassState.None)
			{
				unlockableItemSate = UnlockableItemSate.UNLOCKED;
			}
			else
			{
				UnlockableItemSate championShipState = Singleton<GameSaveManager>.Instance.GetChampionShipState(((Object)PlayerGameEntities.ChampionShipDataList[i]).name, Difficulty.EASY);
				UnlockableItemSate championShipState2 = Singleton<GameSaveManager>.Instance.GetChampionShipState(((Object)PlayerGameEntities.ChampionShipDataList[i]).name, Difficulty.NORMAL);
				UnlockableItemSate championShipState3 = Singleton<GameSaveManager>.Instance.GetChampionShipState(((Object)PlayerGameEntities.ChampionShipDataList[i]).name, Difficulty.HARD);
				unlockableItemSate = ((championShipState2 > championShipState3) ? championShipState2 : championShipState3);
				unlockableItemSate = ((championShipState > unlockableItemSate) ? championShipState : unlockableItemSate);
			}
			switch (unlockableItemSate)
			{
			case UnlockableItemSate.NEWUNLOCKED:
			case UnlockableItemSate.UNLOCKED:
				((Component)m_buttons[i]).gameObject.SetActive(true);
				break;
			case UnlockableItemSate.NEWLOCKED:
			case UnlockableItemSate.LOCKED:
				((Component)m_buttons[i]).gameObject.SetActive(true);
				break;
			default:
				((Component)m_buttons[i]).gameObject.SetActive(false);
				break;
			}
		}
	}

	protected void OnLeaveCallback(bool success)
	{
		if (m_isPhotonOrSessionXboxLeave)
		{
			m_popupRelay.Dispatch();
			AskPreviousMenu(this);
		}
		else
		{
			m_isPhotonOrSessionXboxLeave = true;
		}
	}

	protected override void OnNetworkEvent(GkNetMgr.Event evt)
	{
		switch (evt)
		{
		case GkNetMgr.Event.CONNECTION_LOST:
			if (m_hasAskedToLeaveRoom)
			{
				m_popupRelay.Dispatch();
			}
			GkNetMgr.Instance?.HandleDisconnectOrKick(evt, isInMenu: true);
			break;
		case GkNetMgr.Event.CONNECTION_SUCCEEDED:
			if (m_hasAskedToLeaveRoom)
			{
				if (m_isPhotonOrSessionXboxLeave)
				{
					m_popupRelay.Dispatch();
					AskPreviousMenu(this);
				}
				else
				{
					m_isPhotonOrSessionXboxLeave = true;
				}
			}
			else
			{
				GkNetMgr.Instance.HandleDisconnectOrKick(evt, isInMenu: true);
			}
			break;
		case GkNetMgr.Event.TRACKS_SELECTION_UPDATED:
			SetButtonBackgroundOnline();
			break;
		case GkNetMgr.Event.OTHER_PLAYER_LEFT_ROOM:
		case GkNetMgr.Event.PLAYER_TRACK_VOTE_UPDATED:
			UpdateVotes();
			break;
		case GkNetMgr.Event.MUST_GO_TO_RACE:
			UseLastSavePlayerConfig();
			GameManager.StartFirstRace();
			break;
		}
	}

	protected void OnEndSynchronization(GkNetMgr.SynchroPoint point)
	{
		if (point == GkNetMgr.SynchroPoint.READY_TO_GO && GkNetMgr.Instance.Players.Count > 1)
		{
			GkNetMgr.Instance.StopTimer();
			if (GkNetMgr.Instance.IsMasterClient)
			{
				GkNetMgr.Instance.GoToRace();
			}
		}
	}

	private void UpdateVotes()
	{
		for (int i = 0; i < m_itemsButtons.Count; i++)
		{
			int num = 0;
			foreach (GkNetMgr.Player value in GkNetMgr.Instance.Players.Values)
			{
				if (value.TrackVote == i)
				{
					num++;
				}
			}
			m_itemsButtons[i].ShowVote(isMultiPlayer: true);
			m_itemsButtons[i].SetVote(num);
		}
	}

	private void UseLastSavePlayerConfig()
	{
		Singleton<GameSaveManager>.Instance.GetPlayerConfig(out var character, out var kart, out var custom, out var hat);
		PlayerConfig playerConfig = Singleton<GameConfigurator>.Instance.GetPlayerConfig();
		playerConfig.Character = character;
		playerConfig.Kart = kart;
		playerConfig.m_oHat = PlayerGameEntities.HatDictionary[hat];
		playerConfig.m_oKartCustom = PlayerGameEntities.KartCustomDictionary[custom];
	}

	private void SetLocalizationTexts()
	{
		Localization instance = Localization.instance;
		if (!((Object)(object)instance == (Object)null))
		{
			((TMP_Text)m_buttonsLabels[0]).text = instance.Get("MENU_GAMEMODE_SINGLERACE");
			((TMP_Text)m_buttonsLabels[1]).text = instance.Get("MENU_GAMEMODE_CHAMPIONSHIP");
			((TMP_Text)m_buttonsLabels[2]).text = instance.Get("MENU_GAMEMODE_TIMETRIAL");
			((TMP_Text)m_buttonsLabels[3]).text = instance.Get("MENU_GAMEMODE_TIMETRIAL");
			((TMP_Text)m_buttonsLabels[4]).text = instance.Get("MENU_GAMEMODE_TIMETRIAL");
		}
	}

	private void GoToKartSelection()
	{
		AskNextMenu(MenuManager.GetCurrentKartSelection(), this);
	}

	private string GetcurrentRequest(int grandPrixId, int trackId)
	{
		return grandPrixId + "_" + trackId;
	}

	private void GetOnlineWorldRecordCallback(int grandPrixId, int trackId, TimeSpan time, bool isSuccess)
	{
		uint board = GkLeaderboardManager.GetBoard(grandPrixId, trackId);
		m_listCurrentLeaderboard.Remove(GetcurrentRequest(grandPrixId, trackId));
		if (!isSuccess)
		{
			FailToRetrieveWorldRecord();
		}
		else
		{
			m_worldRecords[board] = time.FormatRaceTime();
		}
		if (m_awaitingBoard == board)
		{
			m_timeTrialValues.SetWorldRecord(m_worldRecords[board]);
		}
	}

	private void UpdateTimeTrialValues(int button)
	{
		string trackName = Singleton<GameConfigurator>.Instance.ChampionShipData.Tracks[button];
		m_isTimeTrial = Singleton<GameConfigurator>.Instance.GameModeType == E_GameModeType.TIME_TRIAL;
		int index = Singleton<GameConfigurator>.Instance.ChampionShipData.Index;
		m_timeTrialValues.Init(index, button, trackName, m_isTimeTrial);
		if (!m_isTimeTrial)
		{
			return;
		}
		m_awaitingBoard = GkLeaderboardManager.GetBoard(index, button);
		if (string.IsNullOrEmpty(m_worldRecords[m_awaitingBoard]) && !m_listCurrentLeaderboard.Contains(GetcurrentRequest(index, button)))
		{
			if (m_delayGetWorldRecordCo != null)
			{
				((MonoBehaviour)this).StopCoroutine(m_delayGetWorldRecordCo);
			}
			m_delayGetWorldRecordCo = ((MonoBehaviour)this).StartCoroutine(DelayGetWorldRecord(index, button));
		}
		else
		{
			m_timeTrialValues.SetWorldRecord(m_worldRecords[m_awaitingBoard]);
		}
	}

	private void FailToRetrieveWorldRecord()
	{
		string text = TimeSpanExtensions.FormatRaceTime(default);
		for (int i = 0; i < m_worldRecords.Length; i++)
		{
			m_worldRecords[i] = text;
		}
	}

	private IEnumerator DelayGetWorldRecord(int grandPrixId, int trackId)
	{
		yield return WAIT_DELAY_BEFORE_CALLING_LEADERBOARD;
		m_worldRecords[m_awaitingBoard] = TimeSpanExtensions.FormatRaceTime(default);
		m_listCurrentLeaderboard.Add(GetcurrentRequest(grandPrixId, trackId));
		GkLeaderboardManager.GetWorldRecord(grandPrixId, trackId, GetOnlineWorldRecordCallback);
		m_delayGetWorldRecordCo = null;
	}

	static MenuHDTrackSelection()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected Obj, but got Unknown
	}
}
