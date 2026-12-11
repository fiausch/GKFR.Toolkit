using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class OptionsItem : MonoBehaviour
{
	[SerializeField]
	private Selectable m_selectable;

	[SerializeField]
	private TextMeshProUGUI m_titleText;

	private UIEventHandler m_eventHandler;

	private float m_normalOpacity;

	private float m_selectedOpacity;

	public Selectable UISelectable => m_selectable;

	public TextMeshProUGUI TitleText => m_titleText;

	public UIEventHandler UIEventHandler => m_eventHandler;

	public void Init(float normalOpacity, float selectedOpacity)
	{
		m_eventHandler = ((Component)m_selectable).GetComponent<UIEventHandler>();
		m_normalOpacity = normalOpacity;
		m_selectedOpacity = selectedOpacity;
	}

	public void Enter()
	{
		ChangeTitleOpacity(m_normalOpacity);
		m_eventHandler.RegisterOnSelect(OnSelect, register: true);
		m_eventHandler.RegisterOnDeselect(OnDeselect, register: true);
	}

	public void Exit()
	{
		m_eventHandler.RegisterOnSelect(OnSelect, register: false);
		m_eventHandler.RegisterOnDeselect(OnDeselect, register: false);
	}

	private void OnSelect()
	{
		ChangeTitleOpacity(m_selectedOpacity);
	}

	private void OnDeselect()
	{
		ChangeTitleOpacity(m_normalOpacity);
	}

	private void ChangeTitleOpacity(float opacity)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Color color = ((Graphic)m_titleText).color;
		color.a = opacity;
		((Graphic)m_titleText).color = color;
	}
}
