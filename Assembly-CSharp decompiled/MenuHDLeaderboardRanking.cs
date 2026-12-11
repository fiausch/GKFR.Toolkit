using System;
using System.Collections;
using System.Collections.Generic;
using Aube;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MenuHDLeaderboardRanking : AbstractMenuHD
{
	private enum RANKING_FILTER
	{
		WORLD,
		FRIENDS
	}

	private const float BONUS_SIZE_MASK = 1f;

	private const float FIXED_DELAY = 999f;

	private const float DELAY_SECONDS = 60f;

	private const int MAX_CALL_PER_MINUTE = 20;

	private const float SMALL_DELAY = 0.5f;

	private const float DELAY_BEFORE_CALLING_LEADERBOARD = 0.75f;

	[Header("Content")]
	[SerializeField]
	private LeaderboardRankingItem[] m_items = new LeaderboardRankingItem[7];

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

	[SerializeField]
	private TextMeshProUGUI m_rankingTitleText;

	[SerializeField]
	private Image m_firstRankGlow;

	[Header("Bottom")]
	[SerializeField]
	private InfoBox m_infoBox;

	[SerializeField]
	private TextMeshProUGUI m_rankingFilterButtonText;

	[Header("Xbox")]
	[SerializeField]
	private InputBarButton m_showGamerCardButton;

	[Header("Other")]
	[SerializeField]
	private InputBar m_inputBar_Right;

	private float m_itemHeight;

	private RANKING_FILTER m_currentRankingFilter;

	private Coroutine m_waitBeforeUpdatingLeaderboardRows;

	private LeaderboardManager.LeaderboardRow m_savedPlayerLeaderboardRow;

	private List<LeaderboardManager.LeaderboardRow> m_savedWorldLeaderboardRows = new List<LeaderboardManager.LeaderboardRow>();

	private List<LeaderboardManager.LeaderboardRow> m_savedFriendLeaderboardRows = new List<LeaderboardManager.LeaderboardRow>();

	private List<float> m_callsDelayRemaining = new List<float>(20);

	private uint m_awaitingBoard;

	public override void Init(int playerId, Camera cam)
	{
		base.Init(playerId, cam);
		SetLocalizationTexts();
	}

	private void SetLocalizationTexts()
	{
		Localization instance = Localization.instance;
		if (!((Object)(object)instance == (Object)null))
		{
			((TMP_Text)m_rankingTitleText).text = instance.Get("MENU_LEADERBOARD_RANKING_TITLE");
			((TMP_Text)m_rankingFilterButtonText).text = Localization.instance.Get("MENU_INPUTBAR_FRIENDS");
		}
	}

	public override void Enter(bool useLastSelection)
	{
		base.Enter(useLastSelection);
		SetLocalizationTexts();
		((Component)m_showGamerCardButton).gameObject.SetActive(false);
		ClearDisplay();
		m_loadingAnim.SetActive(true);
		((Component)m_inputBar_Right).gameObject.SetActive(false);
		Action<bool> action = (bool result) =>
		{
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			m_callsDelayRemaining.Clear();
			m_savedPlayerLeaderboardRow = default;
			m_savedWorldLeaderboardRows = null;
			m_savedFriendLeaderboardRows = null;
			m_itemHeight = ((Component)m_items[0]).GetComponent<RectTransform>().sizeDelta.y;
			((Component)m_inputBar_Right).gameObject.SetActive(true);
			m_inputBar_Right.SetOfflineElemenentsState(value: true);
			SetRankingFilter(RANKING_FILTER.WORLD, updateLeaderboard: false);
			LayoutRebuilder.ForceRebuildLayoutImmediate(((Component)m_inputBar_Right).GetComponent<RectTransform>());
			UpdateLeaderboardDisplay();
		};
		GkLeaderboardManager.RegisterEventListener(OnNetworkEventLB, register: true);
		action(obj: true);
	}

	public override void Exit()
	{
		base.Exit();
		GkLeaderboardManager.RegisterEventListener(OnNetworkEventLB, register: false);
	}

	public override void OnCancelAction()
	{
		AskPreviousMenu(this);
	}

	public override void OnSecondaryAction()
	{
		ChangeRankingFilter();
	}

	public override void OnPopupAction()
	{
		PopupManager.OpenPopup("", PopupHD.POPUP_TYPE.HACK_RANKING, PopupHD.POPUP_PRIORITY.NORMAL, null, OnCloseNewsPopupPage1);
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
	}

	private void UpdateLeaderboardDisplay()
	{
		ClearDisplay();
		m_awaitingBoard = GkLeaderboardManager.GetSpecialBoard(GkLeaderboardManager.SpecialLeaderboard.RANKING);
		CheckCacheAndUpdateLeaderboardRows(m_currentRankingFilter);
	}

	private void CheckCacheAndUpdateLeaderboardRows(RANKING_FILTER filter)
	{
		List<LeaderboardManager.LeaderboardRow> list = ((filter == RANKING_FILTER.WORLD) ? m_savedWorldLeaderboardRows : m_savedFriendLeaderboardRows);
		if (list != null)
		{
			OnGettingLeaderboardRows(m_savedPlayerLeaderboardRow, list);
			return;
		}
		if (m_waitBeforeUpdatingLeaderboardRows != null)
		{
			((MonoBehaviour)this).StopCoroutine(m_waitBeforeUpdatingLeaderboardRows);
		}
		m_waitBeforeUpdatingLeaderboardRows = ((MonoBehaviour)this).StartCoroutine(WaitBeforeUpdatingLeaderboardRows(filter));
	}

	private void UpdateLeaderboardRows(RANKING_FILTER filter)
	{
		int num = ((filter != RANKING_FILTER.WORLD) ? 1 : 2);
		if (m_callsDelayRemaining.Count < 20 - (num - 1))
		{
			if (filter == RANKING_FILTER.WORLD)
			{
				m_callsDelayRemaining.Add(999f);
				m_callsDelayRemaining.Add(999f);
				GkLeaderboardManager.GetWorldSpecialLeaderboardRows(GkLeaderboardManager.SpecialLeaderboard.RANKING, OnGettingWorldLeaderboardRows);
			}
			else
			{
				m_callsDelayRemaining.Add(999f);
				GkLeaderboardManager.GetFriendSpecialLeaderboardRows(GkLeaderboardManager.SpecialLeaderboard.RANKING, OnGettingFriendLeaderboardRows);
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
			m_savedPlayerLeaderboardRow = playerRow;
			if (rows.Count > 7)
			{
				rows = rows.GetRange(0, 7);
			}
			m_savedWorldLeaderboardRows = rows;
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
			m_savedFriendLeaderboardRows = rows;
			if (m_awaitingBoard == board && m_currentRankingFilter == RANKING_FILTER.FRIENDS)
			{
				OnGettingLeaderboardRows(default, rows);
			}
		}
	}

	private void OnGettingLeaderboardRows(LeaderboardManager.LeaderboardRow playerRow, List<LeaderboardManager.LeaderboardRow> rows)
	{
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		m_loadingAnim.SetActive(false);
		((Transform)m_separatorTop).SetAsLastSibling();
		((Transform)m_separatorLast).SetAsLastSibling();
		((Component)m_firstRankGlow).gameObject.SetActive(rows.Count > 0 && GkLeaderboardManager.MultiplayerRankScore.GetRacesFinished((int)rows[0].data) >= 10);
		int num = (int)((rows.Count > 0) ? rows[0].rank : 0);
		bool flag = true;
		LeaderboardRankingInfo newInfo = default;
		for (int i = 0; i < rows.Count; i++)
		{
			newInfo.rowIndex = i;
			newInfo.rank = (int)(rows[i].rank - 1);
			newInfo.nickname = rows[i].player;
			newInfo.onlineId = rows[i].playerUniqueId;
			newInfo.isPlayer = rows[i].rank == playerRow.rank && rows[i].player == playerRow.player;
			newInfo.multiplayerRankScore = (int)rows[i].data;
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

	private IEnumerator WaitBeforeUpdatingLeaderboardRows(RANKING_FILTER rankFilter)
	{
		m_loadingAnim.SetActive(true);
		yield return (object)new WaitForSeconds(0.75f);
		UpdateLeaderboardRows(rankFilter);
		m_waitBeforeUpdatingLeaderboardRows = null;
	}

	private void OnCloseTimerPopup(PopupHD.CLOSE_REASON reason)
	{
		if (reason == PopupHD.CLOSE_REASON.TIMER)
		{
			UpdateLeaderboardRows(m_currentRankingFilter);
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
