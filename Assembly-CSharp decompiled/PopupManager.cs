using System;
using System.Collections;
using System.Collections.Generic;
using Aube;
using Aube.Relays;
using UnityEngine;

public class PopupManager : Aube.Singleton<PopupManager>
{
	private const int PRIORITY_OFFSET = 100;

	[SerializeField]
	private GKResourcesManager.ResourceToInitialize m_popupResource;

	[SerializeField]
	private Camera m_camera;

	private List<PopupHD> m_activePopups = new List<PopupHD>();

	private GameObject m_popUpObject;

	private int sortingOrderOffset;

	public bool PopupActive { get; private set; }

	public static void OpenPopup(string content, PopupHD.POPUP_TYPE type, PopupHD.POPUP_PRIORITY priority, Relay closeEvent = null, Action<PopupHD.CLOSE_REASON> closeCallback = null, float additionalData = 0f, string popupTitleLocKey = null)
	{
		Aube.Singleton<PopupManager>.Instance.OpenNewPopup(content, type, priority, closeEvent, closeCallback, additionalData, popupTitleLocKey);
	}

	public void OnSubmitAction(int playerId)
	{
		if (playerId == 0)
		{
			m_activePopups[m_activePopups.Count - 1].OnSubmitAction();
		}
	}

	public void OnCancelAction(int playerId)
	{
		if (playerId == 0)
		{
			m_activePopups[m_activePopups.Count - 1].OnCancelAction();
		}
	}

	public void OnSecondaryAction(int playerId)
	{
	}

	public void OnTertiaryAction(int playerId)
	{
	}

	public void OnPauseAction(int playerId)
	{
	}

	public void OnPopupAction(int playerId)
	{
	}

	protected override void Awake()
	{
		base.Awake();
		m_popupResource.ObjectToLoad.LoadAsync(LoadPopupCallback);
	}

	private void OpenNewPopup(string content, PopupHD.POPUP_TYPE type, PopupHD.POPUP_PRIORITY priority, Relay closeEvent, Action<PopupHD.CLOSE_REASON> closeCallback, float additionalData, string popupTitleLocKey)
	{
		GkInputModule.Instance.ResetInputs();
		int sortingOrderFromPriority = GetSortingOrderFromPriority(priority);
		sortingOrderOffset++;
		PopupHD popupHD = AcquireResource();
		popupHD.Open(content, type, closeEvent, closeCallback, additionalData, popupTitleLocKey);
		popupHD.SetCanvasData(m_camera, sortingOrderFromPriority);
		popupHD.AddManagerCallback(Aube.Singleton<PopupManager>.Instance.OnClosePopup);
		m_activePopups.Add(popupHD);
		m_activePopups.Sort();
		if (!PopupActive)
		{
			PopupActive = true;
			GkEventSystem.Current.LockAllButtonInputs(lockState: true);
			GkEventSystem.Current.LockAllMoveInputs(lockState: true);
			if (MenuManager.IsHUD())
			{
				MenuManager.OrderNextMenu(PAGE.PAUSE);
			}
		}
	}

	private void OnClosePopup(PopupHD closedPopup)
	{
		GkInputModule.Instance.ResetInputs();
		Aube.Singleton<ResourceManager>.Instance.ReleaseInstance(((Component)closedPopup).gameObject);
		if (!m_activePopups.Remove(closedPopup))
		{
			Log.Error("PopupHD already removed");
		}
		PopupActive = m_activePopups.Count > 0;
		if (!PopupActive)
		{
			sortingOrderOffset = 0;
			GkEventSystem.Current.LockAllButtonInputs(lockState: false);
			GkEventSystem.Current.LockAllMoveInputs(lockState: false);
		}
	}

	private int GetSortingOrderFromPriority(PopupHD.POPUP_PRIORITY priority)
	{
		int num = (int)(priority + 1);
		return sortingOrderOffset + num * 100;
	}

	private void LoadPopupCallback(ResourcePointer resource)
	{
		Object resource2 = resource.Resource;
		m_popUpObject = (GameObject)(object)((resource2 is GameObject) ? resource2 : null);
		((MonoBehaviour)this).StartCoroutine(InitPool());
	}

	private IEnumerator InitPool()
	{
		yield return Aube.Singleton<ResourceManager>.Instance.Load(m_popUpObject, m_popupResource.PoolSize);
	}

	private PopupHD AcquireResource()
	{
		return Aube.Singleton<ResourceManager>.Instance.AcquireInstance(m_popUpObject, ((Component)this).transform).GetComponent<PopupHD>();
	}
}
