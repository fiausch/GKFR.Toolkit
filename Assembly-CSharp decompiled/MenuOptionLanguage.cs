using UnityEngine;

public class MenuOptionLanguage : AbstractMenu
{
	public UITexturePattern m_oIconLanguage;

	public override void OnEnter()
	{
		base.OnEnter();
		if (Object.op_Implicit((Object)(object)m_oIconLanguage))
		{
			m_oIconLanguage.ChangeTexture((int)Singleton<GameOptionManager>.Instance.GetCurrentLangId());
		}
	}

	public void OnSelectLanguage(int iLang)
	{
		Singleton<GameOptionManager>.Instance.SetLanguage((GameOptionManager.ELangID)iLang, pSave: true);
		if (Object.op_Implicit((Object)(object)m_oIconLanguage))
		{
			m_oIconLanguage.ChangeTexture(iLang);
		}
	}

	public override void Update()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)Application.platform == 11 && Input.GetKeyDown((KeyCode)27))
		{
			ActSwapMenu(EMenus.MENU_OPTIONS);
		}
	}
}
