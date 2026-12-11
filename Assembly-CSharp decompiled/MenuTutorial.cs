using System.Collections.Generic;
using UnityEngine;

public class MenuTutorial : AbstractMenu
{
	public enum ETutoMode
	{
		MODE_DRVING,
		MODE_BONUS,
		MODE_CUSTOM
	}

	public UISprite m_oPicture;

	public UILocalize m_oCategory;

	public UILocalize m_oTitle;

	public UILocalize m_oDesc;

	public List<UILocalize> m_oLabel;

	public UILabel m_oPage;

	private List<TutorialData> m_oTutorialDrivingList = new List<TutorialData>();

	private List<TutorialData> m_oTutorialBonusList = new List<TutorialData>();

	private List<TutorialData> m_oTutorialCustomList = new List<TutorialData>();

	private List<TutorialData> m_oSelectedList;

	private int m_iPage;

	public override void Awake()
	{
		base.Awake();
	}

	public override void OnEnter(int iEntryPoint)
	{
		base.OnEnter();
		switch ((ETutoMode)iEntryPoint)
		{
		case ETutoMode.MODE_DRVING:
			m_oSelectedList = m_oTutorialDrivingList;
			m_oCategory.key = "MENU_BT_TUTO_CONTROLE";
			break;
		case ETutoMode.MODE_BONUS:
			m_oSelectedList = m_oTutorialBonusList;
			m_oCategory.key = "MENU_BT_TUTO_BONUS";
			break;
		case ETutoMode.MODE_CUSTOM:
			m_oSelectedList = m_oTutorialCustomList;
			m_oCategory.key = "MENU_BT_TUTO_BONUS";
			break;
		}
		m_oCategory.Localize();
		m_iPage = 0;
		UpdatePanel();
	}

	public override void OnExit()
	{
		base.OnExit();
		if (Object.op_Implicit((Object)(object)m_oPicture.atlas))
		{
			Resources.UnloadAsset((Object)(object)m_oPicture.atlas.spriteMaterial.mainTexture);
		}
	}

	public void OnButtonLeft()
	{
		m_iPage = (m_iPage + m_oSelectedList.Count - 1) % m_oSelectedList.Count;
		UpdatePanel();
	}

	public void OnButtonRight()
	{
		m_iPage = (m_iPage + 1) % m_oSelectedList.Count;
		UpdatePanel();
	}

	public void UpdatePanel()
	{
		TutorialData tutorialData = m_oSelectedList[m_iPage];
		if (Object.op_Implicit((Object)(object)m_oTitle))
		{
			m_oTitle.key = tutorialData.TitleTextId;
			m_oTitle.Localize();
		}
		if (Object.op_Implicit((Object)(object)m_oDesc))
		{
			m_oDesc.key = tutorialData.InfoTextId;
			m_oDesc.Localize();
		}
		for (int i = 0; i < m_oLabel.Count; i++)
		{
			if (Object.op_Implicit((Object)(object)m_oLabel[i]) && i < tutorialData.m_LabelId.Count)
			{
				if (tutorialData.m_LabelId[i] == "")
				{
					((Component)m_oLabel[i]).gameObject.SetActive(false);
					continue;
				}
				((Component)m_oLabel[i]).gameObject.SetActive(true);
				m_oLabel[i].key = tutorialData.m_LabelId[i];
				m_oLabel[i].Localize();
			}
		}
		if (Object.op_Implicit((Object)(object)m_oPicture))
		{
			if (Object.op_Implicit((Object)(object)m_oPicture.atlas))
			{
				Resources.UnloadAsset((Object)(object)m_oPicture.atlas.spriteMaterial.mainTexture);
			}
			m_oPicture.atlas = tutorialData.atlas;
			m_oPicture.spriteName = tutorialData.SpriteName;
		}
		if (Object.op_Implicit((Object)(object)m_oPage))
		{
			m_oPage.text = m_iPage + 1 + "/" + m_oSelectedList.Count;
		}
	}

	public override void Update()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)Application.platform == 11 && Input.GetKeyDown((KeyCode)27))
		{
			ActSwapMenu(EMenus.MENU_TUTO_HUB);
		}
	}
}
