using Aube;
using UnityEngine;

public class MenuMultiCreate : AbstractMenu
{
	public UIInput Input;

	public int LengthLimit = 8;

	public UILabel CreatingLabel;

	private E_GameModeType m_requestedGameModeType;

	private string m_roomName;

	private string RoomName
	{
		get
		{
			if (string.IsNullOrEmpty(m_roomName))
			{
				return "";
			}
			return m_roomName;
		}
		set
		{
			m_roomName = value;
		}
	}

	public override void Awake()
	{
		base.Awake();
	}

	public override void OnEnter()
	{
		base.OnEnter();
		Input.text = RoomName;
		if ((Object)(object)CreatingLabel != (Object)null)
		{
			((Behaviour)CreatingLabel).enabled = false;
		}
		Input.defaultText = "";
		Input.maxChars = LengthLimit;
	}

	public override void OnExit()
	{
		OnSubmit();
		base.OnExit();
	}

	public void OnButtonSingle()
	{
		CreateRoom(E_GameModeType.SINGLE);
	}

	public void OnButtonChampionship()
	{
		CreateRoom(E_GameModeType.CHAMPIONSHIP);
	}

	private void OnSubmit()
	{
		if ((Object)(object)Input != (Object)null)
		{
			string text = "";
			text = ((!(Input.text != "")) ? Localization.instance.Get(Input.defaultText) : NGUITools.StripSymbols(Input.text));
			RoomName = text;
			Input.selected = false;
		}
	}

	public override void Update()
	{
	}

	protected override void OnNetworkEvent(GkNetMgr.Event evt)
	{
		switch (evt)
		{
		case GkNetMgr.Event.CONNECTION_LOST:
			ActSwapMenu(EMenus.MENU_WELCOME);
			m_pMenuEntryPoint.ShowPopup(EPopUps.POPUP_DIALOG, "MENU_POPUP_ERROR_FAIL_CONNECTION", bSound: false);
			break;
		case GkNetMgr.Event.ROOM_CREATION_FAILED:
		case GkNetMgr.Event.ROOM_ENTRY_FAILED:
			Log.Warning("Creating or joining room failed!");
			m_pMenuEntryPoint.ShowPopup(EPopUps.POPUP_DIALOG, "MENU_POPUP_ERROR_INIT_SERVER", bSound: false);
			break;
		case GkNetMgr.Event.ROOM_JOINED:
			ActSwapMenu(EMenus.MENU_MULTI_PLAYERS_LIST);
			(m_pMenuEntryPoint.MenuRefList[7] as MenuMultiWaitingRoom).Init(EMenus.MENU_MULTI_CREATE, RoomName, m_requestedGameModeType);
			Singleton<GameConfigurator>.Instance.GameModeType = m_requestedGameModeType;
			Singleton<GameConfigurator>.Instance.CurrentTrackIndex = ((m_requestedGameModeType == E_GameModeType.SINGLE) ? Random.Range(0, 3) : 0);
			break;
		}
	}

	private void CreateRoom(E_GameModeType gameModeType)
	{
		OnSubmit();
		if ((Object)(object)CreatingLabel != (Object)null)
		{
			((Behaviour)CreatingLabel).enabled = true;
		}
		m_requestedGameModeType = gameModeType;
	}
}
