using System.Collections.Generic;
using Aube;
using Aube.Relays;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MenuHDMultiplayerGameList : AbstractMenuHD
{
	private const int WINDOW_SIZE = 3;

	private const int MINIMUM_INSTANTIATED_ROOMS = 10;

	[SerializeField]
	private MultiplayerGameListItem m_roomPrefab;

	[SerializeField]
	private TextMeshProUGUI m_titleLabel;

	[SerializeField]
	private ScrollRect m_scrollRect;

	[SerializeField]
	private Transform m_rootList;

	[SerializeField]
	private InputBarButton m_refreshButton;

	private List<MultiplayerGameListItem> m_instantiatedRooms = new List<MultiplayerGameListItem>();

	private List<MultiplayerGameListItem> m_roomItems = new List<MultiplayerGameListItem>();

	private MultiplayerGameListItem m_selectedItem;

	private int m_centeredIndex = 3;

	private Relay m_closePopupRelay = new Relay();

	private bool m_isLocalSwitchNetwork;

	private string m_roomIdToJoinAfterRoomListUpdate;

	public override void Enter(bool useLastSelection)
	{
		base.Enter(useLastSelection);
		m_isLocalSwitchNetwork = GkNetMgr.Instance.Network == GkNetMgr.NetworkType.NINTENDO_SWITCH_LOCAL_WIRELESS;
		((Component)m_refreshButton).gameObject.SetActive(m_isLocalSwitchNetwork);
		((TMP_Text)m_titleLabel).text = (m_isLocalSwitchNetwork ? Localization.instance.Get("MULTIPLAYER_JOIN_TITLE") : Localization.instance.Get("MULTIPLAYER_GAME_LIST_TITLE"));
		if (m_isLocalSwitchNetwork)
		{
			m_roomIdToJoinAfterRoomListUpdate = null;
			AskRequestRoomList();
		}
		else
		{
			GkNetMgr.Instance.FindFriends();
		}
	}

	public override void OnCancelAction()
	{
		AskPreviousMenu(this);
	}

	public override void OnSecondaryAction()
	{
		if (m_isLocalSwitchNetwork)
		{
			AskRequestRoomList();
		}
	}

	public void OnSelectItem(MultiplayerGameListItem item)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		m_selectedItem = item;
		m_centeredIndex = ScrollRectExtensions.GetNewCenteredIndex(m_selectedItem.Index, m_centeredIndex, 3);
		if (m_centeredIndex < m_roomItems.Count)
		{
			Vector2 localPosition = Vector2.op_Implicit(((Transform)m_roomItems[m_centeredIndex].RectTransform).localPosition);
			((Transform)m_scrollRect.content).localPosition = Vector2.op_Implicit(m_scrollRect.GetSnapToPositionToBringChildIntoView(localPosition));
		}
	}

	public void JoinRoom(GkNetMgr.Room room)
	{
		PopupManager.OpenPopup(Localization.instance.Get("MENU_POPUP_CONNECTION_PROGRESS"), PopupHD.POPUP_TYPE.LOADING, PopupHD.POPUP_PRIORITY.NETWORK, m_closePopupRelay);
		if (m_isLocalSwitchNetwork)
		{
			RefreshRoomListAndTryJoining(room);
		}
		else
		{
			GkNetMgr.Instance.JoinRoom(room);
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

	protected override void OnNetworkEvent(GkNetMgr.Event evt)
	{
		switch (evt)
		{
		case GkNetMgr.Event.CONNECTION_LOST:
			m_closePopupRelay.Dispatch();
			PopupManager.OpenPopup(Localization.instance.Get("MENU_POPUP_ERROR_FAIL_CONNECTION"), PopupHD.POPUP_TYPE.ERROR, PopupHD.POPUP_PRIORITY.NETWORK);
			MenuManager.OrderPreviousMenu(PAGE.GAMETYPE_MENU);
			break;
		case GkNetMgr.Event.DISCONNECTION_SUCCEEDED:
			m_closePopupRelay.Dispatch();
			break;
		case GkNetMgr.Event.FRIEND_LIST_UPDATED:
			foreach (GkNetMgr.Friend friend in GkNetMgr.Instance.FriendList)
			{
				_ = friend;
			}
			UpdateRoomListItems();
			break;
		case GkNetMgr.Event.ROOM_LIST_UPDATED:
			((Component)m_refreshButton).gameObject.SetActive(m_isLocalSwitchNetwork);
			if (Object.op_Implicit((Object)(object)Aube.Singleton<FriendManager>.Instance) && GkNetMgr.Instance.Network == GkNetMgr.NetworkType.PHOTON_CLOUD)
			{
				GkNetMgr.Instance.FindFriends();
				break;
			}
			UpdateRoomListItems();
			if (m_roomIdToJoinAfterRoomListUpdate != null)
			{
				JoinRoomAfterRoomListUpdate();
			}
			break;
		case GkNetMgr.Event.ROOM_ENTRY_FAILED:
			m_closePopupRelay.Dispatch();
			PopupManager.OpenPopup(Localization.instance.Get("MENU_POPUP_SERVER_CONNECTION_ERROR"), PopupHD.POPUP_TYPE.ERROR, PopupHD.POPUP_PRIORITY.NETWORK);
			break;
		case GkNetMgr.Event.ROOM_JOINED:
			m_closePopupRelay.Dispatch();
			Singleton<GameConfigurator>.Instance.GameModeType = GkNetMgr.Instance.CurrentRoom.GameModeType;
			AskNextMenu(PAGE.TRACKSELECTION_MENU, this);
			break;
		}
	}

	private void RefreshRoomListAndTryJoining(GkNetMgr.Room room)
	{
		m_roomIdToJoinAfterRoomListUpdate = room.Id;
	}

	private void JoinRoomAfterRoomListUpdate()
	{
		foreach (GkNetMgr.Room rooms in GkNetMgr.Instance.RoomsList)
		{
			if (rooms.Id == m_roomIdToJoinAfterRoomListUpdate && rooms.IsJoinable(checkFriendship: false))
			{
				m_roomIdToJoinAfterRoomListUpdate = null;
				GkNetMgr.Instance.JoinRoom(rooms);
				return;
			}
		}
		m_roomIdToJoinAfterRoomListUpdate = null;
		m_closePopupRelay.Dispatch();
		PopupManager.OpenPopup(Localization.instance.Get("MENU_POPUP_SERVER_CONNECTION_ERROR"), PopupHD.POPUP_TYPE.ERROR, PopupHD.POPUP_PRIORITY.NETWORK);
	}

	private void UpdateRoomListItems()
	{
		List<GkNetMgr.Room> list = new List<GkNetMgr.Room>();
		list = ((!m_isLocalSwitchNetwork) ? GkNetMgr.Instance.GetFriendsRooms() : GkNetMgr.Instance.RoomsList);
		int num = list?.Count ?? 0;
		m_roomItems.Clear();
		for (int i = 0; i < num; i++)
		{
			MultiplayerGameListItem multiplayerGameListItem;
			if (i < m_instantiatedRooms.Count)
			{
				multiplayerGameListItem = m_instantiatedRooms[i];
			}
			else
			{
				multiplayerGameListItem = Object.Instantiate<MultiplayerGameListItem>(m_roomPrefab, m_rootList);
				multiplayerGameListItem.Init(this);
				m_instantiatedRooms.Add(multiplayerGameListItem);
			}
			m_roomItems.Add(multiplayerGameListItem);
			multiplayerGameListItem.Index = m_roomItems.Count - 1;
			multiplayerGameListItem.Show(list[i]);
		}
		for (int j = num; j < m_instantiatedRooms.Count; j++)
		{
			m_instantiatedRooms[j].Hide();
		}
		m_roomItems.Sort();
		for (int k = 0; k < m_roomItems.Count; k++)
		{
			((Component)m_roomItems[k]).transform.SetSiblingIndex(k);
			MultiplayerGameListItem up = ((k > 0) ? m_roomItems[k - 1] : null);
			MultiplayerGameListItem down = ((k < m_roomItems.Count - 1) ? m_roomItems[k + 1] : null);
			m_roomItems[k].UpdateNavigation(up, down);
		}
		if (m_roomItems.Count <= 0)
		{
			return;
		}
		Selectable button = GkEventSystem.Current.Selections[0].button;
		if ((Object)(object)button == (Object)null)
		{
			GkEventSystem.Current.SelectButton((Selectable)(object)m_roomItems[0].Button);
		}
		else if (!((Component)button).gameObject.activeSelf)
		{
			int num2 = m_selectedItem.Index - 1;
			if (num2 > 0 && num2 < m_roomItems.Count)
			{
				GkEventSystem.Current.SelectButton((Selectable)(object)m_roomItems[num2].Button);
			}
			else
			{
				GkEventSystem.Current.SelectButton((Selectable)(object)m_roomItems[0].Button);
			}
		}
	}

	private void AskRequestRoomList()
	{
		if (!GkNetMgr.Instance.IsBusy)
		{
			((Component)m_refreshButton).gameObject.SetActive(false);
			GkNetMgr.Instance.RequestRoomsList();
		}
	}

	private void Update()
	{
		if (!m_isLocalSwitchNetwork)
		{
			return;
		}
		if (m_roomIdToJoinAfterRoomListUpdate != null)
		{
			if (!GkNetMgr.Instance.IsBusy)
			{
				AskRequestRoomList();
			}
		}
		else if (!GkNetMgr.Instance.IsBusy && !((Component)m_refreshButton).gameObject.activeSelf)
		{
			((Component)m_refreshButton).gameObject.SetActive(true);
		}
	}
}
