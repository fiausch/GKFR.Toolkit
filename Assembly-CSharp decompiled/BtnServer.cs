using UnityEngine;

public class BtnServer : AbstractMenu
{
	private int m_iId;

	private GameObject m_oMenuParent;

	private string m_sServerName;

	private E_GameModeType m_gameModeType;

	private int m_iNbPlayers;

	private OSPlatform m_ePlatform;

	private int m_iNameId = -1;

	private Transform m_oButton;

	private UILabel m_oLabelNbPlayers;

	public string GetServerName()
	{
		return m_sServerName;
	}

	public E_GameModeType GetGameType()
	{
		return m_gameModeType;
	}

	public int GetPlayerCount()
	{
		return m_iNbPlayers;
	}

	public OSPlatform GetOSPlatform()
	{
		return m_ePlatform;
	}

	public override void Awake()
	{
	}

	public void Init(int iId, string sServerName, int iNbPlayers, E_GameModeType gameModeType, GameObject oMenuParent, GameObject oDragPanel, OSPlatform platform)
	{
		m_iId = iId;
		m_oMenuParent = oMenuParent;
		m_gameModeType = gameModeType;
		m_sServerName = sServerName;
		m_iNbPlayers = iNbPlayers;
		m_iNameId = iId;
		m_ePlatform = platform;
		m_oButton = ((Component)this).transform.Find("Button");
		if (Object.op_Implicit((Object)(object)m_oButton))
		{
			UIDragPanelContents component = ((Component)m_oButton).gameObject.GetComponent<UIDragPanelContents>();
			if (Object.op_Implicit((Object)(object)component))
			{
				component.draggablePanel = oDragPanel.GetComponent<UIDraggablePanel>();
			}
			Transform val = m_oButton.Find("LabelServerName");
			if (Object.op_Implicit((Object)(object)val))
			{
				UILabel component2 = ((Component)val).gameObject.GetComponent<UILabel>();
				if (Object.op_Implicit((Object)(object)component2))
				{
					component2.text = sServerName;
				}
			}
			SetPlayerCount(iNbPlayers);
			val = m_oButton.Find("SpriteTypeGame");
			if (Object.op_Implicit((Object)(object)val))
			{
				UITexturePattern component3 = ((Component)val).gameObject.GetComponent<UITexturePattern>();
				if (Object.op_Implicit((Object)(object)component3))
				{
					component3.ChangeTexture((gameModeType != E_GameModeType.SINGLE) ? 1 : 0);
				}
			}
			val = m_oButton.Find("SpriteOs");
			if (Object.op_Implicit((Object)(object)val))
			{
				if (m_ePlatform == OSPlatform.None)
				{
					((Component)val).gameObject.SetActive(false);
				}
				else
				{
					((Component)val).gameObject.SetActive(true);
					UITexturePattern component4 = ((Component)val).gameObject.GetComponent<UITexturePattern>();
					if (Object.op_Implicit((Object)(object)component4))
					{
						component4.ChangeTexture((int)m_ePlatform);
					}
				}
			}
		}
		string name = ((Object)((Component)this).transform).name;
		name += m_iNameId.ToString("0000");
		((Object)((Component)this).transform).name = name;
		OnEnter();
	}

	public void SetPlayerCount(int nb)
	{
		m_iNbPlayers = nb;
		if ((Object)(object)m_oLabelNbPlayers == (Object)null)
		{
			Transform val = m_oButton.Find("LabelNbPlayers");
			if (Object.op_Implicit((Object)(object)val))
			{
				m_oLabelNbPlayers = ((Component)val).gameObject.GetComponent<UILabel>();
			}
		}
		if (Object.op_Implicit((Object)(object)m_oLabelNbPlayers))
		{
			m_oLabelNbPlayers.text = string.Format("{0}/{1} " + Localization.instance.Get("MENU_PLAYERS"), m_iNbPlayers, 8);
		}
	}

	public void OnClick()
	{
		if (Object.op_Implicit((Object)(object)m_oMenuParent))
		{
			m_oMenuParent.SendMessage("OnServer", (object)m_iId, (SendMessageOptions)1);
		}
	}

	public void SetName(int iIndex)
	{
		if (m_iNameId != -1 && iIndex != m_iNameId)
		{
			string name = ((Object)((Component)this).transform).name.Replace(m_iNameId.ToString("0000"), iIndex.ToString("0000"));
			((Object)((Component)this).transform).name = name;
			m_iNameId = iIndex;
		}
	}
}
