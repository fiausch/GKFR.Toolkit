using UnityEngine;
using UnityEngine.UI;

namespace Aube;

public class LocalizedText : MonoBehaviour
{
	private Text m_text;

	[SerializeField]
	private LocalizationKey m_id;

	[SerializeField]
	private bool m_translateOnEnable = true;

	[SerializeField]
	private bool m_upperCase;

	public LocalizationKey ID
	{
		set
		{
			m_id = value;
			Reload();
		}
	}

	protected void Awake()
	{
		m_text = ((Component)this).gameObject.GetComponent<Text>();
	}

	private void OnDisable()
	{
		if (Singleton<LocalizationManager>.IsInstanced)
		{
			Singleton<LocalizationManager>.Instance.RegisterListener(OnLanguageEvent, register: false);
		}
	}

	private void OnEnable()
	{
		if (m_translateOnEnable)
		{
			Reload();
		}
		Singleton<LocalizationManager>.Instance.RegisterListener(OnLanguageEvent, register: true);
	}

	private void OnLanguageEvent(LocalizationManager.LocEvent evt)
	{
		Reload();
	}

	private void Reload()
	{
		if (m_id != null)
		{
			if (m_id.HasKey())
			{
				SetText(m_id.GetTranslation(m_upperCase));
			}
			else
			{
				Log.Warning(((Object)this).name + ": key '" + m_id.ToString() + "' not found", LogTag.Localization);
			}
		}
	}

	private void SetText(string text)
	{
		if ((Object)(object)m_text != (Object)null)
		{
			m_text.text = text;
		}
	}
}
