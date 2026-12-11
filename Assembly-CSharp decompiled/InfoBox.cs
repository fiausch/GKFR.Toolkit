using System.Globalization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InfoBox : MonoBehaviour
{
	[SerializeField]
	private Image m_background;

	[SerializeField]
	private TextMeshProUGUI m_label;

	private Color m_defaultColor;

	public void Reset()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		SetBackgroundColor(m_defaultColor);
		SetText("");
	}

	public void SetBackgroundColor(Color color)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		((Graphic)m_background).color = color;
	}

	public void SetText(string text)
	{
		((TMP_Text)m_label).text = text;
		((Component)this).gameObject.SetActive(!string.IsNullOrWhiteSpace(text));
	}

	public void SetMonospaceText(string text, float monospaceSize = 1f)
	{
		((TMP_Text)m_label).text = "<mspace=" + monospaceSize.ToString(CultureInfo.InvariantCulture) + "em>" + text;
		((Component)this).gameObject.SetActive(!string.IsNullOrWhiteSpace(text));
	}

	private void Awake()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		m_defaultColor = ((Graphic)m_background).color;
	}
}
