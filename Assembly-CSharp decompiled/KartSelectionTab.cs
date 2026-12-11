using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class KartSelectionTab : MonoBehaviour
{
	private Toggle m_toggle;

	private Animator m_anim;

	private void Awake()
	{
		m_toggle = ((Component)this).GetComponent<Toggle>();
		m_anim = ((Component)this).GetComponent<Animator>();
		((UnityEvent<bool>)(object)m_toggle.onValueChanged).AddListener((UnityAction<bool>)OnToggleValueChanged);
	}

	private void OnEnable()
	{
		OnToggleValueChanged(m_toggle.isOn);
	}

	private void OnDestroy()
	{
		((UnityEvent<bool>)(object)m_toggle.onValueChanged).RemoveListener((UnityAction<bool>)OnToggleValueChanged);
	}

	private void OnToggleValueChanged(bool value)
	{
		if (value)
		{
			m_anim.SetTrigger("Highlighted");
		}
		else
		{
			m_anim.SetTrigger("Normal");
		}
	}
}
