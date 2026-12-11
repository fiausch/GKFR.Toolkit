using UnityEngine;

public class Locker : MonoBehaviour
{
	public GameObject[] buttonToLock;

	public GameObject[] buttonToDisable;

	public GameObject[] textureToLock;

	private int ID_LOCK = 1;

	private GameSaveManager m_pGameSaveManager;

	private bool m_bAlreadyUnlock;

	private void Awake()
	{
		m_pGameSaveManager = Singleton<GameSaveManager>.Instance;
		m_bAlreadyUnlock = m_pGameSaveManager.GetIsPremium();
	}

	public void OnEnable()
	{
		Init();
	}

	private void Init()
	{
		if (!m_pGameSaveManager.GetIsPremium())
		{
			for (int i = 0; i < buttonToLock.Length; i++)
			{
				LockButton(buttonToLock[i]);
			}
			for (int j = 0; j < textureToLock.Length; j++)
			{
				UITexturePattern componentInChildren = textureToLock[j].GetComponentInChildren<UITexturePattern>();
				if (Object.op_Implicit((Object)(object)componentInChildren))
				{
					componentInChildren.ChangeTexture(ID_LOCK);
				}
				UITexturePattern component = textureToLock[j].GetComponent<UITexturePattern>();
				if (Object.op_Implicit((Object)(object)component))
				{
					component.ChangeTexture(ID_LOCK);
				}
			}
			for (int k = 0; k < buttonToDisable.Length; k++)
			{
				buttonToDisable[k].SetActive(false);
			}
		}
		else if (!m_bAlreadyUnlock)
		{
			Unlock(backToMainMenu: false);
			m_bAlreadyUnlock = true;
		}
	}

	public void Unlock(bool backToMainMenu)
	{
		for (int i = 0; i < buttonToLock.Length; i++)
		{
			UnlockButton(buttonToLock[i]);
		}
		for (int j = 0; j < textureToLock.Length; j++)
		{
			UITexturePattern componentInChildren = textureToLock[j].GetComponentInChildren<UITexturePattern>();
			if (Object.op_Implicit((Object)(object)componentInChildren))
			{
				componentInChildren.ChangeTexture(0);
			}
			UITexturePattern component = textureToLock[j].GetComponent<UITexturePattern>();
			if (Object.op_Implicit((Object)(object)component))
			{
				component.ChangeTexture(0);
			}
		}
		for (int k = 0; k < buttonToDisable.Length; k++)
		{
			buttonToDisable[k].SetActive(true);
		}
		if (((Object)this).name != "MENU_PRINCIPAL" && backToMainMenu)
		{
			((Component)this).SendMessage("ActSwapMenu", (object)EMenus.MENU_WELCOME, (SendMessageOptions)1);
		}
	}

	public void LockButton(GameObject go)
	{
		UIButtonScale component = go.GetComponent<UIButtonScale>();
		if (Object.op_Implicit((Object)(object)component))
		{
			((Behaviour)component).enabled = false;
		}
		MessageButton component2 = go.GetComponent<MessageButton>();
		if (Object.op_Implicit((Object)(object)component2))
		{
			((Behaviour)component2).enabled = false;
			go.AddComponent<UILockButton>().m_pLockerManager = this;
		}
		UICheckbox component3 = go.GetComponent<UICheckbox>();
		if (Object.op_Implicit((Object)(object)component3))
		{
			((Behaviour)component3).enabled = false;
		}
	}

	public void UnlockButton(GameObject go)
	{
		UIButtonScale component = go.GetComponent<UIButtonScale>();
		if (Object.op_Implicit((Object)(object)component))
		{
			((Behaviour)component).enabled = true;
		}
		UILockButton component2 = go.GetComponent<UILockButton>();
		if (Object.op_Implicit((Object)(object)component2))
		{
			Object.Destroy((Object)(object)component2);
		}
		MessageButton component3 = go.GetComponent<MessageButton>();
		if (Object.op_Implicit((Object)(object)component3))
		{
			((Behaviour)component3).enabled = true;
		}
		UICheckbox component4 = go.GetComponent<UICheckbox>();
		if (Object.op_Implicit((Object)(object)component4))
		{
			((Behaviour)component4).enabled = true;
		}
	}
}
