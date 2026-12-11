using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class MultiplayerGameListItem : MonoBehaviour, IComparable<MultiplayerGameListItem>
{
	[SerializeField]
	private Image m_rankIcon;

	[SerializeField]
	private Image m_rankRarity;

	[SerializeField]
	private TextMeshProUGUI m_pseudo;

	[SerializeField]
	private Image m_gameMode;

	[SerializeField]
	private TextMeshProUGUI m_nbSlotsTaken;

	[SerializeField]
	private TextMeshProUGUI m_gameState;

	[SerializeField]
	private Image m_connectionState;

	private MenuHDMultiplayerGameList m_menu;

	private GkNetMgr.Room m_room;

	public int Index { get; set; } = -1;

	public BetterButton Button { get; private set; }

	public RectTransform RectTransform { get; private set; }

	public void Init(MenuHDMultiplayerGameList menu)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected Obj, but got Unknown
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected Obj, but got Unknown
		m_menu = menu;
		Button = ((Component)this).GetComponent<BetterButton>();
		RectTransform = ((Component)this).GetComponent<RectTransform>();
		((UnityEvent)Button.SelectAction).AddListener((UnityAction)OnSelect);
		((UnityEvent)((Button)Button).onClick).AddListener((UnityAction)OnSubmit);
	}

	public void Show(GkNetMgr.Room room)
	{
		((Component)this).gameObject.SetActive(true);
		m_room = room;
		m_rankIcon.sprite = null;
		m_rankRarity.sprite = null;
		((TMP_Text)m_pseudo).text = room.Name;
		m_gameMode.sprite = UISprites.GameModeIcons[(int)room.GameModeType];
		((TMP_Text)m_nbSlotsTaken).text = room.NbPlayers + "/" + GkNetMgr.Instance.MaxPlayers;
		((TMP_Text)m_gameState).text = Localization.instance.Get("JOIN_FRIEND_ACTION");
		m_connectionState.sprite = m_connectionState.sprite;
		bool flag = room.IsJoinable(checkFriendship: true);
		((Selectable)Button).interactable = !flag;
		((Selectable)Button).interactable = flag;
	}

	public void Hide()
	{
		((Component)this).gameObject.SetActive(false);
	}

	public void UpdateNavigation(MultiplayerGameListItem up, MultiplayerGameListItem down)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		Navigation navigation = ((Selectable)Button).navigation;
		navigation.mode = (Mode)4;
		navigation.selectOnUp = (Selectable)(object)up?.Button;
		navigation.selectOnDown = (Selectable)(object)down?.Button;
		((Selectable)Button).navigation = navigation;
	}

	public int CompareTo(MultiplayerGameListItem other)
	{
		return string.Compare(m_room.Id, other.m_room.Id);
	}

	private void OnDestroy()
	{
		((UnityEventBase)Button.SelectAction).RemoveAllListeners();
		((UnityEventBase)((Button)Button).onClick).RemoveAllListeners();
	}

	private void OnSelect()
	{
		((Component)this).GetComponent<Animator>().SetTrigger("Highlighted");
		m_menu.OnSelectItem(this);
	}

	private void OnSubmit()
	{
		m_menu.JoinRoom(m_room);
	}
}
