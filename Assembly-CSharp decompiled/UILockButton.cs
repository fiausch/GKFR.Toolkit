using UnityEngine;

public class UILockButton : MonoBehaviour
{
	public MenuEntryPoint m_pMenuEntryPoint;

	public Locker m_pLockerManager;

	private GameSaveManager m_pGameSaveManager;

	public void Start()
	{
		m_pGameSaveManager = Singleton<GameSaveManager>.Instance;
		if ((Object)(object)m_pMenuEntryPoint == (Object)null)
		{
			m_pMenuEntryPoint = GameObject.Find("MenuEntryPoint").GetComponent<MenuEntryPoint>();
		}
	}

	public void OnClick()
	{
		if (m_pGameSaveManager.GetIsPremium())
		{
			m_pLockerManager.Unlock(backToMainMenu: false);
			return;
		}
		Popup3Choices popup3Choices = (Popup3Choices)m_pMenuEntryPoint.ShowPopup(EPopUps.POPUP_PAYWALL, bSound: false);
		if (Object.op_Implicit((Object)(object)popup3Choices))
		{
			popup3Choices.Show("MENU_POPUP_RATING", null, null, null, null, "MENU_POPUP_NEVER_RATE", "MENU_POPUP_RATE_LATER", "MENU_POPUP_RATE");
		}
	}

	public void Pay(object param)
	{
		Singleton<GameSaveManager>.Instance.EarnCoins(800, collectCoins: false, save: true);
		Unlock();
	}

	public void AlreadyPaid(object param)
	{
		Unlock();
	}

	private void Unlock()
	{
		Singleton<GameSaveManager>.Instance.SetPremium(isPremium: true, save: true);
		m_pLockerManager.Unlock(backToMainMenu: true);
		if (!(((Object)m_pLockerManager).name == "MENU_PRINCIPAL"))
		{
			return;
		}
		UILockButton[] componentsInChildren = ((Component)m_pLockerManager).GetComponentsInChildren<UILockButton>();
		foreach (UILockButton uILockButton in componentsInChildren)
		{
			if (((Object)uILockButton).name == "ButtonPayWall")
			{
				((Component)uILockButton).gameObject.SetActive(false);
				break;
			}
		}
	}
}
