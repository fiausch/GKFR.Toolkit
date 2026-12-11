using System;
using System.Collections;
using System.Collections.Generic;
using Aube;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MenuHDLeaderboardTimeTrial : AbstractMenuHD
{
	private enum TAB
	{
		CUP_ONE,
		CUP_TWO,
		CUP_THREE,
		CUP_FOUR
	}

	private enum RANKING_FILTER
	{
		WORLD,
		FRIENDS
	}

	[Serializable]
	private class TabsArray : EnumArray<TAB, BetterToggle>
	{
	}

	private const int NB_TRACK_PER_CUP = 4;

	private const float BONUS_SIZE_MASK = 1f;

	private const float FIXED_DELAY = 999f;

	private const float DELAY_SECONDS = 60f;

	private const int MAX_CALL_PER_MINUTE = 20;

	private const float SMALL_DELAY = 0.5f;

	private const float DELAY_BEFORE_CALLING_LEADERBOARD = 0.75f;

	[SerializeField]
	private TabsArray m_tabs;

	[SerializeField]
	private TextMeshProUGUI m_selectedCupTrackText;

	[Header("Content")]
	[SerializeField]
	private LeaderboardTimeTrialItem[] m_items = new LeaderboardTimeTrialItem[7];

	[SerializeField]
	private RectTransform m_maskTopPlayers;

	[SerializeField]
	private RectTransform m_maskLastPlayers;

	[SerializeField]
	private RectTransform m_separatorTop;

	[SerializeField]
	private RectTransform m_separatorLast;

	[SerializeField]
	private GameObject m_loadingAnim;

	[Header("Bottom")]
	[SerializeField]
	private InfoBox m_infoBox;

	[SerializeField]
	private TextMeshProUGUI m_rankingFilterButtonText;

	[Header("Xbox")]
	[SerializeField]
	private InputBarButton m_showGamerCardButton;

	private TAB m_selectedGrandPrix;

	private int m_selectedTrackIndex;

	private float m_itemHeight;

	private RANKING_FILTER m_currentRankingFilter;

	private Coroutine m_waitBeforeUpdatingLeaderboardRows;

	private LeaderboardManager.LeaderboardRow[] m_savedPlayerLeaderboardRows = new LeaderboardManager.LeaderboardRow[16];

	private List<LeaderboardManager.LeaderboardRow>[] m_savedWorldLeaderboardRows = new List<LeaderboardManager.LeaderboardRow>[16];

	private List<LeaderboardManager.LeaderboardRow>[] m_savedFriendLeaderboardRows = new List<LeaderboardManager.LeaderboardRow>[16];

	private List<float> m_callsDelayRemaining = new List<float>(20);

	private uint m_awaitingBoard;

	public override void Init(int playerId, Camera cam)
	{
		base.Init(playerId, cam);
		((UnityEvent<bool>)(object)((Toggle)m_tabs[0]).onValueChanged).AddListener((UnityAction<bool>)OnValueChangedTabOne);
		((UnityEvent<bool>)(object)((Toggle)m_tabs[1]).onValueChanged).AddListener((UnityAction<bool>)OnValueChangedTabTwo);
		((UnityEvent<bool>)(object)((Toggle)m_tabs[2]).onValueChanged).AddListener((UnityAction<bool>)OnValueChangedTabThree);
		((UnityEvent<bool>)(object)((Toggle)m_tabs[3]).onValueChanged).AddListener((UnityAction<bool>)OnValueChangedTabFour);
		((TMP_Text)m_rankingFilterButtonText).text = Localization.instance.Get("MENU_INPUTBAR_WORLD");
		TextMeshProUGUI componentInChildren = ((Component)m_infoBox).GetComponentInChildren<TextMeshProUGUI>();
		if ((Object)(object)componentInChildren != (Object)null)
		{
			((TMP_Text)componentInChildren).fontStyle = (FontStyles)16;
		}
	}

	public override void Enter(bool useLastSelection)
	{
		base.Enter(useLastSelection);
		((Component)m_showGamerCardButton).gameObject.SetActive(false);
		ClearDisplay();
		m_loadingAnim.SetActive(true);
		Action<bool> action = (bool result) =>
		{
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			m_callsDelayRemaining.Clear();
			for (int i = 0; i < m_savedWorldLeaderboardRows.Length; i++)
			{
				m_savedPlayerLeaderboardRows[i] = default;
				m_savedWorldLeaderboardRows[i] = null;
				m_savedFriendLeaderboardRows[i] = null;
			}
			m_selectedGrandPrix = TAB.CUP_ONE;
			m_selectedTrackIndex = 0;
			Singleton<GameConfigurator>.Instance.SetChampionshipData(PlayerGameEntities.ChampionShipDataList[(int)m_selectedGrandPrix], _WithPass: false);
			m_itemHeight = ((Component)m_items[0]).GetComponent<RectTransform>().sizeDelta.y;
			SetRankingFilter(RANKING_FILTER.WORLD, updateLeaderboard: false);
			LayoutRebuilder.ForceRebuildLayoutImmediate(((Component)m_rankingFilterButtonText).GetComponent<RectTransform>());
			GkInputModule instance = GkInputModule.Instance;
			instance.PrimaryMove = (GkInputModule.MoveEvent)Delegate.Combine(instance.PrimaryMove, new GkInputModule.MoveEvent(OnPrimaryMove));
			SelectTabOnEnter((Toggle)(object)m_tabs[0], useLastSelection);
		};
		GkLeaderboardManager.RegisterEventListener(OnNetworkEventLB, register: true);
		action(obj: true);
	}

	public override void Exit()
	{
		base.Exit();
		GkLeaderboardManager.RegisterEventListener(OnNetworkEventLB, register: false);
		GkInputModule instance = GkInputModule.Instance;
		instance.PrimaryMove = (GkInputModule.MoveEvent)Delegate.Remove(instance.PrimaryMove, new GkInputModule.MoveEvent(OnPrimaryMove));
	}

	public override void OnCancelAction()
	{
		AskPreviousMenu(this);
	}

	public override void OnSecondaryAction()
	{
		ChangeRankingFilter();
	}

	private void Update()
	{
		int num = -1;
		for (int i = 0; i < m_callsDelayRemaining.Count && m_callsDelayRemaining[i] != 999f; i++)
		{
			m_callsDelayRemaining[i] -= Time.deltaTime;
			if (m_callsDelayRemaining[i] < 0f)
			{
				num = i;
			}
		}
		if (num >= 0)
		{
			m_callsDelayRemaining.RemoveRange(0, num + 1);
		}
	}

	private void OnSelectCup(TAB cup)
	{
		m_selectedGrandPrix = cup;
		m_selectedTrackIndex = 0;
		Singleton<GameConfigurator>.Instance.SetChampionshipData(PlayerGameEntities.ChampionShipDataList[(int)m_selectedGrandPrix], _WithPass: false);
		UpdateLeaderboardDisplay();
	}

	private void OnValueChangedTabOne(bool value)
	{
		if (value)
		{
			OnSelectCup(TAB.CUP_ONE);
		}
	}

	private void OnValueChangedTabTwo(bool value)
	{
		if (value)
		{
			OnSelectCup(TAB.CUP_TWO);
		}
	}

	private void OnValueChangedTabThree(bool value)
	{
		if (value)
		{
			OnSelectCup(TAB.CUP_THREE);
		}
	}

	private void OnValueChangedTabFour(bool value)
	{
		if (value)
		{
			OnSelectCup(TAB.CUP_FOUR);
		}
	}

	private void ClearDisplay()
	{
		((Component)m_maskTopPlayers).gameObject.SetActive(false);
		((Component)m_maskLastPlayers).gameObject.SetActive(false);
		((Component)m_separatorTop).gameObject.SetActive(false);
		((Component)m_separatorLast).gameObject.SetActive(false);
		((Transform)m_separatorTop).SetAsLastSibling();
		((Transform)m_separatorLast).SetAsLastSibling();
		m_loadingAnim.SetActive(false);
		for (int i = 0; i < m_items.Length; i++)
		{
			m_items[i].Reset();
		}
		((TMP_Text)m_selectedCupTrackText).text = "";
	}

	private void UpdateLeaderboardDisplay()
	{
		ClearDisplay();
		((TMP_Text)m_selectedCupTrackText).text = Singleton<GameConfigurator>.Instance.ChampionShipData.ChampionShipName + " - " + Singleton<GameConfigurator>.Instance.ChampionShipData.TracksName[m_selectedTrackIndex];
		m_awaitingBoard = GkLeaderboardManager.GetBoard((int)m_selectedGrandPrix, m_selectedTrackIndex);
		CheckCacheAndUpdateLeaderboardRows((int)m_selectedGrandPrix, m_selectedTrackIndex, m_currentRankingFilter);
	}

	private void OnPrimaryMove(int playerId, AxisEventData axisEventData)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Invalid comparison between Unknown and I4
		if (!GkEventSystem.Current.IsButtonInputLocked(playerId))
		{
			if ((int)axisEventData.moveDir == 0)
			{
				m_selectedTrackIndex = ((m_selectedTrackIndex == 0) ? (m_selectedTrackIndex = 3) : (m_selectedTrackIndex - 1));
				UpdateLeaderboardDisplay();
			}
			else if ((int)axisEventData.moveDir == 2)
			{
				m_selectedTrackIndex = (m_selectedTrackIndex + 1) % 4;
				UpdateLeaderboardDisplay();
			}
		}
	}

	private void CheckCacheAndUpdateLeaderboardRows(int selectedGrandPrix, int selectedTrackIndex, RANKING_FILTER filter)
	{
		uint board = GkLeaderboardManager.GetBoard(selectedGrandPrix, selectedTrackIndex);
		List<LeaderboardManager.LeaderboardRow>[] array = ((filter == RANKING_FILTER.WORLD) ? m_savedWorldLeaderboardRows : m_savedFriendLeaderboardRows);
		if (array[board] != null)
		{
			OnGettingLeaderboardRows(m_savedPlayerLeaderboardRows[board], array[board]);
			return;
		}
		if (m_waitBeforeUpdatingLeaderboardRows != null)
		{
			((MonoBehaviour)this).StopCoroutine(m_waitBeforeUpdatingLeaderboardRows);
		}
		m_waitBeforeUpdatingLeaderboardRows = ((MonoBehaviour)this).StartCoroutine(WaitBeforeUpdatingLeaderboardRows(selectedGrandPrix, selectedTrackIndex, filter));
	}

	private void UpdateLeaderboardRows(int selectedGrandPrix, int selectedTrackIndex, RANKING_FILTER filter)
	{
		int num = ((filter != RANKING_FILTER.WORLD) ? 1 : 2);
		if (m_callsDelayRemaining.Count < 20 - (num - 1))
		{
			if (filter == RANKING_FILTER.WORLD)
			{
				m_callsDelayRemaining.Add(999f);
				m_callsDelayRemaining.Add(999f);
				GkLeaderboardManager.GetWorldLeaderboardRows(selectedGrandPrix, selectedTrackIndex, OnGettingWorldLeaderboardRows);
			}
			else
			{
				m_callsDelayRemaining.Add(999f);
				GkLeaderboardManager.GetFriendLeaderboardRows(selectedGrandPrix, selectedTrackIndex, OnGettingFriendLeaderboardRows);
			}
		}
		else
		{
			PopupManager.OpenPopup(Localization.instance.Get("NETWORK_WAITING_SERVER"), PopupHD.POPUP_TYPE.TIMER_AUTOCLOSE, PopupHD.POPUP_PRIORITY.NETWORK, null, OnCloseTimerPopup, m_callsDelayRemaining[num - 1] + 0.5f);
		}
	}

	private void OnGettingWorldLeaderboardRows(uint board, LeaderboardManager.LeaderboardRow playerRow, List<LeaderboardManager.LeaderboardRow> rows)
	{
		StartUpdatingDelays(2);
		if (rows != null)
		{
			m_savedPlayerLeaderboardRows[board] = playerRow;
			if (rows.Count > 7)
			{
				rows = rows.GetRange(0, 7);
			}
			m_savedWorldLeaderboardRows[board] = rows;
			if (m_awaitingBoard == board && m_currentRankingFilter == RANKING_FILTER.WORLD)
			{
				OnGettingLeaderboardRows(playerRow, rows);
			}
		}
	}

	private void OnGettingFriendLeaderboardRows(uint board, List<LeaderboardManager.LeaderboardRow> rows)
	{
		StartUpdatingDelays(1);
		if (rows != null)
		{
			m_savedFriendLeaderboardRows[board] = rows;
			if (m_awaitingBoard == board && m_currentRankingFilter == RANKING_FILTER.FRIENDS)
			{
				OnGettingLeaderboardRows(default, rows);
			}
		}
	}

	private void OnGettingLeaderboardRows(LeaderboardManager.LeaderboardRow playerRow, List<LeaderboardManager.LeaderboardRow> rows)
	{
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		m_loadingAnim.SetActive(false);
		((Transform)m_separatorTop).SetAsLastSibling();
		((Transform)m_separatorLast).SetAsLastSibling();
		int num = (int)((rows.Count > 0) ? rows[0].rank : 0);
		bool flag = true;
		LeaderboardTimeTrialInfo newInfo = default;
		for (int i = 0; i < rows.Count; i++)
		{
			newInfo.rowIndex = i;
			newInfo.rank = (int)(rows[i].rank - 1);
			newInfo.nickname = rows[i].player;
			newInfo.onlineId = rows[i].playerUniqueId;
			newInfo.bestTime = (int)rows[i].data;
			newInfo.UpdateCombination(rows[i].secondaryData);
			newInfo.isPlayer = rows[i].rank == playerRow.rank && rows[i].player == playerRow.player;
			if (Mathf.Abs(num - newInfo.rank) > 1)
			{
				if (flag)
				{
					((Component)m_maskTopPlayers).gameObject.SetActive(true);
					m_maskTopPlayers.sizeDelta = new Vector2(m_maskTopPlayers.sizeDelta.x, m_itemHeight * (float)i + 1f);
					((Component)m_separatorTop).gameObject.SetActive(true);
					((Transform)m_separatorTop).SetSiblingIndex(((Component)m_items[i]).transform.GetSiblingIndex());
					flag = false;
				}
				else
				{
					float num2 = m_items.Length - i;
					((Component)m_maskLastPlayers).gameObject.SetActive(true);
					m_maskLastPlayers.sizeDelta = new Vector2(m_maskLastPlayers.sizeDelta.x, m_itemHeight * num2 + 1f);
					((Component)m_separatorLast).gameObject.SetActive(true);
					((Transform)m_separatorLast).SetSiblingIndex(((Component)m_items[i]).transform.GetSiblingIndex());
				}
			}
			num = newInfo.rank;
			m_items[i].UpdateInfo(newInfo);
		}
	}

	private void StartUpdatingDelays(int nbDelayToStartUpdating)
	{
		int i = 0;
		int num = 0;
		for (; i < m_callsDelayRemaining.Count; i++)
		{
			if (num >= nbDelayToStartUpdating)
			{
				break;
			}
			if (m_callsDelayRemaining[i] == 999f)
			{
				m_callsDelayRemaining[i] = 60f;
				num++;
			}
		}
	}

	private void ChangeRankingFilter()
	{
		switch (m_currentRankingFilter)
		{
		case RANKING_FILTER.WORLD:
			SetRankingFilter(RANKING_FILTER.FRIENDS);
			break;
		case RANKING_FILTER.FRIENDS:
			SetRankingFilter(RANKING_FILTER.WORLD);
			break;
		}
	}

	private void SetRankingFilter(RANKING_FILTER filter, bool updateLeaderboard = true)
	{
		m_currentRankingFilter = filter;
		switch (m_currentRankingFilter)
		{
		case RANKING_FILTER.WORLD:
			m_infoBox.SetText(Localization.instance.Get("MENU_LEADERBOARD_TIME_TRIAL_WORLD_RANKING"));
			((TMP_Text)m_rankingFilterButtonText).text = Localization.instance.Get("MENU_INPUTBAR_FRIENDS");
			break;
		case RANKING_FILTER.FRIENDS:
			m_infoBox.SetText(Localization.instance.Get("MENU_LEADERBOARD_TIME_TRIAL_FRIENDS_RANKING"));
			((TMP_Text)m_rankingFilterButtonText).text = Localization.instance.Get("MENU_INPUTBAR_WORLD");
			break;
		}
		if (updateLeaderboard)
		{
			UpdateLeaderboardDisplay();
		}
	}

	private IEnumerator WaitBeforeUpdatingLeaderboardRows(int selectedGrandPrix, int selectedTrackIndex, RANKING_FILTER rankFilter)
	{
		m_loadingAnim.SetActive(true);
		yield return (object)new WaitForSeconds(0.75f);
		UpdateLeaderboardRows(selectedGrandPrix, selectedTrackIndex, rankFilter);
		m_waitBeforeUpdatingLeaderboardRows = null;
	}

	private void OnCloseTimerPopup(PopupHD.CLOSE_REASON reason)
	{
		if (reason == PopupHD.CLOSE_REASON.TIMER)
		{
			UpdateLeaderboardRows((int)m_selectedGrandPrix, m_selectedTrackIndex, m_currentRankingFilter);
		}
		else
		{
			AskPreviousMenu(this);
		}
	}

	private void OnCloseConnectionLostPopup(PopupHD.CLOSE_REASON reason)
	{
		AskPreviousMenu(this);
	}

	protected void OnNetworkEventLB(GkLeaderboardManager.Event evt)
	{
		if (evt == GkLeaderboardManager.Event.CONNECTION_LOST)
		{
			PopupManager.OpenPopup(Localization.instance.Get("MENU_POPUP_ERROR_FAIL_CONNECTION"), PopupHD.POPUP_TYPE.ERROR, PopupHD.POPUP_PRIORITY.NETWORK, null, OnCloseConnectionLostPopup);
		}
	}
}
