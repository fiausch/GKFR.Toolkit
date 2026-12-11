using System;
using System.Diagnostics;
using UnityEngine;

public class AbstractMenu : MonoBehaviour
{
	protected MenuEntryPoint m_pMenuEntryPoint;

	public Camera m_oCamera;

	protected UICamera m_oMenuCamera;

	protected LayerMask m_pLayerHud;

	public virtual void Awake()
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		m_pMenuEntryPoint = GameObject.Find("MenuEntryPoint").GetComponent<MenuEntryPoint>();
		m_oMenuCamera = ((Component)((Component)this).transform).GetComponentInChildren<UICamera>();
		if (Object.op_Implicit((Object)(object)m_oMenuCamera))
		{
			m_pLayerHud = m_oMenuCamera.eventReceiverMask;
		}
		((Component)((Component)this).transform).gameObject.SetActive(false);
	}

	public virtual void Start()
	{
	}

	public virtual void Update()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)Application.platform == 11 && Input.GetKeyDown((KeyCode)27))
		{
			ActSwapMenu(EMenus.MENU_WELCOME);
		}
	}

	public virtual void OnEnter()
	{
		if (!(this is BtnItem))
		{
			_ = this is BtnServer;
		}
		((Component)this).gameObject.SetActive(true);
		PlayMusic();
		GkNetMgr.Instance.RegisterEventListener(OnNetworkEvent, register: true);
	}

	public virtual void OnEnter(int iEntryPoint)
	{
		OnEnter();
	}

	public virtual void OnExit()
	{
		((Component)this).gameObject.SetActive(false);
		GkNetMgr.Instance.RegisterEventListener(OnNetworkEvent, register: false);
	}

	public virtual void OnPopupShow()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		if (Object.op_Implicit((Object)(object)m_oMenuCamera))
		{
			m_oMenuCamera.eventReceiverMask = LayerMask.op_Implicit(0);
		}
	}

	public virtual void OnPopupQuit()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		if (Object.op_Implicit((Object)(object)m_oMenuCamera))
		{
			m_oMenuCamera.eventReceiverMask = m_pLayerHud;
		}
	}

	public GameObject FindMenu(string GameObjectName)
	{
		GameObject val = GameObject.Find(GameObjectName);
		Object.op_Implicit((Object)(object)val);
		return val;
	}

	protected void LoadLevel(string levelName)
	{
		ActSwapMenu(EMenus.MENU_NONE);
		LoadingManager.LoadLevel(levelName);
	}

	public void ActSwapMenu(int nextMenu)
	{
		ActSwapMenu((EMenus)nextMenu);
	}

	public virtual void ActSwapMenu(EMenus NextMenu)
	{
		if (NextMenu == EMenus.MENU_MULTI || NextMenu == EMenus.MENU_WELCOME)
		{
			GkNetMgr.Instance.Disconnect();
		}
		if (NextMenu == EMenus.MENU_WELCOME)
		{
			m_pMenuEntryPoint.SetState(EMenus.MENU_NONE);
			MenuManager.OrderPreviousMenu(PAGE.MAIN_MENU);
		}
		else
		{
			m_pMenuEntryPoint.SetState(NextMenu);
		}
	}

	public void ActShowPopup(EPopUps Popup)
	{
		if (Object.op_Implicit((Object)(object)m_pMenuEntryPoint))
		{
			m_pMenuEntryPoint.ShowPopup(Popup, null, bSound: true);
		}
	}

	public virtual void PlayMusic()
	{
		Object.op_Implicit((Object)(object)m_pMenuEntryPoint);
	}

	protected virtual void OnNetworkEvent(GkNetMgr.Event evt)
	{
	}

	[Conditional("USE_FLURRY")]
	protected void ASE_FlurryLogEvent(string id)
	{
	}

	[Conditional("USE_FLURRY")]
	protected void ASE_FlurryLogEvent(string id, string[] l1, string[] l2)
	{
	}

	[Conditional("UNITY_ANDROID")]
	protected void CheckAndroidBack(Action onBack)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)Application.platform == 11 && Input.GetKeyDown((KeyCode)27))
		{
			onBack();
		}
	}
}
