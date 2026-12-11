using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Aube;

public class ForceUpperCaseText : MonoBehaviour
{
	private string m_text;

	private Text m_textComponent;

	[SerializeField]
	private bool m_upperCase = true;

	protected void Awake()
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected Obj, but got Unknown
		if (m_upperCase)
		{
			m_textComponent = ((Component)this).GetComponent<Text>();
			if ((Object)(object)m_textComponent != (Object)null)
			{
				OnTextChanged();
				((Graphic)m_textComponent).RegisterDirtyLayoutCallback((UnityAction)OnTextChanged);
			}
		}
	}

	private void OnTextChanged()
	{
		if (m_textComponent.text != m_text)
		{
			m_text = m_textComponent.text.ToUpper(Singleton<LocalizationManager>.Instance.TextCultureInfo);
			m_textComponent.text = m_text;
		}
	}
}
