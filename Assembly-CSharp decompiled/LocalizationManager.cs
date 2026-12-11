using UnityEngine;

public class LocalizationManager : MonoBehaviour
{
	public string LanguageOverride = "";

	private void Awake()
	{
		Object.DontDestroyOnLoad((Object)(object)this);
	}

	private void Start()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Invalid comparison between Unknown and I4
		if (!Debug.isDebugBuild || LanguageOverride == null || LanguageOverride == "")
		{
			SystemLanguage systemLanguage = Application.systemLanguage;
			if ((int)systemLanguage == 14)
			{
				Localization.instance.currentLanguage = "Lang_DB_FR";
			}
			else
			{
				Localization.instance.currentLanguage = "Lang_DB_UK";
			}
		}
		else
		{
			Localization.instance.currentLanguage = LanguageOverride;
		}
	}
}
