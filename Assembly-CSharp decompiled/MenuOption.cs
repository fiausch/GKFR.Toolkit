using UnityEngine;

public class MenuOption : AbstractMenu
{
	public UITexturePattern m_oIconLanguage;

	public GameObject Controls;

	public GameObject Languages;

	public override void OnEnter()
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Invalid comparison between Unknown and I4
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Invalid comparison between Unknown and I4
		base.OnEnter();
		if (Object.op_Implicit((Object)(object)m_oIconLanguage))
		{
			m_oIconLanguage.ChangeTexture((int)Singleton<GameOptionManager>.Instance.GetCurrentLangId());
		}
		if (Object.op_Implicit((Object)(object)Controls) && (int)Application.platform != 11 && (int)Application.platform != 8)
		{
			Controls.SetActive(false);
		}
		if (Object.op_Implicit((Object)(object)Languages))
		{
			if (Localization.instance.languages.Length > 1)
			{
				Languages.SetActive(true);
			}
			else
			{
				Languages.SetActive(false);
			}
		}
	}

	public override void ActSwapMenu(EMenus NextMenu)
	{
		base.ActSwapMenu(NextMenu);
	}
}
